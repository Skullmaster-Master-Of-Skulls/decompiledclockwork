using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Databases;
using TechnoPro.Common.DAO.TempFiles;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Files;
using TechnoPro.Common.Public.Entities.Files.FileUpload;

namespace TechnoPro.Common.DAO.Impl.TempFiles
{
	// Token: 0x02000039 RID: 57
	public class TempFileDAO : ITempFileDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000168 RID: 360 RVA: 0x0000B98D File Offset: 0x00009B8D
		public TempFileDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000B99F File Offset: 0x00009B9F
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000B9A7 File Offset: 0x00009BA7
		public OperationContext OpContext { get; set; }

		// Token: 0x0600016B RID: 363 RVA: 0x0000B9B0 File Offset: 0x00009BB0
		private static DatabaseLayer GetFilesDatabaseLayerOrClockWorkIfNoFiles(OperationContext opContext)
		{
			bool flag;
			return TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(out flag, opContext);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000B9CC File Offset: 0x00009BCC
		private static DatabaseLayer GetFilesDatabaseLayerOrClockWorkIfNoFiles(out bool hasFilesDb, OperationContext opContext)
		{
			DatabaseLayer databaseLayer;
			try
			{
				databaseLayer = DatabaseLayerFactory.ClockWorkFiles;
			}
			catch
			{
				databaseLayer = null;
			}
			hasFilesDb = databaseLayer != null;
			return hasFilesDb ? databaseLayer : DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000BA20 File Offset: 0x00009C20
		public void DeleteOldTempFiles(DateTime minDateToKeep)
		{
			DatabaseLayer filesDatabaseLayerOrClockWorkIfNoFiles = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(this.OpContext);
			DbParameter[] array = new DbParameter[] { filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@mindate", DbType.DateTime, minDateToKeep) };
			filesDatabaseLayerOrClockWorkIfNoFiles.ExecuteNonQuery("DELETE FROM TempFiles WHERE dateentered<@mindate", array);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000BA64 File Offset: 0x00009C64
		public int AddNewTempFile(TempFileContext context, BinaryFile fileToUpload)
		{
			DatabaseLayer filesDatabaseLayerOrClockWorkIfNoFiles = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(this.OpContext);
			DbParameter[] array = new DbParameter[]
			{
				filesDatabaseLayerOrClockWorkIfNoFiles.GetOutputParameter("@tempfileid", DbType.Int32, 0),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@usagecode", DbType.String, context.Usage.GetAttribute<TempFileUsageAttribute>().UsageCode),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@groupname", DbType.String, context.GroupId ?? ""),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@filename", DbType.String, fileToUpload.FileName),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@filebytes", DbType.Binary, fileToUpload.ByteArray)
			};
			filesDatabaseLayerOrClockWorkIfNoFiles.ExecuteNonQuery("INSERT INTO TempFiles (UsageCode,GroupName,Filename,FileBytes) VALUES (@usagecode,@groupname,@filename,@filebytes); SET @tempfileid = CAST(SCOPE_IDENTITY() as int)", array);
			return (array[0].Value == null || array[0].Value is DBNull) ? 0 : ((int)array[0].Value);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000BB40 File Offset: 0x00009D40
		public async Task<int> AddNewTempFileAsync(TempFileContext context, BinaryFile fileToUpload)
		{
			DatabaseLayer dm = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(this.OpContext);
			DbParameter[] parameters = new DbParameter[]
			{
				dm.GetOutputParameter("@tempfileid", DbType.Int32, 0),
				dm.GetParameter("@usagecode", DbType.String, context.Usage.GetAttribute<TempFileUsageAttribute>().UsageCode),
				dm.GetParameter("@groupname", DbType.String, context.GroupId ?? ""),
				dm.GetParameter("@filename", DbType.String, fileToUpload.FileName),
				dm.GetParameter("@filebytes", DbType.Binary, fileToUpload.ByteArray)
			};
			await dm.ExecuteNonQueryAsync("INSERT INTO TempFiles (UsageCode,GroupName,Filename,FileBytes) VALUES (@usagecode,@groupname,@filename,@filebytes); SET @tempfileid = CAST(SCOPE_IDENTITY() as int)", parameters);
			return (parameters[0].Value == null || parameters[0].Value is DBNull) ? 0 : ((int)parameters[0].Value);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000BB94 File Offset: 0x00009D94
		public BinaryFile GetTempFile(TempFileContext context, int tempFileId)
		{
			DatabaseLayer filesDatabaseLayerOrClockWorkIfNoFiles = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(this.OpContext);
			DbParameter[] array = new DbParameter[]
			{
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@usagecode", DbType.String, context.Usage.GetAttribute<TempFileUsageAttribute>().UsageCode),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@groupname", DbType.String, context.GroupId ?? ""),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@tempfileid", DbType.Int32, tempFileId)
			};
			BinaryFile binaryFile;
			using (IDataReader dataReader = filesDatabaseLayerOrClockWorkIfNoFiles.ExecuteQueryReader("SELECT filename,filebytes FROM tempfiles WHERE usagecode=@usagecode AND groupname=@groupname AND tempfileid=@tempfileid", array))
			{
				bool flag = dataReader == null || !dataReader.Read();
				if (flag)
				{
					binaryFile = null;
				}
				else
				{
					binaryFile = new BinaryFile
					{
						FileName = dataReader["filename"].ToString(),
						ByteArray = ((dataReader["filebytes"] is DBNull) ? null : ((byte[])dataReader["filebytes"]))
					};
				}
			}
			return binaryFile;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000BCA4 File Offset: 0x00009EA4
		public async Task<BinaryFile> GetTempFileAsync(TempFileContext context, int tempFileId)
		{
			DatabaseLayer dm = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(this.OpContext);
			DbParameter[] parameters = new DbParameter[]
			{
				dm.GetParameter("@usagecode", DbType.String, context.Usage.GetAttribute<TempFileUsageAttribute>().UsageCode),
				dm.GetParameter("@groupname", DbType.String, context.GroupId ?? ""),
				dm.GetParameter("@tempfileid", DbType.Int32, tempFileId)
			};
			DbDataReader dbDataReader = await dm.ExecuteQueryReaderAsync("SELECT filename,filebytes FROM tempfiles WHERE usagecode=@usagecode AND groupname=@groupname AND tempfileid=@tempfileid", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			BinaryFile binaryFile;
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
					binaryFile = null;
				}
				else
				{
					binaryFile = new BinaryFile
					{
						FileName = reader["filename"].ToString(),
						ByteArray = ((reader["filebytes"] is DBNull) ? null : ((byte[])reader["filebytes"]))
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
			return binaryFile;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000BCF8 File Offset: 0x00009EF8
		public void DeleteTempFiles(TempFileContext context)
		{
			DatabaseLayer filesDatabaseLayerOrClockWorkIfNoFiles = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(this.OpContext);
			DbParameter[] array = new DbParameter[]
			{
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@usagecode", DbType.String, context.Usage.GetAttribute<TempFileUsageAttribute>().UsageCode),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@groupname", DbType.String, context.GroupId ?? "")
			};
			filesDatabaseLayerOrClockWorkIfNoFiles.ExecuteNonQuery("DELETE FROM TempFiles WHERE usagecode=@usagecode AND groupname=@groupname", array);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000BD6C File Offset: 0x00009F6C
		public void DeleteTempFile(TempFileContext context, int tempFileId)
		{
			DatabaseLayer filesDatabaseLayerOrClockWorkIfNoFiles = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(this.OpContext);
			DbParameter[] array = new DbParameter[]
			{
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@usagecode", DbType.String, context.Usage.GetAttribute<TempFileUsageAttribute>().UsageCode),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@groupname", DbType.String, context.GroupId ?? ""),
				filesDatabaseLayerOrClockWorkIfNoFiles.GetParameter("@tempfileid", DbType.Int32, tempFileId)
			};
			filesDatabaseLayerOrClockWorkIfNoFiles.ExecuteNonQuery("DELETE FROM TempFiles WHERE usagecode=@usagecode AND groupname=@groupname AND tempfileid=@tempfileid", array);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000BDF4 File Offset: 0x00009FF4
		public async Task DeleteTempFileAsync(TempFileContext context, int tempFileId)
		{
			DatabaseLayer dm = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(this.OpContext);
			DbParameter[] parameters = new DbParameter[]
			{
				dm.GetParameter("@usagecode", DbType.String, context.Usage.GetAttribute<TempFileUsageAttribute>().UsageCode),
				dm.GetParameter("@groupname", DbType.String, context.GroupId ?? ""),
				dm.GetParameter("@tempfileid", DbType.Int32, tempFileId)
			};
			await dm.ExecuteNonQueryAsync("DELETE FROM TempFiles WHERE usagecode=@usagecode AND groupname=@groupname AND tempfileid=@tempfileid", parameters);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000BE48 File Offset: 0x0000A048
		private static string GetDatabaseNameForFilesDb(DatabaseLayer dm)
		{
			object obj = dm.ExecuteScalar("SELECT DB_NAME()");
			string text = ((obj != null) ? obj.ToString() : null) ?? "";
			return (text.Length > 0) ? ("[" + text + "]") : string.Empty;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000BE9C File Offset: 0x0000A09C
		public int[] CopyTempFilesToInstructorExamUploadAndDeleteTempFile(TempFileContext context, int examId, int whoEntered, string description)
		{
			bool flag;
			DatabaseLayer filesDatabaseLayerOrClockWorkIfNoFiles = TempFileDAO.GetFilesDatabaseLayerOrClockWorkIfNoFiles(out flag, this.OpContext);
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetOutputParameter("@examfileids", DbType.String, -1),
				databaseLayer.GetParameter("@examid", DbType.Int32, examId),
				databaseLayer.GetParameter("@whoenteredpid", DbType.Int32, whoEntered),
				databaseLayer.GetParameter("@description", DbType.String, description ?? ""),
				databaseLayer.GetParameter("@usagecode", DbType.String, context.Usage.GetAttribute<TempFileUsageAttribute>().UsageCode),
				databaseLayer.GetParameter("@groupname", DbType.String, context.GroupId ?? "")
			};
			string text = string.Format("DECLARE @t1 table( examfileid int );\r\n\r\nINSERT INTO ExamFiles (examid,[filename],filedata,dateentered,whoentered,[description],visible)\r\n\tOUTPUT\tINSERTED.examfileid\r\n\tINTO @t1\r\n\t\tSELECT\t@examid,[filename],filebytes,getdate() AS dateentered,@whoenteredpid,@description,1 FROM {0}TempFiles WHERE usagecode=@usagecode AND groupname=@groupname\r\n\r\nDECLARE @results varchar(max) = ''\r\nSELECT @results = COALESCE(@results + ',', '' ) + convert(varchar(12),cast(examfileid AS varchar(8000))) FROM @t1\r\n\r\nSET @examfileids=@results", flag ? (TempFileDAO.GetDatabaseNameForFilesDb(filesDatabaseLayerOrClockWorkIfNoFiles) + "..") : "");
			databaseLayer.ExecuteNonQuery(text, array);
			string text2 = ((array[0].Value == null) ? "" : array[0].Value.ToString());
			this.DeleteTempFiles(context);
			return (from h in text2.Split(new char[] { ',' }).Select<string, int>(delegate(string g)
				{
					int num;
					return int.TryParse(g, out num) ? num : 0;
				})
				where h > 0
				select h).ToArray<int>();
		}
	}
}
