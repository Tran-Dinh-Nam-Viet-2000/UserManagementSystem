namespace UMS.Shared.Application.Interface
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}
