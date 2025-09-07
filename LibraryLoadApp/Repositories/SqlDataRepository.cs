using System;
using System.Collections.Generic;
using LibraryLoadApp.Models;
using Microsoft.Data.SqlClient;
    
namespace LibraryLoadApp.Repositories;

public class SqlDataRepository(string connectionString) : IDataRepository
{
    public IEnumerable<Author> GetAllAuthors()
    {
        using SqlConnection sqlConnection = new(connectionString); 
        
        using SqlCommand command = new("SELECT * FROM Authors;", sqlConnection);
        
        sqlConnection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        
        List<Author> authors = new();
        
        while (reader.Read())
        {
            var id = (int)reader["Id"];
            var firstName = (string)reader["FirstName"];
            var lastName = (string)reader["LastName"];
            
            authors.Add(new(id, firstName, lastName));
        }
        
        return authors;
    }

    public void AddAuthor(Author author, int id)
    {
        using SqlConnection sqlConnection = new(connectionString);
        
        using SqlCommand command = new("INSERT INTO Authors (Id, FirstName, LastName) VALUES (@Id, @FirstName, @LastName)", sqlConnection);
        
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@FirstName", author.FirstName);
        command.Parameters.AddWithValue("@LastName", author.LastName);
        
        sqlConnection.Open();
        command.ExecuteNonQuery();
    }

    public void EditAuthor(int id, Author author)
    {
        using SqlConnection sqlConnection = new(connectionString);

        using SqlCommand command =
            new("UPDATE Authors SET FirstName = @Firstname, LastName = @LastName WHERE Id = @Id", sqlConnection);
        
        command.Parameters.AddWithValue("@FirstName", author.FirstName);
        command.Parameters.AddWithValue("@LastName", author.LastName);
        command.Parameters.AddWithValue("@Id", id);
        
        sqlConnection.Open();
        command.ExecuteNonQuery();
    }
}