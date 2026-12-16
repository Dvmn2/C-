namespace Lab6;

/// <summary>Книга.</summary>
public class Book
{
    /// <summary>Создаёт книгу.</summary>
    /// <param name="title">Название.</param>
    /// <param name="author">Автор.</param>
    /// <param name="year">Год издания.</param>
    public Book(string title, string author, int year)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, DateTime.Now.Year);
        Title = title;
        Author = author;
        Year = year;
    }

    /// <summary>Название.</summary>
    public string Title { get; }

    /// <summary>Автор.</summary>
    public string Author { get; }

    /// <summary>Год издания.</summary>
    public int Year { get; }
}
