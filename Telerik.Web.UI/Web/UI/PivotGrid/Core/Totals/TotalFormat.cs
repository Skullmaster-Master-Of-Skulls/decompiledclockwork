using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// A base class for all total formats. For internal use. Please refer to one of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.SingleTotalFormat" /> or <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.SiblingTotalsFormat" /> instead.
	/// </summary>
	// Token: 0x02000C5A RID: 3162
	[DataContract]
	public abstract class TotalFormat : SettingsNode
	{
		// Token: 0x06007766 RID: 30566 RVA: 0x001BAB67 File Offset: 0x001B8D67
		internal TotalFormat()
		{
		}

		/// <summary>
		/// Gets a string format suitable to form the produced <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s by this <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalFormat" />.
		/// </summary>
		/// <param name="dataType">The type of the data items.</param>
		/// <param name="stringFormat">A string format selected by other means. You may keep or discard it.</param>
		/// <returns>A string.</returns>
		// Token: 0x06007767 RID: 30567 RVA: 0x001BAB6F File Offset: 0x001B8D6F
		[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "string", Justification = "Design choice.")]
		public virtual string GetStringFormat(Type dataType, string stringFormat)
		{
			return stringFormat;
		}
	}
}
