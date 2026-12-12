using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.DynamicForms;
using TechnoPro.Common.DAO.Intake;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.Intake;

namespace TechnoPro.Common.DAO.Impl.Intake
{
	// Token: 0x020000C6 RID: 198
	public class IntakeAccountDAO : IIntakeAccountDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000551 RID: 1361 RVA: 0x0003320F File Offset: 0x0003140F
		public IntakeAccountDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00033221 File Offset: 0x00031421
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x00033229 File Offset: 0x00031429
		public OperationContext OpContext { get; set; }

		// Token: 0x06000554 RID: 1364 RVA: 0x00033234 File Offset: 0x00031434
		public int CreateNewIntakeAccount(IntakeUserAccount UserAccount)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			IEncryption encryption = databaseLayer.Encryption;
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetOutputParameter("@pid", DbType.Int32, 0),
				databaseLayer.GetParameter("@fne", DbType.Binary, encryption.Encrypt(UserAccount.FirstName ?? "")),
				databaseLayer.GetParameter("@mne", DbType.Binary, encryption.Encrypt(UserAccount.MiddleName ?? "")),
				databaseLayer.GetParameter("@lne", DbType.Binary, encryption.Encrypt(UserAccount.LastName ?? "")),
				databaseLayer.GetParameter("@sne", DbType.Binary, encryption.Encrypt(UserAccount.StudentNumber ?? "")),
				databaseLayer.GetParameter("@email", DbType.Binary, encryption.Encrypt(UserAccount.Email ?? "")),
				databaseLayer.GetParameter("@ip", DbType.Binary, encryption.Encrypt(UserAccount.IpAddress ?? ""))
			};
			databaseLayer.ExecuteNonQuery("INSERT INTO people_intake (firstname,lastname,middlename,student_no,email,isactive,ip,dateadded,note) VALUES (@fne,@lne,@mne,@sne,@email,1,@ip,getdate(),NULL)\r\nSET @pid=(SELECT TOP 1 CAST(@@identity AS int) AS pid FROM people_intake)", array);
			bool flag = array[0].Value == null || array[0].Value is DBNull;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				num = (int)array[0].Value;
			}
			return num;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00033398 File Offset: 0x00031598
		private T GetIntakeEntryFromRecord<T>(IDataRecord record, IBatchDecryptor batchDecryptor, out int intakePersonId) where T : IntakeEntry
		{
			intakePersonId = ((record["personid"] is DBNull) ? 0 : ((int)record["personid"]));
			bool flag = intakePersonId == 0;
			T t;
			if (flag)
			{
				t = default(T);
			}
			else
			{
				T t2 = Activator.CreateInstance<T>();
				t2.StudentNumber = ((record["student_no"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])record["student_no"]).Trim().ToUpper());
				t2.FirstName = ((record["firstname"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])record["firstname"]));
				t2.MiddleName = ((record["middlename"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])record["middlename"]));
				t2.LastName = ((record["lastname"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])record["lastname"]));
				t2.Email = ((record["email"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])record["email"]));
				t2.Ip = record["ip"].ToString().Trim();
				t2.DateAdded = (DateTime)record["dateadded"];
				t2.Note = ((record["note"] is DBNull) ? "" : batchDecryptor.Decrypt((byte[])record["note"]));
				t2.Status = this.GetIntakeStatusFromRecord(record);
				t2.ExistingClockWorkStudentPersonId = ((IntakeAccountDAO.ReaderContainsColumn(record, "existingpid") && !(record["existingpid"] is DBNull)) ? ((int)record["existingpid"]) : 0);
				t = t2;
			}
			return t;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000335D8 File Offset: 0x000317D8
		private static bool ReaderContainsColumn(IDataRecord record, string colName)
		{
			for (int i = 0; i < record.FieldCount; i++)
			{
				bool flag = record.GetName(i).Equals(colName, StringComparison.OrdinalIgnoreCase);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00033618 File Offset: 0x00031818
		public void UpdateActiveIntakeStatus(int[] intakePersonIds, Guid newIntakeStatusId)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] array = new DbParameter[2];
			array[0] = databaseLayer.GetParameter("@pids", DbType.String, string.Join(",", (intakePersonIds ?? new int[0]).Select<int, string>((int g) => g.ToString()).ToArray<string>()));
			array[1] = databaseLayer.GetParameter("@intakeStatusId", DbType.Guid, (newIntakeStatusId == Guid.Empty) ? DBNull.Value : newIntakeStatusId);
			DbParameter[] array2 = array;
			databaseLayer.ExecuteNonQuery("UPDATE people_intake SET IntakeStatusId=@intakeStatusId WHERE personid IN (SELECT orderid AS personid FROM splitorderids(@pids,','))", array2);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000336C4 File Offset: 0x000318C4
		public void UpdateActiveIntakeNote(int[] intakePersonIds, string newNote)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			string text = (newNote ?? "").Trim();
			DbParameter[] array = new DbParameter[2];
			array[0] = databaseLayer.GetParameter("@pids", DbType.String, string.Join(",", (intakePersonIds ?? new int[0]).Select<int, string>((int g) => g.ToString()).ToArray<string>()));
			array[1] = databaseLayer.GetParameter("@note", DbType.Binary, (text.Length > 0) ? databaseLayer.Encryption.Encrypt(text) : DBNull.Value);
			DbParameter[] array2 = array;
			databaseLayer.ExecuteNonQuery("UPDATE people_intake SET note=@note WHERE personid IN (SELECT orderid AS personid FROM splitorderids(@pids,','))", array2);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00033784 File Offset: 0x00031984
		public void MarkIntakesInactiveByStudentNumber(string student_no)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@snum", DbType.Binary, databaseLayer.Encryption.Encrypt((student_no ?? "").Trim().ToUpper())) };
			databaseLayer.ExecuteNonQuery("UPDATE people_intake SET isactive=0 WHERE student_no=@snum", array);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x000337E8 File Offset: 0x000319E8
		public void MarkIntakesInactiveByPersonIds(int[] intakePersonIds)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] array = new DbParameter[1];
			array[0] = databaseLayer.GetParameter("@pids", DbType.String, string.Join(",", intakePersonIds.Select<int, string>((int g) => g.ToString()).ToArray<string>()));
			DbParameter[] array2 = array;
			databaseLayer.ExecuteNonQuery("UPDATE people_intake SET isactive=0 WHERE personid IN (SELECT orderid AS personid FROM splitorderids(@pids,','))", array2);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00033860 File Offset: 0x00031A60
		public IList<IntakeStatus> LoadLookupStatuses()
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			IList<IntakeStatus> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT IntakeStatusId,Title,[Description],BackgroundColor,OrderNum,IsInactive FROM people_intake_status WHERE isinactive=0 ORDER BY OrderNum,Title"))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<IntakeStatus> list2 = new List<IntakeStatus>();
					while (dataReader.Read())
					{
						IntakeStatus intakeStatusFromRecord = this.GetIntakeStatusFromRecord(dataReader);
						bool flag2 = intakeStatusFromRecord == null;
						if (!flag2)
						{
							list2.Add(intakeStatusFromRecord);
						}
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000338F4 File Offset: 0x00031AF4
		public IList<DynamicData> LoadIntakeFormData(string snum, int intakeFormScreenNum)
		{
			string text = (snum ?? "").Trim().ToUpper();
			bool flag = text.Length < 1;
			if (flag)
			{
				throw new Exception("IntakeAccountDAO:LoadIntakeFormData:Can't load intake form data for empty student number");
			}
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetParameter("@snume", DbType.Binary, databaseLayer.Encryption.Encrypt(text)),
				databaseLayer.GetParameter("@screennum", DbType.Int32, intakeFormScreenNum)
			};
			IList<DynamicData> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT personid INTO #tpids FROM people_intake WHERE student_no=@snume\r\nSELECT controlid INTO #tcids FROM dynamicscreencontrols WHERE screennum=@screennum\r\nSELECT #tcids.controlid,#tpids.personid INTO #tpc FROM #tcids LEFT JOIN #tpids ON 1=1\r\n\r\nSELECT\tx.controlid,MAX(x.personid) AS personid \r\nINTO #t1\r\nFROM \r\n(\r\nSELECT\t#tpc.controlid,#tpc.personid\r\nFROM\t#tpc LEFT JOIN maininfoIntake m ON m.controlid=#tpc.controlid AND m.personid=#tpc.personid\r\nWHERE\tNOT m.dataid IS NULL\r\nUNION ALL\r\nSELECT\t#tpc.controlid,#tpc.personid\r\nFROM\t#tpc LEFT JOIN otherinfoIntake m ON m.controlid=#tpc.controlid AND m.personid=#tpc.personid\r\nWHERE\tNOT m.dataid IS NULL\r\nUNION ALL\r\nSELECT\t#tpc.controlid,#tpc.personid\r\nFROM\t#tpc LEFT JOIN datetimeinfoIntake m ON m.controlid=#tpc.controlid AND m.personid=#tpc.personid\r\nWHERE\tNOT m.dataid IS NULL\r\nUNION ALL\r\nSELECT\t#tpc.controlid,#tpc.personid\r\nFROM\t#tpc LEFT JOIN imageinfoIntake m ON m.controlid=#tpc.controlid AND m.personid=#tpc.personid\r\nWHERE\tNOT m.dataid IS NULL\r\n) x GROUP BY x.controlid\r\n\r\nSELECT\t#t1.personid,#t1.controlid,m.*\r\nFROM\t#t1 LEFT JOIN perintakedata2 m ON m.personid=#t1.personid AND m.controlid=#t1.controlid \r\n\t\t\r\n\r\nDROP TABLE #tpids\r\nDROP TABLE #tcids\r\nDROP TABLE #tpc\r\nDROP TABLE #t1", array))
			{
				bool flag2 = dataReader == null;
				if (flag2)
				{
					list = null;
				}
				else
				{
					DynamicDataDAO dynamicDataDAO = new DynamicDataDAO(this.OpContext);
					list = dynamicDataDAO.GetDataListFromRecords(dataReader);
				}
			}
			return list;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000339D4 File Offset: 0x00031BD4
		private IntakeStatus GetIntakeStatusFromRecord(IDataRecord record)
		{
			Guid guid = ((record["IntakeStatusId"] is DBNull) ? Guid.Empty : ((Guid)record["IntakeStatusId"]));
			bool flag = guid == Guid.Empty;
			IntakeStatus intakeStatus;
			if (flag)
			{
				intakeStatus = null;
			}
			else
			{
				intakeStatus = new IntakeStatus
				{
					IntakeStatusId = guid,
					Title = ((record["Title"] is DBNull) ? null : ((string)record["Title"])),
					Description = ((record["Description"] is DBNull) ? null : ((string)record["Description"])),
					BackgroundColor = ((record["BackgroundColor"] is DBNull) ? 0 : ((int)record["BackgroundColor"])),
					IsInactive = (!(record["IsInActive"] is DBNull) && Convert.ToBoolean(record["IsInActive"])),
					OrderNum = ((record["OrderNum"] is DBNull) ? 0 : ((int)record["OrderNum"]))
				};
			}
			return intakeStatus;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00033B14 File Offset: 0x00031D14
		public IntakePerson LoadIntakePersonByStudentNumber(string snum)
		{
			string text = (snum ?? "").Trim().ToUpper();
			bool flag = text.Length < 1;
			if (flag)
			{
				throw new Exception("IntakeAccountDAO:LoadIntakePersonByStudentNumber:Can't load intake person for empty student number");
			}
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@snume", DbType.Binary, databaseLayer.Encryption.Encrypt(text)) };
			IntakePerson intakePerson;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT personid,firstname,middlename,lastname,student_no,email,dateadded FROM people_intake WHERE student_no=@snume AND isactive=1", array))
			{
				bool flag2 = dataReader == null;
				if (flag2)
				{
					intakePerson = null;
				}
				else
				{
					IBatchDecryptor batchDecryptor = databaseLayer.Encryption.GetBatchDecryptor();
					if (!dataReader.Read())
					{
						intakePerson = null;
					}
					else
					{
						intakePerson = new IntakePerson
						{
							StudentNumber = snum,
							FirstName = ((dataReader["firstname"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])dataReader["firstname"])),
							MiddleName = ((dataReader["middlename"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])dataReader["middlename"])),
							LastName = ((dataReader["lastname"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])dataReader["lastname"])),
							Email = ((dataReader["email"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])dataReader["email"]))
						};
					}
				}
			}
			return intakePerson;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00033CE8 File Offset: 0x00031EE8
		public IList<IntakeEntry> LoadPendingIntakeEntries()
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			IList<IntakeEntry> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT\tp.personid,p.firstname,p.middlename,p.lastname,p.student_no,p.email,p.isactive,p.[ip],p.dateadded,\r\n\t\tp.IntakeStatusId,pis.title,pis.[description],pis.backgroundcolor,pis.IsInactive,pis.OrderNum,p.note,\r\n        pp.personid AS existingpid\r\nFROM\tpeople_intake p LEFT JOIN people_intake_status pis ON pis.IntakeStatusId=p.IntakeStatusId\r\n        LEFT JOIN people pp ON pp.student_no=p.student_no\r\nWHERE\tp.isactive=1\r\nORDER BY dateadded DESC"))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<IntakeAccountDAO.IntakeEntryPart> list2 = new List<IntakeAccountDAO.IntakeEntryPart>();
					IBatchDecryptor batchDecryptor = databaseLayer.Encryption.GetBatchDecryptor();
					while (dataReader.Read())
					{
						int num;
						IntakeEntry intakeEntryFromRecord = this.GetIntakeEntryFromRecord<IntakeEntry>(dataReader, batchDecryptor, out num);
						bool flag2 = intakeEntryFromRecord == null;
						if (!flag2)
						{
							list2.Add(new IntakeAccountDAO.IntakeEntryPart
							{
								PersonId = num,
								IntakeEntry = intakeEntryFromRecord
							});
						}
					}
					list2.Sort(delegate(IntakeAccountDAO.IntakeEntryPart g1, IntakeAccountDAO.IntakeEntryPart g2)
					{
						int num2 = g1.IntakeEntry.StudentNumber.CompareTo(g2.IntakeEntry.StudentNumber);
						bool flag6 = num2 != 0;
						int num3;
						if (flag6)
						{
							num3 = num2;
						}
						else
						{
							num3 = g2.IntakeEntry.DateAdded.CompareTo(g1.IntakeEntry.DateAdded);
						}
						return num3;
					});
					int i = 0;
					List<IntakeEntry> list3 = new List<IntakeEntry>();
					while (i < list2.Count)
					{
						IntakeAccountDAO.IntakeEntryPart intakeEntryPart = list2[i];
						string studentNumber = intakeEntryPart.IntakeEntry.StudentNumber;
						int j = i + 1;
						List<int> list4 = new List<int> { intakeEntryPart.PersonId };
						while (j < list2.Count)
						{
							IntakeAccountDAO.IntakeEntryPart intakeEntryPart2 = list2[j];
							string studentNumber2 = intakeEntryPart2.IntakeEntry.StudentNumber;
							bool flag3 = studentNumber2 != studentNumber;
							if (flag3)
							{
								break;
							}
							list4.Add(intakeEntryPart2.PersonId);
							bool flag4 = intakeEntryPart.IntakeEntry.Status == null;
							if (flag4)
							{
								intakeEntryPart.IntakeEntry.Status = intakeEntryPart2.IntakeEntry.Status;
							}
							bool flag5 = string.IsNullOrEmpty(intakeEntryPart.IntakeEntry.Note);
							if (flag5)
							{
								intakeEntryPart.IntakeEntry.Note = intakeEntryPart2.IntakeEntry.Note;
							}
							j++;
						}
						intakeEntryPart.IntakeEntry.PersonIds = list4.Distinct<int>().ToArray<int>();
						list3.Add(intakeEntryPart.IntakeEntry);
						i = j;
					}
					list = list3;
				}
			}
			return list;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00033F18 File Offset: 0x00032118
		public IList<IntakeEntryQueueItem> LoadPendingIntakeEntryQueueItems(int departmentControlId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@cid", DbType.Int32, departmentControlId) };
			IList<IntakeEntryQueueItem> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT\tp.personid,p.firstname,p.middlename,p.lastname,p.student_no,p.email,p.isactive,p.[ip],p.dateadded,\r\n\t\tp.IntakeStatusId,pis.title,pis.[description],pis.backgroundcolor,pis.IsInactive,pis.OrderNum,p.note,\r\n        pp.personid AS existingpid,\r\n        mii.controlvalue AS seldeptid,ll.lookuptext AS seldepttitle\r\nFROM\tpeople_intake p LEFT JOIN people_intake_status pis ON pis.IntakeStatusId=p.IntakeStatusId\r\n        LEFT JOIN people pp ON pp.student_no=p.student_no\r\n        LEFT JOIN maininfointake mii ON mii.personid=p.personid AND mii.controlid=@cid AND @cid>0\r\n        LEFT JOIN lookuplists ll ON ll.lookuplistid=mii.controlvalue\r\nWHERE\tp.isactive=1\r\nORDER BY dateadded DESC", array))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<IntakeAccountDAO.IntakeEntryQueueItemPart> list2 = new List<IntakeAccountDAO.IntakeEntryQueueItemPart>();
					IBatchDecryptor batchDecryptor = databaseLayer.Encryption.GetBatchDecryptor();
					while (dataReader.Read())
					{
						int num;
						IntakeEntryQueueItem intakeEntryFromRecord = this.GetIntakeEntryFromRecord<IntakeEntryQueueItem>(dataReader, batchDecryptor, out num);
						bool flag2 = intakeEntryFromRecord == null;
						if (!flag2)
						{
							intakeEntryFromRecord.SelectedDepartmentValue = ((dataReader["seldeptid"] is DBNull) ? 0 : ((int)dataReader["seldeptid"]));
							intakeEntryFromRecord.SelectedDepartmentTitle = ((dataReader["seldepttitle"] is DBNull) ? "" : ((string)dataReader["seldepttitle"]));
							list2.Add(new IntakeAccountDAO.IntakeEntryQueueItemPart
							{
								PersonId = num,
								IntakeEntry = intakeEntryFromRecord
							});
						}
					}
					list2.Sort(delegate(IntakeAccountDAO.IntakeEntryQueueItemPart g1, IntakeAccountDAO.IntakeEntryQueueItemPart g2)
					{
						int num2 = g1.IntakeEntry.StudentNumber.CompareTo(g2.IntakeEntry.StudentNumber);
						bool flag6 = num2 != 0;
						int num3;
						if (flag6)
						{
							num3 = num2;
						}
						else
						{
							num3 = g2.IntakeEntry.DateAdded.CompareTo(g1.IntakeEntry.DateAdded);
						}
						return num3;
					});
					int i = 0;
					List<IntakeEntryQueueItem> list3 = new List<IntakeEntryQueueItem>();
					while (i < list2.Count)
					{
						IntakeAccountDAO.IntakeEntryQueueItemPart intakeEntryQueueItemPart = list2[i];
						string studentNumber = intakeEntryQueueItemPart.IntakeEntry.StudentNumber;
						int j = i + 1;
						List<int> list4 = new List<int> { intakeEntryQueueItemPart.PersonId };
						while (j < list2.Count)
						{
							IntakeAccountDAO.IntakeEntryQueueItemPart intakeEntryQueueItemPart2 = list2[j];
							string studentNumber2 = intakeEntryQueueItemPart2.IntakeEntry.StudentNumber;
							bool flag3 = studentNumber2 != studentNumber;
							if (flag3)
							{
								break;
							}
							list4.Add(intakeEntryQueueItemPart2.PersonId);
							bool flag4 = intakeEntryQueueItemPart.IntakeEntry.Status == null;
							if (flag4)
							{
								intakeEntryQueueItemPart.IntakeEntry.Status = intakeEntryQueueItemPart2.IntakeEntry.Status;
							}
							bool flag5 = string.IsNullOrEmpty(intakeEntryQueueItemPart.IntakeEntry.Note);
							if (flag5)
							{
								intakeEntryQueueItemPart.IntakeEntry.Note = intakeEntryQueueItemPart2.IntakeEntry.Note;
							}
							j++;
						}
						intakeEntryQueueItemPart.IntakeEntry.PersonIds = list4.Distinct<int>().ToArray<int>();
						list3.Add(intakeEntryQueueItemPart.IntakeEntry);
						i = j;
					}
					list = list3;
				}
			}
			return list;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x000341CC File Offset: 0x000323CC
		public int[] LoadIntakePersonIdsByStudentNumber(string snum)
		{
			string text = (snum ?? "").Trim().ToUpper();
			bool flag = text.Length < 1;
			if (flag)
			{
				throw new Exception("IntakeAccountDAO:LoadIntakePersonByStudentNumber:Can't load intake person ids for empty student number");
			}
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@snume", DbType.Binary, databaseLayer.Encryption.Encrypt(text)) };
			int[] array2;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT personid FROM people_intake WHERE isactive=1 AND student_no=@snume", array))
			{
				bool flag2 = dataReader == null;
				if (flag2)
				{
					array2 = null;
				}
				else
				{
					List<int> list = new List<int>();
					while (dataReader.Read())
					{
						int num = ((dataReader["personid"] is DBNull) ? 0 : ((int)dataReader["personid"]));
						bool flag3 = num > 0;
						if (flag3)
						{
							list.Add(num);
						}
					}
					array2 = list.Distinct<int>().ToArray<int>();
				}
			}
			return array2;
		}

		// Token: 0x020001FE RID: 510
		internal class IntakeEntryPart
		{
			// Token: 0x17000140 RID: 320
			// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x00081DD6 File Offset: 0x0007FFD6
			// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x00081DDE File Offset: 0x0007FFDE
			public int PersonId { get; set; }

			// Token: 0x17000141 RID: 321
			// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x00081DE7 File Offset: 0x0007FFE7
			// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x00081DEF File Offset: 0x0007FFEF
			public IntakeEntry IntakeEntry { get; set; }
		}

		// Token: 0x020001FF RID: 511
		internal class IntakeEntryQueueItemPart
		{
			// Token: 0x17000142 RID: 322
			// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x00081DF8 File Offset: 0x0007FFF8
			// (set) Token: 0x06000CFA RID: 3322 RVA: 0x00081E00 File Offset: 0x00080000
			public int PersonId { get; set; }

			// Token: 0x17000143 RID: 323
			// (get) Token: 0x06000CFB RID: 3323 RVA: 0x00081E09 File Offset: 0x00080009
			// (set) Token: 0x06000CFC RID: 3324 RVA: 0x00081E11 File Offset: 0x00080011
			public IntakeEntryQueueItem IntakeEntry { get; set; }
		}
	}
}
