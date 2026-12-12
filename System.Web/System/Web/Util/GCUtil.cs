using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001E2 RID: 482
	[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
	internal static class GCUtil
	{
		// Token: 0x060017BD RID: 6077 RVA: 0x0004A64C File Offset: 0x0004884C
		public static IntPtr RootObject(object obj)
		{
			if (obj == null)
			{
				return IntPtr.Zero;
			}
			return (IntPtr)GCHandle.Alloc(obj);
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0004A664 File Offset: 0x00048864
		public static object UnrootObject(IntPtr pointer)
		{
			if (pointer != IntPtr.Zero)
			{
				GCHandle gchandle = (GCHandle)pointer;
				if (gchandle.IsAllocated)
				{
					object target = gchandle.Target;
					gchandle.Free();
					return target;
				}
			}
			return null;
		}
	}
}
