using System.Text.Json.Serialization;

namespace Electro.Domain.Shared
{
    public class ServiceResponse<T>
    {
        //In Data va qualsiasi tipo di dato utile come Log
        public T? Data { get; set; }
        public bool Success { get; set; } = true;
        public string Message { get; set; } = "";
        [JsonIgnore]
        public bool Conflitto { get; set; }
        [JsonIgnore]
        public bool Vietato { get; set; }
        [JsonIgnore]
        public bool Indisponibile { get; set; }
        [JsonIgnore]
        public Dictionary<string, string> Errori { get; set; } = [];

        public static ServiceResponse<T> Riuscito(T data, string message) =>
            new() { Data = data, Message = message };

        public static ServiceResponse<T> NonTrovato(string message) =>
            new() { Success = false, Message = message };

        public static ServiceResponse<T> NonPermesso(string message) =>
            new() { Success = false, Vietato = true, Message = message };

        public static ServiceResponse<T> InConflitto(string message) =>
            new() { Success = false, Conflitto = true, Message = message };

        public static ServiceResponse<T> NonAttivo(string message) =>
            new() { Success = false, Indisponibile = true, Message = message };

        public static ServiceResponse<T> NonValido(Dictionary<string, string> errori) =>
            new() { Success = false, Errori = errori };
    }
}