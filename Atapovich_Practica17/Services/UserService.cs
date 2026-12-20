using Atapovich_Practica17.DTO;
using Atapovich_Practica17.Repositories;

namespace Atapovich_Practica17.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;

        public UserService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _uow.Users.GetAllAsync();
            return users.Select(u => u.ToDto());
        }

        public async Task<UserDto> GetByIdAsync(int id)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user is null)
                throw new KeyNotFoundException($"Пользователь с ID {id} не найден.");
            return user.ToDto();
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new ArgumentException("Поле 'FullName' обязательно для заполнения.");
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Поле 'Email' обязательно для заполнения.");

            var user = dto.ToEntity();
            await _uow.Users.AddAsync(user);
            return user.ToDto();
        }

        public async Task UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _uow.Users.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Пользователь с ID {id} не найден.");

            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new ArgumentException("Поле 'FullName' обязательно для заполнения.");
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Поле 'Email' обязательно для заполнения.");

            user.FullName = dto.FullName;
            user.Email = dto.Email;
            await _uow.Users.UpdateAsync(user);
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _uow.Users.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Пользователь с ID {id} не найден.");
            await _uow.Users.DeleteAsync(user);
        }
    }
}
