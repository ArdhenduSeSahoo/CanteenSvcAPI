namespace CanteenSvcAPI.Models.DTO
{
    public class LoginResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public EmployeeInfoDTO? Employee { get; set; }
    }

    public class EmployeeInfoDTO
    {
        public int Id { get; set; }
        public string EmployeeID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int EmployeeTypeId { get; set; }
        public bool IsActive { get; set; }
    }
}
