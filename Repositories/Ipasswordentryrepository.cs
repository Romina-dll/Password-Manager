using passwordManager.Models;

namespace passwordManager.Repositories;

public interface IPasswordEntryRepository{
    
    Task<PasswordEntry> AddAsync(PasswordEntry entry);
    Task<IEnumerable<PasswordEntry>> GetAllByUserAsync(int userId);
    Task<PasswordEntry?> GetByIdAsync(int userId, int entryId);
    Task<PasswordEntry?> UpdateAsync(int userId, int entryId, PasswordEntry update);
    Task<bool> DeleteAsync(int userId, int entryId);
}