using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.Common.Core.DynamicForms;
using TechnoPro.Common.Core.People;
using TechnoPro.Common.Core.Settings;
using TechnoPro.Common.DAO.DynamicForms.Legacy;
using TechnoPro.Common.DAO.Impl.DynamicForms.Legacy;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.ICore.People;
using TechnoPro.Common.ICore.Settings;
using TechnoPro.Common.ICore.StudentFiles;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Adapters;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.Files;
using TechnoPro.Common.Public.Entities.OperationContexts;
using TechnoPro.Common.Public.Entities.Settings;
using TechnoPro.Common.Public.Entities.StudentFiles;

namespace TechnoPro.Common.Core.StudentFiles
{
	// Token: 0x0200003A RID: 58
	public class StudentFilesCategoryManager : IStudentFilesCategoryManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000257 RID: 599 RVA: 0x0000C6C2 File Offset: 0x0000A8C2
		public StudentFilesCategoryManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000C6D4 File Offset: 0x0000A8D4
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		public OperationContext OpContext { get; set; }

		// Token: 0x0600025A RID: 602 RVA: 0x0000C6E8 File Offset: 0x0000A8E8
		private StudentFileCategory[] GetStudentFileCategories()
		{
			IWebSettingManager webSettingManager = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			string settingValue = webSettingManager.GetSettingValue<string>(Setting.STUDENTFILES_FilesToShow);
			StudentFileCategory[] array = settingValue.ConvertXmlToStudentFileCategories();
			StudentFileCategory[] array2;
			if (array == null)
			{
				array2 = null;
			}
			else
			{
				array2 = array.Where<StudentFileCategory>((StudentFileCategory g) => !g.IsDisabled).ToArray<StudentFileCategory>();
			}
			return array2;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000C750 File Offset: 0x0000A950
		public StudentFileCategoryFileDescriptionsWithColData[] LoadStudentFileDescriptions(int studentPersonId)
		{
			StudentFileCategory[] studentFileCategories = this.GetStudentFileCategories();
			bool flag = studentFileCategories == null || studentFileCategories.Length < 1;
			StudentFileCategoryFileDescriptionsWithColData[] array;
			if (flag)
			{
				array = new StudentFileCategoryFileDescriptionsWithColData[0];
			}
			else
			{
				IDynamicFileStorageManager dfm = new DynamicFileStorageManager(this.OpContext);
				array = studentFileCategories.Select<StudentFileCategory, StudentFileCategoryFileDescriptionsWithColData>(delegate(StudentFileCategory fileCategory)
				{
					StudentFileCategoryField[] fields = fileCategory.Fields;
					List<StudentFileCategoryField> list;
					if (fields == null)
					{
						list = null;
					}
					else
					{
						list = fields.Where<StudentFileCategoryField>((StudentFileCategoryField g) => g.FieldType == eStudentFileCategoryFieldType.FileListControl && g.FormType == eStudentFileCategoryFormType.PerStudent).ToList<StudentFileCategoryField>();
					}
					List<StudentFileCategoryField> list2 = list;
					StudentFileCategoryField[] fields2 = fileCategory.Fields;
					List<StudentFileCategoryField> list3;
					if (fields2 == null)
					{
						list3 = null;
					}
					else
					{
						list3 = fields2.Where<StudentFileCategoryField>((StudentFileCategoryField g) => g.FieldType == eStudentFileCategoryFieldType.SingleFileControl && g.FormType == eStudentFileCategoryFormType.PerStudent).ToList<StudentFileCategoryField>();
					}
					List<StudentFileCategoryField> list4 = list3;
					IList<DynamicFileDescriptionWithColData> list5 = StudentFilesCategoryManager.LoadFileDescriptions(list4, studentPersonId, new Func<int, int[], IList<DynamicFileDescriptionWithColData>>(dfm.LoadPerStudentSingleFileDescriptionsByStudentAndControls<DynamicFileDescriptionWithColData>));
					IList<DynamicFileDescriptionWithColData> list6 = StudentFilesCategoryManager.LoadFileDescriptions(list2, studentPersonId, new Func<int, int[], IList<DynamicFileDescriptionWithColData>>(dfm.LoadPerStudentFileListFileDescriptionsWithColDataByStudentAndControls));
					List<DynamicFileDescriptionWithColData> list7 = new List<DynamicFileDescriptionWithColData>();
					bool flag2 = list5 != null && list5.Count > 0;
					if (flag2)
					{
						list7.AddRange(list5);
					}
					bool flag3 = list6 != null && list6.Count > 0;
					if (flag3)
					{
						list7.AddRange(list6);
					}
					return new StudentFileCategoryFileDescriptionsWithColData
					{
						StudentFileCategoryTitle = fileCategory.Title,
						FileDescriptions = list7
					};
				}).ToArray<StudentFileCategoryFileDescriptionsWithColData>();
			}
			return array;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000C7B8 File Offset: 0x0000A9B8
		private static IList<DynamicFileDescriptionWithColData> LoadFileDescriptions(List<StudentFileCategoryField> fields, int studentPersonId, Func<int, int[], IList<DynamicFileDescriptionWithColData>> loadFunc)
		{
			List<StudentFileCategoryField> fields2 = fields;
			int[] array;
			if (fields2 == null)
			{
				array = null;
			}
			else
			{
				array = (from g in fields2
					select g.ControlId into h
					where h > 0
					select h).Distinct<int>().ToArray<int>();
			}
			int[] array2 = array ?? new int[0];
			bool flag = array2.Length < 1;
			IList<DynamicFileDescriptionWithColData> list;
			if (flag)
			{
				list = new List<DynamicFileDescriptionWithColData>();
			}
			else
			{
				IList<DynamicFileDescriptionWithColData> list2 = loadFunc(studentPersonId, array2) ?? new List<DynamicFileDescriptionWithColData>();
				list = list2.Where<DynamicFileDescriptionWithColData>(delegate(DynamicFileDescriptionWithColData item)
				{
					List<StudentFileCategoryField> fields3 = fields;
					StudentFileCategoryField studentFileCategoryField = ((fields3 != null) ? fields3.FirstOrDefault<StudentFileCategoryField>((StudentFileCategoryField g) => g.ControlId == item.ControlId) : null);
					string text = ((studentFileCategoryField != null) ? studentFileCategoryField.FilenameFilter : null);
					return string.IsNullOrEmpty(text) || (item.Filename ?? "").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
				}).ToList<DynamicFileDescriptionWithColData>();
			}
			return list;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C880 File Offset: 0x0000AA80
		private static async Task<IList<DynamicFileDescriptionWithColData>> LoadFileDescriptionsAsync(List<StudentFileCategoryField> fields, int studentPersonId, Func<int, int[], Task<IList<DynamicFileDescriptionWithColData>>> loadFunc)
		{
			List<StudentFileCategoryField> fields2 = fields;
			int[] array;
			if (fields2 == null)
			{
				array = null;
			}
			else
			{
				array = (from g in fields2
					select g.ControlId into h
					where h > 0
					select h).Distinct<int>().ToArray<int>();
			}
			int[] cids = array ?? new int[0];
			bool flag = cids.Length < 1;
			IList<DynamicFileDescriptionWithColData> list;
			if (flag)
			{
				list = new List<DynamicFileDescriptionWithColData>();
			}
			else
			{
				IList<DynamicFileDescriptionWithColData> list2 = await loadFunc(studentPersonId, cids);
				IList<DynamicFileDescriptionWithColData> items = list2 ?? new List<DynamicFileDescriptionWithColData>();
				list2 = null;
				list = items.Where<DynamicFileDescriptionWithColData>(delegate(DynamicFileDescriptionWithColData item)
				{
					List<StudentFileCategoryField> fields3 = fields;
					StudentFileCategoryField studentFileCategoryField = ((fields3 != null) ? fields3.FirstOrDefault<StudentFileCategoryField>((StudentFileCategoryField g) => g.ControlId == item.ControlId) : null);
					string text = ((studentFileCategoryField != null) ? studentFileCategoryField.FilenameFilter : null);
					return string.IsNullOrEmpty(text) || (item.Filename ?? "").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
				}).ToList<DynamicFileDescriptionWithColData>();
			}
			return list;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C8D4 File Offset: 0x0000AAD4
		public async Task<StudentFileCategoryFileDescriptionsWithColData[]> LoadStudentFileDescriptionsAsync(int studentPersonId)
		{
			StudentFileCategory[] fileCategories = this.GetStudentFileCategories();
			bool flag = fileCategories == null || fileCategories.Length < 1;
			StudentFileCategoryFileDescriptionsWithColData[] array;
			if (flag)
			{
				array = new StudentFileCategoryFileDescriptionsWithColData[0];
			}
			else
			{
				IDynamicFileStorageManager dfm = new DynamicFileStorageManager(this.OpContext);
				Task<StudentFileCategoryFileDescriptionsWithColData>[] tasks = fileCategories.Select<StudentFileCategory, Task<StudentFileCategoryFileDescriptionsWithColData>>((StudentFileCategory fileCategory) => Task.Run<StudentFileCategoryFileDescriptionsWithColData>(async delegate
				{
					StudentFileCategoryField[] fields = fileCategory.Fields;
					List<StudentFileCategoryField> list2;
					if (fields == null)
					{
						list2 = null;
					}
					else
					{
						list2 = fields.Where<StudentFileCategoryField>((StudentFileCategoryField g) => g.FieldType == eStudentFileCategoryFieldType.FileListControl && g.FormType == eStudentFileCategoryFormType.PerStudent).ToList<StudentFileCategoryField>();
					}
					List<StudentFileCategoryField> perStudentFileListFields = list2;
					StudentFileCategoryField[] fields2 = fileCategory.Fields;
					List<StudentFileCategoryField> list3;
					if (fields2 == null)
					{
						list3 = null;
					}
					else
					{
						list3 = fields2.Where<StudentFileCategoryField>((StudentFileCategoryField g) => g.FieldType == eStudentFileCategoryFieldType.SingleFileControl && g.FormType == eStudentFileCategoryFormType.PerStudent).ToList<StudentFileCategoryField>();
					}
					List<StudentFileCategoryField> perStudentSingleFileFields = list3;
					IList<DynamicFileDescriptionWithColData> list4 = await StudentFilesCategoryManager.LoadFileDescriptionsAsync(perStudentSingleFileFields, studentPersonId, new Func<int, int[], Task<IList<DynamicFileDescriptionWithColData>>>(dfm.LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync<DynamicFileDescriptionWithColData>));
					IList<DynamicFileDescriptionWithColData> itemsSingleFile = list4;
					list4 = null;
					IList<DynamicFileDescriptionWithColData> list5 = await StudentFilesCategoryManager.LoadFileDescriptionsAsync(perStudentFileListFields, studentPersonId, new Func<int, int[], Task<IList<DynamicFileDescriptionWithColData>>>(dfm.LoadPerStudentFileListFileDescriptionsWithColDataByStudentAndControlsAsync));
					IList<DynamicFileDescriptionWithColData> itemsFileList = list5;
					list5 = null;
					List<DynamicFileDescriptionWithColData> fileDescriptions = new List<DynamicFileDescriptionWithColData>();
					if (itemsSingleFile != null && itemsSingleFile.Count > 0)
					{
						fileDescriptions.AddRange(itemsSingleFile);
					}
					if (itemsFileList != null && itemsFileList.Count > 0)
					{
						fileDescriptions.AddRange(itemsFileList);
					}
					return new StudentFileCategoryFileDescriptionsWithColData
					{
						StudentFileCategoryTitle = fileCategory.Title,
						FileDescriptions = fileDescriptions
					};
				})).ToArray<Task<StudentFileCategoryFileDescriptionsWithColData>>();
				StudentFileCategoryFileDescriptionsWithColData[] array2 = await Task.WhenAll<StudentFileCategoryFileDescriptionsWithColData>(tasks);
				StudentFileCategoryFileDescriptionsWithColData[] items = array2;
				array2 = null;
				if (items == null)
				{
					array = items;
				}
				else
				{
					foreach (StudentFileCategoryFileDescriptionsWithColData item in items)
					{
						if (item.FileDescriptions != null)
						{
							List<DynamicFileDescriptionWithColData> list = item.FileDescriptions.ToList<DynamicFileDescriptionWithColData>();
							list.Sort((DynamicFileDescriptionWithColData g1, DynamicFileDescriptionWithColData g2) => ((g2.DateUploaded != null) ? g2.DateUploaded.Value : DateTime.MinValue).CompareTo((g1.DateUploaded != null) ? g1.DateUploaded.Value : DateTime.MinValue));
							item.FileDescriptions = list;
							list = null;
							item = null;
						}
					}
					StudentFileCategoryFileDescriptionsWithColData[] array3 = null;
					array = items;
				}
			}
			return array;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C920 File Offset: 0x0000AB20
		public async Task<int> UploadStudentFileAsync(string StudentComment, BinaryFile File)
		{
			int studentPersonId = this.OpContext.WhoAmI;
			IStudentManagementManager smm = new StudentManagementManager(this.OpContext);
			string snum = smm.LoadStudentNumber(studentPersonId);
			string filename = (File.FileName ?? "").Trim();
			string filenameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
			string ext = Path.GetExtension(filename);
			File.FileName = filenameWithoutExtension + "_" + snum + ext;
			DynamicDataContext context = new DynamicDataContext
			{
				PrimaryId = studentPersonId
			};
			IWebSettingManager wsm = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int cid = wsm.GetSettingValue<int>(Setting.STUDENTFILES_FileUploadControlId);
			IDynamicFileStorageManager dfm = new DynamicFileStorageManager(this.OpContext);
			int num = await dfm.AddFileAsync(cid, context, eDynamicFormType.PerStudent, "", StudentComment, File, 2000);
			int res = num;
			ILegacyDynamicFieldSaveLoadDAO saveLoadDao = new LegacyDynamicFieldSaveLoadDAO(this.OpContext);
			await saveLoadDao.UpdateStudentFileUploadStatusMarkersAsync(cid, new Dictionary<int, bool> { { context.PrimaryId, true } });
			return res;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000C974 File Offset: 0x0000AB74
		public int UploadStudentFile(string StudentComment, BinaryFile File)
		{
			int whoAmI = this.OpContext.WhoAmI;
			IStudentManagementManager studentManagementManager = new StudentManagementManager(this.OpContext);
			string text = studentManagementManager.LoadStudentNumber(whoAmI);
			string text2 = (File.FileName ?? "").Trim();
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
			string extension = Path.GetExtension(text2);
			File.FileName = fileNameWithoutExtension + "_" + text + extension;
			DynamicDataContext dynamicDataContext = new DynamicDataContext
			{
				PrimaryId = whoAmI
			};
			IWebSettingManager webSettingManager = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int settingValue = webSettingManager.GetSettingValue<int>(Setting.STUDENTFILES_FileUploadControlId);
			IDynamicFileStorageManager dynamicFileStorageManager = new DynamicFileStorageManager(this.OpContext);
			int num = dynamicFileStorageManager.AddFile(settingValue, dynamicDataContext, eDynamicFormType.PerStudent, "", StudentComment, File, 2000);
			ILegacyDynamicFieldSaveLoadDAO legacyDynamicFieldSaveLoadDAO = new LegacyDynamicFieldSaveLoadDAO(this.OpContext);
			legacyDynamicFieldSaveLoadDAO.UpdateStudentFileUploadStatusMarkers(settingValue, new Dictionary<int, bool> { { dynamicDataContext.PrimaryId, true } });
			return num;
		}
	}
}
