using Healthcare.Application.Commands;
using Healthcare.Domain.Repositories;
using MediatR;

namespace Healthcare.Application.Handlers
{
    public class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand, bool>
    {
        private readonly IPatientRepository _patientRepository;

        public DeletePatientCommandHandler(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<bool> Handle(DeletePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _patientRepository.GetByIdAsync(request.Id);
            
            if (patient == null)
            {
                return false;
            }

            return await _patientRepository.DeleteAsync(patient);
        }
    }
}