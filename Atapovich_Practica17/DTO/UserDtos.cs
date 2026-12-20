namespace Atapovich_Practica17.DTO
{
    public record UserDto(int Id, string FullName, string Email, DateTime RegisteredAt);

    public record CreateUserDto(string FullName, string Email);

    public record UpdateUserDto(string FullName, string Email);
}
