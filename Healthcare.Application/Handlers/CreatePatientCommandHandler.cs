using Healthcare.Application.Commands;
using Healthcare.Application.DTOs;
using Healthcare.Application.Mappings;
using Healthcare.Domain.Repositories;
using MediatR;

namespace Healthcare.Application.Handlers
{
    public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, PatientDto>
    {
        private readonly IPatientRepository _patientRepository;

        public CreatePatientCommandHandler(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<PatientDto> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = new Healthcare.Domain.Entities.Patient
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                Address = request.Address,
                City = request.City,
                State = request.State,
                ZipCode = request.ZipCode,
                EmergencyContactName = request.EmergencyContactName,
                EmergencyContactPhone = request.EmergencyContactPhone,
                MedicalHistory = request.MedicalHistory,
                Allergies = request.Allergies,
                CurrentMedications = request.CurrentMedications
            };

            var createdPatient = await _patientRepository.AddAsync(patient);
            return MappingProfile.MapToPatientDto(createdPatient);
        }
    }
}