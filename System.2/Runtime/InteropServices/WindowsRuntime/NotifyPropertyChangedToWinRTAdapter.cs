using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F3 RID: 1011
	internal sealed class NotifyPropertyChangedToWinRTAdapter
	{
		// Token: 0x0600262B RID: 9771 RVA: 0x000B0599 File Offset: 0x000AE799
		private NotifyPropertyChangedToWinRTAdapter()
		{
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x000B05A4 File Offset: 0x000AE7A4
		[SecurityCritical]
		internal EventRegistrationToken add_PropertyChanged(PropertyChangedEventHandler value)
		{
			INotifyPropertyChanged notifyPropertyChanged = JitHelpers.UnsafeCast<INotifyPropertyChanged>(this);
			EventRegistrationTokenTable<PropertyChangedEventHandler> orCreateValue = NotifyPropertyChangedToWinRTAdapter.m_weakTable.GetOrCreateValue(notifyPropertyChanged);
			EventRegistrationToken eventRegistrationToken = orCreateValue.AddEventHandler(value);
			notifyPropertyChanged.PropertyChanged += value;
			return eventRegistrationToken;
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x000B05D4 File Offset: 0x000AE7D4
		[SecurityCritical]
		internal void remove_PropertyChanged(EventRegistrationToken token)
		{
			INotifyPropertyChanged notifyPropertyChanged = JitHelpers.UnsafeCast<INotifyPropertyChanged>(this);
			EventRegistrationTokenTable<PropertyChangedEventHandler> orCreateValue = NotifyPropertyChangedToWinRTAdapter.m_weakTable.GetOrCreateValue(notifyPropertyChanged);
			PropertyChangedEventHandler propertyChangedEventHandler = orCreateValue.ExtractHandler(token);
			if (propertyChangedEventHandler != null)
			{
				notifyPropertyChanged.PropertyChanged -= propertyChangedEventHandler;
			}
		}

		// Token: 0x04002091 RID: 8337
		private static ConditionalWeakTable<INotifyPropertyChanged, EventRegistrationTokenTable<PropertyChangedEventHandler>> m_weakTable = new ConditionalWeakTable<INotifyPropertyChanged, EventRegistrationTokenTable<PropertyChangedEventHandler>>();
	}
}
