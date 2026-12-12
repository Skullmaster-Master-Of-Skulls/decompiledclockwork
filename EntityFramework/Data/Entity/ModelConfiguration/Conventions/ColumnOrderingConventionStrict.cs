using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.ModelConfiguration.Edm;
using System.Data.Entity.Resources;
using System.Linq;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Convention to apply column ordering specified via
	/// <see cref="T:System.ComponentModel.DataAnnotations.ColumnAttribute" />
	/// or the <see cref="T:System.Data.Entity.DbModelBuilder" /> API. This convention throws if a duplicate configured column order
	/// is detected.
	/// </summary>
	// Token: 0x02000728 RID: 1832
	public class ColumnOrderingConventionStrict : ColumnOrderingConvention
	{
		/// <summary>
		/// Validates the ordering configuration supplied for columns to ensure 
		/// that the same ordinal was not supplied for two columns.
		/// </summary>
		/// <param name="table">The name of the table that the columns belong to.</param>
		/// <param name="tableName">The definition of the table.</param>
		// Token: 0x06004B5D RID: 19293 RVA: 0x0016195C File Offset: 0x0015FB5C
		protected override void ValidateColumns(EntityType table, string tableName)
		{
			bool flag = (from c in table.Properties
				select c.GetOrder() into o
				where o != null
				group o by o).Any<IGrouping<int?, int?>>((IGrouping<int?, int?> g) => g.Count<int?>() > 1);
			if (flag)
			{
				throw Error.DuplicateConfiguredColumnOrder(tableName);
			}
		}
	}
}
