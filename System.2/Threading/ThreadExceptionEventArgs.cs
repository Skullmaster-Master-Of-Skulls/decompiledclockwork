using System;

namespace System.Threading
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.Application.ThreadException" /> event.</summary>
	// Token: 0x020003D6 RID: 982
	public class ThreadExceptionEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ThreadExceptionEventArgs" /> class.</summary>
		/// <param name="t">The <see cref="T:System.Exception" /> that occurred.</param>
		// Token: 0x060025CB RID: 9675 RVA: 0x000AFB5E File Offset: 0x000ADD5E
		public ThreadExceptionEventArgs(Exception t)
		{
			this.exception = t;
		}

		/// <summary>Gets the <see cref="T:System.Exception" /> that occurred.</summary>
		/// <returns>The <see cref="T:System.Exception" /> that occurred.</returns>
		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x060025CC RID: 9676 RVA: 0x000AFB6D File Offset: 0x000ADD6D
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x04002057 RID: 8279
		private Exception exception;
	}
}
