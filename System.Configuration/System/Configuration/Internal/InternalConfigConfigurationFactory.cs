using System;

namespace System.Configuration.Internal
{
	// Token: 0x020000B9 RID: 185
	internal sealed class InternalConfigConfigurationFactory : IInternalConfigConfigurationFactory
	{
		// Token: 0x06000745 RID: 1861 RVA: 0x0001158A File Offset: 0x0000F78A
		private InternalConfigConfigurationFactory()
		{
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0001F989 File Offset: 0x0001DB89
		Configuration IInternalConfigConfigurationFactory.Create(Type typeConfigHost, params object[] hostInitConfigurationParams)
		{
			return new Configuration(null, typeConfigHost, hostInitConfigurationParams);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0001F993 File Offset: 0x0001DB93
		string IInternalConfigConfigurationFactory.NormalizeLocationSubPath(string subPath, IConfigErrorInfo errorInfo)
		{
			return BaseConfigurationRecord.NormalizeLocationSubPath(subPath, errorInfo);
		}
	}
}
