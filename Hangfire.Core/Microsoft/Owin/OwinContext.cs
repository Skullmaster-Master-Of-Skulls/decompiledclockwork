using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Owin.Security;

namespace Microsoft.Owin
{
	// Token: 0x02000150 RID: 336
	internal class OwinContext : IOwinContext
	{
		// Token: 0x06000919 RID: 2329 RVA: 0x0001DB88 File Offset: 0x0001BD88
		public OwinContext()
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			dictionary["owin.RequestHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			dictionary["owin.ResponseHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			this.Environment = dictionary;
			this.Request = new OwinRequest(dictionary);
			this.Response = new OwinResponse(dictionary);
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0001DBF4 File Offset: 0x0001BDF4
		public OwinContext(IDictionary<string, object> environment)
		{
			if (environment == null)
			{
				throw new ArgumentNullException("environment");
			}
			this.Environment = environment;
			this.Request = new OwinRequest(environment);
			this.Response = new OwinResponse(environment);
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0001DC2C File Offset: 0x0001BE2C
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0001DC34 File Offset: 0x0001BE34
		public virtual IOwinRequest Request { get; private set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0001DC40 File Offset: 0x0001BE40
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x0001DC48 File Offset: 0x0001BE48
		public virtual IOwinResponse Response { get; private set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0001DC54 File Offset: 0x0001BE54
		public IAuthenticationManager Authentication
		{
			get
			{
				return new AuthenticationManager(this);
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0001DC5C File Offset: 0x0001BE5C
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0001DC64 File Offset: 0x0001BE64
		public virtual IDictionary<string, object> Environment { get; private set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0001DC70 File Offset: 0x0001BE70
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0001DC80 File Offset: 0x0001BE80
		public virtual TextWriter TraceOutput
		{
			get
			{
				return this.Get<TextWriter>("host.TraceOutput");
			}
			set
			{
				this.Set<TextWriter>("host.TraceOutput", value);
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0001DC90 File Offset: 0x0001BE90
		public virtual T Get<T>(string key)
		{
			object obj;
			if (!this.Environment.TryGetValue(key, out obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0001DCC4 File Offset: 0x0001BEC4
		public virtual IOwinContext Set<T>(string key, T value)
		{
			this.Environment[key] = value;
			return this;
		}
	}
}
