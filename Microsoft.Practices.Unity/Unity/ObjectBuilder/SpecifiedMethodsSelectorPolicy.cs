using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.ObjectBuilder2.IMethodSelectorPolicy" /> implementation that calls the specific
	/// methods with the given parameters.
	/// </summary>
	// Token: 0x0200009A RID: 154
	public class SpecifiedMethodsSelectorPolicy : IMethodSelectorPolicy, IBuilderPolicy
	{
		/// <summary>
		/// Add the given method and parameter collection to the list of methods
		/// that will be returned when the selector's <see cref="M:Microsoft.Practices.ObjectBuilder2.IMethodSelectorPolicy.SelectMethods(Microsoft.Practices.ObjectBuilder2.IBuilderContext,Microsoft.Practices.ObjectBuilder2.IPolicyList)" />
		/// method is called.
		/// </summary>
		/// <param name="method">Method to call.</param>
		/// <param name="parameters">sequence of <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> objects
		/// that describe how to create the method parameter values.</param>
		// Token: 0x060002BD RID: 701 RVA: 0x00008B28 File Offset: 0x00006D28
		public void AddMethodAndParameters(MethodInfo method, IEnumerable<InjectionParameterValue> parameters)
		{
			this.methods.Add(Pair.Make<MethodInfo, IEnumerable<InjectionParameterValue>>(method, parameters));
		}

		/// <summary>
		/// Return the sequence of methods to call while building the target object.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="resolverPolicyDestination">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IPolicyList" /> to add any
		/// generated resolver objects into.</param>
		/// <returns>Sequence of methods to call.</returns>
		// Token: 0x060002BE RID: 702 RVA: 0x00008DCC File Offset: 0x00006FCC
		public IEnumerable<SelectedMethod> SelectMethods(IBuilderContext context, IPolicyList resolverPolicyDestination)
		{
			foreach (Pair<MethodInfo, IEnumerable<InjectionParameterValue>> method in this.methods)
			{
				Type typeToBuild = context.BuildKey.Type;
				ReflectionHelper typeReflector = new ReflectionHelper(method.First.DeclaringType);
				MethodReflectionHelper methodReflector = new MethodReflectionHelper(method.First);
				SelectedMethod selectedMethod;
				if (!methodReflector.MethodHasOpenGenericParameters && !typeReflector.IsOpenGeneric)
				{
					selectedMethod = new SelectedMethod(method.First);
				}
				else
				{
					Type[] closedParameterTypes = methodReflector.GetClosedParameterTypes(typeToBuild.GetTypeInfo().GenericTypeArguments);
					selectedMethod = new SelectedMethod(typeToBuild.GetMethodHierarchical(method.First.Name, closedParameterTypes));
				}
				SpecifiedMemberSelectorHelper.AddParameterResolvers(typeToBuild, resolverPolicyDestination, method.Second, selectedMethod);
				yield return selectedMethod;
			}
			yield break;
		}

		// Token: 0x0400009B RID: 155
		private readonly List<Pair<MethodInfo, IEnumerable<InjectionParameterValue>>> methods = new List<Pair<MethodInfo, IEnumerable<InjectionParameterValue>>>();
	}
}
