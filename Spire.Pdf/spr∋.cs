using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Spire.Pdf.HtmlConverter.Natives;

// Token: 0x020003D4 RID: 980
internal class spr\u220B
{
	// Token: 0x0600172A RID: 5930
	[DllImport("urlmon.dll", ExactSpelling = true, SetLastError = true)]
	public static extern int CoInternetSetFeatureEnabled(INTERNETFEATURELIST A_0, [MarshalAs(UnmanagedType.U4)] int A_1, bool A_2);

	// Token: 0x0600172B RID: 5931
	[DllImport("gdi32.dll")]
	public static extern IntPtr CreateCompatibleDC(IntPtr A_0);

	// Token: 0x0600172C RID: 5932
	[DllImport("gdi32.dll")]
	public static extern bool DeleteDC(IntPtr A_0);

	// Token: 0x0600172D RID: 5933
	[DllImport("gdi32.dll")]
	public static extern bool DeleteObject(IntPtr A_0);

	// Token: 0x0600172E RID: 5934
	[DllImport("ole32.dll", ExactSpelling = true, SetLastError = true)]
	public static extern bool OleDraw([MarshalAs(UnmanagedType.IUnknown)] object A_0, int A_1, IntPtr A_2, ref Rectangle A_3);

	// Token: 0x0600172F RID: 5935
	[DllImport("user32.dll")]
	public static extern bool PrintWindow(IntPtr A_0, IntPtr A_1, uint A_2);

	// Token: 0x06001730 RID: 5936
	[DllImport("gdi32.dll")]
	public static extern IntPtr SelectObject(IntPtr A_0, IntPtr A_1);

	// Token: 0x06001731 RID: 5937
	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr A_0, uint A_1, uint A_2, uint A_3);

	// Token: 0x04001730 RID: 5936
	internal const uint ᜀ = 1U;

	// Token: 0x04001731 RID: 5937
	internal const uint ᜁ = 16U;

	// Token: 0x04001732 RID: 5938
	internal const uint ᜂ = 4U;

	// Token: 0x04001733 RID: 5939
	internal const uint ᜃ = 8U;

	// Token: 0x04001734 RID: 5940
	internal const uint ᜄ = 2U;

	// Token: 0x04001735 RID: 5941
	internal const uint ᜅ = 32U;

	// Token: 0x04001736 RID: 5942
	internal const uint ᜆ = 1U;

	// Token: 0x04001737 RID: 5943
	internal const int ᜇ = 1;

	// Token: 0x04001738 RID: 5944
	public const int ᜈ = -2147467263;

	// Token: 0x04001739 RID: 5945
	internal const int ᜉ = 0;

	// Token: 0x0400173A RID: 5946
	internal const uint ᜊ = 791U;

	// Token: 0x0400173B RID: 5947
	internal const uint ᜋ = 792U;
}
