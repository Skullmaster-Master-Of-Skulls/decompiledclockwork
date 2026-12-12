using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.Adapters;
using TechnoPro.Common.DAO.People;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Adapters;
using TechnoPro.Common.Public.Entities.People;

namespace TechnoPro.Common.DAO.Impl.People
{
	// Token: 0x02000076 RID: 118
	public class StudentCommonInfoDAO : IStudentCommonInfoDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x00017DAD File Offset: 0x00015FAD
		public StudentCommonInfoDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext2 = this.OpContext;
			this.DatabaseManager = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext2 != null) ? opContext2.TenantId : null);
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x00017DDD File Offset: 0x00015FDD
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x00017DE5 File Offset: 0x00015FE5
		public OperationContext OpContext { get; set; }

		// Token: 0x060002D9 RID: 729 RVA: 0x00017DF0 File Offset: 0x00015FF0
		public StudentCommonInfo GetCommonInfoFromRecord(IDataReader record, IBatchDecryptor decryptor = null)
		{
			return this.GetCommonInfoFromRecord(record, "", decryptor);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00017E10 File Offset: 0x00016010
		public StudentCommonInfo GetCommonInfoFromRecord(IDataReader record, string prefix, IBatchDecryptor batchDecryptor = null)
		{
			bool flag = record == null;
			StudentCommonInfo studentCommonInfo;
			if (flag)
			{
				studentCommonInfo = null;
			}
			else
			{
				IBatchDecryptor batchDecryptor2 = batchDecryptor;
				if (batchDecryptor == null)
				{
					eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
					OperationContext opContext = this.OpContext;
					batchDecryptor2 = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null).Encryption.GetBatchDecryptor();
				}
				IBatchDecryptor batchDecryptor3 = batchDecryptor2;
				bool flag2 = prefix == "";
				if (flag2)
				{
					prefix = null;
				}
				string text = (prefix ?? "") + "email";
				string text2 = (prefix ?? "") + "emailisnotencrypted";
				string text3 = (prefix ?? "") + "advisorpersonid";
				string text4 = (prefix ?? "") + "advisorfirstname";
				string text5 = (prefix ?? "") + "advisorlastname";
				string text6 = (prefix ?? "") + "gender";
				string text7 = (prefix ?? "") + "personid";
				byte[] array = ((record[text] == DBNull.Value) ? new byte[0] : ((byte[])record[text]));
				bool flag3 = array.Length < 1;
				string text8;
				if (flag3)
				{
					text8 = "";
				}
				else
				{
					text8 = ((record[text2] != DBNull.Value && Convert.ToBoolean(record[text2])) ? Convert.ToString(array) : batchDecryptor3.Decrypt(array));
				}
				int num = ((record[text3] != DBNull.Value) ? ((int)record[text3]) : 0);
				bool flag4 = num > 0;
				PersonBase personBase;
				if (flag4)
				{
					personBase = new PersonBase
					{
						PersonId = num,
						FirstName = record.DecryptString(batchDecryptor3, text4),
						LastName = record.DecryptString(batchDecryptor3, text5),
						Student_no = "",
						MiddleName = ""
					};
				}
				else
				{
					personBase = null;
				}
				object obj = record[text6];
				bool flag5 = obj != DBNull.Value;
				eGender eGender;
				if (flag5)
				{
					string text9 = record[text6].ToString();
					bool flag6 = text9.IndexOf("f", StringComparison.OrdinalIgnoreCase) >= 0;
					if (flag6)
					{
						eGender = eGender.Female;
					}
					else
					{
						bool flag7 = text9.IndexOf("m", StringComparison.OrdinalIgnoreCase) >= 0;
						if (flag7)
						{
							eGender = eGender.Male;
						}
						else
						{
							eGender = eGender.Unknown;
						}
					}
				}
				else
				{
					eGender = eGender.Unknown;
				}
				string text10 = (prefix ?? "") + "advisoremail";
				string text11 = (prefix ?? "") + "advisortitle";
				string text12 = (prefix ?? "") + "advisorphone";
				string text13 = (prefix ?? "") + "phone";
				string text14 = (prefix ?? "") + "dateofbirth";
				studentCommonInfo = new StudentCommonInfo
				{
					PersonId = ((record[text7] == DBNull.Value) ? 0 : ((int)record[text7])),
					Email = text8,
					AssignedCounsellor = personBase,
					AssignedCounsellorEmail = record.DecryptString(batchDecryptor3, text10),
					AssignedCounsellorTitle = record.DecryptString(batchDecryptor3, text11),
					AssignedCounsellorPhone = record.DecryptString(batchDecryptor3, text12),
					Phone = record.DecryptString(batchDecryptor3, text13),
					DateOfBirth = ((record[text14] == DBNull.Value) ? null : new DateTime?((DateTime)record[text14])),
					Gender = eGender
				};
			}
			return studentCommonInfo;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00018190 File Offset: 0x00016390
		public StudentWithCommonInfo LoadStudentWithCommonInfo(int PersonId)
		{
			DbParameter[] array = new DbParameter[] { this.DatabaseManager.GetParameter("@pid", DbType.Int32, PersonId) };
			using (IDataReader dataReader = this.DatabaseManager.ExecuteQueryReader("SELECT    p.firstname,p.middlename,p.lastname,p.student_no,p.isactive,\r\n            p.personid,c.email,c.oktoemail,c.emailisnotencrypted,\r\n            c.assignedcounsellorpid AS advisorpersonid,c.assignedcounsellorfirst AS advisorfirstname,\r\n            c.assignedcounsellorlast AS advisorlastname,'' AS advisorstudent_no,\r\n            c.advisortitle,c.advisoremail,c.advisorphone,c.phone,c.dateofbirth,c.gender\r\nFROM        people p LEFT JOIN common c ON c.personid=p.personid\r\nWHERE       p.personid=@pid AND p.isactive=1 AND NOT p.personid IS NULL", array))
			{
				bool flag = dataReader != null && dataReader.Read();
				if (flag)
				{
					StudentCommonInfo commonInfoFromRecord = this.GetCommonInfoFromRecord(dataReader, null);
					PersonBase personFromReader = PeopleDAO.GetPersonFromReader("", dataReader, this.OpContext, null);
					return new StudentWithCommonInfo
					{
						Student = personFromReader,
						CommonInfo = commonInfoFromRecord
					};
				}
			}
			return null;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00018240 File Offset: 0x00016440
		public IList<StudentWithCommonInfo> LoadStudentsWithCommonInfo(IList<int> PersonIds)
		{
			DbParameter[] array = new DbParameter[1];
			array[0] = this.DatabaseManager.GetParameter("@pids", DbType.String, string.Join(",", PersonIds.Select<int, string>((int g) => g.ToString()).ToArray<string>()));
			DbParameter[] array2 = array;
			List<StudentWithCommonInfo> list = new List<StudentWithCommonInfo>();
			using (IDataReader dataReader = this.DatabaseManager.ExecuteQueryReader("SELECT    p.firstname,p.middlename,p.lastname,p.student_no,p.isactive,\r\n            p.personid,c.email,c.oktoemail,c.emailisnotencrypted,\r\n            c.assignedcounsellorpid AS advisorpersonid,c.assignedcounsellorfirst AS advisorfirstname,\r\n            c.assignedcounsellorlast AS advisorlastname,'' AS advisorstudent_no,\r\n            c.advisortitle,c.advisoremail,c.advisorphone,c.phone,c.dateofbirth,c.gender\r\nFROM        people p LEFT JOIN common c ON c.personid=p.personid\r\nWHERE       p.isactive=1 AND NOT p.personid IS NULL AND p.personid IN (SELECT orderid AS personid FROM splitorderids(@pids,','))\r\nORDER BY p.personid", array2))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					return null;
				}
				while (dataReader.Read())
				{
					StudentCommonInfo commonInfoFromRecord = this.GetCommonInfoFromRecord(dataReader, null);
					PersonBase personFromReader = PeopleDAO.GetPersonFromReader("", dataReader, this.OpContext, null);
					bool flag2 = personFromReader != null;
					if (flag2)
					{
						list.Add(new StudentWithCommonInfo
						{
							Student = personFromReader,
							CommonInfo = commonInfoFromRecord
						});
					}
				}
			}
			return list;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00018340 File Offset: 0x00016540
		public async Task<IList<StudentWithCommonInfo>> LoadStudentsWithCommonInfoAsync(IList<int> PersonIds)
		{
			DbParameter[] array = new DbParameter[1];
			array[0] = this.DatabaseManager.GetParameter("@pids", DbType.String, string.Join(",", PersonIds.Select<int, string>((int g) => g.ToString()).ToArray<string>()));
			DbParameter[] parameters = array;
			List<StudentWithCommonInfo> items = new List<StudentWithCommonInfo>();
			DbDataReader dbDataReader = await this.DatabaseManager.ExecuteQueryReaderAsync("SELECT    p.firstname,p.middlename,p.lastname,p.student_no,p.isactive,\r\n            p.personid,c.email,c.oktoemail,c.emailisnotencrypted,\r\n            c.assignedcounsellorpid AS advisorpersonid,c.assignedcounsellorfirst AS advisorfirstname,\r\n            c.assignedcounsellorlast AS advisorlastname,'' AS advisorstudent_no,\r\n            c.advisortitle,c.advisoremail,c.advisorphone,c.phone,c.dateofbirth,c.gender\r\nFROM        people p LEFT JOIN common c ON c.personid=p.personid\r\nWHERE       p.isactive=1 AND NOT p.personid IS NULL AND p.personid IN (SELECT orderid AS personid FROM splitorderids(@pids,','))\r\nORDER BY p.personid", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			try
			{
				if (reader == null)
				{
					return null;
				}
				while (await reader.ReadAsync())
				{
					StudentCommonInfo commonInfo = this.GetCommonInfoFromRecord(reader, null);
					PersonBase student = PeopleDAO.GetPersonFromReader("", reader, this.OpContext, null);
					if (student != null)
					{
						items.Add(new StudentWithCommonInfo
						{
							Student = student,
							CommonInfo = commonInfo
						});
					}
					commonInfo = null;
					student = null;
				}
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			reader = null;
			return items;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0001838C File Offset: 0x0001658C
		public StudentCommonInfo LoadStudentCommonInfo(int PersonId)
		{
			DbParameter[] array = new DbParameter[] { this.DatabaseManager.GetParameter("@pid", DbType.Int32, PersonId) };
			using (IDataReader dataReader = this.DatabaseManager.ExecuteQueryReader("SELECT    c.personid,c.email,c.oktoemail,c.emailisnotencrypted,\r\n            c.assignedcounsellorpid AS advisorpersonid,c.assignedcounsellorfirst AS advisorfirstname,\r\n            c.assignedcounsellorlast AS advisorlastname,'' AS advisorstudent_no,\r\n            c.advisortitle,c.advisoremail,c.advisorphone,c.phone,c.dateofbirth,c.gender\r\nFROM        common c\r\nWHERE       c.personid=@pid", array))
			{
				bool flag = dataReader != null && dataReader.Read();
				if (flag)
				{
					return this.GetCommonInfoFromRecord(dataReader, null);
				}
			}
			return null;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00018410 File Offset: 0x00016610
		public IList<StudentWithCommonInfo> LoadMyStudents(int CounsellorPersonId, DateTime StartDate, DateTime EndDate, bool ShowStudentsIHaveAppsWith, bool ShowStudentsIAmAdvisorFor, bool IncludeCancelledAppointments = false, bool IncludeNoShowAppointments = true, int OverrideAssignedAdvisorControlId = 0)
		{
			DbParameter[] array = new DbParameter[]
			{
				this.DatabaseManager.GetParameter("@pid", DbType.Int32, CounsellorPersonId),
				this.DatabaseManager.GetParameter("@sd", DbType.DateTime, StartDate),
				this.DatabaseManager.GetParameter("@ed", DbType.DateTime, EndDate),
				this.DatabaseManager.GetParameter("@showappswith", DbType.Boolean, ShowStudentsIHaveAppsWith),
				this.DatabaseManager.GetParameter("@showadvisorfor", DbType.Boolean, ShowStudentsIAmAdvisorFor),
				this.DatabaseManager.GetParameter("@includecancelled", DbType.Boolean, IncludeCancelledAppointments),
				this.DatabaseManager.GetParameter("@includenoshow", DbType.Boolean, IncludeNoShowAppointments)
			};
			using (IDataReader dataReader = this.DatabaseManager.ExecuteQueryReader("EXEC sp_Students_MyStudents @pid,@sd,@ed,@showappswith,@showadvisorfor,@includecancelled,@includenoshow", array))
			{
				bool flag = dataReader != null;
				if (flag)
				{
					List<StudentWithCommonInfo> list = new List<StudentWithCommonInfo>();
					while (dataReader.Read())
					{
						StudentCommonInfo commonInfoFromRecord = this.GetCommonInfoFromRecord(dataReader, null);
						PersonBase personFromReader = PeopleDAO.GetPersonFromReader("", dataReader, this.OpContext, null);
						list.Add(new StudentWithCommonInfo
						{
							Student = personFromReader,
							CommonInfo = commonInfoFromRecord
						});
					}
					list.Sort((StudentWithCommonInfo g, StudentWithCommonInfo h) => g.Student.GetStudentName().CompareTo(h.Student.GetStudentName()));
					return list;
				}
			}
			return null;
		}

		// Token: 0x0400012D RID: 301
		private DatabaseLayer DatabaseManager;
	}
}
