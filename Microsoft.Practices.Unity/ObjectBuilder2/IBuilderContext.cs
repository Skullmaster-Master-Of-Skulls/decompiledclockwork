using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents the context in which a build-up or tear-down operation runs.
	/// </summary>
	// Token: 0x02000037 RID: 55
	public interface IBuilderContext
	{
		/// <summary>
		/// Gets the head of the strategy chain.
		/// </summary>
		/// <returns>
		/// The strategy that's first in the chain; returns null if there are no
		/// strategies in the chain.
		/// </returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000C0 RID: 192
		IStrategyChain Strategies { get; }

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> associated with the build.
		/// </summary>
		/// <value>
		/// The <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> associated with the build.
		/// </value>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C1 RID: 193
		ILifetimeContainer Lifetime { get; }

		/// <summary>
		/// Gets the original build key for the build operation.
		/// </summary>
		/// <value>
		/// The original build key for the build operation.
		/// </value>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000C2 RID: 194
		NamedTypeBuildKey OriginalBuildKey { get; }

		/// <summary>
		/// Get the current build key for the current build operation.
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000C3 RID: 195
		// (set) Token: 0x060000C4 RID: 196
		NamedTypeBuildKey BuildKey { get; set; }

		/// <summary>
		/// The set of policies that were passed into this context.
		/// </summary>
		/// <remarks>This returns the policies passed into the context.
		/// Policies added here will remain after buildup completes.</remarks>
		/// <value>The persistent policies for the current context.</value>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000C5 RID: 197
		IPolicyList PersistentPolicies { get; }

		/// <summary>
		/// Gets the policies for the current context. 
		/// </summary>
		/// <remarks>Any policies added to this object are transient
		/// and will be erased at the end of the buildup.</remarks>
		/// <value>
		/// The policies for the current context.
		/// </value>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000C6 RID: 198
		IPolicyList Policies { get; }

		/// <summary>
		/// Gets the collection of <see cref="T:Microsoft.Practices.ObjectBuilder2.IRequiresRecovery" /> objects
		/// that need to execute in event of an exception.
		/// </summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000C7 RID: 199
		IRecoveryStack RecoveryStack { get; }

		/// <summary>
		/// The current object being built up or torn down.
		/// </summary>
		/// <value>
		/// The current object being manipulated by the build operation. May
		/// be null if the object hasn't been created yet.</value>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000C8 RID: 200
		// (set) Token: 0x060000C9 RID: 201
		object Existing { get; set; }

		/// <summary>
		/// Flag indicating if the build operation should continue.
		/// </summary>
		/// <value>true means that building should not call any more
		/// strategies, false means continue to the next strategy.</value>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000CA RID: 202
		// (set) Token: 0x060000CB RID: 203
		bool BuildComplete { get; set; }

		/// <summary>
		/// An object representing what is currently being done in the
		/// build chain. Used to report back errors if there's a failure.
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000CC RID: 204
		// (set) Token: 0x060000CD RID: 205
		object CurrentOperation { get; set; }

		/// <summary>
		/// The build context used to resolve a dependency during the build operation represented by this context.
		/// </summary>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000CE RID: 206
		IBuilderContext ChildContext { get; }

		/// <summary>
		/// Add a new set of resolver override objects to the current build operation.
		/// </summary>
		/// <param name="newOverrides"><see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> objects to add.</param>
		// Token: 0x060000CF RID: 207
		void AddResolverOverrides(IEnumerable<ResolverOverride> newOverrides);

		/// <summary>
		/// Get a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> object for the given <paramref name="dependencyType" />
		/// or null if that dependency hasn't been overridden.
		/// </summary>
		/// <param name="dependencyType">Type of the dependency.</param>
		/// <returns>Resolver to use, or null if no override matches for the current operation.</returns>
		// Token: 0x060000D0 RID: 208
		IDependencyResolverPolicy GetOverriddenResolver(Type dependencyType);

		/// <summary>
		/// A convenience method to do a new buildup operation on an existing context.
		/// </summary>
		/// <param name="newBuildKey">Key to use to build up.</param>
		/// <returns>Created object.</returns>
		// Token: 0x060000D1 RID: 209
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "BuildUp", Justification = "BuildUp is correct.")]
		object NewBuildUp(NamedTypeBuildKey newBuildKey);

		/// <summary>
		/// A convenience method to do a new buildup operation on an existing context. This
		/// overload allows you to specify extra policies which will be in effect for the duration
		/// of the build.
		/// </summary>
		/// <param name="newBuildKey">Key defining what to build up.</param>
		/// <param name="childCustomizationBlock">A delegate that takes a <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderContext" />. This
		/// is invoked with the new child context before the build up process starts. This gives callers
		/// the opportunity to customize the context for the build process.</param>
		/// <returns>Created object.</returns>
		// Token: 0x060000D2 RID: 210
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "BuildUp", Justification = "BuildUp is correct.")]
		object NewBuildUp(NamedTypeBuildKey newBuildKey, Action<IBuilderContext> childCustomizationBlock);
	}
}
