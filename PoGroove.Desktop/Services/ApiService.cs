using PoGroove.Desktop.Models;
using System;
using System.Security.Cryptography;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private string? _authToken;
    private readonly string _tokenFilePath;
    private PoGroove.Desktop.Models.User? _currentUser;

    public ApiService()
    {
        // ✅ CAMBIA la URL por la misma que usa Swagger
#if DEBUG
        // Para desarrollo, ignora errores de SSL y usa HTTPS
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };
        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://localhost:7000/api/")
        };
#else
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7000/api/")
        };
#endif
        
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dir = System.IO.Path.Combine(appData, "PoGroove");
        System.IO.Directory.CreateDirectory(dir);
        _tokenFilePath = System.IO.Path.Combine(dir, "auth.token");

        Console.WriteLine("✅ ApiService initialized with URL: https://localhost:7000/api/");
    }

    public async Task<ApiResponse<string>> LoginAsync(string email, string password)
    {
        try
        {
            Console.WriteLine($"🔐 Attempting login for: {email}");
            
            var response = await _httpClient.PostAsJsonAsync("auth/login", new
            {
                email,
                password
            });

            Console.WriteLine($"📡 Login response status: {response.StatusCode}");

            // ✅ MEJOR MANEJO DE ERRORES HTTP
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Login HTTP Error: {response.StatusCode}, Content: {errorContent}");
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = $"Error del servidor: {response.StatusCode}"
                };
            }

            var raw = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();

            if (raw == null)
            {
                Console.WriteLine("❌ Login response is null");
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error al procesar la respuesta del servidor"
                };
            }

            Console.WriteLine($"✅ Login result: Success={raw.Success}, Message={raw.Message}");

            return new ApiResponse<string>
            {
                Success = raw.Success,
                Message = raw.Message,
                Data = null
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Login exception: {ex.Message}");
            return new ApiResponse<string> 
            { 
                Success = false, 
                Message = $"Error de conexión: {ex.Message}" 
            };
        }
    }

    public async Task<ApiResponse<string>> RegisterAsync(string username, string email, string password)
    {
        try
        {
            Console.WriteLine($"👤 Attempting registration for: {username}, {email}");
            
            var response = await _httpClient.PostAsJsonAsync("auth/register", new
            {
                username,
                email,
                password
            });

            Console.WriteLine($"📡 Register response status: {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Register HTTP Error: {response.StatusCode}, Content: {errorContent}");
                return new ApiResponse<string> 
                { 
                    Success = false, 
                    Message = $"Error del servidor: {response.StatusCode}" 
                };
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
            
            if (result?.Success == true)
            {
                Console.WriteLine($"✅ Registration successful for: {username}");
                return result;
            }

            Console.WriteLine($"❌ Registration failed: {result?.Message}");
            return new ApiResponse<string> 
            { 
                Success = false, 
                Message = result?.Message ?? "Error al registrar usuario" 
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Register exception: {ex.Message}");
            return new ApiResponse<string> 
            { 
                Success = false, 
                Message = $"Error de conexión: {ex.Message}" 
            };
        }
    }

    public async Task<ApiResponse<string>> VerifyOtpAsync(string email, string code)
    {
        try
        {
            Console.WriteLine($"🔐 Verifying OTP - Email: {email}, Code: {code}");

            var response = await _httpClient.PostAsJsonAsync("auth/verify-otp", new
            {
                Email = email,
                OtpCode = code
            });

            Console.WriteLine($"📡 OTP verification response status: {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ OTP HTTP Error: {response.StatusCode}, Content: {errorContent}");
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = $"Error del servidor: {response.StatusCode}"
                };
            }

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"📨 VerifyOtp raw JSON: {json}");
            if (!string.IsNullOrWhiteSpace(json))
            {
                var jsonOptions = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                // Try to extract top-level `token` (AuthResponse)
                try
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(json);
                    var root = doc.RootElement;
                    if (root.ValueKind == System.Text.Json.JsonValueKind.Object && root.TryGetProperty("token", out var tokenProp))
                    {
                        var token = tokenProp.GetString();
                        if (!string.IsNullOrEmpty(token))
                        {
                            _authToken = token;
                            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken);
                            // Try to capture user object if present
                            if (root.TryGetProperty("user", out var userProp) && userProp.ValueKind == System.Text.Json.JsonValueKind.Object)
                            {
                                try
                                {
                                    var user = System.Text.Json.JsonSerializer.Deserialize<PoGroove.Desktop.Models.User>(userProp.GetRawText(), jsonOptions);
                                    _currentUser = user;
                                    Console.WriteLine($"✅ OTP Verification: user stored: {_currentUser?.Email}");
                                }
                                catch (Exception) { }
                            }
                            Console.WriteLine("✅ OTP Verification successful (token set)");
                            return new ApiResponse<string> { Success = true, Message = "Verificación exitosa" };
                        }
                    }
                }
                catch (System.Text.Json.JsonException)
                {
                    // ignore and try alternative parsing
                }

                // Fallback: try to deserialize as ApiResponse<AuthToken>
                try
                {
                    var alt = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<AuthToken>>(json, jsonOptions);
                    if (alt?.Success == true && alt.Data != null && !string.IsNullOrEmpty(alt.Data.Token))
                    {
                        _authToken = alt.Data.Token;
                        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken);
                        // also capture user if present in ApiResponse<AuthToken>.Data or top-level
                        try
                        {
                            using var doc2 = System.Text.Json.JsonDocument.Parse(json);
                            var root2 = doc2.RootElement;
                            if (root2.ValueKind == System.Text.Json.JsonValueKind.Object && root2.TryGetProperty("user", out var userProp2) && userProp2.ValueKind == System.Text.Json.JsonValueKind.Object)
                            {
                                var user2 = System.Text.Json.JsonSerializer.Deserialize<PoGroove.Desktop.Models.User>(userProp2.GetRawText(), jsonOptions);
                                _currentUser = user2;
                                Console.WriteLine($"✅ OTP Verification: user stored (alt): {_currentUser?.Email}");
                            }
                        }
                        catch (Exception) { }
                        Console.WriteLine("✅ OTP Verification successful (token from ApiResponse<AuthToken>)");
                        return new ApiResponse<string> { Success = true, Message = "Verificación exitosa" };
                    }
                }
                catch (System.Text.Json.JsonException) { }
            }

            return new ApiResponse<string> { Success = false, Message = "Código OTP inválido o expirado" };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ VerifyOtpAsync exception: {ex.Message}");
            return new ApiResponse<string> { Success = false, Message = $"Error de conexión: {ex.Message}" };
        }
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        // If we already captured the user from VerifyOtp response, return it immediately
        if (_currentUser != null)
        {
            return _currentUser;
        }

        if (string.IsNullOrEmpty(_authToken))
        {
            Console.WriteLine("❌ No auth token available for GetCurrentUserAsync");
            return null;
        }

        try
        {
            Console.WriteLine("🔍 Getting current user info via API...");
            var response = await _httpClient.GetAsync("auth/me");
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<User>>();
                Console.WriteLine($"✅ User info retrieved: {result?.Data?.Username}");
                _currentUser = result?.Data;
                return result?.Data;
            }

            Console.WriteLine($"❌ Failed to get user info: {response.StatusCode}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ GetCurrentUserAsync exception: {ex.Message}");
            return null;
        }
    }

    public void SetAuthToken(string token)
    {
        _authToken = token;
        _httpClient.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", _authToken);
        Console.WriteLine($"✅ Auth token set: {_authToken?.Substring(0, 20)}...");
        try
        {
            PersistToken(token);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Failed to persist token: {ex.Message}");
        }
    }

    public void ClearAuthToken()
    {
        _authToken = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
        Console.WriteLine("✅ Auth token cleared");
        try
        {
            if (System.IO.File.Exists(_tokenFilePath))
                System.IO.File.Delete(_tokenFilePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Failed to delete persisted token: {ex.Message}");
        }
    }

    public Task InitializeAsync()
    {
        try
        {
            if (System.IO.File.Exists(_tokenFilePath))
            {
                var base64 = System.IO.File.ReadAllText(_tokenFilePath);
                if (!string.IsNullOrWhiteSpace(base64))
                {
                    var protectedBytes = Convert.FromBase64String(base64);
                    try
                    {
                        var bytes = System.Security.Cryptography.ProtectedData.Unprotect(protectedBytes, null, System.Security.Cryptography.DataProtectionScope.CurrentUser);
                        var token = System.Text.Encoding.UTF8.GetString(bytes);
                        if (!string.IsNullOrEmpty(token))
                        {
                            _authToken = token;
                            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken);
                            Console.WriteLine("🔑 Loaded persisted auth token");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed to unprotect persisted token: {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ InitializeAsync error: {ex.Message}");
        }

        return Task.CompletedTask;
    }

    private void PersistToken(string token)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(token);
        var protectedBytes = System.Security.Cryptography.ProtectedData.Protect(bytes, null, System.Security.Cryptography.DataProtectionScope.CurrentUser);
        var base64 = Convert.ToBase64String(protectedBytes);
        System.IO.File.WriteAllText(_tokenFilePath, base64);
        Console.WriteLine($"🔒 Auth token persisted to: {_tokenFilePath}");
    }
}