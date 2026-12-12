using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;

namespace Dapper
{
	// Token: 0x02000046 RID: 70
	internal sealed class TableValuedParameter : SqlMapper.ICustomQueryParameter
	{
		// Token: 0x060002F0 RID: 752 RVA: 0x000118A8 File Offset: 0x0000FAA8
		public TableValuedParameter(DataTable table)
			: this(table, null)
		{
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000118B4 File Offset: 0x0000FAB4
		public TableValuedParameter(DataTable table, string typeName)
		{
			this.table = table;
			this.typeName = typeName;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000118CC File Offset: 0x0000FACC
		static TableValuedParameter()
		{
			PropertyInfo property = typeof(SqlParameter).GetProperty("TypeName", BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.PropertyType == typeof(string) && property.CanWrite)
			{
				TableValuedParameter.setTypeName = (Action<SqlParameter, string>)Delegate.CreateDelegate(typeof(Action<SqlParameter, string>), property.GetSetMethod());
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00011944 File Offset: 0x0000FB44
		void SqlMapper.ICustomQueryParameter.AddParameter(IDbCommand command, string name)
		{
			IDbDataParameter dbDataParameter = command.CreateParameter();
			dbDataParameter.ParameterName = name;
			TableValuedParameter.Set(dbDataParameter, this.table, this.typeName);
			command.Parameters.Add(dbDataParameter);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00011984 File Offset: 0x0000FB84
		internal static void Set(IDbDataParameter parameter, DataTable table, string typeName)
		{
			parameter.Value = SqlMapper.SanitizeParameterValue(table);
			if (string.IsNullOrEmpty(typeName) && table != null)
			{
				typeName = table.GetTypeName();
			}
			if (!string.IsNullOrEmpty(typeName))
			{
				SqlParameter sqlParameter = parameter as SqlParameter;
				if (sqlParameter != null)
				{
					Action<SqlParameter, string> action = TableValuedParameter.setTypeName;
					if (action != null)
					{
						action(sqlParameter, typeName);
					}
					sqlParameter.SqlDbType = SqlDbType.Structured;
				}
			}
		}

		// Token: 0x040000FB RID: 251
		private readonly DataTable table;

		// Token: 0x040000FC RID: 252
		private readonly string typeName;

		// Token: 0x040000FD RID: 253
		private static readonly Action<SqlParameter, string> setTypeName;
	}
}
