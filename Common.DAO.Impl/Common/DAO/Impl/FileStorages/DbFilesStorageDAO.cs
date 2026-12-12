using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Threading.Tasks;
using Databases;
using TechnoPro.Common.DAO.FileStorage;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.FileStorage;

namespace TechnoPro.Common.DAO.Impl.FileStorages
{
	// Token: 0x020000CE RID: 206
	public class DbFilesStorageDAO : IDbFilesStorageDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000584 RID: 1412 RVA: 0x00034F72 File Offset: 0x00033172
		public DbFilesStorageDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00034F84 File Offset: 0x00033184
		public StreamingFile DownloadLargeFile(FileIdentifier fileId)
		{
			IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
			BasicFileInfo fileInfo = filesStorageDAO.GetFileInfo(fileId);
			bool flag = fileInfo == null;
			StreamingFile streamingFile;
			if (flag)
			{
				streamingFile = null;
			}
			else
			{
				DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
				DbParameter[] array = new DbParameter[] { clockWorkFiles.GetParameter("@fileid", DbType.Guid, fileInfo.FileIdentifier.FileUniqueId.Value) };
				IDataReader dataReader = clockWorkFiles.ExecuteQueryReader("select FileData from FileStorage_FilesData where FileID=@fileid", new CommandOverrideSettings((int)TimeSpan.FromMinutes(30.0).TotalSeconds, CommandBehavior.SequentialAccess), array);
				bool flag2 = dataReader != null && dataReader.Read();
				if (flag2)
				{
					streamingFile = this.GetLargeFileInfoFromReader(fileInfo, (DbDataReader)dataReader);
				}
				else
				{
					streamingFile = null;
				}
			}
			return streamingFile;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00035048 File Offset: 0x00033248
		public async Task<StreamingFile> DownloadLargeFileAsync(FileIdentifier fileId)
		{
			IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
			BasicFileInfo fileInfo = filesStorage.GetFileInfo(fileId);
			bool flag = fileInfo == null;
			StreamingFile streamingFile;
			if (flag)
			{
				streamingFile = null;
			}
			else
			{
				DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
				DbParameter[] parameters = new DbParameter[] { db.GetParameter("@fileid", DbType.Guid, fileInfo.FileIdentifier.FileUniqueId.Value) };
				DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("select FileData from FileStorage_FilesData where FileID=@fileid", new CommandOverrideSettings((int)TimeSpan.FromMinutes(30.0).TotalSeconds, CommandBehavior.SequentialAccess), parameters);
				DbDataReader reader = dbDataReader;
				dbDataReader = null;
				bool flag2 = reader != null;
				bool flag3 = flag2;
				if (flag3)
				{
					bool flag4 = await reader.ReadAsync();
					flag3 = flag4;
				}
				if (flag3)
				{
					streamingFile = this.GetLargeFileInfoFromReader(fileInfo, reader);
				}
				else
				{
					streamingFile = null;
				}
			}
			return streamingFile;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00035094 File Offset: 0x00033294
		public BasicFileInfo UploadLargeFile(StreamingFile file)
		{
			Stream fileByteStream = file.FileByteStream;
			IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
			file.FileIdentifier = filesStorageDAO.AddFileInfo(file);
			DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] array = new DbParameter[]
			{
				clockWorkFiles.GetParameter("@fileid", DbType.Guid, file.FileIdentifier.FileUniqueId),
				clockWorkFiles.GetParameter("@filedata", DbType.Binary, fileByteStream, -1),
				clockWorkFiles.GetParameter("@filelegacyid", DbType.Int32, file.FileIdentifier.LegacyId),
				clockWorkFiles.GetParameter("@filesource", DbType.String, file.FileIdentifier.Source.ToString())
			};
			clockWorkFiles.ExecuteNonQuery("if not exists (select 1 from FileStorage_FilesData where FileID=@fileid)\r\n\tbegin\r\n\t\tinsert into FileStorage_FilesData (FileID, FileData, LegacyID, Source) values ( @fileid, @filedata, @filelegacyid, @filesource)\r\n\tend\r\nelse\r\n\tbegin\r\n\t\tupdate FileStorage_FilesData set FileData=@filedata, LegacyID=@filelegacyid, Source=@filesource where FileID=@fileid\r\n\tend", new CommandOverrideSettings((int)TimeSpan.FromMinutes(30.0).TotalSeconds), array);
			return file;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0003517C File Offset: 0x0003337C
		public async Task<BasicFileInfo> UploadLargeFileAsync(StreamingFile file)
		{
			Stream sourceStream = file.FileByteStream;
			IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
			StreamingFile streamingFile = file;
			FileIdentifier fileIdentifier = await filesStorage.AddFileInfoAsync(file);
			streamingFile.FileIdentifier = fileIdentifier;
			streamingFile = null;
			fileIdentifier = null;
			DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@fileid", DbType.Guid, file.FileIdentifier.FileUniqueId),
				db.GetParameter("@filedata", DbType.Binary, sourceStream, -1),
				db.GetParameter("@filelegacyid", DbType.Int32, file.FileIdentifier.LegacyId),
				db.GetParameter("@filesource", DbType.String, file.FileIdentifier.Source.ToString())
			};
			await db.ExecuteNonQueryAsync("if not exists (select 1 from FileStorage_FilesData where FileID=@fileid)\r\n\tbegin\r\n\t\tinsert into FileStorage_FilesData (FileID, FileData, LegacyID, Source) values ( @fileid, @filedata, @filelegacyid, @filesource)\r\n\tend\r\nelse\r\n\tbegin\r\n\t\tupdate FileStorage_FilesData set FileData=@filedata, LegacyID=@filelegacyid, Source=@filesource where FileID=@fileid\r\n\tend", new CommandOverrideSettings((int)TimeSpan.FromMinutes(30.0).TotalSeconds), parameters);
			return file;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x000351C8 File Offset: 0x000333C8
		public StreamingFile DownloadLargeTempFile(FileIdentifier fileId)
		{
			IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
			BasicFileInfo tempFileInfo = filesStorageDAO.GetTempFileInfo(fileId);
			bool flag = tempFileInfo == null;
			StreamingFile streamingFile;
			if (flag)
			{
				streamingFile = null;
			}
			else
			{
				DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
				DbParameter[] array = new DbParameter[] { clockWorkFiles.GetParameter("@fileid", DbType.Guid, tempFileInfo.FileIdentifier.FileUniqueId.Value) };
				IDataReader dataReader = clockWorkFiles.ExecuteQueryReader("select FileData from FileStorage_TempFilesData where FileID=@fileid", new CommandOverrideSettings((int)TimeSpan.FromMinutes(30.0).TotalSeconds, CommandBehavior.SequentialAccess), array);
				bool flag2 = dataReader != null && dataReader.Read();
				if (flag2)
				{
					streamingFile = this.GetLargeFileInfoFromReader(tempFileInfo, (DbDataReader)dataReader);
				}
				else
				{
					streamingFile = null;
				}
			}
			return streamingFile;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0003528C File Offset: 0x0003348C
		public async Task<StreamingFile> DownloadLargeTempFileAsync(FileIdentifier fileId)
		{
			IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
			BasicFileInfo basicFileInfo = await filesStorage.GetTempFileInfoAsync(fileId);
			BasicFileInfo fileInfo = basicFileInfo;
			basicFileInfo = null;
			StreamingFile streamingFile;
			if (fileInfo == null)
			{
				streamingFile = null;
			}
			else
			{
				DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
				DbParameter[] parameters = new DbParameter[] { db.GetParameter("@fileid", DbType.Guid, fileInfo.FileIdentifier.FileUniqueId.Value) };
				DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("select FileData from FileStorage_TempFilesData where FileID=@fileid", new CommandOverrideSettings((int)TimeSpan.FromMinutes(30.0).TotalSeconds, CommandBehavior.SequentialAccess), parameters);
				DbDataReader reader = dbDataReader;
				dbDataReader = null;
				bool flag = reader != null;
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = await reader.ReadAsync();
					flag2 = flag3;
				}
				if (flag2)
				{
					streamingFile = this.GetLargeFileInfoFromReader(fileInfo, reader);
				}
				else
				{
					streamingFile = null;
				}
			}
			return streamingFile;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000352D8 File Offset: 0x000334D8
		public BasicFileInfo UploadLargeTempFile(StreamingFile file)
		{
			Stream fileByteStream = file.FileByteStream;
			IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
			file.FileIdentifier = filesStorageDAO.AddTempFileInfo(file);
			DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] array = new DbParameter[]
			{
				clockWorkFiles.GetParameter("@fileid", DbType.Guid, file.FileIdentifier.FileUniqueId),
				clockWorkFiles.GetParameter("@filedata", DbType.Binary, fileByteStream, -1)
			};
			clockWorkFiles.ExecuteNonQuery("insert into FileStorage_TempFilesData (FileID, FileData) values ( @fileid, @filedata)", new CommandOverrideSettings((int)TimeSpan.FromMinutes(30.0).TotalSeconds), array);
			return file;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00035378 File Offset: 0x00033578
		public async Task<BasicFileInfo> UploadLargeTempFileAsync(StreamingFile file)
		{
			Stream sourceStream = file.FileByteStream;
			IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
			StreamingFile streamingFile = file;
			FileIdentifier fileIdentifier = await filesStorage.AddTempFileInfoAsync(file);
			streamingFile.FileIdentifier = fileIdentifier;
			streamingFile = null;
			fileIdentifier = null;
			DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@fileid", DbType.Guid, file.FileIdentifier.FileUniqueId),
				db.GetParameter("@filedata", DbType.Binary, sourceStream, -1)
			};
			await db.ExecuteNonQueryAsync("insert into FileStorage_TempFilesData (FileID, FileData) values ( @fileid, @filedata)", new CommandOverrideSettings((int)TimeSpan.FromMinutes(30.0).TotalSeconds), parameters);
			return file;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000353C4 File Offset: 0x000335C4
		public InMemoryFile DownloadFile(FileIdentifier fileId)
		{
			IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
			BasicFileInfo fileInfo = filesStorageDAO.GetFileInfo(fileId);
			bool flag = fileInfo == null;
			InMemoryFile inMemoryFile;
			if (flag)
			{
				inMemoryFile = null;
			}
			else
			{
				DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
				DbParameter[] array = new DbParameter[] { clockWorkFiles.GetParameter("@fileid", DbType.Guid, fileInfo.FileIdentifier.FileUniqueId.Value) };
				IDataReader dataReader = clockWorkFiles.ExecuteQueryReader("select FileData from FileStorage_FilesData where FileID=@fileid", new CommandOverrideSettings((int)TimeSpan.FromMinutes(10.0).TotalSeconds), array);
				bool flag2 = dataReader != null && dataReader.Read();
				if (flag2)
				{
					inMemoryFile = this.GetInMemoryFileInfoFromReader(fileInfo, (DbDataReader)dataReader);
				}
				else
				{
					inMemoryFile = null;
				}
			}
			return inMemoryFile;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00035488 File Offset: 0x00033688
		public async Task<InMemoryFile> DownloadFileAsync(FileIdentifier fileId)
		{
			IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
			BasicFileInfo basicFileInfo = await filesStorage.GetFileInfoAsync(fileId);
			BasicFileInfo fileInfo = basicFileInfo;
			basicFileInfo = null;
			InMemoryFile inMemoryFile;
			if (fileInfo == null)
			{
				inMemoryFile = null;
			}
			else
			{
				DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
				DbParameter[] parameters = new DbParameter[] { db.GetParameter("@fileid", DbType.Guid, fileInfo.FileIdentifier.FileUniqueId.Value) };
				DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("select FileData from FileStorage_FilesData where FileID=@fileid", new CommandOverrideSettings((int)TimeSpan.FromMinutes(10.0).TotalSeconds), parameters);
				DbDataReader reader = dbDataReader;
				dbDataReader = null;
				bool flag = reader != null;
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = await reader.ReadAsync();
					flag2 = flag3;
				}
				if (flag2)
				{
					inMemoryFile = this.GetInMemoryFileInfoFromReader(fileInfo, reader);
				}
				else
				{
					inMemoryFile = null;
				}
			}
			return inMemoryFile;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000354D4 File Offset: 0x000336D4
		public BasicFileInfo UploadFile(InMemoryFile file)
		{
			IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
			file.FileIdentifier = filesStorageDAO.AddFileInfo(file);
			DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] array = new DbParameter[]
			{
				clockWorkFiles.GetParameter("@fileid", DbType.Guid, file.FileIdentifier.FileUniqueId),
				clockWorkFiles.GetParameter("@filedata", DbType.Binary, file.FileData),
				clockWorkFiles.GetParameter("@filelegacyid", DbType.Int32, file.FileIdentifier.LegacyId),
				clockWorkFiles.GetParameter("@filesource", DbType.String, file.FileIdentifier.Source.ToString())
			};
			clockWorkFiles.ExecuteNonQuery("if not exists (select 1 from FileStorage_FilesData where FileID=@fileid)\r\n\tbegin\r\n\t\tinsert into FileStorage_FilesData (FileID, FileData, LegacyID, Source) values ( @fileid, @filedata, @filelegacyid, @filesource)\r\n\tend\r\nelse\r\n\tbegin\r\n\t\tupdate FileStorage_FilesData set FileData=@filedata, LegacyID=@filelegacyid, Source=@filesource where FileID=@fileid\r\n\tend", new CommandOverrideSettings((int)TimeSpan.FromMinutes(10.0).TotalSeconds), array);
			return file;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000355B8 File Offset: 0x000337B8
		public async Task<BasicFileInfo> UploadFileAsync(InMemoryFile file)
		{
			IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
			InMemoryFile inMemoryFile = file;
			FileIdentifier fileIdentifier = await filesStorage.AddFileInfoAsync(file);
			inMemoryFile.FileIdentifier = fileIdentifier;
			inMemoryFile = null;
			fileIdentifier = null;
			DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@fileid", DbType.Guid, file.FileIdentifier.FileUniqueId),
				db.GetParameter("@filedata", DbType.Binary, file.FileData),
				db.GetParameter("@filelegacyid", DbType.Int32, file.FileIdentifier.LegacyId),
				db.GetParameter("@filesource", DbType.String, file.FileIdentifier.Source.ToString())
			};
			await db.ExecuteNonQueryAsync("if not exists (select 1 from FileStorage_FilesData where FileID=@fileid)\r\n\tbegin\r\n\t\tinsert into FileStorage_FilesData (FileID, FileData, LegacyID, Source) values ( @fileid, @filedata, @filelegacyid, @filesource)\r\n\tend\r\nelse\r\n\tbegin\r\n\t\tupdate FileStorage_FilesData set FileData=@filedata, LegacyID=@filelegacyid, Source=@filesource where FileID=@fileid\r\n\tend", new CommandOverrideSettings((int)TimeSpan.FromMinutes(10.0).TotalSeconds), parameters);
			return file;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00035604 File Offset: 0x00033804
		public InMemoryFile DownloadTempFile(FileIdentifier fileId)
		{
			IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
			BasicFileInfo tempFileInfo = filesStorageDAO.GetTempFileInfo(fileId);
			bool flag = tempFileInfo == null;
			InMemoryFile inMemoryFile;
			if (flag)
			{
				inMemoryFile = null;
			}
			else
			{
				DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
				DbParameter[] array = new DbParameter[] { clockWorkFiles.GetParameter("@fileid", DbType.Guid, tempFileInfo.FileIdentifier.FileUniqueId.Value) };
				IDataReader dataReader = clockWorkFiles.ExecuteQueryReader("select FileData from FileStorage_TempFilesData where FileID=@fileid", new CommandOverrideSettings((int)TimeSpan.FromMinutes(10.0).TotalSeconds), array);
				bool flag2 = dataReader != null && dataReader.Read();
				if (flag2)
				{
					inMemoryFile = this.GetInMemoryFileInfoFromReader(tempFileInfo, (DbDataReader)dataReader);
				}
				else
				{
					inMemoryFile = null;
				}
			}
			return inMemoryFile;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000356C8 File Offset: 0x000338C8
		public async Task<InMemoryFile> DownloadTempFileAsync(FileIdentifier fileId)
		{
			IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
			BasicFileInfo basicFileInfo = await filesStorage.GetTempFileInfoAsync(fileId);
			BasicFileInfo fileInfo = basicFileInfo;
			basicFileInfo = null;
			InMemoryFile inMemoryFile;
			if (fileInfo == null)
			{
				inMemoryFile = null;
			}
			else
			{
				DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
				DbParameter[] parameters = new DbParameter[] { db.GetParameter("@fileid", DbType.Guid, fileInfo.FileIdentifier.FileUniqueId.Value) };
				DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("select FileData from FileStorage_TempFilesData where FileID=@fileid", new CommandOverrideSettings((int)TimeSpan.FromMinutes(10.0).TotalSeconds), parameters);
				DbDataReader reader = dbDataReader;
				dbDataReader = null;
				if (reader != null && reader.Read())
				{
					inMemoryFile = this.GetInMemoryFileInfoFromReader(fileInfo, reader);
				}
				else
				{
					inMemoryFile = null;
				}
			}
			return inMemoryFile;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00035714 File Offset: 0x00033914
		public BasicFileInfo UploadTempFile(InMemoryFile file)
		{
			IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
			file.FileIdentifier = filesStorageDAO.AddTempFileInfo(file);
			DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] array = new DbParameter[]
			{
				clockWorkFiles.GetParameter("@fileid", DbType.Guid, file.FileIdentifier.FileUniqueId),
				clockWorkFiles.GetParameter("@filedata", DbType.Binary, file.FileData)
			};
			clockWorkFiles.ExecuteNonQuery("insert into FileStorage_TempFilesData (FileID, FileData) values ( @fileid, @filedata)", new CommandOverrideSettings((int)TimeSpan.FromMinutes(10.0).TotalSeconds), array);
			return file;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x000357B0 File Offset: 0x000339B0
		public async Task<BasicFileInfo> UploadTempFileAsync(InMemoryFile file)
		{
			IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
			InMemoryFile inMemoryFile = file;
			FileIdentifier fileIdentifier = await filesStorage.AddTempFileInfoAsync(file);
			inMemoryFile.FileIdentifier = fileIdentifier;
			inMemoryFile = null;
			fileIdentifier = null;
			DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@fileid", DbType.Guid, file.FileIdentifier.FileUniqueId),
				db.GetParameter("@filedata", DbType.Binary, file.FileData)
			};
			await db.ExecuteNonQueryAsync("insert into FileStorage_TempFilesData (FileID, FileData) values ( @fileid, @filedata)", new CommandOverrideSettings((int)TimeSpan.FromMinutes(10.0).TotalSeconds), parameters);
			return file;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x000357FC File Offset: 0x000339FC
		public void DeleteFile(FileIdentifier fileId)
		{
			DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] array = new DbParameter[] { clockWorkFiles.GetParameter("@fileid", DbType.Guid, fileId.FileUniqueId.Value) };
			int num = clockWorkFiles.ExecuteNonQuery("delete from FileStorage_FilesData where FileID=@fileid", array);
			bool flag = num > 0;
			if (flag)
			{
				IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
				filesStorageDAO.DeleteFileInfo(fileId);
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0003586C File Offset: 0x00033A6C
		public async Task DeleteFileAsync(FileIdentifier fileId)
		{
			DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@fileid", DbType.Guid, fileId.FileUniqueId.Value) };
			int num = await db.ExecuteNonQueryAsync("delete from FileStorage_FilesData where FileID=@fileid", parameters);
			int result = num;
			if (result > 0)
			{
				IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
				await filesStorage.DeleteFileInfoAsync(fileId);
				filesStorage = null;
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000358B8 File Offset: 0x00033AB8
		public void DeleteTempFile(FileIdentifier fileId)
		{
			DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] array = new DbParameter[] { clockWorkFiles.GetParameter("@fileid", DbType.Guid, fileId.FileUniqueId.Value) };
			int num = clockWorkFiles.ExecuteNonQuery("delete from FileStorage_TempFilesData where FileID=@fileid", array);
			bool flag = num > 0;
			if (flag)
			{
				IFilesStorageDAO filesStorageDAO = new FilesStorageDAO(this.OpContext);
				filesStorageDAO.DeleteTempFileInfo(fileId);
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00035928 File Offset: 0x00033B28
		public async Task DeleteTempFileAsync(FileIdentifier fileId)
		{
			DatabaseLayer db = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@fileid", DbType.Guid, fileId.FileUniqueId.Value) };
			int num = await db.ExecuteNonQueryAsync("delete from FileStorage_TempFilesData where FileID=@fileid", parameters);
			int result = num;
			if (result > 0)
			{
				IFilesStorageDAO filesStorage = new FilesStorageDAO(this.OpContext);
				await filesStorage.DeleteTempFileInfoAsync(fileId);
				filesStorage = null;
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00035974 File Offset: 0x00033B74
		public void DeleteTempFilesOlderThan(DateTimeOffset date)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@olderthan", DbType.DateTime, date.DateTime) };
			List<string> list = new List<string>();
			using (IDataReader dataReader = databaseLayer.ExecuteStoredProcedureReader("sp_FileStorage_DeleteTempFilesOlderThan", array))
			{
				bool flag = dataReader != null;
				if (flag)
				{
					while (dataReader.Read())
					{
						string text = (string)dataReader["FileID"];
						bool flag2 = !string.IsNullOrEmpty(text);
						if (flag2)
						{
							list.Add(text);
						}
					}
				}
			}
			DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] array2 = new DbParameter[] { clockWorkFiles.GetParameter("@fileidlist", DbType.String, list.CommaSeparatedValuesWithoutSpace<string>()) };
			clockWorkFiles.ExecuteStoredProcedure("sp_FileStorage_DeleteTempFilesData", array2);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00035A6C File Offset: 0x00033C6C
		public async Task DeleteTempFilesOlderThanAsync(DateTimeOffset date)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@olderthan", DbType.DateTime, date.DateTime) };
			List<string> idList = new List<string>();
			DbDataReader dbDataReader = await db.ExecuteStoredProcedureReaderAsync("sp_FileStorage_DeleteTempFilesOlderThan", parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			try
			{
				if (reader != null)
				{
					while (await reader.ReadAsync())
					{
						string id = (string)reader["FileID"];
						if (!string.IsNullOrEmpty(id))
						{
							idList.Add(id);
						}
						id = null;
					}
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
			DatabaseLayer dbFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] parameters2 = new DbParameter[] { dbFiles.GetParameter("@fileidlist", DbType.String, idList.CommaSeparatedValuesWithoutSpace<string>()) };
			await dbFiles.ExecuteStoredProcedureAsync("sp_FileStorage_DeleteTempFilesData", parameters2);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00035AB8 File Offset: 0x00033CB8
		public void MoveTempFileToPersistentStorage(FileIdentifier fileId)
		{
			DatabaseLayer clockWorkFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] array = new DbParameter[] { clockWorkFiles.GetParameter("@fileid", DbType.Guid, fileId.FileUniqueId.Value) };
			int num = clockWorkFiles.ExecuteStoredProcedure("sp_FileStorage_MoveTempFileDataToPersistentStorage", array);
			bool flag = num > 0;
			if (flag)
			{
				eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
				OperationContext opContext = this.OpContext;
				DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
				DbParameter[] array2 = new DbParameter[] { databaseLayer.GetParameter("@fileid", DbType.Guid, fileId.FileUniqueId.Value) };
				databaseLayer.ExecuteStoredProcedure("sp_FileStorage_MoveTempFileToPersistentStorage", array2);
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00035B64 File Offset: 0x00033D64
		public async Task MoveTempFileToPersistentStorageAsync(FileIdentifier fileId)
		{
			DatabaseLayer dbFiles = DatabaseLayerFactory.ClockWorkFiles;
			DbParameter[] parameters = new DbParameter[] { dbFiles.GetParameter("@fileid", DbType.Guid, fileId.FileUniqueId.Value) };
			int num = await dbFiles.ExecuteStoredProcedureAsync("sp_FileStorage_MoveTempFileDataToPersistentStorage", parameters);
			int result = num;
			if (result > 0)
			{
				eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
				OperationContext opContext = this.OpContext;
				DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
				DbParameter[] parameters2 = new DbParameter[] { db.GetParameter("@fileid", DbType.Guid, fileId.FileUniqueId.Value) };
				await db.ExecuteStoredProcedureAsync("sp_FileStorage_MoveTempFileToPersistentStorage", parameters2);
				db = null;
				parameters2 = null;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00035BAF File Offset: 0x00033DAF
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00035BB7 File Offset: 0x00033DB7
		public OperationContext OpContext { get; set; }

		// Token: 0x0600059F RID: 1439 RVA: 0x00035BC0 File Offset: 0x00033DC0
		private InMemoryFile GetInMemoryFileInfoFromReader(BasicFileInfo fileInfo, IDataReader reader)
		{
			return new InMemoryFile(fileInfo)
			{
				FileData = (byte[])reader["FileData"]
			};
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00035BF0 File Offset: 0x00033DF0
		private StreamingFile GetLargeFileInfoFromReader(BasicFileInfo fileInfo, DbDataReader reader)
		{
			Stream stream = reader.GetStream(0);
			return new StreamingFile(fileInfo)
			{
				FileByteStream = stream
			};
		}
	}
}
