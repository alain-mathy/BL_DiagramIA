using BL_DiagramIA.Shared.DTOs;
using BL_DiagramIA.Shared.Interfaces;
using System.Text;
using System.Text.Json;

namespace BL_DiagramIA.Services
{
    public class ServerDiagramService : IDiagramService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public ServerDiagramService(IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<DiagramResponse> GenerateDiagramAsync(DiagramRequest request)
        {
            var apiKey = _config["Gemini:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                return new DiagramResponse { Success = false, ErrorMessage = "Clé API Gemini manquante." };

            var host = string.Join(".", "generativelanguage", "googleapis", "com");
            var url = $"https://{host}/v1beta/models/gemini-3.5-flash-lite:generateContent?key={apiKey}";

            var systemPrompt = $@"Tu es un architecte logiciel expert en Mermaid.js. 
                Génère uniquement du code Mermaid valide de type '{request.DiagramType}' correspondant à la demande.
                RÈGLES STRICTES :
                1. Ne mets AUCUNE balise markdown (pas de ```mermaid ni de ```), pas d'introduction, pas d'explication.
                2. Pour un sequenceDiagram, déclare toujours les participants au début avec des alias simples sans tirets ni accents (ex: participant Client as Client, participant Stock as Service Stock) et utilise uniquement ces alias dans les flèches.
                3. Évite les caractères spéciaux (parenthèses, guillemets, tirets) dans les noms des nœuds ou participants.";


            var payload = new
            {
                contents = new[]
                {
                new { parts = new[] { new { text = $"{systemPrompt}\n\nDemande utilisateur : {request.Prompt}" } } }
            }
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            var jsonResponse = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new DiagramResponse
                {
                    Success = false,
                    ErrorMessage = $"Erreur Google ({(int)response.StatusCode}) : {jsonResponse}"
                };
            }

            using var doc = JsonDocument.Parse(jsonResponse);

            try
            {
                var generatedText = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? string.Empty;

                generatedText = generatedText.Replace("```mermaid", "").Replace("```", "").Trim();
                return new DiagramResponse { Success = true, MermaidCode = generatedText };
            }
            catch (Exception ex)
            {
                return new DiagramResponse { Success = false, ErrorMessage = $"Format de réponse inattendu : {ex.Message} | Brut : {jsonResponse}" };
            }

        }
    }
}
