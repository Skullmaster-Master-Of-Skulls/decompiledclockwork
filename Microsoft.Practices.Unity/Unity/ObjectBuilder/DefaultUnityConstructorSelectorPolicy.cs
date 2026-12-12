using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	/// <summary>
	/// An implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IConstructorSelectorPolicy" /> that is
	/// aware of the build keys used by the Unity container.
	/// </summary>
	// Token: 0x02000091 RID: 145
	public class DefaultUnityConstructorSelectorPolicy : ConstructorSelectorPolicyBase<InjectionConstructorAttribute>
	{
		/// <summary>
		/// Create a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance for the given
		/// <see cref="T:System.Reflection.ParameterInfo" />.
		/// </summary>
		/// <remarks>
		/// This implementation looks for the Unity <see cref="T:Microsoft.Practices.Unity.DependencyAttribute" /> on the
		/// parameter and uses it to create an instance of <see cref="T:Microsoft.Practices.Unity.ObjectBuilder.NamedTypeDependencyResolverPolicy" />
		/// for this parameter.</remarks>
		/// <param name="parameter">Parameter to create the resolver for.</param>
		/// <returns>The resolver object.</returns>
		// Token: 0x060002A7 RID: 679 RVA: 0x000087DC File Offset: 0x000069DC
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		protected override IDependencyResolverPolicy CreateResolver(ParameterInfo parameter)
		{
			Guard.ArgumentNotNull(parameter, "parameter");
			List<DependencyResolutionAttribute> list = parameter.GetCustomAttributes(false).OfType<DependencyResolutionAttribute>().ToList<DependencyResolutionAttribute>();
			if (list.Count > 0)
			{
				return list[0].CreateResolver(parameter.ParameterType);
			}
			return new NamedTypeDependencyResolverPolicy(parameter.ParameterType, null);
		}
	}
}
