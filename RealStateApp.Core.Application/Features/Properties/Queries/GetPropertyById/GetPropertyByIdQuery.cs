using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RealStateApp.Core.Application.Dtos.Property;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Helpers;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Application.Interfaces.Services.Account;
using System.Net;

namespace RealStateApp.Core.Application.Features.Properties.Queries.GetPropertyById
{
    /// <summary>
    /// Obtener propiedad por id
    /// </summary>
    public class GetPropertyByIdQuery : IRequest<PropertyDto>
    {
        /// <example>2</example>
        public required int Id { get; set; }
    }
    public class GetPropertyByIdQueryHandler : IRequestHandler<GetPropertyByIdQuery, PropertyDto>
    {

        private readonly IPropertyRepository _propertyRepository;
        private readonly IWebApiAccountService _webApiAccountService;
        private readonly IMapper _mapper;
        private readonly IImageManagerService _imageManagerService;

        public GetPropertyByIdQueryHandler(IPropertyRepository propertyRepository, IWebApiAccountService webApiAccountService, IMapper mapper, IImageManagerService imageManagerService)
        {
            _propertyRepository = propertyRepository;
            _webApiAccountService = webApiAccountService;
            _mapper = mapper;
            _imageManagerService = imageManagerService;
        }

        public async Task<PropertyDto> Handle(GetPropertyByIdQuery request, CancellationToken cancellationToken)
        {
            var property = await _propertyRepository.GetAllQuery()
            .Where(p => p.Id == request.Id)
            .Include(p => p.Improvements)
            .Include(p => p.PropertyType)
            .Include(p => p.SaleType)
            .Include(p => p.Offers)
            .FirstOrDefaultAsync() ?? throw new ApiException("Property not found",(int)HttpStatusCode.NoContent);

            var propertyDto = _mapper.Map<PropertyDto>(property);

            if (propertyDto.Offers != null && propertyDto.Offers.Count > 0)
            {
                var customerNames = await _webApiAccountService.GetCustomersNamesAsync(propertyDto.Offers.Select(o => o.CustomerId).ToList());

                foreach (var offer in propertyDto.Offers)
                {
                    if (customerNames.TryGetValue(offer.CustomerId, out var customerName))
                    {
                        offer.CustomerName = customerName;
                    }
                }
            }

            return propertyDto;
        }
    }
}
