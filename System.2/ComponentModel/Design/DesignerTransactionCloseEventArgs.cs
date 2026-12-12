using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.Design.IDesignerHost.TransactionClosed" /> and <see cref="E:System.ComponentModel.Design.IDesignerHost.TransactionClosing" /> events.</summary>
	// Token: 0x020005D4 RID: 1492
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignerTransactionCloseEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerTransactionCloseEventArgs" /> class, using the specified value that indicates whether the designer called <see cref="M:System.ComponentModel.Design.DesignerTransaction.Commit" /> on the transaction.</summary>
		/// <param name="commit">A value indicating whether the transaction was committed.</param>
		// Token: 0x0600377B RID: 14203 RVA: 0x000EFD4F File Offset: 0x000EDF4F
		[Obsolete("This constructor is obsolete. Use DesignerTransactionCloseEventArgs(bool, bool) instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public DesignerTransactionCloseEventArgs(bool commit)
			: this(commit, true)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerTransactionCloseEventArgs" /> class.</summary>
		/// <param name="commit">A value indicating whether the transaction was committed.</param>
		/// <param name="lastTransaction">
		///   <see langword="true" /> if this is the last transaction to close; otherwise, <see langword="false" />.</param>
		// Token: 0x0600377C RID: 14204 RVA: 0x000EFD59 File Offset: 0x000EDF59
		public DesignerTransactionCloseEventArgs(bool commit, bool lastTransaction)
		{
			this.commit = commit;
			this.lastTransaction = lastTransaction;
		}

		/// <summary>Indicates whether the designer called <see cref="M:System.ComponentModel.Design.DesignerTransaction.Commit" /> on the transaction.</summary>
		/// <returns>
		///   <see langword="true" /> if the designer called <see cref="M:System.ComponentModel.Design.DesignerTransaction.Commit" /> on the transaction; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x0600377D RID: 14205 RVA: 0x000EFD6F File Offset: 0x000EDF6F
		public bool TransactionCommitted
		{
			get
			{
				return this.commit;
			}
		}

		/// <summary>Gets a value indicating whether this is the last transaction to close.</summary>
		/// <returns>
		///   <see langword="true" />, if this is the last transaction to close; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x0600377E RID: 14206 RVA: 0x000EFD77 File Offset: 0x000EDF77
		public bool LastTransaction
		{
			get
			{
				return this.lastTransaction;
			}
		}

		// Token: 0x04002ADE RID: 10974
		private bool commit;

		// Token: 0x04002ADF RID: 10975
		private bool lastTransaction;
	}
}
