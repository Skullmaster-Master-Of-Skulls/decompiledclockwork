using System;
using System.Configuration;
using System.Net.Cache;
using System.Threading;
using Microsoft.Win32;

namespace System.Net.Configuration
{
	// Token: 0x0200033E RID: 830
	internal sealed class RequestCachingSectionInternal
	{
		// Token: 0x06001D92 RID: 7570 RVA: 0x0008C110 File Offset: 0x0008A310
		private RequestCachingSectionInternal()
		{
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0008C118 File Offset: 0x0008A318
		internal RequestCachingSectionInternal(RequestCachingSection section)
		{
			if (!section.DisableAllCaching)
			{
				this.defaultCachePolicy = new RequestCachePolicy(section.DefaultPolicyLevel);
				this.isPrivateCache = section.IsPrivateCache;
				this.unspecifiedMaximumAge = section.UnspecifiedMaximumAge;
			}
			else
			{
				this.disableAllCaching = true;
			}
			this.httpRequestCacheValidator = new HttpRequestCacheValidator(false, this.UnspecifiedMaximumAge);
			this.ftpRequestCacheValidator = new FtpRequestCacheValidator(false, this.UnspecifiedMaximumAge);
			this.defaultCache = new WinInetCache(this.IsPrivateCache, true, true);
			if (section.DisableAllCaching)
			{
				return;
			}
			HttpCachePolicyElement httpCachePolicyElement = section.DefaultHttpCachePolicy;
			if (httpCachePolicyElement.WasReadFromConfig)
			{
				if (httpCachePolicyElement.PolicyLevel == HttpRequestCacheLevel.Default)
				{
					HttpCacheAgeControl httpCacheAgeControl = ((httpCachePolicyElement.MinimumFresh != TimeSpan.MinValue) ? HttpCacheAgeControl.MaxAgeAndMinFresh : HttpCacheAgeControl.MaxAgeAndMaxStale);
					this.defaultHttpCachePolicy = new HttpRequestCachePolicy(httpCacheAgeControl, httpCachePolicyElement.MaximumAge, (httpCachePolicyElement.MinimumFresh != TimeSpan.MinValue) ? httpCachePolicyElement.MinimumFresh : httpCachePolicyElement.MaximumStale);
				}
				else
				{
					this.defaultHttpCachePolicy = new HttpRequestCachePolicy(httpCachePolicyElement.PolicyLevel);
				}
			}
			FtpCachePolicyElement ftpCachePolicyElement = section.DefaultFtpCachePolicy;
			if (ftpCachePolicyElement.WasReadFromConfig)
			{
				this.defaultFtpCachePolicy = new RequestCachePolicy(ftpCachePolicyElement.PolicyLevel);
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001D94 RID: 7572 RVA: 0x0008C238 File Offset: 0x0008A438
		internal static object ClassSyncObject
		{
			get
			{
				if (RequestCachingSectionInternal.classSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref RequestCachingSectionInternal.classSyncObject, obj, null);
				}
				return RequestCachingSectionInternal.classSyncObject;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001D95 RID: 7573 RVA: 0x0008C264 File Offset: 0x0008A464
		internal bool DisableAllCaching
		{
			get
			{
				return this.disableAllCaching;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001D96 RID: 7574 RVA: 0x0008C26C File Offset: 0x0008A46C
		internal RequestCache DefaultCache
		{
			get
			{
				return this.defaultCache;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001D97 RID: 7575 RVA: 0x0008C274 File Offset: 0x0008A474
		internal RequestCachePolicy DefaultCachePolicy
		{
			get
			{
				return this.defaultCachePolicy;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x0008C27C File Offset: 0x0008A47C
		internal bool IsPrivateCache
		{
			get
			{
				return this.isPrivateCache;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x0008C284 File Offset: 0x0008A484
		internal TimeSpan UnspecifiedMaximumAge
		{
			get
			{
				return this.unspecifiedMaximumAge;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001D9A RID: 7578 RVA: 0x0008C28C File Offset: 0x0008A48C
		internal HttpRequestCachePolicy DefaultHttpCachePolicy
		{
			get
			{
				return this.defaultHttpCachePolicy;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001D9B RID: 7579 RVA: 0x0008C294 File Offset: 0x0008A494
		internal RequestCachePolicy DefaultFtpCachePolicy
		{
			get
			{
				return this.defaultFtpCachePolicy;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001D9C RID: 7580 RVA: 0x0008C29C File Offset: 0x0008A49C
		internal HttpRequestCacheValidator DefaultHttpValidator
		{
			get
			{
				return this.httpRequestCacheValidator;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x0008C2A4 File Offset: 0x0008A4A4
		internal FtpRequestCacheValidator DefaultFtpValidator
		{
			get
			{
				return this.ftpRequestCacheValidator;
			}
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x0008C2AC File Offset: 0x0008A4AC
		internal static RequestCachingSectionInternal GetSection()
		{
			object obj = RequestCachingSectionInternal.ClassSyncObject;
			RequestCachingSectionInternal requestCachingSectionInternal;
			lock (obj)
			{
				RequestCachingSection requestCachingSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.RequestCachingSectionPath) as RequestCachingSection;
				if (requestCachingSection == null)
				{
					requestCachingSectionInternal = null;
				}
				else
				{
					try
					{
						requestCachingSectionInternal = new RequestCachingSectionInternal(requestCachingSection);
					}
					catch (Exception ex)
					{
						if (NclUtilities.IsFatal(ex))
						{
							throw;
						}
						throw new ConfigurationErrorsException(SR.GetString("net_config_requestcaching"), ex);
					}
				}
			}
			return requestCachingSectionInternal;
		}

		// Token: 0x04001C46 RID: 7238
		private static object classSyncObject;

		// Token: 0x04001C47 RID: 7239
		private RequestCache defaultCache;

		// Token: 0x04001C48 RID: 7240
		private HttpRequestCachePolicy defaultHttpCachePolicy;

		// Token: 0x04001C49 RID: 7241
		private RequestCachePolicy defaultFtpCachePolicy;

		// Token: 0x04001C4A RID: 7242
		private RequestCachePolicy defaultCachePolicy;

		// Token: 0x04001C4B RID: 7243
		private bool disableAllCaching;

		// Token: 0x04001C4C RID: 7244
		private HttpRequestCacheValidator httpRequestCacheValidator;

		// Token: 0x04001C4D RID: 7245
		private FtpRequestCacheValidator ftpRequestCacheValidator;

		// Token: 0x04001C4E RID: 7246
		private bool isPrivateCache;

		// Token: 0x04001C4F RID: 7247
		private TimeSpan unspecifiedMaximumAge;
	}
}
