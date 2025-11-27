using Healthcare.Application.DTOs;
using Healthcare.Application.Mappings;
using Healthcare.Application.Queries;
using Healthcare.Domain.Repositories;
using MediatR;

namespace Healthcare.Application.Handlers
{
    public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, PatientDto>
    {
        private readonly IPatientRepository _patientRepository;

        public GetPatientByIdQueryHandler(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<PatientDto> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
        {
            var patient = await _patientRepository.GetByIdAsync(request.Id);
            
            if (patient == null)
            {
                return null;
            }
            
            return MappingProfile.MapToPatientDto(patient);
        }
    }
}