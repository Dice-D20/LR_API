using AutoMapper;
using Club_Org.Models;
using MongoDB.Driver;
using Club_Org.DTO;
namespace Club_Org.Service
{
    public class CategoryService
    {
        private readonly IMongoCollection<Category> _categories;
        private readonly IMapper _mapper;

        public CategoryService(IMongoDatabase database, IMapper mapper)
        {
            _categories = database.GetCollection<Category>("Categories");
            _mapper = mapper;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _categories.Find(_ => true).ToListAsync();
            return _mapper.Map<List<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetByIdAsync(Guid id)
        {
            var category = await _categories.Find(c => c.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<CategoryDto?>(category);
        }

        public async Task CreateAsync(CategoryDto categoryDto)
        {
            var category = _mapper.Map<Category>(categoryDto);
            await _categories.InsertOneAsync(category);
        }

        public async Task UpdateAsync(Guid id, CategoryDto updatedCategoryDto)
        {
            var category = _mapper.Map<Category>(updatedCategoryDto);
            await _categories.ReplaceOneAsync(c => c.Id == id, category);
        }

        public async Task DeleteAsync(Guid id) =>
            await _categories.DeleteOneAsync(c => c.Id == id);
    }
}