using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Objects of this type are returned from
	/// <see cref="M:Microsoft.Practices.ObjectBuilder2.IPropertySelectorPolicy.SelectProperties(Microsoft.Practices.ObjectBuilder2.IBuilderContext,Microsoft.Practices.ObjectBuilder2.IPolicyList)" />.
	/// This class combines the <see cref="T:System.Reflection.PropertyInfo" /> about
	/// the property with the string key used to look up the resolver
	/// for this property's value.
	/// </summary>
	// Token: 0x0200006A RID: 106
	public class SelectedProperty
	{
		/// <summary>
		/// Create an instance of <see cref="T:Microsoft.Practices.ObjectBuilder2.SelectedProperty" />
		/// with the given <see cref="T:System.Reflection.PropertyInfo" /> and key.
		/// </summary>
		/// <param name="property">The property.</param>
		/// <param name="resolver"></param>
		// Token: 0x060001BF RID: 447 RVA: 0x0000690C File Offset: 0x00004B0C
		public SelectedProperty(PropertyInfo property, IDependencyResolverPolicy resolver)
		{
			this.property = property;
			this.resolver = resolver;
		}

		/// <summary>
		/// PropertyInfo for this property.
		/// </summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00006922 File Offset: 0x00004B22
		public PropertyInfo Property
		{
			get
			{
				return this.property;
			}
		}

		/// <summary>
		/// IDependencyResolverPolicy for this property
		/// </summary>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000692A File Offset: 0x00004B2A
		public IDependencyResolverPolicy Resolver
		{
			get
			{
				return this.resolver;
			}
		}

		// Token: 0x04000067 RID: 103
		private readonly PropertyInfo property;

		// Token: 0x04000068 RID: 104
		private readonly IDependencyResolverPolicy resolver;
	}
}
