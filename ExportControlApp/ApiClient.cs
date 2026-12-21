using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;

namespace ExportControlApp_v1._0
{
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; private set; }
        public ApiException(string message, HttpStatusCode statusCode = 0) : base(message) { StatusCode = statusCode; }
    }

    public static class AppConnection
    {
        public static bool UseApi
        {
            get
            {
                string mode = ConfigurationManager.AppSettings["ConnectionMode"] ?? "DirectDatabase";
                if (string.Equals(mode, "Api", StringComparison.OrdinalIgnoreCase)) return true;
                if (string.Equals(mode, "DirectDatabase", StringComparison.OrdinalIgnoreCase)) return false;
                throw new ConfigurationErrorsException("ConnectionMode должен быть Api или DirectDatabase.");
            }
        }
    }

    public static class ApiClient
    {
        private static HttpClient client;
        public static ApiUserProfile CurrentUser { get; private set; }
        public static string ServerAddress { get { return GetClient().BaseAddress.ToString(); } }

        private static HttpClient GetClient()
        {
            if (client != null) return client;
            Uri address;
            string value = ConfigurationManager.AppSettings["ApiServerUrl"];
            if (!Uri.TryCreate(value, UriKind.Absolute, out address)
                || (address.Scheme != "https" && !(address.Scheme == "http" && address.IsLoopback))
                || address.UserInfo.Length != 0 || address.Query.Length != 0 || address.Fragment.Length != 0)
                throw new ConfigurationErrorsException("ApiServerUrl: укажите HTTPS-адрес сервера. HTTP разрешён только для localhost при разработке.");
            client = new HttpClient(new HttpClientHandler { UseProxy = false })
            {
                BaseAddress = new Uri(address.ToString().TrimEnd('/') + "/"),
                Timeout = TimeSpan.FromSeconds(15)
            };
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        public static async Task LoginAsync(string login, string password)
        {
            ClearSession();
            var result = await SendAsync<ApiLoginResponse>(HttpMethod.Post, "api/auth/login",
                new ApiLoginRequest { Login = login, Password = password }).ConfigureAwait(false);
            if (result == null || result.User == null || string.IsNullOrWhiteSpace(result.AccessToken))
                throw new ApiException("Сервер вернул некорректный ответ при входе.");
            GetClient().DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
            CurrentUser = result.User;
        }

        public static async Task<ApiUserProfile> RefreshProfileAsync()
        {
            CurrentUser = await SendAsync<ApiUserProfile>(HttpMethod.Get, "api/auth/me").ConfigureAwait(false);
            return CurrentUser;
        }

        public static Task<ApiMaterial[]> GetMaterialsAsync() { return SendAsync<ApiMaterial[]>(HttpMethod.Get, "api/materials"); }

        public static bool HasPermission(string permission)
        {
            return CurrentUser != null && CurrentUser.Permissions != null
                && CurrentUser.Permissions.Contains(permission, StringComparer.Ordinal);
        }

        public static async Task LogoutAsync()
        {
            try
            {
                if (CurrentUser != null) await SendAsync<object>(HttpMethod.Post, "api/auth/logout").ConfigureAwait(false);
            }
            finally { ClearSession(); }
        }

        private static void ClearSession()
        {
            if (client != null) client.DefaultRequestHeaders.Authorization = null;
            CurrentUser = null;
        }

        private static async Task<T> SendAsync<T>(HttpMethod method, string path, object body = null)
        {
            try
            {
                using (var request = new HttpRequestMessage(method, path))
                {
                    if (body != null)
                    {
                        using (var buffer = new MemoryStream())
                        {
                            Serializer(body.GetType()).WriteObject(buffer, body);
                            request.Content = new ByteArrayContent(buffer.ToArray());
                            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
                        }
                    }
                    using (var response = await GetClient().SendAsync(request).ConfigureAwait(false))
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            string message = response.StatusCode == HttpStatusCode.Unauthorized
                                ? "Неверный логин или пароль, либо сеанс завершён. Войдите в систему снова."
                                : response.StatusCode == HttpStatusCode.Forbidden ? "Недостаточно прав для этой операции."
                                : (int)response.StatusCode == 429 ? "Слишком много попыток входа. Повторите через минуту."
                                : response.StatusCode == HttpStatusCode.ServiceUnavailable ? "Сервер временно не может обратиться к базе данных."
                                : "Сервер не выполнил запрос. HTTP " + (int)response.StatusCode;
                            if (response.StatusCode == HttpStatusCode.Conflict || response.StatusCode == HttpStatusCode.BadRequest)
                            {
                                try
                                {
                                    using (var error = new MemoryStream(await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false)))
                                    {
                                        var problem = (ApiProblem)Serializer(typeof(ApiProblem)).ReadObject(error);
                                        if (!string.IsNullOrWhiteSpace(problem.Title)) message = problem.Title;
                                    }
                                }
                                catch (System.Runtime.Serialization.SerializationException) { }
                            }
                            throw new ApiException(message, response.StatusCode);
                        }
                        if (response.StatusCode == HttpStatusCode.NoContent) return default(T);
                        byte[] data = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                        using (var stream = new MemoryStream(data)) return (T)Serializer(typeof(T)).ReadObject(stream);
                    }
                }
            }
            catch (HttpRequestException) { throw new ApiException("Не удалось связаться с сервером. Проверьте адрес сервера и подключение к сети."); }
            catch (TaskCanceledException) { throw new ApiException("Сервер не ответил вовремя. Повторите попытку."); }
            catch (System.Runtime.Serialization.SerializationException) { throw new ApiException("Сервер вернул ответ в неожиданном формате."); }
        }
        private static DataContractJsonSerializer Serializer(Type type) { return new DataContractJsonSerializer(type,
            new DataContractJsonSerializerSettings { UseSimpleDictionaryFormat = true }); }
        public static Task<T> PostAsync<T>(string path, object body) { return SendAsync<T>(HttpMethod.Post, path, body); }
    }
}
