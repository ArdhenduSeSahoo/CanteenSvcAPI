namespace CanteenSvcAPI.Controllers
{
    using CanteenSvcAPI.CanteenRepository.Models;
    using CanteenSvcAPI.Models.DTO;
    using CanteenSvcAPI.Services;
    using CanteenSvcAPI.Utility;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;

    /// <summary>
    /// Defines the <see cref="AuthController" />
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        /// <summary>
        /// Defines the _loginService
        /// </summary>
        private readonly LoginService _loginService;

        /// <summary>
        /// Defines the _logger
        /// </summary>
        private readonly ILogger<AuthController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        /// <param name="loginService">The loginService<see cref="LoginService"/></param>
        /// <param name="logger">The logger<see cref="ILogger{AuthController}"/></param>
        public AuthController(LoginService loginService, ILogger<AuthController> logger)
        {
            _loginService = loginService;
            _logger = logger;
        }

        /// <summary>
        /// Login endpoint for JWT token generation
        /// </summary>
        /// <param name="loginRequest">Employee credentials</param>
        /// <returns>JWT token and employee information</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new LoginResponseDTO
                    {
                        Success = false,
                        Message = "Invalid request data"
                    });
                }

                Employee? employee = null;
                employee = _loginService.IsValidUser(loginRequest.EmployeeID, loginRequest.Password);
                if (employee == null || employee.IsActive != true)
                {
                    return Ok(new LoginResponseDTO
                    {
                        Success = false,
                        Message = "Invalid credentials or inactive account"
                    });
                }
                var expirationTime = DateTime.UtcNow.AddHours(1); // Set token expiration time
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                    new Claim(ClaimTypes.Name, employee.Name),
                    new Claim("EmployeeID", employee.EmployeeID),
                    new Claim(ClaimTypes.Email, employee.Email ?? ""),
                    new Claim(ClaimTypes.Role, employee.EmployeeTypeId.ToString()??""),
                    new Claim("IsActive", employee.IsActive.ToString()??"false")
                };

                var jwttoken = _loginService.GenerateJSONWebToken(claims, expirationTime);

                //_logger.LogInformation("User logged in successfully: {EmployeeID}", employee.EmployeeID);

                return Ok(new LoginResponseDTO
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
                        EmployeeTypeId = employee.EmployeeTypeId ?? 0,
                        IsActive = employee.IsActive ?? false
                    }
                });

                //var loginResult = await userLogin(EmployeeID: loginRequest.EmployeeID, Password: loginRequest.Password, Token: "", EmployeeName: "", EmployeeEmail: "", UserType: CustomDataConstants.RoleCanteenEmployeeInt);
                //return Ok(loginResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for employee: {EmployeeID}", loginRequest.EmployeeID);
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = "An error occurred during login"
                });
            }
        }

        /// <summary>
        /// The PortalLogin
        /// </summary>
        /// <param name="token">The token<see cref="string"/></param>
        /// <returns>The <see cref="Task"/></returns>
        [HttpGet("PortalLogin")]
        public async Task<IActionResult> PortalLogin(string token)
        {
            try
            {
                //var loginResult = await userLogin();
                var loginResult = await userLogin(EmployeeID: "", Password: "", Token: token, EmployeeName: "", EmployeeEmail: "", UserType: CustomDataConstants.RoleEmployeeInt);
                //loginResult.Success = false;
                return Ok(loginResult);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error during portal login with token: {Token}", token);
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = "An error occurred during login"
                });
            }

        }

        /// <summary>
        /// The PortalLogin
        /// </summary>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="userRole">The user role<see cref="int"/></param>
        /// <returns>The <see cref="Task"/></returns>
        [HttpGet("PortalLoginChangeRole")]
        public async Task<IActionResult> PortalLoginChangeRole(string CommitteeMemberToken)
        {
            try
            {
                LoginResponseDTO loginResponseDTO = await userLogin(EmployeeID: "", Password: "", Token: CommitteeMemberToken, EmployeeName: "", EmployeeEmail: "", UserType: CustomDataConstants.RoleEmployeeInt);
                //loginResponseDTO.Success = false;
                return Ok(loginResponseDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = "An error occurred during login"
                });
            }

        }


        /// <summary>
        /// usertype 3 for employee login and usertype 2 for vendor login and usertype 4 for committee member login
        /// </summary>
        /// <param name="EmployeeID"></param>
        /// <param name="Password"></param>
        /// <param name="Token"></param>
        /// <param name="UserType"></param>
        /// <returns></returns>
        private async Task<LoginResponseDTO> userLogin(string EmployeeID, string Password, string Token, string EmployeeName, string EmployeeEmail, int UserType)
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
            try
            {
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
                    // if token is came from committee member portal then we will check email and name from token as we labeled it.
                    if (string.IsNullOrEmpty(empid) || string.IsNullOrEmpty(empname))
                    {
                        empEmail = jwtToken.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
                        empname = jwtToken.Claims.FirstOrDefault(c => c.Type == "unique_name")?.Value;
                        empid = jwtToken.Claims.FirstOrDefault(c => c.Type == "EmployeeID")?.Value;
                    }

                    if (string.IsNullOrEmpty(empid) && string.IsNullOrEmpty(empname) && string.IsNullOrEmpty(empEmail))
                    {
                        employee = null;
                    }
                    else
                    {
                        employee = await _loginService.GetOrAddEmployee(empid, empname, empEmail);
                    }

                }
                else if (UserType == CustomDataConstants.RoleCanteenEmployeeInt)
                {
                    employee = _loginService.IsValidUser(EmployeeID, Password);
                }
                else if (UserType == CustomDataConstants.RoleCommitteeMemberInt)
                {
                    employee = await _loginService.GetOrAddEmployee(EmployeeID, EmployeeName, EmployeeEmail);
                }

                if (employee == null || employee.IsActive != true)
                {

                    return new LoginResponseDTO
                    {
                        Success = false,
                        Message = "Invalid credentials or inactive account"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user login for EmployeeID: {EmployeeID}, UserType: {UserType}", EmployeeID, UserType);
            }
            try
            {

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

                var jwttoken = _loginService.GenerateJSONWebToken(claims, expirationTime);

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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating JWT token for EmployeeID: {EmployeeID}, UserType: {UserType}", EmployeeID, UserType);
            }

            return new LoginResponseDTO
            {
                Success = false,
                Message = "Server internal error."
            };
        }



        /// <summary>
        /// Logout endpoint
        /// </summary>
        /// <returns>Logout confirmation</returns>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var employeeIdClaim = User.FindFirst("EmployeeID")?.Value;

                if (string.IsNullOrEmpty(employeeIdClaim))
                {
                    return BadRequest(new { success = false, message = "Invalid token" });
                }

                await _loginService.LogOutUpdateEmployee(employeeIdClaim);

                _logger.LogInformation("User logged out successfully: {EmployeeID}", employeeIdClaim);

                return Ok(new { success = true, message = "Logout successful" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new { success = false, message = "An error occurred during logout" });
            }
        }

        /// <summary>
        /// Validate token endpoint
        /// </summary>
        /// <returns>Token validation result</returns>
        [HttpGet("validate")]
        [Authorize]
        public IActionResult ValidateToken()
        {
            try
            {
                var employeeIdClaim = User.FindFirst("EmployeeID")?.Value;
                var nameClaim = User.FindFirst(ClaimTypes.Name)?.Value;

                return Ok(new
                {
                    success = true,
                    message = "Token is valid",
                    employeeID = employeeIdClaim,
                    name = nameClaim
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating token");
                return StatusCode(500, new { success = false, message = "Token validation error" });
            }
        }

        /// <summary>
        /// Get current user information from token
        /// </summary>
        /// <returns>Current user details</returns>
        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employeeId = User.FindFirst("EmployeeID")?.Value;
                var name = User.FindFirst(ClaimTypes.Name)?.Value;
                var email = User.FindFirst(ClaimTypes.Email)?.Value;
                var role = User.FindFirst(ClaimTypes.Role)?.Value;

                return Ok(new
                {
                    success = true,
                    user = new
                    {
                        id = userId,
                        employeeID = employeeId,
                        name = name,
                        email = email,
                        role = role
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user");
                return StatusCode(500, new { success = false, message = "Error retrieving user information" });
            }
        }
    }
}
