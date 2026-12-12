using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for a cancelable event.</summary>
	// Token: 0x0200051F RID: 1311
	[global::__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class CancelEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.CancelEventArgs" /> class with the <see cref="P:System.ComponentModel.CancelEventArgs.Cancel" /> property set to <see langword="false" />.</summary>
		// Token: 0x060031BA RID: 12730 RVA: 0x000DFA75 File Offset: 0x000DDC75
		[global::__DynamicallyInvokable]
		public CancelEventArgs()
			: this(false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.CancelEventArgs" /> class with the <see cref="P:System.ComponentModel.CancelEventArgs.Cancel" /> property set to the given value.</summary>
		/// <param name="cancel">
		///   <see langword="true" /> to cancel the event; otherwise, <see langword="false" />.</param>
		// Token: 0x060031BB RID: 12731 RVA: 0x000DFA7E File Offset: 0x000DDC7E
		[global::__DynamicallyInvokable]
		public CancelEventArgs(bool cancel)
		{
			this.cancel = cancel;
		}

		/// <summary>Gets or sets a value indicating whether the event should be canceled.</summary>
		/// <returns>
		///   <see langword="true" /> if the event should be canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x000DFA8D File Offset: 0x000DDC8D
		// (set) Token: 0x060031BD RID: 12733 RVA: 0x000DFA95 File Offset: 0x000DDC95
		[global::__DynamicallyInvokable]
		public bool Cancel
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.cancel;
			}
			[global::__DynamicallyInvokable]
			set
			{
				this.cancel = value;
			}
		}

		// Token: 0x04002925 RID: 10533
		private bool cancel;
	}
}
