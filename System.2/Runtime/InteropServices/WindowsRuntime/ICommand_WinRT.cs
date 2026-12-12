using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003EB RID: 1003
	[Guid("e5af3542-ca67-4081-995b-709dd13792df")]
	[ComImport]
	internal interface ICommand_WinRT
	{
		// Token: 0x06002611 RID: 9745
		EventRegistrationToken add_CanExecuteChanged(EventHandler<object> value);

		// Token: 0x06002612 RID: 9746
		void remove_CanExecuteChanged(EventRegistrationToken token);

		// Token: 0x06002613 RID: 9747
		bool CanExecute(object parameter);

		// Token: 0x06002614 RID: 9748
		void Execute(object parameter);
	}
}
