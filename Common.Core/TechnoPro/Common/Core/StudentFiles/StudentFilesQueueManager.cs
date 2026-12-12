using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.Common.Core.Settings;
using TechnoPro.Common.DAO.DynamicForms.Legacy;
using TechnoPro.Common.DAO.Impl.DynamicForms.Legacy;
using TechnoPro.Common.DAO.Impl.StudentFiles;
using TechnoPro.Common.DAO.StudentFiles;
using TechnoPro.Common.ICore.Settings;
using TechnoPro.Common.ICore.StudentFiles;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.OperationContexts;
using TechnoPro.Common.Public.Entities.Settings;
using TechnoPro.Common.Public.Entities.StudentFiles;

namespace TechnoPro.Common.Core.StudentFiles
{
	// Token: 0x0200003B RID: 59
	public class StudentFilesQueueManager : IStudentFilesQueueManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000261 RID: 609 RVA: 0x0000CA66 File Offset: 0x0000AC66
		public StudentFilesQueueManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000CA78 File Offset: 0x0000AC78
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000CA80 File Offset: 0x0000AC80
		public OperationContext OpContext { get; set; }

		// Token: 0x06000264 RID: 612 RVA: 0x0000CA8C File Offset: 0x0000AC8C
		public async Task<StudentFilesQueueItems> LoadStudentFilesQueueItemsAsync(StudentFilesQueueLoadParameters loadParameters)
		{
			StudentFilesQueueItems res = new StudentFilesQueueItems();
			IWebSettingManager wsm = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int cid = wsm.GetSettingValue<int>(Setting.STUDENTFILES_FileUploadControlId);
			bool flag = cid < 1;
			StudentFilesQueueItems studentFilesQueueItems;
			if (flag)
			{
				studentFilesQueueItems = res;
			}
			else
			{
				IStudentFilesQueueDAO dao = new StudentFilesQueueDAO(this.OpContext);
				StudentFilesQueueItems studentFilesQueueItems2 = res;
				IList<StudentFilesLookupStatus> list = await dao.GetStudentFileLookupStatusesAsync(cid);
				studentFilesQueueItems2.LookupStatuses = list;
				studentFilesQueueItems2 = null;
				list = null;
				IList<StudentFilesQueueStudentItem> list2 = await dao.LoadStudentFilesQueueStudentItemsAsync(cid, loadParameters.StartDate, !loadParameters.ExcludeItemsWithClosedStatuses);
				IList<StudentFilesQueueStudentItem> studentItems = list2;
				list2 = null;
				StudentFilesQueueItems studentFilesQueueItems3 = res;
				IList<StudentFilesQueueStudentItem> list3;
				if (!loadParameters.ExcludeItemsWithClosedStatuses)
				{
					list3 = studentItems;
				}
				else
				{
					list3 = studentItems.Where<StudentFilesQueueStudentItem>((StudentFilesQueueStudentItem g) => g.FileItems.Any<StudentFilesQueueFileItem>((StudentFilesQueueFileItem m) => m.Status == null || m.Status.StatusType != eStudentFileStatusType.Closed)).ToList<StudentFilesQueueStudentItem>();
				}
				studentFilesQueueItems3.StudentItems = list3;
				studentFilesQueueItems = res;
			}
			return studentFilesQueueItems;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		public StudentFilesQueueItems LoadStudentFilesQueueItems(StudentFilesQueueLoadParameters loadParameters)
		{
			StudentFilesQueueItems studentFilesQueueItems = new StudentFilesQueueItems();
			IWebSettingManager webSettingManager = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int settingValue = webSettingManager.GetSettingValue<int>(Setting.STUDENTFILES_FileUploadControlId);
			bool flag = settingValue < 1;
			StudentFilesQueueItems studentFilesQueueItems2;
			if (flag)
			{
				studentFilesQueueItems2 = studentFilesQueueItems;
			}
			else
			{
				IStudentFilesQueueDAO studentFilesQueueDAO = new StudentFilesQueueDAO(this.OpContext);
				studentFilesQueueItems.LookupStatuses = studentFilesQueueDAO.GetStudentFileLookupStatuses(settingValue);
				IList<StudentFilesQueueStudentItem> list = studentFilesQueueDAO.LoadStudentFilesQueueStudentItems(settingValue, loadParameters.StartDate, !loadParameters.ExcludeItemsWithClosedStatuses);
				StudentFilesQueueItems studentFilesQueueItems3 = studentFilesQueueItems;
				IList<StudentFilesQueueStudentItem> list2;
				if (!loadParameters.ExcludeItemsWithClosedStatuses)
				{
					list2 = list;
				}
				else
				{
					IList<StudentFilesQueueStudentItem> list3 = list.Where<StudentFilesQueueStudentItem>((StudentFilesQueueStudentItem g) => g.FileItems.Any<StudentFilesQueueFileItem>((StudentFilesQueueFileItem m) => m.Status == null || m.Status.StatusType != eStudentFileStatusType.Closed)).ToList<StudentFilesQueueStudentItem>();
					list2 = list3;
				}
				studentFilesQueueItems3.StudentItems = list2;
				studentFilesQueueItems2 = studentFilesQueueItems;
			}
			return studentFilesQueueItems2;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000CB94 File Offset: 0x0000AD94
		public async Task<IList<StudentFilesQueueFileItem>> UpdateStudentFilesQueueStudentItemAsync(int pid, IList<StudentFilesQueueFileItem> allUpdatedFileItemsForStudent)
		{
			IWebSettingManager wsm = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int cid = wsm.GetSettingValue<int>(Setting.STUDENTFILES_FileUploadControlId);
			bool flag = cid < 1;
			IList<StudentFilesQueueFileItem> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				IStudentFilesQueueDAO dao = new StudentFilesQueueDAO(this.OpContext);
				IList<StudentFilesQueueFileItem> list2 = await dao.UpdateStudentFilesQueueStudentItemAsync(cid, pid, allUpdatedFileItemsForStudent);
				IList<StudentFilesQueueFileItem> res = list2;
				list2 = null;
				IList<StudentFilesQueueFileItem> list3 = res;
				bool flag2;
				if (list3 == null)
				{
					flag2 = true;
				}
				else
				{
					flag2 = list3.Any<StudentFilesQueueFileItem>((StudentFilesQueueFileItem g) => g.Status == null || g.Status.StatusType != eStudentFileStatusType.Closed);
				}
				bool hasAtLeastOneOpenFile = flag2;
				ILegacyDynamicFieldSaveLoadDAO saveLoadDao = new LegacyDynamicFieldSaveLoadDAO(this.OpContext);
				await saveLoadDao.UpdateStudentFileUploadStatusMarkersAsync(cid, new Dictionary<int, bool> { { pid, hasAtLeastOneOpenFile } });
				list = res;
			}
			return list;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
		public IList<StudentFilesQueueFileItem> UpdateStudentFilesQueueStudentItem(int pid, IList<StudentFilesQueueFileItem> allUpdatedFileItemsForStudent)
		{
			IWebSettingManager webSettingManager = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int settingValue = webSettingManager.GetSettingValue<int>(Setting.STUDENTFILES_FileUploadControlId);
			bool flag = settingValue < 1;
			IList<StudentFilesQueueFileItem> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				IStudentFilesQueueDAO studentFilesQueueDAO = new StudentFilesQueueDAO(this.OpContext);
				IList<StudentFilesQueueFileItem> list2 = studentFilesQueueDAO.UpdateStudentFilesQueueStudentItem(settingValue, pid, allUpdatedFileItemsForStudent);
				bool flag2;
				if (list2 == null)
				{
					flag2 = true;
				}
				else
				{
					flag2 = list2.Any<StudentFilesQueueFileItem>((StudentFilesQueueFileItem g) => g.Status == null || g.Status.StatusType != eStudentFileStatusType.Closed);
				}
				bool flag3 = flag2;
				ILegacyDynamicFieldSaveLoadDAO legacyDynamicFieldSaveLoadDAO = new LegacyDynamicFieldSaveLoadDAO(this.OpContext);
				legacyDynamicFieldSaveLoadDAO.UpdateStudentFileUploadStatusMarkers(settingValue, new Dictionary<int, bool> { { pid, flag3 } });
				list = list2;
			}
			return list;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CC94 File Offset: 0x0000AE94
		public async Task<IList<StudentFilesQueueFileItem>> LoadStudentFilesQueueFileItemsByStudentAsync(int pid)
		{
			IWebSettingManager wsm = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int cid = wsm.GetSettingValue<int>(Setting.STUDENTFILES_FileUploadControlId);
			bool flag = cid < 1;
			IList<StudentFilesQueueFileItem> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				IStudentFilesQueueDAO dao = new StudentFilesQueueDAO(this.OpContext);
				IList<StudentFilesQueueFileItem> list2 = await dao.LoadStudentFilesQueueFileItemsByStudentAsync(cid, pid);
				list = list2;
			}
			return list;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CCE0 File Offset: 0x0000AEE0
		public IList<StudentFilesQueueFileItem> LoadStudentFilesQueueFileItemsByStudent(int pid)
		{
			IWebSettingManager webSettingManager = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int settingValue = webSettingManager.GetSettingValue<int>(Setting.STUDENTFILES_FileUploadControlId);
			bool flag = settingValue < 1;
			IList<StudentFilesQueueFileItem> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				IStudentFilesQueueDAO studentFilesQueueDAO = new StudentFilesQueueDAO(this.OpContext);
				list = studentFilesQueueDAO.LoadStudentFilesQueueFileItemsByStudent(settingValue, pid);
			}
			return list;
		}
	}
}
