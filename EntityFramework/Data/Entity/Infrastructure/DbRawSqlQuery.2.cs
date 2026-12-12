using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Represents a SQL query for non-entities that is created from a <see cref="T:System.Data.Entity.DbContext" />
	/// and is executed using the connection from that context.
	/// Instances of this class are obtained from the <see cref="P:System.Data.Entity.DbContext.Database" /> instance.
	/// The query is not executed when this object is created; it is executed
	/// each time it is enumerated, for example by using <c>foreach</c>.
	/// SQL queries for entities are created using <see cref="M:System.Data.Entity.DbSet`1.SqlQuery(System.String,System.Object[])" />.
	/// See <see cref="T:System.Data.Entity.Infrastructure.DbRawSqlQuery" /> for a non-generic version of this class.
	/// </summary>
	/// <typeparam name="TElement">The type of elements returned by the query.</typeparam>
	// Token: 0x0200029B RID: 667
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
	public class DbRawSqlQuery<TElement> : IEnumerable<TElement>, IEnumerable, IListSource, IDbAsyncEnumerable<TElement>, IDbAsyncEnumerable
	{
		// Token: 0x06001793 RID: 6035 RVA: 0x00078996 File Offset: 0x00076B96
		internal DbRawSqlQuery(InternalSqlQuery internalQuery)
		{
			this._internalQuery = internalQuery;
		}

		/// <summary>
		/// Returns a new query that will stream the results instead of buffering.
		/// </summary>
		/// <returns> A new query with AsStreaming applied. </returns>
		// Token: 0x06001794 RID: 6036 RVA: 0x000789A5 File Offset: 0x00076BA5
		[Obsolete("Queries are now streaming by default unless a retrying ExecutionStrategy is used. Calling this method will have no effect.")]
		public virtual DbRawSqlQuery<TElement> AsStreaming()
		{
			if (this._internalQuery != null)
			{
				return new DbRawSqlQuery<TElement>(this._internalQuery.AsStreaming());
			}
			return this;
		}

		/// <summary>
		/// Returns an <see cref="T:System.Collections.Generic.IEnumerator`1" /> which when enumerated will execute the SQL query against the database.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.Generic.IEnumerator`1" /> object that can be used to iterate through the elements.
		/// </returns>
		// Token: 0x06001795 RID: 6037 RVA: 0x000789C1 File Offset: 0x00076BC1
		public virtual IEnumerator<TElement> GetEnumerator()
		{
			return (IEnumerator<TElement>)this.GetInternalQueryWithCheck("GetEnumerator").GetEnumerator();
		}

		/// <summary>
		/// Returns an <see cref="T:System.Collections.IEnumerator" /> which when enumerated will execute the SQL query against the database.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the elements.
		/// </returns>
		// Token: 0x06001796 RID: 6038 RVA: 0x000789D8 File Offset: 0x00076BD8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Returns an <see cref="T:System.Data.Entity.Infrastructure.IDbAsyncEnumerable`1" /> which when enumerated will execute the SQL query against the database.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Data.Entity.Infrastructure.IDbAsyncEnumerable`1" /> object that can be used to iterate through the elements.
		/// </returns>
		// Token: 0x06001797 RID: 6039 RVA: 0x000789E0 File Offset: 0x00076BE0
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IDbAsyncEnumerator<TElement> IDbAsyncEnumerable<TElement>.GetAsyncEnumerator()
		{
			return (IDbAsyncEnumerator<TElement>)this.GetInternalQueryWithCheck("IDbAsyncEnumerable<TElement>.GetAsyncEnumerator").GetAsyncEnumerator();
		}

		/// <summary>
		/// Returns an <see cref="T:System.Data.Entity.Infrastructure.IDbAsyncEnumerable" /> which when enumerated will execute the SQL query against the database.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Data.Entity.Infrastructure.IDbAsyncEnumerable" /> object that can be used to iterate through the elements.
		/// </returns>
		// Token: 0x06001798 RID: 6040 RVA: 0x000789F7 File Offset: 0x00076BF7
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IDbAsyncEnumerator IDbAsyncEnumerable.GetAsyncEnumerator()
		{
			return this._internalQuery.GetAsyncEnumerator();
		}

		/// <summary>
		/// Asynchronously enumerates the query results and performs the specified action on each element.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="action"> The action to be executed. </param>
		/// <returns> A task that represents the asynchronous operation. </returns>
		// Token: 0x06001799 RID: 6041 RVA: 0x00078A04 File Offset: 0x00076C04
		public Task ForEachAsync(Action<TElement> action)
		{
			Check.NotNull<Action<TElement>>(action, "action");
			return this.ForEachAsync<TElement>(action, CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously enumerates the query results and performs the specified action on each element.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="action"> The action to be executed. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns> A task that represents the asynchronous operation. </returns>
		// Token: 0x0600179A RID: 6042 RVA: 0x00078A1E File Offset: 0x00076C1E
		public Task ForEachAsync(Action<TElement> action, CancellationToken cancellationToken)
		{
			Check.NotNull<Action<TElement>>(action, "action");
			return this.ForEachAsync<TElement>(action, cancellationToken);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.List`1" /> from the query by enumerating it asynchronously.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.List`1" /> that contains elements from the input sequence.
		/// </returns>
		// Token: 0x0600179B RID: 6043 RVA: 0x00078A34 File Offset: 0x00076C34
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<List<TElement>> ToListAsync()
		{
			return this.ToListAsync<TElement>();
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.List`1" /> from the query by enumerating it asynchronously.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.List`1" /> that contains elements from the input sequence.
		/// </returns>
		// Token: 0x0600179C RID: 6044 RVA: 0x00078A3C File Offset: 0x00076C3C
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<List<TElement>> ToListAsync(CancellationToken cancellationToken)
		{
			return this.ToListAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Creates an array from the query by enumerating it asynchronously.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains an array that contains elements from the input sequence.
		/// </returns>
		// Token: 0x0600179D RID: 6045 RVA: 0x00078A45 File Offset: 0x00076C45
		public Task<TElement[]> ToArrayAsync()
		{
			return this.ToArrayAsync<TElement>();
		}

		/// <summary>
		/// Creates an array from the query by enumerating it asynchronously.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains an array that contains elements from the input sequence.
		/// </returns>
		// Token: 0x0600179E RID: 6046 RVA: 0x00078A4D File Offset: 0x00076C4D
		public Task<TElement[]> ToArrayAsync(CancellationToken cancellationToken)
		{
			return this.ToArrayAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.Dictionary`2" /> from the query by enumerating it asynchronously
		/// according to a specified key selector function.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <typeparam name="TKey">
		/// The type of the key returned by <paramref name="keySelector" /> .
		/// </typeparam>
		/// <param name="keySelector"> A function to extract a key from each element. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.Dictionary`2" /> that contains selected keys and values.
		/// </returns>
		// Token: 0x0600179F RID: 6047 RVA: 0x00078A56 File Offset: 0x00076C56
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<Dictionary<TKey, TElement>> ToDictionaryAsync<TKey>(Func<TElement, TKey> keySelector)
		{
			Check.NotNull<Func<TElement, TKey>>(keySelector, "keySelector");
			return this.ToDictionaryAsync<TElement, TKey>(keySelector);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.Dictionary`2" /> from the query by enumerating it asynchronously
		/// according to a specified key selector function.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <typeparam name="TKey">
		/// The type of the key returned by <paramref name="keySelector" /> .
		/// </typeparam>
		/// <param name="keySelector"> A function to extract a key from each element. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.Dictionary`2" /> that contains selected keys and values.
		/// </returns>
		// Token: 0x060017A0 RID: 6048 RVA: 0x00078A6B File Offset: 0x00076C6B
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<Dictionary<TKey, TElement>> ToDictionaryAsync<TKey>(Func<TElement, TKey> keySelector, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, TKey>>(keySelector, "keySelector");
			return this.ToDictionaryAsync<TElement, TKey>(keySelector, cancellationToken);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.Dictionary`2" /> from the query by enumerating it asynchronously
		/// according to a specified key selector function and a comparer.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <typeparam name="TKey">
		/// The type of the key returned by <paramref name="keySelector" /> .
		/// </typeparam>
		/// <param name="keySelector"> A function to extract a key from each element. </param>
		/// <param name="comparer">
		/// An <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> to compare keys.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.Dictionary`2" /> that contains selected keys and values.
		/// </returns>
		// Token: 0x060017A1 RID: 6049 RVA: 0x00078A81 File Offset: 0x00076C81
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<Dictionary<TKey, TElement>> ToDictionaryAsync<TKey>(Func<TElement, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			Check.NotNull<Func<TElement, TKey>>(keySelector, "keySelector");
			return this.ToDictionaryAsync<TElement, TKey>(keySelector, comparer);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.Dictionary`2" /> from the query by enumerating it asynchronously
		/// according to a specified key selector function and a comparer.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <typeparam name="TKey">
		/// The type of the key returned by <paramref name="keySelector" /> .
		/// </typeparam>
		/// <param name="keySelector"> A function to extract a key from each element. </param>
		/// <param name="comparer">
		/// An <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> to compare keys.
		/// </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.Dictionary`2" /> that contains selected keys and values.
		/// </returns>
		// Token: 0x060017A2 RID: 6050 RVA: 0x00078A97 File Offset: 0x00076C97
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<Dictionary<TKey, TElement>> ToDictionaryAsync<TKey>(Func<TElement, TKey> keySelector, IEqualityComparer<TKey> comparer, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, TKey>>(keySelector, "keySelector");
			return this.ToDictionaryAsync<TElement, TKey>(keySelector, comparer, cancellationToken);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.Dictionary`2" /> from the query by enumerating it asynchronously
		/// according to a specified key selector and an element selector function.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <typeparam name="TKey">
		/// The type of the key returned by <paramref name="keySelector" /> .
		/// </typeparam>
		/// <typeparam name="TResult">
		/// The type of the value returned by <paramref name="elementSelector" />.
		/// </typeparam>
		/// <param name="keySelector"> A function to extract a key from each element. </param>
		/// <param name="elementSelector"> A transform function to produce a result element value from each element. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.Dictionary`2" /> that contains values of type
		/// <typeparamref name="TResult" /> selected from the query.
		/// </returns>
		// Token: 0x060017A3 RID: 6051 RVA: 0x00078AAE File Offset: 0x00076CAE
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<Dictionary<TKey, TResult>> ToDictionaryAsync<TKey, TResult>(Func<TElement, TKey> keySelector, Func<TElement, TResult> elementSelector)
		{
			Check.NotNull<Func<TElement, TKey>>(keySelector, "keySelector");
			Check.NotNull<Func<TElement, TResult>>(elementSelector, "elementSelector");
			return this.ToDictionaryAsync<TElement, TKey, TResult>(keySelector, elementSelector);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.Dictionary`2" /> from the query by enumerating it asynchronously
		/// according to a specified key selector and an element selector function.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <typeparam name="TKey">
		/// The type of the key returned by <paramref name="keySelector" /> .
		/// </typeparam>
		/// <typeparam name="TResult">
		/// The type of the value returned by <paramref name="elementSelector" />.
		/// </typeparam>
		/// <param name="keySelector"> A function to extract a key from each element. </param>
		/// <param name="elementSelector"> A transform function to produce a result element value from each element. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.Dictionary`2" /> that contains values of type
		/// <typeparamref name="TResult" /> selected from the query.
		/// </returns>
		// Token: 0x060017A4 RID: 6052 RVA: 0x00078AD0 File Offset: 0x00076CD0
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<Dictionary<TKey, TResult>> ToDictionaryAsync<TKey, TResult>(Func<TElement, TKey> keySelector, Func<TElement, TResult> elementSelector, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, TKey>>(keySelector, "keySelector");
			Check.NotNull<Func<TElement, TResult>>(elementSelector, "elementSelector");
			return this.ToDictionaryAsync<TElement, TKey, TResult>(keySelector, elementSelector, cancellationToken);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.Dictionary`2" /> from the query by enumerating it asynchronously
		/// according to a specified key selector function, a comparer, and an element selector function.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <typeparam name="TKey">
		/// The type of the key returned by <paramref name="keySelector" /> .
		/// </typeparam>
		/// <typeparam name="TResult">
		/// The type of the value returned by <paramref name="elementSelector" />.
		/// </typeparam>
		/// <param name="keySelector"> A function to extract a key from each element. </param>
		/// <param name="elementSelector"> A transform function to produce a result element value from each element. </param>
		/// <param name="comparer">
		/// An <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> to compare keys.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.Dictionary`2" /> that contains values of type
		/// <typeparamref name="TResult" /> selected from the input sequence.
		/// </returns>
		// Token: 0x060017A5 RID: 6053 RVA: 0x00078AF3 File Offset: 0x00076CF3
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<Dictionary<TKey, TResult>> ToDictionaryAsync<TKey, TResult>(Func<TElement, TKey> keySelector, Func<TElement, TResult> elementSelector, IEqualityComparer<TKey> comparer)
		{
			Check.NotNull<Func<TElement, TKey>>(keySelector, "keySelector");
			Check.NotNull<Func<TElement, TResult>>(elementSelector, "elementSelector");
			return this.ToDictionaryAsync<TElement, TKey, TResult>(keySelector, elementSelector, comparer);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Collections.Generic.Dictionary`2" /> from the query by enumerating it asynchronously
		/// according to a specified key selector function, a comparer, and an element selector function.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <typeparam name="TKey">
		/// The type of the key returned by <paramref name="keySelector" /> .
		/// </typeparam>
		/// <typeparam name="TResult">
		/// The type of the value returned by <paramref name="elementSelector" />.
		/// </typeparam>
		/// <param name="keySelector"> A function to extract a key from each element. </param>
		/// <param name="elementSelector"> A transform function to produce a result element value from each element. </param>
		/// <param name="comparer">
		/// An <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> to compare keys.
		/// </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains a <see cref="T:System.Collections.Generic.Dictionary`2" /> that contains values of type
		/// <typeparamref name="TResult" /> selected from the input sequence.
		/// </returns>
		// Token: 0x060017A6 RID: 6054 RVA: 0x00078B16 File Offset: 0x00076D16
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<Dictionary<TKey, TResult>> ToDictionaryAsync<TKey, TResult>(Func<TElement, TKey> keySelector, Func<TElement, TResult> elementSelector, IEqualityComparer<TKey> comparer, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, TKey>>(keySelector, "keySelector");
			Check.NotNull<Func<TElement, TResult>>(elementSelector, "elementSelector");
			return this.ToDictionaryAsync<TElement, TKey, TResult>(keySelector, elementSelector, comparer, cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the first element of the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the first element in the query result.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">The query result is empty.</exception>
		// Token: 0x060017A7 RID: 6055 RVA: 0x00078B3B File Offset: 0x00076D3B
		public Task<TElement> FirstAsync()
		{
			return this.FirstAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously returns the first element of the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the first element in the query result.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">The query result is empty.</exception>
		// Token: 0x060017A8 RID: 6056 RVA: 0x00078B43 File Offset: 0x00076D43
		public Task<TElement> FirstAsync(CancellationToken cancellationToken)
		{
			return this.FirstAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the first element of the query that satisfies a specified condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the first element in the query result that satisfies a specified condition.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">The query result is empty.</exception>
		// Token: 0x060017A9 RID: 6057 RVA: 0x00078B4C File Offset: 0x00076D4C
		public Task<TElement> FirstAsync(Func<TElement, bool> predicate)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.FirstAsync<TElement>(predicate);
		}

		/// <summary>
		/// Asynchronously returns the first element of the query that satisfies a specified condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the first element in the query result that satisfies a specified condition.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">The query result is empty.</exception>
		// Token: 0x060017AA RID: 6058 RVA: 0x00078B61 File Offset: 0x00076D61
		public Task<TElement> FirstAsync(Func<TElement, bool> predicate, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.FirstAsync<TElement>(predicate, cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the first element of the query, or a default value if the the query result contains no elements.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>default</c> ( <typeparamref name="TElement" /> ) if query result is empty;
		/// otherwise, the first element in the query result.
		/// </returns>
		// Token: 0x060017AB RID: 6059 RVA: 0x00078B77 File Offset: 0x00076D77
		public Task<TElement> FirstOrDefaultAsync()
		{
			return this.FirstOrDefaultAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously returns the first element of the query, or a default value if the the query result contains no elements.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>default</c> ( <typeparamref name="TElement" /> ) if query result is empty;
		/// otherwise, the first element in the query result.
		/// </returns>
		// Token: 0x060017AC RID: 6060 RVA: 0x00078B7F File Offset: 0x00076D7F
		public Task<TElement> FirstOrDefaultAsync(CancellationToken cancellationToken)
		{
			return this.FirstOrDefaultAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the first element of the query that satisfies a specified condition
		/// or a default value if no such element is found.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>default</c> ( <typeparamref name="TElement" /> ) if query result is empty
		/// or if no element passes the test specified by <paramref name="predicate" />; otherwise, the first element
		/// in the query result that passes the test specified by <paramref name="predicate" /> .
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		// Token: 0x060017AD RID: 6061 RVA: 0x00078B88 File Offset: 0x00076D88
		public Task<TElement> FirstOrDefaultAsync(Func<TElement, bool> predicate)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.FirstOrDefaultAsync<TElement>(predicate);
		}

		/// <summary>
		/// Asynchronously returns the first element of the query that satisfies a specified condition
		/// or a default value if no such element is found.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>default</c> ( <typeparamref name="TElement" /> ) if query result is empty
		/// or if no element passes the test specified by <paramref name="predicate" />; otherwise, the first element
		/// in the query result that passes the test specified by <paramref name="predicate" /> .
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		// Token: 0x060017AE RID: 6062 RVA: 0x00078B9D File Offset: 0x00076D9D
		public Task<TElement> FirstOrDefaultAsync(Func<TElement, bool> predicate, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.FirstOrDefaultAsync<TElement>(predicate, cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the only element of the query, and throws an exception
		/// if there is not exactly one element in the sequence.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the single element of the query result.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">The query result has more than one element.</exception>
		/// <exception cref="T:System.InvalidOperationException">The query result is empty.</exception>
		// Token: 0x060017AF RID: 6063 RVA: 0x00078BB3 File Offset: 0x00076DB3
		public Task<TElement> SingleAsync()
		{
			return this.SingleAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously returns the only element of the query, and throws an exception
		/// if there is not exactly one element in the sequence.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the single element of the query result.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">The query result has more than one element.</exception>
		/// <exception cref="T:System.InvalidOperationException">The query result is empty.</exception>
		// Token: 0x060017B0 RID: 6064 RVA: 0x00078BBB File Offset: 0x00076DBB
		public Task<TElement> SingleAsync(CancellationToken cancellationToken)
		{
			return this.SingleAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the only element of the query that satisfies a specified condition,
		/// and throws an exception if more than one such element exists.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the single element of the query result that satisfies the condition in
		/// <paramref name="predicate" />.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">
		/// No element satisfies the condition in
		/// <paramref name="predicate" />
		/// .
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">
		/// More than one element satisfies the condition in
		/// <paramref name="predicate" />
		/// .
		/// </exception>
		// Token: 0x060017B1 RID: 6065 RVA: 0x00078BC4 File Offset: 0x00076DC4
		public Task<TElement> SingleAsync(Func<TElement, bool> predicate)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.SingleAsync<TElement>(predicate);
		}

		/// <summary>
		/// Asynchronously returns the only element of the query that satisfies a specified condition,
		/// and throws an exception if more than one such element exists.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the single element of the query result that satisfies the condition in
		/// <paramref name="predicate" />.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">
		/// No element satisfies the condition in
		/// <paramref name="predicate" />
		/// .
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">
		/// More than one element satisfies the condition in
		/// <paramref name="predicate" />
		/// .
		/// </exception>
		// Token: 0x060017B2 RID: 6066 RVA: 0x00078BD9 File Offset: 0x00076DD9
		public Task<TElement> SingleAsync(Func<TElement, bool> predicate, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.SingleAsync<TElement>(predicate, cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the only element of a sequence, or a default value if the sequence is empty;
		/// this method throws an exception if there is more than one element in the sequence.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the single element of the query result, or <c>default</c> (<typeparamref name="TElement" />)
		/// if the sequence contains no elements.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">The query result has more than one element.</exception>
		// Token: 0x060017B3 RID: 6067 RVA: 0x00078BEF File Offset: 0x00076DEF
		public Task<TElement> SingleOrDefaultAsync()
		{
			return this.SingleOrDefaultAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously returns the only element of a sequence, or a default value if the sequence is empty;
		/// this method throws an exception if there is more than one element in the sequence.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the single element of the query result, or <c>default</c> (<typeparamref name="TElement" />)
		/// if the sequence contains no elements.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">The query result has more than one element.</exception>
		// Token: 0x060017B4 RID: 6068 RVA: 0x00078BF7 File Offset: 0x00076DF7
		public Task<TElement> SingleOrDefaultAsync(CancellationToken cancellationToken)
		{
			return this.SingleOrDefaultAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the only element of the query that satisfies a specified condition or
		/// a default value if no such element exists; this method throws an exception if more than one element
		/// satisfies the condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the single element of the query result that satisfies the condition in
		/// <paramref name="predicate" />, or <c>default</c> ( <typeparamref name="TElement" /> ) if no such element is found.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">
		/// More than one element satisfies the condition in
		/// <paramref name="predicate" />
		/// .
		/// </exception>
		// Token: 0x060017B5 RID: 6069 RVA: 0x00078C00 File Offset: 0x00076E00
		public Task<TElement> SingleOrDefaultAsync(Func<TElement, bool> predicate)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.SingleOrDefaultAsync<TElement>(predicate);
		}

		/// <summary>
		/// Asynchronously returns the only element of the query that satisfies a specified condition or
		/// a default value if no such element exists; this method throws an exception if more than one element
		/// satisfies the condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the single element of the query result that satisfies the condition in
		/// <paramref name="predicate" />, or <c>default</c> ( <typeparamref name="TElement" /> ) if no such element is found.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">
		/// More than one element satisfies the condition in
		/// <paramref name="predicate" />
		/// .
		/// </exception>
		// Token: 0x060017B6 RID: 6070 RVA: 0x00078C15 File Offset: 0x00076E15
		public Task<TElement> SingleOrDefaultAsync(Func<TElement, bool> predicate, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.SingleOrDefaultAsync<TElement>(predicate, cancellationToken);
		}

		/// <summary>
		/// Asynchronously determines whether the query contains a specified element by using the default equality comparer.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="value"> The object to locate in the query result. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>true</c> if the query result contains the specified value; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060017B7 RID: 6071 RVA: 0x00078C2B File Offset: 0x00076E2B
		public Task<bool> ContainsAsync(TElement value)
		{
			return this.ContainsAsync(value);
		}

		/// <summary>
		/// Asynchronously determines whether the query contains a specified element by using the default equality comparer.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="value"> The object to locate in the query result. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>true</c> if the query result contains the specified value; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060017B8 RID: 6072 RVA: 0x00078C34 File Offset: 0x00076E34
		public Task<bool> ContainsAsync(TElement value, CancellationToken cancellationToken)
		{
			return this.ContainsAsync(value, cancellationToken);
		}

		/// <summary>
		/// Asynchronously determines whether the query contains any elements.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>true</c> if the query result contains any elements; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060017B9 RID: 6073 RVA: 0x00078C3E File Offset: 0x00076E3E
		public Task<bool> AnyAsync()
		{
			return this.AnyAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously determines whether the query contains any elements.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>true</c> if the query result contains any elements; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060017BA RID: 6074 RVA: 0x00078C46 File Offset: 0x00076E46
		public Task<bool> AnyAsync(CancellationToken cancellationToken)
		{
			return this.AnyAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Asynchronously determines whether any element of the query satisfies a condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>true</c> if any elements in the query result pass the test in the specified predicate; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060017BB RID: 6075 RVA: 0x00078C4F File Offset: 0x00076E4F
		public Task<bool> AnyAsync(Func<TElement, bool> predicate)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.AnyAsync<TElement>(predicate);
		}

		/// <summary>
		/// Asynchronously determines whether any element of the query satisfies a condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>true</c> if any elements in the query result pass the test in the specified predicate; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060017BC RID: 6076 RVA: 0x00078C64 File Offset: 0x00076E64
		public Task<bool> AnyAsync(Func<TElement, bool> predicate, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.AnyAsync<TElement>(predicate, cancellationToken);
		}

		/// <summary>
		/// Asynchronously determines whether all the elements of the query satisfy a condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>true</c> if every element of the query result passes the test in the specified predicate; otherwise, <c>false</c>.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		// Token: 0x060017BD RID: 6077 RVA: 0x00078C7A File Offset: 0x00076E7A
		public Task<bool> AllAsync(Func<TElement, bool> predicate)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.AllAsync<TElement>(predicate);
		}

		/// <summary>
		/// Asynchronously determines whether all the elements of the query satisfy a condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains <c>true</c> if every element of the query result passes the test in the specified predicate; otherwise, <c>false</c>.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="predicate" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		// Token: 0x060017BE RID: 6078 RVA: 0x00078C8F File Offset: 0x00076E8F
		public Task<bool> AllAsync(Func<TElement, bool> predicate, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.AllAsync<TElement>(predicate, cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the number of elements in the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of elements in the query result.
		/// </returns>
		/// <exception cref="T:System.OverflowException">
		/// The number of elements in the query result is larger than
		/// <see cref="F:System.Int32.MaxValue" />
		/// .
		/// </exception>
		// Token: 0x060017BF RID: 6079 RVA: 0x00078CA5 File Offset: 0x00076EA5
		public Task<int> CountAsync()
		{
			return this.CountAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously returns the number of elements in the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of elements in the query result.
		/// </returns>
		/// <exception cref="T:System.OverflowException">
		/// The number of elements in the query result is larger than
		/// <see cref="F:System.Int32.MaxValue" />
		/// .
		/// </exception>
		// Token: 0x060017C0 RID: 6080 RVA: 0x00078CAD File Offset: 0x00076EAD
		public Task<int> CountAsync(CancellationToken cancellationToken)
		{
			return this.CountAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the number of elements in the query that satisfy a condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of elements in the query result that satisfy the condition in the predicate function.
		/// </returns>
		/// <exception cref="T:System.OverflowException">
		/// The number of elements in the query result that satisfy the condition in the predicate function
		/// is larger than
		/// <see cref="F:System.Int32.MaxValue" />
		/// .
		/// </exception>
		// Token: 0x060017C1 RID: 6081 RVA: 0x00078CB6 File Offset: 0x00076EB6
		public Task<int> CountAsync(Func<TElement, bool> predicate)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.CountAsync<TElement>(predicate);
		}

		/// <summary>
		/// Asynchronously returns the number of elements in the query that satisfy a condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of elements in the query result that satisfy the condition in the predicate function.
		/// </returns>
		/// <exception cref="T:System.OverflowException">
		/// The number of elements in the query result that satisfy the condition in the predicate function
		/// is larger than
		/// <see cref="F:System.Int32.MaxValue" />
		/// .
		/// </exception>
		// Token: 0x060017C2 RID: 6082 RVA: 0x00078CCB File Offset: 0x00076ECB
		public Task<int> CountAsync(Func<TElement, bool> predicate, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.CountAsync<TElement>(predicate, cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns an <see cref="T:System.Int64" /> that represents the total number of elements in the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of elements in the query result.
		/// </returns>
		/// <exception cref="T:System.OverflowException">
		/// The number of elements in the query result is larger than
		/// <see cref="F:System.Int64.MaxValue" />
		/// .
		/// </exception>
		// Token: 0x060017C3 RID: 6083 RVA: 0x00078CE1 File Offset: 0x00076EE1
		public Task<long> LongCountAsync()
		{
			return this.LongCountAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously returns an <see cref="T:System.Int64" /> that represents the total number of elements in the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of elements in the query result.
		/// </returns>
		/// <exception cref="T:System.OverflowException">
		/// The number of elements in the query result is larger than
		/// <see cref="F:System.Int64.MaxValue" />
		/// .
		/// </exception>
		// Token: 0x060017C4 RID: 6084 RVA: 0x00078CE9 File Offset: 0x00076EE9
		public Task<long> LongCountAsync(CancellationToken cancellationToken)
		{
			return this.LongCountAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns an <see cref="T:System.Int64" /> that represents the number of elements in the query
		/// that satisfy a condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of elements in the query result that satisfy the condition in the predicate function.
		/// </returns>
		/// <exception cref="T:System.OverflowException">
		/// The number of elements in the query result that satisfy the condition in the predicate function
		/// is larger than
		/// <see cref="F:System.Int64.MaxValue" />
		/// .
		/// </exception>
		// Token: 0x060017C5 RID: 6085 RVA: 0x00078CF2 File Offset: 0x00076EF2
		public Task<long> LongCountAsync(Func<TElement, bool> predicate)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.LongCountAsync<TElement>(predicate);
		}

		/// <summary>
		/// Asynchronously returns an <see cref="T:System.Int64" /> that represents the number of elements in the query
		/// that satisfy a condition.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="predicate"> A function to test each element for a condition. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the number of elements in the query result that satisfy the condition in the predicate function.
		/// </returns>
		/// <exception cref="T:System.OverflowException">
		/// The number of elements in the query result that satisfy the condition in the predicate function
		/// is larger than
		/// <see cref="F:System.Int64.MaxValue" />
		/// .
		/// </exception>
		// Token: 0x060017C6 RID: 6086 RVA: 0x00078D07 File Offset: 0x00076F07
		public Task<long> LongCountAsync(Func<TElement, bool> predicate, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<TElement, bool>>(predicate, "predicate");
			return this.LongCountAsync<TElement>(predicate, cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the minimum value of the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the minimum value in the query result.
		/// </returns>
		// Token: 0x060017C7 RID: 6087 RVA: 0x00078D1D File Offset: 0x00076F1D
		public Task<TElement> MinAsync()
		{
			return this.MinAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously returns the minimum value of the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the minimum value in the query result.
		/// </returns>
		// Token: 0x060017C8 RID: 6088 RVA: 0x00078D25 File Offset: 0x00076F25
		public Task<TElement> MinAsync(CancellationToken cancellationToken)
		{
			return this.MinAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Asynchronously returns the maximum value of the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the maximum value in the query result.
		/// </returns>
		// Token: 0x060017C9 RID: 6089 RVA: 0x00078D2E File Offset: 0x00076F2E
		public Task<TElement> MaxAsync()
		{
			return this.MaxAsync<TElement>();
		}

		/// <summary>
		/// Asynchronously returns the maximum value of the query.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the maximum value in the query result.
		/// </returns>
		// Token: 0x060017CA RID: 6090 RVA: 0x00078D36 File Offset: 0x00076F36
		public Task<TElement> MaxAsync(CancellationToken cancellationToken)
		{
			return this.MaxAsync<TElement>(cancellationToken);
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that contains the SQL string that was set
		/// when the query was created.  The parameters are not included.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents this instance.
		/// </returns>
		// Token: 0x060017CB RID: 6091 RVA: 0x00078D3F File Offset: 0x00076F3F
		public override string ToString()
		{
			if (this._internalQuery != null)
			{
				return this._internalQuery.ToString();
			}
			return base.ToString();
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x00078D5B File Offset: 0x00076F5B
		internal InternalSqlQuery InternalQuery
		{
			get
			{
				return this._internalQuery;
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x00078D63 File Offset: 0x00076F63
		private InternalSqlQuery GetInternalQueryWithCheck(string memberName)
		{
			if (this._internalQuery == null)
			{
				throw new NotImplementedException(Strings.TestDoubleNotImplemented(memberName, this.GetType().Name, typeof(DbSqlQuery<>).Name));
			}
			return this._internalQuery;
		}

		/// <summary>
		/// Returns <c>false</c>.
		/// </summary>
		/// <returns>
		/// <c>false</c> .
		/// </returns>
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060017CE RID: 6094 RVA: 0x00078D99 File Offset: 0x00076F99
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		bool IListSource.ContainsListCollection
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Throws an exception indicating that binding directly to a store query is not supported.
		/// </summary>
		/// <returns> Never returns; always throws. </returns>
		// Token: 0x060017CF RID: 6095 RVA: 0x00078D9C File Offset: 0x00076F9C
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IList IListSource.GetList()
		{
			throw Error.DbQuery_BindingToDbQueryNotSupported();
		}

		/// <inheritdoc />
		// Token: 0x060017D0 RID: 6096 RVA: 0x00078DA3 File Offset: 0x00076FA3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x060017D1 RID: 6097 RVA: 0x00078DAC File Offset: 0x00076FAC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x060017D2 RID: 6098 RVA: 0x00078DB4 File Offset: 0x00076FB4
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04000858 RID: 2136
		private readonly InternalSqlQuery _internalQuery;
	}
}
