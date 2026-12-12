using System;

namespace System.IO
{
	/// <summary>Provides data for the <see cref="E:System.IO.FileSystemWatcher.Error" /> event.</summary>
	// Token: 0x020003FA RID: 1018
	public class ErrorEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.ErrorEventArgs" /> class.</summary>
		/// <param name="exception">An <see cref="T:System.Exception" /> that represents the error that occurred.</param>
		// Token: 0x06002643 RID: 9795 RVA: 0x000B0856 File Offset: 0x000AEA56
		public ErrorEventArgs(Exception exception)
		{
			this.exception = exception;
		}

		/// <summary>Gets the <see cref="T:System.Exception" /> that represents the error that occurred.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that represents the error that occurred.</returns>
		// Token: 0x06002644 RID: 9796 RVA: 0x000B0865 File Offset: 0x000AEA65
		public virtual Exception GetException()
		{
			return this.exception;
		}

		// Token: 0x0400209D RID: 8349
		private Exception exception;
	}
}
