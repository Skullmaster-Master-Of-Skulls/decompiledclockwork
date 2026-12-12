using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Asynchronous version of the <see cref="T:System.Collections.IEnumerator" /> interface that allows elements to be retrieved asynchronously.
	/// This interface is used to interact with Entity Framework queries and shouldn't be implemented by custom classes.
	/// </summary>
	// Token: 0x0200029D RID: 669
	public interface IDbAsyncEnumerator : IDisposable
	{
		/// <summary>
		/// Advances the enumerator to the next element in the sequence, returning the result asynchronously.
		/// </summary>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains true if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the sequence.
		/// </returns>
		// Token: 0x060017DB RID: 6107
		Task<bool> MoveNextAsync(CancellationToken cancellationToken);

		/// <summary>
		/// Gets the current element in the iteration.
		/// </summary>
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060017DC RID: 6108
		object Current { get; }
	}
}
