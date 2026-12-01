using System.ComponentModel.DataAnnotations;

namespace CanteenSvcAPI.Models.DTO
{
    public class LoginRequestDTO
    {
        [Required]
        public string EmployeeID { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

    }
    public class LoginRequestFromCommitteeMemberDTO
    {
        [Required]
        public string EmployeeID { get; set; } = string.Empty;

        [Required]
        public string EmployeeName { get; set; } = string.Empty;
        [Required]
        public string EmployeeEmail { get; set; } = string.Empty;
    }
}
