using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Communications;
using TechnoPro.Common.DAO.Impl.People;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Communications;

namespace TechnoPro.Common.DAO.Impl.Communications
{
	// Token: 0x0200010B RID: 267
	public class CommunicationsSentDAO : ICommunicationsSentDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x060007A8 RID: 1960 RVA: 0x0004E43E File Offset: 0x0004C63E
		public CommunicationsSentDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x0004E450 File Offset: 0x0004C650
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x0004E458 File Offset: 0x0004C658
		public OperationContext OpContext { get; set; }

		// Token: 0x060007AB RID: 1963 RVA: 0x0004E464 File Offset: 0x0004C664
		private Communication GetCommunicationFromRecord(IDataReader record, IBatchDecryptor batchDecryptor)
		{
			bool flag = record == null || record["CommunicationId"] is DBNull;
			Communication communication;
			if (flag)
			{
				communication = null;
			}
			else
			{
				int num = ((record["SendAttemptedMethods"] is DBNull) ? 0 : ((int)record["SendAttemptedMethods"]));
				communication = new Communication
				{
					CommunicationId = (int)record["CommunicationId"],
					PersonId = ((record["PersonId"] is DBNull) ? 0 : ((int)record["PersonId"])),
					DateSendAttempted = (DateTime)record["DateSendAttempted"],
					SentSuccessfully = (!(record["SentSuccessfully"] is DBNull) && (bool)record["SentSuccessfully"]),
					ErrorMessage = ((record["ErrorMessage"] is DBNull) ? null : batchDecryptor.Decrypt((byte[])record["ErrorMessage"])),
					WhoSent = PeopleDAO.GetPersonFromReader("WhoSent", record, this.OpContext, batchDecryptor),
					SendAttemptedMethods = (eCommunicationSendMethod)((num > 0 && Enum.IsDefined(typeof(eCommunicationSendMethod), num)) ? num : 0),
					Subject = ((record["Subject"] is DBNull) ? "" : batchDecryptor.Decrypt((byte[])record["Subject"])),
					Body = ((record["Body"] is DBNull) ? "" : batchDecryptor.Decrypt((byte[])record["Body"]))
				};
			}
			return communication;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0004E62C File Offset: 0x0004C82C
		public async Task<IList<Communication>> LoadCommunicationsForUserAsync(int personId)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@pid", DbType.Int32, personId) };
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT\tc.CommunicationId,c.PersonId,c.DateSendAttempted,c.SentSuccessfully,c.ErrorMessage,c.WhoSentPersonId,c.SendAttemptedMethods,c.[Subject],c.Body,\r\n        p.lastName AS WhoSentLastName,p.firstName AS WhoSentFirstName,p.middleName AS WhoSentMiddleName,p.student_no AS WhoSentStudent_no\r\nFROM    Communications c LEFT JOIN People p ON p.PersonId=c.WhoSentPersonId\r\nWHERE   c.PersonId= @pid\r\nORDER BY c.DateSendAttempted", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<Communication> list;
			try
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<Communication> items = new List<Communication>();
					IBatchDecryptor batchDecryptor = db.Encryption.GetBatchDecryptor();
					while (await reader.ReadAsync())
					{
						Communication communication = this.GetCommunicationFromRecord(reader, batchDecryptor);
						if (communication != null)
						{
							items.Add(communication);
						}
						communication = null;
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

		// Token: 0x060007AD RID: 1965 RVA: 0x0004E678 File Offset: 0x0004C878
		public IList<Communication> LoadCommunicationsForUser(int personId)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@pid", DbType.Int32, personId) };
			IList<Communication> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT\tc.CommunicationId,c.PersonId,c.DateSendAttempted,c.SentSuccessfully,c.ErrorMessage,c.WhoSentPersonId,c.SendAttemptedMethods,c.[Subject],c.Body,\r\n        p.lastName AS WhoSentLastName,p.firstName AS WhoSentFirstName,p.middleName AS WhoSentMiddleName,p.student_no AS WhoSentStudent_no\r\nFROM    Communications c LEFT JOIN People p ON p.PersonId=c.WhoSentPersonId\r\nWHERE   c.PersonId= @pid\r\nORDER BY c.DateSendAttempted", array))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<Communication> list2 = new List<Communication>();
					while (dataReader.Read())
					{
						Communication communicationFromRecord = this.GetCommunicationFromRecord(dataReader, databaseLayer.Encryption.GetBatchDecryptor());
						bool flag2 = communicationFromRecord != null;
						if (flag2)
						{
							list2.Add(communicationFromRecord);
						}
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0004E734 File Offset: 0x0004C934
		public int AddCommicationSendAttempt(CommunicationBase sendAttempt)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			IEncryption encryption = databaseLayer.Encryption;
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetOutputParameter("@id", DbType.Int32, 0),
				databaseLayer.GetParameter("@pid", DbType.Int32, sendAttempt.PersonId),
				databaseLayer.GetParameter("@sentsuccessfully", DbType.Boolean, sendAttempt.SentSuccessfully),
				databaseLayer.GetParameter("@errormessage", DbType.Binary, string.IsNullOrEmpty(sendAttempt.ErrorMessage) ? DBNull.Value : encryption.Encrypt(sendAttempt.ErrorMessage)),
				databaseLayer.GetParameter("@whosentpersonid", DbType.Int32, (sendAttempt.WhoSentPersonId > 0) ? sendAttempt.WhoSentPersonId : DBNull.Value),
				databaseLayer.GetParameter("@methods", DbType.Int32, (int)sendAttempt.SendAttemptedMethods),
				databaseLayer.GetParameter("@subject", DbType.Binary, string.IsNullOrEmpty(sendAttempt.Subject) ? DBNull.Value : encryption.Encrypt(sendAttempt.Subject)),
				databaseLayer.GetParameter("@body", DbType.Binary, string.IsNullOrEmpty(sendAttempt.Body) ? DBNull.Value : encryption.Encrypt(sendAttempt.Body))
			};
			databaseLayer.ExecuteNonQuery("INSERT INTO Communications (PersonId,DateSendAttempted,SentSuccessfully,ErrorMessage,WhoSentPersonId,SendAttemptedMethods,Subject,Body)\r\nVALUES (@pid,getdate(),@sentsuccessfully,@errormessage,@whosentpersonid,@methods,@subject,@body)\r\n\r\nSET @id=(SELECT CAST(SCOPE_IDENTITY() AS int) AS id)", array);
			object value = array[0].Value;
			return (value as int?).GetValueOrDefault();
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0004E8AC File Offset: 0x0004CAAC
		public async Task<int> AddCommicationSendAttemptAsync(CommunicationBase sendAttempt)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			IEncryption encryption = db.Encryption;
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetOutputParameter("@id", DbType.Int32, 0),
				db.GetParameter("@pid", DbType.Int32, sendAttempt.PersonId),
				db.GetParameter("@sentsuccessfully", DbType.Boolean, sendAttempt.SentSuccessfully),
				db.GetParameter("@errormessage", DbType.Binary, string.IsNullOrEmpty(sendAttempt.ErrorMessage) ? DBNull.Value : encryption.Encrypt(sendAttempt.ErrorMessage)),
				db.GetParameter("@whosentpersonid", DbType.Int32, (sendAttempt.WhoSentPersonId > 0) ? sendAttempt.WhoSentPersonId : DBNull.Value),
				db.GetParameter("@methods", DbType.Int32, (int)sendAttempt.SendAttemptedMethods),
				db.GetParameter("@subject", DbType.Binary, string.IsNullOrEmpty(sendAttempt.Subject) ? DBNull.Value : encryption.Encrypt(sendAttempt.Subject)),
				db.GetParameter("@body", DbType.Binary, string.IsNullOrEmpty(sendAttempt.Body) ? DBNull.Value : encryption.Encrypt(sendAttempt.Body))
			};
			await db.ExecuteNonQueryAsync("INSERT INTO Communications (PersonId,DateSendAttempted,SentSuccessfully,ErrorMessage,WhoSentPersonId,SendAttemptedMethods,Subject,Body)\r\nVALUES (@pid,getdate(),@sentsuccessfully,@errormessage,@whosentpersonid,@methods,@subject,@body)\r\n\r\nSET @id=(SELECT CAST(SCOPE_IDENTITY() AS int) AS id)", parameters);
			object obj = parameters[0].Value;
			return (obj as int?).GetValueOrDefault();
		}
	}
}
