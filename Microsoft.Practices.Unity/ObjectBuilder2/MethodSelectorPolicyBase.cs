using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Base class that provides an implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IMethodSelectorPolicy" />
	/// which lets you override how the parameter resolvers are created.
	/// </summary>
	/// <typeparam name="TMarkerAttribute">Attribute that marks methods that should
	/// be called.</typeparam>
	// Token: 0x02000064 RID: 100
	public abstract class MethodSelectorPolicyBase<TMarkerAttribute> : IMethodSelectorPolicy, IBuilderPolicy where TMarkerAttribute : Attribute
	{
		/// <summary>
		/// Return the sequence of methods to call while building the target object.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="resolverPolicyDestination">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IPolicyList" /> to add any
		/// generated resolver objects into.</param>
		/// <returns>Sequence of methods to call.</returns>
		// Token: 0x060001AE RID: 430 RVA: 0x000065C4 File Offset: 0x000047C4
		public virtual IEnumerable<SelectedMethod> SelectMethods(IBuilderContext context, IPolicyList resolverPolicyDestination)
		{
			Type t = context.BuildKey.Type;
			IEnumerable<MethodInfo> candidateMethods = from m in t.GetMethodsHierarchical()
				where !m.IsStatic && m.IsPublic
				select m;
			foreach (MethodInfo method in candidateMethods)
			{
				if (method.IsDefined(typeof(TMarkerAttribute), false))
				{
					yield return this.CreateSelectedMethod(method);
				}
			}
			yield break;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000065E8 File Offset: 0x000047E8
		private SelectedMethod CreateSelectedMethod(MethodInfo method)
		{
			SelectedMethod selectedMethod = new SelectedMethod(method);
			foreach (ParameterInfo parameterInfo in method.GetParameters())
			{
				selectedMethod.AddParameterResolver(this.CreateResolver(parameterInfo));
			}
			return selectedMethod;
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance for the given
		/// <see cref="T:System.Reflection.ParameterInfo" />.
		/// </summary>
		/// <param name="parameter">Parameter to create the resolver for.</param>
		/// <returns>The resolver object.</returns>
		// Token: 0x060001B0 RID: 432
		protected abstract IDependencyResolverPolicy CreateResolver(ParameterInfo parameter);
	}
}
