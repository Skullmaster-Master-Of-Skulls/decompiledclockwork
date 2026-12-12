using System;
using System.Runtime.InteropServices;
using Spire.Pdf.Native;

// Token: 0x02000626 RID: 1574
internal sealed class spr\u222E
{
	// Token: 0x06002D3C RID: 11580 RVA: 0x0022E38C File Offset: 0x0022D38C
	private spr\u222E()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002D3D RID: 11581
	[DllImport("kernel32.dll")]
	internal static extern uint GetLastError();

	// Token: 0x06002D3E RID: 11582
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	internal static extern bool GetStringTypeExW(uint A_0, StringInfoType A_1, string A_2, int A_3, [Out] ushort[] A_4);

	// Token: 0x06002D3F RID: 11583
	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	internal static extern bool FileTimeToSystemTime(IntPtr A_0, ref sprᰢ A_1);

	// Token: 0x06002D40 RID: 11584
	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	internal static extern uint FormatMessage(FormatMessageFlags A_0, IntPtr A_1, uint A_2, uint A_3, IntPtr A_4, uint A_5, IntPtr A_6);
}
