using System;
using System.Collections;
using System.Configuration;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x0200034D RID: 845
	internal sealed class WebRequestModulesSectionInternal
	{
		// Token: 0x06001E3E RID: 7742 RVA: 0x0008DA30 File Offset: 0x0008BC30
		internal WebRequestModulesSectionInternal(WebRequestModulesSection section)
		{
			if (section.WebRequestModules.Count > 0)
			{
				this.webRequestModules = new ArrayList(section.WebRequestModules.Count);
				foreach (object obj in section.WebRequestModules)
				{
					WebRequestModuleElement webRequestModuleElement = (WebRequestModuleElement)obj;
					try
					{
						this.webRequestModules.Add(new WebRequestPrefixElement(webRequestModuleElement.Prefix, webRequestModuleElement.Type));
					}
					catch (Exception ex)
					{
						if (NclUtilities.IsFatal(ex))
						{
							throw;
						}
						throw new ConfigurationErrorsException(SR.GetString("net_config_webrequestmodules"), ex);
					}
				}
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x0008DAF8 File Offset: 0x0008BCF8
		internal static object ClassSyncObject
		{
			get
			{
				if (WebRequestModulesSectionInternal.classSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref WebRequestModulesSectionInternal.classSyncObject, obj, null);
				}
				return WebRequestModulesSectionInternal.classSyncObject;
			}
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x0008DB24 File Offset: 0x0008BD24
		internal static WebRequestModulesSectionInternal GetSection()
		{
			object obj = WebRequestModulesSectionInternal.ClassSyncObject;
			WebRequestModulesSectionInternal webRequestModulesSectionInternal;
			lock (obj)
			{
				WebRequestModulesSection webRequestModulesSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.WebRequestModulesSectionPath) as WebRequestModulesSection;
				if (webRequestModulesSection == null)
				{
					webRequestModulesSectionInternal = null;
				}
				else
				{
					webRequestModulesSectionInternal = new WebRequestModulesSectionInternal(webRequestModulesSection);
				}
			}
			return webRequestModulesSectionInternal;
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x0008DB7C File Offset: 0x0008BD7C
		internal ArrayList WebRequestModules
		{
			get
			{
				ArrayList arrayList = this.webRequestModules;
				if (arrayList == null)
				{
					arrayList = new ArrayList(0);
				}
				return arrayList;
			}
		}

		// Token: 0x04001CA5 RID: 7333
		private static object classSyncObject;

		// Token: 0x04001CA6 RID: 7334
		private ArrayList webRequestModules;
	}
}
