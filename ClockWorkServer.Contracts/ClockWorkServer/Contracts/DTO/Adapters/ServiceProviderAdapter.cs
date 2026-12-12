using System;
using System.Linq;
using TechnoPro.ClockWorkServer.Contracts.DTO.ServiceProviderOriginal;

namespace TechnoPro.ClockWorkServer.Contracts.DTO.Adapters
{
	// Token: 0x02000C8D RID: 3213
	public static class ServiceProviderAdapter
	{
		// Token: 0x060042F4 RID: 17140 RVA: 0x00023830 File Offset: 0x00021A30
		public static string GetName(this ServiceProviderBaseDTO providerBase, bool showStudentNumber = false)
		{
			bool flag = providerBase == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				string text2 = string.Join(" ", new string[]
				{
					(providerBase.FirstName ?? "").Trim(),
					(providerBase.LastName ?? "").Trim()
				}.Where<string>((string g) => g.Length > 0).ToArray<string>());
				bool flag2 = !showStudentNumber || (providerBase.StudentNumber ?? "").Trim().Length < 1;
				if (flag2)
				{
					text = text2;
				}
				else
				{
					text = text2 + " (" + providerBase.StudentNumber + ")";
				}
			}
			return text;
		}
	}
}
