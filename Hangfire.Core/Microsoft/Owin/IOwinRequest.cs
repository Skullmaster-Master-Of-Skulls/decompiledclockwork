using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Owin
{
	// Token: 0x02000145 RID: 325
	internal interface IOwinRequest
	{
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060008AD RID: 2221
		IDictionary<string, object> Environment { get; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060008AE RID: 2222
		IOwinContext Context { get; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060008AF RID: 2223
		// (set) Token: 0x060008B0 RID: 2224
		string Method { get; set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060008B1 RID: 2225
		// (set) Token: 0x060008B2 RID: 2226
		string Scheme { get; set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060008B3 RID: 2227
		bool IsSecure { get; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060008B4 RID: 2228
		// (set) Token: 0x060008B5 RID: 2229
		HostString Host { get; set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060008B6 RID: 2230
		// (set) Token: 0x060008B7 RID: 2231
		PathString PathBase { get; set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060008B8 RID: 2232
		// (set) Token: 0x060008B9 RID: 2233
		PathString Path { get; set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060008BA RID: 2234
		// (set) Token: 0x060008BB RID: 2235
		QueryString QueryString { get; set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060008BC RID: 2236
		IReadableStringCollection Query { get; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060008BD RID: 2237
		Uri Uri { get; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060008BE RID: 2238
		// (set) Token: 0x060008BF RID: 2239
		string Protocol { get; set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060008C0 RID: 2240
		IHeaderDictionary Headers { get; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060008C1 RID: 2241
		RequestCookieCollection Cookies { get; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060008C2 RID: 2242
		// (set) Token: 0x060008C3 RID: 2243
		string ContentType { get; set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060008C4 RID: 2244
		// (set) Token: 0x060008C5 RID: 2245
		string CacheControl { get; set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060008C6 RID: 2246
		// (set) Token: 0x060008C7 RID: 2247
		string MediaType { get; set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060008C8 RID: 2248
		// (set) Token: 0x060008C9 RID: 2249
		string Accept { get; set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060008CA RID: 2250
		// (set) Token: 0x060008CB RID: 2251
		Stream Body { get; set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060008CC RID: 2252
		// (set) Token: 0x060008CD RID: 2253
		CancellationToken CallCancelled { get; set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060008CE RID: 2254
		// (set) Token: 0x060008CF RID: 2255
		string LocalIpAddress { get; set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060008D0 RID: 2256
		// (set) Token: 0x060008D1 RID: 2257
		int? LocalPort { get; set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060008D2 RID: 2258
		// (set) Token: 0x060008D3 RID: 2259
		string RemoteIpAddress { get; set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060008D4 RID: 2260
		// (set) Token: 0x060008D5 RID: 2261
		int? RemotePort { get; set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060008D6 RID: 2262
		// (set) Token: 0x060008D7 RID: 2263
		IPrincipal User { get; set; }

		// Token: 0x060008D8 RID: 2264
		Task<IFormCollection> ReadFormAsync();

		// Token: 0x060008D9 RID: 2265
		T Get<T>(string key);

		// Token: 0x060008DA RID: 2266
		IOwinRequest Set<T>(string key, T value);
	}
}
