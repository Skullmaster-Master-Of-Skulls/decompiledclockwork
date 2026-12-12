using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	/// <summary>
	/// Helper class for implementing selector policies that need to
	/// set up dependency resolver policies.
	/// </summary>
	// Token: 0x02000099 RID: 153
	public static class SpecifiedMemberSelectorHelper
	{
		/// <summary>
		/// Add dependency resolvers to the parameter set.
		/// </summary>
		/// <param name="typeToBuild">Type that's currently being built (used to resolve open generics).</param>
		/// <param name="policies">PolicyList to add the resolvers to.</param>
		/// <param name="parameterValues">Objects supplying the dependency resolvers.</param>
		/// <param name="result">Result object to store the keys in.</param>
		// Token: 0x060002BC RID: 700 RVA: 0x00008AB4 File Offset: 0x00006CB4
		public static void AddParameterResolvers(Type typeToBuild, IPolicyList policies, IEnumerable<InjectionParameterValue> parameterValues, SelectedMemberWithParameters result)
		{
			Guard.ArgumentNotNull(policies, "policies");
			Guard.ArgumentNotNull(parameterValues, "parameterValues");
			Guard.ArgumentNotNull(result, "result");
			foreach (InjectionParameterValue injectionParameterValue in parameterValues)
			{
				IDependencyResolverPolicy resolverPolicy = injectionParameterValue.GetResolverPolicy(typeToBuild);
				result.AddParameterResolver(resolverPolicy);
			}
		}
	}
}
