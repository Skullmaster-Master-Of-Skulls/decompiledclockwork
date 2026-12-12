using System;

namespace NLog.Common
{
	/// <summary>
	/// Asynchronous continuation delegate - function invoked at the end of asynchronous
	/// processing.
	/// </summary>
	/// <param name="exception">Exception during asynchronous processing or null if no exception
	/// was thrown.</param>
	// Token: 0x02000022 RID: 34
	// (Invoke) Token: 0x06000051 RID: 81
	public delegate void AsyncContinuation(Exception exception);
}
