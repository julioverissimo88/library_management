using LibraryManagement.Application.Books.Commands.BorrowBook;
using LibraryManagement.Application.Books.Commands.CreateBook;
using LibraryManagement.Application.Books.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<BookController> _logger;

        public BookController(IMediator mediator, ILogger<BookController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            _logger.LogInformation($"Exec GetById: {id.ToString()}");
            var query = new GetBookByIdQuery(id);
            var book = await _mediator.Send(query);

            if (book == null)
                return NotFound(new { Message = "Livro não encontrado na base." });

            return Ok(book);
        }

        [HttpPost("borrow")]
        public async Task<IActionResult> Borrow(BorrowBookCommand command)
        {
            _logger.LogInformation($"Exec Borrow Method");

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookCommand command)
        {
            _logger.LogInformation($"Exec Create Method");

            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = id }, id);
        }
    }
}
