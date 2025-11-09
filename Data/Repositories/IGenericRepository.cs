namespace PILOTWeb.Data.Repositories
{
  public interface IGenericRepository<T>
  {
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task<int> InsertAsync(T entity, string changedBy);
    Task<int> UpdateAsync(T entity, string changedBy);
    Task<int> ToggleActiveAsync(int id, bool isActive, string changedBy);
  }
}
