using passwordManager.DTOs;

namespace passwordManager.Services;

public interface IPasswordEntryService
{
    ///<summary> Encrypt and store a new password entry</summay>
    Task<PasswordEntryResponseDto> AddAsync(AddPasswordDto dto);

    ///<summary> Get all password entries for a user (password stay encrypted)</summary>
    Task<IEnumerable<PasswordEntryResponseDto>> GetAllUserAsync(int userId);

    ///<summary> Get a single entry with password still encrypted.</summary>
    Task<PasswordEntryResponseDto?> GetByIdAsync(int userId, int entryId);

    ///<summary>Get a single entry with password decrypted</summary>
    Task<PasswordEntryDecryptedResponseDto?> GetByIdDecryptedAsync(int userId, int entryId);

    ///<summary>Update an existing password entry.</summary>
    Task<PasswordEntryResponseDto?> UpdateAsync(int userId, int entryId , UpdatePasswordEntryDto dto);

    ///<summary>Delete a password entry</summary>
    Task<bool> DeleteAsync (int userId, int entryId);
}