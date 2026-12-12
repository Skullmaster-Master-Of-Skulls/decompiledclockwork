using System;

namespace AutoMapper
{
	/// <summary>
	/// Mapping execution strategy, as a chain of responsibility
	/// </summary>
	// Token: 0x02000021 RID: 33
	public interface IObjectMapper
	{
		/// <summary>
		/// Performs a map
		/// </summary>
		/// <param name="context">Resolution context</param>
		/// <returns>Mapped object</returns>
		// Token: 0x060000EB RID: 235
		object Map(ResolutionContext context);

		/// <summary>
		/// When true, the mapping engine will use this mapper as the strategy
		/// </summary>
		/// <param name="context">Resolution context</param>
		/// <returns>Is match</returns>
		// Token: 0x060000EC RID: 236
		bool IsMatch(TypePair context);
	}
}
