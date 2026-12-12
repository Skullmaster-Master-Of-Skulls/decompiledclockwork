using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.Converter.CustomForms;
using TechnoPro.Common.DAO.CustomForms;
using TechnoPro.Common.DAO.Impl.CustomForms.QueryStorage;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CustomForms.Data;
using TechnoPro.Common.Public.Entities.CustomForms.Data.Context;
using TechnoPro.Common.Public.Entities.CustomForms.Data.DataHolders;

namespace TechnoPro.Common.DAO.Impl.CustomForms
{
	// Token: 0x020000FE RID: 254
	public class CustomDataDAO : ICustomDataDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000733 RID: 1843 RVA: 0x0004A7C4 File Offset: 0x000489C4
		public CustomDataDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0004A7D6 File Offset: 0x000489D6
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x0004A7DE File Offset: 0x000489DE
		public OperationContext OpContext { get; set; }

		// Token: 0x06000736 RID: 1846 RVA: 0x0004A7E8 File Offset: 0x000489E8
		private CustomDataHolder GetDataItemFromRecord(IDataRecord record, IBatchDecryptor batchDecryptor)
		{
			string text = record["DataInstanceId"].ToString();
			int num = ((record["DataTypeCode"] is DBNull) ? 0 : ((int)record["DataTypeCode"]));
			eCustomDataPrimitiveType eCustomDataPrimitiveType = (eCustomDataPrimitiveType)(Enum.IsDefined(typeof(eCustomDataPrimitiveType), num) ? num : 0);
			string text2 = ((record["DataValue"] is DBNull) ? "" : batchDecryptor.Decrypt((byte[])record["DataValue"]));
			Dictionary<string, object> dictionary = new <>f__AnonymousType8<string, string>[]
			{
				new
				{
					Name = "itemcaption",
					Val = ((record["joinedlistitemcaption"] is DBNull) ? "" : (record["joinedlistitemcaption"] as string))
				},
				new
				{
					Name = "fn",
					Val = ((record["joinedfilename"] is DBNull) ? "" : (record["joinedfilename"] as string))
				}
			}.Where(g => !string.IsNullOrEmpty(g.Val)).ToDictionary(g => g.Name, g => g.Val);
			string text3 = ((record["DataValueJoinId"] is DBNull) ? "" : (record["DataValueJoinId"] as string));
			CustomDataSerialized customDataSerialized = new CustomDataSerialized
			{
				DataValueXml = text2,
				DataInstanceId = new Guid(text),
				DataPrimitiveType = eCustomDataPrimitiveType,
				DataValueJoinId = (string.IsNullOrEmpty(text3) ? null : new Guid?(new Guid(text3))),
				ExtraValues = dictionary
			};
			return customDataSerialized.GetCustomData();
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0004A9E4 File Offset: 0x00048BE4
		private async Task<CustomDataSet> LoadDataAsync(DbDataReader reader, CustomDataContext context, IEncryption encryption)
		{
			bool flag = reader == null;
			CustomDataSet customDataSet;
			if (flag)
			{
				customDataSet = null;
			}
			else
			{
				CustomDataSet dataSet = new CustomDataSet
				{
					Context = context,
					Data = new List<CustomDataHolderCollection>()
				};
				IBatchDecryptor batchDecryptor = encryption.GetBatchDecryptor();
				while (await reader.ReadAsync())
				{
					CustomDataDAO.<>c__DisplayClass6_0 CS$<>8__locals1 = new CustomDataDAO.<>c__DisplayClass6_0();
					CS$<>8__locals1.dataItem = this.GetDataItemFromRecord(reader, batchDecryptor);
					CustomDataHolderCollection existingData = dataSet.Data.FirstOrDefault<CustomDataHolderCollection>(delegate(CustomDataHolderCollection g)
					{
						IEnumerable<CustomDataHolder> datas = g.Datas;
						Func<CustomDataHolder, bool> func;
						if ((func = CS$<>8__locals1.<>9__1) == null)
						{
							func = (CS$<>8__locals1.<>9__1 = (CustomDataHolder h) => h.DataInstanceId == CS$<>8__locals1.dataItem.DataInstanceId);
						}
						return datas.Any<CustomDataHolder>(func);
					});
					bool flag2 = existingData == null;
					if (flag2)
					{
						dataSet.Data.Add(new CustomDataHolderCollection
						{
							Datas = new List<CustomDataHolder> { CS$<>8__locals1.dataItem }
						});
					}
					else
					{
						existingData.Datas.Add(CS$<>8__locals1.dataItem);
					}
					CS$<>8__locals1 = null;
					existingData = null;
				}
				customDataSet = dataSet;
			}
			return customDataSet;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0004AA40 File Offset: 0x00048C40
		public async Task<CustomDataSet> LoadPerStudentDataAsync(int personId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@pid", DbType.Int32, personId),
				db.GetParameter("@datainstanceids", DbType.String, string.Join<Guid>(",", dataInstanceIds))
			};
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync(QueryStorageCustomData.QS_LOAD_DATA_PER_STUDENT, parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			CustomDataSet customDataSet2;
			try
			{
				CustomDataSet customDataSet = await this.LoadDataAsync(reader, new CustomDataPerStudentContext
				{
					PersonId = personId
				}, db.Encryption);
				customDataSet2 = customDataSet;
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return customDataSet2;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0004AA94 File Offset: 0x00048C94
		public async Task<CustomDataSet> LoadPerSemesterDataAsync(int personId, int semesterId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@pid", DbType.Int32, personId),
				db.GetParameter("@semesterid", DbType.Int32, semesterId),
				db.GetParameter("@datainstanceids", DbType.String, string.Join<Guid>(",", dataInstanceIds))
			};
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync(QueryStorageCustomData.QS_LOAD_DATA_PER_SEMESTER, parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			CustomDataSet customDataSet2;
			try
			{
				CustomDataSet customDataSet = await this.LoadDataAsync(reader, new CustomDataPerSemesterContext
				{
					PersonId = personId,
					SemesterId = semesterId
				}, db.Encryption);
				customDataSet2 = customDataSet;
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return customDataSet2;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0004AAF0 File Offset: 0x00048CF0
		public async Task<CustomDataSet> LoadPerDateDataAsync(int personId, int customDataPerDateId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@pid", DbType.Int32, personId),
				db.GetParameter("@perdateid", DbType.Int32, customDataPerDateId),
				db.GetParameter("@datainstanceids", DbType.String, string.Join<Guid>(",", dataInstanceIds))
			};
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync(QueryStorageCustomData.QS_LOAD_DATA_PER_DATE, parameters);
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			CustomDataSet customDataSet2;
			try
			{
				CustomDataSet customDataSet = await this.LoadDataAsync(reader, new CustomDataPerDateContext
				{
					PersonId = personId,
					CustomDataPerDateId = customDataPerDateId
				}, db.Encryption);
				customDataSet2 = customDataSet;
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
			return customDataSet2;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0004AB4C File Offset: 0x00048D4C
		private CustomDataSet LoadData(IDataReader reader, CustomDataContext context, IEncryption encryption)
		{
			bool flag = reader == null;
			CustomDataSet customDataSet;
			if (flag)
			{
				customDataSet = null;
			}
			else
			{
				CustomDataSet customDataSet2 = new CustomDataSet
				{
					Context = context,
					Data = new List<CustomDataHolderCollection>()
				};
				IBatchDecryptor batchDecryptor = encryption.GetBatchDecryptor();
				while (reader.Read())
				{
					CustomDataHolder dataItem = this.GetDataItemFromRecord(reader, batchDecryptor);
					Func<CustomDataHolder, bool> <>9__1;
					CustomDataHolderCollection customDataHolderCollection = customDataSet2.Data.FirstOrDefault<CustomDataHolderCollection>(delegate(CustomDataHolderCollection g)
					{
						IEnumerable<CustomDataHolder> datas = g.Datas;
						Func<CustomDataHolder, bool> func;
						if ((func = <>9__1) == null)
						{
							func = (<>9__1 = (CustomDataHolder h) => h.DataInstanceId == dataItem.DataInstanceId);
						}
						return datas.Any<CustomDataHolder>(func);
					});
					bool flag2 = customDataHolderCollection == null;
					if (flag2)
					{
						customDataSet2.Data.Add(new CustomDataHolderCollection
						{
							Datas = new List<CustomDataHolder> { dataItem }
						});
					}
					else
					{
						customDataHolderCollection.Datas.Add(dataItem);
					}
				}
				customDataSet = customDataSet2;
			}
			return customDataSet;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0004AC20 File Offset: 0x00048E20
		public CustomDataSet LoadPerStudentData(int personId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetParameter("@pid", DbType.Int32, personId),
				databaseLayer.GetParameter("@datainstanceids", DbType.String, string.Join<Guid>(",", dataInstanceIds))
			};
			CustomDataSet customDataSet;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader(QueryStorageCustomData.QS_LOAD_DATA_PER_STUDENT, array))
			{
				customDataSet = this.LoadData(dataReader, new CustomDataPerStudentContext
				{
					PersonId = personId
				}, databaseLayer.Encryption);
			}
			return customDataSet;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0004ACC8 File Offset: 0x00048EC8
		public CustomDataSet LoadPerSemesterData(int personId, int semesterId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetParameter("@pid", DbType.Int32, personId),
				databaseLayer.GetParameter("@semesterid", DbType.Int32, semesterId),
				databaseLayer.GetParameter("@datainstanceids", DbType.String, string.Join<Guid>(",", dataInstanceIds))
			};
			CustomDataSet customDataSet;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader(QueryStorageCustomData.QS_LOAD_DATA_PER_SEMESTER, array))
			{
				customDataSet = this.LoadData(dataReader, new CustomDataPerSemesterContext
				{
					PersonId = personId,
					SemesterId = semesterId
				}, databaseLayer.Encryption);
			}
			return customDataSet;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0004AD8C File Offset: 0x00048F8C
		public CustomDataSet LoadPerDateData(int personId, int customDataPerDateId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[]
			{
				databaseLayer.GetParameter("@pid", DbType.Int32, personId),
				databaseLayer.GetParameter("@perdateid", DbType.Int32, customDataPerDateId),
				databaseLayer.GetParameter("@datainstanceids", DbType.String, string.Join<Guid>(",", dataInstanceIds))
			};
			CustomDataSet customDataSet;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader(QueryStorageCustomData.QS_LOAD_DATA_PER_DATE, array))
			{
				customDataSet = this.LoadData(dataReader, new CustomDataPerDateContext
				{
					PersonId = personId,
					CustomDataPerDateId = customDataPerDateId
				}, databaseLayer.Encryption);
			}
			return customDataSet;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0004AE50 File Offset: 0x00049050
		private async Task WriteDataAsync(string query, CustomDataSerialized[] serializedDatas, params DbParameter[] contextParameters)
		{
			CustomDataDAO.<>c__DisplayClass14_0 CS$<>8__locals1 = new CustomDataDAO.<>c__DisplayClass14_0();
			CustomDataDAO.<>c__DisplayClass14_0 CS$<>8__locals2 = CS$<>8__locals1;
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			CS$<>8__locals2.db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			IBatchEncryptor batchEncryptor = CS$<>8__locals1.db.Encryption.GetBatchEncryptor();
			foreach (CustomDataSerialized serializedData in serializedDatas)
			{
				Func<DbParameter, DbParameter> func;
				if ((func = CS$<>8__locals1.<>9__0) == null)
				{
					func = (CS$<>8__locals1.<>9__0 = (DbParameter g) => CS$<>8__locals1.db.GetParameter(g.ParameterName, g.DbType, g.Value));
				}
				List<DbParameter> parameters = contextParameters.Select<DbParameter, DbParameter>(func).ToList<DbParameter>();
				List<DbParameter> list = parameters;
				DbParameter[] array2 = new DbParameter[4];
				array2[0] = CS$<>8__locals1.db.GetParameter("@datainstanceid", DbType.Guid, serializedData.DataInstanceId);
				array2[1] = CS$<>8__locals1.db.GetParameter("@datatypecode", DbType.Int32, ((int)serializedData.DataPrimitiveType).ToString());
				array2[2] = CS$<>8__locals1.db.GetParameter("@val", DbType.Binary, batchEncryptor.Encrypt(serializedData.DataValueXml));
				int num = 3;
				DatabaseLayer db = CS$<>8__locals1.db;
				string text = "@valjoinid";
				DbType dbType = DbType.Guid;
				Guid? dataValueJoinId = serializedData.DataValueJoinId;
				array2[num] = db.GetParameter(text, dbType, (dataValueJoinId != null) ? dataValueJoinId.GetValueOrDefault() : DBNull.Value);
				list.AddRange(array2);
				await CS$<>8__locals1.db.ExecuteNonQueryAsync(query, parameters.ToArray());
				parameters = null;
				serializedData = null;
			}
			CustomDataSerialized[] array = null;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0004AEAC File Offset: 0x000490AC
		public async Task WritePerStudentDataAsync(int personId, params CustomDataSerialized[] serializedDatas)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			await this.WriteDataAsync("IF EXISTS(SELECT dataid FROM CustomDataPerStudent WHERE personid=@pid AND datainstanceid=@datainstanceid)\r\n    UPDATE CustomDataPerStudent SET datatypecode=@datatypecode,datavalue=@val WHERE personid=@pid AND datainstanceid=@datainstanceid\r\nELSE\r\n    INSERT INTO CustomDataPerStudent (personid,datainstanceid,datatypecode,datavalue) VALUES (@pid,@datainstanceid,@datatypecode,@val)", serializedDatas, new DbParameter[] { db.GetParameter("@pid", DbType.Int32, personId) });
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0004AF00 File Offset: 0x00049100
		public async Task WritePerSemesterDataAsync(int personId, int semesterId, params CustomDataSerialized[] serializedDatas)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			await this.WriteDataAsync("IF EXISTS(SELECT dataid FROM CustomDataPerSemester WHERE personid=@pid AND semesterid=@semesterid AND datainstanceid=@datainstanceid)\r\n    UPDATE CustomDataPerSemester SET datatypecode=@datatypecode,datavalue=@val WHERE personid=@pid AND semesterid=@semesterid AND datainstanceid=@datainstanceid\r\nELSE\r\n    INSERT INTO CustomDataPerSemester (personid,semesterid,datainstanceid,datatypecode,datavalue) VALUES (@pid,@semesterid,@datainstanceid,@datatypecode,@val)", serializedDatas, new DbParameter[]
			{
				db.GetParameter("@pid", DbType.Int32, personId),
				db.GetParameter("@semesterid", DbType.Int32, semesterId)
			});
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0004AF5C File Offset: 0x0004915C
		public async Task WritePerDateDataAsync(int personId, int perDateId, params CustomDataSerialized[] serializedDatas)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			await this.WriteDataAsync("IF EXISTS(SELECT dataid FROM CustomDataPerDate WHERE personid=@pid AND perdateid=@perdateid AND datainstanceid=@datainstanceid)\r\n    UPDATE CustomDataPerDate SET datatypecode=@datatypecode,datavalue=@val WHERE personid=@pid AND perdateid=@perdateid AND datainstanceid=@datainstanceid\r\nELSE\r\n    INSERT INTO CustomDataPerDate (personid,perdateid,datainstanceid,datatypecode,datavalue) VALUES (@pid,@perdateid,@datainstanceid,@datatypecode,@val)", serializedDatas, new DbParameter[]
			{
				db.GetParameter("@pid", DbType.Int32, personId),
				db.GetParameter("@perdateid", DbType.Int32, perDateId)
			});
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0004AFB8 File Offset: 0x000491B8
		public async Task ClearPerStudentDataAsync(int personId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			foreach (Guid dataInstanceId in dataInstanceIds)
			{
				DbParameter[] parameters = new DbParameter[]
				{
					db.GetParameter("@pid", DbType.Int32, personId),
					db.GetParameter("@datainstanceid", DbType.Guid, dataInstanceId)
				};
				await db.ExecuteNonQueryAsync("DELETE FROM CustomDataPerStudent WHERE personid=@pid AND datainstanceid=@datainstanceid", parameters);
				parameters = null;
				dataInstanceId = default(Guid);
			}
			Guid[] array = null;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0004B00C File Offset: 0x0004920C
		public async Task ClearPerSemesterDataAsync(int personId, int semesterId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			foreach (Guid dataInstanceId in dataInstanceIds)
			{
				DbParameter[] parameters = new DbParameter[]
				{
					db.GetParameter("@pid", DbType.Int32, personId),
					db.GetParameter("@semesterid", DbType.Int32, semesterId),
					db.GetParameter("@datainstanceid", DbType.Guid, dataInstanceId)
				};
				await db.ExecuteNonQueryAsync("DELETE FROM CustomDataPerSemester WHERE personid=@pid AND semesterid=@semesterid AND datainstanceid=@datainstanceid", parameters);
				parameters = null;
				dataInstanceId = default(Guid);
			}
			Guid[] array = null;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0004B068 File Offset: 0x00049268
		public async Task ClearPerDateDataAsync(int personId, int perDateId, params Guid[] dataInstanceIds)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			foreach (Guid dataInstanceId in dataInstanceIds)
			{
				DbParameter[] parameters = new DbParameter[]
				{
					db.GetParameter("@pid", DbType.Int32, personId),
					db.GetParameter("@perdateid", DbType.Int32, perDateId),
					db.GetParameter("@datainstanceid", DbType.Guid, dataInstanceId)
				};
				await db.ExecuteNonQueryAsync("DELETE FROM CustomDataPerDate WHERE personid=@pid AND perdateid=@perdateid AND datainstanceid=@datainstanceid", parameters);
				parameters = null;
				dataInstanceId = default(Guid);
			}
			Guid[] array = null;
		}
	}
}
