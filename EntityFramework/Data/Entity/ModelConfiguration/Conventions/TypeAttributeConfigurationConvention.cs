using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.Entity.ModelConfiguration.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Base class for conventions that process CLR attributes found in the model.
	/// </summary>
	/// <typeparam name="TAttribute"> The type of the attribute to look for. </typeparam>
	// Token: 0x020001C7 RID: 455
	[SuppressMessage("Microsoft.Design", "CA1005:AvoidExcessiveParametersOnGenericTypes")]
	public abstract class TypeAttributeConfigurationConvention<TAttribute> : Convention where TAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.ModelConfiguration.Conventions.TypeAttributeConfigurationConvention`1" /> class.
		/// </summary>
		// Token: 0x06000F33 RID: 3891 RVA: 0x000410E4 File Offset: 0x0003F2E4
		protected TypeAttributeConfigurationConvention()
		{
			base.Types().Having<IEnumerable<TAttribute>>((Type t) => this._attributeProvider.GetAttributes(t).OfType<TAttribute>()).Configure(delegate(ConventionTypeConfiguration configuration, IEnumerable<TAttribute> attributes)
			{
				foreach (TAttribute tattribute in attributes)
				{
					this.Apply(configuration, tattribute);
				}
			});
		}

		/// <summary>
		/// Applies this convention to a class that has an attribute of type TAttribute applied.
		/// </summary>
		/// <param name="configuration">The configuration for the class that contains the property.</param>
		/// <param name="attribute">The attribute.</param>
		// Token: 0x06000F34 RID: 3892
		public abstract void Apply(ConventionTypeConfiguration configuration, TAttribute attribute);

		// Token: 0x0400041E RID: 1054
		private readonly AttributeProvider _attributeProvider = DbConfiguration.DependencyResolver.GetService<AttributeProvider>();
	}
}
