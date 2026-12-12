using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.BindingSource.AddingNew" /> event.</summary>
	// Token: 0x0200050A RID: 1290
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class AddingNewEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AddingNewEventArgs" /> class using no parameters.</summary>
		// Token: 0x060030ED RID: 12525 RVA: 0x000DE1DA File Offset: 0x000DC3DA
		public AddingNewEventArgs()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AddingNewEventArgs" /> class using the specified object as the new item.</summary>
		/// <param name="newObject">An <see cref="T:System.Object" /> to use as the new item value.</param>
		// Token: 0x060030EE RID: 12526 RVA: 0x000DE1E2 File Offset: 0x000DC3E2
		public AddingNewEventArgs(object newObject)
		{
			this.newObject = newObject;
		}

		/// <summary>Gets or sets the object to be added to the binding list.</summary>
		/// <returns>The <see cref="T:System.Object" /> to be added as a new item to the associated collection.</returns>
		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060030EF RID: 12527 RVA: 0x000DE1F1 File Offset: 0x000DC3F1
		// (set) Token: 0x060030F0 RID: 12528 RVA: 0x000DE1F9 File Offset: 0x000DC3F9
		public object NewObject
		{
			get
			{
				return this.newObject;
			}
			set
			{
				this.newObject = value;
			}
		}

		// Token: 0x040028E8 RID: 10472
		private object newObject;
	}
}
