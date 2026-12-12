using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Databases;
using TechnoPro.Common.DAO.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CustomForms.Field;

namespace TechnoPro.Common.DAO.Impl.CustomForms
{
	// Token: 0x02000101 RID: 257
	public class CustomFormListItemDAO : ICustomFormListItemDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000756 RID: 1878 RVA: 0x0000ED1A File Offset: 0x0000CF1A
		public CustomFormListItemDAO()
		{
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0004B488 File Offset: 0x00049688
		public CustomFormListItemDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x0004B49A File Offset: 0x0004969A
		// (set) Token: 0x06000759 RID: 1881 RVA: 0x0004B4A2 File Offset: 0x000496A2
		public OperationContext OpContext { get; set; }

		// Token: 0x0600075A RID: 1882 RVA: 0x0004B4AC File Offset: 0x000496AC
		private CustomListItem GetCustomListItemFromRecord(IDataRecord record)
		{
			return new CustomListItem
			{
				ListItemId = (Guid)record["CustomListItemId"],
				ItemCaption = ((record["ItemCaption"] is DBNull) ? "" : ((string)record["ItemCaption"])),
				OrderNum = ((record["OrderNum"] is DBNull) ? 0 : ((int)record["OrderNum"]))
			};
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0004B538 File Offset: 0x00049738
		public async Task<IList<CustomListItem>> LoadListItemsByGroupIdAsync(Guid customListItemGroupId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@groupid", DbType.Guid, customListItemGroupId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT cli.CustomListItemId,cli.ItemCaption,cli.OrderNum FROM CustomListItem cli WHERE cli.CustomListGroupId=@groupid ORDER BY cli.OrderNum,cli.ItemCaption", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<CustomListItem> list;
			try
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<CustomListItem> items = new List<CustomListItem>();
					while (await reader.ReadAsync())
					{
						CustomListItem item = this.GetCustomListItemFromRecord(reader);
						if (item != null)
						{
							items.Add(item);
						}
						item = null;
					}
					list = items;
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

		// Token: 0x0600075C RID: 1884 RVA: 0x0004B584 File Offset: 0x00049784
		public IList<CustomListItem> LoadListItemsByGroupId(Guid customListItemGroupId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@groupid", DbType.Guid, customListItemGroupId) };
			IList<CustomListItem> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT cli.CustomListItemId,cli.ItemCaption,cli.OrderNum FROM CustomListItem cli WHERE cli.CustomListGroupId=@groupid ORDER BY cli.OrderNum,cli.ItemCaption", array))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<CustomListItem> list2 = new List<CustomListItem>();
					while (dataReader.Read())
					{
						CustomListItem customListItemFromRecord = this.GetCustomListItemFromRecord(dataReader);
						bool flag2 = customListItemFromRecord != null;
						if (flag2)
						{
							list2.Add(customListItemFromRecord);
						}
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0004B63C File Offset: 0x0004983C
		public async Task<CustomListItem> LoadListItemByListItemIdAsync(Guid listItemId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@id", DbType.Guid, listItemId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT cli.CustomListItemId,cli.ItemCaption,cli.OrderNum FROM CustomListItem cli WHERE cli.CustomListItemId=@id", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			CustomListItem customListItem;
			try
			{
				bool flag = reader == null;
				bool flag2 = flag;
				if (!flag2)
				{
					bool flag3 = await reader.ReadAsync();
					flag2 = !flag3;
				}
				if (flag2)
				{
					customListItem = null;
				}
				else
				{
					customListItem = this.GetCustomListItemFromRecord(reader);
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return customListItem;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0004B688 File Offset: 0x00049888
		public CustomListItem LoadListItemByListItemId(Guid listItemId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@id", DbType.Guid, listItemId) };
			CustomListItem customListItem;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT cli.CustomListItemId,cli.ItemCaption,cli.OrderNum FROM CustomListItem cli WHERE cli.CustomListItemId=@id", array))
			{
				bool flag = dataReader == null || !dataReader.Read();
				if (flag)
				{
					customListItem = null;
				}
				else
				{
					customListItem = this.GetCustomListItemFromRecord(dataReader);
				}
			}
			return customListItem;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0004B71C File Offset: 0x0004991C
		public async Task<Guid> CreateListGroupAsync(CustomListItemGroup group)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@caption", DbType.String, group.GroupCaption) };
			object obj = await db.ExecuteScalarAsync("INSERT INTO CustomListGroup (GroupCaption,IsHidden) OUTPUT inserted.CustomListGroupId AS groupid VALUES (@caption,0)", parameters);
			return (Guid)obj;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0004B768 File Offset: 0x00049968
		public async Task<Guid> CreateListItemAsync(Guid customListItemGroupId, CustomListItem item)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@groupid", DbType.Guid, customListItemGroupId),
				db.GetParameter("@caption", DbType.String, item.ItemCaption),
				db.GetParameter("@ordernum", DbType.Int32, item.OrderNum)
			};
			object obj = await db.ExecuteScalarAsync("INSERT INTO CustomListItem (CustomListGroupId,ItemCaption,OrderNum,IsHidden) OUTPUT inserted.CustomListItemId AS itemid VALUES (@groupid,@caption,@ordernum,0)", parameters);
			return (Guid)obj;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0004B7BC File Offset: 0x000499BC
		public async Task UpdateListItemAsync(CustomListItem item)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@id", DbType.Guid, item.ListItemId),
				db.GetParameter("@caption", DbType.String, item.ItemCaption),
				db.GetParameter("@ordernum", DbType.Int32, item.OrderNum)
			};
			await db.ExecuteNonQueryAsync("UPDATE CustomListItem SET ItemCaption=@caption,OrderNum=@ordernum WHERE CustomListItemId=@id", parameters);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0004B808 File Offset: 0x00049A08
		public async Task UpdateListItemGroupAsync(CustomListItemGroup group)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@id", DbType.Guid, group.Id),
				db.GetParameter("@caption", DbType.String, group.GroupCaption)
			};
			await db.ExecuteNonQueryAsync("UPDATE CustomListGroup SET GroupCaption=@caption WHERE CustomListGroupId=@id", parameters);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0004B854 File Offset: 0x00049A54
		public async Task EnableOrDisableListItemAsync(Guid CustomListItemId, bool enable)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@id", DbType.Guid, CustomListItemId),
				db.GetParameter("@ishidden", DbType.Boolean, !enable)
			};
			await db.ExecuteNonQueryAsync("UPDATE CustomListItem SET IsHidden=@ishidden WHERE CustomListItemId=@id", parameters);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0004B8A8 File Offset: 0x00049AA8
		public async Task EnableOrDisableListItemGroupAsync(Guid customListItemGroupId, bool enable)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@groupid", DbType.Guid, customListItemGroupId),
				db.GetParameter("@ishidden", DbType.Boolean, !enable)
			};
			await db.ExecuteNonQueryAsync("UPDATE CustomListGroup SET IsHidden=@ishidden WHERE CustomListGroupId=@id", parameters);
		}
	}
}
