using System;
using System.Collections.Generic;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x02000231 RID: 561
	internal class ParameterPeekAheadValue
	{
		// Token: 0x0400152B RID: 5419
		internal IEnumerator<SqlDataRecord> Enumerator;

		// Token: 0x0400152C RID: 5420
		internal SqlDataRecord FirstRecord;
	}
}
