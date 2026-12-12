using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Response to a batched query or Execute call.
	/// </summary>
	/// <typeparam name="T">The type to construct for the request results</typeparam>
	// Token: 0x0200010F RID: 271
	public sealed class QueryOperationResponse<T> : QueryOperationResponse, IEnumerable<T>, IEnumerable
	{
		/// <summary>
		/// constructor
		/// </summary>
		/// <param name="headers">HTTP headers</param>
		/// <param name="query">original query</param>
		/// <param name="results">retrieved objects</param>
		// Token: 0x060008E3 RID: 2275 RVA: 0x00024B7C File Offset: 0x00022D7C
		internal QueryOperationResponse(HeaderCollection headers, DataServiceRequest query, MaterializeAtom results)
			: base(headers, query, results)
		{
		}

		/// <summary>The server result set count value from a query, if the query has requested the value.</summary>
		/// <returns>The return value can be either zero or a positive value equal to the number of entities in the set on the server.</returns>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00024B87 File Offset: 0x00022D87
		public override long TotalCount
		{
			get
			{
				if (base.Results != null && base.Results.IsCountable)
				{
					return base.Results.CountValue();
				}
				throw new InvalidOperationException(Strings.MaterializeFromAtom_CountNotPresent);
			}
		}

		/// <summary>Gets a <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation`1" /> object that contains the URI that is used to retrieve the next results page.</summary>
		/// <returns>An object that contains the URI that is used to return the next results page.</returns>
		// Token: 0x060008E5 RID: 2277 RVA: 0x00024BB4 File Offset: 0x00022DB4
		public new DataServiceQueryContinuation<T> GetContinuation()
		{
			return (DataServiceQueryContinuation<T>)base.GetContinuation();
		}

		/// <summary>Executes the <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> and gets <see cref="T:System.Data.Services.Client.QueryOperationResponse`1" /> items.</summary>
		/// <returns>An enumerator to a collection of <see cref="T:System.Data.Services.Client.QueryOperationResponse`1" /> items.</returns>
		/// <remarks>In the case of Collection(primitive) or Collection(complex), the entire collection is
		/// materialized when this is called.</remarks>
		// Token: 0x060008E6 RID: 2278 RVA: 0x00024BD3 File Offset: 0x00022DD3
		public new IEnumerator<T> GetEnumerator()
		{
			return base.GetEnumeratorHelper<IEnumerator<T>>(() => base.Results.Cast<T>().GetEnumerator());
		}
	}
}
