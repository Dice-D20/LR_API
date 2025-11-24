using Club_Org.Entities;
using Club_Org.Models;
using MongoDB.Driver;

namespace Club_Org.Repositories
{
    public interface IUserRepository
    {
        Task CreateAsync(AUser user);
        Task<List<AUser>> GetAsync();
        Task<AUser?> GetByEmailAsync(string email);
        Task<AUser> GetAsync(string id);
        Task UpdateAsync(AUser user);
        Task DeleteAsync(string id);
    }


    public class UserRepository : IUserRepository
    {
        private IMongoCollection<AUser> _collection;

        public UserRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<AUser>("AUsers");
        }
        public async Task<AUser> GetAsync(string id) => await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        public async Task<AUser?> GetByEmailAsync(string email)
            => await _collection.Find(u => u.Email == email).FirstOrDefaultAsync();
        public async Task<List<AUser>> GetAsync() => await _collection.Find(x => true).ToListAsync();
        public async Task CreateAsync(AUser user) => await _collection.InsertOneAsync(user);
        public async Task DeleteAsync(string id) => await _collection.DeleteOneAsync(x => x.Id == id);
        public async Task UpdateAsync(AUser user) => await _collection.ReplaceOneAsync(x => x.Id == user.Id, user);
    }
}
