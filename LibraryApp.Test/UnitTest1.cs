using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Controllers;
using System.Linq;

namespace LibraryApp.Test
{
    [TestFixture]
    public class LibraryTests
    {
        private LibraryContext context;
        private UserController controller;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(databaseName: "LibraryTestDB_" + System.Guid.NewGuid().ToString())
                .Options;

            context = new LibraryContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            // Базов тестов потребител
            var user = new User
            {
                Id = 1,
                FirstName = "Ivan",
                LastName = "Petrov",
                Age = 25,
                Username = "ivan_p",
                Password = "securepassword123",
                Email = "ivan@abv.bg"
            };
            context.Users.Add(user);
            context.SaveChanges();

            controller = new UserController(context);
        }

        [TearDown]
        public void TearDown()
        {
            context.Dispose();
        }

        [Test]
        public void GetAll_ReturnsCorrectCount()
        {
            var result = controller.GetAll();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Ivan", result[0].FirstName);
        }

        [Test]
        public void GetById_ValidId_ReturnsUser()
        {
            var res = controller.GetById(1);
            Assert.IsNotNull(res);
            Assert.AreEqual("Petrov", res.LastName);
        }

        [Test]
        public void GetById_InvalidId_ReturnsNull()
        {
            var res = controller.GetById(999);
            Assert.IsNull(res);
        }

        [Test]
        public void Add_InsertsUserSuccessfully()
        {
            var newUser = new User
            {
                Id = 2,
                FirstName = "Maria",
                LastName = "Georgieva",
                Age = 30,
                Username = "maria_g",
                Email = "maria@gmail.com",
                Password = "password789"
            };

            controller.Add(newUser);

            var added = context.Users.FirstOrDefault(u => u.FirstName == "Maria");
            Assert.IsNotNull(added);
            Assert.AreEqual(30, added.Age);
        }

        [Test]
        public void Update_ModifiesExistingUser()
        {
            var updatedData = new User
            {
                Id = 1,
                FirstName = "Ivan-Alex",
                LastName = "Petrov",
                Age = 26,
                Username = "ivan_p",
                Email = "alex@abv.bg",
                Password = "securepassword123"
            };

            controller.Update(updatedData);

            var updated = context.Users.Find(1);
            Assert.IsNotNull(updated);
            Assert.AreEqual("Ivan-Alex", updated.FirstName);
            Assert.AreEqual(26, updated.Age);
            Assert.AreEqual("alex@abv.bg", updated.Email);
        }

        [Test]
        public void Delete_RemovesUserFromDatabase()
        {
            controller.Delete(1);
            var deleted = context.Users.Find(1);
            Assert.IsNull(deleted);
        }
    }
}