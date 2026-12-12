using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a simple list of delegates. This class cannot be inherited.</summary>
	// Token: 0x0200054F RID: 1359
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public sealed class EventHandlerList : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.EventHandlerList" /> class.</summary>
		// Token: 0x0600331C RID: 13084 RVA: 0x000E30D5 File Offset: 0x000E12D5
		public EventHandlerList()
		{
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x000E30DD File Offset: 0x000E12DD
		internal EventHandlerList(Component parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets or sets the delegate for the specified object.</summary>
		/// <param name="key">An object to find in the list.</param>
		/// <returns>The delegate for the specified key, or <see langword="null" /> if a delegate does not exist.</returns>
		// Token: 0x17000C7E RID: 3198
		public Delegate this[object key]
		{
			get
			{
				EventHandlerList.ListEntry listEntry = null;
				if (this.parent == null || this.parent.CanRaiseEventsInternal)
				{
					listEntry = this.Find(key);
				}
				if (listEntry != null)
				{
					return listEntry.handler;
				}
				return null;
			}
			set
			{
				EventHandlerList.ListEntry listEntry = this.Find(key);
				if (listEntry != null)
				{
					listEntry.handler = value;
					return;
				}
				this.head = new EventHandlerList.ListEntry(key, value, this.head);
			}
		}

		/// <summary>Adds a delegate to the list.</summary>
		/// <param name="key">The object that owns the event.</param>
		/// <param name="value">The delegate to add to the list.</param>
		// Token: 0x06003320 RID: 13088 RVA: 0x000E3158 File Offset: 0x000E1358
		public void AddHandler(object key, Delegate value)
		{
			EventHandlerList.ListEntry listEntry = this.Find(key);
			if (listEntry != null)
			{
				listEntry.handler = Delegate.Combine(listEntry.handler, value);
				return;
			}
			this.head = new EventHandlerList.ListEntry(key, value, this.head);
		}

		/// <summary>Adds a list of delegates to the current list.</summary>
		/// <param name="listToAddFrom">The list to add.</param>
		// Token: 0x06003321 RID: 13089 RVA: 0x000E3198 File Offset: 0x000E1398
		public void AddHandlers(EventHandlerList listToAddFrom)
		{
			for (EventHandlerList.ListEntry next = listToAddFrom.head; next != null; next = next.next)
			{
				this.AddHandler(next.key, next.handler);
			}
		}

		/// <summary>Disposes the delegate list.</summary>
		// Token: 0x06003322 RID: 13090 RVA: 0x000E31CA File Offset: 0x000E13CA
		public void Dispose()
		{
			this.head = null;
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x000E31D4 File Offset: 0x000E13D4
		private EventHandlerList.ListEntry Find(object key)
		{
			EventHandlerList.ListEntry next = this.head;
			while (next != null && next.key != key)
			{
				next = next.next;
			}
			return next;
		}

		/// <summary>Removes a delegate from the list.</summary>
		/// <param name="key">The object that owns the event.</param>
		/// <param name="value">The delegate to remove from the list.</param>
		// Token: 0x06003324 RID: 13092 RVA: 0x000E3200 File Offset: 0x000E1400
		public void RemoveHandler(object key, Delegate value)
		{
			EventHandlerList.ListEntry listEntry = this.Find(key);
			if (listEntry != null)
			{
				listEntry.handler = Delegate.Remove(listEntry.handler, value);
			}
		}

		// Token: 0x04002999 RID: 10649
		private EventHandlerList.ListEntry head;

		// Token: 0x0400299A RID: 10650
		private Component parent;

		// Token: 0x0200088F RID: 2191
		private sealed class ListEntry
		{
			// Token: 0x06004563 RID: 17763 RVA: 0x001221B5 File Offset: 0x001203B5
			public ListEntry(object key, Delegate handler, EventHandlerList.ListEntry next)
			{
				this.next = next;
				this.key = key;
				this.handler = handler;
			}

			// Token: 0x040037A4 RID: 14244
			internal EventHandlerList.ListEntry next;

			// Token: 0x040037A5 RID: 14245
			internal object key;

			// Token: 0x040037A6 RID: 14246
			internal Delegate handler;
		}
	}
}
