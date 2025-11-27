using Healthcare.Application.DTOs;
using Healthcare.Application.Mappings;
using Healthcare.Application.Queries;
using Healthcare.Domain.Repositories;
using MediatR;

namespace Healthcare.Application.Handlers
{
    public class GetAllPatientsQueryHandler : IRequestHandler<GetAllPatientsQuery, IEnumerable<PatientDto>>
    {
        private readonly IPatientRepository _patientRepository;

        public GetAllPatientsQueryHandler(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<IEnumerable<PatientDto>> Handle(GetAllPatientsQuery request, CancellationToken cancellationToken)
        {
            var patients = await _patientRepository.GetAllAsync();
            return patients.Select(MappingProfile.MapToPatientDto);
        }
    }
}