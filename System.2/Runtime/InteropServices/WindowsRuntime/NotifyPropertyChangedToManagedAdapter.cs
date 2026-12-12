using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F2 RID: 1010
	internal sealed class NotifyPropertyChangedToManagedAdapter
	{
		// Token: 0x06002628 RID: 9768 RVA: 0x000B052E File Offset: 0x000AE72E
		private NotifyPropertyChangedToManagedAdapter()
		{
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06002629 RID: 9769 RVA: 0x000B0538 File Offset: 0x000AE738
		// (remove) Token: 0x0600262A RID: 9770 RVA: 0x000B0570 File Offset: 0x000AE770
		internal event PropertyChangedEventHandler PropertyChanged
		{
			[SecurityCritical]
			add
			{
				INotifyPropertyChanged_WinRT notifyPropertyChanged_WinRT = JitHelpers.UnsafeCast<INotifyPropertyChanged_WinRT>(this);
				Func<PropertyChangedEventHandler, EventRegistrationToken> func = new Func<PropertyChangedEventHandler, EventRegistrationToken>(notifyPropertyChanged_WinRT.add_PropertyChanged);
				Action<EventRegistrationToken> action = new Action<EventRegistrationToken>(notifyPropertyChanged_WinRT.remove_PropertyChanged);
				WindowsRuntimeMarshal.AddEventHandler<PropertyChangedEventHandler>(func, action, value);
			}
			[SecurityCritical]
			remove
			{
				INotifyPropertyChanged_WinRT notifyPropertyChanged_WinRT = JitHelpers.UnsafeCast<INotifyPropertyChanged_WinRT>(this);
				Action<EventRegistrationToken> action = new Action<EventRegistrationToken>(notifyPropertyChanged_WinRT.remove_PropertyChanged);
				WindowsRuntimeMarshal.RemoveEventHandler<PropertyChangedEventHandler>(action, value);
			}
		}
	}
}
