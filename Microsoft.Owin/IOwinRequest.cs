using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Owin
{
	/// <summary>
	/// This wraps OWIN environment dictionary and provides strongly typed accessors.
	/// </summary>
	// Token: 0x0200000F RID: 15
	public interface IOwinRequest
	{
		/// <summary>
		/// Gets the OWIN environment.
		/// </summary>
		/// <returns>The OWIN environment.</returns>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000061 RID: 97
		IDictionary<string, object> Environment { get; }

		/// <summary>
		/// Gets the request context.
		/// </summary>
		/// <returns>The request context.</returns>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000062 RID: 98
		IOwinContext Context { get; }

		/// <summary>
		/// Gets or set the HTTP method.
		/// </summary>
		/// <returns>The HTTP method.</returns>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000063 RID: 99
		// (set) Token: 0x06000064 RID: 100
		string Method { get; set; }

		/// <summary>
		/// Gets or set the HTTP request scheme from owin.RequestScheme.
		/// </summary>
		/// <returns>The HTTP request scheme from owin.RequestScheme.</returns>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000065 RID: 101
		// (set) Token: 0x06000066 RID: 102
		string Scheme { get; set; }

		/// <summary>
		/// Returns true if the owin.RequestScheme is https.
		/// </summary>
		/// <returns>true if this request is using https; otherwise, false.</returns>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000067 RID: 103
		bool IsSecure { get; }

		/// <summary>
		/// Gets or set the Host header. May include the port.
		/// </summary>
		/// <return>The Host header.</return>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000068 RID: 104
		// (set) Token: 0x06000069 RID: 105
		HostString Host { get; set; }

		/// <summary>
		/// Gets or set the owin.RequestPathBase.
		/// </summary>
		/// <returns>The owin.RequestPathBase.</returns>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006A RID: 106
		// (set) Token: 0x0600006B RID: 107
		PathString PathBase { get; set; }

		/// <summary>
		/// Gets or set the request path from owin.RequestPath.
		/// </summary>
		/// <returns>The request path from owin.RequestPath.</returns>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006C RID: 108
		// (set) Token: 0x0600006D RID: 109
		PathString Path { get; set; }

		/// <summary>
		/// Gets or set the query string from owin.RequestQueryString.
		/// </summary>
		/// <returns>The query string from owin.RequestQueryString.</returns>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600006E RID: 110
		// (set) Token: 0x0600006F RID: 111
		QueryString QueryString { get; set; }

		/// <summary>
		/// Gets the query value collection parsed from owin.RequestQueryString.
		/// </summary>
		/// <returns>The query value collection parsed from owin.RequestQueryString.</returns>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000070 RID: 112
		IReadableStringCollection Query { get; }

		/// <summary>
		/// Gets the uniform resource identifier (URI) associated with the request.
		/// </summary>
		/// <returns>The uniform resource identifier (URI) associated with the request.</returns>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000071 RID: 113
		Uri Uri { get; }

		/// <summary>
		/// Gets or set the owin.RequestProtocol.
		/// </summary>
		/// <returns>The owin.RequestProtocol.</returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000072 RID: 114
		// (set) Token: 0x06000073 RID: 115
		string Protocol { get; set; }

		/// <summary>
		/// Gets the request headers.
		/// </summary>
		/// <returns>The request headers.</returns>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000074 RID: 116
		IHeaderDictionary Headers { get; }

		/// <summary>
		/// Gets the collection of Cookies for this request.
		/// </summary>
		/// <returns>The collection of Cookies for this request.</returns>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000075 RID: 117
		RequestCookieCollection Cookies { get; }

		/// <summary>
		/// Gets or sets the Content-Type header.
		/// </summary>
		/// <returns>The Content-Type header.</returns>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000076 RID: 118
		// (set) Token: 0x06000077 RID: 119
		string ContentType { get; set; }

		/// <summary>
		/// Gets or sets the Cache-Control header.
		/// </summary>
		/// <returns>The Cache-Control header.</returns>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000078 RID: 120
		// (set) Token: 0x06000079 RID: 121
		string CacheControl { get; set; }

		/// <summary>
		/// Gets or sets the Media-Type header.
		/// </summary>
		/// <returns>The Media-Type header.</returns>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600007A RID: 122
		// (set) Token: 0x0600007B RID: 123
		string MediaType { get; set; }

		/// <summary>
		/// Gets or set the Accept header.
		/// </summary>
		/// <returns>The Accept header.</returns>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600007C RID: 124
		// (set) Token: 0x0600007D RID: 125
		string Accept { get; set; }

		/// <summary>
		/// Gets or set the owin.RequestBody Stream.
		/// </summary>
		/// <returns>The owin.RequestBody Stream.</returns>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600007E RID: 126
		// (set) Token: 0x0600007F RID: 127
		Stream Body { get; set; }

		/// <summary>
		/// Gets or sets the cancellation token for the request.
		/// </summary>
		/// <returns>The cancellation token for the request.</returns>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000080 RID: 128
		// (set) Token: 0x06000081 RID: 129
		CancellationToken CallCancelled { get; set; }

		/// <summary>
		/// Gets or set the server.LocalIpAddress.
		/// </summary>
		/// <returns>The server.LocalIpAddress.</returns>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000082 RID: 130
		// (set) Token: 0x06000083 RID: 131
		string LocalIpAddress { get; set; }

		/// <summary>
		/// Gets or set the server.LocalPort.
		/// </summary>
		/// <returns>The server.LocalPort.</returns>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000084 RID: 132
		// (set) Token: 0x06000085 RID: 133
		int? LocalPort { get; set; }

		/// <summary>
		/// Gets or set the server.RemoteIpAddress.
		/// </summary>
		/// <returns>The server.RemoteIpAddress.</returns>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000086 RID: 134
		// (set) Token: 0x06000087 RID: 135
		string RemoteIpAddress { get; set; }

		/// <summary>
		/// Gets or set the server.RemotePort.
		/// </summary>
		/// <returns>The server.RemotePort.</returns>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000088 RID: 136
		// (set) Token: 0x06000089 RID: 137
		int? RemotePort { get; set; }

		/// <summary>
		/// Gets or set the server.User.
		/// </summary>
		/// <returns>The server.User.</returns>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008A RID: 138
		// (set) Token: 0x0600008B RID: 139
		IPrincipal User { get; set; }

		/// <summary>
		/// Asynchronously reads and parses the request body as a form.
		/// </summary>
		/// <returns>The parsed form data.</returns>
		// Token: 0x0600008C RID: 140
		Task<IFormCollection> ReadFormAsync();

		/// <summary>
		/// Gets a value from the OWIN environment, or returns default(T) if not present.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value with the specified key or the default(T) if not present.</returns>
		// Token: 0x0600008D RID: 141
		T Get<T>(string key);

		/// <summary>
		/// Sets the given key and value in the OWIN environment.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to set.</param>
		/// <param name="value">The value to set.</param>
		/// <returns>This instance.</returns>
		// Token: 0x0600008E RID: 142
		IOwinRequest Set<T>(string key, T value);
	}
}
