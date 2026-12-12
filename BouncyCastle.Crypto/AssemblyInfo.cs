using System;
using System.Reflection;

// Token: 0x02000676 RID: 1654
internal class AssemblyInfo
{
	// Token: 0x1700089C RID: 2204
	// (get) Token: 0x060034A1 RID: 13473 RVA: 0x0011E0F8 File Offset: 0x0011D0F8
	public static string Version
	{
		get
		{
			if (AssemblyInfo.version == null)
			{
				AssemblyInfo.version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
				if (AssemblyInfo.version == null)
				{
					AssemblyInfo.version = string.Empty;
				}
			}
			return AssemblyInfo.version;
		}
	}

	// Token: 0x04001A2E RID: 6702
	private static string version = null;
}
