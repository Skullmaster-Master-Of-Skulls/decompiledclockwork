using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Databases;

namespace TechnoPro.Common.DAO.Helper
{
	// Token: 0x02000002 RID: 2
	public static class QueryHelperDAO
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static IList<T> ExecuteQueryReturnList<T>(this DatabaseLayer db, string sql, Func<IDataReader, T> GetItemFromRecord, params DbParameter[] parameters) where T : class
		{
			IList<T> list;
			using (IDataReader dataReader = db.ExecuteQueryReader(sql, parameters))
			{
				if (dataReader == null)
				{
					list = null;
				}
				else
				{
					List<T> list2 = new List<T>();
					while (dataReader.Read())
					{
						T t = GetItemFromRecord(dataReader);
						if (t != null)
						{
							list2.Add(t);
						}
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020B4 File Offset: 0x000002B4
		public static IList<T> ExecuteQueryReturnList<T>(this DatabaseLayer db, string sql, Func<IDataReader, IList<T>> GetItemsFromRecord, params DbParameter[] parameters) where T : class
		{
			IList<T> list;
			using (IDataReader dataReader = db.ExecuteQueryReader(sql, parameters))
			{
				if (dataReader == null)
				{
					list = null;
				}
				else
				{
					List<T> list2 = new List<T>();
					while (dataReader.Read())
					{
						IList<T> list3 = GetItemsFromRecord(dataReader);
						if (list3 != null && list3.Count >= 1)
						{
							list2.AddRange(list3);
						}
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000211C File Offset: 0x0000031C
		public static async Task<IList<T>> ExecuteQueryReturnListAsync<T>(this DatabaseLayer db, string sql, Func<IDataReader, T> GetItemFromRecord, params DbParameter[] parameters) where T : class
		{
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync(sql, parameters);
			IList<T> list;
			using (DbDataReader reader = dbDataReader)
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<T> items = new List<T>();
					for (;;)
					{
						TaskAwaiter<bool> taskAwaiter = reader.ReadAsync().GetAwaiter();
						if (!taskAwaiter.IsCompleted)
						{
							await taskAwaiter;
							TaskAwaiter<bool> taskAwaiter2;
							taskAwaiter = taskAwaiter2;
							taskAwaiter2 = default(TaskAwaiter<bool>);
						}
						if (!taskAwaiter.GetResult())
						{
							break;
						}
						T t = GetItemFromRecord(reader);
						if (t != null)
						{
							items.Add(t);
						}
					}
					list = items;
				}
			}
			return list;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002178 File Offset: 0x00000378
		public static async Task<IList<T>> ExecuteQueryReturnListAsync<T>(this DatabaseLayer db, string sql, Func<IDataReader, IList<T>> GetItemsFromRecord, params DbParameter[] parameters) where T : class
		{
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync(sql, parameters);
			IList<T> list;
			using (DbDataReader reader = dbDataReader)
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<T> items = new List<T>();
					for (;;)
					{
						TaskAwaiter<bool> taskAwaiter = reader.ReadAsync().GetAwaiter();
						if (!taskAwaiter.IsCompleted)
						{
							await taskAwaiter;
							TaskAwaiter<bool> taskAwaiter2;
							taskAwaiter = taskAwaiter2;
							taskAwaiter2 = default(TaskAwaiter<bool>);
						}
						if (!taskAwaiter.GetResult())
						{
							break;
						}
						IList<T> list2 = GetItemsFromRecord(reader);
						if (list2 != null && list2.Count >= 1)
						{
							items.AddRange(list2);
						}
					}
					list = items;
				}
			}
			return list;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021D4 File Offset: 0x000003D4
		public static T ExecuteQueryReturnItem<T>(this DatabaseLayer db, string sql, Func<IDataReader, T> GetItemFromRecord, params DbParameter[] parameters) where T : class
		{
			T t;
			using (IDataReader dataReader = db.ExecuteQueryReader(sql, parameters))
			{
				if (dataReader == null || !dataReader.Read())
				{
					t = default(T);
					t = t;
				}
				else
				{
					t = GetItemFromRecord(dataReader);
				}
			}
			return t;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002228 File Offset: 0x00000428
		public static async Task<T> ExecuteQueryReturnItemAsync<T>(this DatabaseLayer db, string sql, Func<IDataReader, T> GetItemFromRecord, params DbParameter[] parameters) where T : class
		{
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync(sql, parameters);
			T t;
			using (DbDataReader reader = dbDataReader)
			{
				bool flag = reader == null;
				if (!flag)
				{
					TaskAwaiter<bool> taskAwaiter = reader.ReadAsync().GetAwaiter();
					if (!taskAwaiter.IsCompleted)
					{
						await taskAwaiter;
						TaskAwaiter<bool> taskAwaiter2;
						taskAwaiter = taskAwaiter2;
						taskAwaiter2 = default(TaskAwaiter<bool>);
					}
					flag = !taskAwaiter.GetResult();
				}
				if (flag)
				{
					t = default(T);
				}
				else
				{
					t = GetItemFromRecord(reader);
				}
			}
			return t;
		}
	}
}
