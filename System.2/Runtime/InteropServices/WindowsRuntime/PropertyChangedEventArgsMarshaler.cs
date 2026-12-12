using System;
using System.ComponentModel;
using System.Security;
using System.StubHelpers;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003EF RID: 1007
	internal static class PropertyChangedEventArgsMarshaler
	{
		// Token: 0x0600261F RID: 9759 RVA: 0x000B03FD File Offset: 0x000AE5FD
		[SecurityCritical]
		internal static IntPtr ConvertToNative(PropertyChangedEventArgs managedArgs)
		{
			if (managedArgs == null)
			{
				return IntPtr.Zero;
			}
			return EventArgsMarshaler.CreateNativePCEventArgsInstance(managedArgs.PropertyName);
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000B0414 File Offset: 0x000AE614
		[SecurityCritical]
		internal static PropertyChangedEventArgs ConvertToManaged(IntPtr nativeArgsIP)
		{
			if (nativeArgsIP == IntPtr.Zero)
			{
				return null;
			}
			object obj = InterfaceMarshaler.ConvertToManagedWithoutUnboxing(nativeArgsIP);
			IPropertyChangedEventArgs e = (IPropertyChangedEventArgs)obj;
			return new PropertyChangedEventArgs(e.PropertyName);
		}
	}
}
