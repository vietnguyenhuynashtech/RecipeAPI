using Microsoft.AspNetCore.Mvc;
using RecipeAPI.Models;
namespace RecipeApi.Controllers;

[ApiController]
[Route("[controller]")] // This defines the route as /recipes
public class RecipesController : ControllerBase
{
    // Mock data initialization (can be moved to a service later)
    private static readonly List<Recipe> _recipes = new List<Recipe>
    {
        new Recipe(
            Id: 1,
            Name: "Sushi",
            Description: "Delicious sushi with fresh fish and rice.",
            Catetory: "Japanese",
            ImagePath: "https://www.happyfoodstube.com/wp-content/uploads/2016/03/homemade-sushi-picture.jpg"
        ),
        new Recipe(
            Id: 2,
            Name: "Tacos",
            Description: "Spicy and flavorful Mexican tacos.",
            Catetory: "Mexican",
            ImagePath: "https://www.happyfoodstube.com/wp-content/uploads/2019/04/buffalo-chicken-tacos-picture.jpg"
        ),
        new Recipe(
            Id: 3,
            Name: "Pizza",
            Description: "Classic Italian pizza with mozzarella and tomato sauce.",
            Catetory: "Italian",
            ImagePath: "https://www.happyfoodstube.com/wp-content/uploads/2015/12/homemade-pizza-dough-picture.jpg"
        ),
        new Recipe(
            Id: 4,
            Name: "Croissant",
            Description: "Buttery and flaky French pastry.",
            Catetory: "French",
            ImagePath: "https://www.happyfoodstube.com/wp-content/uploads/2018/10/croissant-french-toast-picture.jpg"
        )
    };

    // GET /recipes
    [HttpGet]
    public ActionResult<IEnumerable<Recipe>> GetRecipes()
    {
        return Ok(_recipes);
    }

    [HttpGet("{id}")]
    public ActionResult<Recipe> GetRecipe(int id)
    {
        var recipe = _recipes.FirstOrDefault(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound($"Recipe with ID {id} not found.");
        }

        return Ok(recipe);
    }

    [HttpPut("{id}")] // <-- Maps this method to the route PUT /recipes/1
    public ActionResult UpdateRecipe(int id, [FromBody] Recipe updatedRecipe)
    {
        var index = _recipes.FindIndex(r => r.Id == id);

        if (index == -1)
        {
            return NotFound($"Recipe with ID {id} not found.");
        }

        var finalRecipe = updatedRecipe with { Id = id };

        _recipes[index] = finalRecipe;
        return NoContent();
    }

    [HttpPost]
    public ActionResult CreateRecipe([FromBody] Recipe newRecipe)
    {
        int newId = _recipes.Max(r => r.Id) + 1;

        Recipe finalRecipe = newRecipe with { Id = newId };
        _recipes.Add(finalRecipe);

        return CreatedAtAction(nameof(UpdateRecipe), new { id = newId }, finalRecipe);
    }
}