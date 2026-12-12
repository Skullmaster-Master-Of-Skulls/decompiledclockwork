using System;

namespace System.Diagnostics
{
	/// <summary>Provides data for the <see cref="E:System.Diagnostics.Process.OutputDataReceived" /> and <see cref="E:System.Diagnostics.Process.ErrorDataReceived" /> events.</summary>
	// Token: 0x020004C3 RID: 1219
	public class DataReceivedEventArgs : EventArgs
	{
		// Token: 0x06002D84 RID: 11652 RVA: 0x000CCBE9 File Offset: 0x000CADE9
		internal DataReceivedEventArgs(string data)
		{
			this._data = data;
		}

		/// <summary>Gets the line of characters that was written to a redirected <see cref="T:System.Diagnostics.Process" /> output stream.</summary>
		/// <returns>The line that was written by an associated <see cref="T:System.Diagnostics.Process" /> to its redirected <see cref="P:System.Diagnostics.Process.StandardOutput" /> or <see cref="P:System.Diagnostics.Process.StandardError" /> stream.</returns>
		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002D85 RID: 11653 RVA: 0x000CCBF8 File Offset: 0x000CADF8
		public string Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x04002716 RID: 10006
		internal string _data;
	}
}
