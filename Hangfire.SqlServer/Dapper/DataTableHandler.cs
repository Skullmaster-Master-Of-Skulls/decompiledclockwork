using System;
using System.Data;

namespace Dapper
{
	// Token: 0x0200003C RID: 60
	internal sealed class DataTableHandler : SqlMapper.ITypeHandler
	{
		// Token: 0x060001F3 RID: 499 RVA: 0x00009D74 File Offset: 0x00007F74
		public object Parse(Type destinationType, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00009D7C File Offset: 0x00007F7C
		public void SetValue(IDbDataParameter parameter, object value)
		{
			TableValuedParameter.Set(parameter, value as DataTable, null);
		}
	}
}
