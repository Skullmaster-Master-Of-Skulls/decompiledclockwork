using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Owin
{
	/// <summary>
	/// This wraps OWIN environment dictionary and provides strongly typed accessors.
	/// </summary>
	// Token: 0x02000010 RID: 16
	public interface IOwinResponse
	{
		/// <summary>
		/// Gets the OWIN environment.
		/// </summary>
		/// <returns>The OWIN environment.</returns>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600008F RID: 143
		IDictionary<string, object> Environment { get; }

		/// <summary>
		/// Gets the request context.
		/// </summary>
		/// <returns>The request context.</returns>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000090 RID: 144
		IOwinContext Context { get; }

		/// <summary>
		/// Gets or sets the optional owin.ResponseStatusCode.
		/// </summary>
		/// <returns>The optional owin.ResponseStatusCode, or 200 if not set.</returns>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000091 RID: 145
		// (set) Token: 0x06000092 RID: 146
		int StatusCode { get; set; }

		/// <summary>
		/// Gets or sets the the optional owin.ResponseReasonPhrase.
		/// </summary>
		/// <returns>The the optional owin.ResponseReasonPhrase.</returns>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000093 RID: 147
		// (set) Token: 0x06000094 RID: 148
		string ReasonPhrase { get; set; }

		/// <summary>
		/// Gets or sets the owin.ResponseProtocol.
		/// </summary>
		/// <returns>The owin.ResponseProtocol.</returns>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000095 RID: 149
		// (set) Token: 0x06000096 RID: 150
		string Protocol { get; set; }

		/// <summary>
		/// Gets the response header collection.
		/// </summary>
		/// <returns>The response header collection.</returns>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000097 RID: 151
		IHeaderDictionary Headers { get; }

		/// <summary>
		/// Gets a collection used to manipulate the Set-Cookie header.
		/// </summary>
		/// <returns>A collection used to manipulate the Set-Cookie header.</returns>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000098 RID: 152
		ResponseCookieCollection Cookies { get; }

		/// <summary>
		/// Gets or sets the Content-Length header.
		/// </summary>
		/// <returns>The Content-Length header.</returns>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000099 RID: 153
		// (set) Token: 0x0600009A RID: 154
		long? ContentLength { get; set; }

		/// <summary>
		/// Gets or sets the Content-Type header.
		/// </summary>
		/// <returns>The Content-Type header.</returns>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600009B RID: 155
		// (set) Token: 0x0600009C RID: 156
		string ContentType { get; set; }

		/// <summary>
		/// Gets or sets the Expires header.
		/// </summary>
		/// <returns>The Expires header.</returns>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600009D RID: 157
		// (set) Token: 0x0600009E RID: 158
		DateTimeOffset? Expires { get; set; }

		/// <summary>
		/// Gets or sets the E-Tag header.
		/// </summary>
		/// <returns>The E-Tag header.</returns>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600009F RID: 159
		// (set) Token: 0x060000A0 RID: 160
		string ETag { get; set; }

		/// <summary>
		/// Gets or sets the owin.ResponseBody Stream.
		/// </summary>
		/// <returns>The owin.ResponseBody Stream.</returns>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000A1 RID: 161
		// (set) Token: 0x060000A2 RID: 162
		Stream Body { get; set; }

		/// <summary>
		/// Registers for an event that fires when the response headers are sent.
		/// </summary>
		/// <param name="callback">The callback method.</param>
		/// <param name="state">The callback state.</param>
		// Token: 0x060000A3 RID: 163
		void OnSendingHeaders(Action<object> callback, object state);

		/// <summary>
		/// Sets a 302 response status code and the Location header.
		/// </summary>
		/// <param name="location">The location where to redirect the client.</param>
		// Token: 0x060000A4 RID: 164
		void Redirect(string location);

		/// <summary>
		/// Writes the given text to the response body stream using UTF-8.
		/// </summary>
		/// <param name="text">The response data.</param>
		// Token: 0x060000A5 RID: 165
		void Write(string text);

		/// <summary>
		/// Writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		// Token: 0x060000A6 RID: 166
		void Write(byte[] data);

		/// <summary>
		/// Writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		/// <param name="offset">The zero-based byte offset in the <paramref name="data" /> parameter at which to begin copying bytes.</param>
		/// <param name="count">The number of bytes to write.</param>
		// Token: 0x060000A7 RID: 167
		void Write(byte[] data, int offset, int count);

		/// <summary>
		/// Asynchronously writes the given text to the response body stream using UTF-8.
		/// </summary>
		/// <param name="text">The response data.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x060000A8 RID: 168
		Task WriteAsync(string text);

		/// <summary>
		/// Asynchronously writes the given text to the response body stream using UTF-8.
		/// </summary>
		/// <param name="text">The response data.</param>
		/// <param name="token">A token used to indicate cancellation.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x060000A9 RID: 169
		Task WriteAsync(string text, CancellationToken token);

		/// <summary>
		/// Asynchronously writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x060000AA RID: 170
		Task WriteAsync(byte[] data);

		/// <summary>
		/// Asynchronously writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		/// <param name="token">A token used to indicate cancellation.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x060000AB RID: 171
		Task WriteAsync(byte[] data, CancellationToken token);

		/// <summary>
		/// Asynchronously writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		/// <param name="offset">The zero-based byte offset in the <paramref name="data" /> parameter at which to begin copying bytes.</param>
		/// <param name="count">The number of bytes to write.</param>
		/// <param name="token">A token used to indicate cancellation.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x060000AC RID: 172
		Task WriteAsync(byte[] data, int offset, int count, CancellationToken token);

		/// <summary>
		/// Gets a value from the OWIN environment, or returns default(T) if not present.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value with the specified key or the default(T) if not present.</returns>
		// Token: 0x060000AD RID: 173
		T Get<T>(string key);

		/// <summary>
		/// Sets the given key and value in the OWIN environment.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to set.</param>
		/// <param name="value">The value to set.</param>
		/// <returns>This instance.</returns>
		// Token: 0x060000AE RID: 174
		IOwinResponse Set<T>(string key, T value);
	}
}
