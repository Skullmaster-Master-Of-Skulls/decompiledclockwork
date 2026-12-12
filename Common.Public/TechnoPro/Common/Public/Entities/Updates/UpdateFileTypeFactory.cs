using System;
using System.Collections.Generic;
using System.Linq;

namespace TechnoPro.Common.Public.Entities.Updates
{
	// Token: 0x02000149 RID: 329
	public static class UpdateFileTypeFactory
	{
		// Token: 0x060007DF RID: 2015 RVA: 0x000110BC File Offset: 0x0000F2BC
		public static IUpdateFileType GetUpdateFileType(string fileType)
		{
			bool flag = string.IsNullOrEmpty(fileType);
			IUpdateFileType updateFileType;
			if (flag)
			{
				updateFileType = null;
			}
			else
			{
				bool flag2 = fileType.Equals(eUpdateFileTypes.Database_patch.GetTitle());
				if (flag2)
				{
					updateFileType = new DatabasePatchFileType();
				}
				else
				{
					bool flag3 = fileType.Equals(eUpdateFileTypes.Database_files_patch.GetTitle());
					if (flag3)
					{
						updateFileType = new DatabaseFilesPatchFileType();
					}
					else
					{
						bool flag4 = fileType.Equals(eUpdateFileTypes.Database_tracking_patch.GetTitle());
						if (flag4)
						{
							updateFileType = new DatabaseTrackingPatchFileType();
						}
						else
						{
							bool flag5 = fileType.Equals(eUpdateFileTypes.ClockWorkServer_update.GetTitle());
							if (flag5)
							{
								updateFileType = new ClockWorkServerUpdateFileType();
							}
							else
							{
								bool flag6 = fileType.Equals(eUpdateFileTypes.ClockWorkWeb_update.GetTitle());
								if (flag6)
								{
									updateFileType = new ClockWorkWebUpdateFileType();
								}
								else
								{
									bool flag7 = fileType.Equals(eUpdateFileTypes.ClockWork_update.GetTitle());
									if (flag7)
									{
										updateFileType = new ClockWorkUpdateFileType();
									}
									else
									{
										updateFileType = null;
									}
								}
							}
						}
					}
				}
			}
			return updateFileType;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0001117C File Offset: 0x0000F37C
		public static IUpdateFileType GetUpdateFileType(eUpdateFileTypes fileType)
		{
			IUpdateFileType updateFileType;
			switch (fileType)
			{
			case eUpdateFileTypes.Database_patch:
				updateFileType = new DatabasePatchFileType();
				break;
			case eUpdateFileTypes.Database_files_patch:
				updateFileType = new DatabaseFilesPatchFileType();
				break;
			case eUpdateFileTypes.Database_tracking_patch:
				updateFileType = new DatabaseTrackingPatchFileType();
				break;
			case eUpdateFileTypes.ClockWorkServer_update:
				updateFileType = new ClockWorkServerUpdateFileType();
				break;
			case eUpdateFileTypes.ClockWorkWeb_update:
				updateFileType = new ClockWorkWebUpdateFileType();
				break;
			case eUpdateFileTypes.ClockWork_update:
				updateFileType = new ClockWorkUpdateFileType();
				break;
			default:
				updateFileType = null;
				break;
			}
			return updateFileType;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x000111E4 File Offset: 0x0000F3E4
		public static IList<FileType> GetFileTypes()
		{
			return new List<FileType>
			{
				new FileType
				{
					Title = eUpdateFileTypes.Database_patch.GetTitle(),
					Extension = eUpdateFileTypes.Database_patch.GetExtension(),
					AddrSizeVersion = eUpdateFileTypes.Database_patch.GetAddSizeVersion(),
					Description = eUpdateFileTypes.Database_patch.GetDescription()
				},
				new FileType
				{
					Title = eUpdateFileTypes.Database_files_patch.GetTitle(),
					Extension = eUpdateFileTypes.Database_files_patch.GetExtension(),
					AddrSizeVersion = eUpdateFileTypes.Database_files_patch.GetAddSizeVersion(),
					Description = eUpdateFileTypes.Database_files_patch.GetDescription()
				},
				new FileType
				{
					Title = eUpdateFileTypes.Database_tracking_patch.GetTitle(),
					Extension = eUpdateFileTypes.Database_tracking_patch.GetExtension(),
					AddrSizeVersion = eUpdateFileTypes.Database_tracking_patch.GetAddSizeVersion(),
					Description = eUpdateFileTypes.Database_tracking_patch.GetDescription()
				},
				new FileType
				{
					Title = eUpdateFileTypes.ClockWorkServer_update.GetTitle(),
					Extension = eUpdateFileTypes.ClockWorkServer_update.GetExtension(),
					AddrSizeVersion = eUpdateFileTypes.ClockWorkServer_update.GetAddSizeVersion(),
					Description = eUpdateFileTypes.ClockWorkServer_update.GetDescription()
				},
				new FileType
				{
					Title = eUpdateFileTypes.ClockWorkWeb_update.GetTitle(),
					Extension = eUpdateFileTypes.ClockWorkWeb_update.GetExtension(),
					AddrSizeVersion = eUpdateFileTypes.ClockWorkWeb_update.GetAddSizeVersion(),
					Description = eUpdateFileTypes.ClockWorkWeb_update.GetDescription()
				},
				new FileType
				{
					Title = eUpdateFileTypes.ClockWork_update.GetTitle(),
					Extension = eUpdateFileTypes.ClockWork_update.GetExtension(),
					AddrSizeVersion = eUpdateFileTypes.ClockWork_update.GetAddSizeVersion(),
					Description = eUpdateFileTypes.ClockWork_update.GetDescription()
				}
			};
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0001137C File Offset: 0x0000F57C
		public static FileType GetFileType(string fileTypeTitle)
		{
			eUpdateFileTypes[] array = (eUpdateFileTypes[])Enum.GetValues(typeof(eUpdateFileTypes));
			List<eUpdateFileTypes> list = array.Where<eUpdateFileTypes>((eUpdateFileTypes ft) => ft.GetTitle() == fileTypeTitle).ToList<eUpdateFileTypes>();
			FileType fileType;
			if (list.Count <= 0)
			{
				fileType = null;
			}
			else
			{
				FileType fileType2 = new FileType();
				fileType2.Title = list.First<eUpdateFileTypes>().GetTitle();
				fileType2.AddrSizeVersion = list.First<eUpdateFileTypes>().GetAddSizeVersion();
				fileType2.Extension = list.First<eUpdateFileTypes>().GetExtension();
				fileType = fileType2;
				fileType2.Description = list.First<eUpdateFileTypes>().GetDescription();
			}
			return fileType;
		}
	}
}
