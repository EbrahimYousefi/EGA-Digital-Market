using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace DGS.UI.Helper.TranslateHelper
{
    public class GoogleTranslate : IGoogleTranslate
    {
        public async Task<string> Translate(string message, string targetLanguage)
        {
            string text = string.Empty;

            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("https://google-translate1.p.rapidapi.com/language/translate/v2"),
                Headers = { { "x-rapidapi-key", "cfe1c13c89msh1af25a223d14b44p135c4ajsn8a448bac5826" }, { "x-rapidapi-host", "google-translate1.p.rapidapi.com" }, },
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                 {
                     { "q", message },
                     { "target", targetLanguage },
                     { "source", null },
                 }),
            };

            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();

                text = body;
            }

            return text;
        }
    }
}
