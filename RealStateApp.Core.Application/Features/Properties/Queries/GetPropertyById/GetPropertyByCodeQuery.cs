using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RealStateApp.Core.Application.Dtos.Property;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Helpers;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Application.Interfaces.Services.Account;
using RealStateApp.Core.Application.Features.Properties.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace RealStateApp.Core.Application.Features.Properties.Queries.GetPropertyById
{
    /// <summary>
    /// Obtener propiedad por codigo unico
    /// </summary>
    public class GetPropertyByCodeQuery : IRequest<PropertyDto>
    {
        /// <example>921032</example>
        public required string UniqueCode { get; set; }
    }
    public class GetPropertyByCodeQueryHandler : IRequestHandler<GetPropertyByCodeQuery, PropertyDto>
    {

        private readonly IPropertyRepository _propertyRepository;
        private readonly IMapper _mapper;
        private readonly IImageManagerService _imageManagerService;
        private readonly ICurrentUserService _currentUser;
        private readonly IWebApiAccountService _webApiAccountService;

        public GetPropertyByCodeQueryHandler(IPropertyRepository propertyRepository, IMapper mapper, IImageManagerService imageManagerService, ICurrentUserService currentUser, IWebApiAccountService webApiAccountService)
        {
            _currentUser = currentUser;
            _webApiAccountService = webApiAccountService;
            _propertyRepository = propertyRepository;
            _mapper = mapper;
            _imageManagerService = imageManagerService;

        }

        public async Task<PropertyDto> Handle(GetPropertyByCodeQuery request, CancellationToken cancellationToken)
        {
            var property = await _propertyRepository.GetAllQuery()
            .Where(p => p.UniqueCode == request.UniqueCode)
            .Include(p => p.Improvements)
            .Include(p => p.PropertyType)
            .Include(p => p.SaleType)
            .Include(p => p.Offers)
            .FirstOrDefaultAsync() ?? throw new ApiException("Property not found",(int)HttpStatusCode.NoContent);

            var propertyDto = _mapper.Map<PropertyDto>(property);
            await propertyDto.ApplyOfferVisibilityAsync(_currentUser, _webApiAccountService);
            return propertyDto;
        }
    }
}
