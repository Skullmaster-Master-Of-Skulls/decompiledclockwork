using System;

namespace System.Configuration.Internal
{
	// Token: 0x020000A9 RID: 169
	internal class ConfigSystem : IConfigSystem
	{
		// Token: 0x060006A7 RID: 1703 RVA: 0x0001F578 File Offset: 0x0001D778
		void IConfigSystem.Init(Type typeConfigHost, params object[] hostInitParams)
		{
			this._configRoot = new InternalConfigRoot();
			this._configHost = (IInternalConfigHost)TypeUtil.CreateInstanceWithReflectionPermission(typeConfigHost);
			this._configRoot.Init(this._configHost, false);
			this._configHost.Init(this._configRoot, hostInitParams);
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0001F5C5 File Offset: 0x0001D7C5
		IInternalConfigHost IConfigSystem.Host
		{
			get
			{
				return this._configHost;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0001F5CD File Offset: 0x0001D7CD
		IInternalConfigRoot IConfigSystem.Root
		{
			get
			{
				return this._configRoot;
			}
		}

		// Token: 0x04000449 RID: 1097
		private IInternalConfigRoot _configRoot;

		// Token: 0x0400044A RID: 1098
		private IInternalConfigHost _configHost;
	}
}
