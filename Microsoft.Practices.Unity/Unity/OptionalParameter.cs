using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> that can be passed to
	/// <see cref="M:Microsoft.Practices.Unity.IUnityContainer.RegisterType(System.Type,System.Type,System.String,Microsoft.Practices.Unity.LifetimeManager,Microsoft.Practices.Unity.InjectionMember[])" /> to configure a
	/// parameter or property as an optional dependency.
	/// </summary>
	// Token: 0x0200001B RID: 27
	public class OptionalParameter : TypedInjectionValue
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.OptionalParameter" /> object that
		/// specifies the given <paramref name="type" />.
		/// </summary>
		/// <param name="type">Type of the dependency.</param>
		// Token: 0x0600005F RID: 95 RVA: 0x00002F99 File Offset: 0x00001199
		public OptionalParameter(Type type)
			: this(type, null)
		{
		}

		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.OptionalParameter" /> object that
		/// specifies the given <paramref name="type" /> and <paramref name="name" />.
		/// </summary>
		/// <param name="type">Type of the dependency.</param>
		/// <param name="name">Name for the dependency.</param>
		// Token: 0x06000060 RID: 96 RVA: 0x00002FA3 File Offset: 0x000011A3
		public OptionalParameter(Type type, string name)
			: base(type)
		{
			this.name = name;
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance that will
		/// return this types value for the parameter.
		/// </summary>
		/// <param name="typeToBuild">Type that contains the member that needs this parameter. Used
		/// to resolve open generic parameters.</param>
		/// <returns>The <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" />.</returns>
		// Token: 0x06000061 RID: 97 RVA: 0x00002FB4 File Offset: 0x000011B4
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
			ReflectionHelper reflectionHelper = new ReflectionHelper(this.ParameterType);
			Type type = reflectionHelper.Type;
			if (reflectionHelper.IsOpenGeneric)
			{
				type = reflectionHelper.GetClosedParameterType(typeToBuild.GenericTypeArguments);
			}
			return new OptionalDependencyResolverPolicy(type, this.name);
		}

		// Token: 0x04000017 RID: 23
		private readonly string name;
	}
}
