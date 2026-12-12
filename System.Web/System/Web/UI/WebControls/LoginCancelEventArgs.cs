using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for a cancelable event.</summary>
	// Token: 0x0200045E RID: 1118
	public class LoginCancelEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.LoginCancelEventArgs" /> class with the <see cref="P:System.Web.UI.WebControls.LoginCancelEventArgs.Cancel" /> property set to <see langword="false" />.</summary>
		// Token: 0x0600366D RID: 13933 RVA: 0x000B0221 File Offset: 0x000AE421
		public LoginCancelEventArgs()
			: this(false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.LoginCancelEventArgs" /> class with the <see cref="P:System.Web.UI.WebControls.LoginCancelEventArgs.Cancel" /> property set to the specified value.</summary>
		/// <param name="cancel">
		///       <see langword="true" /> to cancel the event; otherwise, <see langword="false" />.</param>
		// Token: 0x0600366E RID: 13934 RVA: 0x000B022A File Offset: 0x000AE42A
		public LoginCancelEventArgs(bool cancel)
		{
			this._cancel = cancel;
		}

		/// <summary>Gets or sets a value indicating whether the event should be canceled.</summary>
		/// <returns>
		///     <see langword="true" /> if the event should be canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x0600366F RID: 13935 RVA: 0x000B0239 File Offset: 0x000AE439
		// (set) Token: 0x06003670 RID: 13936 RVA: 0x000B0241 File Offset: 0x000AE441
		public bool Cancel
		{
			get
			{
				return this._cancel;
			}
			set
			{
				this._cancel = value;
			}
		}

		// Token: 0x04002202 RID: 8706
		private bool _cancel;
	}
}
