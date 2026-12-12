using System;

namespace Google.Apis.Http
{
	/// <summary> 
	/// HTTP client initializer for changing the default behavior of HTTP client. 
	/// Use this initializer to change default values like timeout and number of tries. 
	/// You can also set different handlers and interceptors like <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" />s, 
	/// <see cref="T:Google.Apis.Http.IHttpExceptionHandler" />s and <see cref="T:Google.Apis.Http.IHttpExecuteInterceptor" />s.
	/// </summary>
	// Token: 0x0200002C RID: 44
	public interface IConfigurableHttpClientInitializer
	{
		/// <summary>Initializes a HTTP client after it was created.</summary>
		// Token: 0x060000F3 RID: 243
		void Initialize(ConfigurableHttpClient httpClient);
	}
}
