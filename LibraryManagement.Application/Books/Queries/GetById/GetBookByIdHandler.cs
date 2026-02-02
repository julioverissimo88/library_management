using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces.Repositories;
using MediatR;

namespace LibraryManagement.Application.Books.Queries.GetById
{
    public class GetBookByIdHandler : IRequestHandler<GetBookByIdQuery, Book?>
    {
        private readonly IBookReadRepository _readRepository;

        public GetBookByIdHandler(IBookReadRepository readRepository)
        {
            _readRepository = readRepository;
        }

        public async Task<Book?> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            // Buscamos na interface de leitura (MongoDB)
            return await _readRepository.GetByIdAsync(request.Id);
        }
    }
}
