using System;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	/// <summary>Provides a way to group a series of design-time actions to improve performance and enable most types of changes to be undone.</summary>
	// Token: 0x020005D3 RID: 1491
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class DesignerTransaction : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerTransaction" /> class with no description.</summary>
		// Token: 0x0600376F RID: 14191 RVA: 0x000EFC71 File Offset: 0x000EDE71
		protected DesignerTransaction()
			: this("")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerTransaction" /> class using the specified transaction description.</summary>
		/// <param name="description">A description for this transaction.</param>
		// Token: 0x06003770 RID: 14192 RVA: 0x000EFC7E File Offset: 0x000EDE7E
		protected DesignerTransaction(string description)
		{
			this.desc = description;
		}

		/// <summary>Gets a value indicating whether the transaction was canceled.</summary>
		/// <returns>
		///   <see langword="true" /> if the transaction was canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06003771 RID: 14193 RVA: 0x000EFC8D File Offset: 0x000EDE8D
		public bool Canceled
		{
			get
			{
				return this.canceled;
			}
		}

		/// <summary>Gets a value indicating whether the transaction was committed.</summary>
		/// <returns>
		///   <see langword="true" /> if the transaction was committed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06003772 RID: 14194 RVA: 0x000EFC95 File Offset: 0x000EDE95
		public bool Committed
		{
			get
			{
				return this.committed;
			}
		}

		/// <summary>Gets a description for the transaction.</summary>
		/// <returns>A description for the transaction.</returns>
		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06003773 RID: 14195 RVA: 0x000EFC9D File Offset: 0x000EDE9D
		public string Description
		{
			get
			{
				return this.desc;
			}
		}

		/// <summary>Cancels the transaction and attempts to roll back the changes made by the events of the transaction.</summary>
		// Token: 0x06003774 RID: 14196 RVA: 0x000EFCA5 File Offset: 0x000EDEA5
		public void Cancel()
		{
			if (!this.canceled && !this.committed)
			{
				this.canceled = true;
				GC.SuppressFinalize(this);
				this.suppressedFinalization = true;
				this.OnCancel();
			}
		}

		/// <summary>Commits this transaction.</summary>
		// Token: 0x06003775 RID: 14197 RVA: 0x000EFCD1 File Offset: 0x000EDED1
		public void Commit()
		{
			if (!this.committed && !this.canceled)
			{
				this.committed = true;
				GC.SuppressFinalize(this);
				this.suppressedFinalization = true;
				this.OnCommit();
			}
		}

		/// <summary>Raises the <see langword="Cancel" /> event.</summary>
		// Token: 0x06003776 RID: 14198
		protected abstract void OnCancel();

		/// <summary>Performs the actual work of committing a transaction.</summary>
		// Token: 0x06003777 RID: 14199
		protected abstract void OnCommit();

		// Token: 0x06003778 RID: 14200 RVA: 0x000EFD00 File Offset: 0x000EDF00
		~DesignerTransaction()
		{
			this.Dispose(false);
		}

		/// <summary>Releases all resources used by the <see cref="T:System.ComponentModel.Design.DesignerTransaction" />.</summary>
		// Token: 0x06003779 RID: 14201 RVA: 0x000EFD30 File Offset: 0x000EDF30
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			if (!this.suppressedFinalization)
			{
				GC.SuppressFinalize(this);
			}
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.ComponentModel.Design.DesignerTransaction" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x0600377A RID: 14202 RVA: 0x000EFD47 File Offset: 0x000EDF47
		protected virtual void Dispose(bool disposing)
		{
			this.Cancel();
		}

		// Token: 0x04002ADA RID: 10970
		private bool committed;

		// Token: 0x04002ADB RID: 10971
		private bool canceled;

		// Token: 0x04002ADC RID: 10972
		private bool suppressedFinalization;

		// Token: 0x04002ADD RID: 10973
		private string desc;
	}
}
