using Moq;
using NUnit.Framework.Legacy;
using System.Linq;

namespace assignmentmoq
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }


        [Test]
        public void GetProductName()
        {
            
            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(repo => repo.GetProductById(1))
                    .Returns(new Product { Id = 1, Name = "Laptop" });

            var service = new ProductService(mockRepo.Object);

           
            var result = service.GetProductName(1);

           
            Assert.That( result,Is.EqualTo("Laptop"));
        }

        [Test]
        public void PrductNotFound()
        {

            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(repo => repo.GetProductById(2))
                    .Returns((Product)null);

            var service = new ProductService(mockRepo.Object);


            var result = service.GetProductName(2);


            Assert.That(result, Is.EqualTo("Unknown"));

        }
        [Test]
        public void MoqTest1()
        {
            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(repo => repo.GetProductById(1))
                    .Returns(new Product { Id = 1, Name = "Laptop" });

            var service = new ProductService(mockRepo.Object);


            var result = service.GetProductName(1);


            Assert.That(result, Is.EqualTo("Laptop"));
            mockRepo.Verify(c => c.GetProductById(1), Times.Once);

        }
        [Test]
        public void MoqTest2()
        {
            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(repo => repo.GetProductById(0))
                    .Throws(new InvalidOperationException("Database error"));

            var service = new ProductService(mockRepo.Object);


            var result = service.GetProductName(0);


            Assert.That(result, Is.EqualTo("Error"));
            


        }
        [Test]
        public void GetProductName1()
        {

            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(repo => repo.GetAllProducts())
                    .Returns( new List<Product> { new Product { Id = 1, Name = "Laptop" }, new Product { Id = 2, Name = "Phone" }, new Product { Id = 3, Name = "Tablet" } });

            var service = new ProductService(mockRepo.Object);


            var result = service.GetAllProductNames();


            Assert.That(result.Contains("Phone"), Is.True);

            Assert.That( result.Count,Is.EqualTo(3));
            CollectionAssert.AreEquivalent(new[] { "Laptop", "Phone", "Tablet" }, result);



        }


        [Test]
        public void GetProductName_ReturnsCorrectName_BasedOnId()
        {
            // Arrange
            var mockRepo = new Mock<IProductRepository>();

            mockRepo.Setup(repo => repo.GetProductById(It.IsAny<int>()))
                    .Returns<int>(id =>
                    {
                        if (id == 1) return new Product { Id = 1, Name = "Laptop" };
                        if (id == 2) return new Product { Id = 2, Name = "Phone" };
                        return null;
                    });

            var service = new ProductService(mockRepo.Object);

            // Act & Assert
            Assert.AreEqual("Laptop", service.GetProductName(1));
            Assert.AreEqual("Phone", service.GetProductName(2));
            Assert.AreEqual("Unknown", service.GetProductName(3));
        }


    }


}
    
