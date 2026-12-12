using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Owin
{
	// Token: 0x02000146 RID: 326
	internal interface IOwinResponse
	{
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060008DB RID: 2267
		IDictionary<string, object> Environment { get; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060008DC RID: 2268
		IOwinContext Context { get; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060008DD RID: 2269
		// (set) Token: 0x060008DE RID: 2270
		int StatusCode { get; set; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060008DF RID: 2271
		// (set) Token: 0x060008E0 RID: 2272
		string ReasonPhrase { get; set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060008E1 RID: 2273
		// (set) Token: 0x060008E2 RID: 2274
		string Protocol { get; set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060008E3 RID: 2275
		IHeaderDictionary Headers { get; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060008E4 RID: 2276
		ResponseCookieCollection Cookies { get; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060008E5 RID: 2277
		// (set) Token: 0x060008E6 RID: 2278
		long? ContentLength { get; set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060008E7 RID: 2279
		// (set) Token: 0x060008E8 RID: 2280
		string ContentType { get; set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060008E9 RID: 2281
		// (set) Token: 0x060008EA RID: 2282
		DateTimeOffset? Expires { get; set; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060008EB RID: 2283
		// (set) Token: 0x060008EC RID: 2284
		string ETag { get; set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060008ED RID: 2285
		// (set) Token: 0x060008EE RID: 2286
		Stream Body { get; set; }

		// Token: 0x060008EF RID: 2287
		void OnSendingHeaders(Action<object> callback, object state);

		// Token: 0x060008F0 RID: 2288
		void Redirect(string location);

		// Token: 0x060008F1 RID: 2289
		void Write(string text);

		// Token: 0x060008F2 RID: 2290
		void Write(byte[] data);

		// Token: 0x060008F3 RID: 2291
		void Write(byte[] data, int offset, int count);

		// Token: 0x060008F4 RID: 2292
		Task WriteAsync(string text);

		// Token: 0x060008F5 RID: 2293
		Task WriteAsync(string text, CancellationToken token);

		// Token: 0x060008F6 RID: 2294
		Task WriteAsync(byte[] data);

		// Token: 0x060008F7 RID: 2295
		Task WriteAsync(byte[] data, CancellationToken token);

		// Token: 0x060008F8 RID: 2296
		Task WriteAsync(byte[] data, int offset, int count, CancellationToken token);

		// Token: 0x060008F9 RID: 2297
		T Get<T>(string key);

		// Token: 0x060008FA RID: 2298
		IOwinResponse Set<T>(string key, T value);
	}
}
