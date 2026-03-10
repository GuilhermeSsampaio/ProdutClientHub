using ProductClientHub.API.Controllers.UseCases.Clients.SharedValidator;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.Controllers.UseCases.Clients.Update
{
    public class UpdateClientUseCase
    {
        public void Execute(Guid clientId, RequestClientJson request)
        {
            Validate(request);
            var dbContext = new ProductClientHubDbContext();

            var entitiy = dbContext.Clients.FirstOrDefault(client => client.Id == clientId);
            
            if (entitiy is null)
            {
                throw new NotFoundException("Cliente não encontrado");
            }

            entitiy.Name = request.Name;
            entitiy.Email = request.Email;

            dbContext.Clients.Update(entitiy);
            dbContext.SaveChanges();

        }

        private void Validate(RequestClientJson request)
        {
            var validator = new RequestClientValidator();
            var result = validator.Validate(request);

            if (result.IsValid == false)
            {
                var errors = result.Errors.Select(failure => failure.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errors);
            }
        }
    }
}
