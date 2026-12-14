using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LetHimCook
{
    internal class Judgment
    {
        // Удаление рецепта
        public static void DeleteRec(Recipes recipe, Users user)
        {
            var comments = Core.Context.Comments
                .Where(c => c.RecipeID == recipe.ID).ToList();

            foreach (var comment in comments)
                Core.Context.Comments.Remove(comment);

            var favorites = Core.Context.Favorites
                .Where(f => f.RecipeID == recipe.ID).ToList();

            foreach (var favorite in favorites)
                Core.Context.Favorites.Remove(favorite);

            var recipeTags = Core.Context.RecipeTags
                .Where(rt => rt.RecipeID == recipe.ID).ToList();

            foreach (var tag in recipeTags)
                Core.Context.RecipeTags.Remove(tag);

            var collectionRecipes = Core.Context.CollectionRecipe
                .Where(cr => cr.RecipeID == recipe.ID).ToList();

            foreach (var cr in collectionRecipes)
                Core.Context.CollectionRecipe.Remove(cr);

            var reports = Core.Context.Reports
                .Where(r => r.RecipeID == recipe.ID).ToList();

            foreach (var report in reports)
                Core.Context.Reports.Remove(report);

            var recipeToDelete = Core.Context.Recipes.Find(recipe.ID);

            if (recipeToDelete != null)
                Core.Context.Recipes.Remove(recipeToDelete);

            Core.Context.SaveChanges();
            user.Recipes.Remove(recipe);
        }

        // Удаление поста
        public static void DeletePost(BlogPosts post, Users user)
        {
            // Удаляем комментарии
            var comments = Core.Context.Comments
                .Where(c => c.PostID == post.ID).ToList();

            foreach (var comment in comments)
                Core.Context.Comments.Remove(comment);

            // Удаляем репорты
            var reports = Core.Context.Reports
                .Where(r => r.PostID == post.ID).ToList();

            foreach (var report in reports)
                Core.Context.Reports.Remove(report);

            // Удаляем связанные теги
            var recipeTags = Core.Context.RecipeTags
                .Where(rt => rt.BlogID == post.ID).ToList();

            foreach (var tag in recipeTags)
                Core.Context.RecipeTags.Remove(tag);

            // Удаляем сам пост
            var postToDelete = Core.Context.BlogPosts.Find(post.ID);

            if (postToDelete != null)
                Core.Context.BlogPosts.Remove(postToDelete);

            Core.Context.SaveChanges();
            user.BlogPosts.Remove(post);
        }

        // Удаление коллекции
        public static void DeleteCollection(Collections collection, Users user)
        {
            // Удаляем комментарии
            var comments = Core.Context.Comments
                .Where(c => c.CollectionID == collection.ID).ToList();

            foreach (var comment in comments)
                Core.Context.Comments.Remove(comment);

            // Удаляем репорты
            var reports = Core.Context.Reports
                .Where(r => r.CollectionID == collection.ID).ToList();

            foreach (var report in reports)
                Core.Context.Reports.Remove(report);

            // Удаляем связанные теги
            var recipeTags = Core.Context.RecipeTags
                .Where(rt => rt.CollectionID == collection.ID).ToList();

            foreach (var tag in recipeTags)
                Core.Context.RecipeTags.Remove(tag);

            // Удаляем связи коллекции с рецептами
            var collectionRecipes = Core.Context.CollectionRecipe
                .Where(cr => cr.CollectionID == collection.ID).ToList();

            foreach (var cr in collectionRecipes)
                Core.Context.CollectionRecipe.Remove(cr);

            // Удаляем саму коллекцию
            var collectionToDelete = Core.Context.Collections.Find(collection.ID);

            if (collectionToDelete != null)
                Core.Context.Collections.Remove(collectionToDelete);

            Core.Context.SaveChanges();
            user.Collections.Remove(collection);
        }
    }
}