using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C7 RID: 711
	internal class DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x0011ABC0 File Offset: 0x00119FC0
		// (set) Token: 0x06002B07 RID: 11015 RVA: 0x0011ABD4 File Offset: 0x00119FD4
		internal DbConnectionPoolGroup PoolGroup
		{
			get
			{
				return this._poolGroup;
			}
			set
			{
				this._poolGroup = value;
			}
		}

		// Token: 0x04001B81 RID: 7041
		private DbConnectionPoolGroup _poolGroup;
	}
}
