using Healthcare.Domain.Entities;

namespace Healthcare.Domain.Repositories
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<Patient?> GetByPhoneNumberAsync(string phoneNumber);
        Task<Patient?> GetByEmailAsync(string email);
        Task<IEnumerable<Patient>> SearchByNameAsync(string name);
    }
}