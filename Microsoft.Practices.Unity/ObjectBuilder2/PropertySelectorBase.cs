using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Base class that provides an implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IPropertySelectorPolicy" />
	/// which lets you override how the parameter resolvers are created.
	/// </summary>
	// Token: 0x02000068 RID: 104
	public abstract class PropertySelectorBase<TResolutionAttribute> : IPropertySelectorPolicy, IBuilderPolicy where TResolutionAttribute : Attribute
	{
		/// <summary>
		/// Returns sequence of properties on the given type that
		/// should be set as part of building that object.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="resolverPolicyDestination">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IPolicyList" /> to add any
		/// generated resolver objects into.</param>
		/// <returns>Sequence of <see cref="T:System.Reflection.PropertyInfo" /> objects
		/// that contain the properties to set.</returns>
		// Token: 0x060001B8 RID: 440 RVA: 0x000068A4 File Offset: 0x00004AA4
		public virtual IEnumerable<SelectedProperty> SelectProperties(IBuilderContext context, IPolicyList resolverPolicyDestination)
		{
			Type t = context.BuildKey.Type;
			foreach (PropertyInfo prop in from p in t.GetPropertiesHierarchical()
				where p.CanWrite
				select p)
			{
				MethodInfo propertyMethod = prop.SetMethod ?? prop.GetMethod;
				if (!propertyMethod.IsStatic && prop.GetIndexParameters().Length == 0 && prop.IsDefined(typeof(TResolutionAttribute), false))
				{
					yield return this.CreateSelectedProperty(prop);
				}
			}
			yield break;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000068C8 File Offset: 0x00004AC8
		private SelectedProperty CreateSelectedProperty(PropertyInfo property)
		{
			IDependencyResolverPolicy dependencyResolverPolicy = this.CreateResolver(property);
			return new SelectedProperty(property, dependencyResolverPolicy);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> for the given
		/// property.
		/// </summary>
		/// <param name="property">Property to create resolver for.</param>
		/// <returns>The resolver object.</returns>
		// Token: 0x060001BA RID: 442
		[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "Identifier name 'property' makes sense. Avoid changing API names.")]
		protected abstract IDependencyResolverPolicy CreateResolver(PropertyInfo property);
	}
}
