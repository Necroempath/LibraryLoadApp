using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using LibraryLoadApp.Models;
using LibraryLoadApp.Repositories;
using Microsoft.Extensions.Configuration;

namespace LibraryLoadApp;

// 1. Get all 
// 2. Add Author 
// 3. Edit Author 
// 4. Exit
class Program
{
    static void Main(string[] args)
    {
        Program program = new();

        string? connectionString = new ConfigurationBuilder().AddJsonFile("appsettings.json")
            .Build().GetConnectionString("Default");

        var random = new Random();

        IDataRepository repo = new SqlDataRepository(connectionString);

        List<Author> authors = repo.GetAllAuthors().ToList();

        MenuItem[] menuItems =
        [
            new("Get all authors", () => program.PrintAuthors(authors)),
            new("Add author", () =>
            {
                var author = program.CreateAuthor(authors.Count);
                repo.AddAuthor(author, authors.Count + 1);
                authors.Add(author);
            }),
            new("Edit author", () =>
            {
                program.PrintAuthors(authors);
                
                Author? author = program.GetAuthor(authors);
                
                if (author == null)
                    return;
                
                var newAuthor = program.CreateAuthor(authors.Count);
                repo.EditAuthor(author.Id, newAuthor);
                authors.Remove(author);
                authors.Add(new (author.Id, newAuthor.FirstName, newAuthor.LastName));
            }),
            new("Exit", () => { Environment.Exit(0); })
        ];
        
        int menuIndex = 0;
        
        while (true)
        {
            Thread.Sleep(1);

            program.RefreshMenu(menuItems.Length);

            program.PrintMenu(menuItems, menuIndex);

            var input = Console.ReadKey().Key;

            switch (input)
            {
                case ConsoleKey.Enter:

                    program.RefreshMenu(menuItems.Length);

                    program.Loading(menuItems[menuIndex].Action, random.Next(1000, 5000), menuItems.Length);

                    break;

                case ConsoleKey.DownArrow:
                    menuIndex++;
                    menuIndex = menuIndex == menuItems.Length ? 0 : menuIndex;
                    break;

                case ConsoleKey.UpArrow:
                    menuIndex--;
                    menuIndex = menuIndex < 0 ? menuItems.Length - 1 : menuIndex;
                    break;

                default:
                    continue;
            }
        }
    }

    private void RefreshMenu(int optionsCount)
    {
        string emptyLine = new(' ', Console.WindowWidth);

        for (int i = 0; i < optionsCount; i++)
        {
            Console.SetCursorPosition(0, i);
            Console.Write(emptyLine);
        }

        Console.SetCursorPosition(0, 0);
    }

    private void PrintMenu(MenuItem[] menu, int menuIndex = 0)
    {
        for (int i = 0; i < menu.Length; i++)
        {
            if (i == menuIndex)
            {
                Console.WriteLine($"> {menu[i].Title}");
            }
            else
            {
                Console.WriteLine(menu[i].Title);
            }
        }
    }

    private void PrintAuthors(IEnumerable<Author> authors)
    {
        foreach (var author in authors)
        {
            Console.WriteLine($"{author.Id}. {author.FirstName} {author.LastName}");
        }
    }

    private void Waiting(int milliseconds = 500)
    {
        Thread.Sleep(milliseconds);
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    private void Loading(Action action, int delay, int offsetY = 0, int offsetX = 0,
        string message = "Loading...")
    {
        Console.SetCursorPosition(offsetX, offsetY + 1);
        Console.Write(message);
        
        bool inProgress = true;
        
        Thread spinnerThread = new Thread(() => Spin(() => inProgress, offsetY + 1, message.Length + 1));
        spinnerThread.Start();

        Thread.Sleep(delay);       
        inProgress = false;        
        spinnerThread.Join();      

        Console.Clear();
        action.Invoke();
        Waiting();
        Console.Clear();
    }

    private Author CreateAuthor(int authorsCount)
    {
        Console.WriteLine("Type first name:");
        string firstName = Console.ReadLine();

        Console.WriteLine("Type last name:");
        string lastName = Console.ReadLine();

        return new(authorsCount + 1, firstName, lastName);
    }

    private Author? GetAuthor(List<Author> authors)
    {
        Console.Write("\nSelect author to edit by corresponding number: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int id))
        {
            if (id > 0 && id <= authors.Count)
            {
                return authors[id - 1];
            }
        }
            
        Console.WriteLine($"Incorrect input. Type number between 1 and {authors.Count}");
        return null;
    }

    private void Spin(Func<bool> inProgress, int y = 0, int x = 0)
    {
        char[] spinner = { '|', '/', '─', '\\' };

        for (int i = 0; inProgress.Invoke(); i++)
        {
            i %= spinner.Length;

            Console.SetCursorPosition(x, y);
            Console.Write(spinner[i]);

            Thread.Sleep(100);
        }
    }
}