using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A custom collection over <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderPolicy" /> objects.
	/// </summary>
	// Token: 0x0200003F RID: 63
	public interface IPolicyList
	{
		/// <summary>
		/// Removes an individual policy type for a build key.
		/// </summary>
		/// <param name="policyInterface">The type of policy to remove.</param>
		/// <param name="buildKey">The key the policy applies.</param>
		// Token: 0x06000105 RID: 261
		void Clear(Type policyInterface, object buildKey);

		/// <summary>
		/// Removes all policies from the list.
		/// </summary>
		// Token: 0x06000106 RID: 262
		void ClearAll();

		/// <summary>
		/// Removes a default policy.
		/// </summary>
		/// <param name="policyInterface">The type the policy was registered as.</param>
		// Token: 0x06000107 RID: 263
		void ClearDefault(Type policyInterface);

		/// <summary>
		/// Gets an individual policy.
		/// </summary>
		/// <param name="policyInterface">The interface the policy is registered under.</param>
		/// <param name="buildKey">The key the policy applies.</param>
		/// <param name="localOnly">true if the policy searches local only; otherwise false to search up the parent chain.</param>
		/// <param name="containingPolicyList">The policy list in the chain that the searched for policy was found in, null if the policy was
		/// not found.</param>
		/// <returns>The policy in the list, if present; returns null otherwise.</returns>
		// Token: 0x06000108 RID: 264
		[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "Backwards compatibility with ObjectBuilder")]
		[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Get", Justification = "Backwards compatibility with ObjectBuilder")]
		IBuilderPolicy Get(Type policyInterface, object buildKey, bool localOnly, out IPolicyList containingPolicyList);

		/// <summary>
		/// Get the non default policy.
		/// </summary>
		/// <param name="policyInterface">The interface the policy is registered under.</param>
		/// <param name="buildKey">The key the policy applies to.</param>
		/// <param name="localOnly">True if the search should be in the local policy list only; otherwise false to search up the parent chain.</param>
		/// <param name="containingPolicyList">The policy list in the chain that the searched for policy was found in, null if the policy was
		/// not found.</param>
		/// <returns>The policy in the list if present; returns null otherwise.</returns>
		// Token: 0x06000109 RID: 265
		[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "Backwards compatibility with ObjectBuilder")]
		IBuilderPolicy GetNoDefault(Type policyInterface, object buildKey, bool localOnly, out IPolicyList containingPolicyList);

		/// <summary>
		/// Sets an individual policy.
		/// </summary>
		/// <param name="policyInterface">The <see cref="T:System.Type" /> of the policy.</param>
		/// <param name="policy">The policy to be registered.</param>
		/// <param name="buildKey">The key the policy applies.</param>
		// Token: 0x0600010A RID: 266
		[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Set", Justification = "Backwards compatibility with ObjectBuilder")]
		void Set(Type policyInterface, IBuilderPolicy policy, object buildKey);

		/// <summary>
		/// Sets a default policy. When checking for a policy, if no specific individual policy
		/// is available, the default will be used.
		/// </summary>
		/// <param name="policyInterface">The interface to register the policy under.</param>
		/// <param name="policy">The default policy to be registered.</param>
		// Token: 0x0600010B RID: 267
		void SetDefault(Type policyInterface, IBuilderPolicy policy);
	}
}
