using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.Entity.ModelConfiguration.Utilities;
using System.Linq;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Base class for conventions that process CLR attributes found on primitive properties in the model.
	/// </summary>
	/// <typeparam name="TAttribute"> The type of the attribute to look for. </typeparam>
	// Token: 0x020001C5 RID: 453
	public abstract class PrimitivePropertyAttributeConfigurationConvention<TAttribute> : Convention where TAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.ModelConfiguration.Conventions.PrimitivePropertyAttributeConfigurationConvention`1" /> class.
		/// </summary>
		// Token: 0x06000F2C RID: 3884 RVA: 0x00040F4C File Offset: 0x0003F14C
		protected PrimitivePropertyAttributeConfigurationConvention()
		{
			base.Properties().Having<IEnumerable<TAttribute>>((PropertyInfo pi) => this._attributeProvider.GetAttributes(pi).OfType<TAttribute>()).Configure(delegate(ConventionPrimitivePropertyConfiguration configuration, IEnumerable<TAttribute> attributes)
			{
				foreach (TAttribute tattribute in attributes)
				{
					this.Apply(configuration, tattribute);
				}
			});
		}

		/// <summary>
		/// Applies this convention to a property that has an attribute of type TAttribute applied.
		/// </summary>
		/// <param name="configuration">The configuration for the property that has the attribute.</param>
		/// <param name="attribute">The attribute.</param>
		// Token: 0x06000F2D RID: 3885
		public abstract void Apply(ConventionPrimitivePropertyConfiguration configuration, TAttribute attribute);

		// Token: 0x0400041C RID: 1052
		private readonly AttributeProvider _attributeProvider = DbConfiguration.DependencyResolver.GetService<AttributeProvider>();
	}
}
