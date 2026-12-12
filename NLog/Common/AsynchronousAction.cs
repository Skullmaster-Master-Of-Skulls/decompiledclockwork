using System;

namespace NLog.Common
{
	/// <summary>
	/// Asynchronous action.
	/// </summary>
	/// <param name="asyncContinuation">Continuation to be invoked at the end of action.</param>
	// Token: 0x02000024 RID: 36
	// (Invoke) Token: 0x0600005F RID: 95
	public delegate void AsynchronousAction(AsyncContinuation asyncContinuation);
}
