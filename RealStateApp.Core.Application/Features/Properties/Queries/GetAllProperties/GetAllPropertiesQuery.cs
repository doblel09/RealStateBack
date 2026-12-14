using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RealStateApp.Core.Application.Dtos.Property;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Features.Properties.Commands.UpdateProperty;
using RealStateApp.Core.Application.Helpers;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Application.Interfaces.Services.Account;
using RealStateApp.Core.Application.ViewModels.Property;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace RealStateApp.Core.Application.Features.Properties.Queries.GetAllProperties
{
    /// <summary>
    /// Obtiene una lista de todas las propiedades, y puede ser filtrada por parametros
    /// </summary>
    public class GetAllPropertiesQuery : IRequest<PropertiesDto>
    {
        /// <summary>
        /// Filtros
        /// </summary>
        
        /// <example>2</example>
        [SwaggerParameter(Description ="Id de tipo de propiedad")]
        public int? PropertyTypeId { get; set; }
        /// <example>3</example>
        [SwaggerParameter(Description = "Id de tipo de venta")]
        public int? SaleTypeId { get; set; }
        /// <example>20b56af7-8256-4916-b9fa-58ef801f91cf</example>
        [SwaggerParameter(Description = "Id de agente")]
        public string? AgentId { get; set; }
        /// <example>2000000</example>
        [SwaggerParameter(Description = "Precio minimo")]
        public decimal? MinPrice { get; set; }
        /// <example>10000000</example>
        [SwaggerParameter(Description = "Precio maximo")]
        public decimal? MaxPrice { get; set; }
        /// <example>312415</example>
        [SwaggerParameter(Description = "Codigo de propiedad")]
        public string? UniqueCode { get; set; }
        [SwaggerParameter(Description = "Numero de pagina")]
        public int PageNumber { get; set; } = 1;
        [SwaggerParameter(Description = "Tamaño de pagina")]
        public int PageSize { get; set; } = 5;
    }
        public class GetAllPropertiesQueryHandler : IRequestHandler<GetAllPropertiesQuery, PropertiesDto>
    {
        private readonly IImageManagerService _imageManagerService;
        private readonly IPropertyRepository _propertyRepository;
        private readonly IWebApiAccountService _webApiAccountService;
        private readonly IMapper _mapper;

        public GetAllPropertiesQueryHandler(IPropertyRepository propertyRepository, IWebApiAccountService webApiAccountService, IMapper mapper, IImageManagerService imageManagerService    )
        {
            _propertyRepository = propertyRepository;
            _webApiAccountService = webApiAccountService;
            _mapper = mapper;
            _imageManagerService = imageManagerService;
        }

        public async Task<PropertiesDto> Handle(GetAllPropertiesQuery request, CancellationToken cancellationToken)
        {
            var listProperties = _propertyRepository.GetAllQueryWithInclude(new List<string> { "PropertyType", "SaleType", "Improvements", "Offers" });
            
            if (request.PropertyTypeId != null)
            {
                listProperties = listProperties.Where(property => property.PropertyTypeId == request.PropertyTypeId);
            }
            if (request.SaleTypeId != null)
            {
                listProperties = listProperties.Where(property => property.SaleTypeId == request.SaleTypeId);
            }
            if (request.AgentId != null)
            {
                listProperties = listProperties.Where(property => property.AgentId == request.AgentId);
            }
            if (request.MinPrice != null)
            {
                listProperties = listProperties.Where(property => property.Price >= request.MinPrice);
            }
            if (request.MaxPrice != null)
            {
                listProperties = listProperties.Where(property => property.Price <= request.MaxPrice);
            }
            if (request.UniqueCode != null)
            {
                listProperties = listProperties.Where(property => property.UniqueCode == request.UniqueCode);
            }

            listProperties = listProperties
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize);

            var listEntities = await listProperties.ToListAsync() ?? throw new ApiException("Properties not found",(int)HttpStatusCode.NoContent);
            if (listEntities.Count == 0) throw new ApiException("Properties not found", (int)HttpStatusCode.NoContent);
            var listDtos = _mapper.Map<List<PropertyDto>>(listEntities);

            foreach (var property in listDtos)
            {
                if (property.Offers != null)
                {
                    var allCustomerIds = listDtos
                        .Where(p => p.Offers != null)
                        .SelectMany(p => p.Offers)
                        .Select(o => o.CustomerId)
                        .Where(id => !string.IsNullOrEmpty(id))
                        .Distinct()
                        .ToList();

                    var customerNames = await _webApiAccountService.GetCustomersNamesAsync(allCustomerIds);

                    foreach (var offer in property.Offers)
                    {
                        if (customerNames.TryGetValue(offer.CustomerId, out var customerName))
                        {
                            offer.CustomerName = customerName;
                        }
                    }
                }
            }

            return new PropertiesDto
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = listDtos.Count,
                Properties = listDtos
            };
        }
    }

       
} 
    