using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Databases;
using TechnoPro.Common.DAO.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CustomForms.Form;

namespace TechnoPro.Common.DAO.Impl.CustomForms
{
	// Token: 0x02000100 RID: 256
	public class CustomFormDAO : ICustomFormDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x0600074C RID: 1868 RVA: 0x0004B1C7 File Offset: 0x000493C7
		public CustomFormDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x0004B1D9 File Offset: 0x000493D9
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x0004B1E1 File Offset: 0x000493E1
		public OperationContext OpContext { get; set; }

		// Token: 0x0600074F RID: 1871 RVA: 0x0004B1EC File Offset: 0x000493EC
		private CustomForm GetFormFromRecord(IDataRecord record)
		{
			return new CustomForm
			{
				FormId = (Guid)record["CustomFormId"],
				Title = record["FormTitle"].ToString().Trim(),
				Xml = record["Xml"].ToString().Trim(),
				IsHidden = (record["ishidden"] != DBNull.Value && Convert.ToBoolean(record["ishidden"]))
			};
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0004B280 File Offset: 0x00049480
		public async Task<CustomForm> LoadFormByIdAsync(Guid formId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@formid", DbType.Guid, formId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT CustomFormId,FormTitle,Xml,IsHidden FROM CustomForm WHERE CustomFormId=@formid", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			CustomForm customForm;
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
					customForm = null;
				}
				else
				{
					customForm = this.GetFormFromRecord(reader);
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return customForm;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0004B2CC File Offset: 0x000494CC
		public CustomForm LoadFormById(Guid formId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@formid", DbType.Guid, formId) };
			CustomForm customForm;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT CustomFormId,FormTitle,Xml,IsHidden FROM CustomForm WHERE CustomFormId=@formid", array))
			{
				bool flag = dataReader == null || !dataReader.Read();
				if (flag)
				{
					customForm = null;
				}
				else
				{
					customForm = this.GetFormFromRecord(dataReader);
				}
			}
			return customForm;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0004B360 File Offset: 0x00049560
		public async Task<Guid> CreateFormAsync(CustomForm form)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@customformid", DbType.Guid, form.FormId),
				db.GetParameter("@title", DbType.String, form.Title ?? ""),
				db.GetParameter("@ishidden", DbType.Boolean, form.IsHidden),
				db.GetParameter("@xml", DbType.Xml, form.Xml ?? "")
			};
			await db.ExecuteNonQueryAsync("INSERT INTO CustomForm (CustomFormId, FormTitle,IsHidden,Xml) VALUES (@customformid, @title,@ishidden,@xml)", parameters);
			return form.FormId;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0004B3AC File Offset: 0x000495AC
		public async Task DeleteFormAsync(Guid formId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@formid", DbType.Guid, formId) };
			await db.ExecuteNonQueryAsync("UPDATE CustomForm SET ishidden=1 WHERE CustomFormId=@formid", parameters);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0004B3F8 File Offset: 0x000495F8
		public async Task UpdateFormAsync(CustomForm form)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@formid", DbType.Guid, form.FormId),
				db.GetParameter("@title", DbType.String, form.Title ?? ""),
				db.GetParameter("@ishidden", DbType.Boolean, form.IsHidden),
				db.GetParameter("@xml", DbType.Xml, form.Xml ?? "")
			};
			await db.ExecuteNonQueryAsync("UPDATE CustomForm SET FormTitle=@title,IsHidden=@ishidden,xml=@xml WHERE CustomFormId=@formid", parameters);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0004B444 File Offset: 0x00049644
		public async Task<IList<CustomForm>> LoadAllCustomFormsAsync()
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT CustomFormId,FormTitle,Xml,IsHidden FROM CustomForm ORDER BY FormTitle");
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<CustomForm> list;
			try
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<CustomForm> items = new List<CustomForm>();
					while (await reader.ReadAsync())
					{
						CustomForm form = this.GetFormFromRecord(reader);
						if (form != null)
						{
							items.Add(form);
						}
						form = null;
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
	}
}
