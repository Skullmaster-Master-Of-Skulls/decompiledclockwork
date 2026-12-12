using System;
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
	// Token: 0x020000FF RID: 255
	public class CustomFieldDAO : ICustomFieldDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000746 RID: 1862 RVA: 0x0004B0C1 File Offset: 0x000492C1
		public CustomFieldDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x0004B0D3 File Offset: 0x000492D3
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x0004B0DB File Offset: 0x000492DB
		public OperationContext OpContext { get; set; }

		// Token: 0x06000749 RID: 1865 RVA: 0x0004B0E4 File Offset: 0x000492E4
		public async Task<Guid> CreateDataInstanceAsync(CustomDataInstance dataInstance)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@title", DbType.String, dataInstance.Title ?? ""),
				db.GetParameter("@datatypecode", DbType.Int32, (int)dataInstance.DataType),
				db.GetParameter("@purposecode", DbType.Int32, (int)dataInstance.Purpose),
				db.GetParameter("@ishidden", DbType.Boolean, dataInstance.IsHidden)
			};
			object obj = await db.ExecuteScalarAsync("INSERT INTO CustomDataInstance(caption,datapurposecode,datatypecode,ishidden) OUTPUT inserted.DataInstanceId AS DataInstanceId VALUES (@title,@purposecode,@datatypecode,@ishidden)", parameters);
			return (Guid)obj;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0004B130 File Offset: 0x00049330
		public async Task DeleteDataInstanceAsync(Guid dataInstanceId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetOutputParameter("@datainstanceid", DbType.Guid, 0) };
			await db.ExecuteNonQueryAsync("UPDATE CustomDataInstance SEt ishidden=1 WHERE datainstanceid=@datainstanceid", parameters);
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0004B17C File Offset: 0x0004937C
		public async Task UpdateDataInstanceAsync(CustomDataInstance dataInstance)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetOutputParameter("@datainstanceid", DbType.Guid, 0),
				db.GetParameter("@title", DbType.String, dataInstance.Title ?? ""),
				db.GetParameter("@purposecode", DbType.Int32, (int)dataInstance.Purpose),
				db.GetParameter("@ishidden", DbType.Boolean, dataInstance.IsHidden)
			};
			await db.ExecuteNonQueryAsync("UPDATE CustomDataInstance SET caption=@title,datapurposecode=@purposecode,ishidden=@ishidden WHERE datainstanceid=@datainstanceid", parameters);
		}
	}
}
