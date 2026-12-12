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
	// Token: 0x02000174 RID: 372
	internal class OwinResponse : IOwinResponse
	{
		// Token: 0x06000A7B RID: 2683 RVA: 0x000211B8 File Offset: 0x0001F3B8
		public OwinResponse()
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			dictionary["owin.RequestHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			dictionary["owin.ResponseHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			this.Environment = dictionary;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0002120C File Offset: 0x0001F40C
		public OwinResponse(IDictionary<string, object> environment)
		{
			if (environment == null)
			{
				throw new ArgumentNullException("environment");
			}
			this.Environment = environment;
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x0002122C File Offset: 0x0001F42C
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00021234 File Offset: 0x0001F434
		public virtual IDictionary<string, object> Environment { get; private set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00021240 File Offset: 0x0001F440
		public virtual IOwinContext Context
		{
			get
			{
				return new OwinContext(this.Environment);
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00021250 File Offset: 0x0001F450
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x00021264 File Offset: 0x0001F464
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

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00021274 File Offset: 0x0001F474
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x00021284 File Offset: 0x0001F484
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

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00021294 File Offset: 0x0001F494
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x000212A4 File Offset: 0x0001F4A4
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

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x000212B4 File Offset: 0x0001F4B4
		public virtual IHeaderDictionary Headers
		{
			get
			{
				return new HeaderDictionary(this.RawHeaders);
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x000212C4 File Offset: 0x0001F4C4
		private IDictionary<string, string[]> RawHeaders
		{
			get
			{
				return this.Get<IDictionary<string, string[]>>("owin.ResponseHeaders");
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x000212D4 File Offset: 0x0001F4D4
		public virtual ResponseCookieCollection Cookies
		{
			get
			{
				return new ResponseCookieCollection(this.Headers);
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x000212E4 File Offset: 0x0001F4E4
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x00021324 File Offset: 0x0001F524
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

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00021378 File Offset: 0x0001F578
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x0002138C File Offset: 0x0001F58C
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

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x000213A0 File Offset: 0x0001F5A0
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x000213E4 File Offset: 0x0001F5E4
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

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x0002143C File Offset: 0x0001F63C
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x00021450 File Offset: 0x0001F650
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

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00021464 File Offset: 0x0001F664
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x00021474 File Offset: 0x0001F674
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

		// Token: 0x06000A93 RID: 2707 RVA: 0x00021484 File Offset: 0x0001F684
		public virtual void OnSendingHeaders(Action<object> callback, object state)
		{
			Action<Action<object>, object> action = this.Get<Action<Action<object>, object>>("server.OnSendingHeaders");
			if (action == null)
			{
				throw new NotSupportedException(Resources.Exception_MissingOnSendingHeaders);
			}
			action(callback, state);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000214BC File Offset: 0x0001F6BC
		public virtual void Redirect(string location)
		{
			this.StatusCode = 302;
			OwinHelpers.SetHeader(this.RawHeaders, "Location", location);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x000214DC File Offset: 0x0001F6DC
		public virtual void Write(string text)
		{
			this.Write(Encoding.UTF8.GetBytes(text));
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000214F0 File Offset: 0x0001F6F0
		public virtual void Write(byte[] data)
		{
			this.Write(data, 0, (data == null) ? 0 : data.Length);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00021518 File Offset: 0x0001F718
		public virtual void Write(byte[] data, int offset, int count)
		{
			this.Body.Write(data, offset, count);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00021528 File Offset: 0x0001F728
		public virtual Task WriteAsync(string text)
		{
			return this.WriteAsync(text, CancellationToken.None);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00021538 File Offset: 0x0001F738
		public virtual Task WriteAsync(string text, CancellationToken token)
		{
			return this.WriteAsync(Encoding.UTF8.GetBytes(text), token);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0002154C File Offset: 0x0001F74C
		public virtual Task WriteAsync(byte[] data)
		{
			return this.WriteAsync(data, CancellationToken.None);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0002155C File Offset: 0x0001F75C
		public virtual Task WriteAsync(byte[] data, CancellationToken token)
		{
			return this.WriteAsync(data, 0, (data == null) ? 0 : data.Length, token);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00021588 File Offset: 0x0001F788
		public virtual Task WriteAsync(byte[] data, int offset, int count, CancellationToken token)
		{
			return this.Body.WriteAsync(data, offset, count, token);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0002159C File Offset: 0x0001F79C
		public virtual T Get<T>(string key)
		{
			return this.Get<T>(key, default(T));
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x000215C0 File Offset: 0x0001F7C0
		private T Get<T>(string key, T fallback)
		{
			object obj;
			if (!this.Environment.TryGetValue(key, out obj))
			{
				return fallback;
			}
			return (T)((object)obj);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000215EC File Offset: 0x0001F7EC
		public virtual IOwinResponse Set<T>(string key, T value)
		{
			this.Environment[key] = value;
			return this;
		}
	}
}
