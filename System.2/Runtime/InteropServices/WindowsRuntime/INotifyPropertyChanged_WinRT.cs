using System;
using System.ComponentModel;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003EA RID: 1002
	[Guid("cf75d69c-f2f4-486b-b302-bb4c09baebfa")]
	[ComImport]
	internal interface INotifyPropertyChanged_WinRT
	{
		// Token: 0x0600260F RID: 9743
		EventRegistrationToken add_PropertyChanged(PropertyChangedEventHandler value);

		// Token: 0x06002610 RID: 9744
		void remove_PropertyChanged(EventRegistrationToken token);
	}
}
