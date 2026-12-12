using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Mapping
{
	/// <summary>
	/// Specifies a mapping condition evaluated by checking whether the value 
	/// of the a property/column is null or not null.
	/// </summary>
	// Token: 0x02000011 RID: 17
	public class IsNullConditionMapping : ConditionPropertyMapping
	{
		/// <summary>
		/// Creates an IsNullConditionMapping instance.
		/// </summary>
		/// <param name="propertyOrColumn">An EdmProperty that specifies a property or column.</param>
		/// <param name="isNull">A boolean that indicates whether to perform a null or a not-null check.</param>
		// Token: 0x060000A8 RID: 168 RVA: 0x00004B7A File Offset: 0x00002D7A
		public IsNullConditionMapping(EdmProperty propertyOrColumn, bool isNull)
			: base(Check.NotNull<EdmProperty>(propertyOrColumn, "propertyOrColumn"), null, new bool?(isNull))
		{
		}

		/// <summary>
		/// Gets a bool that specifies whether the condition is evaluated by performing a null check
		/// or a not-null check.
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004B94 File Offset: 0x00002D94
		public new bool IsNull
		{
			get
			{
				return base.IsNull.Value;
			}
		}
	}
}
