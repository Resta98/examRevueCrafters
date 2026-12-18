using RevueCraftersSystem.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;


namespace RevueCraftersSystem
{
    public class Tests
    {
        private const string baseUrl = "http://144.91.123.158:91";
        private const string Email = "rayko.test@test.bg";
        private const string Password = "Test1234!";

        private static RestClient client = null;
        private static string? lastCreatedRevueId;
        private static string? createdRevueTitle;
        private const string NonExistingRevueId = "19";

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            var loginClient = new RestClient(baseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
                email = Email,
                password = Password
            });
            RestResponse<AuthenticationDTO> loginResponse = await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);

            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed");
            Assert.That(loginResponse.Data.AccessToken, Is.Not.Null.And.Not.Empty, "Access token is null or empty");

            client = new RestClient(new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(loginResponse.Data.AccessToken)
            });
        }
        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }
        public void Setup()
        {
        }

        [Test, Order(1)]
        public async Task CreateNewRevue_WithTheRequiredFields_ShouldSucceed()
        {
            createdRevueTitle = $"Test revue {DateTime.UtcNow.Ticks}";
            var request = new RestRequest("/api/Revue/Create", Method.Post);
            request.AddJsonBody(new RevueDTO
            {
                Title = createdRevueTitle,
                Url = "",
                Description = "A revue created by an API test."
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully created!"));
        }

        [Test, Order(2)]
        public async Task GetAllRevues_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Revue/All", Method.Get);
            RestResponse<List<RevueDTO>> response = await client.ExecuteAsync<List<RevueDTO>>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Not.Empty);

            var createdRevue = response.Data!.SingleOrDefault(revue => revue.Title == createdRevueTitle);
            lastCreatedRevueId = createdRevue?.RevueId ?? createdRevue?.Id;
            Assert.That(lastCreatedRevueId, Is.Not.Null.And.Not.Empty, "The GET response did not include an ID for the revue created by the first test.");
        }

        [Test, Order(3)]
        public async Task EditLastCreatedRevue_ShouldSucceed()
        {
            Assert.That(lastCreatedRevueId, Is.Not.Null.And.Not.Empty, "No revue ID was stored from the create test.");

            var request = new RestRequest("/api/Revue/Edit", Method.Put);
            request.AddQueryParameter("revueId", lastCreatedRevueId);
            request.AddJsonBody(new RevueDTO
            {
                Title = "Edited test revue",
                Url = "",
                Description = "An edited revue from an API test."
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Expected HTTP 200 but received {(int)response.StatusCode} ({response.StatusCode}). API response: {response.Content}");
            Assert.That(response.Data?.Msg, Is.EqualTo("Edited successfully"));
        }

        [Test, Order(4)]
        public async Task DeleteEditedRevue_ShouldSucceed()
        {
            Assert.That(lastCreatedRevueId, Is.Not.Null.And.Not.Empty, "No revue ID was stored from the create test.");

            var request = new RestRequest("/api/Revue/Delete", Method.Delete);
            request.AddQueryParameter("revueId", lastCreatedRevueId);

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Expected HTTP 200 but received {(int)response.StatusCode} ({response.StatusCode}). API response: {response.Content}");
            Assert.That(response.Data?.Msg, Is.EqualTo("The revue is deleted!"));
        }

        [Test, Order(5)]
        public async Task CreateRevueWithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Revue/Create", Method.Post);
            request.AddJsonBody(new
            {
                url = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest),
                $"Expected HTTP 400 but received {(int)response.StatusCode} ({response.StatusCode}). API response: {response.Content}");
        }

        [Test, Order(6)]
        public async Task EditNonExistingRevue_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Revue/Edit", Method.Put);
            request.AddQueryParameter("revueId", NonExistingRevueId);
            request.AddJsonBody(new RevueDTO
            {
                Title = "Non-existing revue",
                Url = "",
                Description = "This revue does not exist."
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest),
                $"Expected HTTP 400 but received {(int)response.StatusCode} ({response.StatusCode}). API response: {response.Content}");
            Assert.That(response.Data?.Msg, Is.EqualTo("There is no such revue!"));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingRevue_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Revue/Delete", Method.Delete);
            request.AddQueryParameter("revueId", NonExistingRevueId);

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest),
                $"Expected HTTP 400 but received {(int)response.StatusCode} ({response.StatusCode}). API response: {response.Content}");
            Assert.That(response.Data?.Msg, Is.EqualTo("There is no such revue!"));
        }
    }
}
