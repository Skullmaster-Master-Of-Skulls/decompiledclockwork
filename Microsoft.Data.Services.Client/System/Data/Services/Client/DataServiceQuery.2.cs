using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Data.Services.Client
{
	/// <summary>
	/// query object
	/// </summary>
	/// <typeparam name="TElement">type of object to materialize</typeparam>
	// Token: 0x0200012F RID: 303
	public class DataServiceQuery<TElement> : DataServiceQuery, IQueryable<TElement>, IEnumerable<TElement>, IQueryable, IEnumerable
	{
		/// <summary>
		/// query object
		/// </summary>
		/// <param name="expression">expression for query</param>
		/// <param name="provider">query provider for query</param>
		// Token: 0x06000AD2 RID: 2770 RVA: 0x0002B085 File Offset: 0x00029285
		private DataServiceQuery(Expression expression, DataServiceQueryProvider provider)
		{
			this.queryExpression = expression;
			this.queryProvider = provider;
		}

		/// <summary>Returns the type of the object used in the template to create the <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Type" /> representing the type used in the template when the query is created.</returns>
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x0002B09B File Offset: 0x0002929B
		public override Type ElementType
		{
			get
			{
				return typeof(TElement);
			}
		}

		/// <summary>Represents an expression containing the query to the data service.</summary>
		/// <returns>A <see cref="T:System.Linq.Expressions.Expression" /> object representing the query.</returns>
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x0002B0A7 File Offset: 0x000292A7
		public override Expression Expression
		{
			get
			{
				return this.queryExpression;
			}
		}

		/// <summary>Represents the query provider instance.</summary>
		/// <returns>A <see cref="T:System.Linq.IQueryProvider" /> representing the data source provider.</returns>
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0002B0AF File Offset: 0x000292AF
		public override IQueryProvider Provider
		{
			get
			{
				return this.queryProvider;
			}
		}

		/// <summary>Get the URI for the query.</summary>
		/// <returns>The URI of the request.</returns>
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x0002B0B7 File Offset: 0x000292B7
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x0002B0C4 File Offset: 0x000292C4
		public override Uri RequestUri
		{
			get
			{
				return this.Translate().Uri;
			}
			internal set
			{
				this.Translate().Uri = value;
			}
		}

		/// <summary>The ProjectionPlan for the request (if precompiled in a previous page).</summary>
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0002B0D2 File Offset: 0x000292D2
		internal override ProjectionPlan Plan
		{
			get
			{
				return null;
			}
		}

		/// <summary>Context associated with this query.</summary>
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0002B0D5 File Offset: 0x000292D5
		private DataServiceContext Context
		{
			get
			{
				return this.queryProvider.Context;
			}
		}

		/// <summary>Starts an asynchronous network operation that executes the query represented by this object instance.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the status of the asynchronous operation.</returns>
		/// <param name="callback">The delegate to invoke when the operation completes.</param>
		/// <param name="state">User defined object used to transfer state between the start of the operation and the callback defined by <paramref name="callback" />.</param>
		// Token: 0x06000ADA RID: 2778 RVA: 0x0002B0E2 File Offset: 0x000292E2
		public new IAsyncResult BeginExecute(AsyncCallback callback, object state)
		{
			return base.BeginExecute(this, this.Context, callback, state, "Execute");
		}

		/// <summary>Ends an asynchronous query request to a data service.</summary>
		/// <returns>Returns an <see cref="T:System.Collections.Generic.IEnumerable`1" />  that contains the results of the query operation.</returns>
		/// <param name="asyncResult">The pending asynchronous query request.</param>
		/// <exception cref="T:System.Data.Services.Client.DataServiceQueryException">When the data service returns an HTTP 404: Resource Not Found error.</exception>
		// Token: 0x06000ADB RID: 2779 RVA: 0x0002B0F8 File Offset: 0x000292F8
		public new IEnumerable<TElement> EndExecute(IAsyncResult asyncResult)
		{
			return DataServiceRequest.EndExecute<TElement>(this, this.Context, "Execute", asyncResult);
		}

		/// <summary>Executes the query and returns the results as a collection that implements IEnumerable.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> in which TElement represents the type of the query results.</returns>
		/// <exception cref="T:System.Data.Services.Client.DataServiceQueryException">When the data service returns an HTTP 404: Resource Not Found error.</exception>
		/// <exception cref="T:System.NotSupportedException">When during materialization an object is encountered in the input stream that cannot be deserialized to an instance of TElement.</exception>
		// Token: 0x06000ADC RID: 2780 RVA: 0x0002B10C File Offset: 0x0002930C
		public new IEnumerable<TElement> Execute()
		{
			return base.Execute<TElement>(this.Context, this.Translate());
		}

		/// <summary>Expands a query to include entities from a related entity set in the query response.</summary>
		/// <returns>A new query that includes the requested $expand query option appended to the URI of the supplied query.</returns>
		/// <param name="path">The expand path in the format Orders/Order_Details.</param>
		// Token: 0x06000ADD RID: 2781 RVA: 0x0002B120 File Offset: 0x00029320
		public DataServiceQuery<TElement> Expand(string path)
		{
			Util.CheckArgumentNullAndEmpty(path, "path");
			return (DataServiceQuery<TElement>)this.Provider.CreateQuery<TElement>(Expression.Call(Expression.Convert(this.Expression, typeof(DataServiceQuery<TElement>.DataServiceOrderedQuery)), DataServiceQuery<TElement>.expandMethodInfo, new Expression[] { Expression.Constant(path) }));
		}

		/// <summary>Expands a query to include entities from a related entity set in the query response, where the related entity is of a specific type in a type hierarchy. </summary>
		/// <returns>Returns a <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> that with the expand option included.</returns>
		/// <param name="navigationPropertyAccessor">A lambda expression that indicates the navigation property that returns the entity set to include in the expanded query.</param>
		/// <typeparam name="TTarget">Target type of the last property on the expand path.</typeparam>
		// Token: 0x06000ADE RID: 2782 RVA: 0x0002B178 File Offset: 0x00029378
		public DataServiceQuery<TElement> Expand<TTarget>(Expression<Func<TElement, TTarget>> navigationPropertyAccessor)
		{
			Util.CheckArgumentNull<Expression<Func<TElement, TTarget>>>(navigationPropertyAccessor, "navigationPropertyAccessor");
			MethodInfo methodInfo = DataServiceQuery<TElement>.expandGenericMethodInfo.MakeGenericMethod(new Type[] { typeof(TTarget) });
			return (DataServiceQuery<TElement>)this.Provider.CreateQuery<TElement>(Expression.Call(Expression.Convert(this.Expression, typeof(DataServiceQuery<TElement>.DataServiceOrderedQuery)), methodInfo, new Expression[] { navigationPropertyAccessor }));
		}

		/// <summary>Requests that the count of all entities in the entity set be returned inline with the query results.</summary>
		/// <returns>A new <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> object that has the inline count option set.</returns>
		// Token: 0x06000ADF RID: 2783 RVA: 0x0002B1E8 File Offset: 0x000293E8
		public DataServiceQuery<TElement> IncludeTotalCount()
		{
			MethodInfo method = typeof(DataServiceQuery<TElement>).GetMethod("IncludeTotalCount");
			return (DataServiceQuery<TElement>)this.Provider.CreateQuery<TElement>(Expression.Call(Expression.Convert(this.Expression, typeof(DataServiceQuery<TElement>.DataServiceOrderedQuery)), method));
		}

		/// <summary>Creates a new <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> with the query option set in the URI generated by the returned query.</summary>
		/// <returns>A new query that includes the requested query option appended to the URI of the supplied query</returns>
		/// <param name="name">The string value that contains the name of the query string option to add.</param>
		/// <param name="value">The object that contains the value of the query string option.</param>
		// Token: 0x06000AE0 RID: 2784 RVA: 0x0002B238 File Offset: 0x00029438
		public DataServiceQuery<TElement> AddQueryOption(string name, object value)
		{
			Util.CheckArgumentNull<string>(name, "name");
			Util.CheckArgumentNull<object>(value, "value");
			MethodInfo method = typeof(DataServiceQuery<TElement>).GetMethod("AddQueryOption");
			return (DataServiceQuery<TElement>)this.Provider.CreateQuery<TElement>(Expression.Call(Expression.Convert(this.Expression, typeof(DataServiceQuery<TElement>.DataServiceOrderedQuery)), method, new Expression[]
			{
				Expression.Constant(name),
				Expression.Constant(value, typeof(object))
			}));
		}

		/// <summary>Executes the query and returns the results as a collection.</summary>
		/// <returns>A typed enumerator over the results in which TElement represents the type of the query results.</returns>
		// Token: 0x06000AE1 RID: 2785 RVA: 0x0002B2C1 File Offset: 0x000294C1
		public IEnumerator<TElement> GetEnumerator()
		{
			return this.Execute().GetEnumerator();
		}

		/// <summary>Represents the URI of the query to the data service.</summary>
		/// <returns>A URI as string that represents the query to the data service for this <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> instance.</returns>
		// Token: 0x06000AE2 RID: 2786 RVA: 0x0002B2D0 File Offset: 0x000294D0
		public override string ToString()
		{
			string text;
			try
			{
				text = this.QueryComponents(this.Context.Model).Uri.ToString();
			}
			catch (NotSupportedException ex)
			{
				text = Strings.ALinq_TranslationError(ex.Message);
			}
			return text;
		}

		/// <summary>Executes the query and returns the results as a collection.</summary>
		/// <returns>An enumerator over the query results.</returns>
		// Token: 0x06000AE3 RID: 2787 RVA: 0x0002B31C File Offset: 0x0002951C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// gets the UriTranslateResult for a the query
		/// </summary>
		/// <param name="model">The client model.</param>
		/// <returns>an instance of QueryComponents.</returns>
		// Token: 0x06000AE4 RID: 2788 RVA: 0x0002B324 File Offset: 0x00029524
		internal override QueryComponents QueryComponents(ClientEdmModel model)
		{
			return this.Translate();
		}

		/// Synchronous methods not available
		/// <summary>
		/// Returns an IEnumerable from an Internet resource. 
		/// </summary>
		/// <returns>An IEnumerable that contains the response from the Internet resource.</returns>
		// Token: 0x06000AE5 RID: 2789 RVA: 0x0002B32C File Offset: 0x0002952C
		internal override IEnumerable ExecuteInternal()
		{
			return this.Execute();
		}

		/// <summary>
		/// Begins an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="callback">The AsyncCallback delegate.</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>An IAsyncResult that references the asynchronous request for a response.</returns>
		// Token: 0x06000AE6 RID: 2790 RVA: 0x0002B334 File Offset: 0x00029534
		internal override IAsyncResult BeginExecuteInternal(AsyncCallback callback, object state)
		{
			return this.BeginExecute(callback, state);
		}

		/// <summary>
		/// Ends an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="asyncResult">The pending request for a response. </param>
		/// <returns>An IEnumerable that contains the response from the Internet resource.</returns>
		// Token: 0x06000AE7 RID: 2791 RVA: 0x0002B33E File Offset: 0x0002953E
		internal override IEnumerable EndExecuteInternal(IAsyncResult asyncResult)
		{
			return this.EndExecute(asyncResult);
		}

		/// <summary>
		/// gets the query components for the query after translating
		/// </summary>
		/// <returns>QueryComponents for query</returns>
		// Token: 0x06000AE8 RID: 2792 RVA: 0x0002B347 File Offset: 0x00029547
		private QueryComponents Translate()
		{
			if (this.queryComponents == null)
			{
				this.queryComponents = this.queryProvider.Translate(this.queryExpression);
			}
			return this.queryComponents;
		}

		/// <summary>Method info for the v1 Expand method.</summary>
		// Token: 0x040005E9 RID: 1513
		private static readonly MethodInfo expandMethodInfo = typeof(DataServiceQuery<TElement>).GetMethod("Expand", new Type[] { typeof(string) });

		/// <summary>Method info for the generic version of the Expand method</summary>
		// Token: 0x040005EA RID: 1514
		private static readonly MethodInfo expandGenericMethodInfo = (MethodInfo)typeof(DataServiceQuery<TElement>).GetMember("Expand*").Single<MemberInfo>((MemberInfo m) => ((MethodInfo)m).GetGenericArguments().Count<Type>() == 1);

		/// <summary>Linq Expression</summary>
		// Token: 0x040005EB RID: 1515
		private readonly Expression queryExpression;

		/// <summary>Linq Query Provider</summary>
		// Token: 0x040005EC RID: 1516
		private readonly DataServiceQueryProvider queryProvider;

		/// <summary>Uri, Projection, Version for translated query</summary>
		// Token: 0x040005ED RID: 1517
		private QueryComponents queryComponents;

		/// <summary>
		/// Ordered DataServiceQuery which implements IOrderedQueryable.
		/// </summary>
		// Token: 0x02000130 RID: 304
		internal class DataServiceOrderedQuery : DataServiceQuery<TElement>, IOrderedQueryable<TElement>, IQueryable<TElement>, IEnumerable<TElement>, IOrderedQueryable, IQueryable, IEnumerable
		{
			/// <summary>
			/// constructor
			/// </summary>
			/// <param name="expression">expression for query</param>
			/// <param name="provider">query provider for query</param>
			// Token: 0x06000AEB RID: 2795 RVA: 0x0002B3FF File Offset: 0x000295FF
			internal DataServiceOrderedQuery(Expression expression, DataServiceQueryProvider provider)
				: base(expression, provider)
			{
			}
		}
	}
}
