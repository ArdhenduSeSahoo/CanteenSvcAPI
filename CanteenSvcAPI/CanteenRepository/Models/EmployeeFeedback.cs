using System.ComponentModel.DataAnnotations;

namespace CanteenSvcAPI.CanteenRepository.Models
{
    public class EmployeeFeedback
    {
        public int Id { get; set; }
        [Required]
        [StringLength(5000)]
        public string Message { get; set; }


        public string Name { get; set; }
        public string Email { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
