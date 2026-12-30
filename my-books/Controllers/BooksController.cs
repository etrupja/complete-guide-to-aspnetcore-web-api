
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using my_books.Data.Services;
using my_books.Data.ViewModels;
using my_books.Data.ViewModels.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace my_books.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        public BooksService _booksService;
        public BooksController(BooksService booksService)
        {
            _booksService = booksService;
        }
        [Authorize(Roles = UserRoles.Author)]
        [HttpGet("get-all-books")]
        public IActionResult GetAllBooks()
        {
            var allBooks = _booksService.GetAllBooks();
            return Ok(allBooks);
        }
        [Authorize(Roles = UserRoles.Admin)]
        [HttpGet("get-book-by-id/{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = _booksService.GetBookById(id);
            return Ok(book);
        }
        [HttpPost("add-book-with-authors")]
        public IActionResult AddBook([FromBody]BookVM book)
        {
            _booksService.AddBookWithAuthors(book);
            return Ok();
        }
        [HttpPut("update-book-by-id/{id}")]
        public IActionResult UpdateBookById(int id, [FromBody]BookVM book)
        {
            var updatedBook = _booksService.UpdateBookById(id, book);
            return Ok(updatedBook);
        }
        [HttpDelete("delete-book-by-id/{id}")]
        public IActionResult DeleteBookById(int id)
        {
            _booksService.DeleteBookById(id);
            return Ok();
        }

// Searches books using a partial title match.

        [HttpGet("search-books")]
        public IActionResult SearchBooksByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest("Please provide a title to search.");
            }
            var books = _booksService.SearchBooksByTitle(title);
            return Ok(books);
        }


// Updates a book using its current exact title.
// Returns 404 if it does not exist and 409 if the title is duplicated.

        [HttpPut("update-book-by-title")]
        public IActionResult UpdateBookByTitle(string title, [FromBody] BookVM book)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest("Please provide the current book title.");
            }
            if (book == null)
            {
                return BadRequest("Please provide the updated book information.");
            }
            var matchingBooks = _booksService.SearchBooksByTitle(title)
                .Where(n => n.Title == title)
                .ToList();
            if (matchingBooks.Count == 0)
            {
                return NotFound("Book not found.");
            }
            if (matchingBooks.Count > 1)
            {
                return Conflict("Multiple books have this title. Use the book ID instead.");
            }
            var updatedBook = _booksService.UpdateBookByTitle(title, book);
            return Ok(updatedBook);
        }

// Deletes a book using its exact title.
// Returns 404 if it does not exist and 409 if the title is duplicated.

        [HttpDelete("delete-book-by-title")]
        public IActionResult DeleteBookByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest("Please provide a title.");
            }
            var matchingBooks = _booksService.SearchBooksByTitle(title)
                .Where(n => n.Title == title)
                .ToList();
            if (matchingBooks.Count == 0)
            {
                return NotFound("Book not found.");
            }
            if (matchingBooks.Count > 1)
            {
                return Conflict("Multiple books have this title. Use the book ID instead.");
            }
            _booksService.DeleteBookByTitle(title);
            return Ok("Book deleted successfully.");
        }
    }
}
