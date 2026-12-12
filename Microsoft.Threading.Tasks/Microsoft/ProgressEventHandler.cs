using System;

namespace Microsoft
{
	/// <summary>Event handler for progress reports.</summary>
	/// <typeparam name="T">Specifies the type of data for the progress report.</typeparam>
	/// <param name="sender">The sender of the report.</param>
	/// <param name="value">The reported value.</param>
	// Token: 0x02000004 RID: 4
	// (Invoke) Token: 0x0600000B RID: 11
	public delegate void ProgressEventHandler<T>(object sender, T value);
}
