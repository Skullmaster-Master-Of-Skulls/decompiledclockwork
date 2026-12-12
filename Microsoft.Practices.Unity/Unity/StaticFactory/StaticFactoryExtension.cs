using System;

namespace Microsoft.Practices.Unity.StaticFactory
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.Unity.UnityContainerExtension" /> that lets you register a
	/// delegate with the container to create an object, rather than calling
	/// the object's constructor.
	/// </summary>
	// Token: 0x02000078 RID: 120
	[Obsolete("Use RegisterType<TInterface, TImpl>(new InjectionFactory(...)) instead of the extension's methods.")]
	public class StaticFactoryExtension : UnityContainerExtension, IStaticFactoryConfiguration, IUnityContainerExtensionConfigurator
	{
		/// <summary>
		/// Initialize this extension. This particular extension requires no
		/// initialization work.
		/// </summary>
		// Token: 0x060001FE RID: 510 RVA: 0x000073EF File Offset: 0x000055EF
		protected override void Initialize()
		{
		}

		/// <summary>
		/// Register the given factory delegate to be called when the container is
		/// asked to resolve <typeparamref name="TTypeToBuild" /> and <paramref name="name" />.
		/// </summary>
		/// <typeparam name="TTypeToBuild">Type that will be requested from the container.</typeparam>
		/// <param name="name">The name that will be used when requesting to resolve this type.</param>
		/// <param name="factoryMethod">Delegate to invoke to create the instance.</param>
		/// <returns>The container extension object this method was invoked on.</returns>
		// Token: 0x060001FF RID: 511 RVA: 0x000073F4 File Offset: 0x000055F4
		public IStaticFactoryConfiguration RegisterFactory<TTypeToBuild>(string name, Func<IUnityContainer, object> factoryMethod)
		{
			base.Container.RegisterType<TTypeToBuild>(name, new InjectionMember[]
			{
				new InjectionFactory(factoryMethod)
			});
			return this;
		}

		/// <summary>
		/// Register the given factory delegate to be called when the container is
		/// asked to resolve <typeparamref name="TTypeToBuild" />.
		/// </summary>
		/// <typeparam name="TTypeToBuild">Type that will be requested from the container.</typeparam>
		/// <param name="factoryMethod">Delegate to invoke to create the instance.</param>
		/// <returns>The container extension object this method was invoked on.</returns>
		// Token: 0x06000200 RID: 512 RVA: 0x00007420 File Offset: 0x00005620
		public IStaticFactoryConfiguration RegisterFactory<TTypeToBuild>(Func<IUnityContainer, object> factoryMethod)
		{
			return this.RegisterFactory<TTypeToBuild>(null, factoryMethod);
		}
	}
}
