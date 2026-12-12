using System;

namespace System.Configuration.Internal
{
	// Token: 0x020000BE RID: 190
	internal sealed class InternalConfigSettingsFactory : IInternalConfigSettingsFactory
	{
		// Token: 0x0600079E RID: 1950 RVA: 0x0001158A File Offset: 0x0000F78A
		private InternalConfigSettingsFactory()
		{
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00020363 File Offset: 0x0001E563
		void IInternalConfigSettingsFactory.SetConfigurationSystem(IInternalConfigSystem configSystem, bool initComplete)
		{
			ConfigurationManager.SetConfigurationSystem(configSystem, initComplete);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0002036C File Offset: 0x0001E56C
		void IInternalConfigSettingsFactory.CompleteInit()
		{
			ConfigurationManager.CompleteConfigInit();
		}
	}
}
