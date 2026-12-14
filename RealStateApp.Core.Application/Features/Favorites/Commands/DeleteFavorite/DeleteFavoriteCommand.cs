using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Interfaces.Repositories;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace RealStateApp.Core.Application.Features.Favorites.Commands.DeleteFavorite
{
    /// <summary>
    /// Eliminar propiedad de favorita usando el id de esta relacion
    /// </summary>
    public class DeleteFavoriteCommand : IRequest<bool>
    {
        /// <example>2</example>
        [SwaggerParameter(Description ="Id de relacion propiedad-cliente")]
        public int PropertyId { get; set; }
        public string CustomerId { get; set; }

    }

    public class DeleteFavoriteCommandHandler : IRequestHandler<DeleteFavoriteCommand, bool>
    {
        private readonly IFavoriteRepository _favoriteRepository;
        private readonly IMapper _mapper;

        public DeleteFavoriteCommandHandler(IFavoriteRepository favoriteRepository, IMapper mapper)
        {
            _favoriteRepository = favoriteRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteFavoriteCommand request, CancellationToken cancellationToken)
        {
            var favorite = await _favoriteRepository.GetAllQuery().Where(f=> f.PropertyId == request.PropertyId && f.CustomerId == request.CustomerId).FirstOrDefaultAsync() ?? throw new ApiException("Favorite not found", (int)HttpStatusCode.BadRequest);
            await _favoriteRepository.DeleteAsync(favorite);
            return true;
        }
    }
}
