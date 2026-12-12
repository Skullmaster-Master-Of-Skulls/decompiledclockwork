using System;

namespace NLog.Common
{
	/// <summary>
	/// Asynchronous action with one argument.
	/// </summary>
	/// <typeparam name="T">Type of the argument.</typeparam>
	/// <param name="argument">Argument to the action.</param>
	/// <param name="asyncContinuation">Continuation to be invoked at the end of action.</param>
	// Token: 0x02000025 RID: 37
	// (Invoke) Token: 0x06000063 RID: 99
	public delegate void AsynchronousAction<T>(T argument, AsyncContinuation asyncContinuation);
}
