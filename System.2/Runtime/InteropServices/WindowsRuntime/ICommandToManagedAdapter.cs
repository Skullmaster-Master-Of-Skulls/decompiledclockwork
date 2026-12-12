using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F4 RID: 1012
	[SecurityCritical]
	internal sealed class ICommandToManagedAdapter
	{
		// Token: 0x0600262F RID: 9775 RVA: 0x000B0612 File Offset: 0x000AE812
		private ICommandToManagedAdapter()
		{
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06002630 RID: 9776 RVA: 0x000B061C File Offset: 0x000AE81C
		// (remove) Token: 0x06002631 RID: 9777 RVA: 0x000B066C File Offset: 0x000AE86C
		private event EventHandler CanExecuteChanged
		{
			add
			{
				ICommand_WinRT command_WinRT = JitHelpers.UnsafeCast<ICommand_WinRT>(this);
				Func<EventHandler<object>, EventRegistrationToken> func = new Func<EventHandler<object>, EventRegistrationToken>(command_WinRT.add_CanExecuteChanged);
				Action<EventRegistrationToken> action = new Action<EventRegistrationToken>(command_WinRT.remove_CanExecuteChanged);
				EventHandler<object> value2 = ICommandToManagedAdapter.m_weakTable.GetValue(value, new ConditionalWeakTable<EventHandler, EventHandler<object>>.CreateValueCallback(ICommandAdapterHelpers.CreateWrapperHandler));
				WindowsRuntimeMarshal.AddEventHandler<EventHandler<object>>(func, action, value2);
			}
			remove
			{
				ICommand_WinRT command_WinRT = JitHelpers.UnsafeCast<ICommand_WinRT>(this);
				Action<EventRegistrationToken> action = new Action<EventRegistrationToken>(command_WinRT.remove_CanExecuteChanged);
				EventHandler<object> valueFromEquivalentKey = ICommandAdapterHelpers.GetValueFromEquivalentKey(ICommandToManagedAdapter.m_weakTable, value, new ConditionalWeakTable<EventHandler, EventHandler<object>>.CreateValueCallback(ICommandAdapterHelpers.CreateWrapperHandler));
				WindowsRuntimeMarshal.RemoveEventHandler<EventHandler<object>>(action, valueFromEquivalentKey);
			}
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x000B06B0 File Offset: 0x000AE8B0
		private bool CanExecute(object parameter)
		{
			ICommand_WinRT command_WinRT = JitHelpers.UnsafeCast<ICommand_WinRT>(this);
			return command_WinRT.CanExecute(parameter);
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x000B06CC File Offset: 0x000AE8CC
		private void Execute(object parameter)
		{
			ICommand_WinRT command_WinRT = JitHelpers.UnsafeCast<ICommand_WinRT>(this);
			command_WinRT.Execute(parameter);
		}

		// Token: 0x04002092 RID: 8338
		private static ConditionalWeakTable<EventHandler, EventHandler<object>> m_weakTable = new ConditionalWeakTable<EventHandler, EventHandler<object>>();
	}
}
