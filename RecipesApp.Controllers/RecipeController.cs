using RecipesApp.Data.Context;
using RecipesApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipesApp.Controllers
{
    public class RecipeController
    {
        private MyContext context;

        public RecipeController(MyContext context)
        {
            this.context = context;
        }

        public List<Recipe> GetAll() => context.Recipes.ToList();

        public Recipe GetById(int id) => context.Recipes.Find(id);

        public void Add(Recipe recipe)
        {
            context.Recipes.Add(recipe);
            context.SaveChanges();
        }

        public void Update(Recipe newRecipe)
        {
            var currentRecipe = context.Recipes.Find(newRecipe.Id);
            if (currentRecipe != null)
            {
                context.Entry(currentRecipe).CurrentValues.SetValues(newRecipe);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var recipe = context.Recipes.Find(id);
            if (recipe != null)
            {
                context.Recipes.Remove(recipe);
                context.SaveChanges();
            }
        }
    }
}
