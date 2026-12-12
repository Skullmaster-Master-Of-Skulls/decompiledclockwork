using System;
using System.Runtime.CompilerServices;
using System.Security;
using System.Windows.Input;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F5 RID: 1013
	[SecurityCritical]
	internal sealed class ICommandToWinRTAdapter
	{
		// Token: 0x06002635 RID: 9781 RVA: 0x000B06F3 File Offset: 0x000AE8F3
		private ICommandToWinRTAdapter()
		{
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x000B06FC File Offset: 0x000AE8FC
		private EventRegistrationToken add_CanExecuteChanged(EventHandler<object> value)
		{
			ICommand command = JitHelpers.UnsafeCast<ICommand>(this);
			EventRegistrationTokenTable<EventHandler> orCreateValue = ICommandToWinRTAdapter.m_weakTable.GetOrCreateValue(command);
			EventHandler eventHandler = ICommandAdapterHelpers.CreateWrapperHandler(value);
			EventRegistrationToken eventRegistrationToken = orCreateValue.AddEventHandler(eventHandler);
			command.CanExecuteChanged += eventHandler;
			return eventRegistrationToken;
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x000B0734 File Offset: 0x000AE934
		private void remove_CanExecuteChanged(EventRegistrationToken token)
		{
			ICommand command = JitHelpers.UnsafeCast<ICommand>(this);
			EventRegistrationTokenTable<EventHandler> orCreateValue = ICommandToWinRTAdapter.m_weakTable.GetOrCreateValue(command);
			EventHandler eventHandler = orCreateValue.ExtractHandler(token);
			if (eventHandler != null)
			{
				command.CanExecuteChanged -= eventHandler;
			}
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x000B0768 File Offset: 0x000AE968
		private bool CanExecute(object parameter)
		{
			ICommand command = JitHelpers.UnsafeCast<ICommand>(this);
			return command.CanExecute(parameter);
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x000B0784 File Offset: 0x000AE984
		private void Execute(object parameter)
		{
			ICommand command = JitHelpers.UnsafeCast<ICommand>(this);
			command.Execute(parameter);
		}

		// Token: 0x04002093 RID: 8339
		private static ConditionalWeakTable<ICommand, EventRegistrationTokenTable<EventHandler>> m_weakTable = new ConditionalWeakTable<ICommand, EventRegistrationTokenTable<EventHandler>>();
	}
}
