using System;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F1 RID: 1009
	internal sealed class NotifyCollectionChangedToWinRTAdapter
	{
		// Token: 0x06002624 RID: 9764 RVA: 0x000B04B5 File Offset: 0x000AE6B5
		private NotifyCollectionChangedToWinRTAdapter()
		{
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x000B04C0 File Offset: 0x000AE6C0
		[SecurityCritical]
		internal EventRegistrationToken add_CollectionChanged(NotifyCollectionChangedEventHandler value)
		{
			INotifyCollectionChanged notifyCollectionChanged = JitHelpers.UnsafeCast<INotifyCollectionChanged>(this);
			EventRegistrationTokenTable<NotifyCollectionChangedEventHandler> orCreateValue = NotifyCollectionChangedToWinRTAdapter.m_weakTable.GetOrCreateValue(notifyCollectionChanged);
			EventRegistrationToken eventRegistrationToken = orCreateValue.AddEventHandler(value);
			notifyCollectionChanged.CollectionChanged += value;
			return eventRegistrationToken;
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x000B04F0 File Offset: 0x000AE6F0
		[SecurityCritical]
		internal void remove_CollectionChanged(EventRegistrationToken token)
		{
			INotifyCollectionChanged notifyCollectionChanged = JitHelpers.UnsafeCast<INotifyCollectionChanged>(this);
			EventRegistrationTokenTable<NotifyCollectionChangedEventHandler> orCreateValue = NotifyCollectionChangedToWinRTAdapter.m_weakTable.GetOrCreateValue(notifyCollectionChanged);
			NotifyCollectionChangedEventHandler notifyCollectionChangedEventHandler = orCreateValue.ExtractHandler(token);
			if (notifyCollectionChangedEventHandler != null)
			{
				notifyCollectionChanged.CollectionChanged -= notifyCollectionChangedEventHandler;
			}
		}

		// Token: 0x04002090 RID: 8336
		private static ConditionalWeakTable<INotifyCollectionChanged, EventRegistrationTokenTable<NotifyCollectionChangedEventHandler>> m_weakTable = new ConditionalWeakTable<INotifyCollectionChanged, EventRegistrationTokenTable<NotifyCollectionChangedEventHandler>>();
	}
}
