using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// The <see cref="T:Microsoft.Practices.Unity.ExtensionContext" /> class provides the means for extension objects
	/// to manipulate the internal state of the <see cref="T:Microsoft.Practices.Unity.UnityContainer" />.
	/// </summary>
	// Token: 0x0200007C RID: 124
	public abstract class ExtensionContext
	{
		/// <summary>
		/// The container that this context is associated with.
		/// </summary>
		/// <value>The <see cref="T:Microsoft.Practices.Unity.IUnityContainer" /> object.</value>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000229 RID: 553
		public abstract IUnityContainer Container { get; }

		/// <summary>
		/// The strategies this container uses.
		/// </summary>
		/// <value>The <see cref="T:Microsoft.Practices.ObjectBuilder2.StagedStrategyChain`1" /> that the container uses to build objects.</value>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600022A RID: 554
		public abstract StagedStrategyChain<UnityBuildStage> Strategies { get; }

		/// <summary>
		/// The strategies this container uses to construct build plans.
		/// </summary>
		/// <value>The <see cref="T:Microsoft.Practices.ObjectBuilder2.StagedStrategyChain`1" /> that this container uses when creating
		/// build plans.</value>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600022B RID: 555
		public abstract StagedStrategyChain<UnityBuildStage> BuildPlanStrategies { get; }

		/// <summary>
		/// The policies this container uses.
		/// </summary>
		/// <remarks>The <see cref="T:Microsoft.Practices.ObjectBuilder2.IPolicyList" /> the that container uses to build objects.</remarks>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600022C RID: 556
		public abstract IPolicyList Policies { get; }

		/// <summary>
		/// The <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> that this container uses.
		/// </summary>
		/// <value>The <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimeContainer" /> is used to manage <see cref="T:System.IDisposable" /> objects that the container is managing.</value>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600022D RID: 557
		public abstract ILifetimeContainer Lifetime { get; }

		/// <summary>
		/// Store a type/name pair for later resolution.
		/// </summary>
		/// <remarks>
		/// <para>
		/// When users register type mappings (or other things) with a named key, this method
		/// allows you to register that name with the container so that when the <see cref="M:Microsoft.Practices.Unity.IUnityContainer.ResolveAll(System.Type,Microsoft.Practices.Unity.ResolverOverride[])" />
		/// method is called, that name is included in the list that is returned.
		/// </para></remarks>
		/// <param name="t"><see cref="T:System.Type" /> to register.</param>
		/// <param name="name">Name associated with that type.</param>
		// Token: 0x0600022E RID: 558
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "Parameter name is meaningful enough in context")]
		public abstract void RegisterNamedType(Type t, string name);

		/// <summary>
		/// This event is raised when the <see cref="M:Microsoft.Practices.Unity.IUnityContainer.RegisterType(System.Type,System.Type,System.String,Microsoft.Practices.Unity.LifetimeManager,Microsoft.Practices.Unity.InjectionMember[])" /> method,
		/// or one of its overloads, is called.
		/// </summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600022F RID: 559
		// (remove) Token: 0x06000230 RID: 560
		public abstract event EventHandler<RegisterEventArgs> Registering;

		/// <summary>
		/// This event is raised when the <see cref="M:Microsoft.Practices.Unity.IUnityContainer.RegisterInstance(System.Type,System.String,System.Object,Microsoft.Practices.Unity.LifetimeManager)" /> method,
		/// or one of its overloads, is called.
		/// </summary>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000231 RID: 561
		// (remove) Token: 0x06000232 RID: 562
		public abstract event EventHandler<RegisterInstanceEventArgs> RegisteringInstance;

		/// <summary>
		/// This event is raised when the <see cref="M:Microsoft.Practices.Unity.IUnityContainer.CreateChildContainer" /> method is called, providing 
		/// the newly created child container to extensions to act on as they see fit.
		/// </summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000233 RID: 563
		// (remove) Token: 0x06000234 RID: 564
		public abstract event EventHandler<ChildContainerCreatedEventArgs> ChildContainerCreated;
	}
}
