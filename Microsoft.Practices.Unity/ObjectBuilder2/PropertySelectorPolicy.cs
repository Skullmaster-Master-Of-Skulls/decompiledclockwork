using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// An implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IPropertySelectorPolicy" /> that looks
	/// for properties marked with the <typeparamref name="TResolutionAttribute" />
	/// attribute that are also settable and not indexers.
	/// </summary>
	/// <typeparam name="TResolutionAttribute"></typeparam>
	// Token: 0x02000069 RID: 105
	public class PropertySelectorPolicy<TResolutionAttribute> : PropertySelectorBase<TResolutionAttribute> where TResolutionAttribute : Attribute
	{
		/// <summary>
		/// Create a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> for the given
		/// property.
		/// </summary>
		/// <param name="property">Property to create resolver for.</param>
		/// <returns>The resolver object.</returns>
		// Token: 0x060001BD RID: 445 RVA: 0x000068EC File Offset: 0x00004AEC
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		protected override IDependencyResolverPolicy CreateResolver(PropertyInfo property)
		{
			Guard.ArgumentNotNull(property, "property");
			return new FixedTypeResolverPolicy(property.PropertyType);
		}
	}
}
