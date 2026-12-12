using System;

namespace System.Web.Razor.Text
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the token to look for the razor.</summary>
	// Token: 0x02000060 RID: 96
	public class LookaheadToken : IDisposable
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Text.LookaheadToken" /> class.</summary>
		/// <param name="cancelAction">The action to cancel.</param>
		// Token: 0x0600047B RID: 1147 RVA: 0x00011F9B File Offset: 0x0001019B
		public LookaheadToken(Action cancelAction)
		{
			this._cancelAction = cancelAction;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Accepts the token.</summary>
		// Token: 0x0600047C RID: 1148 RVA: 0x00011FAA File Offset: 0x000101AA
		public void Accept()
		{
			this._accepted = true;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Releases the resources used by the current instance of the <see cref="T:System.Web.Razor.Text.LookaheadToken" /> class.</summary>
		// Token: 0x0600047D RID: 1149 RVA: 0x00011FB3 File Offset: 0x000101B3
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Releases the unmanaged resources used by the <see cref="T:System.Web.Razor.Text.LookaheadToken" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x0600047E RID: 1150 RVA: 0x00011FC2 File Offset: 0x000101C2
		protected virtual void Dispose(bool disposing)
		{
			if (!this._accepted)
			{
				this._cancelAction();
			}
		}

		// Token: 0x04000143 RID: 323
		private Action _cancelAction;

		// Token: 0x04000144 RID: 324
		private bool _accepted;
	}
}
