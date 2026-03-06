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

        /*
   public async Task AddAsync(CountryIndicatorDto dto)
   {
       var entity = _mapper.Map<CountryIndicator>(dto);
       await _repo.AddAsync(entity);
       await _repo.SaveChangesAsync();
   }
       */
        public async Task AddAsync(CountryIndicatorDto dto)
        {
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
    }
}
      
        
        

    


