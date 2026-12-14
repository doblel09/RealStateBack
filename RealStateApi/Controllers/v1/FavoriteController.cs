using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealStateApp.Core.Application.Dtos.Favorite;
using RealStateApp.Core.Application.Dtos.Property;
using RealStateApp.Core.Application.Features.Favorites.Commands.CreateFavorite;
using RealStateApp.Core.Application.Features.Favorites.Commands.DeleteFavorite;
using RealStateApp.Core.Application.Features.Favorites.Queries.CheckFavoriteProperty;
using RealStateApp.Core.Application.Features.Favorites.Queries.GetAllFavorites;
using RealStateApp.Core.Application.Features.Favorites.Queries.GetFavoriteById;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.Mime;


namespace RealStateApi.Controllers.v1
{
    [ApiVersion("1.0")]
    [SwaggerTag("Controlador de propiedades favoritas")]
    public class FavoriteController : BaseApiController
    {
        [HttpGet("{propertyId}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<FavoriteDto>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [SwaggerOperation(
            Summary = "Propiedad favorita",
            Description = "Verifica si la propiedad esta seleccionada como favorita")]
        public async Task<IActionResult> CheckFavoriteProperty(int propertyId)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == "uid")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest();
            }
            return Ok(await Mediator.Send(new CheckFavoritePropertyQuery { PropertyId = propertyId, CustomerId = userId }));
        }

        [HttpGet("customer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<PropertyDto>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = $"Customer")]
        [SwaggerOperation(
            Summary = "Listado de propedidades favoritas de cliente",
            Description = "Obtiene todas las propiedades marcadas como favoritas por un cliente con su id")]
        public async Task<IActionResult> Get()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == "uid")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest();
            }
            return Ok(await Mediator.Send(new GetAllFavoritesQuery { CustomerId = userId })); 
        }


        [HttpGet("favorites/{id}")]
        [Authorize(Roles = $"Customer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FavoriteDto))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [SwaggerOperation(
            Summary = "Listar una propiedad favorita de cliente por id",
            Description = "Obtiene una propiedad marcada como favorita por un cliente con el id de su relacion")]
        public async Task<IActionResult> Get(int id)
        {
                return Ok(await Mediator.Send(new GetFavoriteByIdQuery { Id = id}));
        }


        [HttpPost]
        [Authorize(Roles = $"Customer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Consumes(MediaTypeNames.Application.Json)]
        [SwaggerOperation(
            Summary = "Agregar  propiedad como favorita",
            Description = "Agrega una propiedad como favorita con el id de la propiedad")]
        public async Task<IActionResult> Create([FromBody] int propertyId)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == "uid")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest();
            }
            await Mediator.Send(new CreateFavoriteCommand { PropertyId = propertyId, CustomerId = userId});
            
            return Created(string.Empty, new { Success = true });
        }
         
        


        [HttpDelete("{propertyId}")]
        [Authorize(Roles = $"Customer")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [SwaggerOperation(
            Summary = "Eliminar propiedad favorita",
            Description = "Eliminar propiedad como favorita con el id de su relacion")]
        public async Task<IActionResult> Delete(int propertyId)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == "uid")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest();
            }
            await Mediator.Send(new DeleteFavoriteCommand { CustomerId = userId, PropertyId = propertyId});
            return NoContent();
        }
    } 
}
