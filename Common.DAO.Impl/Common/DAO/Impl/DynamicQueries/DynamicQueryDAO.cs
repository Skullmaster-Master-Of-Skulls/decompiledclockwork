using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Databases;
using TechnoPro.Common.DAO.DynamicQueries;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.UnivDataAccess;

namespace TechnoPro.Common.DAO.Impl.DynamicQueries
{
	// Token: 0x020000D7 RID: 215
	public class DynamicQueryDAO : IDynamicQueryDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00036A24 File Offset: 0x00034C24
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x00036A2C File Offset: 0x00034C2C
		public OperationContext OpContext { get; set; }

		// Token: 0x060005CF RID: 1487 RVA: 0x00036A35 File Offset: 0x00034C35
		public DynamicQueryDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext2 = this.OpContext;
			this.DatabaseManager = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext2 != null) ? opContext2.TenantId : null);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00036A68 File Offset: 0x00034C68
		public int? LoadInt(string sql)
		{
			IList<int> list = this.LoadIntList(sql);
			return (list == null || list.Count < 1) ? null : new int?(list[0]);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00036AA8 File Offset: 0x00034CA8
		public IList<int> LoadIntList(string sql)
		{
			IList<int> list;
			using (IDataReader dataReader = this.DatabaseManager.ExecuteQueryReader(sql))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<int> list2 = new List<int>();
					bool flag2 = dataReader.GetFieldType(0) == typeof(int);
					while (dataReader.Read())
					{
						bool flag3 = !(dataReader[0] is DBNull);
						if (flag3)
						{
							bool flag4 = flag2;
							int num;
							if (flag4)
							{
								num = (int)dataReader[0];
							}
							else
							{
								int.TryParse(dataReader[0].ToString(), out num);
							}
							bool flag5 = !list2.Contains(num);
							if (flag5)
							{
								list2.Add(num);
							}
						}
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00036B84 File Offset: 0x00034D84
		public async Task<IList<int>> LoadIntListAsync(string sql)
		{
			DbDataReader dbDataReader = await this.DatabaseManager.ExecuteQueryReaderAsync(sql);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<int> list;
			try
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<int> ids = new List<int>();
					bool isInt = reader.GetFieldType(0) == typeof(int);
					while (await reader.ReadAsync())
					{
						if (!(reader[0] is DBNull))
						{
							int num;
							if (isInt)
							{
								num = (int)reader[0];
							}
							else
							{
								int.TryParse(reader[0].ToString(), out num);
							}
							if (!ids.Contains(num))
							{
								ids.Add(num);
							}
						}
					}
					list = ids;
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return list;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00036BD0 File Offset: 0x00034DD0
		public QueryResult ExecuteQuery(QueryRequest request)
		{
			bool flag = request.Parameters == null || request.Parameters.Count < 1;
			DataTable dataTable;
			if (flag)
			{
				dataTable = this.DatabaseManager.ExecuteQuery(request.Sql);
			}
			else
			{
				DbParameter[] array = request.Parameters.Select<CommonParameter, DbParameter>((CommonParameter g) => this.DatabaseManager.GetParameter(g.Name, (g.DbType != null) ? g.DbType.Value : DbType.String, g.Value)).ToArray<DbParameter>();
				dataTable = this.DatabaseManager.ExecuteQuery(request.Sql, array);
			}
			return new QueryResult
			{
				DataTable = dataTable
			};
		}

		// Token: 0x040002FA RID: 762
		private DatabaseLayer DatabaseManager;
	}
}
