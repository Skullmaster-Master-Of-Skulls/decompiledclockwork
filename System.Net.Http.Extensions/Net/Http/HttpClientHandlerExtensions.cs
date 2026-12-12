using System;

namespace System.Net.Http
{
	/// <summary>
	/// Extension methods for <see cref="T:System.Net.Http.HttpClientHandler" /> which expose differences in platform specific capabilities.
	/// </summary>
	// Token: 0x02000002 RID: 2
	public static class HttpClientHandlerExtensions
	{
		/// <summary>
		/// Gets a value that indicates if <see cref="P:System.Net.Http.HttpClientHandler.AllowAutoRedirect">HttpClientHandler.AllowAutoRedirect</see> is supported by the handler.
		/// When this property is true and <see cref="P:System.Net.Http.HttpClientHandler.SupportsRedirectConfiguration">HttpClientHandler.SupportsRedirectConfiguration</see> is false, setting <see cref="P:System.Net.Http.HttpClientHandler.AllowAutoRedirect">HttpClientHandler.AllowAutoRedirect</see> to true will cause the system default to be used for <see cref="P:System.Net.Http.HttpClientHandler.MaximumAutomaticRedirections">HttpClientHandler.MaximumAutomaticRedirections</see>.
		/// </summary>
		/// <param name="handler">The <see cref="T:System.Net.Http.HttpClientHandler" /> to check.</param>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the if the handler supports configuration settings for the <see cref="P:System.Net.Http.HttpClientHandler.AllowAutoRedirect" /> property; otherwise false.</returns>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public static bool SupportsAllowAutoRedirect(this HttpClientHandler handler)
		{
			return true;
		}

		/// <summary>
		/// Gets a value that indicates if <see cref="P:System.Net.Http.HttpClientHandler.PreAuthenticate" /> is supported by the handler.
		/// </summary>
		/// <param name="handler">The <see cref="T:System.Net.Http.HttpClientHandler" /> to check.</param>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the if the handler supports configuration settings for the <see cref="P:System.Net.Http.HttpClientHandler.PreAuthenticate" /> property; otherwise false.</returns>
		// Token: 0x06000002 RID: 2 RVA: 0x000020D3 File Offset: 0x000002D3
		public static bool SupportsPreAuthenticate(this HttpClientHandler handler)
		{
			return true;
		}

		/// <summary>
		/// Gets a value that indicates if <see cref="P:System.Net.Http.HttpClientHandler.ProtocolVersion" />, <see cref="P:System.Net.Http.HttpRequestMessage.ProtocolVersion">HttpRequestMessage.ProtocolVersion</see>, and <see cref="P:System.Net.Http.HttpResponseMessage.ProtocolVersion">HttpResponseMessage.ProtocolVersion</see> are supported by the handler.
		/// </summary>
		/// <param name="handler">The <see cref="T:System.Net.Http.HttpClientHandler" /> to check.</param>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the if the handler supports configuration settings for the <see cref="P:System.Net.Http.HttpClientHandler.ProtocolVersion" />, <see cref="P:System.Net.Http.HttpRequestMessage.ProtocolVersion">HttpRequestMessage.ProtocolVersion</see>, and <see cref="P:System.Net.Http.HttpResponseMessage.ProtocolVersion">HttpResponseMessage.ProtocolVersion</see> properties; otherwise false.</returns>
		// Token: 0x06000003 RID: 3 RVA: 0x000020D6 File Offset: 0x000002D6
		public static bool SupportsProtocolVersion(this HttpClientHandler handler)
		{
			return true;
		}

		/// <summary>
		/// Gets a value that indicates if <see cref="P:System.Net.Http.HttpRequestMessage.Headers">HttpRequestMessage.Headers</see> with <see cref="P:System.Net.Http.HttpRequestHeaders.TransferEncodingChunked" /> or <see cref="P:System.Net.Http.HttpRequestHeaders.TransferEncoding" /> header value of 'chunked' is supported by the handler.
		/// </summary>
		/// <param name="handler">The <see cref="T:System.Net.Http.HttpClientHandler" /> to check.</param>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the if the handler supports setting <see cref="P:System.Net.Http.HttpRequestMessage.Headers">HttpRequestMessage.Headers</see> with <see cref="P:System.Net.Http.HttpRequestHeaders.TransferEncodingChunked" /> or <see cref="P:System.Net.Http.HttpRequestHeaders.TransferEncoding" /> header value of 'chunked'; otherwise false.</returns>
		// Token: 0x06000004 RID: 4 RVA: 0x000020D9 File Offset: 0x000002D9
		public static bool SupportsTransferEncodingChunked(this HttpClientHandler handler)
		{
			return true;
		}

		/// <summary>
		/// Gets a value that indicates if <see cref="P:System.Net.Http.HttpClientHandler.UseProxy" /> is supported by the handler.
		/// When this property is true and <see cref="P:System.Net.Http.HttpClientHandler.SupportsProxy">HttpClientHandler.SupportsProxy</see> is false, setting <see cref="P:System.Net.Http.HttpClientHandler.UseProxy">HttpClientHandler.UseProxy</see> to true will cause the system default to be used for <see cref="P:System.Net.Http.HttpClientHandler.Proxy">HttpClientHandler.Proxy</see>.
		/// </summary>
		/// <param name="handler">The <see cref="T:System.Net.Http.HttpClientHandler" /> to check.</param>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the if the handler supports configuration settings for the <see cref="P:System.Net.Http.HttpClientHandler.UseProxy" /> property; otherwise false.</returns>
		// Token: 0x06000005 RID: 5 RVA: 0x000020DC File Offset: 0x000002DC
		public static bool SupportsUseProxy(this HttpClientHandler handler)
		{
			return true;
		}
	}
}
