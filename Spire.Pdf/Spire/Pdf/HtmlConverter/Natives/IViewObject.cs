using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Spire.Pdf.HtmlConverter.Natives
{
	// Token: 0x02000DC6 RID: 3526
	[ComVisible(true)]
	[Guid("0000010d-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IViewObject
	{
		// Token: 0x06006848 RID: 26696
		[PreserveSig]
		[return: MarshalAs(UnmanagedType.I4)]
		int Draw([MarshalAs(UnmanagedType.U4)] uint dwDrawAspect, int lindex, IntPtr pvAspect, [In] IntPtr ptd, IntPtr hdcTargetDev, IntPtr hdcDraw, [MarshalAs(UnmanagedType.Struct)] ref Rectangle lprcBounds, [MarshalAs(UnmanagedType.Struct)] ref Rectangle lprcWBounds, IntPtr pfnContinue, [MarshalAs(UnmanagedType.U4)] uint dwContinue);

		// Token: 0x06006849 RID: 26697
		[PreserveSig]
		int GetColorSet([MarshalAs(UnmanagedType.U4)] [In] int dwDrawAspect, int lindex, IntPtr pvAspect, [In] IntPtr ptd, IntPtr hicTargetDev, [Out] IntPtr ppColorSet);

		// Token: 0x0600684A RID: 26698
		[PreserveSig]
		int Freeze([MarshalAs(UnmanagedType.U4)] [In] int dwDrawAspect, int lindex, IntPtr pvAspect, [Out] IntPtr pdwFreeze);

		// Token: 0x0600684B RID: 26699
		[PreserveSig]
		int Unfreeze([MarshalAs(UnmanagedType.U4)] [In] int dwFreeze);

		// Token: 0x0600684C RID: 26700
		void SetAdvise([MarshalAs(UnmanagedType.U4)] [In] int aspects, [MarshalAs(UnmanagedType.U4)] [In] int advf, [MarshalAs(UnmanagedType.Interface)] [In] IAdviseSink pAdvSink);

		// Token: 0x0600684D RID: 26701
		void GetAdvise([MarshalAs(UnmanagedType.LPArray)] [In] [Out] int[] paspects, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] int[] advf, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] IAdviseSink[] pAdvSink);
	}
}
