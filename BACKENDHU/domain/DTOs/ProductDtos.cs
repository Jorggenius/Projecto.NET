namespace Domain.DTOs
{
    public record ProductCreateDto(string Name, string? Description, decimal Price, int Stock);
    public record ProductUpdateDto(string Name, string? Description, decimal Price, int Stock, bool Active);
    public record ProductReadDto(int Id, string Name, string? Description, decimal Price, int Stock, bool Active);
}
