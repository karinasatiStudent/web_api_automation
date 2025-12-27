using Allure.NUnit;
using Allure.NUnit.Attributes;
using log4net;
using Microsoft.Extensions.Configuration;
using Shouldly;
using System.Text.Json.Serialization;
using web_api_automation.Configuration;
using web_api_automation.Model;
using log4net;

[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config", Watch = true)]

namespace web_api_automation.Tests.Tests
{
    [TestFixture]
    [AllureNUnit]
    public class BooksTest
    {
        private string baseUrl;
        private string bookID;
        private static readonly ILog log = LogManager.GetLogger(typeof(BooksTest));

        [SetUp]
        public async Task Setup()
        {
            await ApiClient.GetAccessToken();
            baseUrl = ConfigHelp.GetBaseUrl();
        }

        [Test]
        [AllureName("Get all books successfully")]
        public async Task GetAllBooks_ShouldReturnListOfBooks()
        {
            log.Info("Test 'GetAllBooks_ShouldReturnListOfBooks' started");

            try
            {
                // Arrange
                var endpoint = ConfigHelp.GetEndpoint("GetAllBooks");
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"GET request execution: {fullUrl}");

                // Act
                var response = await ApiClient.GetAsync(fullUrl);
                var responseBody = await response.Content.ReadAsStringAsync();

                log.Info($"Answer: {response.StatusCode}, Body: {responseBody}");

                // Assert
                response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
                responseBody.ShouldContain("id");
                responseBody.ShouldContain("title");
                responseBody.ShouldContain("author");
                responseBody.ShouldContain("publishedDate");
                responseBody.ShouldContain("isbn");
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'GetAllBooks_ShouldReturnListOfBooks' completed");
            }
        }

        [Test]
        [AllureName("Create a new book successfully")]
        public async Task CreateBook_ShouldReturn201()
        {

            log.Info("Test 'CreateBook_ShouldReturn201' started");

            try
            {

                // Arrange

                var uniqueId = Guid.NewGuid().ToString();

                var book = new
                {
                    title = $"C# Automation {uniqueId}",
                    author = $"Author {uniqueId}",
                    publishedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss"),
                    isbn = $"{uniqueId.Substring(0, 13)}"
                };

                var (createdBook, response) = await ApiClient.CreateBook(book);


                log.Info($"Answer: {response.StatusCode}, Body: {createdBook}");

                // Assert
                response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);
                createdBook.ShouldNotBeNull();
                createdBook.BookTitle.ShouldBe(book.title);
                createdBook.BookAuthor.ShouldBe(book.author);
                createdBook.ISBN.ShouldBe(book.isbn);
                createdBook.BookPublishedDate.ShouldBe(book.publishedDate);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'CreateBook_ShouldReturn201' completed");
            }
        }

        [Test]
        [AllureName("Get a book by ID successfully")]
        public async Task GetBookById_ShouldReturnBook()
        {
            log.Info("Test 'GetBookById_ShouldReturnBook' started");

            try
            {
                var uniqueId = Guid.NewGuid().ToString();
                var book = new
                {
                    title = $"C# Automation {uniqueId}",
                    author = $"Author {uniqueId}",
                    publishedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss"),
                    isbn = $"{uniqueId.Substring(0, 13)}"
                };
                var (createdBook, response) = await ApiClient.CreateBook(book);
                bookID = createdBook.BookId;

                log.Info($"Created book with ID: {bookID}");


                // Arrange
                var endpoint = ConfigHelp.GetEndpoint("GetBookById").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"GET request execution: {fullUrl}");

                // Act
                var responseGet = await ApiClient.GetAsync(fullUrl);
                var responseBody = await responseGet.Content.ReadAsStringAsync();

                log.Info($"Answer: {responseGet.StatusCode}, Body: {responseBody}");

                // Assert
                responseGet.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
                responseBody.ShouldContain("title");
                responseBody.ShouldContain("author");
                responseBody.ShouldContain("publishedDate");
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'GetBookById_ShouldReturnBook' completed");
            }
        }

        [Test]
        [AllureName("Get a book by ID non-existent ID")]
        public async Task GetBookById_ShouldReturnNonExistent()
        {
            log.Info("Test 'GetBookById_ShouldReturnNonExistent' started");

            try
            {
                bookID = "c21fc0be-3b45-4c3e-ba03-e305bdd1c179";


                // Arrange
                var endpoint = ConfigHelp.GetEndpoint("GetBookById").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"GET request execution: {fullUrl}");

                // Act
                var responseGet = await ApiClient.GetAsync(fullUrl);
                var responseBody = await responseGet.Content.ReadAsStringAsync();

                log.Info($"Answer: {responseGet.StatusCode}, Body: {responseBody}");

                // Assert
                responseGet.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'GetBookById_ShouldReturnNonExistent' completed");
            }
        }

        [Test]
        [AllureName("Get a book by ID Incorrect ID Format")]
        public async Task GetBookById_ShouldReturnBadRequest()
        {
            log.Info("Test 'GetBookById_ShouldReturnBadRequest' started");

            try
            {
                bookID = "!@#@!#!#";


                // Arrange
                var endpoint = ConfigHelp.GetEndpoint("GetBookById").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"GET request execution: {fullUrl}");

                // Act
                var responseGet = await ApiClient.GetAsync(fullUrl);
                var responseBody = await responseGet.Content.ReadAsStringAsync();

                log.Info($"Answer: {responseGet.StatusCode}, Body: {responseBody}");

                // Assert
                responseGet.StatusCode.ShouldBe(System.Net.HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'GetBookById_ShouldReturnBadRequest' completed");
            }
        }

        [Test]
        [AllureName("Update a book successfully")]
        public async Task UpdateBook_Successfully()
        {
            log.Info("Test 'UpdateBook_Successfully' started");

            try
            {
                var uniqueId = Guid.NewGuid().ToString();
                var book = new
                {
                    title = $"C# Automation {uniqueId}",
                    author = $"Author {uniqueId}",
                    publishedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss"),
                    isbn = $"{uniqueId.Substring(0, 13)}"
                };
                var (createdBook, response) = await ApiClient.CreateBook(book);
                bookID = createdBook.BookId;

                log.Info($"Created book with ID: {bookID}");

                // Arrange
                var endpoint = ConfigHelp.GetEndpoint("UpdateBook").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"PUT request execution: {fullUrl}");

                var updatedBook = new
                {
                    title = $"C# Automation {uniqueId}",
                    author = $"Author {uniqueId}",
                    publishedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss"),
                };

                // Act
                var responseUPD = await ApiClient.PutAsync(fullUrl, updatedBook);
                var responseBody = await responseUPD.Content.ReadAsStringAsync();

                log.Info($"Answer: {responseUPD.StatusCode}, Body: {responseBody}");

                // Assert
                responseUPD.StatusCode.ShouldBe(System.Net.HttpStatusCode.NoContent);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'UpdateBook_Successfully' completed");
            }
        }

        [Test]
        [AllureName("Update a book non-existent ID")]
        public async Task UpdateBook_ShouldReturnNonExistent()
        {
            log.Info("Test 'UpdateBook_ShouldReturnNonExistent' started");

            try
            {
                var uniqueId = Guid.NewGuid().ToString();
                bookID = "c21fc0be-3b45-4c3e-ba03-e305bdd1c179";

                // Arrange
                var endpoint = ConfigHelp.GetEndpoint("UpdateBook").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"PUT request execution: {fullUrl}");

                var updatedBook = new
                {
                    title = $"C# Automation {uniqueId}",
                    author = $"Author {uniqueId}",
                    publishedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss"),
                };

                // Act
                var responseUPD = await ApiClient.PutAsync(fullUrl, updatedBook);
                var responseBody = await responseUPD.Content.ReadAsStringAsync();

                log.Info($"Answer: {responseUPD.StatusCode}, Body: {responseBody}");

                // Assert
                responseUPD.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'UpdateBook_ShouldReturnNonExistent' completed");
            }
        }

        [Test]
        [AllureName("Update a book Incorrect ID Format")]
        public async Task UpdateBook_ShouldReturnBadRequest()
        {
            log.Info("Test 'UpdateBook_ShouldReturnBadRequest' started");

            try
            {
                var uniqueId = Guid.NewGuid().ToString();
                bookID = "!@#@!#!#";

                // Arrange
                var endpoint = ConfigHelp.GetEndpoint("UpdateBook").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"PUT request execution: {fullUrl}");

                var updatedBook = new
                {
                    title = $"C# Automation {uniqueId}",
                    author = $"Author {uniqueId}",
                    publishedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss"),
                };

                // Act
                var responseUPD = await ApiClient.PutAsync(fullUrl, updatedBook);
                var responseBody = await responseUPD.Content.ReadAsStringAsync();

                log.Info($"Answer: {responseUPD.StatusCode}, Body: {responseBody}");

                // Assert
                responseUPD.StatusCode.ShouldBe(System.Net.HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'UpdateBook_ShouldReturnBadRequest' completed");
            }
        }

        [Test]
        [AllureName("Delete a book successfully")]
        public async Task DeleteBook_Successfully()
        {
            log.Info("Test 'DeleteBook_Successfully' started");

            try
            {
                var uniqueId = Guid.NewGuid().ToString();
                var book = new
                {
                    title = $"C# Automation {uniqueId}",
                    author = $"Author {uniqueId}",
                    publishedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss"),
                    isbn = $"{uniqueId.Substring(0, 13)}"
                };
                var (createdBook, response) = await ApiClient.CreateBook(book);
                bookID = createdBook.BookId;

                log.Info($"Created book with ID: {bookID}");


                //Arrange
                var endpoint = ConfigHelp.GetEndpoint("DeleteBook").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"DELETE request execution: {fullUrl}");

                //Act
                var responseDel = await ApiClient.DeleteAsync(fullUrl);

                log.Info($"Answer: {responseDel.StatusCode}");

                //Assert
                responseDel.StatusCode.ShouldBe(System.Net.HttpStatusCode.NoContent);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'DeleteBook_Successfully' completed");
            }
        }

        [Test]
        [AllureName("Delete a book non-existent ID")]
        public async Task DeleteBook_ShouldReturnNonExistent()
        {
            log.Info("Test 'DeleteBook_ShouldReturnNonExistent' started");

            try
            {
                bookID = "c21fc0be-3b45-4c3e-ba03-e305bdd1c179";


                //Arrange
                var endpoint = ConfigHelp.GetEndpoint("DeleteBook").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"DELETE request execution: {fullUrl}");

                //Act
                var responseDel = await ApiClient.DeleteAsync(fullUrl);

                log.Info($"Answer: {responseDel.StatusCode}");

                //Assert
                responseDel.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'DeleteBook_ShouldReturnNonExistent' completed");
            }
        }

        [Test]
        [AllureName("Delete a book Incorrect ID Format")]
        public async Task DeleteBook_ShouldReturnBadRequest()
        {
            log.Info("Test 'DeleteBook_ShouldReturnBadRequest' started");

            try
            {
                bookID = "!@#@!#!#";

                //Arrange
                var endpoint = ConfigHelp.GetEndpoint("DeleteBook").Replace("{id}", bookID);
                var fullUrl = $"{baseUrl}{endpoint}";

                log.Info($"DELETE request execution: {fullUrl}");

                //Act
                var responseDel = await ApiClient.DeleteAsync(fullUrl);

                log.Info($"Answer: {responseDel.StatusCode}");

                //Assert
                responseDel.StatusCode.ShouldBe(System.Net.HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {
                log.Error("An error occurred during the test execution.", ex);
                throw;
            }
            finally
            {
                log.Info("Test 'DeleteBook_ShouldReturnBadRequest' completed");
            }
        }
    }
}
