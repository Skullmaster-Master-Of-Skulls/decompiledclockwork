using System;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Asynchronous version of the <see cref="T:System.Collections.Generic.IEnumerator`1" />  interface that allows elements to be retrieved asynchronously.
	/// This interface is used to interact with Entity Framework queries and shouldn't be implemented by custom classes.
	/// </summary>
	/// <typeparam name="T"> The type of objects to enumerate. </typeparam>
	// Token: 0x020002A1 RID: 673
	public interface IDbAsyncEnumerator<out T> : IDbAsyncEnumerator, IDisposable
	{
		/// <summary>
		/// Gets the current element in the iteration.
		/// </summary>
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060017ED RID: 6125
		T Current { get; }
	}
}
