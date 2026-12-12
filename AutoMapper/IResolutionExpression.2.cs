using System;

namespace AutoMapper
{
	/// <summary>
	/// Custom resolver options
	/// </summary>
	// Token: 0x02000025 RID: 37
	public interface IResolutionExpression
	{
		/// <summary>
		/// Use the supplied member as the input to the resolver instead of the root source object
		/// </summary>
		/// <param name="sourcePropertyName">Property name to use</param>
		// Token: 0x0600011C RID: 284
		void FromMember(string sourcePropertyName);
	}
}
