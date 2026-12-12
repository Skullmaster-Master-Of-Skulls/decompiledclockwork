using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin
{
	/// <summary>
	/// This wraps OWIN environment dictionary and provides strongly typed accessors.
	/// </summary>
	// Token: 0x02000049 RID: 73
	public class OwinRequest : IOwinRequest
	{
		/// <summary>
		/// Create a new context with only request and response header collections.
		/// </summary>
		// Token: 0x06000204 RID: 516 RVA: 0x00006DD4 File Offset: 0x00004FD4
		public OwinRequest()
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			dictionary["owin.RequestHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			dictionary["owin.ResponseHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			this.Environment = dictionary;
		}

		/// <summary>
		/// Create a new environment wrapper exposing request properties.
		/// </summary>
		/// <param name="environment">OWIN environment dictionary which stores state information about the request, response and relevant server state.</param>
		// Token: 0x06000205 RID: 517 RVA: 0x00006E23 File Offset: 0x00005023
		public OwinRequest(IDictionary<string, object> environment)
		{
			if (environment == null)
			{
				throw new ArgumentNullException("environment");
			}
			this.Environment = environment;
		}

		/// <summary>
		/// Gets the OWIN environment.
		/// </summary>
		/// <returns>The OWIN environment.</returns>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00006E40 File Offset: 0x00005040
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00006E48 File Offset: 0x00005048
		public virtual IDictionary<string, object> Environment { get; private set; }

		/// <summary>
		/// Gets the request context.
		/// </summary>
		/// <returns>The request context.</returns>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00006E51 File Offset: 0x00005051
		public virtual IOwinContext Context
		{
			get
			{
				return new OwinContext(this.Environment);
			}
		}

		/// <summary>
		/// Gets or set the HTTP method.
		/// </summary>
		/// <returns>The HTTP method.</returns>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00006E5E File Offset: 0x0000505E
		// (set) Token: 0x0600020A RID: 522 RVA: 0x00006E6B File Offset: 0x0000506B
		public virtual string Method
		{
			get
			{
				return this.Get<string>("owin.RequestMethod");
			}
			set
			{
				this.Set<string>("owin.RequestMethod", value);
			}
		}

		/// <summary>
		/// Gets or set the HTTP request scheme from owin.RequestScheme.
		/// </summary>
		/// <returns>The HTTP request scheme from owin.RequestScheme.</returns>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00006E7A File Offset: 0x0000507A
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00006E87 File Offset: 0x00005087
		public virtual string Scheme
		{
			get
			{
				return this.Get<string>("owin.RequestScheme");
			}
			set
			{
				this.Set<string>("owin.RequestScheme", value);
			}
		}

		/// <summary>
		/// Returns true if the owin.RequestScheme is https.
		/// </summary>
		/// <returns>true if this request is using https; otherwise, false.</returns>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00006E96 File Offset: 0x00005096
		public virtual bool IsSecure
		{
			get
			{
				return string.Equals(this.Scheme, "HTTPS", StringComparison.OrdinalIgnoreCase);
			}
		}

		/// <summary>
		/// Gets or set the Host header. May include the port.
		/// </summary>
		/// <return>The Host header.</return>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00006EA9 File Offset: 0x000050A9
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00006EB6 File Offset: 0x000050B6
		public virtual HostString Host
		{
			get
			{
				return new HostString(OwinHelpers.GetHost(this));
			}
			set
			{
				OwinHelpers.SetHeader(this.RawHeaders, "Host", value.Value);
			}
		}

		/// <summary>
		/// Gets or set the owin.RequestPathBase.
		/// </summary>
		/// <returns>The owin.RequestPathBase.</returns>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00006ECF File Offset: 0x000050CF
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00006EE1 File Offset: 0x000050E1
		public virtual PathString PathBase
		{
			get
			{
				return new PathString(this.Get<string>("owin.RequestPathBase"));
			}
			set
			{
				this.Set<string>("owin.RequestPathBase", value.Value);
			}
		}

		/// <summary>
		/// Gets or set the request path from owin.RequestPath.
		/// </summary>
		/// <returns>The request path from owin.RequestPath.</returns>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00006EF6 File Offset: 0x000050F6
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00006F08 File Offset: 0x00005108
		public virtual PathString Path
		{
			get
			{
				return new PathString(this.Get<string>("owin.RequestPath"));
			}
			set
			{
				this.Set<string>("owin.RequestPath", value.Value);
			}
		}

		/// <summary>
		/// Gets or set the query string from owin.RequestQueryString.
		/// </summary>
		/// <returns>The query string from owin.RequestQueryString.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00006F1D File Offset: 0x0000511D
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00006F2F File Offset: 0x0000512F
		public virtual QueryString QueryString
		{
			get
			{
				return new QueryString(this.Get<string>("owin.RequestQueryString"));
			}
			set
			{
				this.Set<string>("owin.RequestQueryString", value.Value);
			}
		}

		/// <summary>
		/// Gets the query value collection parsed from owin.RequestQueryString.
		/// </summary>
		/// <returns>The query value collection parsed from owin.RequestQueryString.</returns>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00006F44 File Offset: 0x00005144
		public virtual IReadableStringCollection Query
		{
			get
			{
				return new ReadableStringCollection(OwinHelpers.GetQuery(this));
			}
		}

		/// <summary>
		/// Gets the uniform resource identifier (URI) associated with the request.
		/// </summary>
		/// <returns>The uniform resource identifier (URI) associated with the request.</returns>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00006F54 File Offset: 0x00005154
		public virtual Uri Uri
		{
			get
			{
				return new Uri(string.Concat(new object[]
				{
					this.Scheme,
					Uri.SchemeDelimiter,
					this.Host,
					this.PathBase,
					this.Path,
					this.QueryString
				}));
			}
		}

		/// <summary>
		/// Gets or set the owin.RequestProtocol.
		/// </summary>
		/// <returns>The owin.RequestProtocol.</returns>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00006FBC File Offset: 0x000051BC
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00006FC9 File Offset: 0x000051C9
		public virtual string Protocol
		{
			get
			{
				return this.Get<string>("owin.RequestProtocol");
			}
			set
			{
				this.Set<string>("owin.RequestProtocol", value);
			}
		}

		/// <summary>
		/// Gets the request headers.
		/// </summary>
		/// <returns>The request headers.</returns>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00006FD8 File Offset: 0x000051D8
		public virtual IHeaderDictionary Headers
		{
			get
			{
				return new HeaderDictionary(this.RawHeaders);
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00006FE5 File Offset: 0x000051E5
		private IDictionary<string, string[]> RawHeaders
		{
			get
			{
				return this.Get<IDictionary<string, string[]>>("owin.RequestHeaders");
			}
		}

		/// <summary>
		/// Gets the collection of Cookies for this request.
		/// </summary>
		/// <returns>The collection of Cookies for this request.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00006FF2 File Offset: 0x000051F2
		public RequestCookieCollection Cookies
		{
			get
			{
				return new RequestCookieCollection(OwinHelpers.GetCookies(this));
			}
		}

		/// <summary>
		/// Gets or sets the Content-Type header.
		/// </summary>
		/// <returns>The Content-Type header.</returns>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00006FFF File Offset: 0x000051FF
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00007011 File Offset: 0x00005211
		public virtual string ContentType
		{
			get
			{
				return OwinHelpers.GetHeader(this.RawHeaders, "Content-Type");
			}
			set
			{
				OwinHelpers.SetHeader(this.RawHeaders, "Content-Type", value);
			}
		}

		/// <summary>
		/// Gets or sets the Cache-Control header.
		/// </summary>
		/// <returns>The Cache-Control header.</returns>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00007024 File Offset: 0x00005224
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00007036 File Offset: 0x00005236
		public virtual string CacheControl
		{
			get
			{
				return OwinHelpers.GetHeader(this.RawHeaders, "Cache-Control");
			}
			set
			{
				OwinHelpers.SetHeader(this.RawHeaders, "Cache-Control", value);
			}
		}

		/// <summary>
		/// Gets or sets the Media-Type header.
		/// </summary>
		/// <returns>The Media-Type header.</returns>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00007049 File Offset: 0x00005249
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000705B File Offset: 0x0000525B
		public virtual string MediaType
		{
			get
			{
				return OwinHelpers.GetHeader(this.RawHeaders, "Media-Type");
			}
			set
			{
				OwinHelpers.SetHeader(this.RawHeaders, "Media-Type", value);
			}
		}

		/// <summary>
		/// Gets or set the Accept header.
		/// </summary>
		/// <returns>The Accept header.</returns>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000706E File Offset: 0x0000526E
		// (set) Token: 0x06000224 RID: 548 RVA: 0x00007080 File Offset: 0x00005280
		public virtual string Accept
		{
			get
			{
				return OwinHelpers.GetHeader(this.RawHeaders, "Accept");
			}
			set
			{
				OwinHelpers.SetHeader(this.RawHeaders, "Accept", value);
			}
		}

		/// <summary>
		/// Gets or set the owin.RequestBody Stream.
		/// </summary>
		/// <returns>The owin.RequestBody Stream.</returns>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00007093 File Offset: 0x00005293
		// (set) Token: 0x06000226 RID: 550 RVA: 0x000070A0 File Offset: 0x000052A0
		public virtual Stream Body
		{
			get
			{
				return this.Get<Stream>("owin.RequestBody");
			}
			set
			{
				this.Set<Stream>("owin.RequestBody", value);
			}
		}

		/// <summary>
		/// Gets or sets the cancellation token for the request.
		/// </summary>
		/// <returns>The cancellation token for the request.</returns>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000227 RID: 551 RVA: 0x000070AF File Offset: 0x000052AF
		// (set) Token: 0x06000228 RID: 552 RVA: 0x000070BC File Offset: 0x000052BC
		public virtual CancellationToken CallCancelled
		{
			get
			{
				return this.Get<CancellationToken>("owin.CallCancelled");
			}
			set
			{
				this.Set<CancellationToken>("owin.CallCancelled", value);
			}
		}

		/// <summary>
		/// Gets or set the server.LocalIpAddress.
		/// </summary>
		/// <returns>The server.LocalIpAddress.</returns>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000229 RID: 553 RVA: 0x000070CB File Offset: 0x000052CB
		// (set) Token: 0x0600022A RID: 554 RVA: 0x000070D8 File Offset: 0x000052D8
		public virtual string LocalIpAddress
		{
			get
			{
				return this.Get<string>("server.LocalIpAddress");
			}
			set
			{
				this.Set<string>("server.LocalIpAddress", value);
			}
		}

		/// <summary>
		/// Gets or set the server.LocalPort.
		/// </summary>
		/// <returns>The server.LocalPort.</returns>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600022B RID: 555 RVA: 0x000070E8 File Offset: 0x000052E8
		// (set) Token: 0x0600022C RID: 556 RVA: 0x00007114 File Offset: 0x00005314
		public virtual int? LocalPort
		{
			get
			{
				int num;
				if (int.TryParse(this.LocalPortString, out num))
				{
					return new int?(num);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this.LocalPortString = value.Value.ToString(CultureInfo.InvariantCulture);
					return;
				}
				this.Environment.Remove("server.LocalPort");
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600022D RID: 557 RVA: 0x00007156 File Offset: 0x00005356
		// (set) Token: 0x0600022E RID: 558 RVA: 0x00007163 File Offset: 0x00005363
		private string LocalPortString
		{
			get
			{
				return this.Get<string>("server.LocalPort");
			}
			set
			{
				this.Set<string>("server.LocalPort", value);
			}
		}

		/// <summary>
		/// Gets or set the server.RemoteIpAddress.
		/// </summary>
		/// <returns>The server.RemoteIpAddress.</returns>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00007172 File Offset: 0x00005372
		// (set) Token: 0x06000230 RID: 560 RVA: 0x0000717F File Offset: 0x0000537F
		public virtual string RemoteIpAddress
		{
			get
			{
				return this.Get<string>("server.RemoteIpAddress");
			}
			set
			{
				this.Set<string>("server.RemoteIpAddress", value);
			}
		}

		/// <summary>
		/// Gets or set the server.RemotePort.
		/// </summary>
		/// <returns>The server.RemotePort.</returns>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00007190 File Offset: 0x00005390
		// (set) Token: 0x06000232 RID: 562 RVA: 0x000071BC File Offset: 0x000053BC
		public virtual int? RemotePort
		{
			get
			{
				int num;
				if (int.TryParse(this.RemotePortString, out num))
				{
					return new int?(num);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this.RemotePortString = value.Value.ToString(CultureInfo.InvariantCulture);
					return;
				}
				this.Environment.Remove("server.RemotePort");
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000233 RID: 563 RVA: 0x000071FE File Offset: 0x000053FE
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0000720B File Offset: 0x0000540B
		private string RemotePortString
		{
			get
			{
				return this.Get<string>("server.RemotePort");
			}
			set
			{
				this.Set<string>("server.RemotePort", value);
			}
		}

		/// <summary>
		/// Gets or set the server.User.
		/// </summary>
		/// <returns>The server.User.</returns>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000721A File Offset: 0x0000541A
		// (set) Token: 0x06000236 RID: 566 RVA: 0x00007227 File Offset: 0x00005427
		public virtual IPrincipal User
		{
			get
			{
				return this.Get<IPrincipal>("server.User");
			}
			set
			{
				this.Set<IPrincipal>("server.User", value);
			}
		}

		/// <summary>
		/// Asynchronously reads and parses the request body as a form.
		/// </summary>
		/// <returns>The parsed form data.</returns>
		// Token: 0x06000237 RID: 567 RVA: 0x000073D4 File Offset: 0x000055D4
		public async Task<IFormCollection> ReadFormAsync()
		{
			IFormCollection form = this.Get<IFormCollection>("Microsoft.Owin.Form#collection");
			if (form == null)
			{
				string text;
				using (StreamReader reader = new StreamReader(this.Body, Encoding.UTF8, true, 4096, true))
				{
					text = await reader.ReadToEndAsync();
				}
				form = OwinHelpers.GetForm(text);
				this.Set<IFormCollection>("Microsoft.Owin.Form#collection", form);
			}
			return form;
		}

		/// <summary>
		/// Gets a value from the OWIN environment, or returns default(T) if not present.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value with the specified key or the default(T) if not present.</returns>
		// Token: 0x06000238 RID: 568 RVA: 0x0000741C File Offset: 0x0000561C
		public virtual T Get<T>(string key)
		{
			object obj;
			if (!this.Environment.TryGetValue(key, out obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		/// <summary>
		/// Sets the given key and value in the OWIN environment.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to set.</param>
		/// <param name="value">The value to set.</param>
		/// <returns>This instance.</returns>
		// Token: 0x06000239 RID: 569 RVA: 0x00007449 File Offset: 0x00005649
		public virtual IOwinRequest Set<T>(string key, T value)
		{
			this.Environment[key] = value;
			return this;
		}
	}
}
