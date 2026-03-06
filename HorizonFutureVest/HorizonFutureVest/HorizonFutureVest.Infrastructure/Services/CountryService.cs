using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HorizonFutureVest.Application.DTOs;
using HorizonFutureVest.Application.Interfaces;
using HorizonFutureVest.Domain.Entities;



namespace HorizonFutureVest.Infrastructure.Services

{
    public class CountryService
    {
        private readonly IRepository<Country> _countryRepository;
        private readonly IMapper _mapper;

        public CountryService(IRepository<Country> countryRepository, IMapper mapper)
        {
            _countryRepository = countryRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CountryDto>> GetAllAsync()
        {
            var countries = await _countryRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CountryDto>>(countries);
        }

        public async Task<CountryDto?> GetByIdAsync(int id)
        {
            var country = await _countryRepository.GetByIdAsync(id);
            return _mapper.Map<CountryDto>(country);
        }

        public async Task AddAsync(CountryDto dto)
        {
            var country = _mapper.Map<Country>(dto);
            await _countryRepository.AddAsync(country);
            await _countryRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(CountryDto dto)
        {
            var country = _mapper.Map<Country>(dto);
            _countryRepository.Update(country);
            await _countryRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var country = await _countryRepository.GetByIdAsync(id);
            if (country != null)
            {
                _countryRepository.Remove(country);
                await _countryRepository.SaveChangesAsync();
            }
        }
    }
}

