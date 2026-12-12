using System;
using System.Collections.Generic;

namespace System.Web.Caching
{
	// Token: 0x02000887 RID: 2183
	[Serializable]
	internal class OutputCacheEntry : IOutputCacheEntry
	{
		// Token: 0x17001CBE RID: 7358
		// (get) Token: 0x060066BC RID: 26300 RVA: 0x0016A2BC File Offset: 0x001684BC
		internal Guid CachedVaryId
		{
			get
			{
				return this._cachedVaryId;
			}
		}

		// Token: 0x17001CBF RID: 7359
		// (get) Token: 0x060066BD RID: 26301 RVA: 0x0016A2C4 File Offset: 0x001684C4
		internal HttpCachePolicySettings Settings
		{
			get
			{
				return this._settings;
			}
		}

		// Token: 0x17001CC0 RID: 7360
		// (get) Token: 0x060066BE RID: 26302 RVA: 0x0016A2CC File Offset: 0x001684CC
		internal string KernelCacheUrl
		{
			get
			{
				return this._kernelCacheUrl;
			}
		}

		// Token: 0x17001CC1 RID: 7361
		// (get) Token: 0x060066BF RID: 26303 RVA: 0x0016A2D4 File Offset: 0x001684D4
		internal string DependenciesKey
		{
			get
			{
				return this._dependenciesKey;
			}
		}

		// Token: 0x17001CC2 RID: 7362
		// (get) Token: 0x060066C0 RID: 26304 RVA: 0x0016A2DC File Offset: 0x001684DC
		internal string[] Dependencies
		{
			get
			{
				return this._dependencies;
			}
		}

		// Token: 0x17001CC3 RID: 7363
		// (get) Token: 0x060066C1 RID: 26305 RVA: 0x0016A2E4 File Offset: 0x001684E4
		internal int StatusCode
		{
			get
			{
				return this._statusCode;
			}
		}

		// Token: 0x17001CC4 RID: 7364
		// (get) Token: 0x060066C2 RID: 26306 RVA: 0x0016A2EC File Offset: 0x001684EC
		internal string StatusDescription
		{
			get
			{
				return this._statusDescription;
			}
		}

		// Token: 0x17001CC5 RID: 7365
		// (get) Token: 0x060066C3 RID: 26307 RVA: 0x0016A2F4 File Offset: 0x001684F4
		// (set) Token: 0x060066C4 RID: 26308 RVA: 0x0016A2FC File Offset: 0x001684FC
		public List<HeaderElement> HeaderElements
		{
			get
			{
				return this._headerElements;
			}
			set
			{
				this._headerElements = value;
			}
		}

		// Token: 0x17001CC6 RID: 7366
		// (get) Token: 0x060066C5 RID: 26309 RVA: 0x0016A305 File Offset: 0x00168505
		// (set) Token: 0x060066C6 RID: 26310 RVA: 0x0016A30D File Offset: 0x0016850D
		public List<ResponseElement> ResponseElements
		{
			get
			{
				return this._responseElements;
			}
			set
			{
				this._responseElements = value;
			}
		}

		// Token: 0x060066C7 RID: 26311 RVA: 0x000030B5 File Offset: 0x000012B5
		private OutputCacheEntry()
		{
		}

		// Token: 0x060066C8 RID: 26312 RVA: 0x0016A318 File Offset: 0x00168518
		internal OutputCacheEntry(Guid cachedVaryId, HttpCachePolicySettings settings, string kernelCacheUrl, string dependenciesKey, string[] dependencies, int statusCode, string statusDescription, List<HeaderElement> headerElements, List<ResponseElement> responseElements)
		{
			this._cachedVaryId = cachedVaryId;
			this._settings = settings;
			this._kernelCacheUrl = kernelCacheUrl;
			this._dependenciesKey = dependenciesKey;
			this._dependencies = dependencies;
			this._statusCode = statusCode;
			this._statusDescription = statusDescription;
			this._headerElements = headerElements;
			this._responseElements = responseElements;
		}

		// Token: 0x040034F7 RID: 13559
		private Guid _cachedVaryId;

		// Token: 0x040034F8 RID: 13560
		private HttpCachePolicySettings _settings;

		// Token: 0x040034F9 RID: 13561
		private string _kernelCacheUrl;

		// Token: 0x040034FA RID: 13562
		private string _dependenciesKey;

		// Token: 0x040034FB RID: 13563
		private string[] _dependencies;

		// Token: 0x040034FC RID: 13564
		private int _statusCode;

		// Token: 0x040034FD RID: 13565
		private string _statusDescription;

		// Token: 0x040034FE RID: 13566
		private List<HeaderElement> _headerElements;

		// Token: 0x040034FF RID: 13567
		private List<ResponseElement> _responseElements;
	}
}
