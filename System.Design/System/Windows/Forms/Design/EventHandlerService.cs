using System;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides a systematic way to manage event handlers for the current document.</summary>
	// Token: 0x020002DF RID: 735
	public sealed class EventHandlerService : IEventHandlerService
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.EventHandlerService" /> class.</summary>
		/// <param name="focusWnd">The <see cref="T:System.Windows.Forms.Control" /> which is being designed.</param>
		// Token: 0x06001D74 RID: 7540 RVA: 0x000B1E9B File Offset: 0x000B009B
		public EventHandlerService(Control focusWnd)
		{
			this.focusWnd = focusWnd;
		}

		/// <summary>Fires an OnEventHandlerChanged event.</summary>
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06001D75 RID: 7541 RVA: 0x000B1EAA File Offset: 0x000B00AA
		// (remove) Token: 0x06001D76 RID: 7542 RVA: 0x000B1EC3 File Offset: 0x000B00C3
		public event EventHandler EventHandlerChanged
		{
			add
			{
				this.changedEvent = (EventHandler)Delegate.Combine(this.changedEvent, value);
			}
			remove
			{
				this.changedEvent = (EventHandler)Delegate.Remove(this.changedEvent, value);
			}
		}

		/// <summary>Gets the control to which event handlers are attached.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.Control" /> which was attached through the constructor.</returns>
		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x000B1EDC File Offset: 0x000B00DC
		public Control FocusWindow
		{
			get
			{
				return this.focusWnd;
			}
		}

		/// <summary>Gets the currently active event handler of the specified type.</summary>
		/// <param name="handlerType">The type of the handler to get.</param>
		/// <returns>An instance of the handler, or <see langword="null" /> if there is no handler of the requested type.</returns>
		// Token: 0x06001D78 RID: 7544 RVA: 0x000B1EE4 File Offset: 0x000B00E4
		public object GetHandler(Type handlerType)
		{
			if (handlerType == this.lastHandlerType)
			{
				return this.lastHandler;
			}
			for (EventHandlerService.HandlerEntry next = this.handlerHead; next != null; next = next.next)
			{
				if (next.handler != null && handlerType.IsInstanceOfType(next.handler))
				{
					this.lastHandlerType = handlerType;
					this.lastHandler = next.handler;
					return next.handler;
				}
			}
			return null;
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x000B1F4A File Offset: 0x000B014A
		private void OnEventHandlerChanged(EventArgs e)
		{
			if (this.changedEvent != null)
			{
				this.changedEvent(this, e);
			}
		}

		/// <summary>Pops the given handler off of the stack.</summary>
		/// <param name="handler">The handler to remove from the stack.</param>
		// Token: 0x06001D7A RID: 7546 RVA: 0x000B1F64 File Offset: 0x000B0164
		public void PopHandler(object handler)
		{
			for (EventHandlerService.HandlerEntry next = this.handlerHead; next != null; next = next.next)
			{
				if (next.handler == handler)
				{
					this.handlerHead = next.next;
					this.lastHandler = null;
					this.lastHandlerType = null;
					this.OnEventHandlerChanged(EventArgs.Empty);
					return;
				}
			}
		}

		/// <summary>Pushes a new event handler on the stack.</summary>
		/// <param name="handler">The handler to add to the stack.</param>
		// Token: 0x06001D7B RID: 7547 RVA: 0x000B1FB3 File Offset: 0x000B01B3
		public void PushHandler(object handler)
		{
			this.handlerHead = new EventHandlerService.HandlerEntry(handler, this.handlerHead);
			this.lastHandlerType = handler.GetType();
			this.lastHandler = this.handlerHead.handler;
			this.OnEventHandlerChanged(EventArgs.Empty);
		}

		// Token: 0x0400176F RID: 5999
		private object lastHandler;

		// Token: 0x04001770 RID: 6000
		private Type lastHandlerType;

		// Token: 0x04001771 RID: 6001
		private EventHandlerService.HandlerEntry handlerHead;

		// Token: 0x04001772 RID: 6002
		private EventHandler changedEvent;

		// Token: 0x04001773 RID: 6003
		private readonly Control focusWnd;

		// Token: 0x0200056F RID: 1391
		private sealed class HandlerEntry
		{
			// Token: 0x060031E2 RID: 12770 RVA: 0x0010F7BB File Offset: 0x0010D9BB
			public HandlerEntry(object handler, EventHandlerService.HandlerEntry next)
			{
				this.handler = handler;
				this.next = next;
			}

			// Token: 0x04002160 RID: 8544
			public object handler;

			// Token: 0x04002161 RID: 8545
			public EventHandlerService.HandlerEntry next;
		}
	}
}
