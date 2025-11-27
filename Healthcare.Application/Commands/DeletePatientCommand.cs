using MediatR;

namespace Healthcare.Application.Commands
{
    public class DeletePatientCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}