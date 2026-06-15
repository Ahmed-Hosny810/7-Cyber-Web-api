using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce_CleanArch.MiddleWares
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtMiddleware> _logger;

        public JwtMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<JwtMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var token = ExtractToken(context);

            if (!string.IsNullOrEmpty(token))
            {
                await ValidateToken(context, token);
            }

            await _next(context);
        }

        private string? ExtractToken(HttpContext context)
        {
            
            if (context.Request.Headers.ContainsKey("Authorization"))
            {
                var authHeader = context.Request.Headers["Authorization"].ToString();
                if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    return authHeader.Substring("Bearer ".Length).Trim();
                }
            }

            // Fallback to cookie
            if (context.Request.Cookies.TryGetValue("authToken", out var cookieToken))
            {
                return cookieToken;
            }

            return null;
        }

        private async Task ValidateToken(HttpContext context, string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidAudience = _configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"] ??
                        throw new InvalidOperationException("JWT SecretKey not configured")))
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

                // Set the user context
                context.User = principal;

                var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                _logger.LogDebug("JWT token validated successfully for user: {UserId}", userId);
            }
            catch (SecurityTokenExpiredException ex)
            {
                _logger.LogWarning("Expired JWT token: {Message}", ex.Message);
                // Don't set user context - let the request proceed as anonymous
            }
            catch (SecurityTokenException ex)
            {
                _logger.LogWarning("Invalid JWT token: {Message}", ex.Message);
                // Don't set user context - let the request proceed as anonymous
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error validating JWT token");
                // Don't set user context - let the request proceed as anonymous
            }
        }
    }

  
}