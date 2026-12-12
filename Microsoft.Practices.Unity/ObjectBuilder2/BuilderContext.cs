using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents the context in which a build-up or tear-down operation runs.
	/// </summary>
	// Token: 0x02000038 RID: 56
	public class BuilderContext : IBuilderContext
	{
		/// <summary>
		/// Initialize a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.BuilderContext" /> class.
		/// </summary>
		// Token: 0x060000D3 RID: 211 RVA: 0x00003865 File Offset: 0x00001A65
		protected BuilderContext()
		{
		}

		/// <summary>
		/// Initialize a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.BuilderContext" /> class with a <see cref="T:Microsoft.Practices.ObjectBuilder2.IStrategyChain" />, 
		/// <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" />, <see cref="T:Microsoft.Practices.ObjectBuilder2.IPolicyList" /> and the 
		/// build key used to start this build operation. 
		/// </summary>
		/// <param name="chain">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IStrategyChain" /> to use for this context.</param>
		/// <param name="lifetime">The <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> to use for this context.</param>
		/// <param name="policies">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IPolicyList" /> to use for this context.</param>
		/// <param name="originalBuildKey">Build key to start building.</param>
		/// <param name="existing">The existing object to build up.</param>
		// Token: 0x060000D4 RID: 212 RVA: 0x00003878 File Offset: 0x00001A78
		public BuilderContext(IStrategyChain chain, ILifetimeContainer lifetime, IPolicyList policies, NamedTypeBuildKey originalBuildKey, object existing)
		{
			this.chain = chain;
			this.lifetime = lifetime;
			this.originalBuildKey = originalBuildKey;
			this.BuildKey = originalBuildKey;
			this.persistentPolicies = policies;
			this.policies = new PolicyList(this.persistentPolicies);
			this.Existing = existing;
			this.resolverOverrides = new CompositeResolverOverride();
			this.ownsOverrides = true;
		}

		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.ObjectBuilder2.BuilderContext" /> using the explicitly provided
		/// values.
		/// </summary>
		/// <param name="chain">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IStrategyChain" /> to use for this context.</param>
		/// <param name="lifetime">The <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> to use for this context.</param>
		/// <param name="persistentPolicies">The set of persistent policies to use for this context.</param>
		/// <param name="transientPolicies">The set of transient policies to use for this context. It is
		/// the caller's responsibility to ensure that the transient and persistent policies are properly
		/// combined.</param>
		/// <param name="buildKey">Build key for this context.</param>
		/// <param name="existing">Existing object to build up.</param>
		// Token: 0x060000D5 RID: 213 RVA: 0x000038E8 File Offset: 0x00001AE8
		public BuilderContext(IStrategyChain chain, ILifetimeContainer lifetime, IPolicyList persistentPolicies, IPolicyList transientPolicies, NamedTypeBuildKey buildKey, object existing)
		{
			this.chain = chain;
			this.lifetime = lifetime;
			this.persistentPolicies = persistentPolicies;
			this.policies = transientPolicies;
			this.originalBuildKey = buildKey;
			this.BuildKey = buildKey;
			this.Existing = existing;
			this.resolverOverrides = new CompositeResolverOverride();
			this.ownsOverrides = true;
		}

		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.ObjectBuilder2.BuilderContext" /> using the explicitly provided
		/// values.
		/// </summary>
		/// <param name="chain">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IStrategyChain" /> to use for this context.</param>
		/// <param name="lifetime">The <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> to use for this context.</param>
		/// <param name="persistentPolicies">The set of persistent policies to use for this context.</param>
		/// <param name="transientPolicies">The set of transient policies to use for this context. It is
		/// the caller's responsibility to ensure that the transient and persistent policies are properly
		/// combined.</param>
		/// <param name="buildKey">Build key for this context.</param>
		/// <param name="resolverOverrides">The resolver overrides.</param>
		// Token: 0x060000D6 RID: 214 RVA: 0x00003950 File Offset: 0x00001B50
		protected BuilderContext(IStrategyChain chain, ILifetimeContainer lifetime, IPolicyList persistentPolicies, IPolicyList transientPolicies, NamedTypeBuildKey buildKey, CompositeResolverOverride resolverOverrides)
		{
			this.chain = chain;
			this.lifetime = lifetime;
			this.persistentPolicies = persistentPolicies;
			this.policies = transientPolicies;
			this.originalBuildKey = buildKey;
			this.BuildKey = buildKey;
			this.Existing = null;
			this.resolverOverrides = resolverOverrides;
			this.ownsOverrides = false;
		}

		/// <summary>
		/// Gets the head of the strategy chain.
		/// </summary>
		/// <returns>
		/// The strategy that's first in the chain; returns null if there are no
		/// strategies in the chain.
		/// </returns>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000039B1 File Offset: 0x00001BB1
		public IStrategyChain Strategies
		{
			get
			{
				return this.chain;
			}
		}

		/// <summary>
		/// Get the current build key for the current build operation.
		/// </summary>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x000039B9 File Offset: 0x00001BB9
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x000039C1 File Offset: 0x00001BC1
		public NamedTypeBuildKey BuildKey { get; set; }

		/// <summary>
		/// The current object being built up or torn down.
		/// </summary>
		/// <value>
		/// The current object being manipulated by the build operation. May
		/// be null if the object hasn't been created yet.</value>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000039CA File Offset: 0x00001BCA
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000039D2 File Offset: 0x00001BD2
		public object Existing { get; set; }

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> associated with the build.
		/// </summary>
		/// <value>
		/// The <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> associated with the build.
		/// </value>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000039DB File Offset: 0x00001BDB
		public ILifetimeContainer Lifetime
		{
			get
			{
				return this.lifetime;
			}
		}

		/// <summary>
		/// Gets the original build key for the build operation.
		/// </summary>
		/// <value>
		/// The original build key for the build operation.
		/// </value>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000039E3 File Offset: 0x00001BE3
		public NamedTypeBuildKey OriginalBuildKey
		{
			get
			{
				return this.originalBuildKey;
			}
		}

		/// <summary>
		/// The set of policies that were passed into this context.
		/// </summary>
		/// <remarks>This returns the policies passed into the context.
		/// Policies added here will remain after buildup completes.</remarks>
		/// <value>The persistent policies for the current context.</value>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000039EB File Offset: 0x00001BEB
		public IPolicyList PersistentPolicies
		{
			get
			{
				return this.persistentPolicies;
			}
		}

		/// <summary>
		/// Gets the policies for the current context. 
		/// </summary>
		/// <remarks>
		/// Any modifications will be transient (meaning, they will be forgotten when 
		/// the outer BuildUp for this context is finished executing).
		/// </remarks>
		/// <value>
		/// The policies for the current context.
		/// </value>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000039F3 File Offset: 0x00001BF3
		public IPolicyList Policies
		{
			get
			{
				return this.policies;
			}
		}

		/// <summary>
		/// Gets the collection of <see cref="T:Microsoft.Practices.ObjectBuilder2.IRequiresRecovery" /> objects
		/// that need to execute in event of an exception.
		/// </summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000039FB File Offset: 0x00001BFB
		public IRecoveryStack RecoveryStack
		{
			get
			{
				return this.recoveryStack;
			}
		}

		/// <summary>
		/// Flag indicating if the build operation should continue.
		/// </summary>
		/// <value>true means that building should not call any more
		/// strategies, false means continue to the next strategy.</value>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00003A03 File Offset: 0x00001C03
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00003A0B File Offset: 0x00001C0B
		public bool BuildComplete { get; set; }

		/// <summary>
		/// An object representing what is currently being done in the
		/// build chain. Used to report back errors if there's a failure.
		/// </summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00003A14 File Offset: 0x00001C14
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00003A1C File Offset: 0x00001C1C
		public object CurrentOperation { get; set; }

		/// <summary>
		/// The build context used to resolve a dependency during the build operation represented by this context.
		/// </summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00003A25 File Offset: 0x00001C25
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00003A2D File Offset: 0x00001C2D
		public IBuilderContext ChildContext { get; private set; }

		/// <summary>
		/// Add a new set of resolver override objects to the current build operation.
		/// </summary>
		/// <param name="newOverrides"><see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> objects to add.</param>
		// Token: 0x060000E7 RID: 231 RVA: 0x00003A38 File Offset: 0x00001C38
		public void AddResolverOverrides(IEnumerable<ResolverOverride> newOverrides)
		{
			if (!this.ownsOverrides)
			{
				CompositeResolverOverride compositeResolverOverride = this.resolverOverrides;
				this.resolverOverrides = new CompositeResolverOverride();
				this.resolverOverrides.AddRange(compositeResolverOverride);
				this.ownsOverrides = true;
			}
			this.resolverOverrides.AddRange(newOverrides);
		}

		/// <summary>
		/// Get a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> object for the given <paramref name="dependencyType" />
		/// or null if that dependency hasn't been overridden.
		/// </summary>
		/// <param name="dependencyType">Type of the dependency.</param>
		/// <returns>Resolver to use, or null if no override matches for the current operation.</returns>
		// Token: 0x060000E8 RID: 232 RVA: 0x00003A7E File Offset: 0x00001C7E
		public IDependencyResolverPolicy GetOverriddenResolver(Type dependencyType)
		{
			return this.resolverOverrides.GetResolver(this, dependencyType);
		}

		/// <summary>
		/// A convenience method to do a new buildup operation on an existing context.
		/// </summary>
		/// <param name="newBuildKey">Key to use to build up.</param>
		/// <returns>Created object.</returns>
		// Token: 0x060000E9 RID: 233 RVA: 0x00003A90 File Offset: 0x00001C90
		public object NewBuildUp(NamedTypeBuildKey newBuildKey)
		{
			this.ChildContext = new BuilderContext(this.chain, this.lifetime, this.persistentPolicies, this.policies, newBuildKey, this.resolverOverrides);
			object obj = this.ChildContext.Strategies.ExecuteBuildUp(this.ChildContext);
			this.ChildContext = null;
			return obj;
		}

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
		// Token: 0x060000EA RID: 234 RVA: 0x00003AE8 File Offset: 0x00001CE8
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Checked with Guard class")]
		public object NewBuildUp(NamedTypeBuildKey newBuildKey, Action<IBuilderContext> childCustomizationBlock)
		{
			Guard.ArgumentNotNull(childCustomizationBlock, "childCustomizationBlock");
			this.ChildContext = new BuilderContext(this.chain, this.lifetime, this.persistentPolicies, this.policies, newBuildKey, this.resolverOverrides);
			childCustomizationBlock(this.ChildContext);
			object obj = this.ChildContext.Strategies.ExecuteBuildUp(this.ChildContext);
			this.ChildContext = null;
			return obj;
		}

		// Token: 0x04000026 RID: 38
		private readonly IStrategyChain chain;

		// Token: 0x04000027 RID: 39
		private readonly ILifetimeContainer lifetime;

		// Token: 0x04000028 RID: 40
		private readonly IRecoveryStack recoveryStack = new RecoveryStack();

		// Token: 0x04000029 RID: 41
		private readonly NamedTypeBuildKey originalBuildKey;

		// Token: 0x0400002A RID: 42
		private readonly IPolicyList persistentPolicies;

		// Token: 0x0400002B RID: 43
		private readonly IPolicyList policies;

		// Token: 0x0400002C RID: 44
		private CompositeResolverOverride resolverOverrides;

		// Token: 0x0400002D RID: 45
		private bool ownsOverrides;
	}
}
