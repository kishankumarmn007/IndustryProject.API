using System.Collections.Concurrent;
using IndustryProject.Models;
using IndustryProject.Repositories;

namespace IndustryProject.InMemory
{
    // Simple thread-safe in-memory repository using ConcurrentDictionary
    public class InMemoryEquipmentRepository : IEquipmentRepository
    {
        private readonly ConcurrentDictionary<int, Equipment> _store = new();
        private int _idSequence = 0;

        public InMemoryEquipmentRepository()
        {
            // Optional: seed with sample data
            var sample = new Equipment
            {
                Id = GetNextId(),
                Name = "Sample Pump",
                Type = "Pump",
                Location = "Plant 1",
                Status = "Operational",
                LastUpdated = DateTime.UtcNow
            };
            _store[sample.Id] = sample;
        }

        private int GetNextId() => System.Threading.Interlocked.Increment(ref _idSequence);

        public Task<List<Equipment>> GetAllAsync()
        {
            var list = _store.Values.OrderBy(e => e.Id).ToList();
            return Task.FromResult(list);
        }

        public Task<Equipment?> GetByIdAsync(int id)
        {
            _store.TryGetValue(id, out var equipment);
            return Task.FromResult(equipment);
        }

        public Task<Equipment> AddAsync(Equipment equipment)
        {
            var id = GetNextId();
            equipment.Id = id;
            equipment.LastUpdated = DateTime.UtcNow;
            if (!_store.TryAdd(id, equipment))
            {
                throw new InvalidOperationException("Failed to add equipment to in-memory store.");
            }

            return Task.FromResult(equipment);
        }

        public Task<bool> UpdateAsync(Equipment equipment)
        {
            if (!_store.ContainsKey(equipment.Id))
            {
                return Task.FromResult(false);
            }

            equipment.LastUpdated = DateTime.UtcNow;
            _store[equipment.Id] = equipment;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(Equipment equipment)
        {
            var removed = _store.TryRemove(equipment.Id, out _);
            return Task.FromResult(removed);
        }
    }
}
