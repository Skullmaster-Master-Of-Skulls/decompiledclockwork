using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Entity.Internal.Linq;
using System.Data.Entity.Resources;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Represents a non-generic LINQ to Entities query against a DbContext.
	/// </summary>
	// Token: 0x02000738 RID: 1848
	[SuppressMessage("Microsoft.Design", "CA1010:CollectionsShouldImplementGenericInterface")]
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
	public abstract class DbQuery : IOrderedQueryable, IQueryable, IEnumerable, IListSource, IInternalQueryAdapter, IDbAsyncEnumerable
	{
		// Token: 0x06005399 RID: 21401 RVA: 0x0016FF00 File Offset: 0x0016E100
		internal DbQuery()
		{
		}

		/// <summary>
		/// Returns <c>false</c>.
		/// </summary>
		/// <returns>
		/// <c>false</c> .
		/// </returns>
		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x0600539A RID: 21402 RVA: 0x0016FF08 File Offset: 0x0016E108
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
		/// Instead populate a DbSet with data, for example by using the Load extension method, and
		/// then bind to local data.  For WPF bind to DbSet.Local.  For Windows Forms bind to
		/// DbSet.Local.ToBindingList().
		/// </summary>
		/// <returns> Never returns; always throws. </returns>
		// Token: 0x0600539B RID: 21403 RVA: 0x0016FF0B File Offset: 0x0016E10B
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IList IListSource.GetList()
		{
			throw Error.DbQuery_BindingToDbQueryNotSupported();
		}

		/// <summary>
		/// Returns an <see cref="T:System.Collections.IEnumerator" /> which when enumerated will execute the query against the database.
		/// </summary>
		/// <returns> The query results. </returns>
		// Token: 0x0600539C RID: 21404 RVA: 0x0016FF12 File Offset: 0x0016E112
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetInternalQueryWithCheck("IEnumerable.GetEnumerator").GetEnumerator();
		}

		/// <summary>
		/// Returns an <see cref="T:System.Data.Entity.Infrastructure.IDbAsyncEnumerator" /> which when enumerated will execute the query against the database.
		/// </summary>
		/// <returns> The query results. </returns>
		// Token: 0x0600539D RID: 21405 RVA: 0x0016FF24 File Offset: 0x0016E124
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IDbAsyncEnumerator IDbAsyncEnumerable.GetAsyncEnumerator()
		{
			return this.GetInternalQueryWithCheck("IDbAsyncEnumerable.GetAsyncEnumerator").GetAsyncEnumerator();
		}

		/// <summary>
		/// The IQueryable element type.
		/// </summary>
		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x0600539E RID: 21406 RVA: 0x0016FF36 File Offset: 0x0016E136
		public virtual Type ElementType
		{
			get
			{
				return this.GetInternalQueryWithCheck("ElementType").ElementType;
			}
		}

		/// <summary>
		/// The IQueryable LINQ Expression.
		/// </summary>
		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x0600539F RID: 21407 RVA: 0x0016FF48 File Offset: 0x0016E148
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		Expression IQueryable.Expression
		{
			get
			{
				return this.GetInternalQueryWithCheck("IQueryable.Expression").Expression;
			}
		}

		/// <summary>
		/// The IQueryable provider.
		/// </summary>
		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x060053A0 RID: 21408 RVA: 0x0016FF5C File Offset: 0x0016E15C
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		IQueryProvider IQueryable.Provider
		{
			get
			{
				IQueryProvider queryProvider;
				if ((queryProvider = this._provider) == null)
				{
					queryProvider = (this._provider = new NonGenericDbQueryProvider(this.GetInternalQueryWithCheck("IQueryable.Provider").InternalContext, this.GetInternalQueryWithCheck("IQueryable.Provider")));
				}
				return queryProvider;
			}
		}

		/// <summary>
		/// Specifies the related objects to include in the query results.
		/// </summary>
		/// <remarks>
		/// Paths are all-inclusive. For example, if an include call indicates Include("Orders.OrderLines"), not only will
		/// OrderLines be included, but also Orders.  When you call the Include method, the query path is only valid on
		/// the returned instance of the DbQuery&lt;T&gt;. Other instances of DbQuery&lt;T&gt; and the object context itself are not affected.
		/// Because the Include method returns the query object, you can call this method multiple times on an DbQuery&lt;T&gt; to
		/// specify multiple paths for the query.
		/// </remarks>
		/// <param name="path"> The dot-separated list of related objects to return in the query results. </param>
		/// <returns>
		/// A new DbQuery&lt;T&gt; with the defined query path.
		/// </returns>
		// Token: 0x060053A1 RID: 21409 RVA: 0x0016FF9C File Offset: 0x0016E19C
		public virtual DbQuery Include(string path)
		{
			return this;
		}

		/// <summary>
		/// Returns a new query where the entities returned will not be cached in the <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <returns> A new query with NoTracking applied. </returns>
		// Token: 0x060053A2 RID: 21410 RVA: 0x0016FF9F File Offset: 0x0016E19F
		public virtual DbQuery AsNoTracking()
		{
			return this;
		}

		/// <summary>
		/// Returns a new query that will stream the results instead of buffering.
		/// </summary>
		/// <returns> A new query with AsStreaming applied. </returns>
		// Token: 0x060053A3 RID: 21411 RVA: 0x0016FFA2 File Offset: 0x0016E1A2
		[Obsolete("Queries are now streaming by default unless a retrying ExecutionStrategy is used. Calling this method will have no effect.")]
		public virtual DbQuery AsStreaming()
		{
			return this;
		}

		// Token: 0x060053A4 RID: 21412 RVA: 0x0016FFA5 File Offset: 0x0016E1A5
		internal virtual DbQuery WithExecutionStrategy(IDbExecutionStrategy executionStrategy)
		{
			return this;
		}

		/// <summary>
		/// Returns the equivalent generic <see cref="T:System.Data.Entity.Infrastructure.DbQuery`1" /> object.
		/// </summary>
		/// <typeparam name="TElement"> The type of element for which the query was created. </typeparam>
		/// <returns> The generic set object. </returns>
		// Token: 0x060053A5 RID: 21413 RVA: 0x0016FFA8 File Offset: 0x0016E1A8
		public DbQuery<TElement> Cast<TElement>()
		{
			if (this.InternalQuery == null)
			{
				throw new NotSupportedException(Strings.TestDoublesCannotBeConverted);
			}
			if (typeof(TElement) != this.InternalQuery.ElementType)
			{
				throw Error.DbEntity_BadTypeForCast(typeof(DbQuery).Name, typeof(TElement).Name, this.InternalQuery.ElementType.Name);
			}
			return new DbQuery<TElement>((IInternalQuery<TElement>)this.InternalQuery);
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> representation of the underlying query.
		/// </summary>
		/// <returns> The query string. </returns>
		// Token: 0x060053A6 RID: 21414 RVA: 0x00170028 File Offset: 0x0016E228
		public override string ToString()
		{
			if (this.InternalQuery != null)
			{
				return this.InternalQuery.ToString();
			}
			return base.ToString();
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x060053A7 RID: 21415 RVA: 0x00170044 File Offset: 0x0016E244
		internal virtual IInternalQuery InternalQuery
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060053A8 RID: 21416 RVA: 0x00170047 File Offset: 0x0016E247
		internal virtual IInternalQuery GetInternalQueryWithCheck(string memberName)
		{
			throw new NotImplementedException(Strings.TestDoubleNotImplemented(memberName, this.GetType().Name, typeof(DbSet).Name));
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x060053A9 RID: 21417 RVA: 0x0017006E File Offset: 0x0016E26E
		IInternalQuery IInternalQueryAdapter.InternalQuery
		{
			get
			{
				return this.InternalQuery;
			}
		}

		/// <inheritdoc />
		// Token: 0x060053AA RID: 21418 RVA: 0x00170076 File Offset: 0x0016E276
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x060053AB RID: 21419 RVA: 0x0017007F File Offset: 0x0016E27F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x060053AC RID: 21420 RVA: 0x00170087 File Offset: 0x0016E287
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400226F RID: 8815
		private IQueryProvider _provider;
	}
}
