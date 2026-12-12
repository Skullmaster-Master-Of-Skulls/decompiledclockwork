using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

// Token: 0x02000910 RID: 2320
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[ComVisible(true)]
[Guid("79EAC9EE-BAF9-11CE-8C82-00AA004BA90B")]
[ComImport]
internal interface sprῲ
{
	// Token: 0x060047B0 RID: 18352
	[PreserveSig]
	[return: MarshalAs(UnmanagedType.I4)]
	int ᜀ([In] IntPtr A_0);

	// Token: 0x060047B1 RID: 18353
	[PreserveSig]
	[return: MarshalAs(UnmanagedType.I4)]
	int ᜀ(out IntPtr A_0);

	// Token: 0x060047B2 RID: 18354
	[PreserveSig]
	[return: MarshalAs(UnmanagedType.I4)]
	int ᜀ([MarshalAs(UnmanagedType.LPWStr)] [In] string A_0, out uint A_1, [In] uint A_2);

	// Token: 0x060047B3 RID: 18355
	[PreserveSig]
	[return: MarshalAs(UnmanagedType.I4)]
	int ᜀ([MarshalAs(UnmanagedType.LPWStr)] [In] string A_0, [Out] IntPtr A_1, [In] [Out] ref uint A_2, [In] ref uint A_3);

	// Token: 0x060047B4 RID: 18356
	[PreserveSig]
	[return: MarshalAs(UnmanagedType.I4)]
	int ᜀ([MarshalAs(UnmanagedType.LPWStr)] [In] string A_0, uint A_1, IntPtr A_2, uint A_3, IntPtr A_4, uint A_5, uint A_6, uint A_7);

	// Token: 0x060047B5 RID: 18357
	[PreserveSig]
	[return: MarshalAs(UnmanagedType.I4)]
	int ᜀ([MarshalAs(UnmanagedType.LPWStr)] [In] string A_0, ref Guid A_1, out IntPtr A_2, out uint A_3, IntPtr A_4, uint A_5, uint A_6);

	// Token: 0x060047B6 RID: 18358
	[PreserveSig]
	[return: MarshalAs(UnmanagedType.I4)]
	int ᜀ(uint A_0, [MarshalAs(UnmanagedType.LPWStr)] [In] string A_1, uint A_2);

	// Token: 0x060047B7 RID: 18359
	[PreserveSig]
	[return: MarshalAs(UnmanagedType.I4)]
	int ᜀ([In] uint A_0, out IEnumString A_1, [In] uint A_2);
}
