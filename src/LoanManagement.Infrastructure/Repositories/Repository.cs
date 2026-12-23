using LoanManagement.Application.Abstractions;
using LoanManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace LoanManagement.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{

    //how to implement IUnitOfWork directly
    private readonly ApplicationDbContext _context;
    public Repository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task CreateAsync(T entity, CancellationToken cancellationToken)
    {
        await _context.Set<T>().AddAsync(entity, cancellationToken);
    }

    //Add AsNoTracking
    //Check for null
    public async Task<T> GetAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken) =>
        await _context.Set<T>().FirstOrDefaultAsync(predicate, cancellationToken);
    public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken) =>
        await _context.Set<T>().Where(predicate).ToListAsync(cancellationToken);
   
    //method overloading
    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken) =>
        await _context.Set<T>().AsNoTracking().ToListAsync(cancellationToken);


}
