using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Used to group items, provide well known groups, sort and filter the groups for a <see cref="T:Telerik.Web.UI.PivotGrid.Core.LocalDataSourceProvider" /> based on the item's <see cref="P:Telerik.Web.UI.PivotGrid.Core.PropertyGroupDescriptionBase.PropertyName" /> value.
	/// </summary>
	// Token: 0x02000CCA RID: 3274
	[DataContract]
	public sealed class PropertyGroupDescription : PropertyGroupDescriptionBase
	{
		/// <inheritdoc />
		// Token: 0x06007A81 RID: 31361 RVA: 0x001C1D3F File Offset: 0x001BFF3F
		protected override Cloneable CreateInstanceCore()
		{
			return new PropertyGroupDescription();
		}

		/// <inheritdoc />
		// Token: 0x06007A82 RID: 31362 RVA: 0x001C1D46 File Offset: 0x001BFF46
		protected override void CloneOverride(Cloneable source)
		{
		}
	}
}
