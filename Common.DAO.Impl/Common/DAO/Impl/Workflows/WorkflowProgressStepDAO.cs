using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Databases;
using TechnoPro.Common.DAO.Workflows;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Workflows;

namespace TechnoPro.Common.DAO.Impl.Workflows
{
	// Token: 0x0200001D RID: 29
	public class WorkflowProgressStepDAO : IWorkflowProgressStepDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00005A0F File Offset: 0x00003C0F
		public WorkflowProgressStepDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005A21 File Offset: 0x00003C21
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005A29 File Offset: 0x00003C29
		public OperationContext OpContext { get; set; }

		// Token: 0x060000BF RID: 191 RVA: 0x00005A34 File Offset: 0x00003C34
		public static ProgressStep GetProgressStepFromRecord(IDataRecord record)
		{
			bool flag = record == null || record["ProgressStepId"] is DBNull;
			ProgressStep progressStep;
			if (flag)
			{
				progressStep = null;
			}
			else
			{
				eWorkflowType eWorkflowType;
				Enum.TryParse<eWorkflowType>((record["WorkflowGroupCode"] is DBNull) ? string.Empty : ((string)record["WorkflowGroupCode"]), out eWorkflowType);
				progressStep = new ProgressStep
				{
					ProgressStepId = (Guid)record["ProgressStepId"],
					WorkflowType = eWorkflowType,
					Title = ((record["ProgressTitle"] is DBNull) ? string.Empty : ((string)record["ProgressTitle"])),
					Description = ((record["ProgressDescription"] is DBNull) ? string.Empty : ((string)record["ProgressDescription"])),
					ProgressStepNumber = ((record["ProgressStepNumber"] is DBNull) ? 0 : ((int)record["ProgressStepNumber"])),
					ProgressStepTotalCount = ((record["ProgressStepTotalCount"] is DBNull) ? 0 : ((int)record["ProgressStepTotalCount"]))
				};
			}
			return progressStep;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005B7C File Offset: 0x00003D7C
		public async Task<ProgressStep> LoadProgressStepByIdAsync(Guid progressStepId)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@id", DbType.Guid, progressStepId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT ProgressId,WorkflowGroupCode,ProgressTitle,ProgressDescription,ProgressStepNumber,ProgressStepTotalCount FROM WorkflowProgress WHERE ProgressId=@id", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			ProgressStep progressStep;
			try
			{
				if (reader == null)
				{
					progressStep = null;
				}
				else
				{
					await reader.ReadAsync();
					progressStep = WorkflowProgressStepDAO.GetProgressStepFromRecord(reader);
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return progressStep;
		}
	}
}
