using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Options;
using PoGroove.Desktop.Backend.Configurations;

namespace PoGroove.Desktop.Backend.Services.Email
{
    public interface IEmailService
    {
        Task<bool> SendOtpEmailAsync(string toEmail, string username, string otpCode);
        Task<bool> SendWelcomeEmailAsync(string toEmail, string username);
    }

    public class EmailService : IEmailService
    {
        private readonly SendGridSettings _sendGridSettings;
        private readonly ISendGridClient _sendGridClient;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<SendGridSettings> sendGridSettings, ISendGridClient sendGridClient, ILogger<EmailService> logger)
        {
            _sendGridSettings = sendGridSettings.Value;
            _sendGridClient = sendGridClient;
            _logger = logger;
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, string username, string otpCode)
        {
            try
            {
                var from = new EmailAddress(_sendGridSettings.FromEmail, _sendGridSettings.FromName);
                var to = new EmailAddress(toEmail, username);
                var subject = "🎵 PoGroove - Tu Código de Verificación";
                
                var plainTextContent = $"Hola {username},\n\nTu código de verificación para PoGroove es: {otpCode}\n\nEste código expirará en 10 minutos.\n\nSi no solicitaste este código, ignora este mensaje.\n\nSaludos,\nEl equipo de PoGroove";
                
                var htmlContent = CreateOtpEmailHtml(username, otpCode);

                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                var response = await _sendGridClient.SendEmailAsync(msg);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("✅ OTP email sent successfully to {Email}", toEmail);
                    return true;
                }
                else
                {
                    _logger.LogError("❌ Failed to send OTP email to {Email}. Status: {StatusCode}", toEmail, response.StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error sending OTP email to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendWelcomeEmailAsync(string toEmail, string username)
        {
            try
            {
                var from = new EmailAddress(_sendGridSettings.FromEmail, _sendGridSettings.FromName);
                var to = new EmailAddress(toEmail, username);
                var subject = "🎵 ¡Bienvenido a PoGroove!";
                
                var plainTextContent = $"Hola {username},\n\n¡Bienvenido a PoGroove! Tu cuenta ha sido creada exitosamente.\n\nDisfruta de tu experiencia musical con nuestro reproductor y comunidad.\n\nSaludos,\nEl equipo de PoGroove";
                
                var htmlContent = CreateWelcomeEmailHtml(username);

                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                var response = await _sendGridClient.SendEmailAsync(msg);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("✅ Welcome email sent successfully to {Email}", toEmail);
                    return true;
                }
                else
                {
                    _logger.LogError("❌ Failed to send welcome email to {Email}. Status: {StatusCode}", toEmail, response.StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error sending welcome email to {Email}", toEmail);
                return false;
            }
        }

        private string CreateOtpEmailHtml(string username, string otpCode)
{
    return $@"
<!DOCTYPE html>
<html lang='es'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>PoGroove - Verificación</title>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #1a1a2e 0%, #16213e 100%);
            margin: 0;
            padding: 20px;
            min-height: 100vh;
        }}
        .container {{
            max-width: 500px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 16px;
            overflow: hidden;
            box-shadow: 0 20px 40px rgba(0,0,0,0.3);
            border: 1px solid #e1e8ed;
        }}
        .header {{
            background: linear-gradient(135deg, #34495e 0%, #2c3e50 100%);
            padding: 30px;
            text-align: center;
            position: relative;
        }}
        .header::before {{
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: linear-gradient(90deg, #42b883 0%, #347474 50%, #35495e 100%);
        }}
        .logo {{
            color: #ffffff;
            font-size: 32px;
            font-weight: 800;
            margin: 0;
            text-shadow: 0 2px 4px rgba(0,0,0,0.3);
        }}
        .tagline {{
            color: #42b883;
            font-size: 14px;
            margin: 8px 0 0 0;
            font-weight: 500;
            letter-spacing: 0.5px;
        }}
        .content {{
            padding: 40px 35px;
            background: #ffffff;
        }}
        .greeting {{
            color: #2c3e50;
            font-size: 26px;
            margin-bottom: 20px;
            text-align: center;
            font-weight: 700;
        }}
        .message {{
            color: #5a6c7d;
            line-height: 1.7;
            margin-bottom: 30px;
            text-align: center;
            font-size: 15px;
        }}
        .otp-container {{
            background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
            border: 2px solid #42b883;
            border-radius: 12px;
            padding: 25px;
            text-align: center;
            margin: 35px 0;
            position: relative;
            box-shadow: 0 8px 20px rgba(66, 184, 131, 0.2);
        }}
        .otp-code {{
            font-size: 28px; /* made smaller so digits don't stack */
            font-weight: 800;
            color: #2c3e50;
            letter-spacing: 6px; /* reduced spacing to keep digits inline */
            margin: 8px 0;
            font-family: 'Courier New', monospace;
            text-shadow: 0 2px 4px rgba(0,0,0,0.08);
            display: inline-block;
            padding: 6px 14px;
            white-space: nowrap; /* prevent wrapping between digits */
        }}
        .otp-label {{
            color: #42b883;
            font-size: 14px;
            font-weight: 600;
            margin-bottom: 8px;
            text-transform: uppercase;
            letter-spacing: 1px;
        }}
        .expiry {{
            color: #6c757d;
            font-size: 13px;
            margin-top: 10px;
        }}
        .features {{
            background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
            border-radius: 12px;
            padding: 25px;
            margin: 35px 0;
            border-left: 4px solid #42b883;
        }}
        .feature-title {{
            color: #2c3e50;
            font-weight: 700;
            margin-bottom: 20px;
            text-align: center;
            font-size: 18px;
        }}
        .feature-item {{
            display: flex;
            align-items: center;
            margin-bottom: 12px;
            color: #5a6c7d;
            font-size: 14px;
        }}
        .feature-icon {{
            color: #42b883;
            margin-right: 12px;
            font-weight: bold;
            min-width: 24px;
        }}
        .warning {{
            background: linear-gradient(135deg, #fff3cd 0%, #ffeaa7 100%);
            border: 1px solid #ffd43b;
            border-radius: 10px;
            padding: 20px;
            margin: 25px 0;
            color: #856404;
            border-left: 4px solid #ffd43b;
        }}
        .warning strong {{
            color: #665600;
        }}
        .footer {{
            background: linear-gradient(135deg, #2c3e50 0%, #34495e 100%);
            color: #bdc3c7;
            padding: 25px;
            text-align: center;
            font-size: 12px;
            line-height: 1.5;
        }}
        .footer a {{
            color: #42b883;
            text-decoration: none;
        }}
        .security-note {{
            background: linear-gradient(135deg, #e3f2fd 0%, #bbdefb 100%);
            border: 1px solid #42b883;
            border-radius: 8px;
            padding: 15px;
            margin: 20px 0;
            text-align: center;
            color: #2c3e50;
            font-size: 13px;
        }}
        .vue-gradient {{
            background: linear-gradient(135deg, #42b883 0%, #35495e 100%);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
            font-weight: 800;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1 class='logo'>🎵 <span class='vue-gradient'>PoGroove</span></h1>
            <p class='tagline'>Tu ecosistema musical de alta fidelidad</p>
        </div>
        
        <div class='content'>
            <h2 class='greeting'>Hola, {username}!</h2>
            
            <div class='message'>
                <p>Estás a un paso de acceder a tu cuenta de <strong>PoGroove</strong>. Usa el siguiente código para completar tu verificación:</p>
            </div>
            
            <div class='otp-container'>
                <div class='otp-label'>Código de Verificación</div>
                <div class='otp-code'>{otpCode}</div>
                <div class='expiry'>⏰ Válido por 10 minutos</div>
            </div>

            <div class='security-note'>
                🔒 <strong>Seguridad:</strong> Este código es personal e intransferible
            </div>
            
            <div class='warning'>
                ⚠️ <strong>Importante:</strong> Nunca compartas este código. El equipo de PoGroove nunca te pedirá tu código de verificación por otros medios.
            </div>
            
            <div class='features'>
                <div class='feature-title'>🎶 Descubre PoGroove</div>
                <div class='feature-item'>
                    <span class='feature-icon'>🎵</span> Reproducción de audio en alta calidad (FLAC, MP3, WAV)
                </div>
                <div class='feature-item'>
                    <span class='feature-icon'>⭐</span> Sistema de reseñas musicales Up High
                </div>
                <div class='feature-item'>
                    <span class='feature-icon'>📊</span> Estadísticas detalladas de escucha
                </div>
                <div class='feature-item'>
                    <span class='feature-icon'>🎛️</span> Ecualizador profesional personalizable
                </div>
                <div class='feature-item'>
                    <span class='feature-icon'>👥</span> Comunidad musical conectada
                </div>
            </div>
            
            <p style='color: #6c757d; font-size: 13px; text-align: center; line-height: 1.6;'>
                Si no solicitaste este código, por favor ignora este mensaje.<br>
                Tu seguridad es nuestra prioridad.
            </p>
        </div>
        
        <div class='footer'>
            <p>© 2024 PoGroove. Todos los derechos reservados.</p>
            <p>Este es un email automático, por favor no respondas a este mensaje.</p>
            <p style='margin-top: 10px; color: #95a5a6;'>
                <a href='#'>Política de Privacidad</a> • <a href='#'>Términos de Servicio</a> • <a href='#'>Soporte</a>
            </p>
        </div>
    </div>
</body>
</html>";
}

private string CreateWelcomeEmailHtml(string username)
{
    return $@"
<!DOCTYPE html>
<html lang='es'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>¡Bienvenido a PoGroove!</title>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #1a1a2e 0%, #16213e 100%);
            margin: 0;
            padding: 20px;
            min-height: 100vh;
        }}
        .container {{
            max-width: 550px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 16px;
            overflow: hidden;
            box-shadow: 0 20px 40px rgba(0,0,0,0.3);
            border: 1px solid #e1e8ed;
        }}
        .header {{
            background: linear-gradient(135deg, #34495e 0%, #2c3e50 100%);
            padding: 40px 30px;
            text-align: center;
            position: relative;
        }}
        .header::before {{
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: linear-gradient(90deg, #42b883 0%, #347474 50%, #35495e 100%);
        }}
        .logo {{
            color: #ffffff;
            font-size: 36px;
            font-weight: 800;
            margin: 0;
            text-shadow: 0 2px 4px rgba(0,0,0,0.3);
        }}
        .tagline {{
            color: #42b883;
            font-size: 16px;
            margin: 10px 0 0 0;
            font-weight: 500;
            letter-spacing: 0.5px;
        }}
        .content {{
            padding: 45px 35px;
            background: #ffffff;
        }}
        .greeting {{
            color: #2c3e50;
            font-size: 32px;
            text-align: center;
            margin-bottom: 25px;
            font-weight: 800;
            background: linear-gradient(135deg, #42b883 0%, #35495e 100%);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
        }}
        .welcome-message {{
            color: #5a6c7d;
            line-height: 1.7;
            text-align: center;
            margin-bottom: 40px;
            font-size: 16px;
        }}
        .highlight {{
            color: #42b883;
            font-weight: 600;
        }}
        .features-grid {{
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
            margin: 45px 0;
        }}
        .feature-card {{
            background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
            border: 2px solid #e9ecef;
            border-radius: 12px;
            padding: 25px 20px;
            text-align: center;
            transition: all 0.3s ease;
            cursor: pointer;
        }}
        .feature-card:hover {{
            transform: translateY(-5px);
            border-color: #42b883;
            box-shadow: 0 10px 25px rgba(66, 184, 131, 0.2);
        }}
        .feature-icon {{
            font-size: 32px;
            margin-bottom: 15px;
            display: block;
        }}
        .feature-title {{
            color: #2c3e50;
            font-weight: 700;
            margin-bottom: 10px;
            font-size: 16px;
        }}
        .feature-desc {{
            color: #6c757d;
            font-size: 13px;
            line-height: 1.5;
        }}
        .cta-section {{
            background: linear-gradient(135deg, #42b883 0%, #35495e 100%);
            border-radius: 15px;
            padding: 35px 30px;
            text-align: center;
            margin: 40px 0;
            color: white;
            position: relative;
            overflow: hidden;
        }}
        .cta-section::before {{
            content: '';
            position: absolute;
            top: -50%;
            left: -50%;
            width: 200%;
            height: 200%;
            background: radial-gradient(circle, rgba(255,255,255,0.1) 0%, rgba(255,255,255,0) 70%);
        }}
        .cta-text {{
            color: white;
            font-size: 22px;
            font-weight: 700;
            margin-bottom: 20px;
            position: relative;
        }}
        .cta-button {{
            background: white;
            color: #2c3e50;
            padding: 14px 35px;
            border-radius: 8px;
            text-decoration: none;
            font-weight: 700;
            display: inline-block;
            transition: all 0.3s ease;
            border: 2px solid transparent;
            position: relative;
        }}
        .cta-button:hover {{
            background: transparent;
            color: white;
            border-color: white;
            transform: translateY(-2px);
        }}
        .footer {{
            background: linear-gradient(135deg, #2c3e50 0%, #34495e 100%);
            color: #bdc3c7;
            padding: 25px;
            text-align: center;
            font-size: 12px;
            line-height: 1.5;
        }}
        .social-links {{
            margin: 15px 0;
        }}
        .social-links a {{
            color: #42b883;
            text-decoration: none;
            margin: 0 10px;
            font-size: 13px;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1 class='logo'>🎵 PoGroove</h1>
            <p class='tagline'>Donde tu música cobra vida</p>
        </div>
        
        <div class='content'>
            <h2 class='greeting'>¡Bienvenido, {username}!</h2>
            
            <div class='welcome-message'>
                <p>Estamos <span class='highlight'>emocionados</span> de tenerte en nuestra comunidad musical. Tu cuenta ha sido creada exitosamente y ya puedes comenzar a explorar todas las funciones que PoGroove tiene para ofrecerte.</p>
            </div>
            
            <div class='features-grid'>
                <div class='feature-card'>
                    <span class='feature-icon'>🎵</span>
                    <div class='feature-title'>Audio HD</div>
                    <div class='feature-desc'>Calidad de estudio para tu biblioteca personal</div>
                </div>
                <div class='feature-card'>
                    <span class='feature-icon'>⭐</span>
                    <div class='feature-title'>Reseñas Up High</div>
                    <div class='feature-desc'>Comparte tu pasión musical</div>
                </div>
                <div class='feature-card'>
                    <span class='feature-icon'>📊</span>
                    <div class='feature-title'>Estadísticas</div>
                    <div class='feature-desc'>Descubre tus patrones de escucha</div>
                </div>
                <div class='feature-card'>
                    <span class='feature-icon'>🎛️</span>
                    <div class='feature-title'>Ecualizador Pro</div>
                    <div class='feature-desc'>Sonido perfecto para tus oídos</div>
                </div>
            </div>
            
            <div class='cta-section'>
                <div class='cta-text'>¡Tu viaje musical comienza ahora!</div>
                <a href='#' class='cta-button'>Comenzar Experiencia</a>
            </div>
            
            <p style='color: #6c757d; text-align: center; font-size: 14px; line-height: 1.6;'>
                ¿Necesitas ayuda? Nuestro equipo de soporte está siempre disponible para asistirte en tu experiencia musical.
            </p>
        </div>
        
        <div class='footer'>
            <p>© 2024 PoGroove. Todos los derechos reservados.</p>
            <div class='social-links'>
                <a href='#'>Twitter</a> • 
                <a href='#'>Instagram</a> • 
                <a href='#'>Discord</a>
            </div>
            <p>Este es un email automático, por favor no respondas a este mensaje.</p>
        </div>
    </div>
</body>
</html>";
}
    }
}