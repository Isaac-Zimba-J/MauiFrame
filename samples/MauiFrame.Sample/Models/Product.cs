namespace MauiFrame.Sample.Models;

public sealed record Product(
    int     Id,
    string  Name,
    string  Description,
    decimal Price,
    string  Category,
    bool    InStock);
