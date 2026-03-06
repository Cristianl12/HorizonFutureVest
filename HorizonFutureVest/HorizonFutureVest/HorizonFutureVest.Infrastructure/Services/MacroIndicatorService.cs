using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HorizonFutureVest.Application.DTOs;
using HorizonFutureVest.Application.Interfaces;
using HorizonFutureVest.Domain.Entities;
using HorizonFutureVest.Persistence;
using Microsoft.EntityFrameworkCore;


namespace HorizonFutureVest.Infrastructure.Services

{
    public class MacroIndicatorService
    {
        private readonly IRepository<MacroIndicator> _repo;
        private readonly IMapper _mapper;

        public MacroIndicatorService(IRepository<MacroIndicator> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MacroIndicatorDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<MacroIndicatorDto>>(data);
        }

        public async Task<MacroIndicatorDto?> GetByIdAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            return _mapper.Map<MacroIndicatorDto>(item);
        }

        public async Task AddAsync(MacroIndicatorDto dto)
        {
            var entity = _mapper.Map<MacroIndicator>(dto);
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
        }

        public async Task UpdateAsync(MacroIndicatorDto dto)
        {
            var entity = _mapper.Map<MacroIndicator>(dto);
            _repo.Update(entity);
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity != null)
            {
                _repo.Remove(entity);
                await _repo.SaveChangesAsync();
            }
        }
    }
}
