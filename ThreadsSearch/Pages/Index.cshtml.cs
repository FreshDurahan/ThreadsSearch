using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json.Serialization;

namespace ThreadsSearch.Pages
{

	public class IndexModel : PageModel
	{
		private const string fields = "id,permalink,text,timestamp,is_reply ";

		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IConfiguration _configuration;

		public IndexModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
		{
			_httpClientFactory = httpClientFactory;
			_configuration = configuration;
		}

		[BindProperty(SupportsGet = true)]
		public string? SearchTerm { get; set; }


		[BindProperty(SupportsGet = true)]
		public bool IncludeReplies { get; set; }

		public string ErrorMessage { get; set; } = string.Empty;


		public List<ThreadItem> SearchResults { get; set; }


		public async Task OnGetAsync()
		{
			var accessToken = _configuration["ThreadsApi:AccessToken"];
			var client = _httpClientFactory.CreateClient();

			if (!string.IsNullOrEmpty(SearchTerm))
			{
				var encodedSearch = Uri.EscapeDataString(SearchTerm);

				var url = $"https://graph.threads.net/keyword_search" +
			  $"?q={encodedSearch}" +
			  $"&search_type=TOP" +
			  $"&fields={fields}" +
			  $"&access_token={accessToken}";

				var response = await client.GetFromJsonAsync<Root>(url);

				var results = response?.Data;



				if (response!= null && response.Data.Count > 0)
				{
					if(!IncludeReplies)
					{
						results = response.Data.Where(item => !item.IsReply.GetValueOrDefault()).ToList();
					}

					SearchResults = results;
				}
				else
				{
					ErrorMessage = "Keine Ergebnisse gefunden.";
				}
			}
		}





		public record Root(
	[property: JsonPropertyName("data")] List<ThreadItem> Data
);

		public record ThreadItem(
			[property: JsonPropertyName("id")] string Id,
			[property: JsonPropertyName("text")] string? Text,
			[property: JsonPropertyName("timestamp")] string? Timestamp,
			[property: JsonPropertyName("permalink")] string? Permalink,
			[property: JsonPropertyName("is_reply")] bool? IsReply
		);



	}
}
