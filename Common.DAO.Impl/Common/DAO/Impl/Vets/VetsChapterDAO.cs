using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using ClockWorkLogger;
using Databases;
using TechnoPro.Common.DAO.Vets;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Vets;

namespace TechnoPro.Common.DAO.Impl.Vets
{
	// Token: 0x02000021 RID: 33
	public class VetsChapterDAO : IVetsChapterDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x0000649A File Offset: 0x0000469A
		public VetsChapterDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000064AC File Offset: 0x000046AC
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000064B4 File Offset: 0x000046B4
		public OperationContext OpContext { get; set; }

		// Token: 0x060000D4 RID: 212 RVA: 0x000064C0 File Offset: 0x000046C0
		public static VetsChapter GetChapterFromRecord(IDataRecord record)
		{
			bool flag = record == null || record["ChapterId"] is DBNull;
			VetsChapter vetsChapter;
			if (flag)
			{
				vetsChapter = null;
			}
			else
			{
				vetsChapter = new VetsChapter
				{
					ChapterId = (Guid)record["ChapterId"],
					ChapterTitle = record["ChapterTitle"].ToString().Trim(),
					ChapterDescription = record["ChapterDescription"].ToString().Trim(),
					IsDisabled = (!(record["IsDisabled"] is DBNull) && (bool)record["IsDisabled"]),
					AssociatedFormId = ((record["ChapterFormId"] is DBNull) ? Guid.Empty : ((Guid)record["ChapterFormId"])),
					OrderNum = ((record["OrderNum"] is DBNull) ? 0 : ((int)record["OrderNum"]))
				};
			}
			return vetsChapter;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000065D4 File Offset: 0x000047D4
		public async Task<bool> DeleteChapterAsync(Guid chapterId)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[] { db.GetParameter("@id", DbType.Guid, chapterId) };
			try
			{
				object obj2 = await db.ExecuteScalarAsync("IF NOT EXISTS(SELECT TOP 1 ChapterId FROM VetsBenefitApplication WHERE ChapterId=@id) \r\n    DELETE FROM VetsChapter WHERE ChapterId=@id\r\nSELECT COUNT(ChapterId) AS ct FROM VetsChapter WHERE ChapterId=@id", parameters);
				object obj = obj2;
				obj2 = null;
				int ct = (int)obj;
				return ct < 1;
			}
			catch (Exception ex)
			{
				CWLogger.Logger.Error("VetsChapterDAO:DeleteChapterAsync:Couldn't delete chapter:chapterId={0}:err={1}", chapterId.ToString(), ex.ToString());
			}
			return false;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006620 File Offset: 0x00004820
		public async Task ChangeChapterDisabled(Guid chapterId, bool newIsDisabled)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@id", DbType.Guid, chapterId),
				db.GetParameter("@disabled", DbType.Boolean, newIsDisabled)
			};
			await db.ExecuteNonQueryAsync("UPDATE VetsChapter SET IsDisabled=@disabled WHERE ChapterId=@id", parameters);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006674 File Offset: 0x00004874
		public async Task UpdateChapterAsync(VetsChapter chapter)
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@id", DbType.Guid, chapter.ChapterId),
				db.GetParameter("@title", DbType.String, chapter.ChapterTitle ?? ""),
				db.GetParameter("@description", DbType.String, chapter.ChapterDescription ?? ""),
				db.GetParameter("@formid", DbType.Guid, chapter.AssociatedFormId),
				db.GetParameter("@disabled", DbType.Boolean, chapter.IsDisabled),
				db.GetParameter("@ordernum", DbType.Int32, chapter.OrderNum)
			};
			await db.ExecuteNonQueryAsync("UPDATE VetsChapter SET IsDisabled=@disabled,ChapterTitle=@title,ChapterDescription=@description,ChapterFormId=@formid,OrderNum=@ordernum WHERE ChapterId=@id", parameters);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000066C0 File Offset: 0x000048C0
		public async Task<Guid> CreateChapterAsync(VetsChapter chapter)
		{
			chapter.ChapterId = Guid.NewGuid();
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbParameter[] parameters = new DbParameter[]
			{
				db.GetParameter("@id", DbType.Guid, chapter.ChapterId),
				db.GetParameter("@title", DbType.String, chapter.ChapterTitle ?? ""),
				db.GetParameter("@description", DbType.String, chapter.ChapterDescription ?? ""),
				db.GetParameter("@formid", DbType.Guid, chapter.AssociatedFormId),
				db.GetParameter("@disabled", DbType.Boolean, chapter.IsDisabled),
				db.GetParameter("@ordernum", DbType.Int32, chapter.OrderNum)
			};
			await db.ExecuteNonQueryAsync("INSERT INTO VetsChapter (ChapterId,ChapterTitle,ChapterDescription,ChapterFormId,IsDisabled,OrderNum) VALUES (@id,@title,@description,@formid,@disabled,@ordernum)", parameters);
			return chapter.ChapterId;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000670C File Offset: 0x0000490C
		public async Task<IList<VetsChapter>> GetChaptersAsync()
		{
			DatabaseLayer db = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			DbDataReader dbDataReader = await db.ExecuteQueryReaderAsync("SELECT ChapterId,ChapterTitle,ChapterDescription,ChapterFormId,IsDisabled,OrderNum FROM VetsChapter WHERE IsDisabled=0 ORDER BY OrderNum");
			DbDataReader reader = dbDataReader;
			dbDataReader = null;
			IList<VetsChapter> list;
			try
			{
				if (reader == null)
				{
					list = null;
				}
				else
				{
					List<VetsChapter> items = new List<VetsChapter>();
					while (await reader.ReadAsync())
					{
						VetsChapter item = VetsChapterDAO.GetChapterFromRecord(reader);
						if (item != null)
						{
							items.Add(item);
						}
						item = null;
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

		// Token: 0x060000DA RID: 218 RVA: 0x00006750 File Offset: 0x00004950
		public IList<VetsChapter> GetChapters()
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, this.OpContext.TenantId);
			IList<VetsChapter> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT ChapterId,ChapterTitle,ChapterDescription,ChapterFormId,IsDisabled,OrderNum FROM VetsChapter WHERE IsDisabled=0 ORDER BY OrderNum"))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<VetsChapter> list2 = new List<VetsChapter>();
					while (dataReader.Read())
					{
						VetsChapter chapterFromRecord = VetsChapterDAO.GetChapterFromRecord(dataReader);
						bool flag2 = chapterFromRecord != null;
						if (flag2)
						{
							list2.Add(chapterFromRecord);
						}
					}
					list = list2;
				}
			}
			return list;
		}
	}
}
