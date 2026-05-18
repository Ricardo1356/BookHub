using BL.DTOs.User;
using BL.Services;
using DAL.Enums;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;
using NSubstitute;
using TestUtilities.Data;

namespace BL.Tests.Services;

public class UserServiceTests
{
    private readonly IUserRepository _userRepositoryMock;
    private readonly List<User> _users;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userRepositoryMock = Substitute.For<IUserRepository>();
        _userService = new UserService(_userRepositoryMock);
        _users = TestDataLists.GetUsers();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllUsers()
    {
        //Arrange
        _userRepositoryMock.GetAllAsync().Returns(_users);

        // Act
        var result = await _userService.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(_users.Count, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_WhenUserExists_ShouldReturnUserDTO()
    {
        // Arrange
        var user = _users.First();
        _userRepositoryMock.GetByIdAsync(user.Id).Returns(user);

        // Act
        var result = await _userService.GetByIdAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenUserDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        _userRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _userService.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WithUniqueEmail_ShouldReturnNewId()
    {
        // Arrange
        var createDto = new UserCreateDTO
        {
            FirstName = "New", LastName = "User", Email = "newemail@gmail.com", PasswordHash = "passwordHash",
            Role = UserRole.User
        };
        var newUser = createDto.Adapt<User>();
        _userRepositoryMock.ExistsAsync(createDto.Email).Returns(false);
        _userRepositoryMock.AddAsync(Arg.Any<User>()).Returns(newUser);

        // Act
        var newId = await _userService.CreateAsync(createDto);

        // Assert
        Assert.Equal(newUser.Id, newId);
        await _userRepositoryMock.Received(1).AddAsync(Arg.Is<User>(a => a.Email == createDto.Email));
    }

    [Fact]
    public async Task UpdateAsync_WhenUserDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var updateDto = new UserUpdateDTO { Username = "New" };
        _userRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _userService.UpdateAsync(999, updateDto);

        // Assert
        Assert.Null(result);
        await _userRepositoryMock.DidNotReceive().UpdateAsync(Arg.Any<User>());
    }

    [Fact]
    public async Task CreateAsync_WithExistingEmail_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var existingUser = _users.First();
        var createDto = new UserCreateDTO
        {
            FirstName = "Another", LastName = "User", Email = existingUser.Email, PasswordHash = "passwordHash",
            Role = UserRole.User
        };
        _userRepositoryMock.ExistsAsync(existingUser.Email).Returns(true);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.CreateAsync(createDto));
        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_WhenUserExists_ShouldReturnTrue()
    {
        // Arrange
        var author = _users.First();
        _userRepositoryMock.ExistsAsync(author.Id).Returns(true);

        // Act
        var result = await _userService.DeleteAsync(author.Id);

        // Assert
        Assert.True(result);
        await _userRepositoryMock.Received(1).DeleteAsync(author.Id);
    }

    [Fact]
    public async Task DeleteAsync_WhenUserDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        _userRepositoryMock.ExistsAsync(999).Returns(false);

        // Act
        var result = await _userService.DeleteAsync(999);

        // Assert
        Assert.False(result);
        await _userRepositoryMock.DidNotReceive().DeleteAsync(Arg.Any<int>());
    }
}