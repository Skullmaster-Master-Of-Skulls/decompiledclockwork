using System;

namespace AutoMapper
{
	/// <summary>
	/// Custom resolver options
	/// </summary>
	/// <typeparam name="TSource">Source type</typeparam>
	// Token: 0x02000026 RID: 38
	public interface IResolverConfigurationExpression<TSource> : IResolutionExpression<TSource>, IResolutionExpression
	{
		/// <summary>
		/// Construct the value resolver with the supplied constructor function
		/// </summary>
		/// <param name="constructor">Value resolver constructor function</param>
		/// <returns>Itself</returns>
		// Token: 0x0600011D RID: 285
		IResolutionExpression<TSource> ConstructedBy(Func<IValueResolver> constructor);
	}
}
