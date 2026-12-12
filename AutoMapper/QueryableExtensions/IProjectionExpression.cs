using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace AutoMapper.QueryableExtensions
{
	/// <summary>
	/// Continuation to execute projection
	/// </summary>
	// Token: 0x0200005B RID: 91
	public interface IProjectionExpression
	{
		/// <summary>
		/// Projects the source type to the destination type given the mapping configuration
		/// </summary>
		/// <typeparam name="TResult">Destination type to map to</typeparam>
		/// <param name="parameters">Optional parameter object for parameterized mapping expressions</param>
		/// <returns>Queryable result, use queryable extension methods to project and execute result</returns>
		// Token: 0x0600035C RID: 860
		IQueryable<TResult> To<TResult>(object parameters = null);

		/// <summary>
		/// Projects the source type to the destination type given the mapping configuration
		/// </summary>
		/// <typeparam name="TResult">Destination type to map to</typeparam>
		/// <param name="parameters">Optional parameter object for parameterized mapping expressions</param>
		/// <returns>Queryable result, use queryable extension methods to project and execute result</returns>
		// Token: 0x0600035D RID: 861
		IQueryable<TResult> To<TResult>(IDictionary<string, object> parameters);

		/// <summary>
		/// Projects the source type to the destination type given the mapping configuration
		/// </summary>
		/// <typeparam name="TResult">Destination type to map to</typeparam>
		/// <param name="parameters">Optional parameter object for parameterized mapping expressions</param>
		/// <param name="membersToExpand">Explicit members to expand</param>
		/// <returns>Queryable result, use queryable extension methods to project and execute result</returns>
		// Token: 0x0600035E RID: 862
		IQueryable<TResult> To<TResult>(object parameters = null, params string[] membersToExpand);

		/// <summary>
		/// Projects the source type to the destination type given the mapping configuration
		/// </summary>
		/// <typeparam name="TResult">Destination type to map to</typeparam>
		/// <param name="parameters">Parameters for parameterized mapping expressions</param>
		/// <param name="membersToExpand">Explicit members to expand</param>
		/// <returns>Queryable result, use queryable extension methods to project and execute result</returns>
		// Token: 0x0600035F RID: 863
		IQueryable<TResult> To<TResult>(IDictionary<string, object> parameters, params string[] membersToExpand);

		/// <summary>
		/// Projects the source type to the destination type given the mapping configuration
		/// </summary>
		/// <typeparam name="TResult">Destination type to map to</typeparam>
		/// <param name="membersToExpand">&gt;Explicit members to expand</param>
		/// <param name="parameters">Optional parameter object for parameterized mapping expressions</param>
		/// <returns>Queryable result, use queryable extension methods to project and execute result</returns>
		// Token: 0x06000360 RID: 864
		IQueryable<TResult> To<TResult>(object parameters = null, params Expression<Func<TResult, object>>[] membersToExpand);

		/// <summary>
		/// Projects the source type to the destination type given the mapping configuration
		/// </summary>
		/// <typeparam name="TResult">Destination type to map to</typeparam>
		/// <param name="membersToExpand">&gt;Explicit members to expand</param>
		/// <param name="parameters">Parameters for parameterized mapping expressions</param>
		/// <returns>Queryable result, use queryable extension methods to project and execute result</returns>
		// Token: 0x06000361 RID: 865
		IQueryable<TResult> To<TResult>(IDictionary<string, object> parameters, params Expression<Func<TResult, object>>[] membersToExpand);
	}
}
