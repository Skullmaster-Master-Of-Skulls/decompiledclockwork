using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.DynamicForms.Adapters;
using TechnoPro.Common.DAO.StudentFiles;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.StudentFiles;

namespace TechnoPro.Common.DAO.Impl.StudentFiles
{
	// Token: 0x02000040 RID: 64
	public class StudentFilesQueueDAO : IStudentFilesQueueDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000F45D File Offset: 0x0000D65D
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0000F465 File Offset: 0x0000D665
		public OperationContext OpContext { get; set; }

		// Token: 0x060001AF RID: 431 RVA: 0x0000F46E File Offset: 0x0000D66E
		public StudentFilesQueueDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000F480 File Offset: 0x0000D680
		public async Task<IList<StudentFilesLookupStatus>> GetStudentFileLookupStatusesAsync(int cid)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@cid", DbType.Int32, cid) };
			object obj2 = await db.ExecuteScalarAsync("SELECT TOP 1 ll.lookuptext FROM dynamiccontrols dc LEFT JOIN lookuplists ll ON ll.lookupgroupid=dc.setting1 WHERE dc.controlid=@cid ORDER BY ll.ordernum", parameters);
			object obj = obj2;
			obj2 = null;
			IList<StudentFilesLookupStatus> list;
			if (obj == null || !(obj is string))
			{
				list = null;
			}
			else
			{
				list = (from h in Convert.ToString(obj).Split(new char[] { '`' }).Skip<string>(1)
						.Select<string, StudentFilesLookupStatus>(delegate(string g)
						{
							string text = g.Trim();
							StudentFilesLookupStatus studentFilesLookupStatus;
							if (text.Length <= 0)
							{
								studentFilesLookupStatus = null;
							}
							else
							{
								StudentFilesLookupStatus studentFilesLookupStatus2 = new StudentFilesLookupStatus();
								studentFilesLookupStatus2.Title = text;
								studentFilesLookupStatus = studentFilesLookupStatus2;
								studentFilesLookupStatus2.StatusType = this.GetStatusTypeFromStatusString(text);
							}
							return studentFilesLookupStatus;
						})
					where h != null
					select h).ToList<StudentFilesLookupStatus>();
			}
			return list;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000F4CC File Offset: 0x0000D6CC
		public IList<StudentFilesLookupStatus> GetStudentFileLookupStatuses(int cid)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@cid", DbType.Int32, cid) };
			object obj = databaseLayer.ExecuteScalar("SELECT TOP 1 ll.lookuptext FROM dynamiccontrols dc LEFT JOIN lookuplists ll ON ll.lookupgroupid=dc.setting1 WHERE dc.controlid=@cid ORDER BY ll.ordernum", array);
			bool flag = obj == null || !(obj is string);
			IList<StudentFilesLookupStatus> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				list = (from h in Convert.ToString(obj).Split(new char[] { '`' }).Skip<string>(1)
						.Select<string, StudentFilesLookupStatus>(delegate(string g)
						{
							string text = g.Trim();
							StudentFilesLookupStatus studentFilesLookupStatus;
							if (text.Length <= 0)
							{
								studentFilesLookupStatus = null;
							}
							else
							{
								StudentFilesLookupStatus studentFilesLookupStatus2 = new StudentFilesLookupStatus();
								studentFilesLookupStatus2.Title = text;
								studentFilesLookupStatus = studentFilesLookupStatus2;
								studentFilesLookupStatus2.StatusType = this.GetStatusTypeFromStatusString(text);
							}
							return studentFilesLookupStatus;
						})
					where h != null
					select h).ToList<StudentFilesLookupStatus>();
			}
			return list;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000F594 File Offset: 0x0000D794
		private eStudentFileStatusType GetStatusTypeFromStatusString(string s)
		{
			bool flag = string.IsNullOrWhiteSpace(s);
			eStudentFileStatusType eStudentFileStatusType;
			if (flag)
			{
				eStudentFileStatusType = eStudentFileStatusType.Open;
			}
			else
			{
				var anon = ((eStudentFileStatusType[])Enum.GetValues(typeof(eStudentFileStatusType))).Select((eStudentFileStatusType g) => new
				{
					EnumItem = g,
					AttrItem = g.GetAttribute<StudentFileStatusTypeAttribute>()
				}).FirstOrDefault(m => m.AttrItem != null && m.AttrItem.PostFix != null && s.EndsWith(m.AttrItem.PostFix, StringComparison.OrdinalIgnoreCase));
				eStudentFileStatusType = ((anon != null) ? anon.EnumItem : eStudentFileStatusType.Open);
			}
			return eStudentFileStatusType;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000F61C File Offset: 0x0000D81C
		public async Task<IList<StudentFilesQueueStudentItem>> LoadStudentFilesQueueStudentItemsAsync(int cid, DateTime startDate, bool loadClosedStudents)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@cid", DbType.Int32, cid),
				db.GetParameter("@startDate", DbType.DateTime, startDate.Date),
				db.GetParameter("@loadClosed", DbType.Boolean, loadClosedStudents)
			};
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT  o.personid,o.dataid,CAST(o.controlvalue AS varchar(max)) AS controlvalue,\r\n        p.firstname,p.middlename,p.lastname,p.student_no,c.email,c.assignedcounsellorfirst,c.assignedcounsellorlast,c.assignedcounsellorpid\r\nFROM    OtherInfoPsFileUpload ofu LEFT JOIN OtherInfoPS o ON o.PersonID=ofu.FK_personid \r\n        LEFT JOIN people p ON p.personid=o.personid\r\n        LEFT JOIN common c ON c.personid=o.personid\r\nWHERE   (@loadClosed=1 OR ofu.IsAtLeastOneFileStatusOpen=1) AND ofu.LastUpdated>=@startDate AND o.ControlID=@cid\r\nORDER BY o.personid,o.dataid DESC", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<StudentFilesQueueStudentItem> list;
			try
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<StudentFilesQueueStudentItem> items = new List<StudentFilesQueueStudentItem>();
					IBatchDecryptor batchDecryptor = db.Encryption.GetBatchDecryptor();
					while (await reader.ReadAsync())
					{
						StudentFilesQueueDAO.<>c__DisplayClass8_0 CS$<>8__locals1 = new StudentFilesQueueDAO.<>c__DisplayClass8_0();
						CS$<>8__locals1.pid = ((reader["personid"] is DBNull) ? 0 : Convert.ToInt32(reader["personid"]));
						if (CS$<>8__locals1.pid >= 1 && !items.Any<StudentFilesQueueStudentItem>((StudentFilesQueueStudentItem g) => g.PersonId == CS$<>8__locals1.pid))
						{
							IList<StudentFilesQueueFileItem> fileItems = this.ExtractFileItemsFromReader(reader);
							if (fileItems.Count >= 1)
							{
								items.Add(new StudentFilesQueueStudentItem
								{
									FileItems = fileItems,
									PersonId = CS$<>8__locals1.pid,
									DataId = ((reader["dataid"] is DBNull) ? 0 : Convert.ToInt32(reader["dataid"])),
									FirstName = ((reader["firstname"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])reader["firstname"])),
									MiddleName = ((reader["middlename"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])reader["middlename"])),
									LastName = ((reader["lastname"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])reader["lastname"])),
									StudentNumber = ((reader["student_no"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])reader["student_no"])),
									Email = ((reader["email"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])reader["email"])),
									AssignedCounsellorFirstName = ((reader["assignedcounsellorfirst"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])reader["assignedcounsellorfirst"])),
									AssignedCounsellorLastName = ((reader["assignedcounsellorlast"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])reader["assignedcounsellorlast"])),
									AssignedCounsellorPersonId = ((reader["assignedcounsellorpid"] is DBNull) ? 0 : Convert.ToInt32(reader["assignedcounsellorpid"]))
								});
								CS$<>8__locals1 = null;
								fileItems = null;
							}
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

		// Token: 0x060001B4 RID: 436 RVA: 0x0000F678 File Offset: 0x0000D878
		public IList<StudentFilesQueueStudentItem> LoadStudentFilesQueueStudentItems(int cid, DateTime startDate, bool loadClosedStudents)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetParameter("@cid", DbType.Int32, cid),
				databaseLayer.GetParameter("@startDate", DbType.DateTime, startDate.Date),
				databaseLayer.GetParameter("@loadClosed", DbType.Boolean, loadClosedStudents)
			};
			IList<StudentFilesQueueStudentItem> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT  o.personid,o.dataid,CAST(o.controlvalue AS varchar(max)) AS controlvalue,\r\n        p.firstname,p.middlename,p.lastname,p.student_no,c.email,c.assignedcounsellorfirst,c.assignedcounsellorlast,c.assignedcounsellorpid\r\nFROM    OtherInfoPsFileUpload ofu LEFT JOIN OtherInfoPS o ON o.PersonID=ofu.FK_personid \r\n        LEFT JOIN people p ON p.personid=o.personid\r\n        LEFT JOIN common c ON c.personid=o.personid\r\nWHERE   (@loadClosed=1 OR ofu.IsAtLeastOneFileStatusOpen=1) AND ofu.LastUpdated>=@startDate AND o.ControlID=@cid\r\nORDER BY o.personid,o.dataid DESC", array))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<StudentFilesQueueStudentItem> list2 = new List<StudentFilesQueueStudentItem>();
					IBatchDecryptor batchDecryptor = databaseLayer.Encryption.GetBatchDecryptor();
					while (dataReader.Read())
					{
						int pid = ((dataReader["personid"] is DBNull) ? 0 : Convert.ToInt32(dataReader["personid"]));
						bool flag2 = pid < 1 || list2.Any<StudentFilesQueueStudentItem>((StudentFilesQueueStudentItem g) => g.PersonId == pid);
						if (!flag2)
						{
							IList<StudentFilesQueueFileItem> list3 = this.ExtractFileItemsFromReader(dataReader);
							bool flag3 = list3.Count < 1;
							if (!flag3)
							{
								list2.Add(new StudentFilesQueueStudentItem
								{
									FileItems = list3,
									PersonId = pid,
									DataId = ((dataReader["dataid"] is DBNull) ? 0 : Convert.ToInt32(dataReader["dataid"])),
									FirstName = ((dataReader["firstname"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])dataReader["firstname"])),
									MiddleName = ((dataReader["middlename"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])dataReader["middlename"])),
									LastName = ((dataReader["lastname"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])dataReader["lastname"])),
									StudentNumber = ((dataReader["student_no"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])dataReader["student_no"])),
									Email = ((dataReader["email"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])dataReader["email"])),
									AssignedCounsellorFirstName = ((dataReader["assignedcounsellorfirst"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])dataReader["assignedcounsellorfirst"])),
									AssignedCounsellorLastName = ((dataReader["assignedcounsellorlast"] is DBNull) ? string.Empty : batchDecryptor.Decrypt((byte[])dataReader["assignedcounsellorlast"])),
									AssignedCounsellorPersonId = ((dataReader["assignedcounsellorpid"] is DBNull) ? 0 : Convert.ToInt32(dataReader["assignedcounsellorpid"]))
								});
							}
						}
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000F9EC File Offset: 0x0000DBEC
		private IList<StudentFilesQueueFileItem> ExtractFileItemsFromReader(IDataReader reader)
		{
			string text = ((reader["controlvalue"] is DBNull) ? string.Empty : Convert.ToString(reader["controlvalue"]));
			bool flag = string.IsNullOrWhiteSpace(text);
			IList<StudentFilesQueueFileItem> list;
			if (flag)
			{
				list = new List<StudentFilesQueueFileItem>();
			}
			else
			{
				List<string[]> list2 = text.DecodeDocumentsList();
				List<StudentFilesQueueFileItem> list3 = new List<StudentFilesQueueFileItem>();
				foreach (string[] array in list2)
				{
					bool flag2 = array == null;
					if (!flag2)
					{
						int num = array.Length;
						bool flag3 = num < 1;
						if (!flag3)
						{
							string text2 = this.SafeGetArrayItemByIndex<string>(num, array, 0);
							StudentFilesStatus studentFilesStatus = new StudentFilesStatus
							{
								Title = text2,
								StatusType = this.GetStatusTypeFromStatusString(text2)
							};
							string text3 = this.SafeGetArrayItemByIndex<string>(num, array, num - 1);
							int num2 = text3.LastIndexOf(':');
							string text4 = ((num2 > 0) ? text3.Substring(num2 + 1) : "");
							int num4;
							int num3 = ((!string.IsNullOrWhiteSpace(text4) && int.TryParse(text4, out num4)) ? num4 : 0);
							bool flag4 = num2 > 0;
							if (flag4)
							{
								text3 = text3.Substring(0, num2).Trim();
							}
							list3.Add(new StudentFilesQueueFileItem
							{
								Status = studentFilesStatus,
								FileName = text3,
								FileId = num3,
								DateAddedStr = this.SafeGetArrayItemByIndex<string>(num, array, num - 2),
								StudentComment = this.SafeGetArrayItemByIndex<string>(num, array, 1),
								StaffComment = this.SafeGetArrayItemByIndex<string>(num, array, 2),
								OriginalColumn = array,
								WasModified = false
							});
						}
					}
				}
				list = list3;
			}
			return list;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000FBD0 File Offset: 0x0000DDD0
		private T SafeGetArrayItemByIndex<T>(int itemsLength, T[] items, int ind)
		{
			return (ind >= 0 && itemsLength > ind) ? items[ind] : default(T);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000FBFC File Offset: 0x0000DDFC
		public static string[] ConvertFileItemToRow(StudentFilesQueueFileItem fileItem, int numItems)
		{
			bool flag = !fileItem.WasModified;
			string[] array;
			if (flag)
			{
				array = fileItem.OriginalColumn;
			}
			else
			{
				string[] array2 = new string[numItems];
				bool flag2 = fileItem.OriginalColumn != null && fileItem.OriginalColumn.Length > array2.Length;
				if (flag2)
				{
					for (int i = 3; i < fileItem.OriginalColumn.Length - 2; i++)
					{
						array2[i] = fileItem.OriginalColumn[i];
					}
				}
				string[] array3 = array2;
				int num = 0;
				StudentFilesStatus status = fileItem.Status;
				array3[num] = ((status != null) ? status.Title : null) ?? "";
				array2[1] = fileItem.StudentComment ?? "";
				array2[2] = fileItem.StaffComment ?? "";
				array2[array2.Length - 1] = ((fileItem.FileId > 0) ? ((fileItem.FileName ?? "unknown") + ":" + fileItem.FileId.ToString()) : "");
				array2[array2.Length - 2] = fileItem.DateAddedStr ?? "";
				array = array2;
			}
			return array;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000FD10 File Offset: 0x0000DF10
		public async Task<IList<StudentFilesQueueFileItem>> UpdateStudentFilesQueueStudentItemAsync(int cid, int pid, IList<StudentFilesQueueFileItem> allUpdatedFileItemsForStudent)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			object obj2 = await db.ExecuteScalarAsync("SELECT COUNT(ll.lookuptext) AS ct FROM dynamiccontrols dc LEFT JOIN lookuplists ll ON ll.lookupgroupid=dc.setting1 WHERE dc.controlid=@cid", new DbParameter[] { db.GetParameter("@cid", DbType.Int32, cid) });
			object obj = obj2;
			obj2 = null;
			int numItems = ((obj == null || !(obj is int)) ? 5 : (Convert.ToInt32(obj) + 2));
			string text;
			if (allUpdatedFileItemsForStudent == null)
			{
				text = null;
			}
			else
			{
				text = allUpdatedFileItemsForStudent.EncodeDocumentsList<StudentFilesQueueFileItem>((StudentFilesQueueFileItem g, int h) => StudentFilesQueueDAO.ConvertFileItemToRow(g, h), numItems);
			}
			string val = text;
			string valForDebugging = val.Replace('\0'.ToString(), " | ").Replace('\t'.ToString(), "\r\n");
			if (string.IsNullOrWhiteSpace(val))
			{
				DbParameter[] deleteParameters = new DbParameter[]
				{
					db.GetParameter("@cid", DbType.Int32, cid),
					db.GetParameter("@pid", DbType.Int32, pid)
				};
				await db.ExecuteNonQueryAsync("DELETE FROM otherinfops WHERE controlid=@cid AND personid=@pid", deleteParameters);
				deleteParameters = null;
			}
			else
			{
				DbParameter[] parameters = new DbParameter[]
				{
					db.GetParameter("@cid", DbType.Int32, cid),
					db.GetParameter("@pid", DbType.Int32, pid),
					db.GetParameter("@val", DbType.Binary, Encoding.UTF8.GetBytes(val))
				};
				await db.ExecuteNonQueryAsync("IF NOT EXISTS(SELECT dataid FROM otherinfops WHERE personid=@pid AND controlid=@cid)\r\nBEGIN\r\nINSERT INTO otherinfops (screennum,personid,controlid,controlvalue) VALUES (0,@pid,@cid,@val)\r\nEND\r\nELSE\r\nBEGIN\r\nUPDATE otherinfops SET controlvalue=@val WHERE personid=@pid AND controlid=@cid\r\nEND", parameters);
				parameters = null;
			}
			return await this.LoadStudentFilesQueueFileItemsByStudentAsync(cid, pid);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000FD6C File Offset: 0x0000DF6C
		public IList<StudentFilesQueueFileItem> UpdateStudentFilesQueueStudentItem(int cid, int pid, IList<StudentFilesQueueFileItem> allUpdatedFileItemsForStudent)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			object obj = databaseLayer.ExecuteScalar("SELECT COUNT(ll.lookuptext) AS ct FROM dynamiccontrols dc LEFT JOIN lookuplists ll ON ll.lookupgroupid=dc.setting1 WHERE dc.controlid=@cid", new DbParameter[] { databaseLayer.GetParameter("@cid", DbType.Int32, cid) });
			int num = ((obj == null || !(obj is int)) ? 5 : (Convert.ToInt32(obj) + 2));
			string text;
			if (allUpdatedFileItemsForStudent == null)
			{
				text = null;
			}
			else
			{
				text = allUpdatedFileItemsForStudent.EncodeDocumentsList<StudentFilesQueueFileItem>((StudentFilesQueueFileItem g, int h) => StudentFilesQueueDAO.ConvertFileItemToRow(g, h), num);
			}
			string text2 = text;
			string text3 = text2.Replace('\0'.ToString(), " | ").Replace('\t'.ToString(), "\r\n");
			bool flag = string.IsNullOrWhiteSpace(text2);
			if (flag)
			{
				DbParameter[] array = new DbParameter[]
				{
					databaseLayer.GetParameter("@cid", DbType.Int32, cid),
					databaseLayer.GetParameter("@pid", DbType.Int32, pid)
				};
				databaseLayer.ExecuteNonQuery("DELETE FROM otherinfops WHERE controlid=@cid AND personid=@pid", array);
			}
			else
			{
				DbParameter[] array2 = new DbParameter[]
				{
					databaseLayer.GetParameter("@cid", DbType.Int32, cid),
					databaseLayer.GetParameter("@pid", DbType.Int32, pid),
					databaseLayer.GetParameter("@val", DbType.Binary, Encoding.UTF8.GetBytes(text2))
				};
				databaseLayer.ExecuteNonQuery("IF NOT EXISTS(SELECT dataid FROM otherinfops WHERE personid=@pid AND controlid=@cid)\r\nBEGIN\r\nINSERT INTO otherinfops (screennum,personid,controlid,controlvalue) VALUES (0,@pid,@cid,@val)\r\nEND\r\nELSE\r\nBEGIN\r\nUPDATE otherinfops SET controlvalue=@val WHERE personid=@pid AND controlid=@cid\r\nEND", array2);
			}
			return this.LoadStudentFilesQueueFileItemsByStudent(cid, pid);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000FEEC File Offset: 0x0000E0EC
		public async Task<IList<StudentFilesQueueFileItem>> LoadStudentFilesQueueFileItemsByStudentAsync(int cid, int pid)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@cid", DbType.Int32, cid),
				db.GetParameter("@pid", DbType.Int32, pid)
			};
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT  TOP 1 o.personid,o.dataid,CAST(o.controlvalue AS varchar(max)) AS controlvalue,\r\n        p.firstname,p.middlename,p.lastname,p.student_no,c.email,c.assignedcounsellorfirst,c.assignedcounsellorlast,c.assignedcounsellorpid\r\nFROM    OtherInfoPS o LEFT JOIN people p ON p.personid=o.personid\r\n        LEFT JOIN common c ON c.personid=o.personid\r\nWHERE   o.ControlID=@cid AND o.personid=@pid\r\nORDER BY o.personid,o.dataid DESC", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<StudentFilesQueueFileItem> list;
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
					list = null;
				}
				else
				{
					list = this.ExtractFileItemsFromReader(reader);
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

		// Token: 0x060001BB RID: 443 RVA: 0x0000FF40 File Offset: 0x0000E140
		public IList<StudentFilesQueueFileItem> LoadStudentFilesQueueFileItemsByStudent(int cid, int pid)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetParameter("@cid", DbType.Int32, cid),
				databaseLayer.GetParameter("@pid", DbType.Int32, pid)
			};
			IList<StudentFilesQueueFileItem> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT  TOP 1 o.personid,o.dataid,CAST(o.controlvalue AS varchar(max)) AS controlvalue,\r\n        p.firstname,p.middlename,p.lastname,p.student_no,c.email,c.assignedcounsellorfirst,c.assignedcounsellorlast,c.assignedcounsellorpid\r\nFROM    OtherInfoPS o LEFT JOIN people p ON p.personid=o.personid\r\n        LEFT JOIN common c ON c.personid=o.personid\r\nWHERE   o.ControlID=@cid AND o.personid=@pid\r\nORDER BY o.personid,o.dataid DESC", array))
			{
				bool flag = dataReader == null || !dataReader.Read();
				if (flag)
				{
					list = null;
				}
				else
				{
					list = this.ExtractFileItemsFromReader(dataReader);
				}
			}
			return list;
		}
	}
}
