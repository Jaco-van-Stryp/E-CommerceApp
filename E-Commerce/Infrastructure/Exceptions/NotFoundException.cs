using E_Commerce.Services.ExceptionHandling;

namespace E_Commerce.Infrastructure.Exceptions;

public class NotFoundException()
    : ApiException("Unable to find what you were looking for", StatusCodes.Status404NotFound);
