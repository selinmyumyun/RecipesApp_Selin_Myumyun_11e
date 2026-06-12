using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using RecipesApp.Data.Context;
using RecipesApp.Data.Models;
using RecipesApp.Controllers;
using System.Collections.Generic;

namespace RecipesApp.Test
{
    [TestFixture]
    public class UserCrudTests
    {
#pragma warning disable NUnit1032 // An IDisposable field/property should be Disposed in a TearDown method
        private MyContext context;
#pragma warning restore NUnit1032 // An IDisposable field/property should be Disposed in a TearDown method
        private UserController controller;

        [SetUp]
        public void Setup()
        {
            
            var options = new DbContextOptionsBuilder<MyContext>()
                .UseInMemoryDatabase(databaseName: "RecipesInMemoryDB")
                .Options;

            context = new MyContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

           
            var testUser = new User
            {
                Id = 1,
                FirstName = "Мария",
                LastName = "Георгиева",
                Age = 22,
                Username = "maria_g",
                Password = "securepassword",
                Email = "maria@abv.bg"
            };

            context.Users.Add(testUser);
            context.SaveChanges();

            
            controller = new UserController(context);
        }

        [Test]
        public void GetAll_ShouldReturnAllUsers()
        {
            var result = controller.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Мария", result[0].FirstName);
        }

        [Test]
        public void GetById_WithValidId_ShouldReturnUser()
        {
            var user = controller.GetById(1);
            Assert.IsNotNull(user);
            Assert.AreEqual("Георгиева", user.LastName);
        }

        [Test]
        public void Add_ShouldSuccessfullyInsertUser()
        {
            var newUser = new User
            {
                Id = 2,
                FirstName = "Георги",
                LastName = "Тодоров",
                Age = 35,
                Username = "gosho",
                Password = "password70",
                Email = "gosho@gmail.com"
            };

            controller.Add(newUser);
            var userInDb = context.Users.Find(2);

            Assert.IsNotNull(userInDb);
            Assert.AreEqual("Георги", userInDb.FirstName);
        }

        [Test]
        public void Update_ShouldModifyExistingUser()
        {
            var updatedData = new User
            {
                Id = 1,
                FirstName = "Мария-Антоанета",
                LastName = "Георгиева",
                Age = 23,
                Username = "maria_g",
                Password = "newpassword",
                Email = "maria_new@abv.bg"
            };

            controller.Update(updatedData);
            var updatedUser = context.Users.Find(1);

            Assert.AreEqual("Мария-Антоанета", updatedUser.FirstName);
            Assert.AreEqual(23, updatedUser.Age);
        }

        [Test]
        public void Delete_ShouldRemoveUserFromDatabase()
        {
            controller.Delete(1);
            var user = context.Users.Find(1);
            Assert.IsNull(user);
        }
    }
}