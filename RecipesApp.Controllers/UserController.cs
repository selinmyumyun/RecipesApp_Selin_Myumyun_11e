using RecipesApp.Data.Context;
using RecipesApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipesApp.Controllers
{
    public class UserController
    {
        private MyContext context;

        
        public UserController(MyContext context)
        {
            this.context = context;
        }

        
        public List<User> GetAll() => context.Users.ToList();

        
        public User GetById(int id) => context.Users.Find(id);

        
        public void Add(User user)
        {
            context.Users.Add(user);
            context.SaveChanges();
        }

       
        public void Update(User newUser)
        {
            var currentUser = context.Users.Find(newUser.Id);
            if (currentUser != null)
            {
                context.Entry(currentUser).CurrentValues.SetValues(newUser);
                context.SaveChanges();
            }
        }

        
        public void Delete(int id)
        {
            var user = context.Users.Find(id);
            if (user != null)
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
        }
    }
}
