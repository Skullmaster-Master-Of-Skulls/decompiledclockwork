using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using ClockWorkLogger;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.Academic;
using TechnoPro.Common.DAO.Impl.General;
using TechnoPro.Common.DAO.Impl.People;
using TechnoPro.Common.DAO.Impl.Workflows;
using TechnoPro.Common.DAO.Vets;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Academic;
using TechnoPro.Common.Public.Entities.People;
using TechnoPro.Common.Public.Entities.Vets;

namespace TechnoPro.Common.DAO.Impl.Vets
{
	// Token: 0x0200001F RID: 31
	public class VetsBenefitApplicationDAO : IVetsBenefitApplicationDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x00005BC7 File Offset: 0x00003DC7
		public VetsBenefitApplicationDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005BD9 File Offset: 0x00003DD9
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00005BE1 File Offset: 0x00003DE1
		public OperationContext OpContext { get; set; }

		// Token: 0x060000C4 RID: 196 RVA: 0x00005BEC File Offset: 0x00003DEC
		private static VetsBenefitApplication GetBenefitApplicationFromRecord(IDataReader record, OperationContext opContext, IBatchDecryptor batchDecryptor = null)
		{
			bool flag = record == null;
			VetsBenefitApplication vetsBenefitApplication;
			if (flag)
			{
				vetsBenefitApplication = null;
			}
			else
			{
				PersonBase personFromReader = PeopleDAO.GetPersonFromReader("", record, opContext, batchDecryptor);
				Semester semesterFromRecord = SemesterDAO.GetSemesterFromRecord(record);
				VetsChapter chapterFromRecord = VetsChapterDAO.GetChapterFromRecord(record);
				int num = ((record["PreferredStep"] is DBNull) ? 0 : ((int)record["PreferredStep"]));
				int num2 = ((record["FinalStatus"] is DBNull) ? 0 : ((int)record["FinalStatus"]));
				vetsBenefitApplication = new VetsBenefitApplication
				{
					BenefitApplicationId = (Guid)record["BenefitApplicationId"],
					Chapter = chapterFromRecord,
					Student = personFromReader,
					Semester = semesterFromRecord,
					PerSemesterId = ((record["PerSemesterId"] is DBNull) ? 0 : ((int)record["PerSemesterId"])),
					StudentAgreed = (!(record["StudentAgreeCompleted"] is DBNull) && (bool)record["StudentAgreeCompleted"]),
					BenAppCompleted = (!(record["BenAppCompleted"] is DBNull) && (bool)record["BenAppCompleted"]),
					RegistrationCompleted = (!(record["RegistrationCompleted"] is DBNull) && (bool)record["RegistrationCompleted"]),
					PreferredStep = (Enum.IsDefined(typeof(eVetsBenefitApplicationStep), num) ? new eVetsBenefitApplicationStep?((eVetsBenefitApplicationStep)num) : null),
					FinalStatus = (eVetsRequestStatus)(Enum.IsDefined(typeof(eVetsRequestStatus), num2) ? num2 : 0),
					ScreenerPersonId = ((record["ScreenerPersonId"] is DBNull) ? 0 : ((int)record["ScreenerPersonId"])),
					CertifierPersonId = ((record["CertifierPersonId"] is DBNull) ? 0 : ((int)record["CertifierPersonId"])),
					ModificationHistoryItem = ModificationHistoryItemDAO.GetModificationHistoryItemBaseFromRecord(record, ""),
					CurrentProgressStepId = ((record["ProgressStepId"] is DBNull) ? Guid.Empty : ((Guid)record["ProgressStepId"]))
				};
			}
			return vetsBenefitApplication;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005E60 File Offset: 0x00004060
		public async Task<VetsBenefitApplication> LoadBenefitApplicationByIdAsync(Guid BenefitApplicationId)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@id", DbType.Guid, BenefitApplicationId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT    vba.BenefitApplicationId,vba.PersonId,vba.ChapterId,vba.SemesterId,\r\n            vba.PerSemesterId,\r\n            vba.StudentAgreeCompleted,vba.BenAppCompleted,vba.RegistrationCompleted,\r\n            vba.PreferredStep,vba.FinalStatus,\r\n            vba.ScreenerPersonId,vba.CertifierPersonId,\r\n            vba.CurrentProgressId AS ProgressStepId,wp.WorkflowGroupCode,wp.ProgressTitle,wp.ProgressDescription,wp.ProgressStepNumber,wp.ProgressStepTotalCount,\r\n            vba.DateCreated,vba.WhoCreatedPersonId,vba.DateLastModified,vba.WhoLastModifiedPersonId,\r\n            p.firstname,p.middlename,p.lastname,p.student_no,\r\n            vc.ChapterTitle,vc.ChapterDescription,vc.ChapterFormId,vc.IsDisabled,vc.OrderNum,\r\n            s.SemesterTitle,s.StartDate,s.EndDate\r\nFROM        VetsBenefitApplication vba LEFT JOIN people p ON p.personid=vba.PersonId\r\n            LEFT JOIN VetsChapter vc ON vc.ChapterId=vba.ChapterId\r\n            LEFT JOIN Semester s ON s.SemesterId=vba.SemesterId\r\n            LEFT JOIN WorkflowProgress wp ON wp.ProgressId=vba.CurrentProgressId\r\nWHERE vba.BenefitApplicationId=@id", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			VetsBenefitApplication vetsBenefitApplication;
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
					vetsBenefitApplication = null;
				}
				else
				{
					vetsBenefitApplication = VetsBenefitApplicationDAO.GetBenefitApplicationFromRecord(reader, this.OpContext, null);
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return vetsBenefitApplication;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005EAC File Offset: 0x000040AC
		private static void UpdateBenefitApplicationStatusFromRecord(ref VetsBenefitApplicationStatus baseApplication, IDataReader record, IBatchDecryptor batchDecryptor, OperationContext opContext)
		{
			bool flag = record == null;
			if (!flag)
			{
				baseApplication.Screener = PeopleDAO.GetPersonFromReader("", record, opContext, batchDecryptor);
				baseApplication.Certifier = PeopleDAO.GetPersonFromReader("certifier", record, opContext, batchDecryptor);
				int num = ((record["FinalStatus"] is DBNull) ? 0 : ((int)record["FinalStatus"]));
				baseApplication.FinalStatus = (eVetsRequestStatus)(Enum.IsDefined(typeof(eVetsRequestStatus), num) ? num : 0);
				baseApplication.CurrentProgressStep = WorkflowProgressStepDAO.GetProgressStepFromRecord(record);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005F48 File Offset: 0x00004148
		private static VetsRequestStatusNote GetRequestStatusNoteFromRecord(IDataReader record, IBatchDecryptor batchDecryptor, OperationContext opContext)
		{
			bool flag = record == null;
			VetsRequestStatusNote vetsRequestStatusNote;
			if (flag)
			{
				vetsRequestStatusNote = null;
			}
			else
			{
				int num = ((record["BenefitApplicationStatusDetailNotesId"] is DBNull) ? 0 : ((int)record["BenefitApplicationStatusDetailNotesId"]));
				bool flag2 = num < 1;
				if (flag2)
				{
					vetsRequestStatusNote = null;
				}
				else
				{
					vetsRequestStatusNote = new VetsRequestStatusNote
					{
						BenefitApplicationStatusDetailNotesId = num,
						DateEntered = (DateTime)record["DateEntered"],
						ForStudent = (!(record["ForStudent"] is DBNull) && (bool)record["ForStudent"]),
						Note = ((record["Note"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])record["Note"]))
					};
				}
			}
			return vetsRequestStatusNote;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000602C File Offset: 0x0000422C
		public async Task<VetsBenefitApplicationStatus> LoadBenefitApplicationStatusByIdAsync(VetsBenefitApplicationStatus baseApplication)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@id", DbType.Guid, baseApplication.BenefitApplicationId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT\tvba.BenefitApplicationId,\r\n        vba.FinalStatus,\r\n        vba.ScreenerPersonId AS personid,p.lastName,p.firstname,p.middlename,p.student_no,\r\n        vba.CertifierPersonId AS certifierpersonid,p2.lastName AS certifierlastname,p2.firstname AS certifierfirstname,p2.middlename AS certifiermiddlename,p2.student_no AS certifierstudent_no,\r\n\t\tvba.DateLastModified,\r\n        vba.CurrentProgressId AS ProgressStepId,wp.WorkflowGroupCode,wp.ProgressTitle,wp.ProgressDescription,wp.ProgressStepNumber,wp.ProgressStepTotalCount,\r\n\t\tvn.BenefitApplicationStatusDetailNotesId,vn.DateEntered,vn.ForStudent,vn.Note,\r\n\t\tvn.WhoEnteredPersonId,pwho.firstName AS WhoEnteredFirstName,pwho.middleName AS WhoEnteredMiddleName,\r\n\t\tpwho.lastName AS WhoEnteredLastName,pwho.student_no AS WhoEnteredStudent_no\r\nFROM\tVetsBenefitApplication vba LEFT JOIN people p ON p.PersonID=vba.ScreenerPersonId\r\n        LEFT JOIN people p2 ON p2.PersonID=vba.CertifierPersonId\r\n\t\tLEFT JOIN WorkflowProgress wp ON wp.ProgressId=vba.CurrentProgressId\r\n\t\tLEFT JOIN VetsBenefitApplicationStatusDetailNotes vn ON vn.BenefitApplicationId=vba.BenefitApplicationId\r\n\t\tLEFT JOIN people pwho ON pwho.PersonID=vn.WhoEnteredPersonId\r\nWHERE\tvba.BenefitApplicationId=@id\r\nORDER BY vn.DateEntered DESC", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			VetsBenefitApplicationStatus vetsBenefitApplicationStatus;
			try
			{
				if (reader == null)
				{
					vetsBenefitApplicationStatus = null;
				}
				else
				{
					baseApplication.Notes = new List<VetsRequestStatusNote>();
					bool updatedBaseInfo = false;
					IBatchDecryptor batchDecryptor = db.Encryption.GetBatchDecryptor();
					while (await reader.ReadAsync())
					{
						if (!updatedBaseInfo)
						{
							VetsBenefitApplicationDAO.UpdateBenefitApplicationStatusFromRecord(ref baseApplication, reader, batchDecryptor, this.OpContext);
							updatedBaseInfo = true;
						}
						VetsRequestStatusNote note = VetsBenefitApplicationDAO.GetRequestStatusNoteFromRecord(reader, batchDecryptor, this.OpContext);
						if (note != null)
						{
							baseApplication.Notes.Add(note);
						}
						note = null;
					}
					vetsBenefitApplicationStatus = baseApplication;
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return vetsBenefitApplicationStatus;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00006078 File Offset: 0x00004278
		public async Task UpdateBenefitApplicationStudentInfoAsync(Guid BenefitApplicationId, bool? RegistrationCompleted, Guid? ChapterId, bool? BenAppCompleted, bool? StudentAgreeCompleted, eVetsBenefitApplicationStep? PreferredStep)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] array = new DbParameter[6];
			array[0] = db.GetParameter("@id", DbType.Guid, BenefitApplicationId);
			int num = 1;
			DatabaseLayer databaseLayer = db;
			string text = "@registrationcompleted";
			DbType dbType = DbType.Boolean;
			bool? flag = RegistrationCompleted;
			array[num] = databaseLayer.GetParameter(text, dbType, (flag != null) ? flag.GetValueOrDefault() : DBNull.Value);
			array[2] = db.GetParameter("@chapterid", DbType.Guid, (ChapterId != null && ChapterId.Value != Guid.Empty) ? ChapterId : DBNull.Value);
			int num2 = 3;
			DatabaseLayer databaseLayer2 = db;
			string text2 = "@benappcompleted";
			DbType dbType2 = DbType.Boolean;
			flag = BenAppCompleted;
			array[num2] = databaseLayer2.GetParameter(text2, dbType2, (flag != null) ? flag.GetValueOrDefault() : DBNull.Value);
			int num3 = 4;
			DatabaseLayer databaseLayer3 = db;
			string text3 = "@studentagreecompleted";
			DbType dbType3 = DbType.Boolean;
			flag = StudentAgreeCompleted;
			array[num3] = databaseLayer3.GetParameter(text3, dbType3, (flag != null) ? flag.GetValueOrDefault() : DBNull.Value);
			int num4 = 5;
			DatabaseLayer databaseLayer4 = db;
			string text4 = "@preferredstep";
			DbType dbType4 = DbType.Int32;
			eVetsBenefitApplicationStep? eVetsBenefitApplicationStep = PreferredStep;
			array[num4] = databaseLayer4.GetParameter(text4, dbType4, (eVetsBenefitApplicationStep != null) ? eVetsBenefitApplicationStep.GetValueOrDefault() : DBNull.Value);
			DbParameter[] parameters = array;
			await db.ExecuteNonQueryAsync("UPDATE VetsBenefitApplication SET \r\nregistrationcompleted=COALESCE(@registrationcompleted,registrationcompleted),\r\nchapterid=COALESCE(@chapterid,chapterid),\r\nbenappcompleted=COALESCE(@benappcompleted,benappcompleted),\r\nstudentagreecompleted=COALESCE(@studentagreecompleted,studentagreecompleted),\r\npreferredstep=COALESCE(@preferredstep,preferredstep),\r\ndatelastmodified=getdate()\r\nWHERE BenefitApplicationId=@id", parameters);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000060EC File Offset: 0x000042EC
		public async Task<Guid?> CreateVetsBenefitApplicationAsync(int PersonId, int SemesterId)
		{
			Guid id = Guid.NewGuid();
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetOutputParameter("@newid", DbType.Guid, 0),
				db.GetParameter("@id", DbType.Guid, id),
				db.GetParameter("@pid", DbType.Int32, PersonId),
				db.GetParameter("@semesterid", DbType.Int32, SemesterId),
				db.GetParameter("@whoamipid", DbType.Int32, this.OpContext.WhoAmI)
			};
			await db.ExecuteNonQueryAsync("DECLARE @newBenefitApplicationId [uniqueidentifier]\r\nIF NOT EXISTS(SELECT BenefitApplicationId FROM VetsBenefitApplication WHERE PersonId=@pid AND SemesterId=@semesterid)\r\nBEGIN\r\n\tINSERT INTO VetsBenefitApplication (BenefitApplicationId,PersonId,SemesterId,DateCreated,WhoCreatedPersonId)\r\n\tVALUES (@id,@pid,@semesterid,getdate(),@whoamipid)\r\n\tSET @newBenefitApplicationId=@id\r\nEND\r\n\r\nSET @newid=@newBenefitApplicationId", parameters);
			return (parameters[0].Value is DBNull) ? null : new Guid?((Guid)parameters[0].Value);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006140 File Offset: 0x00004340
		public async Task UpdateVetsBenefitApplicationModificationEntryAsync(Guid BenefitApplicationId, params eVetsBenefitApplicationModificationType[] ModificationTypes)
		{
			int num;
			if (ModificationTypes != null && ModificationTypes.Length >= 1)
			{
				num = ModificationTypes.Sum<eVetsBenefitApplicationModificationType>((eVetsBenefitApplicationModificationType g) => (int)g);
			}
			else
			{
				num = 0;
			}
			int modificationType = num;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@id", DbType.Guid, BenefitApplicationId),
				db.GetParameter("@whoamipid", DbType.Int32, this.OpContext.WhoAmI),
				db.GetParameter("@modtype", DbType.Int32, modificationType)
			};
			try
			{
				await db.ExecuteNonQueryAsync("INSERT INTO VetsBenefitApplicationHistory (BenefitApplicationId,WhoEnteredPersonId,DateEntered,ModificationType) VALUES (@id,@whoamipid,getdate(),@modtype)\r\n\r\nUPDATE VetsBenefitApplication SET DateLastModified=getdate(),WhoLastModifiedPersonId=@whoamipid WHERE BenefitApplicationId=@id", parameters);
			}
			catch (Exception ex)
			{
				CWLogger.Logger.Error("VetsBenefitApplicationDAO.UpdateVetsBenefitApplicationModificationEntry:id={0}:err={1}", BenefitApplicationId.ToString(), ex.ToString());
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006194 File Offset: 0x00004394
		private static VetsStudentCardInfoItem GetVetsStudentCardInfoItemFromRecord(IDataReader record)
		{
			bool flag = record == null || record["BenefitApplicationId"] is DBNull;
			VetsStudentCardInfoItem vetsStudentCardInfoItem;
			if (flag)
			{
				vetsStudentCardInfoItem = null;
			}
			else
			{
				int num = ((record["PreferredStep"] is DBNull) ? 0 : ((int)record["PreferredStep"]));
				int num2 = ((record["FinalStatus"] is DBNull) ? 0 : ((int)record["FinalStatus"]));
				vetsStudentCardInfoItem = new VetsStudentCardInfoItem
				{
					VetsBenefitApplicationId = (Guid)record["BenefitApplicationId"],
					Semester = SemesterDAO.GetSemesterFromRecord(record),
					ChapterId = ((record["ChapterId"] is DBNull) ? null : new Guid?((Guid)record["ChapterId"])),
					ChapterTitle = ((record["ChapterTitle"] is DBNull) ? string.Empty : ((string)record["ChapterTitle"])),
					StudentAgreeCompleted = (!(record["StudentAgreeCompleted"] is DBNull) && (bool)record["StudentAgreeCompleted"]),
					BenAppCompleted = (!(record["StudentAgreeCompleted"] is DBNull) && (bool)record["StudentAgreeCompleted"]),
					RegistrationCompleted = (!(record["StudentAgreeCompleted"] is DBNull) && (bool)record["StudentAgreeCompleted"]),
					PreferredStep = (Enum.IsDefined(typeof(eVetsBenefitApplicationStep), num) ? new eVetsBenefitApplicationStep?((eVetsBenefitApplicationStep)num) : null),
					FinalStatus = (eVetsRequestStatus)(Enum.IsDefined(typeof(eVetsRequestStatus), num2) ? num2 : 0),
					CurrentProgressStepId = ((record["currentprogressid"] is DBNull) ? Guid.Empty : ((Guid)record["currentprogressid"])),
					DateCreated = ((record["DateCreated"] is DBNull) ? DateTime.MinValue : ((DateTime)record["DateCreated"])),
					DateLastModified = ((record["DateLastModified"] is DBNull) ? null : new DateTime?((DateTime)record["DateLastModified"]))
				};
			}
			return vetsStudentCardInfoItem;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000642C File Offset: 0x0000462C
		public async Task<VetsStudentCardInfo> LoadStudentVeteranCardInfoAsync(int PersonId)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@pid", DbType.Int32, PersonId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT    vba.BenefitApplicationId,vba.PersonId,vba.ChapterId,vba.SemesterId,\r\n            vba.StudentAgreeCompleted,vba.BenAppCompleted,vba.RegistrationCompleted,\r\n            vba.PreferredStep,vba.FinalStatus,vba.CurrentProgressId,\r\n            vba.DateCreated,vba.DateLastModified,\r\n            s.SemesterTitle,s.StartDate,s.EndDate,\r\n            vc.ChapterTitle\r\nFROM        VetsBenefitApplication vba LEFT JOIN Semester s ON s.SemesterId=vba.SemesterId\r\n            LEFT JOIN VetsChapter vc ON vc.ChapterId=vba.ChapterId\r\nWHERE       vba.PersonId=@pid AND s.enddate>=getdate()\r\nORDER BY s.StartDate", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			VetsStudentCardInfo vetsStudentCardInfo;
			try
			{
				if (reader == null)
				{
					vetsStudentCardInfo = null;
				}
				else
				{
					List<VetsStudentCardInfoItem> infoItems = new List<VetsStudentCardInfoItem>();
					while (await reader.ReadAsync())
					{
						VetsStudentCardInfoItem item = VetsBenefitApplicationDAO.GetVetsStudentCardInfoItemFromRecord(reader);
						if (item != null)
						{
							infoItems.Add(item);
						}
						item = null;
					}
					vetsStudentCardInfo = new VetsStudentCardInfo
					{
						CurrentAndFutureItems = infoItems.ToArray()
					};
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return vetsStudentCardInfo;
		}
	}
}
