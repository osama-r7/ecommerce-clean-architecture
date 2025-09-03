using System.Collections.Concurrent;
using LinkDev.Talabat.Domain.Common;
using LinkDev.Talabat.Domain.Contracts;
using LinkDev.Talabat.Infrastructure.Persistence.Data;
using LinkDev.Talabat.Infrastructure.Persistence.Repositories;

namespace LinkDev.Talabat.Infrastructure.Persistence.UnitOfWork;

public class UnitOfWork(StoreContext storeContext) : IUnitOfWork
{
    #region Lazy Initialization Way.

    #region Lazy Repositories Fields

    /*private readonly Lazy<IGenericRepository<Product, int>> _productRepository = new(()
        => new GenericRepository<Product, int>(storeContext));

    private readonly Lazy<IGenericRepository<ProductBrand, int>> _productBrandRepository = new(()
        => new GenericRepository<ProductBrand, int>(storeContext));

    private readonly Lazy<IGenericRepository<ProductCategory, int>> _productCategoryRepository = new(()
        => new GenericRepository<ProductCategory, int>(storeContext));*/

    #endregion

    #region Actual Repositories

    /*public IGenericRepository<Product, int> ProductRepository
        => _productRepository.Value;

    public IGenericRepository<ProductBrand, int> ProductBrandRepository
        => _productBrandRepository.Value;

    public IGenericRepository<ProductCategory, int> ProductCategoryRepository
        => _productCategoryRepository.Value;*/

    #endregion

    #endregion

    private readonly ConcurrentDictionary<string, object> _repositories = new();

    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
        where TEntity : BaseEntity<TKey> where TKey : IEquatable<TKey>
    {
        // Type Name
        var typeName = typeof(TEntity).Name;

        #region Default Dictionary Way

        /*
        // Will try to get the repo
        if (repositories.TryGetValue(typeName, out var repository))
            // if founded, cast and return it
            return (IGenericRepository<TEntity, TKey>)repository;

        // If not, create, save, and return it.
        repositories[typeName] = repository
            = new GenericRepository<TEntity, TKey>(storeContext);
        return (IGenericRepository<TEntity, TKey>)repository;*/

        #endregion

        #region Concurrent Dictionary Way

        return (IGenericRepository<TEntity, TKey>)_repositories.GetOrAdd(typeName,
            () => new GenericRepository<TEntity, TKey>(storeContext));

        #endregion
    }

    public async Task<int> CompleteAsync()
        => await storeContext.SaveChangesAsync();

    public async ValueTask DisposeAsync()
        => await storeContext.DisposeAsync();
}