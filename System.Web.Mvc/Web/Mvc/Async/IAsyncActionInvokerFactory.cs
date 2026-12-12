using System;

namespace System.Web.Mvc.Async
{
	/// <summary>Used to create an <see cref="T:System.Web.Mvc.Async.IAsyncActionInvoker" /> instance for the current request.</summary>
	// Token: 0x02000030 RID: 48
	public interface IAsyncActionInvokerFactory
	{
		/// <summary>Creates an instance of async action invoker for the current request.</summary>
		/// <returns>The created <see cref="T:System.Web.Mvc.Async.IAsyncActionInvoker" />.</returns>
		// Token: 0x060000F4 RID: 244
		IAsyncActionInvoker CreateInstance();
	}
}
