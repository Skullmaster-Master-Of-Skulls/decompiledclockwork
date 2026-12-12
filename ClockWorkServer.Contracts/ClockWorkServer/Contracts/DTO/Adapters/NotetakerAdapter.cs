using System;
using System.Linq;
using TechnoPro.ClockWorkServer.Contracts.DTO.Notetaking;

namespace TechnoPro.ClockWorkServer.Contracts.DTO.Adapters
{
	// Token: 0x02000C88 RID: 3208
	public static class NotetakerAdapter
	{
		// Token: 0x060042DA RID: 17114 RVA: 0x00022610 File Offset: 0x00020810
		public static string GetName(this NotetakerBaseDTO notetakerBase, bool showStudentNumber = false)
		{
			bool flag = notetakerBase == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				string text2 = string.Join(" ", new string[]
				{
					(notetakerBase.FirstName ?? "").Trim(),
					(notetakerBase.LastName ?? "").Trim()
				}.Where<string>((string g) => g.Length > 0).ToArray<string>());
				bool flag2 = !showStudentNumber || (notetakerBase.Student_no ?? "").Trim().Length < 1;
				if (flag2)
				{
					text = text2;
				}
				else
				{
					text = text2 + " (" + notetakerBase.Student_no + ")";
				}
			}
			return text;
		}
	}
}
