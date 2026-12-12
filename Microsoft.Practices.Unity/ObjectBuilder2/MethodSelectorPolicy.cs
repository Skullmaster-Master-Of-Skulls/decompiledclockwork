using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// An implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IMethodSelectorPolicy" /> that selects
	/// methods by looking for the given <typeparamref name="TMarkerAttribute" />
	/// attribute on those methods.
	/// </summary>
	/// <typeparam name="TMarkerAttribute">Type of attribute used to mark methods
	/// to inject.</typeparam>
	// Token: 0x02000065 RID: 101
	public class MethodSelectorPolicy<TMarkerAttribute> : MethodSelectorPolicyBase<TMarkerAttribute> where TMarkerAttribute : Attribute
	{
		/// <summary>
		/// Create a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance for the given
		/// <see cref="T:System.Reflection.ParameterInfo" />.
		/// </summary>
		/// <param name="parameter">Parameter to create the resolver for.</param>
		/// <returns>The resolver object.</returns>
		// Token: 0x060001B3 RID: 435 RVA: 0x0000662B File Offset: 0x0000482B
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		protected override IDependencyResolverPolicy CreateResolver(ParameterInfo parameter)
		{
			Guard.ArgumentNotNull(parameter, "parameter");
			return new FixedTypeResolverPolicy(parameter.ParameterType);
		}
	}
}
