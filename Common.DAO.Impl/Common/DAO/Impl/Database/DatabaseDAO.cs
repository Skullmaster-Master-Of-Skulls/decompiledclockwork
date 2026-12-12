using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using ClockWorkLogger;
using Databases;
using TechnoPro.Common.DAO.Database;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;

namespace TechnoPro.Common.DAO.Impl.Database
{
	// Token: 0x020000FD RID: 253
	public class DatabaseDAO : IDatabaseDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x0600072C RID: 1836 RVA: 0x0000ED1A File Offset: 0x0000CF1A
		public DatabaseDAO()
		{
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0004A56C File Offset: 0x0004876C
		public DatabaseDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0004A57E File Offset: 0x0004877E
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x0004A586 File Offset: 0x00048786
		public OperationContext OpContext { get; set; }

		// Token: 0x06000730 RID: 1840 RVA: 0x0004A590 File Offset: 0x00048790
		public bool DoesTableExist(string tableName)
		{
			bool flag;
			try
			{
				string text = "SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[" + tableName + "]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1";
				DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
				DataTable dataTable = databaseLayer.ExecuteQuery(text);
				flag = dataTable.Rows.Count > 0;
			}
			catch (Exception ex)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0004A5F4 File Offset: 0x000487F4
		public bool DoesColumnExist(string tableName, string colName)
		{
			bool flag;
			try
			{
				string text = string.Concat(new string[] { "SELECT * from syscolumns WHERE id=object_id('", tableName, "') AND name='", colName, "'" });
				DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
				DataTable dataTable = databaseLayer.ExecuteQuery(text);
				flag = dataTable.Rows.Count > 0;
			}
			catch (Exception ex)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0004A674 File Offset: 0x00048874
		public void ExecuteCommands(IList<string> commands, bool useTransactions = true)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			if (useTransactions)
			{
				DbTransaction dbTransaction = databaseLayer.BeginDbTransaction();
				try
				{
					foreach (string text in commands)
					{
						try
						{
							databaseLayer.ExecuteNonQueryTransaction(text, dbTransaction, CommandOverrideSettings.CommandOverrideSettingsTimeout180);
						}
						catch (DbException ex)
						{
							CWLogger.Logger.ErrorException("DatabaseDAO::ExecuteCommands: Query='" + text + "'", ex);
							throw;
						}
					}
					databaseLayer.CommitDbTransaction(dbTransaction);
				}
				catch (DbException)
				{
					databaseLayer.RollbackDbTransaction(dbTransaction);
					throw;
				}
			}
			else
			{
				foreach (string text2 in commands)
				{
					try
					{
						databaseLayer.ExecuteNonQuery(text2, CommandOverrideSettings.CommandOverrideSettingsTimeout180);
					}
					catch (DbException ex2)
					{
						CWLogger.Logger.ErrorException("DatabaseDAO::ExecuteCommands: Query='" + text2 + "'", ex2);
						throw;
					}
				}
			}
		}
	}
}
