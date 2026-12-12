using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using ClockWorkLogger;
using Databases;
using TechnoPro.Common.DAO.StudentAccommodationRequests;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.StudentAccommodationRequests;

namespace TechnoPro.Common.DAO.Impl.StudentAccommodationRequests
{
	// Token: 0x02000044 RID: 68
	public class SelfRegTrackingDAO : ISelfRegTrackingDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00010319 File Offset: 0x0000E519
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00010321 File Offset: 0x0000E521
		public OperationContext OpContext { get; set; }

		// Token: 0x060001CA RID: 458 RVA: 0x0001032C File Offset: 0x0000E52C
		public async Task LogExternalStaffLoaAccessAsync(LoaExternalAccessLogItem logItem)
		{
			try
			{
				DatabaseLayer databaseManager = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWorkTracking, this.OpContext.TenantId);
				DbParameter[] parameters = new DbParameter[]
				{
					databaseManager.GetParameter("@staffpid", DbType.Int32, logItem.StaffPersonId),
					databaseManager.GetParameter("@studentpid", DbType.Int32, logItem.StudentPersonId),
					databaseManager.GetParameter("@lucid", DbType.Int32, (logItem.LuCourseId > 0) ? logItem.LuCourseId : DBNull.Value)
				};
				await databaseManager.ExecuteNonQueryAsync("INSERT INTO LoaExternalLog (personid,studentpersonid,lucourseid) VALUES (@staffpid,@studentpid,@lucid)", parameters);
				databaseManager = null;
				parameters = null;
			}
			catch (Exception ex)
			{
				CWLogger.Logger.Error("SelfRegTrackingDAO:LogExternalStaffLoaAccess:Failed:err={0}", ex.ToString());
			}
		}
	}
}
