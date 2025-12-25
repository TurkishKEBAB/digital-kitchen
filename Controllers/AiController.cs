using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Kiler.Controllers
{
    public class AiController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public AiController(IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = new HttpClient();
        }

        // 1. TARİF ÜRETME METODU
        [HttpPost]
        public async Task<IActionResult> TarifUret([FromBody] TarifIstegi model)
        {
            // Frontend { Malzemeler: "..." } gönderiyor
            return await GeminiyeSor(
                $"Sen bir usta şefsin. Elimdeki malzemeler: {model.Malzemeler}. Bana güzel bir tarif ver."
            );
        }

        // 2. PİŞİRME TEKNİĞİ METODU
        [HttpPost]
        public async Task<IActionResult> TeknikBilgi([FromBody] TeknikIstegi model)
        {
            // Frontend { Teknik: "..." } gönderiyor
            return await GeminiyeSor(
                $"Sen bir mutfak eğitmenisin. Kullanıcı sana şu pişirme tekniğini sordu: '{model.Teknik}'. Bu tekniği amatör bir aşçının anlayacağı dilde, nerede kullanıldığını ve püf noktalarını madde madde anlat."
            );
        }

        // 3. TARİF İYİLEŞTİRME / DOKTOR MODU
        [HttpPost]
        public async Task<IActionResult> TarifIyilestir([FromBody] IyilestirmeIstegi model)
        {
            // Frontend { Talep: "..." } gönderiyor
            var prompt = $"Sen profesyonel bir mutfak danışmanı ve tarif doktorusun. " +
                         $"Kullanıcı sana bir metin gönderdi. Bu metin bir yemek tarifi, bir mutfak sorunu veya bir revizyon isteği olabilir.\n\n" +
                         $"KULLANICI METNİ: '{model.Talep}'\n\n" +
                         $"GÖREVİN:\n" +
                         $"1. Eğer bu bir tarifse ve kullanıcı değişiklik istiyorsa (örn: 'bunu şekersiz yap'), tarifi revize et.\n" +
                         $"2. Eğer bu bir hataysa (örn: 'yemeğim yandı'), kurtarma yöntemleri öner.\n" +
                         $"3. Cevabı her zaman samimi, yapıcı ve bir şef tonunda ver.\n" +
                         $"4. Önce kısaca ne yapacağını söyle, sonra (varsa) yeni tarifi madde madde yaz.";

            return await GeminiyeSor(prompt);
        }

        // --- ORTAK YARDIMCI METOD (Kod tekrarını önlemek için) ---
        private async Task<IActionResult> GeminiyeSor(string prompt)
        {
            var apiKey = _configuration["GeminiApiKey"];
            if (string.IsNullOrEmpty(apiKey)) return BadRequest("API Anahtarı bulunamadı.");

            // Model: gemini-2.5-flash
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";
            
            var requestBody = new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } }
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(url, jsonContent);
                var responseString = await response.Content.ReadAsStringAsync();
                return Ok(responseString);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Hata: " + ex.Message);
            }
        }

    } // Class burada bitiyor (Parantezleri kontrol ettim, doğru)

    // --- MODELLER ---
    // Frontend'den gelen JSON verilerini karşılayan sınıflar

    public class TarifIstegi
    {
        public string Malzemeler { get; set; }
    }

    public class TeknikIstegi
    {
        public string Teknik { get; set; }
    }

    public class IyilestirmeIstegi
    {
        public string Talep { get; set; }
    }
}