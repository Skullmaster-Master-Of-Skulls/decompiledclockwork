using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see langword="SendMailError" /> event of controls such as the <see cref="T:System.Web.UI.WebControls.ChangePassword" /> control, the <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control, and the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control. </summary>
	// Token: 0x020004C1 RID: 1217
	public class SendMailErrorEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SendMailErrorEventArgs" /> class. </summary>
		/// <param name="e">An <see cref="T:System.Exception" /> object containing the exception.</param>
		// Token: 0x06003CA1 RID: 15521 RVA: 0x000C4482 File Offset: 0x000C2682
		public SendMailErrorEventArgs(Exception e)
		{
			this._exception = e;
		}

		/// <summary>Returns the exception thrown by an SMTP mail service when an e-mail message cannot be sent.</summary>
		/// <returns>An <see cref="T:System.Exception" /> object that contains the exception.</returns>
		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06003CA2 RID: 15522 RVA: 0x000C4491 File Offset: 0x000C2691
		// (set) Token: 0x06003CA3 RID: 15523 RVA: 0x000C4499 File Offset: 0x000C2699
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
			set
			{
				this._exception = value;
			}
		}

		/// <summary>Indicates if the SMTP exception that is contained in the <see cref="P:System.Web.UI.WebControls.SendMailErrorEventArgs.Exception" /> property has been handled.</summary>
		/// <returns>If <see langword="true" />, the exception is consumed and handled by the <see cref="T:System.Web.UI.WebControls.SendMailErrorEventHandler" /> delegate. If <see langword="false" />, the exception is rethrown, including the original call stack and error message.The default is <see langword="false" />.</returns>
		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06003CA4 RID: 15524 RVA: 0x000C44A2 File Offset: 0x000C26A2
		// (set) Token: 0x06003CA5 RID: 15525 RVA: 0x000C44AA File Offset: 0x000C26AA
		public bool Handled
		{
			get
			{
				return this._handled;
			}
			set
			{
				this._handled = value;
			}
		}

		// Token: 0x0400238D RID: 9101
		private Exception _exception;

		// Token: 0x0400238E RID: 9102
		private bool _handled;
	}
}
