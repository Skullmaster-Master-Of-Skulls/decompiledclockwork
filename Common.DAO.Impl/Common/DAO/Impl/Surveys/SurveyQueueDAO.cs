using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Surveys;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.People;
using TechnoPro.Common.Public.Entities.Surveys;

namespace TechnoPro.Common.DAO.Impl.Surveys
{
	// Token: 0x0200003F RID: 63
	public class SurveyQueueDAO : ISurveyQueueDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x060001A0 RID: 416 RVA: 0x0000ED1A File Offset: 0x0000CF1A
		public SurveyQueueDAO()
		{
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000ED24 File Offset: 0x0000CF24
		public SurveyQueueDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000ED36 File Offset: 0x0000CF36
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x0000ED3E File Offset: 0x0000CF3E
		public OperationContext OpContext { get; set; }

		// Token: 0x060001A4 RID: 420 RVA: 0x0000ED48 File Offset: 0x0000CF48
		public async Task<bool> DeleteSurveyQueueItemAsync(int peopleSurveyId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@id", DbType.Int32, peopleSurveyId) };
			await db.ExecuteNonQueryAsync("UPDATE people_survey Set IsDeleted=1 WHERE people_surveyId=@id", parameters);
			return true;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000ED94 File Offset: 0x0000CF94
		public async Task<IList<SurveyStatus>> LoadLookupSurveyStatusesAsync()
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT PeopleSurveyStatusId,Title,StatusTypeId FROM people_survey_status WHERE IsDisabled=0 ORDER BY StatusTypeId,Title");
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<SurveyStatus> list;
			try
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<SurveyStatus> items = new List<SurveyStatus>();
					while (await reader.ReadAsync())
					{
						int id = ((reader["PeopleSurveyStatusId"] is DBNull) ? 0 : Convert.ToInt32(reader["PeopleSurveyStatusId"]));
						if (id >= 1)
						{
							int statusTypeIdInt = ((reader["StatusTypeId"] is DBNull) ? 0 : ((int)reader["StatusTypeId"]));
							items.Add(new SurveyStatus
							{
								PeopleSurveyStatusId = id,
								Title = reader["Title"].ToString(),
								StatusType = (eSurveyStatusType)(Enum.IsDefined(typeof(eSurveyStatusType), statusTypeIdInt) ? statusTypeIdInt : 0)
							});
						}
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

		// Token: 0x060001A6 RID: 422 RVA: 0x0000EDD8 File Offset: 0x0000CFD8
		public async Task<int?> LoadSurveyIdByPeopleSurveyId(int peopleSurveyId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@peopleSurveyId", DbType.Int32, peopleSurveyId) };
			object obj2 = await db.ExecuteScalarAsync("SELECT surveyid FROM people_survey WHERE people_surveyId=@peopleSurveyId", parameters);
			object obj = obj2;
			obj2 = null;
			return (obj != null && obj is int) ? new int?(Convert.ToInt32(obj)) : null;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000EE24 File Offset: 0x0000D024
		public async Task<SurveyQueueItem> LoadSurveyQueueItemAsync(int peopleSurveyId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@peopleSurveyId", DbType.Int32, peopleSurveyId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT\tps.people_surveyId AS peopleSurveyId,ps.personid,ps.surveyid,ps.DateEntered,ps.FK_PeopleSurveyStatusId AS statusid,\r\n\t\ts.title AS SurveyTitle,s.[Description] AS SurveyDescription,s.FormNum AS screennum,ShortCode AS SurveyShortCode,\r\n\t\tp.student_no,p.firstName,p.middleName,p.lastName,\r\n\t\tc.email,c.emailisnotencrypted,c.assignedcounsellorpid,c.assignedcounsellorfirst,c.assignedcounsellorlast,\r\n        pss.title,pss.StatusTypeId,ps.StaffNote\r\nFROM\tpeople_survey ps LEFT JOIN people_survey_status pss ON pss.PeopleSurveyStatusId=ps.FK_PeopleSurveyStatusId\r\n        LEFT JOIN survey s ON s.SurveyId=ps.surveyid\r\n\t\tLEFT JOIN people p ON p.PersonID=ps.personid\r\n\t\tLEFT JOIN [common] c ON c.personid=ps.personid\r\nWHERE ps.people_surveyId=@peopleSurveyId", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			SurveyQueueItem surveyQueueItem;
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
					surveyQueueItem = null;
				}
				else
				{
					IBatchDecryptor batchDecryptor = db.Encryption.GetBatchDecryptor();
					surveyQueueItem = this.GetSurveyQueueItemFromRecord(reader, batchDecryptor);
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return surveyQueueItem;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000EE70 File Offset: 0x0000D070
		private SurveyQueueItem GetSurveyQueueItemFromRecord(IDataRecord record, IBatchDecryptor batchDecryptor)
		{
			int num = ((record["peopleSurveyId"] is DBNull) ? 0 : Convert.ToInt32(record["peopleSurveyId"]));
			bool flag = num < 1;
			SurveyQueueItem surveyQueueItem;
			if (flag)
			{
				surveyQueueItem = null;
			}
			else
			{
				int num2 = ((record["StatusTypeId"] is DBNull) ? 0 : ((int)record["StatusTypeId"]));
				int num3 = ((record["assignedcounsellorpid"] is DBNull) ? 0 : ((int)record["assignedcounsellorpid"]));
				bool flag2 = record["emailisnotencrypted"] is DBNull || !Convert.ToBoolean(record["emailisnotencrypted"]);
				surveyQueueItem = new SurveyQueueItem
				{
					PeopleSurveyId = num,
					StaffNote = ((record["StaffNote"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])record["StaffNote"])),
					Survey = new SurveyForDisplay
					{
						SurveyId = ((record["SurveyId"] is DBNull) ? 0 : Convert.ToInt32(record["SurveyId"])),
						Title = record["SurveyTitle"].ToString(),
						Description = record["SurveyDescription"].ToString(),
						ScreenNum = ((record["screennum"] is DBNull) ? 0 : ((int)record["screennum"])),
						ShortCode = record["SurveyShortCode"].ToString()
					},
					Student = new BasicPerson
					{
						PersonId = ((record["personid"] is DBNull) ? 0 : Convert.ToInt32(record["personid"])),
						FirstName = ((record["firstname"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])record["firstname"]).Trim()),
						MiddleName = ((record["middlename"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])record["middlename"]).Trim()),
						LastName = ((record["lastname"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])record["lastname"]).Trim()),
						StudentNumber = ((record["student_no"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])record["student_no"]).Trim())
					},
					Status = new SurveyStatus
					{
						PeopleSurveyStatusId = ((record["statusid"] is DBNull) ? 0 : ((int)record["statusid"])),
						Title = record["title"].ToString(),
						StatusType = (eSurveyStatusType)(Enum.IsDefined(typeof(eSurveyStatusType), num2) ? num2 : 0)
					},
					DateEntered = ((record["dateentered"] is DBNull) ? DateTime.MinValue : ((DateTime)record["dateentered"])),
					AssignedCounsellor = ((num3 < 1) ? null : new BasicPerson
					{
						PersonId = num3,
						FirstName = ((record["assignedcounsellorfirst"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])record["assignedcounsellorfirst"]).Trim()),
						LastName = ((record["assignedcounsellorlast"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])record["assignedcounsellorlast"]).Trim())
					}),
					StudentEmail = ((record["email"] is DBNull) ? null : (flag2 ? batchDecryptor.Decrypt((byte[])record["email"]) : Encoding.ASCII.GetString((byte[])record["email"])))
				};
			}
			return surveyQueueItem;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000F2F0 File Offset: 0x0000D4F0
		public async Task<IList<SurveyQueueItem>> LoadSurveyQueueItemsAsync(int surveyId, DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid, params int[] statusIdsToExclude)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[5];
			array[0] = db.GetParameter("@surveyid", DbType.Int32, surveyId);
			array[1] = db.GetParameter("@startdate", DbType.DateTime, startDate);
			array[2] = db.GetParameter("@enddate", DbType.DateTime, (endDate != null) ? endDate.Value : DBNull.Value);
			int num = 3;
			DatabaseLayer databaseLayer = db;
			string text = "@excludeStatusIds";
			DbType dbType = DbType.String;
			object obj;
			if (statusIdsToExclude != null)
			{
				obj = string.Join(",", statusIdsToExclude.Select<int, string>((int g) => g.ToString()));
			}
			else
			{
				obj = DBNull.Value;
			}
			array[num] = databaseLayer.GetParameter(text, dbType, obj);
			array[4] = db.GetParameter("@filterCounsellorPid", DbType.Int32, filterByAssignedCounsellorPid);
			DbParameter[] parameters = array;
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT orderid AS FK_PeopleSurveyStatusId INTO #t1 FROM SplitOrderIDs(COALESCE(@excludeStatusIds,''),',')\r\n\r\nDECLARE @sd datetime = DATEADD(D, 0, DATEDIFF(D, 0, @startdate))\r\nDECLARE @ed datetime = CASE WHEN @enddate IS NULL THEN NULL ELSE DATEADD(D, 1, DATEDIFF(D, 0, @enddate)) END\r\n\r\nSELECT\tps.people_surveyId AS peopleSurveyId,ps.personid,ps.surveyid,ps.DateEntered,ps.FK_PeopleSurveyStatusId AS statusid,\r\n\t\ts.title AS SurveyTitle,s.[Description] AS SurveyDescription,s.FormNum AS screennum,ShortCode AS SurveyShortCode,\r\n\t\tp.student_no,p.firstName,p.middleName,p.lastName,\r\n\t\tc.email,c.emailisnotencrypted,c.assignedcounsellorpid,c.assignedcounsellorfirst,c.assignedcounsellorlast,\r\n        pss.title,pss.StatusTypeId,ps.StaffNote\r\nFROM\tpeople_survey ps LEFT JOIN people_survey_status pss ON pss.PeopleSurveyStatusId=ps.FK_PeopleSurveyStatusId\r\n        LEFT JOIN survey s ON s.SurveyId=ps.surveyid\r\n\t\tLEFT JOIN people p ON p.PersonID=ps.personid\r\n\t\tLEFT JOIN [common] c ON c.personid=ps.personid\r\nWHERE\tps.surveyid=@surveyid AND ps.isdeleted=0 \r\n\t\tAND ps.DateEntered>=@sd \r\n\t\tAND (@ed IS NULL OR ps.DateEntered<@ed)\r\n\t\tAND (ps.FK_PeopleSurveyStatusId IS NULL OR NOT ps.FK_PeopleSurveyStatusId IN (SELECT FK_PeopleSurveyStatusId FROM #t1))\r\n\t\tAND (@filterCounsellorPid IS NULL OR @filterCounsellorPid<1 OR c.assignedcounsellorpid=@filterCounsellorPid)\r\n\r\nDROP TABLE #t1", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<SurveyQueueItem> list;
			try
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					IBatchDecryptor batchDecryptor = db.Encryption.GetBatchDecryptor();
					List<SurveyQueueItem> items = new List<SurveyQueueItem>();
					while (await reader.ReadAsync())
					{
						SurveyQueueItem item = this.GetSurveyQueueItemFromRecord(reader, batchDecryptor);
						if (item != null)
						{
							items.Add(item);
							item = null;
						}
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

		// Token: 0x060001AA RID: 426 RVA: 0x0000F35C File Offset: 0x0000D55C
		public async Task<SurveyQueueItem> UpdateSurveyQueueItemStatusAsync(int peopleSurveyId, int? newPeopleSurveyStatusId)
		{
			bool flag = peopleSurveyId < 1;
			SurveyQueueItem surveyQueueItem;
			if (flag)
			{
				surveyQueueItem = null;
			}
			else
			{
				eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
				OperationContext opContext = this.OpContext;
				DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
				DbParameter[] parameters = new DbParameter[]
				{
					db.GetParameter("@peopleSurveyId", DbType.Int32, peopleSurveyId),
					db.GetParameter("@peopleSurveyStatusId", DbType.Int32, (newPeopleSurveyStatusId != null) ? newPeopleSurveyStatusId.Value : DBNull.Value)
				};
				await db.ExecuteNonQueryAsync("UPDATE people_survey SET FK_PeopleSurveyStatusId=@peopleSurveyStatusId WHERE people_surveyid=@peopleSurveyId", parameters);
				SurveyQueueItem surveyQueueItem2 = await this.LoadSurveyQueueItemAsync(peopleSurveyId);
				surveyQueueItem = surveyQueueItem2;
			}
			return surveyQueueItem;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000F3B0 File Offset: 0x0000D5B0
		public async Task<SurveyQueueItem> UpdateSurveyQueueItemStaffNoteAsync(int peopleSurveyId, string newStaffNote)
		{
			bool flag = peopleSurveyId < 1;
			SurveyQueueItem surveyQueueItem;
			if (flag)
			{
				surveyQueueItem = null;
			}
			else
			{
				eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
				OperationContext opContext = this.OpContext;
				DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
				DbParameter[] parameters = new DbParameter[]
				{
					db.GetParameter("@peopleSurveyId", DbType.Int32, peopleSurveyId),
					db.GetParameter("@staffnote", DbType.Binary, string.IsNullOrWhiteSpace(newStaffNote) ? DBNull.Value : db.Encryption.Encrypt(newStaffNote))
				};
				await db.ExecuteNonQueryAsync("UPDATE people_survey SET StaffNote=@staffnote WHERE people_surveyid=@peopleSurveyId", parameters);
				SurveyQueueItem surveyQueueItem2 = await this.LoadSurveyQueueItemAsync(peopleSurveyId);
				surveyQueueItem = surveyQueueItem2;
			}
			return surveyQueueItem;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000F404 File Offset: 0x0000D604
		public async Task<SurveyQueueItem> UpdateSurveyQueueItemStaffNoteAndStatusAsync(int peopleSurveyId, int? newPeopleSurveyStatusId, string newStaffNote)
		{
			bool flag = peopleSurveyId < 1;
			SurveyQueueItem surveyQueueItem;
			if (flag)
			{
				surveyQueueItem = null;
			}
			else
			{
				eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
				OperationContext opContext = this.OpContext;
				DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
				DbParameter[] parameters = new DbParameter[]
				{
					db.GetParameter("@peopleSurveyId", DbType.Int32, peopleSurveyId),
					db.GetParameter("@peopleSurveyStatusId", DbType.Int32, (newPeopleSurveyStatusId != null) ? newPeopleSurveyStatusId.Value : DBNull.Value),
					db.GetParameter("@staffnote", DbType.Binary, string.IsNullOrWhiteSpace(newStaffNote) ? DBNull.Value : db.Encryption.Encrypt(newStaffNote))
				};
				await db.ExecuteNonQueryAsync("UPDATE people_survey SET FK_PeopleSurveyStatusId=@peopleSurveyStatusId,StaffNote=@staffnote WHERE people_surveyid=@peopleSurveyId", parameters);
				SurveyQueueItem surveyQueueItem2 = await this.LoadSurveyQueueItemAsync(peopleSurveyId);
				surveyQueueItem = surveyQueueItem2;
			}
			return surveyQueueItem;
		}
	}
}
