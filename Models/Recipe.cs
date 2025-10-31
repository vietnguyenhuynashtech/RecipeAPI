namespace RecipeAPI.Models;

public record Recipe(
    int Id,
    string Name,
    string Description,
    string Catetory,
    string ImagePath
);
