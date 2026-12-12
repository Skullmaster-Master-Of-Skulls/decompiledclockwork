using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Linq;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// A convention for discovering <see cref="T:System.ComponentModel.DataAnnotations.Schema.IndexAttribute" /> attributes on properties and generating
	/// <see cref="T:System.Data.Entity.Infrastructure.Annotations.IndexAnnotation" /> column annotations in the model.
	/// </summary>
	// Token: 0x020001C4 RID: 452
	public class IndexAttributeConvention : AttributeToColumnAnnotationConvention<IndexAttribute, IndexAnnotation>
	{
		/// <summary>
		/// Constructs a new instance of the convention.
		/// </summary>
		// Token: 0x06000F29 RID: 3881 RVA: 0x00040EC0 File Offset: 0x0003F0C0
		public IndexAttributeConvention()
			: base("Index", (PropertyInfo p, IList<IndexAttribute> a) => new IndexAnnotation(p, a.OrderBy<IndexAttribute, string>((IndexAttribute i) => i.ToString())))
		{
		}
	}
}
