using AutoMapper;
using Club_Org.Models;
using MongoDB.Driver;
using Club_Org.DTO;

namespace Club_Org.Service
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;
        private readonly IMapper _mapper;

        public UserService(IMongoDatabase database, IMapper mapper)
        {
            _users = database.GetCollection<User>("Users");
            _mapper = mapper;
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _users.Find(_ => true).ToListAsync();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<UserDto?> GetByIdAsync(Guid id)
        {
            var user = await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<UserDto?>(user);
        }

        public async Task CreateAsync(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _users.InsertOneAsync(user);
        }

        public async Task UpdateAsync(Guid id, UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _users.ReplaceOneAsync(u => u.Id == id, user);
        }

        public async Task DeleteAsync(Guid id) =>
            await _users.DeleteOneAsync(u => u.Id == id);
    }
}
