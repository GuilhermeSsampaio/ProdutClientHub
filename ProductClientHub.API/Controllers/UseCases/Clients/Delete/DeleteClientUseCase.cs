using ProductClientHub.API.Infrastructure;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.Controllers.UseCases.Clients.Delete
{
    public class DeleteClientUseCase
    {
        public void Execute(Guid clientId)
        {
            var dbContext = new ProductClientHubDbContext();

            var entity = dbContext.Clients.FirstOrDefault(client => client.Id == clientId);
            
            if (entity is null)
            {
                throw new NotFoundException("Cliente não encontrado");
            }

            dbContext.Clients.Remove(entity);
            dbContext.SaveChanges();

        }

    }
}
