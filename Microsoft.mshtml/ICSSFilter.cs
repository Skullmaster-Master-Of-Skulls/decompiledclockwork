using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace mshtml
{
	// Token: 0x02000CBA RID: 3258
	[InterfaceType(1)]
	[Guid("3050F3EC-98B5-11CF-BB82-00AA00BDCE0B")]
	[ComImport]
	public interface ICSSFilter
	{
		// Token: 0x060162B3 RID: 90803
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void SetSite([MarshalAs(UnmanagedType.Interface)] [In] ICSSFilterSite pSink);

		// Token: 0x060162B4 RID: 90804
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void OnAmbientPropertyChange([In] int dispid);
	}
}
