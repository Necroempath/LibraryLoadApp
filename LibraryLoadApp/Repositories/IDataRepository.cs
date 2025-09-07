using System.Collections.Generic;
using LibraryLoadApp.Models;

namespace LibraryLoadApp.Repositories;

public interface IDataRepository
{
    public IEnumerable<Author> GetAllAuthors();
    public void AddAuthor(Author author, int id);
    public void EditAuthor(int id, Author author);
}