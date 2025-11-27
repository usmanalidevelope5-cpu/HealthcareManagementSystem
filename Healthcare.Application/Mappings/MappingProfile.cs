using Healthcare.Application.DTOs;
using Healthcare.Domain.Entities;

namespace Healthcare.Application.Mappings
{
    public static class MappingProfile
    {
        public static PatientDto MapToPatientDto(Patient patient)
        {
            return new PatientDto
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                PhoneNumber = patient.PhoneNumber,
                Email = patient.Email,
                Address = patient.Address,
                City = patient.City,
                State = patient.State,
                ZipCode = patient.ZipCode,
                EmergencyContactName = patient.EmergencyContactName,
                EmergencyContactPhone = patient.EmergencyContactPhone,
                MedicalHistory = patient.MedicalHistory,
                Allergies = patient.Allergies,
                CurrentMedications = patient.CurrentMedications,
                CreatedAt = patient.CreatedAt,
                UpdatedAt = patient.UpdatedAt
            };
        }

        public static Patient MapToPatient(PatientDto patientDto)
        {
            return new Patient
            {
                Id = patientDto.Id,
                FirstName = patientDto.FirstName,
                LastName = patientDto.LastName,
                DateOfBirth = patientDto.DateOfBirth,
                Gender = patientDto.Gender,
                PhoneNumber = patientDto.PhoneNumber,
                Email = patientDto.Email,
                Address = patientDto.Address,
                City = patientDto.City,
                State = patientDto.State,
                ZipCode = patientDto.ZipCode,
                EmergencyContactName = patientDto.EmergencyContactName,
                EmergencyContactPhone = patientDto.EmergencyContactPhone,
                MedicalHistory = patientDto.MedicalHistory,
                Allergies = patientDto.Allergies,
                CurrentMedications = patientDto.CurrentMedications,
                CreatedAt = patientDto.CreatedAt,
                UpdatedAt = patientDto.UpdatedAt
            };
        }

        public static UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                LastLogin = user.LastLogin,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}