using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C5 RID: 709
	internal sealed class DbConnectionPoolCountersNoCounters : DbConnectionPoolCounters
	{
		// Token: 0x06002AF6 RID: 10998 RVA: 0x0011A6E8 File Offset: 0x00119AE8
		private DbConnectionPoolCountersNoCounters()
		{
		}

		// Token: 0x04001B74 RID: 7028
		public static readonly DbConnectionPoolCountersNoCounters SingletonInstance = new DbConnectionPoolCountersNoCounters();
	}
}
