using System;

namespace System.Web.Mvc.Async
{
	/// <summary>Provides a container for the asynchronous manager object.</summary>
	// Token: 0x02000102 RID: 258
	public interface IAsyncManagerContainer
	{
		/// <summary>Gets the asynchronous manager object.</summary>
		/// <returns>The asynchronous manager object.</returns>
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000690 RID: 1680
		AsyncManager AsyncManager { get; }
	}
}
