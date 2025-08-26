using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Servives
{
    public class CarsServices
    {
        private readonly HttpClient httpClient;

        public CarsServices(string token = "")
        {
            var baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException("AppSettings 'ApiBaseUrl' belum di-set di Web.config");

            // Handler ini membantu kalau dev-certs belum trusted (opsional, DEV ONLY)
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            httpClient = new HttpClient(handler);
            httpClient.BaseAddress = new Uri(baseUrl);

            if (!string.IsNullOrEmpty(token))
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<List<Car>> GetCars()
        {
            try
            {
                // Coba endpoint plural (umum di ASP.NET Core dengan [controller] = CarsController)
                var res = await httpClient.GetAsync("/api/Cars");
                var body = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                {
                    // Coba endpoint alternatif (barangkali controllernya singular: CarController -> /api/Car)
                    var resAlt = await httpClient.GetAsync("/api/Car");
                    var bodyAlt = await resAlt.Content.ReadAsStringAsync();

                    if (!resAlt.IsSuccessStatusCode)
                    {
                        throw new Exception(
                            $"GET /api/Cars gagal ({(int)res.StatusCode} {res.ReasonPhrase}) body: {body}\n" +
                            $"GET /api/Car  gagal ({(int)resAlt.StatusCode} {resAlt.ReasonPhrase}) body: {bodyAlt}");
                    }

                    return JsonConvert.DeserializeObject<List<Car>>(bodyAlt);
                }

                return JsonConvert.DeserializeObject<List<Car>>(body);
            }
            catch (HttpRequestException ex)
            {
                // Biasanya muncul kalau sertifikat HTTPS/dev-certs belum trusted
                throw new Exception($"HTTP error saat ambil cars: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Gagal ambil cars: {ex.Message}");
            }
        }
    }
}
