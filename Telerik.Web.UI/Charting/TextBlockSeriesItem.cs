using System;
using System.ComponentModel;
using System.Web.UI;
using Telerik.Charting.Styles;

namespace Telerik.Charting
{
	/// <summary>
	/// Series label text container properties
	/// </summary>
	// Token: 0x02001712 RID: 5906
	[DefaultProperty("Text")]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[PersistChildren(false)]
	[ParseChildren(true)]
	public class TextBlockSeriesItem : TextBlock
	{
		/// <summary>
		/// Create new instance of TextBlockSeriesItem class.
		/// </summary>
		// Token: 0x0600E591 RID: 58769 RVA: 0x0032FE3C File Offset: 0x0032E03C
		public TextBlockSeriesItem()
			: this(null, null)
		{
		}

		/// <summary>
		/// Create new instance of TextBlockSeriesItem class.
		/// </summary>
		/// <param name="parent">Parent element</param>
		/// <param name="container">Container element</param>
		// Token: 0x0600E592 RID: 58770 RVA: 0x0032FE46 File Offset: 0x0032E046
		public TextBlockSeriesItem(SeriesItemLabel parent, IContainer container)
			: base(parent, container, new StyleSeriesItemTextBlock())
		{
		}
	}
}
