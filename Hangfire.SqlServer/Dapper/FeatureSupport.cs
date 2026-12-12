using System;
using System.Data;

namespace Dapper
{
	// Token: 0x02000041 RID: 65
	internal class FeatureSupport
	{
		// Token: 0x0600021E RID: 542 RVA: 0x0000B3D0 File Offset: 0x000095D0
		public static FeatureSupport Get(IDbConnection connection)
		{
			if (string.Equals((connection != null) ? connection.GetType().Name : null, "npgsqlconnection", StringComparison.OrdinalIgnoreCase))
			{
				return FeatureSupport.Postgres;
			}
			return FeatureSupport.Default;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000B404 File Offset: 0x00009604
		private FeatureSupport(bool arrays)
		{
			this.Arrays = arrays;
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000B414 File Offset: 0x00009614
		public bool Arrays { get; }

		// Token: 0x040000D6 RID: 214
		private static readonly FeatureSupport Default = new FeatureSupport(false);

		// Token: 0x040000D7 RID: 215
		private static readonly FeatureSupport Postgres = new FeatureSupport(true);
	}
}
