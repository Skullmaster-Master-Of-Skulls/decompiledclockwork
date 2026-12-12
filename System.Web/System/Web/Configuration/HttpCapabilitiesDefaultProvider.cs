using System;
using System.Collections;
using System.Globalization;
using System.Security;
using System.Text;
using System.Threading;
using System.Web.Caching;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	/// <summary>The default extension of the <see cref="T:System.Web.Configuration.HttpCapabilitiesProvider" /> class that is included with ASP.NET.</summary>
	// Token: 0x020006F3 RID: 1779
	public class HttpCapabilitiesDefaultProvider : HttpCapabilitiesProvider
	{
		/// <summary>Gets or sets the number of characters from the user agent string to use for caching of the <see cref="T:System.Web.HttpBrowserCapabilities" /> object.</summary>
		/// <returns>The number of characters from the supplied user agent string to use for caching of the <see cref="T:System.Web.HttpBrowserCapabilities" /> object.</returns>
		// Token: 0x170018C8 RID: 6344
		// (get) Token: 0x060055D9 RID: 21977 RVA: 0x0012CA12 File Offset: 0x0012AC12
		// (set) Token: 0x060055DA RID: 21978 RVA: 0x0012CA1A File Offset: 0x0012AC1A
		public int UserAgentCacheKeyLength
		{
			get
			{
				return this._userAgentCacheKeyLength;
			}
			set
			{
				this._userAgentCacheKeyLength = value;
			}
		}

		/// <summary>Gets or sets the type of the class that is used to hold the results from parsing the <see langword="browserCap" /> element of the Web.config file.</summary>
		/// <returns>The type of the class that is used to hold the results from parsing the <see langword="browserCaps" /> element of the Web.config file.</returns>
		// Token: 0x170018C9 RID: 6345
		// (get) Token: 0x060055DB RID: 21979 RVA: 0x0012CA23 File Offset: 0x0012AC23
		// (set) Token: 0x060055DC RID: 21980 RVA: 0x0012CA2B File Offset: 0x0012AC2B
		public Type ResultType
		{
			get
			{
				return this._resultType;
			}
			set
			{
				this._resultType = value;
			}
		}

		/// <summary>Gets or sets the length of time in seconds to retain the <see cref="T:System.Web.HttpBrowserCapabilities" /> object in the cache.</summary>
		/// <returns>The length of time in seconds to retain the <see cref="T:System.Web.HttpBrowserCapabilities" /> object in the cache.</returns>
		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x060055DD RID: 21981 RVA: 0x0012CA34 File Offset: 0x0012AC34
		// (set) Token: 0x060055DE RID: 21982 RVA: 0x0012CA3C File Offset: 0x0012AC3C
		public TimeSpan CacheTime
		{
			get
			{
				return this._cachetime;
			}
			set
			{
				this._cachetime = value;
			}
		}

		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x060055DF RID: 21983 RVA: 0x0012CA45 File Offset: 0x0012AC45
		// (set) Token: 0x060055E0 RID: 21984 RVA: 0x0012CA4D File Offset: 0x0012AC4D
		internal string BrowserCapabilitiesProviderType
		{
			get
			{
				return this._browserCapabilitiesProviderType;
			}
			set
			{
				this._browserCapabilitiesProviderType = value;
			}
		}

		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x060055E1 RID: 21985 RVA: 0x0012CA58 File Offset: 0x0012AC58
		// (set) Token: 0x060055E2 RID: 21986 RVA: 0x0012CA9A File Offset: 0x0012AC9A
		internal HttpCapabilitiesProvider BrowserCapabilitiesProvider
		{
			get
			{
				if (this._browserCapabilitiesProvider == null && this.BrowserCapabilitiesProviderType != null)
				{
					Type type = Type.GetType(this.BrowserCapabilitiesProviderType, true, true);
					this._browserCapabilitiesProvider = (HttpCapabilitiesProvider)Activator.CreateInstance(type);
				}
				return this._browserCapabilitiesProvider;
			}
			set
			{
				this._browserCapabilitiesProvider = value;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.HttpCapabilitiesDefaultProvider" /> class.</summary>
		// Token: 0x060055E3 RID: 21987 RVA: 0x0012CAA4 File Offset: 0x0012ACA4
		public HttpCapabilitiesDefaultProvider()
			: this(RuntimeConfig.GetAppConfig().BrowserCaps)
		{
			if (RuntimeConfig.GetAppConfig().BrowserCaps != null)
			{
				this._userAgentCacheKeyLength = RuntimeConfig.GetAppConfig().BrowserCaps.UserAgentCacheKeyLength;
			}
			if (this._userAgentCacheKeyLength == 0)
			{
				this._userAgentCacheKeyLength = 64;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.HttpCapabilitiesDefaultProvider" /> class with the values of the specified instance.</summary>
		/// <param name="parent">The <see cref="T:System.Web.Configuration.HttpCapabilitiesDefaultProvider" /> instance to use for initializing a new instance.</param>
		// Token: 0x060055E4 RID: 21988 RVA: 0x0012CAF4 File Offset: 0x0012ACF4
		public HttpCapabilitiesDefaultProvider(HttpCapabilitiesDefaultProvider parent)
		{
			this._cacheKeyPrefix = "e" + Interlocked.Increment(ref HttpCapabilitiesDefaultProvider._idCounter).ToString(CultureInfo.InvariantCulture);
			if (parent == null)
			{
				this.ClearParent();
			}
			else
			{
				this._rule = parent._rule;
				if (parent._variables == null)
				{
					this._variables = null;
				}
				else
				{
					this._variables = new Hashtable(parent._variables);
				}
				this._cachetime = parent._cachetime;
				this._resultType = parent._resultType;
			}
			this.AddDependency(string.Empty);
		}

		// Token: 0x170018CD RID: 6349
		// (get) Token: 0x060055E5 RID: 21989 RVA: 0x0012CB8A File Offset: 0x0012AD8A
		internal BrowserCapabilitiesFactoryBase BrowserCapFactory
		{
			get
			{
				return BrowserCapabilitiesCompiler.BrowserCapabilitiesFactory;
			}
		}

		// Token: 0x060055E6 RID: 21990 RVA: 0x0012CB91 File Offset: 0x0012AD91
		internal void ClearParent()
		{
			this._rule = null;
			this._cachetime = TimeSpan.FromSeconds(60.0);
			this._variables = new Hashtable();
			this._resultType = typeof(HttpCapabilitiesBase);
		}

		/// <summary>Adds an HTTP request string to use to parse browser capability information.</summary>
		/// <param name="variable">The string to use to parse browser capability information.</param>
		// Token: 0x060055E7 RID: 21991 RVA: 0x0012CBC9 File Offset: 0x0012ADC9
		public void AddDependency(string variable)
		{
			if (variable.Equals("HTTP_USER_AGENT"))
			{
				variable = string.Empty;
			}
			this._variables[variable] = true;
		}

		/// <summary>Adds a search string that modifies a browser definition.</summary>
		/// <param name="ruleList">The search string that modifies a browser definition.</param>
		// Token: 0x060055E8 RID: 21992 RVA: 0x0012CBF1 File Offset: 0x0012ADF1
		public virtual void AddRuleList(ArrayList ruleList)
		{
			if (ruleList.Count == 0)
			{
				return;
			}
			if (this._rule != null)
			{
				ruleList.Insert(0, this._rule);
			}
			this._rule = new CapabilitiesSection(2, null, null, ruleList);
		}

		// Token: 0x060055E9 RID: 21993 RVA: 0x0012CC20 File Offset: 0x0012AE20
		internal static string GetUserAgent(HttpRequest request)
		{
			string text;
			if (request.ClientTarget.Length > 0)
			{
				text = HttpCapabilitiesDefaultProvider.GetUserAgentFromClientTarget(request.Context.ConfigurationPath, request.ClientTarget);
			}
			else
			{
				text = request.UserAgent;
			}
			if (text != null && text.Length > 512)
			{
				text = text.Substring(0, 512);
			}
			return text;
		}

		// Token: 0x060055EA RID: 21994 RVA: 0x0012CC7C File Offset: 0x0012AE7C
		internal static string GetUserAgentFromClientTarget(VirtualPath configPath, string clientTarget)
		{
			ClientTargetSection clientTarget2 = RuntimeConfig.GetConfig(configPath).ClientTarget;
			string text = null;
			if (clientTarget2.ClientTargets[clientTarget] != null)
			{
				text = clientTarget2.ClientTargets[clientTarget].UserAgent;
			}
			if (text == null)
			{
				throw new HttpException(SR.GetString("Invalid_client_target", new object[] { clientTarget }));
			}
			return text;
		}

		// Token: 0x060055EB RID: 21995 RVA: 0x0012CCD8 File Offset: 0x0012AED8
		private void CacheBrowserCapResult(ref HttpCapabilitiesBase result)
		{
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			if (result.Capabilities == null)
			{
				return;
			}
			string text = "z";
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in result.Capabilities.Keys)
			{
				string text2 = (string)obj;
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = (string)result.Capabilities[text2];
					if (text3 != null)
					{
						stringBuilder.Append(text2);
						stringBuilder.Append("$");
						stringBuilder.Append(text3);
						stringBuilder.Append("$");
					}
				}
			}
			text += stringBuilder.ToString().GetHashCode().ToString(CultureInfo.InvariantCulture);
			HttpCapabilitiesBase httpCapabilitiesBase = internalCache.Get(text) as HttpCapabilitiesBase;
			if (httpCapabilitiesBase != null)
			{
				result = httpCapabilitiesBase;
				return;
			}
			internalCache.Insert(text, result, new CacheInsertOptions
			{
				SlidingExpiration = this._cachetime
			});
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpBrowserCapabilities" /> object for the specified <see cref="T:System.Web.HttpRequest" /> object.</summary>
		/// <param name="request">The <see cref="T:System.Web.HttpRequest" /> object.</param>
		/// <returns>The <see cref="T:System.Web.HttpBrowserCapabilities" /> object for the <see cref="T:System.Web.HttpRequest" /> object that was passed in.</returns>
		// Token: 0x060055EC RID: 21996 RVA: 0x0012CDF4 File Offset: 0x0012AFF4
		public override HttpBrowserCapabilities GetBrowserCapabilities(HttpRequest request)
		{
			return (HttpBrowserCapabilities)this.Evaluate(request);
		}

		// Token: 0x060055ED RID: 21997 RVA: 0x0012CE04 File Offset: 0x0012B004
		internal HttpCapabilitiesBase Evaluate(HttpRequest request)
		{
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string userAgent = HttpCapabilitiesDefaultProvider.GetUserAgent(request);
			string text = userAgent;
			if (text != null && text.Length > this.UserAgentCacheKeyLength)
			{
				text = text.Substring(0, this.UserAgentCacheKeyLength);
			}
			bool flag = false;
			string text2 = this._cacheKeyPrefix + text;
			object obj = internalCache.Get(text2);
			HttpCapabilitiesBase httpCapabilitiesBase = obj as HttpCapabilitiesBase;
			if (httpCapabilitiesBase != null)
			{
				return httpCapabilitiesBase;
			}
			if (obj == HttpCapabilitiesDefaultProvider._disableOptimisticCachingSingleton)
			{
				flag = true;
			}
			else
			{
				httpCapabilitiesBase = this.EvaluateFinal(request, true);
				if (httpCapabilitiesBase.UseOptimizedCacheKey)
				{
					this.CacheBrowserCapResult(ref httpCapabilitiesBase);
					internalCache.Insert(text2, httpCapabilitiesBase, new CacheInsertOptions
					{
						SlidingExpiration = this._cachetime
					});
					return httpCapabilitiesBase;
				}
			}
			IDictionaryEnumerator enumerator = this._variables.GetEnumerator();
			StringBuilder stringBuilder = new StringBuilder(this._cacheKeyPrefix);
			InternalSecurityPermissions.AspNetHostingPermissionLevelLow.Assert();
			while (enumerator.MoveNext())
			{
				string text3 = (string)enumerator.Key;
				string text4;
				if (text3.Length == 0)
				{
					text4 = userAgent;
				}
				else
				{
					text4 = request.ServerVariables[text3];
				}
				if (text4 != null)
				{
					stringBuilder.Append(text4);
				}
			}
			CodeAccessPermission.RevertAssert();
			stringBuilder.Append(BrowserCapabilitiesFactoryBase.GetBrowserCapKey(this.BrowserCapFactory.InternalGetMatchedHeaders(), request));
			string text5 = stringBuilder.ToString();
			if (userAgent == null || flag)
			{
				httpCapabilitiesBase = internalCache.Get(text5) as HttpCapabilitiesBase;
				if (httpCapabilitiesBase != null)
				{
					return httpCapabilitiesBase;
				}
			}
			httpCapabilitiesBase = this.EvaluateFinal(request, false);
			this.CacheBrowserCapResult(ref httpCapabilitiesBase);
			internalCache.Insert(text5, httpCapabilitiesBase, new CacheInsertOptions
			{
				SlidingExpiration = this._cachetime
			});
			if (text2 != null)
			{
				internalCache.Insert(text2, HttpCapabilitiesDefaultProvider._disableOptimisticCachingSingleton, new CacheInsertOptions
				{
					SlidingExpiration = this._cachetime
				});
			}
			return httpCapabilitiesBase;
		}

		// Token: 0x060055EE RID: 21998 RVA: 0x0012CFA8 File Offset: 0x0012B1A8
		internal HttpCapabilitiesBase EvaluateFinal(HttpRequest request, bool onlyEvaluateUserAgent)
		{
			HttpBrowserCapabilities httpBrowserCapabilities = this.BrowserCapFactory.GetHttpBrowserCapabilities(request);
			CapabilitiesState capabilitiesState = new CapabilitiesState(request, httpBrowserCapabilities.Capabilities);
			if (onlyEvaluateUserAgent)
			{
				capabilitiesState.EvaluateOnlyUserAgent = true;
			}
			if (this._rule != null)
			{
				string text = httpBrowserCapabilities["isMobileDevice"];
				httpBrowserCapabilities.Capabilities["isMobileDevice"] = null;
				this._rule.Evaluate(capabilitiesState);
				string text2 = httpBrowserCapabilities["isMobileDevice"];
				if (text2 == null)
				{
					httpBrowserCapabilities.Capabilities["isMobileDevice"] = text;
				}
				else if (text2.Equals("true"))
				{
					httpBrowserCapabilities.DisableOptimizedCacheKey();
				}
			}
			HttpCapabilitiesBase httpCapabilitiesBase = (HttpCapabilitiesBase)HttpRuntime.CreateNonPublicInstance(this._resultType);
			httpCapabilitiesBase.InitInternal(httpBrowserCapabilities);
			return httpCapabilitiesBase;
		}

		// Token: 0x04002D98 RID: 11672
		internal CapabilitiesRule _rule;

		// Token: 0x04002D99 RID: 11673
		internal Hashtable _variables;

		// Token: 0x04002D9A RID: 11674
		internal Type _resultType;

		// Token: 0x04002D9B RID: 11675
		internal TimeSpan _cachetime;

		// Token: 0x04002D9C RID: 11676
		internal string _cacheKeyPrefix;

		// Token: 0x04002D9D RID: 11677
		private int _userAgentCacheKeyLength;

		// Token: 0x04002D9E RID: 11678
		private static int _idCounter;

		// Token: 0x04002D9F RID: 11679
		private const string _isMobileDeviceCapKey = "isMobileDevice";

		// Token: 0x04002DA0 RID: 11680
		private static object _disableOptimisticCachingSingleton = new object();

		// Token: 0x04002DA1 RID: 11681
		private const int _defaultUserAgentCacheKeyLength = 64;

		// Token: 0x04002DA2 RID: 11682
		private string _browserCapabilitiesProviderType;

		// Token: 0x04002DA3 RID: 11683
		private HttpCapabilitiesProvider _browserCapabilitiesProvider;
	}
}
