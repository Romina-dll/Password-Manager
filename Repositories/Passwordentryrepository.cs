using System.Runtime.Caching;
using passwordManager.Models;

namespace passwordManager.Repositories;

public class PasswordEntryRepository : IPasswordEntryRepository
{
    private readonly MemoryCache _cache = MemoryCache.Default;
    private const string IndexKey = "password_index";
    private int _nextId = 0;

    private static readonly CacheItemPolicy NeverExpire = new()
    {
        AbsoluteExpiration = DateTimeOffset.MaxValue
    };

    public PasswordEntryRepository()
    {
        _cache.Set(IndexKey , new List<int>() , NeverExpire);
    }

    //-- Private Helpers --------

    private string EntryKey(int id) => $"password_{id}";

    private List<int> GetIndex() => _cache.Get(IndexKey) as List<int> ?? new List<int>();
    private void SaveIndex(List<int> index) => _cache.Set(IndexKey , index, NeverExpire);

    private IEnumerable<PasswordEntry> GetAllEntries() => 
        GetIndex().Select(id => _cache.Get(EntryKey(id)) as PasswordEntry )
        .Where(entry => entry is not null)
        .Cast<PasswordEntry>();

    //-- Features -----------


    public Task<PasswordEntry> AddAsync(PasswordEntry entry)
    {
        entry.Id = Interlocked.Increment(ref _nextId);
        _cache.Set(EntryKey(entry.Id) , entry , NeverExpire);
        var index = GetIndex();
        index.Add(entry.Id);
        SaveIndex(index);
        return Task.FromResult(entry);
    }

    public Task<IEnumerable<PasswordEntry>> GetAllByUserAsync(int userId)
    {
        var entries = GetAllEntries().Where(e => e.UserId == userId);
        return Task.FromResult<IEnumerable<PasswordEntry>>(entries);
    }

    public Task<PasswordEntry?> GetByIdAsync(int userId , int entryId)
    {
        var entry = _cache.Get(EntryKey(entryId)) as PasswordEntry;
        if(entry is null || entry.UserId != userId) //Ensure the entry exists and belongs
            return Task.FromResult<PasswordEntry?>(null);
        return Task.FromResult<PasswordEntry?>(entry);
    }

    public Task<PasswordEntry?> UpdateAsync(int userId , int entryId, PasswordEntry updated)
    {
        var existing = _cache.Get(EntryKey(entryId)) as PasswordEntry;
        if (existing is null || existing.UserId != userId)
            return Task.FromResult<PasswordEntry?>(null);

        existing.Category = updated.Category;
        existing.App = updated.App;
        existing.Username = updated.Username;
        existing.EncryptedPassword = updated.EncryptedPassword;

        _cache.Set(EntryKey(entryId) , existing , NeverExpire);
        return Task.FromResult<PasswordEntry?>(existing);
    }

    public Task<bool> DeleteAsync(int userId , int entryId)
    {
        var entry = _cache.Get(EntryKey(entryId)) as PasswordEntry;
        if(entry is null || entry.UserId != userId)
            return Task.FromResult(false);
        
        _cache.Remove(EntryKey(entryId));
        var index = GetIndex();
        index.Remove(entryId);
        SaveIndex(index);

        return Task.FromResult(true);
    }

}
