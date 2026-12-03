using AutoMapper;
using PieShop.Application.Abstractions;
using PieShop.Application.Models;
using PieShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PieShop.Application.Services
{
    public class PieService : IPieService
    {
        private readonly IPieRepository _repository;
        private readonly IMapper _mapper;

        public PieService(IPieRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PieDto> GetPieAsync(Guid id)
        {
            Pie pie = await _repository.GetPieAsync(id);

            PieDto dto = _mapper.Map<PieDto>(pie);

            return dto;
        }

        public async Task<IEnumerable<PieDto>> GetPiesAsync()
        {
            IEnumerable<Pie> pies = await _repository.GetPiesAsync();

            //pies omzetten naar IEnumerable<PieDto> (met AutoMapper) (betere versie is Mapperly)
            IEnumerable<PieDto> dtos = _mapper.Map<IEnumerable<PieDto>>(pies);

            //Manueel omzetten naar IEnumerable<PieDto>
            //IEnumerable<PieDto> dtos = pies.Select(p => new PieDto
            //{
            //    Id = p.Id,
            //    PieName = p.Name,
            //    Description = p.Description,
            //    ImageUrl = p.ImageUrl,
            //    InStock = p.InStock,
            //    Price = p.Price
            //});

            return dtos;
        }

        public async Task<PieDto> AddPieAsync(Pie pie)
        {
            
        }
    }
}
