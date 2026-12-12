using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents a builder policy for mapping build keys.
	/// </summary>
	// Token: 0x02000048 RID: 72
	public interface IBuildKeyMappingPolicy : IBuilderPolicy
	{
		/// <summary>
		/// Maps the build key.
		/// </summary>
		/// <param name="buildKey">The build key to map.</param>
		/// <param name="context">Current build context. Used for contextual information
		/// if writing a more sophisticated mapping. This parameter can be null
		/// (called when getting container registrations).</param>
		/// <returns>The new build key.</returns>
		// Token: 0x06000139 RID: 313
		NamedTypeBuildKey Map(NamedTypeBuildKey buildKey, IBuilderContext context);
	}
}
