using System.Linq.Expressions;

namespace RepositoryCRUD.Data.Repositories;

/// <summary>
/// Generic Repository Interface - Genel CRUD işlemleri için arayüz
/// </summary>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Tüm kaydı listeler
    /// </summary>
    Task<List<T>> GetAllAsync();

    /// <summary>
    /// Id'ye göre kaydı getirir
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Şartlı sorgulama yapar
    /// </summary>
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Yeni kayıt ekler
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Kaydı günceller
    /// </summary>
    Task<T> UpdateAsync(T entity);

    /// <summary>
    /// Kaydı siler
    /// </summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Varlığın var olup olmadığını kontrol eder
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Kayıt sayısını döndürür
    /// </summary>
    Task<int> CountAsync();
}
