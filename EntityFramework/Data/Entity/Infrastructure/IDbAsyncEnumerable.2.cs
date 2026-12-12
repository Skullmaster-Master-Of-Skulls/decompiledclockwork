using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Asynchronous version of the <see cref="T:System.Collections.Generic.IEnumerable`1" /> interface that allows elements of the enumerable sequence to be retrieved asynchronously.
	/// This interface is used to interact with Entity Framework queries and shouldn't be implemented by custom classes.
	/// </summary>
	/// <typeparam name="T"> The type of objects to enumerate. </typeparam>
	// Token: 0x02000296 RID: 662
	public interface IDbAsyncEnumerable<out T> : IDbAsyncEnumerable
	{
		/// <summary>
		/// Gets an enumerator that can be used to asynchronously enumerate the sequence.
		/// </summary>
		/// <returns> Enumerator for asynchronous enumeration over the sequence. </returns>
		// Token: 0x06001775 RID: 6005
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		IDbAsyncEnumerator<T> GetAsyncEnumerator();
	}
}
