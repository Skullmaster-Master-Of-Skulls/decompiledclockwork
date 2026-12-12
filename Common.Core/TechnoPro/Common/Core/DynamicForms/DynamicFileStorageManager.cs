using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TechnoPro.Common.Core.People;
using TechnoPro.Common.DAO.DynamicForms;
using TechnoPro.Common.DAO.Impl.DynamicForms;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.ICore.People;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.DynamicForms.DynamicLists;
using TechnoPro.Common.Public.Entities.Files;
using TechnoPro.Common.Public.Entities.People;

namespace TechnoPro.Common.Core.DynamicForms
{
	// Token: 0x020000FE RID: 254
	public class DynamicFileStorageManager : IDynamicFileStorageManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x000425C4 File Offset: 0x000407C4
		private IDynamicDataManager dynamicDataManager
		{
			get
			{
				IDynamicDataManager dynamicDataManager;
				if ((dynamicDataManager = this._dynamicDataManager) == null)
				{
					dynamicDataManager = (this._dynamicDataManager = new DynamicDataManager(this.OpContext));
				}
				return dynamicDataManager;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000425F0 File Offset: 0x000407F0
		private IDynamicFieldManager dynamicFieldManager
		{
			get
			{
				IDynamicFieldManager dynamicFieldManager;
				if ((dynamicFieldManager = this._dynamicFieldManager) == null)
				{
					dynamicFieldManager = (this._dynamicFieldManager = new DynamicFieldManager(this.OpContext));
				}
				return dynamicFieldManager;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0004261B File Offset: 0x0004081B
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x00042623 File Offset: 0x00040823
		public OperationContext OpContext { get; set; }

		// Token: 0x06000A47 RID: 2631 RVA: 0x0004262C File Offset: 0x0004082C
		public DynamicFileStorageManager(OperationContext opContext)
		{
			this.OpContext = opContext;
			this.dao = new DynamicFileStorageDAO(opContext);
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0004264C File Offset: 0x0004084C
		private DynamicListTable LoadEmptyTable(int ControlId)
		{
			DynamicField dynamicField = this.dynamicFieldManager.LoadFieldByControlId(ControlId);
			IList<DynamicListColumn> list = this.LoadColumnsByControlId(dynamicField);
			return new DynamicListTable
			{
				Columns = list,
				Field = dynamicField,
				Rows = new List<DynamicListRow>()
			};
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00042694 File Offset: 0x00040894
		private IList<DynamicListRow> GetRowsFromDataItem(DynamicData dataItem, bool LoadFileContents = false)
		{
			string text = dataItem.Value.ToString();
			List<string[]> list = DynamicDataManager.DecodeDocumentsList(text);
			List<DynamicListRow> list2 = new List<DynamicListRow>();
			foreach (string[] array in list)
			{
				bool flag = array != null && array.Length != 0;
				if (flag)
				{
					string text2 = "";
					string text3 = "";
					byte[] array2 = null;
					int num = 0;
					string text4 = array[array.Length - 1] ?? "";
					bool flag2 = !string.IsNullOrEmpty(text4);
					if (flag2)
					{
						int num2 = text4.LastIndexOf(':');
						bool flag3 = num2 > 0;
						if (flag3)
						{
							text2 = Path.GetFileName(text4.Substring(0, num2));
							string text5 = text4.Substring(num2 + 1);
							int num3;
							bool flag4 = int.TryParse(text5, out num3) && num3 > 0;
							if (flag4)
							{
								num = num3;
								if (LoadFileContents)
								{
									DynamicFile dynamicFile = this.LoadDynamicFileById(num, true);
									bool flag5 = dynamicFile != null;
									if (flag5)
									{
										array2 = dynamicFile.FileContents.ByteArray;
									}
								}
							}
						}
						else
						{
							text2 = Path.GetFileName(text4);
						}
					}
					bool flag6 = array.Length > 1;
					if (flag6)
					{
						text3 = array[array.Length - 2] ?? "";
					}
					DynamicListRow dynamicListRow = new DynamicListRow
					{
						File = new BinaryFile
						{
							FileName = text2,
							ByteArray = array2
						},
						CellValues = array.ToList<string>(),
						Date = text3,
						FileId = num
					};
					list2.Add(dynamicListRow);
				}
			}
			return list2;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00042864 File Offset: 0x00040A64
		public DynamicFile LoadDynamicFileById(int FileId, bool LoadFileContents)
		{
			return this.dao.LoadDynamicFileById(FileId, LoadFileContents);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00042884 File Offset: 0x00040A84
		public DynamicListTable LoadFilesByStudent(int PersonId, int ControlId, bool LoadFileContents, eDynamicFormType DataType)
		{
			DynamicListTable dynamicListTable = this.LoadEmptyTable(ControlId);
			DynamicDataContext dynamicDataContext = new DynamicDataContext
			{
				PrimaryId = PersonId
			};
			List<DynamicData> list = this.dynamicDataManager.LoadDataByFields(dynamicDataContext, new List<int> { ControlId }, DataType);
			bool flag = list == null || list.Count < 1 || list[0].Value == null;
			DynamicListTable dynamicListTable2;
			if (flag)
			{
				dynamicListTable2 = dynamicListTable;
			}
			else
			{
				DynamicData dynamicData = list[0];
				dynamicListTable.Rows = this.GetRowsFromDataItem(dynamicData, false);
				dynamicListTable2 = dynamicListTable;
			}
			return dynamicListTable2;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0004290C File Offset: 0x00040B0C
		public IDictionary<int, DynamicListTable> LoadPerStudentFilesByStudents(int ControlId, params int[] PersonIds)
		{
			DynamicListTable dynamicListTable = this.LoadEmptyTable(ControlId);
			Dictionary<int, DynamicListTable> dictionary = new Dictionary<int, DynamicListTable>();
			List<DynamicDataSet> list = this.dynamicDataManager.LoadPerStudentDataForMultipleStudents(PersonIds.ToList<int>(), new List<int> { ControlId });
			bool flag = list == null || list.Count < 1;
			IDictionary<int, DynamicListTable> dictionary2;
			if (flag)
			{
				dictionary2 = dictionary;
			}
			else
			{
				foreach (DynamicDataSet dynamicDataSet in list)
				{
					bool flag2 = dynamicDataSet.Data != null && dynamicDataSet.Data.Count > 0;
					if (flag2)
					{
						IList<DynamicListRow> rowsFromDataItem = this.GetRowsFromDataItem(dynamicDataSet.Data[0], false);
						DynamicListTable dynamicListTable2 = new DynamicListTable
						{
							Columns = dynamicListTable.Columns,
							Field = dynamicListTable.Field,
							Rows = rowsFromDataItem
						};
						dictionary.Add(dynamicDataSet.Context.PrimaryId, dynamicListTable2);
					}
				}
				dictionary2 = dictionary;
			}
			return dictionary2;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00042A28 File Offset: 0x00040C28
		public IList<DynamicListColumn> LoadColumnsByControlId(DynamicField Field)
		{
			bool flag = Field == null;
			IList<DynamicListColumn> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				List<DynamicListItem> list2 = this.dynamicFieldManager.LoadListItems(Field.Setting1);
				List<DynamicListColumn> list3 = new List<DynamicListColumn>();
				foreach (DynamicListItem dynamicListItem in list2)
				{
					string text = dynamicListItem.LookupText;
					int num = text.IndexOf('`');
					bool flag2 = num > 0;
					if (flag2)
					{
						text = text.Substring(0, num);
					}
					else
					{
						bool flag3 = num == 0;
						if (flag3)
						{
							text = "";
						}
					}
					list3.Add(new DynamicListColumn
					{
						OriginalName = dynamicListItem.LookupText,
						Name = text
					});
				}
				list = list3;
			}
			return list;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00042B04 File Offset: 0x00040D04
		public IList<SyncDocumentAction> SyncDocuments(string ExternalFolderPath, int DocumentsControlId, eDynamicFormType DataType)
		{
			OperationContext operationContext = new OperationContext
			{
				WhoAmI = 0
			};
			IDynamicFileStorageManager dynamicFileStorageManager = new DynamicFileStorageManager(operationContext);
			IPeopleManager peopleManager = new PeopleManager(this.OpContext);
			string[] directories = Directory.GetDirectories(ExternalFolderPath);
			List<SyncDocumentAction> list = new List<SyncDocumentAction>();
			foreach (string text in directories)
			{
				string fileName = Path.GetFileName(text);
				string[] files = Directory.GetFiles(text);
				bool flag = files.Length != 0;
				if (flag)
				{
					PersonBase personBase = peopleManager.LoadPersonByStudentNumber(fileName);
					bool flag2 = personBase != null;
					if (flag2)
					{
						int personId = personBase.PersonId;
						DynamicListTable dynamicListTable = dynamicFileStorageManager.LoadFilesByStudent(personId, DocumentsControlId, false, eDynamicFormType.PerStudent);
						List<string> existingFilenames = dynamicListTable.Rows.ToList<DynamicListRow>().ConvertAll<string>((DynamicListRow g) => (g.File.FileName.IndexOf(":") < 0) ? g.File.FileName : g.File.FileName.Substring(0, g.File.FileName.IndexOf(":")));
						IEnumerable<string> enumerable = files.Where<string>((string g) => existingFilenames.FirstOrDefault<string>((string h) => h.Equals(Path.GetFileName(g), StringComparison.OrdinalIgnoreCase)) == null);
						foreach (string text2 in enumerable)
						{
							string fileName2 = Path.GetFileName(text2);
							BinaryFile binaryFile = new BinaryFile
							{
								FileName = fileName2,
								ByteArray = File.ReadAllBytes(text2)
							};
							int num = this.AddFile(DocumentsControlId, new DynamicDataContext
							{
								PrimaryId = personId
							}, DataType, "Document", "Synced in from " + ExternalFolderPath, binaryFile, 1000);
							list.Add(new SyncDocumentAction
							{
								ClockWorkFileId = num,
								ExternalFileName = text2,
								PersonId = personId
							});
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00042CDC File Offset: 0x00040EDC
		public IList<T> LoadPerStudentSingleFileDescriptionsByStudentAndControls<T>(int PersonId, params int[] cids) where T : DynamicFileDescription
		{
			return this.dao.LoadPerStudentSingleFileDescriptionsByStudentAndControls<T>(PersonId, cids);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00042CFC File Offset: 0x00040EFC
		[DebuggerStepThrough]
		public Task<IList<T>> LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync<T>(int PersonId, params int[] cids) where T : DynamicFileDescription
		{
			DynamicFileStorageManager.<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__20<T> <LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__ = new DynamicFileStorageManager.<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__20<T>();
			<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__.<>t__builder = AsyncTaskMethodBuilder<IList<T>>.Create();
			<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__.<>4__this = this;
			<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__.PersonId = PersonId;
			<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__.cids = cids;
			<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__.<>1__state = -1;
			<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__.<>t__builder.Start<DynamicFileStorageManager.<LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__20<T>>(ref <LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__);
			return <LoadPerStudentSingleFileDescriptionsByStudentAndControlsAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00042D50 File Offset: 0x00040F50
		public IList<DynamicFileDescription> LoadPerStudentFileListFileDescriptionsByStudentAndControls(int PersonId, params int[] cids)
		{
			return this.dao.LoadPerStudentFileListFileDescriptionsByStudentAndControls(PersonId, cids);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00042D70 File Offset: 0x00040F70
		public async Task<IList<DynamicFileDescription>> LoadPerStudentFileListFileDescriptionsByStudentAndControlsAsync(int PersonId, params int[] cids)
		{
			return await this.dao.LoadPerStudentFileListFileDescriptionsByStudentAndControlsAsync(PersonId, cids);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00042DC4 File Offset: 0x00040FC4
		public IList<DynamicFileDescriptionWithColData> LoadPerStudentFileListFileDescriptionsWithColDataByStudentAndControls(int PersonId, params int[] cids)
		{
			return this.dao.LoadPerStudentFileListFileDescriptionsWithColDataByStudentAndControls(PersonId, cids);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00042DE4 File Offset: 0x00040FE4
		public async Task<IList<DynamicFileDescriptionWithColData>> LoadPerStudentFileListFileDescriptionsWithColDataByStudentAndControlsAsync(int PersonId, params int[] cids)
		{
			return await this.dao.LoadPerStudentFileListFileDescriptionsWithColDataByStudentAndControlsAsync(PersonId, cids);
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00042E38 File Offset: 0x00041038
		public BinaryFile LoadFileFromDynamicFileDescription(int studentPersonId, DynamicFileDescription dynamicFileDescription)
		{
			bool flag = dynamicFileDescription == null;
			BinaryFile binaryFile;
			if (flag)
			{
				binaryFile = null;
			}
			else
			{
				IDynamicDataManager dynamicDataManager = new DynamicDataManager(this.OpContext);
				bool flag2 = dynamicFileDescription.FileId > 0;
				if (flag2)
				{
					binaryFile = dynamicDataManager.LoadFileFromDocuments(studentPersonId, dynamicFileDescription.FileId);
				}
				else
				{
					bool flag3 = dynamicFileDescription.DataId < 1;
					if (flag3)
					{
						binaryFile = null;
					}
					else
					{
						new DynamicDataContext().PrimaryId = studentPersonId;
						binaryFile = dynamicDataManager.LoadFileFromImageInfo(dynamicFileDescription.DataId, dynamicFileDescription.ControlId, null);
					}
				}
			}
			return binaryFile;
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00042EB8 File Offset: 0x000410B8
		public async Task<BinaryFile> LoadFileFromDynamicFileDescriptionAsync(int studentPersonId, DynamicFileDescription dynamicFileDescription)
		{
			bool flag = dynamicFileDescription == null;
			BinaryFile binaryFile;
			if (flag)
			{
				binaryFile = null;
			}
			else
			{
				IDynamicDataManager dm = new DynamicDataManager(this.OpContext);
				bool flag2 = dynamicFileDescription.FileId > 0;
				if (flag2)
				{
					BinaryFile binaryFile2 = await dm.LoadFileFromDocumentsAsync(studentPersonId, dynamicFileDescription.FileId);
					binaryFile = binaryFile2;
				}
				else if (dynamicFileDescription.DataId < 1)
				{
					binaryFile = null;
				}
				else
				{
					BinaryFile binaryFile3 = await dm.LoadFileFromImageInfoAsync(dynamicFileDescription.DataId, dynamicFileDescription.ControlId, null);
					binaryFile = binaryFile3;
				}
			}
			return binaryFile;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00042F0C File Offset: 0x0004110C
		public int AddFile(int ControlId, DynamicDataContext Context, eDynamicFormType DataType, string Title, string Notes, BinaryFile File, int fileTypeCode = 1000)
		{
			IDynamicDataManager dynamicDataManager = new DynamicDataManager(this.OpContext);
			return dynamicDataManager.StoreFileInDocuments(Title, Notes, File, Context, DataType, ControlId, fileTypeCode);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00042F3C File Offset: 0x0004113C
		public async Task<int> AddFileAsync(int ControlId, DynamicDataContext Context, eDynamicFormType DataType, string Title, string Notes, BinaryFile File, int fileTypeCode = 1000)
		{
			IDynamicDataManager ddm = new DynamicDataManager(this.OpContext);
			return await ddm.StoreFileInDocumentsAsync(Title, Notes, File, Context, DataType, ControlId, fileTypeCode);
		}

		// Token: 0x040001C0 RID: 448
		private IDynamicFileStorageDAO dao;

		// Token: 0x040001C1 RID: 449
		private IDynamicDataManager _dynamicDataManager;

		// Token: 0x040001C2 RID: 450
		private IDynamicFieldManager _dynamicFieldManager;
	}
}
