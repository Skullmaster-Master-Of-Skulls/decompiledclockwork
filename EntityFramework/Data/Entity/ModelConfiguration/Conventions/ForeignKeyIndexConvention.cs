using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.Migrations.Model;
using System.Data.Entity.ModelConfiguration.Edm;
using System.Data.Entity.Utilities;
using System.Linq;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	///     Convention to introduce indexes for foreign keys.
	/// </summary>
	// Token: 0x020001D1 RID: 465
	public class ForeignKeyIndexConvention : IStoreModelConvention<AssociationType>, IConvention
	{
		/// <inheritdoc />
		// Token: 0x06000F64 RID: 3940 RVA: 0x00041520 File Offset: 0x0003F720
		public virtual void Apply(AssociationType item, DbModel model)
		{
			Check.NotNull<AssociationType>(item, "item");
			if (item.Constraint == null)
			{
				return;
			}
			IEnumerable<ConsolidatedIndex> enumerable = ConsolidatedIndex.BuildIndexes(item.Name, item.Constraint.ToProperties.Select<EdmProperty, Tuple<string, EdmProperty>>((EdmProperty p) => Tuple.Create<string, EdmProperty>(p.Name, p)));
			IEnumerable<string> dependentColumnNames = item.Constraint.ToProperties.Select<EdmProperty, string>((EdmProperty p) => p.Name);
			if (!enumerable.Any<ConsolidatedIndex>((ConsolidatedIndex c) => c.Columns.SequenceEqual<string>(dependentColumnNames)))
			{
				string text = IndexOperation.BuildDefaultName(dependentColumnNames);
				int num = 0;
				foreach (EdmProperty edmProperty in item.Constraint.ToProperties)
				{
					IndexAnnotation indexAnnotation = new IndexAnnotation(new IndexAttribute(text, num++));
					object annotation = edmProperty.Annotations.GetAnnotation("http://schemas.microsoft.com/ado/2013/11/edm/customannotation:Index");
					if (annotation != null)
					{
						indexAnnotation = (IndexAnnotation)((IndexAnnotation)annotation).MergeWith(indexAnnotation);
					}
					edmProperty.AddAnnotation("http://schemas.microsoft.com/ado/2013/11/edm/customannotation:Index", indexAnnotation);
				}
			}
		}
	}
}
