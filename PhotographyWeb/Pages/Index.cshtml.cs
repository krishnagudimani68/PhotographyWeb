using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace PhotographyWeb.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        // Dependency Injection container safely supplies configurations and HTTP client pools
        public IndexModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync(string clientName, string clientEmail, string clientPhone, string clientService)
        {
            if (string.IsNullOrEmpty(clientName) || string.IsNullOrEmpty(clientPhone))
            {
                return Page();
            }

            // 1. Format the text layout into a clean presentation string
            string messageBody = $"New Booking Inquiry - SVM Photography\n\n" +
                                 $"Name: {clientName}\n" +
                                 $"Email: {clientEmail}\n" +
                                 $"Phone: {clientPhone}\n" +
                                 $"Service: {clientService}";

            // 2. Safely read credentials from appsettings.json
            string accountSid = _configuration["Twilio:AccountSid"];
            string authToken = _configuration["Twilio:AuthToken"];

            string ownerNumber = "whatsapp:+919113669561";
            string twilioNumber = "whatsapp:+14155238886";

            // Initialize optimization handler using standard factory creation mechanics
            var client = _httpClientFactory.CreateClient();

            var plainCredentials = $"{accountSid}:{authToken}";
            var base64Credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(plainCredentials));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64Credentials);

            var routeContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("To", ownerNumber),
                new KeyValuePair<string, string>("From", twilioNumber),
                new KeyValuePair<string, string>("Body", messageBody)
            });

            // Dispatches text data out via Twilio API endpoint securely
            string endpointUrl = $"https://api.twilio.com/2010-04-01/Accounts/{accountSid}/Messages.json";
            await client.PostAsync(endpointUrl, routeContent);

            // Populates TempData token value for the SweetAlert2 popup execution hook
            TempData["StatusMessage"] = "Thank you! Your details have been sent directly to the team.";

            // 💡 Drops all form scroll history states and clears out anchor jumps instantly
            return LocalRedirect("/");
        }
    }
}