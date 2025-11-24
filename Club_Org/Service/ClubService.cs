using AutoMapper;
using Club_Org.Models;
using MongoDB.Driver;
using Club_Org.DTO;

namespace Club_Org.Service
{
    public class ClubService
    {
        private readonly IMongoCollection<Club> _clubs;
        private readonly IMapper _mapper;

        public ClubService(IMongoDatabase database, IMapper mapper)
        {
            _clubs = database.GetCollection<Club>("Clubs");
            _mapper = mapper;
        }

        public async Task<List<ClubDto>> GetAllAsync()
        {
            var clubs = await _clubs.Find(_ => true).ToListAsync();
            return _mapper.Map<List<ClubDto>>(clubs);
        }

        public async Task<ClubDto?> GetByIdAsync(Guid id)
        {
            var club = await _clubs.Find(c => c.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<ClubDto?>(club);
        }

        public async Task CreateAsync(ClubDto clubDto)
        {
            var club = _mapper.Map<Club>(clubDto);
            await _clubs.InsertOneAsync(club);
        }

        public async Task UpdateAsync(Guid id, ClubDto updatedClubDto)
        {
            var club = _mapper.Map<Club>(updatedClubDto);
            await _clubs.ReplaceOneAsync(c => c.Id == id, club);
        }
        public async Task DeleteAsync(Guid id) =>
            await _clubs.DeleteOneAsync(c => c.Id == id);
    }
}