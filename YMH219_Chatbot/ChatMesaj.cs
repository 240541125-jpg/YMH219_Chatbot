using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    public class ChatMesaj
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; }

        [JsonPropertyName("content")]
        public string Icerik { get; set; }

        [JsonPropertyName("images")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<string> GorsellerBase64 { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime ZamanDamgasi { get; set; }

        public ChatMesaj()
        {
            Rol = "user";
            Icerik = string.Empty;
            ZamanDamgasi = DateTime.Now;
        }

        public ChatMesaj(string rol, string icerik, List<string> gorsellerBase64 = null)
        {
            Rol = rol;
            Icerik = icerik;
            GorsellerBase64 = gorsellerBase64;
            ZamanDamgasi = DateTime.Now;
        }
    }
}