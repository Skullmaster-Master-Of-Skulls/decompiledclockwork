using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Linq;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Convention to detect primary key properties.
	/// Recognized naming patterns in order of precedence are:
	/// 1. 'Id'
	/// 2. [type name]Id
	/// Primary key detection is case insensitive.
	/// </summary>
	// Token: 0x020007FC RID: 2044
	public class IdKeyDiscoveryConvention : KeyDiscoveryConvention
	{
		/// <inheritdoc />
		// Token: 0x06005C64 RID: 23652 RVA: 0x0018EF34 File Offset: 0x0018D134
		protected override IEnumerable<EdmProperty> MatchKeyProperty(EntityType entityType, IEnumerable<EdmProperty> primitiveProperties)
		{
			Check.NotNull<EntityType>(entityType, "entityType");
			Check.NotNull<IEnumerable<EdmProperty>>(primitiveProperties, "primitiveProperties");
			IEnumerable<EdmProperty> enumerable = primitiveProperties.Where<EdmProperty>((EdmProperty p) => "Id".Equals(p.Name, StringComparison.OrdinalIgnoreCase));
			if (!enumerable.Any<EdmProperty>())
			{
				enumerable = primitiveProperties.Where<EdmProperty>((EdmProperty p) => (entityType.Name + "Id").Equals(p.Name, StringComparison.OrdinalIgnoreCase));
			}
			if (enumerable.Count<EdmProperty>() > 1)
			{
				throw Error.MultiplePropertiesMatchedAsKeys(enumerable.First<EdmProperty>().Name, entityType.Name);
			}
			return enumerable;
		}

		// Token: 0x040024A8 RID: 9384
		private const string Id = "Id";
	}
}
