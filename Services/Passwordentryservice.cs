using passwordManager.DTOs;
using passwordManager.Helpers;
using passwordManager.Models;
using passwordManager.Repositories;

namespace passwordManager.Services;


public class PasswordEntryService : IPasswordEntryService
{
    private readonly IPasswordEntryRepository _repository;
    public PasswordEntryService(IPasswordEntryRepository repository)
    {
        _repository = repository;
    }

    //-- Private Mapper
    private static PasswordEntryResponseDto ToResponseDto(PasswordEntry entry) =>
        new(
            entry.Id,
            entry.UserId,
            entry.Category,
            entry.App,
            entry.Username,
            entry.EncryptedPassword
        );

    //-- Features --------

    //-- Encrypt and store password
    public async Task<PasswordEntryResponseDto> AddAsync(AddPasswordDto dto)
    {
        var entry = new PasswordEntry
        {
            UserId = dto.UserId,
            Category = dto.Category,
            App = dto.App,
            Username = dto.Username,
            EncryptedPassword = PasswordEncryptionHelper.Encrypt(dto.Password)
        };

        var created = await _repository.AddAsync(entry);
        return ToResponseDto(created);

    }

    //-- Get all entries (encrypted)
    public async Task<IEnumerable<PasswordEntryResponseDto>> GetAllUserAsync(int userId)
    {
        var entries = await _repository.GetAllByUserAsync(userId);
        return entries.Select(ToResponseDto);
    }

    //-- Get single entry (encrypted)
    public async Task<PasswordEntryResponseDto?> GetByIdAsync(int userId, int entryId)
    {
        var entry = await _repository.GetByIdAsync(userId, entryId);
        return entry is null ? null : ToResponseDto(entry);
    }

    //-- Get single entry (decrypted)
    public async Task<PasswordEntryDecryptedResponseDto?> GetByIdDecryptedAsync(int userId, int entryId)
    {
        var entry = await _repository.GetByIdAsync(userId, entryId);
        if (entry is null) return null;
        return new PasswordEntryDecryptedResponseDto(
            entry.Id,
            entry.UserId,
            entry.Category,
            entry.App,
            entry.Username,
            entry.EncryptedPassword,
            PasswordEncryptionHelper.Decrypt(entry.EncryptedPassword)
        );
    }
    //-- Update entry
    public async Task<PasswordEntryResponseDto?> UpdateAsync(int userId, int entryId, UpdatePasswordEntryDto dto)
    {
        var update = new PasswordEntry
        {
            Category = dto.Category,
            App = dto.App,
            Username = dto.Username,
            EncryptedPassword = PasswordEncryptionHelper.Encrypt(dto.Password)
        };
        var result = await _repository.UpdateAsync(userId, entryId, update);
        return result is null ? null : ToResponseDto(result);
    }

    //-- Delete entry
    public Task<bool> DeleteAsync(int userId, int entryId)
    {
        return _repository.DeleteAsync(userId, entryId);
    }
}