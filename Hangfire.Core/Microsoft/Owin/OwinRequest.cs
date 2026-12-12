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
	// Token: 0x02000173 RID: 371
	internal class OwinRequest : IOwinRequest
	{
		// Token: 0x06000A45 RID: 2629 RVA: 0x00020C38 File Offset: 0x0001EE38
		public OwinRequest()
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			dictionary["owin.RequestHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			dictionary["owin.ResponseHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			this.Environment = dictionary;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00020C8C File Offset: 0x0001EE8C
		public OwinRequest(IDictionary<string, object> environment)
		{
			if (environment == null)
			{
				throw new ArgumentNullException("environment");
			}
			this.Environment = environment;
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00020CAC File Offset: 0x0001EEAC
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x00020CB4 File Offset: 0x0001EEB4
		public virtual IDictionary<string, object> Environment { get; private set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00020CC0 File Offset: 0x0001EEC0
		public virtual IOwinContext Context
		{
			get
			{
				return new OwinContext(this.Environment);
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00020CD0 File Offset: 0x0001EED0
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x00020CE0 File Offset: 0x0001EEE0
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00020CF0 File Offset: 0x0001EEF0
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x00020D00 File Offset: 0x0001EF00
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

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00020D10 File Offset: 0x0001EF10
		public virtual bool IsSecure
		{
			get
			{
				return string.Equals(this.Scheme, "HTTPS", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00020D24 File Offset: 0x0001EF24
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x00020D34 File Offset: 0x0001EF34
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

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00020D50 File Offset: 0x0001EF50
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x00020D64 File Offset: 0x0001EF64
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

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00020D7C File Offset: 0x0001EF7C
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x00020D90 File Offset: 0x0001EF90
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00020DA8 File Offset: 0x0001EFA8
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x00020DBC File Offset: 0x0001EFBC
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

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00020DD4 File Offset: 0x0001EFD4
		public virtual IReadableStringCollection Query
		{
			get
			{
				return new ReadableStringCollection(OwinHelpers.GetQuery(this));
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x00020DE4 File Offset: 0x0001EFE4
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

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00020E50 File Offset: 0x0001F050
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x00020E60 File Offset: 0x0001F060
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

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00020E70 File Offset: 0x0001F070
		public virtual IHeaderDictionary Headers
		{
			get
			{
				return new HeaderDictionary(this.RawHeaders);
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00020E80 File Offset: 0x0001F080
		private IDictionary<string, string[]> RawHeaders
		{
			get
			{
				return this.Get<IDictionary<string, string[]>>("owin.RequestHeaders");
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x00020E90 File Offset: 0x0001F090
		public RequestCookieCollection Cookies
		{
			get
			{
				return new RequestCookieCollection(OwinHelpers.GetCookies(this));
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00020EA0 File Offset: 0x0001F0A0
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00020EB4 File Offset: 0x0001F0B4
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

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00020EC8 File Offset: 0x0001F0C8
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x00020EDC File Offset: 0x0001F0DC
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

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00020EF0 File Offset: 0x0001F0F0
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x00020F04 File Offset: 0x0001F104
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

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00020F18 File Offset: 0x0001F118
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x00020F2C File Offset: 0x0001F12C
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

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00020F40 File Offset: 0x0001F140
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x00020F50 File Offset: 0x0001F150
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

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00020F60 File Offset: 0x0001F160
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x00020F70 File Offset: 0x0001F170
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

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00020F80 File Offset: 0x0001F180
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x00020F90 File Offset: 0x0001F190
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

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00020FA0 File Offset: 0x0001F1A0
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x00020FD4 File Offset: 0x0001F1D4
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00021020 File Offset: 0x0001F220
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x00021030 File Offset: 0x0001F230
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

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00021040 File Offset: 0x0001F240
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x00021050 File Offset: 0x0001F250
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

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00021060 File Offset: 0x0001F260
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x00021094 File Offset: 0x0001F294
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

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x000210E0 File Offset: 0x0001F2E0
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x000210F0 File Offset: 0x0001F2F0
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

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00021100 File Offset: 0x0001F300
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x00021110 File Offset: 0x0001F310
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

		// Token: 0x06000A78 RID: 2680 RVA: 0x00021120 File Offset: 0x0001F320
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

		// Token: 0x06000A79 RID: 2681 RVA: 0x0002116C File Offset: 0x0001F36C
		public virtual T Get<T>(string key)
		{
			object obj;
			if (!this.Environment.TryGetValue(key, out obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x000211A0 File Offset: 0x0001F3A0
		public virtual IOwinRequest Set<T>(string key, T value)
		{
			this.Environment[key] = value;
			return this;
		}
	}
}
