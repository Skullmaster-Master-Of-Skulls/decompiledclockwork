using System;
using System.Collections.Generic;
using System.Linq;

namespace Hangfire.States
{
	// Token: 0x0200005F RID: 95
	public class StateHandlerCollection
	{
		// Token: 0x06000331 RID: 817 RVA: 0x00008190 File Offset: 0x00006390
		public void AddRange(IEnumerable<IStateHandler> handlers)
		{
			if (handlers == null)
			{
				throw new ArgumentNullException("handlers");
			}
			foreach (IStateHandler stateHandler in handlers)
			{
				this.AddHandler(stateHandler);
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000081F4 File Offset: 0x000063F4
		public void AddHandler(IStateHandler handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (handler.StateName == null)
			{
				throw new ArgumentException("The StateName property of the given state handler must be non null.", "handler");
			}
			if (!this._handlers.ContainsKey(handler.StateName))
			{
				this._handlers.Add(handler.StateName, new List<IStateHandler>());
			}
			this._handlers[handler.StateName].Add(handler);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00008274 File Offset: 0x00006474
		public IEnumerable<IStateHandler> GetHandlers(string stateName)
		{
			if (stateName == null || !this._handlers.ContainsKey(stateName))
			{
				return Enumerable.Empty<IStateHandler>();
			}
			return this._handlers[stateName].ToArray();
		}

		// Token: 0x040000E1 RID: 225
		private readonly Dictionary<string, List<IStateHandler>> _handlers = new Dictionary<string, List<IStateHandler>>();
	}
}
