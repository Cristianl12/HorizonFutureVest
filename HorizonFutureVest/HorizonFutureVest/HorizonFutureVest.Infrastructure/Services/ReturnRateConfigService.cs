using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

using global::HorizonFutureVest.Application.DTOs;
using global::HorizonFutureVest.Application.Interfaces;
using global::HorizonFutureVest.Domain.Entities;
using HorizonFutureVest.Application.DTOs;
using HorizonFutureVest.Application.Interfaces;
using HorizonFutureVest.Domain.Entities;

namespace HorizonFutureVest.Infrastructure.Services

{
    public class ReturnRateConfigService
    {
        private readonly IRepository<ReturnRateConfig> _repo;
        private readonly IMapper _mapper;

        public ReturnRateConfigService(IRepository<ReturnRateConfig> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ReturnRateConfigDto?> GetConfigAsync()
        {
            var config = (await _repo.GetAllAsync()).FirstOrDefault();
            return config == null ? null : _mapper.Map<ReturnRateConfigDto>(config);
        }

        public async Task SaveAsync(ReturnRateConfigDto dto)
        {
            var existing = (await _repo.GetAllAsync()).FirstOrDefault();
            if (existing == null)
            {
                var entity = _mapper.Map<ReturnRateConfig>(dto);
                await _repo.AddAsync(entity);
            }
            else
            {
                existing.MinRate = dto.MinRate;
                existing.MaxRate = dto.MaxRate;
                _repo.Update(existing);
            }

            await _repo.SaveChangesAsync();
        }
    }
}

