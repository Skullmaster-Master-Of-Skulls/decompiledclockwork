using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Series points fill style
	/// </summary>
	// Token: 0x0200178C RID: 6028
	[PersistChildren(false)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true)]
	public class FillStyleSeriesPoint : FillStyle
	{
		/// <summary>
		/// Create new instance of FillStyleSeriesPoint class.
		/// </summary>
		/// <param name="containerObject">Container element</param>
		// Token: 0x0600EB22 RID: 60194 RVA: 0x003590C7 File Offset: 0x003572C7
		public FillStyleSeriesPoint(object containerObject)
			: this()
		{
			this.fillStyleContainerObject = containerObject;
		}

		/// <summary>
		/// Create new instance of FillStyleSeriesPoint class.
		/// </summary>
		// Token: 0x0600EB23 RID: 60195 RVA: 0x003590D6 File Offset: 0x003572D6
		public FillStyleSeriesPoint()
		{
		}

		/// <summary>
		/// Reset to default values
		/// </summary>
		// Token: 0x0600EB24 RID: 60196 RVA: 0x003590DE File Offset: 0x003572DE
		internal override void Reset()
		{
			base.Reset();
		}
	}
}
