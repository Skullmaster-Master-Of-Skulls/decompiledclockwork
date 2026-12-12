using System;

namespace AutoMapper
{
	/// <summary>
	/// Custom resolver options
	/// </summary>
	// Token: 0x02000028 RID: 40
	public interface IResolverConfigurationExpression : IResolutionExpression
	{
		/// <summary>
		/// Construct the value resolver using supplied constructor function
		/// </summary>
		/// <param name="constructor">Value resolver constructor function</param>
		/// <returns>Itself</returns>
		// Token: 0x06000121 RID: 289
		IResolutionExpression ConstructedBy(Func<IValueResolver> constructor);
	}
}
