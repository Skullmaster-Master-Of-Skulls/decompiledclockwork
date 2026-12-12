using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace mshtml
{
	// Token: 0x020004B3 RID: 1203
	[Guid("3050F823-98B5-11CF-BB82-00AA00BDCE0B")]
	[TypeLibType(4160)]
	[ComImport]
	public interface IHTMLBlockElement2
	{
		// Token: 0x17001D3E RID: 7486
		// (get) Token: 0x06005893 RID: 22675
		// (set) Token: 0x06005892 RID: 22674
		[DispId(1001)]
		string cite
		{
			[TypeLibFunc(20)]
			[DispId(1001)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
			[DispId(1001)]
			[TypeLibFunc(20)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.BStr)]
			[param: In]
			set;
		}

		// Token: 0x17001D3F RID: 7487
		// (get) Token: 0x06005895 RID: 22677
		// (set) Token: 0x06005894 RID: 22676
		[DispId(1002)]
		string width
		{
			[TypeLibFunc(20)]
			[DispId(1002)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
			[TypeLibFunc(20)]
			[DispId(1002)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.BStr)]
			[param: In]
			set;
		}
	}
}
