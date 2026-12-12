using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A class that lets you specify a factory method the container
	/// will use to create the object.
	/// </summary>
	/// <remarks>This is a significantly easier way to do the same
	/// thing the old static factory extension was used for.</remarks>
	// Token: 0x02000019 RID: 25
	public class InjectionFactory : InjectionMember
	{
		/// <summary>
		/// Create a new instance of <see cref="T:Microsoft.Practices.Unity.InjectionFactory" /> with
		/// the given factory function.
		/// </summary>
		/// <param name="factoryFunc">Factory function.</param>
		// Token: 0x06000058 RID: 88 RVA: 0x00002E64 File Offset: 0x00001064
		public InjectionFactory(Func<IUnityContainer, object> factoryFunc)
			: this((IUnityContainer c, Type t, string s) => factoryFunc(c))
		{
		}

		/// <summary>
		/// Create a new instance of <see cref="T:Microsoft.Practices.Unity.InjectionFactory" /> with
		/// the given factory function.
		/// </summary>
		/// <param name="factoryFunc">Factory function.</param>
		// Token: 0x06000059 RID: 89 RVA: 0x00002E97 File Offset: 0x00001097
		public InjectionFactory(Func<IUnityContainer, Type, string, object> factoryFunc)
		{
			Guard.ArgumentNotNull(factoryFunc, "factoryFunc");
			this.factoryFunc = factoryFunc;
		}

		/// <summary>
		/// Add policies to the <paramref name="policies" /> to configure the
		/// container to call this constructor with the appropriate parameter values.
		/// </summary>
		/// <param name="serviceType">Type of interface being registered. If no interface,
		/// this will be null. This parameter is ignored in this implementation.</param>
		/// <param name="implementationType">Type of concrete type being registered.</param>
		/// <param name="name">Name used to resolve the type object.</param>
		/// <param name="policies">Policy list to add policies to.</param>
		// Token: 0x0600005A RID: 90 RVA: 0x00002EB4 File Offset: 0x000010B4
		public override void AddPolicies(Type serviceType, Type implementationType, string name, IPolicyList policies)
		{
			Guard.ArgumentNotNull(implementationType, "implementationType");
			Guard.ArgumentNotNull(policies, "policies");
			FactoryDelegateBuildPlanPolicy factoryDelegateBuildPlanPolicy = new FactoryDelegateBuildPlanPolicy(this.factoryFunc);
			policies.Set(factoryDelegateBuildPlanPolicy, new NamedTypeBuildKey(implementationType, name));
		}

		// Token: 0x04000015 RID: 21
		private readonly Func<IUnityContainer, Type, string, object> factoryFunc;
	}
}
