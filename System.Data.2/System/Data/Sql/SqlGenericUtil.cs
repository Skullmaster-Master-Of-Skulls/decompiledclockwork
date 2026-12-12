using System;
using System.Data.Common;

namespace System.Data.Sql
{
	// Token: 0x0200014C RID: 332
	internal sealed class SqlGenericUtil
	{
		// Token: 0x06001363 RID: 4963 RVA: 0x0009A524 File Offset: 0x00099924
		private SqlGenericUtil()
		{
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0009A538 File Offset: 0x00099938
		internal static Exception NullCommandText()
		{
			return ADP.Argument(Res.GetString("Sql_NullCommandText"));
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x0009A554 File Offset: 0x00099954
		internal static Exception MismatchedMetaDataDirectionArrayLengths()
		{
			return ADP.Argument(Res.GetString("Sql_MismatchedMetaDataDirectionArrayLengths"));
		}
	}
}
