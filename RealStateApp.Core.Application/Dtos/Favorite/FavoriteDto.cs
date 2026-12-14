using RealStateApp.Core.Application.Dtos.Property;

namespace RealStateApp.Core.Application.Dtos.Favorite
{
    public class FavoriteDto
    {
        public int Id { get; set; }
        public string CustomerId { get; set; }
        public int PropertyId { get; set; }
        public PropertyDto Property { get; set; }
    }
}
