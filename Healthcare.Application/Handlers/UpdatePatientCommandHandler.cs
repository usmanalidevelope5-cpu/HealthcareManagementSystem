using Healthcare.Application.Commands;
using Healthcare.Application.DTOs;
using Healthcare.Application.Mappings;
using Healthcare.Domain.Repositories;
using MediatR;

namespace Healthcare.Application.Handlers
{
    public class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, PatientDto>
    {
        private readonly IPatientRepository _patientRepository;

        public UpdatePatientCommandHandler(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<PatientDto> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _patientRepository.GetByIdAsync(request.Id);
            
            if (patient == null)
            {
                throw new KeyNotFoundException($"Patient with ID {request.Id} not found.");
            }

            patient.FirstName = request.FirstName;
            patient.LastName = request.LastName;
            patient.DateOfBirth = request.DateOfBirth;
            patient.Gender = request.Gender;
            patient.PhoneNumber = request.PhoneNumber;
            patient.Email = request.Email;
            patient.Address = request.Address;
            patient.City = request.City;
            patient.State = request.State;
            patient.ZipCode = request.ZipCode;
            patient.EmergencyContactName = request.EmergencyContactName;
            patient.EmergencyContactPhone = request.EmergencyContactPhone;
            patient.MedicalHistory = request.MedicalHistory;
            patient.Allergies = request.Allergies;
            patient.CurrentMedications = request.CurrentMedications;
            patient.UpdatedAt = DateTime.UtcNow;

            var updatedPatient = await _patientRepository.UpdateAsync(patient);
            return MappingProfile.MapToPatientDto(updatedPatient);
        }
    }
}