using BL_DiagramIA.Shared.DTOs;
using BL_DiagramIA.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_DiagramIA.Client.Services
{
    public class ClientDiagramService : IDiagramService
    {
        private readonly HttpClient _httpClient;

        public ClientDiagramService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DiagramResponse> GenerateDiagramAsync(DiagramRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/diagram/generate", request);
            var result = await response.Content.ReadFromJsonAsync<DiagramResponse>();

            return result ?? new DiagramResponse { Success = false, ErrorMessage = "Erreur de communication avec le serveur." };
        }
    }
}
