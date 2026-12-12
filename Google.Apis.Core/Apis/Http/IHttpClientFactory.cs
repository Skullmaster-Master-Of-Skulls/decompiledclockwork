using System;

namespace Google.Apis.Http
{
	/// <summary>
	/// HTTP client factory creates configurable HTTP clients. A unique HTTP client should be created for each service.
	/// </summary>
	// Token: 0x0200002E RID: 46
	public interface IHttpClientFactory
	{
		/// <summary>Creates a new configurable HTTP client.</summary>
		// Token: 0x060000FB RID: 251
		ConfigurableHttpClient CreateHttpClient(CreateHttpClientArgs args);
	}
}
