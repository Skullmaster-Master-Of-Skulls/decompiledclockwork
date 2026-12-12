using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Convention to process instances of <see cref="T:System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedAttribute" /> found on properties in the model.
	/// </summary>
	// Token: 0x020007E3 RID: 2019
	public class DatabaseGeneratedAttributeConvention : PrimitivePropertyAttributeConfigurationConvention<DatabaseGeneratedAttribute>
	{
		/// <inheritdoc />
		// Token: 0x06005C09 RID: 23561 RVA: 0x0018BF38 File Offset: 0x0018A138
		public override void Apply(ConventionPrimitivePropertyConfiguration configuration, DatabaseGeneratedAttribute attribute)
		{
			Check.NotNull<ConventionPrimitivePropertyConfiguration>(configuration, "configuration");
			Check.NotNull<DatabaseGeneratedAttribute>(attribute, "attribute");
			configuration.HasDatabaseGeneratedOption(attribute.DatabaseGeneratedOption);
		}
	}
}
