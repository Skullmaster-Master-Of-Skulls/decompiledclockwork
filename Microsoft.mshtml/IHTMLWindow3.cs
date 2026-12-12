using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace mshtml
{
	// Token: 0x020007B8 RID: 1976
	[Guid("3050F4AE-98B5-11CF-BB82-00AA00BDCE0B")]
	[TypeLibType(4160)]
	[ComImport]
	public interface IHTMLWindow3
	{
		// Token: 0x17004791 RID: 18321
		// (get) Token: 0x0600D71F RID: 55071
		[DispId(1170)]
		int screenLeft
		{
			[DispId(1170)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		// Token: 0x17004792 RID: 18322
		// (get) Token: 0x0600D720 RID: 55072
		[DispId(1171)]
		int screenTop
		{
			[DispId(1171)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		// Token: 0x0600D721 RID: 55073
		[DispId(-2147417605)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		bool attachEvent([MarshalAs(UnmanagedType.BStr)] [In] string @event, [MarshalAs(UnmanagedType.IDispatch)] [In] object pdisp);

		// Token: 0x0600D722 RID: 55074
		[DispId(-2147417604)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void detachEvent([MarshalAs(UnmanagedType.BStr)] [In] string @event, [MarshalAs(UnmanagedType.IDispatch)] [In] object pdisp);

		// Token: 0x0600D723 RID: 55075
		[DispId(1103)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		int setTimeout([MarshalAs(UnmanagedType.Struct)] [In] ref object expression, [In] int msec, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object language);

		// Token: 0x0600D724 RID: 55076
		[DispId(1162)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		int setInterval([MarshalAs(UnmanagedType.Struct)] [In] ref object expression, [In] int msec, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object language);

		// Token: 0x0600D725 RID: 55077
		[DispId(1174)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void print();

		// Token: 0x17004793 RID: 18323
		// (get) Token: 0x0600D727 RID: 55079
		// (set) Token: 0x0600D726 RID: 55078
		[DispId(-2147412046)]
		object onbeforeprint
		{
			[DispId(-2147412046)]
			[TypeLibFunc(20)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.Struct)]
			get;
			[DispId(-2147412046)]
			[TypeLibFunc(20)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.Struct)]
			[param: In]
			set;
		}

		// Token: 0x17004794 RID: 18324
		// (get) Token: 0x0600D729 RID: 55081
		// (set) Token: 0x0600D728 RID: 55080
		[DispId(-2147412045)]
		object onafterprint
		{
			[TypeLibFunc(20)]
			[DispId(-2147412045)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.Struct)]
			get;
			[TypeLibFunc(20)]
			[DispId(-2147412045)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.Struct)]
			[param: In]
			set;
		}

		// Token: 0x17004795 RID: 18325
		// (get) Token: 0x0600D72A RID: 55082
		[DispId(1175)]
		IHTMLDataTransfer clipboardData
		{
			[DispId(1175)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600D72B RID: 55083
		[DispId(1176)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IHTMLWindow2 showModelessDialog([MarshalAs(UnmanagedType.BStr)] [In] string url = "", [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object varArgIn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object options);
	}
}
