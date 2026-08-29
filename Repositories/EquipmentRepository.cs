using IndustryProject.Data;
using IndustryProject.Models;
using Microsoft.EntityFrameworkCore;

namespace IndustryProject.Repositories
{
    public class EquipmentRepository : IEquipmentRepository
    {
        private readonly AppDbContext _context;
        public EquipmentRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Equipment>> GetAllAsync()
        {
            return await _context.Equipment.AsNoTracking().ToListAsync();
        }

        public async Task<Equipment?> GetByIdAsync(int id)
        {
            return await _context.Equipment.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Equipment> AddAsync(Equipment equipment)
        {
            await _context.Equipment.AddAsync(equipment);
            await _context.SaveChangesAsync();
            return equipment;
        }

        public async Task<bool> UpdateAsync(Equipment equipment)
        {
            _context.Equipment.Update(equipment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Equipment equipment)
        {
            _context.Equipment.Remove(equipment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
