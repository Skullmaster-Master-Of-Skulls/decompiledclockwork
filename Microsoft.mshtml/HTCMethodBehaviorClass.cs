using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace mshtml
{
	// Token: 0x020000A9 RID: 169
	[Guid("3050F630-98B5-11CF-BB82-00AA00BDCE0B")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class HTCMethodBehaviorClass : DispHTCMethodBehavior, HTCMethodBehavior, IHTCMethodBehavior
	{
		// Token: 0x06000D92 RID: 3474
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		public extern HTCMethodBehaviorClass();
	}
}
