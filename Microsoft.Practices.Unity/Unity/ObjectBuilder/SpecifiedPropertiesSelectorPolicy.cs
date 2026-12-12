using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	/// <summary>
	/// An implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IPropertySelectorPolicy" /> which returns
	/// the set of specific properties that the selector was configured with.
	/// </summary>
	// Token: 0x0200009B RID: 155
	public class SpecifiedPropertiesSelectorPolicy : IPropertySelectorPolicy, IBuilderPolicy
	{
		/// <summary>
		/// Add a property that will be par of the set returned when the 
		/// <see cref="M:Microsoft.Practices.Unity.ObjectBuilder.SpecifiedPropertiesSelectorPolicy.SelectProperties(Microsoft.Practices.ObjectBuilder2.IBuilderContext,Microsoft.Practices.ObjectBuilder2.IPolicyList)" /> is called.
		/// </summary>
		/// <param name="property">The property to set.</param>
		/// <param name="value"><see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> object describing
		/// how to create the value to inject.</param>
		// Token: 0x060002C0 RID: 704 RVA: 0x00008E0A File Offset: 0x0000700A
		public void AddPropertyAndValue(PropertyInfo property, InjectionParameterValue value)
		{
			this.propertiesAndValues.Add(Pair.Make<PropertyInfo, InjectionParameterValue>(property, value));
		}

		/// <summary>
		/// Returns sequence of properties on the given type that
		/// should be set as part of building that object.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="resolverPolicyDestination">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IPolicyList" /> to add any
		/// generated resolver objects into.</param>
		/// <returns>Sequence of <see cref="T:System.Reflection.PropertyInfo" /> objects
		/// that contain the properties to set.</returns>
		// Token: 0x060002C1 RID: 705 RVA: 0x00009064 File Offset: 0x00007264
		public IEnumerable<SelectedProperty> SelectProperties(IBuilderContext context, IPolicyList resolverPolicyDestination)
		{
			Type typeToBuild = context.BuildKey.Type;
			ReflectionHelper currentTypeReflector = new ReflectionHelper(context.BuildKey.Type);
			foreach (Pair<PropertyInfo, InjectionParameterValue> pair in this.propertiesAndValues)
			{
				PropertyInfo currentProperty = pair.First;
				if (new ReflectionHelper(pair.First.DeclaringType).IsOpenGeneric)
				{
					currentProperty = currentTypeReflector.Type.GetTypeInfo().GetDeclaredProperty(currentProperty.Name);
				}
				yield return new SelectedProperty(currentProperty, pair.Second.GetResolverPolicy(typeToBuild));
			}
			yield break;
		}

		// Token: 0x0400009C RID: 156
		private readonly List<Pair<PropertyInfo, InjectionParameterValue>> propertiesAndValues = new List<Pair<PropertyInfo, InjectionParameterValue>>();
	}
}
