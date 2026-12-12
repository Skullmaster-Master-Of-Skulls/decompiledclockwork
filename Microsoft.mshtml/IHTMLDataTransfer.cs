using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace mshtml
{
	// Token: 0x020007AB RID: 1963
	[TypeLibType(4160)]
	[Guid("3050F4B3-98B5-11CF-BB82-00AA00BDCE0B")]
	[ComImport]
	public interface IHTMLDataTransfer
	{
		// Token: 0x0600D4F9 RID: 54521
		[DispId(1001)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		bool setData([MarshalAs(UnmanagedType.BStr)] [In] string format, [MarshalAs(UnmanagedType.Struct)] [In] ref object data);

		// Token: 0x0600D4FA RID: 54522
		[DispId(1002)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object getData([MarshalAs(UnmanagedType.BStr)] [In] string format);

		// Token: 0x0600D4FB RID: 54523
		[DispId(1003)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		bool clearData([MarshalAs(UnmanagedType.BStr)] [In] string format);

		// Token: 0x1700466A RID: 18026
		// (get) Token: 0x0600D4FD RID: 54525
		// (set) Token: 0x0600D4FC RID: 54524
		[DispId(1004)]
		string dropEffect
		{
			[DispId(1004)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
			[DispId(1004)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.BStr)]
			[param: In]
			set;
		}

		// Token: 0x1700466B RID: 18027
		// (get) Token: 0x0600D4FF RID: 54527
		// (set) Token: 0x0600D4FE RID: 54526
		[DispId(1005)]
		string effectAllowed
		{
			[DispId(1005)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
			[DispId(1005)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.BStr)]
			[param: In]
			set;
		}
	}
}
