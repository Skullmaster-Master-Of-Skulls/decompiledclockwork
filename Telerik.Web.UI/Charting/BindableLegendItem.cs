using System;
using System.ComponentModel;
using System.Web.UI;
using Telerik.Charting.Styles;

namespace Telerik.Charting
{
	/// <summary>
	/// Class for bindable legend items
	/// </summary>
	// Token: 0x02001700 RID: 5888
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[DefaultProperty("TextBlock")]
	public class BindableLegendItem : LabelItem
	{
		/// <summary>
		/// Source object item bound to
		/// </summary>
		// Token: 0x170045CC RID: 17868
		// (get) Token: 0x0600E4DF RID: 58591 RVA: 0x0032D505 File Offset: 0x0032B705
		// (set) Token: 0x0600E4E0 RID: 58592 RVA: 0x0032D50D File Offset: 0x0032B70D
		[Browsable(false)]
		public object BindableLegendItemSource
		{
			get
			{
				return this.bindableLegendItemSource;
			}
			set
			{
				this.bindableLegendItemSource = value;
			}
		}

		/// <summary>
		/// Create new instance of BindableLegendItem class.
		/// </summary>
		/// <param name="appearance">Style of label</param>
		/// <param name="parent">Parent element</param>
		// Token: 0x0600E4E1 RID: 58593 RVA: 0x0032D516 File Offset: 0x0032B716
		internal BindableLegendItem(StyleLabel appearance, object parent)
			: base(appearance, parent)
		{
		}

		/// <summary>
		/// Object to which items are bindable
		/// </summary>
		// Token: 0x040041FB RID: 16891
		private object bindableLegendItemSource;
	}
}
