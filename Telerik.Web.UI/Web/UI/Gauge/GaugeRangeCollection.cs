using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI.Gauge
{
	/// <summary>
	/// Collection of <see cref="T:Telerik.Web.UI.GaugeRange" /> objects used for specifying ranges in Linear and Radial Gauges.
	/// </summary>
	// Token: 0x02000B6A RID: 2922
	[ToolboxItem(false)]
	[ParseChildren(typeof(GaugeRange))]
	public class GaugeRangeCollection : StronglyTypedStateManagedCollection<GaugeRange>
	{
		/// <summary>
		/// Adds an item to the collection.
		/// </summary>
		/// <param name="item">The item to add.</param>
		// Token: 0x06006E3B RID: 28219 RVA: 0x00198EE2 File Offset: 0x001970E2
		public override void Add(GaugeRange item)
		{
			base.Add(item);
			this.SetDirtyObject(item);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06006E3C RID: 28220 RVA: 0x00198EF4 File Offset: 0x001970F4
		protected override void SetDirtyObject(object o)
		{
			GaugeRange gaugeRange = o as GaugeRange;
			if (gaugeRange != null)
			{
				gaugeRange.SetDirty();
			}
		}
	}
}
