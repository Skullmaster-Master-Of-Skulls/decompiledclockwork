using System;

namespace System.Web.Mvc
{
	/// <summary>Used to create an <see cref="T:System.Web.Mvc.IActionInvoker" /> instance for the current request.</summary>
	// Token: 0x02000032 RID: 50
	public interface IActionInvokerFactory
	{
		/// <summary>Creates an instance of action invoker for the current request.</summary>
		/// <returns>The created <see cref="T:System.Web.Mvc.IActionInvoker" />.</returns>
		// Token: 0x06000109 RID: 265
		IActionInvoker CreateInstance();
	}
}
