using System;
using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F6 RID: 1014
	internal static class ICommandAdapterHelpers
	{
		// Token: 0x0600263B RID: 9787 RVA: 0x000B07AC File Offset: 0x000AE9AC
		internal static EventHandler<object> CreateWrapperHandler(EventHandler handler)
		{
			return delegate(object sender, object e)
			{
				EventArgs e2 = e as EventArgs;
				handler(sender, (e2 == null) ? EventArgs.Empty : e2);
			};
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000B07D4 File Offset: 0x000AE9D4
		internal static EventHandler CreateWrapperHandler(EventHandler<object> handler)
		{
			return delegate(object sender, EventArgs e)
			{
				handler(sender, e);
			};
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x000B07FC File Offset: 0x000AE9FC
		internal static EventHandler<object> GetValueFromEquivalentKey(ConditionalWeakTable<EventHandler, EventHandler<object>> table, EventHandler key, ConditionalWeakTable<EventHandler, EventHandler<object>>.CreateValueCallback callback)
		{
			EventHandler<object> eventHandler;
			if (table.FindEquivalentKeyUnsafe(key, out eventHandler) == null)
			{
				eventHandler = callback(key);
				table.Add(key, eventHandler);
			}
			return eventHandler;
		}
	}
}
