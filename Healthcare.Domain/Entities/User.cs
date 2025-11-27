namespace Healthcare.Domain.Entities
{
    public class User : Entity
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Super Admin, Administrator, Doctor, Receptionist, Lab Technician, Patient
        public bool IsActive { get; set; } = true;
        public DateTime? LastLogin { get; set; }
    }
}