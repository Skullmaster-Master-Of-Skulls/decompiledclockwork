using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TechnoPro.Common.ICore.Updates;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Updates;
using TechnoPro.Common.Public.Entities.Updates.Adapters;

namespace TechnoPro.Common.Core.Updates
{
	// Token: 0x0200002F RID: 47
	public class UpdateClientVersion : IUpdateClientVersion
	{
		// Token: 0x060001C0 RID: 448 RVA: 0x00008FDC File Offset: 0x000071DC
		public CurrentVersionInfo CurrentVersionOnClient(FileType fileType, int addressSize)
		{
			string text = (fileType.AddrSizeVersion ? string.Format("{0}.x{1}.*.{2}", fileType.Title, addressSize.ToString(), fileType.Extension) : string.Format("{0}.*.{1}", fileType.Title, fileType.Extension));
			List<string> list = Directory.GetFiles(ClockWorkUpdateSystemPathVariables.UPDATES_PATH, text).ToList<string>();
			list.Sort();
			string text2 = list.LastOrDefault<string>();
			string text3 = (string.IsNullOrEmpty(text2) ? string.Empty : text2.GetVersion());
			string text4 = string.Empty;
			bool flag = !string.IsNullOrEmpty(fileType.SecondaryTitle);
			if (flag)
			{
				text = (fileType.AddrSizeVersion ? string.Format("{0}.x{1}.*.{2}", fileType.SecondaryTitle, addressSize.ToString(), fileType.Extension) : string.Format("{0}.*.{1}", fileType.SecondaryTitle, fileType.Extension));
				list = Directory.GetFiles(ClockWorkUpdateSystemPathVariables.UPDATES_PATH, text).ToList<string>();
				list.Sort();
				text2 = list.LastOrDefault<string>();
				text4 = (string.IsNullOrEmpty(text2) ? string.Empty : text2.GetVersion());
			}
			return new CurrentVersionInfo
			{
				Version = text3,
				SecondaryVersion = text4
			};
		}
	}
}
