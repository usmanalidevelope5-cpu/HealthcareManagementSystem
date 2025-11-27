using Healthcare.Application.DTOs;
using MediatR;

namespace Healthcare.Application.Queries
{
    public class GetPatientByIdQuery : IRequest<PatientDto>
    {
        public int Id { get; set; }
    }
}