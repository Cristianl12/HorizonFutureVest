using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HorizonFutureVest.Application.DTOs;
using HorizonFutureVest.Application.Interfaces;
using HorizonFutureVest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using HorizonFutureVest.Persistence;

namespace HorizonFutureVest.Infrastructure.Services

{
    public class CountryIndicatorService
    {
        private readonly ApplicationDbContext _context;
        private readonly IRepository<CountryIndicator> _repo;
        private readonly IMapper _mapper;

        public CountryIndicatorService(ApplicationDbContext context, IRepository<CountryIndicator> repo, IMapper mapper)
        {
            _context = context;
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CountryIndicatorDto>> GetAllAsync()
        {
            var list = await _context.CountryIndicators
                .Include(ci => ci.Country)
                .Include(ci => ci.MacroIndicator)
                .ToListAsync();

            return list.Select(ci => new CountryIndicatorDto
            {
                Id = ci.Id,
                CountryId = ci.CountryId,
                MacroIndicatorId = ci.MacroIndicatorId,
                Year = ci.Year,
                Value = ci.Value,
                CountryName = ci.Country.Name,
                MacroIndicatorName = ci.MacroIndicator.Name
            });
        }

        public async Task AddAsync(CountryIndicatorDto dto)
        {
            bool exists = await _context.CountryIndicators.AnyAsync(ci => ci.CountryId == dto.CountryId && ci.MacroIndicatorId == dto.MacroIndicatorId && ci.Year == dto.Year);
            if (exists)
            {
                throw new InvalidOperationException("Ya existe un registro para este indicador, país y año.");
            }

            var entity = new CountryIndicator
            {
                CountryId = dto.CountryId,
                MacroIndicatorId = dto.MacroIndicatorId,
                Year = dto.Year,
                Value = dto.Value
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
        }

        public async Task<CountryIndicatorDto?> GetByIdAsync(int id)
        {
            var entity = await _context.CountryIndicators
                .Include(ci => ci.Country)
                .Include(ci => ci.MacroIndicator)
                .FirstOrDefaultAsync(ci => ci.Id == id);
            
            if (entity == null) return null;

            return new CountryIndicatorDto
            {
                Id = entity.Id,
                CountryId = entity.CountryId,
                MacroIndicatorId = entity.MacroIndicatorId,
                Year = entity.Year,
                Value = entity.Value,
                CountryName = entity.Country.Name,
                MacroIndicatorName = entity.MacroIndicator.Name
            };
        }

        public async Task UpdateAsync(CountryIndicatorDto dto)
        {
            var entity = await _context.CountryIndicators.FindAsync(dto.Id);
            if (entity == null) throw new KeyNotFoundException("Indicador no encontrado.");
            
            // Revisa si existe duplicado que no sea el registro actual
            bool exists = await _context.CountryIndicators.AnyAsync(ci => ci.CountryId == dto.CountryId && ci.MacroIndicatorId == dto.MacroIndicatorId && ci.Year == dto.Year && ci.Id != dto.Id);
            if (exists)
            {
                throw new InvalidOperationException("Ya existe un registro para este indicador, país y año.");
            }

            entity.CountryId = dto.CountryId;
            entity.MacroIndicatorId = dto.MacroIndicatorId;
            entity.Year = dto.Year;
            entity.Value = dto.Value;

            _repo.Update(entity);
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.CountryIndicators.FindAsync(id);
            if (entity != null)
            {
                _repo.Remove(entity);
                await _repo.SaveChangesAsync();
            }
        }
    }
}
      
        
        

    


