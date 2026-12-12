using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BD RID: 957
	internal sealed class System_StackDebugView<T>
	{
		// Token: 0x06002403 RID: 9219 RVA: 0x000A8F1E File Offset: 0x000A711E
		public System_StackDebugView(Stack<T> stack)
		{
			if (stack == null)
			{
				throw new ArgumentNullException("stack");
			}
			this.stack = stack;
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06002404 RID: 9220 RVA: 0x000A8F3B File Offset: 0x000A713B
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.stack.ToArray();
			}
		}

		// Token: 0x04001FE5 RID: 8165
		private Stack<T> stack;
	}
}
