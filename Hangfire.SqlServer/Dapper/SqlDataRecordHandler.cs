using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.SqlServer.Server;

namespace Dapper
{
	// Token: 0x02000043 RID: 67
	internal sealed class SqlDataRecordHandler : SqlMapper.ITypeHandler
	{
		// Token: 0x0600022A RID: 554 RVA: 0x0000B570 File Offset: 0x00009770
		public object Parse(Type destinationType, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000B578 File Offset: 0x00009778
		public void SetValue(IDbDataParameter parameter, object value)
		{
			SqlDataRecordListTVPParameter.Set(parameter, value as IEnumerable<SqlDataRecord>, null);
		}
	}
}
