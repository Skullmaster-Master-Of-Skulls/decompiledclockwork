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
	/// each time it is enumerated, for example by using foreach.
	/// SQL queries for entities are created using <see cref="M:System.Data.Entity.DbSet.SqlQuery(System.String,System.Object[])" />.
	/// See <see cref="T:System.Data.Entity.Infrastructure.DbRawSqlQuery`1" /> for a generic version of this class.
	/// </summary>
	// Token: 0x02000299 RID: 665
	[SuppressMessage("Microsoft.Design", "CA1010:CollectionsShouldImplementGenericInterface")]
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
	public class DbRawSqlQuery : IEnumerable, IListSource, IDbAsyncEnumerable
	{
		// Token: 0x0600177B RID: 6011 RVA: 0x0007881E File Offset: 0x00076A1E
		internal DbRawSqlQuery(InternalSqlQuery internalQuery)
		{
			this._internalQuery = internalQuery;
		}

		/// <summary>
		/// Returns a new query that will stream the results instead of buffering.
		/// </summary>
		/// <returns> A new query with AsStreaming applied. </returns>
		// Token: 0x0600177C RID: 6012 RVA: 0x0007882D File Offset: 0x00076A2D
		[Obsolete("Queries are now streaming by default unless a retrying ExecutionStrategy is used. Calling this method will have no effect.")]
		public virtual DbRawSqlQuery AsStreaming()
		{
			if (this._internalQuery != null)
			{
				return new DbRawSqlQuery(this._internalQuery.AsStreaming());
			}
			return this;
		}

		/// <summary>
		/// Returns an <see cref="T:System.Collections.IEnumerator" /> which when enumerated will execute the SQL query against the database.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the elements.
		/// </returns>
		// Token: 0x0600177D RID: 6013 RVA: 0x00078849 File Offset: 0x00076A49
		public virtual IEnumerator GetEnumerator()
		{
			return this.GetInternalQueryWithCheck("GetEnumerator").GetEnumerator();
		}

		/// <summary>
		/// Returns an <see cref="T:System.Data.Entity.Infrastructure.IDbAsyncEnumerable" /> which when enumerated will execute the SQL query against the database.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Data.Entity.Infrastructure.IDbAsyncEnumerable" /> object that can be used to iterate through the elements.
		/// </returns>
		// Token: 0x0600177E RID: 6014 RVA: 0x0007885B File Offset: 0x00076A5B
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IDbAsyncEnumerator IDbAsyncEnumerable.GetAsyncEnumerator()
		{
			return this.GetInternalQueryWithCheck("IDbAsyncEnumerable.GetAsyncEnumerator").GetAsyncEnumerator();
		}

		/// <summary>
		/// Asynchronously enumerates the query results and performs the specified action on each element.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="action"> The action to perform on each element. </param>
		/// <returns> A task that represents the asynchronous operation. </returns>
		// Token: 0x0600177F RID: 6015 RVA: 0x0007886D File Offset: 0x00076A6D
		public virtual Task ForEachAsync(Action<object> action)
		{
			Check.NotNull<Action<object>>(action, "action");
			return this.ForEachAsync(action, CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously enumerates the query results and performs the specified action on each element.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="action"> The action to perform on each element. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns> A task that represents the asynchronous operation. </returns>
		// Token: 0x06001780 RID: 6016 RVA: 0x00078887 File Offset: 0x00076A87
		public virtual Task ForEachAsync(Action<object> action, CancellationToken cancellationToken)
		{
			Check.NotNull<Action<object>>(action, "action");
			return this.ForEachAsync(action, cancellationToken);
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
		/// The task result contains a <see cref="T:System.Collections.Generic.List`1" /> that contains elements from the query.
		/// </returns>
		// Token: 0x06001781 RID: 6017 RVA: 0x0007889D File Offset: 0x00076A9D
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public virtual Task<List<object>> ToListAsync()
		{
			return this.ToListAsync<object>();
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
		/// The task result contains a <see cref="T:System.Collections.Generic.List`1" /> that contains elements from the query.
		/// </returns>
		// Token: 0x06001782 RID: 6018 RVA: 0x000788A5 File Offset: 0x00076AA5
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public virtual Task<List<object>> ToListAsync(CancellationToken cancellationToken)
		{
			return this.ToListAsync<object>(cancellationToken);
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that contains the SQL string that was set
		/// when the query was created.  The parameters are not included.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents this instance.
		/// </returns>
		// Token: 0x06001783 RID: 6019 RVA: 0x000788AE File Offset: 0x00076AAE
		public override string ToString()
		{
			if (this._internalQuery != null)
			{
				return this._internalQuery.ToString();
			}
			return base.ToString();
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06001784 RID: 6020 RVA: 0x000788CA File Offset: 0x00076ACA
		internal InternalSqlQuery InternalQuery
		{
			get
			{
				return this._internalQuery;
			}
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x000788D2 File Offset: 0x00076AD2
		private InternalSqlQuery GetInternalQueryWithCheck(string memberName)
		{
			if (this._internalQuery == null)
			{
				throw new NotImplementedException(Strings.TestDoubleNotImplemented(memberName, this.GetType().Name, typeof(DbSqlQuery).Name));
			}
			return this._internalQuery;
		}

		/// <summary>
		/// Returns <c>false</c>.
		/// </summary>
		/// <returns>
		/// <c>false</c> .
		/// </returns>
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06001786 RID: 6022 RVA: 0x00078908 File Offset: 0x00076B08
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
		// Token: 0x06001787 RID: 6023 RVA: 0x0007890B File Offset: 0x00076B0B
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IList IListSource.GetList()
		{
			throw Error.DbQuery_BindingToDbQueryNotSupported();
		}

		/// <inheritdoc />
		// Token: 0x06001788 RID: 6024 RVA: 0x00078912 File Offset: 0x00076B12
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06001789 RID: 6025 RVA: 0x0007891B File Offset: 0x00076B1B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x0600178A RID: 6026 RVA: 0x00078923 File Offset: 0x00076B23
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04000857 RID: 2135
		private readonly InternalSqlQuery _internalQuery;
	}
}
