using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using Microsoft.SqlServer.Server;

namespace Dapper
{
	// Token: 0x02000044 RID: 68
	internal sealed class SqlDataRecordListTVPParameter : SqlMapper.ICustomQueryParameter
	{
		// Token: 0x0600022D RID: 557 RVA: 0x0000B590 File Offset: 0x00009790
		public SqlDataRecordListTVPParameter(IEnumerable<SqlDataRecord> data, string typeName)
		{
			this.data = data;
			this.typeName = typeName;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000B5A8 File Offset: 0x000097A8
		static SqlDataRecordListTVPParameter()
		{
			PropertyInfo property = typeof(SqlParameter).GetProperty("TypeName", BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.PropertyType == typeof(string) && property.CanWrite)
			{
				SqlDataRecordListTVPParameter.setTypeName = (Action<SqlParameter, string>)Delegate.CreateDelegate(typeof(Action<SqlParameter, string>), property.GetSetMethod());
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000B620 File Offset: 0x00009820
		void SqlMapper.ICustomQueryParameter.AddParameter(IDbCommand command, string name)
		{
			IDbDataParameter dbDataParameter = command.CreateParameter();
			dbDataParameter.ParameterName = name;
			SqlDataRecordListTVPParameter.Set(dbDataParameter, this.data, this.typeName);
			command.Parameters.Add(dbDataParameter);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000B660 File Offset: 0x00009860
		internal static void Set(IDbDataParameter parameter, IEnumerable<SqlDataRecord> data, string typeName)
		{
			parameter.Value = data ?? DBNull.Value;
			SqlParameter sqlParameter = parameter as SqlParameter;
			if (sqlParameter != null)
			{
				sqlParameter.SqlDbType = SqlDbType.Structured;
				sqlParameter.TypeName = typeName;
			}
		}

		// Token: 0x040000DD RID: 221
		private readonly IEnumerable<SqlDataRecord> data;

		// Token: 0x040000DE RID: 222
		private readonly string typeName;

		// Token: 0x040000DF RID: 223
		private static readonly Action<SqlParameter, string> setTypeName;
	}
}
