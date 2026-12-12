using System;
using System.Reflection;
using TechnoPro.Common.ICore.AppointmentSync;
using TechnoPro.Common.Public.Entities.AppointmentSync;

namespace TechnoPro.Common.Core.ApplicationSyncFactories
{
	// Token: 0x02000002 RID: 2
	public static class ApplicationSyncFactory
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static IApplicationSyncFactory GetSyncFactory(SyncOperationContext opContext)
		{
			eApplicationSyncProviderName appSyncProviderName = opContext.AppSyncProviderName;
			eApplicationSyncProviderName eApplicationSyncProviderName = appSyncProviderName;
			IApplicationSyncFactory applicationSyncFactory;
			if (eApplicationSyncProviderName != eApplicationSyncProviderName.MicrosofExchange)
			{
				if (eApplicationSyncProviderName != eApplicationSyncProviderName.GoogleCalendar)
				{
					applicationSyncFactory = ApplicationSyncFactory.GetExchangeSyncFactory(opContext);
				}
				else
				{
					applicationSyncFactory = ApplicationSyncFactory.GetGoogleCalendarSyncFactory(opContext);
				}
			}
			else
			{
				applicationSyncFactory = ApplicationSyncFactory.GetExchangeSyncFactory(opContext);
			}
			return applicationSyncFactory;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002090 File Offset: 0x00000290
		private static IApplicationSyncFactory GetGoogleCalendarSyncFactory(SyncOperationContext opContext)
		{
			Assembly assembly = Assembly.Load("Common.Core.GoogleCalendar");
			bool flag = assembly == null;
			IApplicationSyncFactory applicationSyncFactory;
			if (flag)
			{
				applicationSyncFactory = null;
			}
			else
			{
				Type type = assembly.GetType("TechnoPro.Common.Core.GoogleCalendar.GoogleCalendarSyncFactory");
				applicationSyncFactory = (IApplicationSyncFactory)Activator.CreateInstance(type, new object[] { opContext });
			}
			return applicationSyncFactory;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020E0 File Offset: 0x000002E0
		private static IApplicationSyncFactory GetExchangeSyncFactory(SyncOperationContext opContext)
		{
			Assembly assembly = Assembly.Load("Common.Core.Exchange");
			bool flag = assembly == null;
			IApplicationSyncFactory applicationSyncFactory;
			if (flag)
			{
				applicationSyncFactory = null;
			}
			else
			{
				Type type = assembly.GetType("TechnoPro.Common.Core.Exchange.ExchangeSyncFactory");
				applicationSyncFactory = (IApplicationSyncFactory)Activator.CreateInstance(type, new object[] { opContext });
			}
			return applicationSyncFactory;
		}
	}
}
