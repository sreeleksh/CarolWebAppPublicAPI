using CarolErpPublicWebApp.Contracts;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace CarolErpPublicWebApp.Service
{
    public class JwtUtils : IjwtUtils
    {

        private readonly IConfiguration _config;
        private readonly ILoggerService _logger;
        public JwtUtils(IConfiguration config, ILoggerService logger)
        {
            _config = config;
            _logger = logger;
        }

        public int? ValidateToken(string token)
        {

            if (token == null)
                return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var userId = int.Parse(jwtToken.Claims.First(x => x.Type == "empCode").Value);

            return userId;
        }
    }
}
