using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.Entity.ModelConfiguration.Mappers;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Linq;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Convention to process instances of <see cref="T:System.ComponentModel.DataAnnotations.Schema.InversePropertyAttribute" /> found on properties in the model.
	/// </summary>
	// Token: 0x020007E5 RID: 2021
	public class InversePropertyAttributeConvention : PropertyAttributeConfigurationConvention<InversePropertyAttribute>
	{
		/// <inheritdoc />
		// Token: 0x06005C0D RID: 23565 RVA: 0x0018C0B0 File Offset: 0x0018A2B0
		public override void Apply(PropertyInfo memberInfo, ConventionTypeConfiguration configuration, InversePropertyAttribute attribute)
		{
			Check.NotNull<PropertyInfo>(memberInfo, "memberInfo");
			Check.NotNull<ConventionTypeConfiguration>(configuration, "configuration");
			Check.NotNull<InversePropertyAttribute>(attribute, "attribute");
			if (!memberInfo.IsValidEdmNavigationProperty())
			{
				return;
			}
			Type targetType = memberInfo.PropertyType.GetTargetType();
			PropertyInfo inverseNavigationProperty = new PropertyFilter(DbModelBuilderVersion.Latest).GetProperties(targetType, false, null, null, false).SingleOrDefault<PropertyInfo>((PropertyInfo p) => string.Equals(p.Name, attribute.Property, StringComparison.OrdinalIgnoreCase));
			if (inverseNavigationProperty == null)
			{
				throw Error.InversePropertyAttributeConvention_PropertyNotFound(attribute.Property, targetType, memberInfo.Name, memberInfo.ReflectedType);
			}
			if (memberInfo == inverseNavigationProperty)
			{
				throw Error.InversePropertyAttributeConvention_SelfInverseDetected(memberInfo.Name, memberInfo.ReflectedType);
			}
			configuration.NavigationProperty(memberInfo).HasInverseNavigationProperty((PropertyInfo p) => inverseNavigationProperty);
		}
	}
}
