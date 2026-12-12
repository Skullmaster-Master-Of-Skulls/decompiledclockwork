using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Asynchronous version of the <see cref="T:System.Collections.IEnumerable" /> interface that allows elements to be retrieved asynchronously.
	/// This interface is used to interact with Entity Framework queries and shouldn't be implemented by custom classes.
	/// </summary>
	// Token: 0x02000294 RID: 660
	public interface IDbAsyncEnumerable
	{
		/// <summary>
		/// Gets an enumerator that can be used to asynchronously enumerate the sequence.
		/// </summary>
		/// <returns> Enumerator for asynchronous enumeration over the sequence. </returns>
		// Token: 0x06001716 RID: 5910
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		IDbAsyncEnumerator GetAsyncEnumerator();
	}
}
