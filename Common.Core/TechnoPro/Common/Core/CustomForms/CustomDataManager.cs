using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.Common.Converter.CustomForms;
using TechnoPro.Common.DAO.CustomForms;
using TechnoPro.Common.DAO.Impl.CustomForms;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.ICore.FileStorages;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CustomForms.Data;
using TechnoPro.Common.Public.Entities.CustomForms.Data.Context;
using TechnoPro.Common.Public.Entities.CustomForms.Data.DataHolders;
using TechnoPro.Common.Public.Entities.FileStorage;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.Core.CustomForms
{
	// Token: 0x02000114 RID: 276
	public class CustomDataManager : ICustomDataManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000BA2 RID: 2978 RVA: 0x00052D83 File Offset: 0x00050F83
		public CustomDataManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00052D95 File Offset: 0x00050F95
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x00052D9D File Offset: 0x00050F9D
		public OperationContext OpContext { get; set; }

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00052DA8 File Offset: 0x00050FA8
		public async Task<CustomDataSet> LoadDataAsync(CustomDataContext context, params Guid[] dataInstanceIds)
		{
			ICustomDataDAO dao = new CustomDataDAO(this.OpContext);
			CustomDataPerStudentContext perStudentContext = context as CustomDataPerStudentContext;
			bool flag = perStudentContext != null;
			CustomDataSet customDataSet2;
			if (flag)
			{
				CustomDataSet customDataSet = await dao.LoadPerStudentDataAsync(perStudentContext.PersonId, dataInstanceIds);
				customDataSet2 = customDataSet;
			}
			else
			{
				CustomDataPerDateContext perDateContext = context as CustomDataPerDateContext;
				if (perDateContext != null)
				{
					CustomDataSet customDataSet3 = await dao.LoadPerDateDataAsync(perDateContext.PersonId, perDateContext.CustomDataPerDateId, dataInstanceIds);
					customDataSet2 = customDataSet3;
				}
				else
				{
					CustomDataPerSemesterContext perSemesterContext = context as CustomDataPerSemesterContext;
					if (perSemesterContext == null)
					{
						throw new NotImplementedException();
					}
					CustomDataSet customDataSet4 = await dao.LoadPerSemesterDataAsync(perSemesterContext.PersonId, perSemesterContext.SemesterId, dataInstanceIds);
					customDataSet2 = customDataSet4;
				}
			}
			return customDataSet2;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00052DFC File Offset: 0x00050FFC
		public CustomDataSet LoadData(CustomDataContext context, params Guid[] dataInstanceIds)
		{
			ICustomDataDAO customDataDAO = new CustomDataDAO(this.OpContext);
			CustomDataPerStudentContext customDataPerStudentContext = context as CustomDataPerStudentContext;
			bool flag = customDataPerStudentContext != null;
			CustomDataSet customDataSet;
			if (flag)
			{
				customDataSet = customDataDAO.LoadPerStudentData(customDataPerStudentContext.PersonId, dataInstanceIds);
			}
			else
			{
				CustomDataPerDateContext customDataPerDateContext = context as CustomDataPerDateContext;
				bool flag2 = customDataPerDateContext != null;
				if (flag2)
				{
					customDataSet = customDataDAO.LoadPerDateData(customDataPerDateContext.PersonId, customDataPerDateContext.CustomDataPerDateId, dataInstanceIds);
				}
				else
				{
					CustomDataPerSemesterContext customDataPerSemesterContext = context as CustomDataPerSemesterContext;
					bool flag3 = customDataPerSemesterContext != null;
					if (!flag3)
					{
						throw new NotImplementedException();
					}
					customDataSet = customDataDAO.LoadPerSemesterData(customDataPerSemesterContext.PersonId, customDataPerSemesterContext.SemesterId, dataInstanceIds);
				}
			}
			return customDataSet;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00052E90 File Offset: 0x00051090
		public async Task SaveCustomFormsDataAsync(CustomDataSet dataSet, params Guid[] dataInstanceIds)
		{
			ICustomDataDAO dao = new CustomDataDAO(this.OpContext);
			List<CustomDataFile> fileDataItems = (from h in dataSet.Data.SelectMany<CustomDataHolderCollection, CustomDataHolder>((CustomDataHolderCollection g) => g.Datas)
				where h.DataType == eCustomDataPrimitiveType.File
				select h into m
				select m as CustomDataFile into n
				where n != null
				select n).ToList<CustomDataFile>();
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = this.OpContext;
			Task.WaitAll(fileDataItems.Select<CustomDataFile, Task>((CustomDataFile dataFile) => filesStorageManager.MoveTempFileToPersistentStorageAsync(new FileIdentifier
			{
				FileUniqueId = dataFile.FileId,
				Source = eFileSource.CustomForms_Files
			})).ToArray<Task>());
			List<CustomDataSerialized> serializedDatas = new List<CustomDataSerialized>();
			foreach (CustomDataHolderCollection dataHolderCollection in dataSet.Data)
			{
				CustomDataHolderCollection customDataHolderCollection = dataHolderCollection;
				bool flag = ((customDataHolderCollection != null) ? customDataHolderCollection.Datas : null) == null;
				if (!flag)
				{
					foreach (CustomDataHolder data in dataHolderCollection.Datas)
					{
						CustomDataSerialized serializedData = data.SerializeCustomData();
						bool flag2 = serializedData == null;
						if (!flag2)
						{
							serializedDatas.Add(serializedData);
							serializedData = null;
							data = null;
						}
					}
					IEnumerator<CustomDataHolder> enumerator2 = null;
					dataHolderCollection = null;
				}
			}
			IEnumerator<CustomDataHolderCollection> enumerator = null;
			CustomDataContext context = dataSet.Context;
			Guid[] emptyDataInstanceIds = dataInstanceIds.Where<Guid>((Guid g) => serializedDatas.All<CustomDataSerialized>((CustomDataSerialized h) => h.DataInstanceId != g)).ToArray<Guid>();
			CustomDataPerStudentContext perStudentContext = context as CustomDataPerStudentContext;
			bool flag3 = perStudentContext != null;
			if (flag3)
			{
				await dao.ClearPerStudentDataAsync(perStudentContext.PersonId, emptyDataInstanceIds);
				await dao.WritePerStudentDataAsync(perStudentContext.PersonId, serializedDatas.ToArray());
			}
			else
			{
				CustomDataPerSemesterContext perSemesterContext = context as CustomDataPerSemesterContext;
				if (perSemesterContext != null)
				{
					await dao.ClearPerSemesterDataAsync(perSemesterContext.PersonId, perSemesterContext.SemesterId, emptyDataInstanceIds);
					await dao.WritePerSemesterDataAsync(perSemesterContext.PersonId, perSemesterContext.SemesterId, serializedDatas.ToArray());
				}
				else
				{
					CustomDataPerDateContext perDateContext = context as CustomDataPerDateContext;
					if (perDateContext == null)
					{
						throw new NotImplementedException();
					}
					await dao.ClearPerDateDataAsync(perDateContext.PersonId, perDateContext.CustomDataPerDateId, emptyDataInstanceIds);
					await dao.WritePerDateDataAsync(perDateContext.PersonId, perDateContext.CustomDataPerDateId, serializedDatas.ToArray());
				}
			}
		}
	}
}
