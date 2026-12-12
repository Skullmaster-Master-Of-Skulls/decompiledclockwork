using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin
{
	/// <summary>
	/// This wraps OWIN environment dictionary and provides strongly typed accessors.
	/// </summary>
	// Token: 0x0200004A RID: 74
	public class OwinResponse : IOwinResponse
	{
		/// <summary>
		/// Create a new context with only request and response header collections.
		/// </summary>
		// Token: 0x0600023A RID: 570 RVA: 0x00007460 File Offset: 0x00005660
		public OwinResponse()
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			dictionary["owin.RequestHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			dictionary["owin.ResponseHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			this.Environment = dictionary;
		}

		/// <summary>
		/// Creates a new environment wrapper exposing response properties.
		/// </summary>
		/// <param name="environment">OWIN environment dictionary which stores state information about the request, response and relevant server state.</param>
		// Token: 0x0600023B RID: 571 RVA: 0x000074AF File Offset: 0x000056AF
		public OwinResponse(IDictionary<string, object> environment)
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
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600023C RID: 572 RVA: 0x000074CC File Offset: 0x000056CC
		// (set) Token: 0x0600023D RID: 573 RVA: 0x000074D4 File Offset: 0x000056D4
		public virtual IDictionary<string, object> Environment { get; private set; }

		/// <summary>
		/// Gets the request context.
		/// </summary>
		/// <returns>The request context.</returns>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600023E RID: 574 RVA: 0x000074DD File Offset: 0x000056DD
		public virtual IOwinContext Context
		{
			get
			{
				return new OwinContext(this.Environment);
			}
		}

		/// <summary>
		/// Gets or sets the optional owin.ResponseStatusCode.
		/// </summary>
		/// <returns>The optional owin.ResponseStatusCode, or 200 if not set.</returns>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600023F RID: 575 RVA: 0x000074EA File Offset: 0x000056EA
		// (set) Token: 0x06000240 RID: 576 RVA: 0x000074FC File Offset: 0x000056FC
		public virtual int StatusCode
		{
			get
			{
				return this.Get<int>("owin.ResponseStatusCode", 200);
			}
			set
			{
				this.Set<int>("owin.ResponseStatusCode", value);
			}
		}

		/// <summary>
		/// Gets or sets the the optional owin.ResponseReasonPhrase.
		/// </summary>
		/// <returns>The the optional owin.ResponseReasonPhrase.</returns>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000750B File Offset: 0x0000570B
		// (set) Token: 0x06000242 RID: 578 RVA: 0x00007518 File Offset: 0x00005718
		public virtual string ReasonPhrase
		{
			get
			{
				return this.Get<string>("owin.ResponseReasonPhrase");
			}
			set
			{
				this.Set<string>("owin.ResponseReasonPhrase", value);
			}
		}

		/// <summary>
		/// Gets or sets the owin.ResponseProtocol.
		/// </summary>
		/// <returns>The owin.ResponseProtocol.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00007527 File Offset: 0x00005727
		// (set) Token: 0x06000244 RID: 580 RVA: 0x00007534 File Offset: 0x00005734
		public virtual string Protocol
		{
			get
			{
				return this.Get<string>("owin.ResponseProtocol");
			}
			set
			{
				this.Set<string>("owin.ResponseProtocol", value);
			}
		}

		/// <summary>
		/// Gets the response header collection.
		/// </summary>
		/// <returns>The response header collection.</returns>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00007543 File Offset: 0x00005743
		public virtual IHeaderDictionary Headers
		{
			get
			{
				return new HeaderDictionary(this.RawHeaders);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00007550 File Offset: 0x00005750
		private IDictionary<string, string[]> RawHeaders
		{
			get
			{
				return this.Get<IDictionary<string, string[]>>("owin.ResponseHeaders");
			}
		}

		/// <summary>
		/// Gets a collection used to manipulate the Set-Cookie header.
		/// </summary>
		/// <returns>A collection used to manipulate the Set-Cookie header.</returns>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000755D File Offset: 0x0000575D
		public virtual ResponseCookieCollection Cookies
		{
			get
			{
				return new ResponseCookieCollection(this.Headers);
			}
		}

		/// <summary>
		/// Gets or sets the Content-Length header.
		/// </summary>
		/// <returns>The Content-Length header.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000756C File Offset: 0x0000576C
		// (set) Token: 0x06000249 RID: 585 RVA: 0x000075A4 File Offset: 0x000057A4
		public virtual long? ContentLength
		{
			get
			{
				long num;
				if (long.TryParse(OwinHelpers.GetHeader(this.RawHeaders, "Content-Length"), out num))
				{
					return new long?(num);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					OwinHelpers.SetHeader(this.RawHeaders, "Content-Length", value.Value.ToString(CultureInfo.InvariantCulture));
					return;
				}
				this.RawHeaders.Remove("Content-Length");
			}
		}

		/// <summary>
		/// Gets or sets the Content-Type header.
		/// </summary>
		/// <returns>The Content-Type header.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600024A RID: 586 RVA: 0x000075F0 File Offset: 0x000057F0
		// (set) Token: 0x0600024B RID: 587 RVA: 0x00007602 File Offset: 0x00005802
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
		/// Gets or sets the Expires header.
		/// </summary>
		/// <returns>The Expires header.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00007618 File Offset: 0x00005818
		// (set) Token: 0x0600024D RID: 589 RVA: 0x00007658 File Offset: 0x00005858
		public virtual DateTimeOffset? Expires
		{
			get
			{
				DateTimeOffset dateTimeOffset;
				if (DateTimeOffset.TryParse(OwinHelpers.GetHeader(this.RawHeaders, "Expires"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out dateTimeOffset))
				{
					return new DateTimeOffset?(dateTimeOffset);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					OwinHelpers.SetHeader(this.RawHeaders, "Expires", value.Value.ToString("r", CultureInfo.InvariantCulture));
					return;
				}
				this.RawHeaders.Remove("Expires");
			}
		}

		/// <summary>
		/// Gets or sets the E-Tag header.
		/// </summary>
		/// <returns>The E-Tag header.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600024E RID: 590 RVA: 0x000076A9 File Offset: 0x000058A9
		// (set) Token: 0x0600024F RID: 591 RVA: 0x000076BB File Offset: 0x000058BB
		public virtual string ETag
		{
			get
			{
				return OwinHelpers.GetHeader(this.RawHeaders, "ETag");
			}
			set
			{
				OwinHelpers.SetHeader(this.RawHeaders, "ETag", value);
			}
		}

		/// <summary>
		/// Gets or sets the owin.ResponseBody Stream.
		/// </summary>
		/// <returns>The owin.ResponseBody Stream.</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000250 RID: 592 RVA: 0x000076CE File Offset: 0x000058CE
		// (set) Token: 0x06000251 RID: 593 RVA: 0x000076DB File Offset: 0x000058DB
		public virtual Stream Body
		{
			get
			{
				return this.Get<Stream>("owin.ResponseBody");
			}
			set
			{
				this.Set<Stream>("owin.ResponseBody", value);
			}
		}

		/// <summary>
		/// Registers for an event that fires when the response headers are sent.
		/// </summary>
		/// <param name="callback">The callback method.</param>
		/// <param name="state">The callback state.</param>
		// Token: 0x06000252 RID: 594 RVA: 0x000076EC File Offset: 0x000058EC
		public virtual void OnSendingHeaders(Action<object> callback, object state)
		{
			Action<Action<object>, object> action = this.Get<Action<Action<object>, object>>("server.OnSendingHeaders");
			if (action == null)
			{
				throw new NotSupportedException(Resources.Exception_MissingOnSendingHeaders);
			}
			action(callback, state);
		}

		/// <summary>
		/// Sets a 302 response status code and the Location header.
		/// </summary>
		/// <param name="location">The location where to redirect the client.</param>
		// Token: 0x06000253 RID: 595 RVA: 0x0000771B File Offset: 0x0000591B
		public virtual void Redirect(string location)
		{
			this.StatusCode = 302;
			OwinHelpers.SetHeader(this.RawHeaders, "Location", location);
		}

		/// <summary>
		/// Writes the given text to the response body stream using UTF-8.
		/// </summary>
		/// <param name="text">The response data.</param>
		// Token: 0x06000254 RID: 596 RVA: 0x00007739 File Offset: 0x00005939
		public virtual void Write(string text)
		{
			this.Write(Encoding.UTF8.GetBytes(text));
		}

		/// <summary>
		/// Writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		// Token: 0x06000255 RID: 597 RVA: 0x0000774C File Offset: 0x0000594C
		public virtual void Write(byte[] data)
		{
			this.Write(data, 0, (data == null) ? 0 : data.Length);
		}

		/// <summary>
		/// Writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		/// <param name="offset">The zero-based byte offset in the <paramref name="data" /> parameter at which to begin copying bytes.</param>
		/// <param name="count">The number of bytes to write.</param>
		// Token: 0x06000256 RID: 598 RVA: 0x0000775F File Offset: 0x0000595F
		public virtual void Write(byte[] data, int offset, int count)
		{
			this.Body.Write(data, offset, count);
		}

		/// <summary>
		/// Asynchronously writes the given text to the response body stream using UTF-8.
		/// </summary>
		/// <param name="text">The response data.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x06000257 RID: 599 RVA: 0x0000776F File Offset: 0x0000596F
		public virtual Task WriteAsync(string text)
		{
			return this.WriteAsync(text, CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously writes the given text to the response body stream using UTF-8.
		/// </summary>
		/// <param name="text">The response data.</param>
		/// <param name="token">A token used to indicate cancellation.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x06000258 RID: 600 RVA: 0x0000777D File Offset: 0x0000597D
		public virtual Task WriteAsync(string text, CancellationToken token)
		{
			return this.WriteAsync(Encoding.UTF8.GetBytes(text), token);
		}

		/// <summary>
		/// Asynchronously writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x06000259 RID: 601 RVA: 0x00007791 File Offset: 0x00005991
		public virtual Task WriteAsync(byte[] data)
		{
			return this.WriteAsync(data, CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		/// <param name="token">A token used to indicate cancellation.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x0600025A RID: 602 RVA: 0x0000779F File Offset: 0x0000599F
		public virtual Task WriteAsync(byte[] data, CancellationToken token)
		{
			return this.WriteAsync(data, 0, (data == null) ? 0 : data.Length, token);
		}

		/// <summary>
		/// Asynchronously writes the given bytes to the response body stream.
		/// </summary>
		/// <param name="data">The response data.</param>
		/// <param name="offset">The zero-based byte offset in the <paramref name="data" /> parameter at which to begin copying bytes.</param>
		/// <param name="count">The number of bytes to write.</param>
		/// <param name="token">A token used to indicate cancellation.</param>
		/// <returns>A Task tracking the state of the write operation.</returns>
		// Token: 0x0600025B RID: 603 RVA: 0x000077B3 File Offset: 0x000059B3
		public virtual Task WriteAsync(byte[] data, int offset, int count, CancellationToken token)
		{
			return this.Body.WriteAsync(data, offset, count, token);
		}

		/// <summary>
		/// Gets a value from the OWIN environment, or returns default(T) if not present.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value with the specified key or the default(T) if not present.</returns>
		// Token: 0x0600025C RID: 604 RVA: 0x000077C8 File Offset: 0x000059C8
		public virtual T Get<T>(string key)
		{
			return this.Get<T>(key, default(T));
		}

		// Token: 0x0600025D RID: 605 RVA: 0x000077E8 File Offset: 0x000059E8
		private T Get<T>(string key, T fallback)
		{
			object obj;
			if (!this.Environment.TryGetValue(key, out obj))
			{
				return fallback;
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
		// Token: 0x0600025E RID: 606 RVA: 0x0000780D File Offset: 0x00005A0D
		public virtual IOwinResponse Set<T>(string key, T value)
		{
			this.Environment[key] = value;
			return this;
		}
	}
}
