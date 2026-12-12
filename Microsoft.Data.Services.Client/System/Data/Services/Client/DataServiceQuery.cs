using System;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>non-generic placeholder for generic implementation</summary>
	// Token: 0x0200010B RID: 267
	public abstract class DataServiceQuery : DataServiceRequest, IQueryable, IEnumerable
	{
		/// <summary>internal constructor so that only our assembly can provide an implementation</summary>
		// Token: 0x060008C0 RID: 2240 RVA: 0x0002489C File Offset: 0x00022A9C
		internal DataServiceQuery()
		{
		}

		/// <summary>Represents an expression that contains the query to the data service.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> object that represents the query.</returns>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060008C1 RID: 2241
		public abstract Expression Expression { get; }

		/// <summary>Represents the query provider instance.</summary>
		/// <returns>An <see cref="T:System.Linq.IQueryProvider" /> representing the data source provider.</returns>
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060008C2 RID: 2242
		public abstract IQueryProvider Provider { get; }

		/// <summary>Gets the <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection returned by the query.</summary>
		/// <returns>An enumerator over the query results.</returns>
		/// <remarks>Expect derived class to override this with an explict interface implementation</remarks>
		// Token: 0x060008C3 RID: 2243 RVA: 0x000248A4 File Offset: 0x00022AA4
		IEnumerator IEnumerable.GetEnumerator()
		{
			throw Error.NotImplemented();
		}

		/// <summary>Executes the query against the data service.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> that contains the results of the query operation.</returns>
		/// <exception cref="T:System.Data.Services.Client.DataServiceQueryException">When the data service returns an HTTP 404: Resource Not Found error.</exception>
		// Token: 0x060008C4 RID: 2244 RVA: 0x000248AB File Offset: 0x00022AAB
		public IEnumerable Execute()
		{
			return this.ExecuteInternal();
		}

		/// <summary>Asynchronously sends a request to execute the data service query.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object that is used to track the status of the asynchronous operation.</returns>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		// Token: 0x060008C5 RID: 2245 RVA: 0x000248B3 File Offset: 0x00022AB3
		public IAsyncResult BeginExecute(AsyncCallback callback, object state)
		{
			return this.BeginExecuteInternal(callback, state);
		}

		/// <summary>Called to complete the asynchronous operation of executing a data service query.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> that contains the results of the query operation.</returns>
		/// <param name="asyncResult">The result from the <see cref="M:System.Data.Services.Client.DataServiceQuery.BeginExecute(System.AsyncCallback,System.Object)" /> operation that contains the query results.</param>
		/// <exception cref="T:System.Data.Services.Client.DataServiceQueryException">When the data service returns an HTTP 404: Resource Not Found error.</exception>
		// Token: 0x060008C6 RID: 2246 RVA: 0x000248BD File Offset: 0x00022ABD
		public IEnumerable EndExecute(IAsyncResult asyncResult)
		{
			return this.EndExecuteInternal(asyncResult);
		}

		/// Synchronous methods not available
		/// <summary>
		/// Returns an IEnumerable from an Internet resource. 
		/// </summary>
		/// <returns>An IEnumerable that contains the response from the Internet resource.</returns>
		// Token: 0x060008C7 RID: 2247
		internal abstract IEnumerable ExecuteInternal();

		/// <summary>
		/// Begins an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="callback">The AsyncCallback delegate.</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>An IAsyncResult that references the asynchronous request for a response.</returns>
		// Token: 0x060008C8 RID: 2248
		internal abstract IAsyncResult BeginExecuteInternal(AsyncCallback callback, object state);

		/// <summary>
		/// Ends an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="asyncResult">The pending request for a response. </param>
		/// <returns>An IEnumerable that contains the response from the Internet resource.</returns>
		// Token: 0x060008C9 RID: 2249
		internal abstract IEnumerable EndExecuteInternal(IAsyncResult asyncResult);
	}
}
