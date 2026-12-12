using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A builder policy that lets you keep track of the current
	/// resolvers and will remove them from the given policy set.
	/// </summary>
	// Token: 0x0200006B RID: 107
	public interface IDependencyResolverTrackerPolicy : IBuilderPolicy
	{
		/// <summary>
		/// Add a new resolver to track by key.
		/// </summary>
		/// <param name="key">Key that was used to add the resolver to the policy set.</param>
		// Token: 0x060001C2 RID: 450
		void AddResolverKey(object key);

		/// <summary>
		/// Remove the currently tracked resolvers from the given policy list.
		/// </summary>
		/// <param name="policies">Policy list to remove the resolvers from.</param>
		// Token: 0x060001C3 RID: 451
		void RemoveResolvers(IPolicyList policies);
	}
}
