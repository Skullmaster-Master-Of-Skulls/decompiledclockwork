using System;

namespace AutoMapper
{
	/// <summary>
	/// Configuration options for an individual member
	/// </summary>
	// Token: 0x0200001D RID: 29
	public interface IMemberConfigurationExpression : IMemberConfigurationExpression<object>
	{
		/// <summary>
		/// Map from a specific source member
		/// </summary>
		/// <param name="sourceMember">Source member to map from</param>
		// Token: 0x060000E3 RID: 227
		void MapFrom(string sourceMember);
	}
}
