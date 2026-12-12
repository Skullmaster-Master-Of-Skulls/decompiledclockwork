using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderPolicy" /> that can create and return an <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuildPlanPolicy" />
	/// for the given build key.
	/// </summary>
	// Token: 0x02000005 RID: 5
	public interface IBuildPlanCreatorPolicy : IBuilderPolicy
	{
		/// <summary>
		/// Create a build plan using the given context and build key.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="buildKey">Current build key.</param>
		/// <returns>The build plan.</returns>
		// Token: 0x06000005 RID: 5
		IBuildPlanPolicy CreatePlan(IBuilderContext context, NamedTypeBuildKey buildKey);
	}
}
