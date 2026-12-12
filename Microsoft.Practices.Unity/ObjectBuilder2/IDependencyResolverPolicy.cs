using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A strategy that is used at build plan execution time
	/// to resolve a dependent value.
	/// </summary>
	// Token: 0x02000027 RID: 39
	public interface IDependencyResolverPolicy : IBuilderPolicy
	{
		/// <summary>
		/// Get the value for a dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <returns>The value for the dependency.</returns>
		// Token: 0x0600008D RID: 141
		object Resolve(IBuilderContext context);
	}
}
