using System;
using System.Data.Common;

namespace System.Data.Sql
{
	// Token: 0x02000285 RID: 645
	internal sealed class SqlGenericUtil
	{
		// Token: 0x060021AF RID: 8623 RVA: 0x00287C38 File Offset: 0x00287038
		private SqlGenericUtil()
		{
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x00287C58 File Offset: 0x00287058
		internal static Exception NullCommandText()
		{
			return ADP.Argument(Res.GetString("Sql_NullCommandText"));
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x00287C78 File Offset: 0x00287078
		internal static Exception MismatchedMetaDataDirectionArrayLengths()
		{
			return ADP.Argument(Res.GetString("Sql_MismatchedMetaDataDirectionArrayLengths"));
		}
	}
}
