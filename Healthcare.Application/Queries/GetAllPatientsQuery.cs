using Healthcare.Application.DTOs;
using MediatR;

namespace Healthcare.Application.Queries
{
    public class GetAllPatientsQuery : IRequest<IEnumerable<PatientDto>>
    {
    }
}