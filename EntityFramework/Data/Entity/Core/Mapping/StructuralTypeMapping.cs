using System;
using System.Collections.ObjectModel;

namespace System.Data.Entity.Core.Mapping
{
	/// <summary>
	/// Specifies a structural type mapping.
	/// </summary>
	// Token: 0x020001DE RID: 478
	public abstract class StructuralTypeMapping : MappingItem
	{
		/// <summary>
		/// Gets a read-only collection of property mappings.
		/// </summary>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060010E1 RID: 4321
		public abstract ReadOnlyCollection<PropertyMapping> PropertyMappings { get; }

		/// <summary>
		/// Gets a read-only collection of property mapping conditions.
		/// </summary>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060010E2 RID: 4322
		public abstract ReadOnlyCollection<ConditionPropertyMapping> Conditions { get; }

		/// <summary>
		/// Adds a property mapping.
		/// </summary>
		/// <param name="propertyMapping">The property mapping to be added.</param>
		// Token: 0x060010E3 RID: 4323
		public abstract void AddPropertyMapping(PropertyMapping propertyMapping);

		/// <summary>
		/// Removes a property mapping.
		/// </summary>
		/// <param name="propertyMapping">The property mapping to be removed.</param>
		// Token: 0x060010E4 RID: 4324
		public abstract void RemovePropertyMapping(PropertyMapping propertyMapping);

		/// <summary>
		/// Adds a property mapping condition.
		/// </summary>
		/// <param name="condition">The property mapping condition to be added.</param>
		// Token: 0x060010E5 RID: 4325
		public abstract void AddCondition(ConditionPropertyMapping condition);

		/// <summary>
		/// Removes a property mapping condition.
		/// </summary>
		/// <param name="condition">The property mapping condition to be removed.</param>
		// Token: 0x060010E6 RID: 4326
		public abstract void RemoveCondition(ConditionPropertyMapping condition);
	}
}
