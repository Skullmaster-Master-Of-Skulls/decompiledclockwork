using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.Data.DataColumnCollection.CollectionChanged" /> event.</summary>
	// Token: 0x02000524 RID: 1316
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class CollectionChangeEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.CollectionChangeEventArgs" /> class.</summary>
		/// <param name="action">One of the <see cref="T:System.ComponentModel.CollectionChangeAction" /> values that specifies how the collection changed.</param>
		/// <param name="element">An <see cref="T:System.Object" /> that specifies the instance of the collection where the change occurred.</param>
		// Token: 0x060031DB RID: 12763 RVA: 0x000DFE20 File Offset: 0x000DE020
		public CollectionChangeEventArgs(CollectionChangeAction action, object element)
		{
			this.action = action;
			this.element = element;
		}

		/// <summary>Gets an action that specifies how the collection changed.</summary>
		/// <returns>One of the <see cref="T:System.ComponentModel.CollectionChangeAction" /> values.</returns>
		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x000DFE36 File Offset: 0x000DE036
		public virtual CollectionChangeAction Action
		{
			get
			{
				return this.action;
			}
		}

		/// <summary>Gets the instance of the collection with the change.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the instance of the collection with the change, or <see langword="null" /> if you refresh the collection.</returns>
		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x060031DD RID: 12765 RVA: 0x000DFE3E File Offset: 0x000DE03E
		public virtual object Element
		{
			get
			{
				return this.element;
			}
		}

		// Token: 0x0400293A RID: 10554
		private CollectionChangeAction action;

		// Token: 0x0400293B RID: 10555
		private object element;
	}
}
