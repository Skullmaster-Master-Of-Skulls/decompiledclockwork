using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for events that can be handled completely in an event handler.</summary>
	// Token: 0x02000554 RID: 1364
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class HandledEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.HandledEventArgs" /> class with a default <see cref="P:System.ComponentModel.HandledEventArgs.Handled" /> property value of <see langword="false" />.</summary>
		// Token: 0x06003340 RID: 13120 RVA: 0x000E35DE File Offset: 0x000E17DE
		public HandledEventArgs()
			: this(false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.HandledEventArgs" /> class with the specified default value for the <see cref="P:System.ComponentModel.HandledEventArgs.Handled" /> property.</summary>
		/// <param name="defaultHandledValue">The default value for the <see cref="P:System.ComponentModel.HandledEventArgs.Handled" /> property.</param>
		// Token: 0x06003341 RID: 13121 RVA: 0x000E35E7 File Offset: 0x000E17E7
		public HandledEventArgs(bool defaultHandledValue)
		{
			this.handled = defaultHandledValue;
		}

		/// <summary>Gets or sets a value that indicates whether the event handler has completely handled the event or whether the system should continue its own processing.</summary>
		/// <returns>
		///   <see langword="true" /> if the event has been completely handled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06003342 RID: 13122 RVA: 0x000E35F6 File Offset: 0x000E17F6
		// (set) Token: 0x06003343 RID: 13123 RVA: 0x000E35FE File Offset: 0x000E17FE
		public bool Handled
		{
			get
			{
				return this.handled;
			}
			set
			{
				this.handled = value;
			}
		}

		// Token: 0x040029A0 RID: 10656
		private bool handled;
	}
}
