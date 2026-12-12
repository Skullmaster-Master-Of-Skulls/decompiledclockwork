using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.Entity.ModelConfiguration.Utilities;
using System.Data.Entity.Utilities;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Base class for conventions that process CLR attributes found on properties of types in the model.
	/// </summary>
	/// <remarks>
	/// Note that the derived convention will be applied for any non-static property on the mapped type that has
	/// the specified attribute, even if it wasn't included in the model.
	/// </remarks>
	/// <typeparam name="TAttribute"> The type of the attribute to look for. </typeparam>
	// Token: 0x020001C6 RID: 454
	public abstract class PropertyAttributeConfigurationConvention<TAttribute> : Convention where TAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.ModelConfiguration.Conventions.PropertyAttributeConfigurationConvention`1" /> class.
		/// </summary>
		// Token: 0x06000F30 RID: 3888 RVA: 0x00041040 File Offset: 0x0003F240
		protected PropertyAttributeConfigurationConvention()
		{
			base.Types().Configure(delegate(ConventionTypeConfiguration ec)
			{
				foreach (PropertyInfo propertyInfo in ec.ClrType.GetInstanceProperties())
				{
					IList<Attribute> list = (IList<Attribute>)this._attributeProvider.GetAttributes(propertyInfo);
					for (int i = 0; i < list.Count; i++)
					{
						TAttribute tattribute = list[i] as TAttribute;
						if (tattribute != null)
						{
							this.Apply(propertyInfo, ec, tattribute);
						}
					}
				}
			});
		}

		/// <summary>
		/// Applies this convention to a property that has an attribute of type TAttribute applied.
		/// </summary>
		/// <param name="memberInfo">The member info for the property that has the attribute.</param>
		/// <param name="configuration">The configuration for the class that contains the property.</param>
		/// <param name="attribute">The attribute.</param>
		// Token: 0x06000F31 RID: 3889
		public abstract void Apply(PropertyInfo memberInfo, ConventionTypeConfiguration configuration, TAttribute attribute);

		// Token: 0x0400041D RID: 1053
		private readonly AttributeProvider _attributeProvider = DbConfiguration.DependencyResolver.GetService<AttributeProvider>();
	}
}
