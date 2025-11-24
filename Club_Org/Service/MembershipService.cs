using AutoMapper;
using Club_Org.Models;
using Club_Org.DTOs;
using MongoDB.Driver;
namespace Club_Org.Service
{
    public class MembershipService
    {
        private readonly IMongoCollection<Membership> _memberships;
        private readonly IMapper _mapper;

        public MembershipService(IMongoDatabase database, IMapper mapper)
        {
            _memberships = database.GetCollection<Membership>("Memberships");
            _mapper = mapper;
        }

        public async Task<List<MembershipDto>> GetAllAsync()
        {
            var memberships = await _memberships.Find(_ => true).ToListAsync();
            return _mapper.Map<List<MembershipDto>>(memberships);
        }

        public async Task<MembershipDto?> GetByIdAsync(Guid id)
        {
            var membership = await _memberships.Find(m => m.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<MembershipDto?>(membership);
        }

        public async Task CreateAsync(MembershipDto membershipDto)
        {
            var membership = _mapper.Map<Membership>(membershipDto);
            await _memberships.InsertOneAsync(membership);
        }

        public async Task UpdateAsync(Guid id, MembershipDto updatedMembershipDto)
        {
            var membership = _mapper.Map<Membership>(updatedMembershipDto);
            await _memberships.ReplaceOneAsync(m => m.Id == id, membership);
        }

        public async Task DeleteAsync(Guid id) =>
            await _memberships.DeleteOneAsync(m => m.Id == id);
    }
}
