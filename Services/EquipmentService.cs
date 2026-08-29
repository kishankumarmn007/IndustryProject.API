using IndustryProject.DTO;
using IndustryProject.Models;
using IndustryProject.Repositories;

namespace IndustryProject.Services
{
    public class EquipmentService : IEquipmentService
    {
        private readonly IEquipmentRepository _repository;
        public EquipmentService(IEquipmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EquipmentDto>> GetAllAsync()
        {
            var equipmentList = await _repository.GetAllAsync();
            var equipmentDtoList = equipmentList.Select(e => new EquipmentDto
            {
                Id = e.Id,
                Name = e.Name,
                Type = e.Type,
                Location = e.Location,
                Status = e.Status,
                LastUpdated = e.LastUpdated
            }).ToList();

            return equipmentDtoList;

        }

        public async Task<EquipmentDto?> GetByIdAsync(int id)
        {
            var equipment = await _repository.GetByIdAsync(id);
            var equipmentDto = equipment == null ? null : new EquipmentDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                Type = equipment.Type,
                Location = equipment.Location,
                Status = equipment.Status,
                LastUpdated = equipment.LastUpdated
            };

            return equipmentDto;
        }

        public async Task<EquipmentDto> CreateAsync(CreateEquipmentDto dto)
        {
            var equipment = new Equipment
            {
                Name = dto.Name,
                Type = dto.Type,
                Location = dto.Location,
                Status = dto.Status,
                LastUpdated = DateTime.UtcNow
            };
            var createdEquipment = await _repository.AddAsync(equipment);
            return new EquipmentDto
            {
                Id = createdEquipment.Id,
                Name = createdEquipment.Name,
                Type = createdEquipment.Type,
                Location = createdEquipment.Location,
                Status = createdEquipment.Status,
                LastUpdated = createdEquipment.LastUpdated
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateEquipmentDto dto)
        {
            var equipment = await _repository.GetByIdAsync(id);
            if (equipment == null)
            {
                return false;
            }
            equipment.Name = dto.Name;
            equipment.Type = dto.Type;
            equipment.Location = dto.Location;
            equipment.Status = dto.Status;
            equipment.LastUpdated = DateTime.UtcNow;
            return await _repository.UpdateAsync(equipment);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var equipment = await _repository.GetByIdAsync(id);
            if (equipment == null)
            {
                return false;
            }
            return await _repository.DeleteAsync(equipment);
        }
    }
}
