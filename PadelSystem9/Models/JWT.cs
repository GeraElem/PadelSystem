using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Azure.Core;
using BusinessLogic;

namespace Gepeto9.Models
{
    public class JWT
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public IConfiguration _configuration { get; }

        public JWT(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        public string GenerateJwtToken(int username, List<string> roles)
        {
            try
            {
                var user = SeguridadUsuariosAdmin.Login(username);

                var rolId = user.SegRol_Id != null ? user.SegRol_Id.Value.ToString() : "";

                var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Per.Per_Cuil_Doc.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.NameIdentifier, user.Per.Per_Cuil_Doc.ToString()),
                    new Claim("SegUsuId",user.SegUsu_Id.ToString()),
                    new Claim("SegRolId",rolId)
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Convert.ToString(_configuration.GetValue<string>("config:JwtKey"))));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var expires = DateTime.Now.AddMinutes(Convert.ToDouble(Convert.ToString(_configuration.GetValue<string>("config:JwtExpireMinutes"))));

                var token = new JwtSecurityToken(
                    Convert.ToString(_configuration.GetValue<string>("config:JwtIssuer")),
                        Convert.ToString(_configuration.GetValue<string>("config:JwtAudience")),
                            claims,
                            expires: expires,
                            signingCredentials: creds
                        );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {

                throw new Exception("Problema al generar el token. " + ex.Message + " .Inner exception: " + ex.InnerException?.Message);
            }


        }

        /**
         * <summary> Obtiene el valor que se almacenó el token a partir del tipo, si no existe devuelve 0. El valor que se guardó debe ser int. </summary>
         */
        public int GetValorToken(string tipo)
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            var jwt = request.Cookies["JWTToken"];
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtTokenDecodificado = tokenHandler.ReadJwtToken(jwt);

            var claim = jwtTokenDecodificado.Claims.Where(x => x.Type == tipo).FirstOrDefault();
            if (claim != null)
                return int.Parse(claim.Value);
            else
                return 0;
        }

        public void RefrescarToken(string value)
        {
            try
            {
                var response = _httpContextAccessor.HttpContext?.Response;
                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.ReadJwtToken(value);

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Convert.ToString(_configuration.GetValue<string>("config:JwtKey"))));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                // Crear un nuevo token con el mismo contenido pero con un tiempo de expiración actualizado
                var securityTokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(token.Claims),
                    Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration.GetValue<string>("config:JwtExpireMinutes"))),
                    SigningCredentials = creds
                };
                var nuevoToken = tokenHandler.CreateToken(securityTokenDescriptor);
                var tokenString = tokenHandler.WriteToken(nuevoToken);
                // Reemplazar el token existente con el nuevo token
                var cookieOptions = new CookieOptions()
                {
                    HttpOnly = true,
                    Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration.GetValue<string>("config:JwtExpireMinutes")))
                };
                //HttpContext.Current.Response.Cookies.Add(new HttpCookie("JWTToken", tokenString)
                //{
                //    Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(Configuration.GetValue<string>("config:JwtExpireMinutes"))),
                //    HttpOnly = true,
                //    //Secure=true,
                //});
                response.Cookies.Append("JWTToken", tokenString, cookieOptions);
            }
            catch (Exception ex)
            {
                throw new Exception("Problema al refrescar el token. " + ex.Message + " .Inner exception: " + ex.InnerException?.Message);
            }
        }

        // Validate the token
        public string ValidateToken(string token)
        {
            try
            {
                if (token == null)
                    return null;

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(Convert.ToString(_configuration.GetValue<string>("config:JwtKey")));
                try
                {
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
                    var jti = jwtToken.Claims.First(claim => claim.Type == "jti").Value;
                    var userName = jwtToken.Claims.First(sub => sub.Type == "sub").Value;

                    // return user id from JWT token if validation successful
                    return userName;
                }
                catch
                {
                    // return null if validation fails
                    return null;
                }
            }
            catch (Exception ex)
            {

                throw new Exception("Problema al validar el token. " + ex.Message);
            }

        }
    }
}
