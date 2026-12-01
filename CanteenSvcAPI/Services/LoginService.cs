using CanteenSvcAPI.CanteenRepository.Contexts;
using CanteenSvcAPI.CanteenRepository.Models;
using CanteenSvcAPI.Models;
using CanteenSvcAPI.Models.DTO;
using CanteenSvcAPI.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;


namespace CanteenSvcAPI.Services
{
    public class LoginService
    {
        private readonly CanteenManageDBContext canteenManageContext;
        private readonly AppConfigProvider appConfigProvider;
        public LoginService(CanteenManageDBContext canteenManageContext, AppConfigProvider appConfigProvider)
        {
            this.canteenManageContext = canteenManageContext;
            this.appConfigProvider = appConfigProvider;
        }



        /// <summary>
        /// usertype 3 for employee login and usertype 2 for vendor login and usertype 4 for committee member login
        /// </summary>
        /// <param name="EmployeeID"></param>
        /// <param name="Password"></param>
        /// <param name="Token"></param>
        /// <param name="UserType"></param>
        /// <returns></returns>
        public async Task<LoginResponseDTO> userLogin(string EmployeeID, string Password, string Token, string EmployeeName, string EmployeeEmail, int UserType)
        {
            if (UserType == CustomDataConstants.RoleCanteenEmployeeInt && (string.IsNullOrEmpty(EmployeeID) || string.IsNullOrEmpty(Password)))
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "EmployeeID and Password are required"
                };
            }
            if (UserType == CustomDataConstants.RoleEmployeeInt && string.IsNullOrEmpty(Token))
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Token is required for portal login"
                };
            }
            Employee? employee = null;
            if (UserType == CustomDataConstants.RoleEmployeeInt)
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(Token);
                var empEmail = "";
                var empname = "";
                var empid = "";
                var email = jwtToken.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
                if (!string.IsNullOrWhiteSpace(email))
                {
                    empEmail = email;
                }
                var name = jwtToken.Claims.FirstOrDefault(c => c.Type == "name")?.Value;
                if (!string.IsNullOrWhiteSpace(name))
                {
                    empname = name;
                }
                var userId = jwtToken.Claims.FirstOrDefault(c => c.Type == "description")?.Value;
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    empid = userId;
                }

                employee = await GetOrAddEmployee(empid, empname, empEmail);
            }
            else if (UserType == CustomDataConstants.RoleCanteenEmployeeInt)
            {
                employee = IsValidUser(EmployeeID, Password);
            }
            else if (UserType == CustomDataConstants.RoleCommitteeMemberInt)
            {
                employee = await GetOrAddEmployee(EmployeeID, EmployeeName, EmployeeEmail);
            }

            if (employee == null || employee.IsActive != true)
            {

                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Invalid credentials or inactive account"
                };
            }

            // Generate JWT token with claims
            var expirationTime = DateTime.UtcNow.AddHours(1); // Set token expiration time
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                new Claim(ClaimTypes.Name, employee.Name),
                new Claim("EmployeeID", employee.EmployeeID),
                new Claim(ClaimTypes.Email, employee.Email ?? ""),
                new Claim(ClaimTypes.Role, UserType.ToString()??""),
                new Claim("IsActive", employee.IsActive.ToString()??"false")
            };

            var jwttoken = GenerateJSONWebToken(claims, expirationTime);

            //_logger.LogInformation("User logged in successfully: {EmployeeID}", employee.EmployeeID);

            return new LoginResponseDTO
            {
                Success = true,
                Message = "Login successful",
                Token = jwttoken,
                ExpiresAt = expirationTime,
                Employee = new EmployeeInfoDTO
                {
                    Id = employee.Id,
                    EmployeeID = employee.EmployeeID,
                    Name = employee.Name,
                    Email = employee.Email ?? "",
                    EmployeeTypeId = UserType,
                    IsActive = employee.IsActive ?? false
                }
            };
        }


        public Employee IsValidUser(string userId, string password)
        {
            var userFound = canteenManageContext.Employees
                .Where(e =>
                e.EmployeeID.ToLower() == userId.ToLower()
                && e.Password == password
                )
                .FirstOrDefault();

            return userFound;
        }
        public async Task<Employee> GetOrAddEmployee(string userId, string name, string EmployEmail)
        {
            Employee? userFound = null;
            userFound = await canteenManageContext.Employees
                .Where(e =>
                e.EmployeeID.ToLower() == userId.ToLower()
                //&& e.Password == password
                )
                .FirstOrDefaultAsync();
            if (userFound == null)
            {
                Employee employee = new Employee()
                {
                    EmployeeID = userId,
                    Name = name,
                    IsActive = true,
                    EmployeeTypeId = (int)EmployTypeEnum.Employee,
                    Password = "",
                    Email = EmployEmail,
                    PhoneNumber = "",
                    IsLogin = false

                };
                canteenManageContext.Employees.Add(employee);
                await canteenManageContext.SaveChangesAsync();
                userFound = employee;
            }
            else
            {
                if (userFound.Name != name)
                {
                    userFound.Name = name;
                    canteenManageContext.Employees.Update(userFound);
                    await canteenManageContext.SaveChangesAsync();

                }
            }

            return userFound;
        }

        public string GenerateJSONWebToken(List<Claim> claims, DateTime expiresDateTime)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appConfigProvider.GetSecretKey() ?? CustomDataConstants.DefaultSecret));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = new JwtSecurityToken(
                issuer: appConfigProvider.GetTokenIssuer(),
                audience: appConfigProvider.GetTokenAudience(),

                expires: expiresDateTime,
                claims: claims,
                signingCredentials: credentials
                );
            var tokenDescriptor = new SecurityTokenDescriptor
            {

                Issuer = appConfigProvider.GetTokenIssuer(),
                Audience = appConfigProvider.GetTokenAudience(),
                Subject = new ClaimsIdentity(claims),
                IssuedAt = DateTime.Now,
                Expires = expiresDateTime,
                SigningCredentials = credentials
            };
            var tokens = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(tokens);
        }
        public bool ValidateJSONWebToken(string token)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appConfigProvider.GetSecretKey() ?? CustomDataConstants.DefaultSecret));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            TokenValidationParameters validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = appConfigProvider.GetTokenIssuer(),
                ValidAudience = appConfigProvider.GetTokenAudience(),
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = securityKey
            };
            try
            {
                JwtSecurityToken jwt;
                var tokenHandler = new JwtSecurityTokenHandler();
                tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                jwt = (JwtSecurityToken)validatedToken;

                return true;
            }
            catch (Exception ex)
            {
                // Log the reason why the token is not valid
                return false;
            }
            return false;
        }

        public async Task LoginUpdateEmployee(string employee_e_id)
        {
            canteenManageContext.Employees.Where(e => e.EmployeeID == employee_e_id)
                .ExecuteUpdate(e => e.SetProperty(x => x.IsLogin, true));
        }
        public async Task LogOutUpdateEmployee(string employee_e_id)
        {
            canteenManageContext.Employees.Where(e => e.EmployeeID == employee_e_id)
                .ExecuteUpdate(e => e.SetProperty(x => x.IsLogin, false));
        }

    }
}
