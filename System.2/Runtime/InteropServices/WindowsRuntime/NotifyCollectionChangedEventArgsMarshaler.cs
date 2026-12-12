using System;
using System.Collections.Specialized;
using System.Security;
using System.StubHelpers;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003EE RID: 1006
	internal static class NotifyCollectionChangedEventArgsMarshaler
	{
		// Token: 0x0600261D RID: 9757 RVA: 0x000B0381 File Offset: 0x000AE581
		[SecurityCritical]
		internal static IntPtr ConvertToNative(NotifyCollectionChangedEventArgs managedArgs)
		{
			if (managedArgs == null)
			{
				return IntPtr.Zero;
			}
			return EventArgsMarshaler.CreateNativeNCCEventArgsInstance((int)managedArgs.Action, managedArgs.NewItems, managedArgs.OldItems, managedArgs.NewStartingIndex, managedArgs.OldStartingIndex);
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x000B03B0 File Offset: 0x000AE5B0
		[SecurityCritical]
		internal static NotifyCollectionChangedEventArgs ConvertToManaged(IntPtr nativeArgsIP)
		{
			if (nativeArgsIP == IntPtr.Zero)
			{
				return null;
			}
			object obj = InterfaceMarshaler.ConvertToManagedWithoutUnboxing(nativeArgsIP);
			INotifyCollectionChangedEventArgs e = (INotifyCollectionChangedEventArgs)obj;
			return new NotifyCollectionChangedEventArgs(e.Action, e.NewItems, e.OldItems, e.NewStartingIndex, e.OldStartingIndex);
		}
	}
}
