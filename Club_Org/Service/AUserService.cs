using Club_Org.Entities;
using Club_Org.Repositories;

namespace Club_Org.Service
{
    public interface IAUserService
    {
        Task CreateAsync(AUser todoItem);
        Task<List<AUser>> GetAsync();
        Task<AUser?> GetByEmailAsync(string email);
        Task<AUser> GetAsync(string id);
        Task UpdateAsync(AUser todoItem);
        Task DeleteAsync(string id);
    }
    public class AUserService : IAUserService
    {
        private readonly IUserRepository _userRepository;

        public AUserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task CreateAsync(AUser user) => await _userRepository.CreateAsync(user);
        public async Task DeleteAsync(string id) => await _userRepository.DeleteAsync(id);
        public async Task<List<AUser>> GetAsync() => await _userRepository.GetAsync();
        public async Task<AUser?> GetByEmailAsync(string email) => await _userRepository.GetByEmailAsync(email);
        public async Task<AUser> GetAsync(string id) => await _userRepository.GetAsync(id);
        public async Task UpdateAsync(AUser user) => await _userRepository.UpdateAsync(user);
    }
}
