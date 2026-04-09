namespace Luxembourg.Platform.Interfaces;

/// <summary>
/// Generic listing interface for marketplace-style services (jobs, offers, restaurants).
/// </summary>
public interface IListingService<T> where T : class
{
    Task<List<T>> GetAllAsync(int page = 1, int pageSize = 20);
    Task<T?> GetByIdAsync(string id);
    Task<List<T>> SearchAsync(string query, int page = 1, int pageSize = 20);
    Task<T> CreateAsync(T item);
    Task<T> UpdateAsync(T item);
    Task DeleteAsync(string id);
    Task<int> GetCountAsync();
}
