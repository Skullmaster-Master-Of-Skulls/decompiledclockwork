using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Aggregates
{
	/// <summary>
	/// Provides a way to choose a string format for a <see cref="T:Telerik.Web.UI.PivotGrid.Core.PropertyAggregateDescriptionBase" />.
	/// </summary>
	// Token: 0x02000C59 RID: 3161
	[DataContract]
	public abstract class StringFormatSelector : SettingsNode
	{
		/// <summary>
		/// Select a StringFormat suitable to format the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s provided for the <paramref name="aggregateDescription" /> and <paramref name="dataType" />.
		/// </summary>
		/// <param name="dataType">The type of the data items.</param>
		/// <param name="aggregateDescription">The <see cref="T:Telerik.Web.UI.PivotGrid.Core.PropertyAggregateDescriptionBase" /> for which <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s a StringFormat is selected.</param>
		/// <returns>A string format.</returns>
		// Token: 0x06007763 RID: 30563 RVA: 0x001BAB59 File Offset: 0x001B8D59
		[Obsolete("Obsoleted since 2013 Q2 SP1. Please use SelectStringFormat method.", false)]
		public virtual string SelectStringFormat(Type dataType, PropertyAggregateDescriptionBase aggregateDescription)
		{
			return null;
		}

		/// <summary>
		/// Select a StringFormat suitable to format the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s.
		/// </summary>
		/// <returns>A string format.</returns>
		// Token: 0x06007764 RID: 30564 RVA: 0x001BAB5C File Offset: 0x001B8D5C
		protected internal virtual string SelectStringFormat()
		{
			return null;
		}
	}
}
