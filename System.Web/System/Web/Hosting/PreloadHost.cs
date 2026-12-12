using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007D5 RID: 2005
	internal sealed class PreloadHost : MarshalByRefObject, IRegisteredObject
	{
		// Token: 0x06006021 RID: 24609 RVA: 0x00047478 File Offset: 0x00045678
		public PreloadHost()
		{
			HostingEnvironment.RegisterObject(this);
		}

		// Token: 0x06006022 RID: 24610 RVA: 0x0014C1E4 File Offset: 0x0014A3E4
		public void CreateIProcessHostPreloadClientInstanceAndCallPreload(string preloadObjTypeName, string[] paramsForStartupObj)
		{
			using (new ApplicationImpersonationContext())
			{
				Type type = null;
				try
				{
					type = Type.GetType(preloadObjTypeName, true);
				}
				catch (Exception ex)
				{
					throw new InvalidOperationException(Misc.FormatExceptionMessage(ex, new string[] { SR.GetString("Failure_Create_Application_Preload_Provider_Type", new object[] { preloadObjTypeName }) }));
				}
				if (!typeof(IProcessHostPreloadClient).IsAssignableFrom(type))
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_Application_Preload_Provider_Type", new object[] { preloadObjTypeName }));
				}
				IProcessHostPreloadClient processHostPreloadClient = (IProcessHostPreloadClient)Activator.CreateInstance(type);
				processHostPreloadClient.Preload(paramsForStartupObj);
			}
		}

		// Token: 0x17001B7F RID: 7039
		// (get) Token: 0x06006023 RID: 24611 RVA: 0x0014321C File Offset: 0x0014141C
		internal Exception InitializationException
		{
			get
			{
				return HttpRuntime.InitializationException;
			}
		}

		// Token: 0x06006024 RID: 24612 RVA: 0x0004763F File Offset: 0x0004583F
		void IRegisteredObject.Stop(bool immediate)
		{
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x06006025 RID: 24613 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}
	}
}
