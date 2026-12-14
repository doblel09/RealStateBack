using MediatR;
using Microsoft.EntityFrameworkCore;
using RealStateApp.Core.Application.Interfaces.Repositories;

namespace RealStateApp.Core.Application.Features.Favorites.Queries.CheckFavoriteProperty
{
    public class CheckFavoritePropertyQuery : IRequest<bool>
    {
        public int PropertyId { get; set; }
        public string CustomerId { get; set; }
    }

    public class CheckFavoritePropertyQueryHandler: IRequestHandler<CheckFavoritePropertyQuery, bool>
    {
        private readonly IFavoriteRepository _favoriteRepository;
        public CheckFavoritePropertyQueryHandler(IFavoriteRepository favoriteRepository)
        {
            _favoriteRepository = favoriteRepository;
        }
        public async Task<bool> Handle(CheckFavoritePropertyQuery request, CancellationToken cancellationToken)
        {
            var favorite = await _favoriteRepository.GetAllQuery().Where(f=> f.PropertyId == request.PropertyId && f.CustomerId == request.CustomerId).FirstOrDefaultAsync();
            return favorite != null;
        }
    }
}