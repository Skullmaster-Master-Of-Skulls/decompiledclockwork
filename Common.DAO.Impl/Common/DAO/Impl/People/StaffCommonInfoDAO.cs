using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.Adapters;
using TechnoPro.Common.DAO.People;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.People;

namespace TechnoPro.Common.DAO.Impl.People
{
	// Token: 0x02000074 RID: 116
	public class StaffCommonInfoDAO : IStaffCommonInfoDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x060002C7 RID: 711 RVA: 0x00017795 File Offset: 0x00015995
		public StaffCommonInfoDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext2 = this.OpContext;
			this.DatabaseManager = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext2 != null) ? opContext2.TenantId : null);
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x000177C5 File Offset: 0x000159C5
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x000177CD File Offset: 0x000159CD
		public OperationContext OpContext { get; set; }

		// Token: 0x060002CA RID: 714 RVA: 0x000177D8 File Offset: 0x000159D8
		private static StaffCommonInfo GetStaffCommonInfoFromRecord(IDataReader record, OperationContext opContext, IBatchDecryptor batchDecryptor = null, string colPrefix = null)
		{
			string text = (colPrefix ?? "") + "email";
			string text2 = (colPrefix ?? "") + "phone";
			string text3 = (colPrefix ?? "") + "title";
			string text4 = (colPrefix ?? "") + "signaturedataid";
			string text5 = (colPrefix ?? "") + "personid";
			return new StaffCommonInfo
			{
				Email = (record.ContainsColumn(text) ? StaffCommonInfoDAO.GetStringFromRecord(record, "email", "emailIsEncrypted", opContext, batchDecryptor, colPrefix) : ""),
				Phone = (record.ContainsColumn(text2) ? StaffCommonInfoDAO.GetStringFromRecord(record, "phone", "phoneIsEncrypted", opContext, batchDecryptor, colPrefix) : ""),
				Title = (record.ContainsColumn(text3) ? StaffCommonInfoDAO.GetStringFromRecord(record, "title", "titleIsEncrypted", opContext, batchDecryptor, colPrefix) : ""),
				SignatureDataId = (record.ContainsColumn(text4) ? ((record[text4] is DBNull) ? 0 : ((int)record[text4])) : 0),
				PersonId = (record.ContainsColumn(text5) ? ((record[text5] is DBNull) ? 0 : ((int)record[text5])) : 0)
			};
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00017948 File Offset: 0x00015B48
		private static string GetStringFromRecord(IDataRecord record, string colName, string nameIsEncrypted, OperationContext opContext, IBatchDecryptor batchDecryptor = null, string colPrefix = null)
		{
			string text = (colPrefix ?? "") + colName;
			string text2 = (colPrefix ?? "") + nameIsEncrypted;
			bool flag = record[text] is DBNull;
			string text3;
			if (flag)
			{
				text3 = "";
			}
			else
			{
				byte[] array = (byte[])record[text];
				bool flag2 = array.Length < 1;
				if (flag2)
				{
					text3 = "";
				}
				else
				{
					bool flag3 = record[text2] != DBNull.Value && (bool)record[text2];
					bool flag4 = !flag3;
					if (flag4)
					{
						text3 = Encoding.ASCII.GetString(array);
					}
					else
					{
						text3 = ((batchDecryptor == null) ? DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null).Encryption.Decrypt(array) : batchDecryptor.Decrypt(array));
					}
				}
			}
			return text3;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00017A28 File Offset: 0x00015C28
		public StaffWithCommonInfo LoadStaffWithCommonInfoById(int PersonId)
		{
			return this.LoadStaffWithCommonInfoById<StaffWithCommonInfo>(PersonId);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00017A44 File Offset: 0x00015C44
		public T LoadStaffWithCommonInfoById<T>(int PersonId) where T : StaffWithCommonInfo
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetParameter("@pid", DbType.Int32, PersonId),
				databaseLayer.GetParameter("@staffgrouponly", DbType.Boolean, false)
			};
			T t;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("EXEC CommonStaff @pid,@staffgrouponly", array))
			{
				bool flag = dataReader == null || !dataReader.Read();
				if (flag)
				{
					t = default(T);
				}
				else
				{
					t = StaffCommonInfoDAO.GetStaffWithCommonInfoFromRecord<T>(dataReader, this.OpContext, null, null);
				}
			}
			return t;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00017AFC File Offset: 0x00015CFC
		public static T GetStaffWithCommonInfoFromRecord<T>(IDataReader record, OperationContext opContext, IBatchDecryptor batchDecryptor = null, string colPrefix = null) where T : StaffWithCommonInfo
		{
			T t = Activator.CreateInstance<T>();
			t.Staff = PeopleDAO.GetPersonFromReader(colPrefix ?? "", record, opContext, batchDecryptor);
			t.StaffCommonInfo = StaffCommonInfoDAO.GetStaffCommonInfoFromRecord(record, opContext, batchDecryptor, colPrefix);
			return t;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00017B48 File Offset: 0x00015D48
		public IList<T> LoadStaffWithCommonInfoByGroupTitle<T>(params string[] GroupTitles) where T : StaffWithCommonInfo
		{
			bool flag = GroupTitles.Length > 1;
			string text;
			if (flag)
			{
				string[] array = new string[GroupTitles.Length - 1];
				for (int i = 1; i <= array.Length; i++)
				{
					array[i - 1] = GroupTitles[i];
				}
				text = string.Join(",", array);
			}
			else
			{
				text = "";
			}
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array2 = new DbParameter[]
			{
				databaseLayer.GetParameter("@grouptitle", DbType.String, GroupTitles[0]),
				databaseLayer.GetParameter("@altgrouptitle", DbType.String, text)
			};
			IList<T> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("EXEC CommonStaffByGroup @grouptitle,@altgrouptitle", array2))
			{
				bool flag2 = dataReader == null;
				if (flag2)
				{
					list = null;
				}
				else
				{
					IBatchDecryptor batchDecryptor = databaseLayer.Encryption.GetBatchDecryptor();
					List<T> list2 = new List<T>();
					while (dataReader.Read())
					{
						T staffWithCommonInfoFromRecord = StaffCommonInfoDAO.GetStaffWithCommonInfoFromRecord<T>(dataReader, this.OpContext, batchDecryptor, null);
						bool flag3 = staffWithCommonInfoFromRecord != null;
						if (flag3)
						{
							list2.Add(staffWithCommonInfoFromRecord);
						}
					}
					list2.Sort((T g1, T g2) => this.GetSortString(g1).CompareTo(this.GetSortString(g2)));
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00017C98 File Offset: 0x00015E98
		private string GetSortString(StaffWithCommonInfo swci)
		{
			bool flag = swci == null || swci.Staff == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				text = (swci.Staff.LastName ?? "") + ", " + swci.Staff.FirstName;
			}
			return text;
		}

		// Token: 0x04000129 RID: 297
		private DatabaseLayer DatabaseManager;
	}
}
