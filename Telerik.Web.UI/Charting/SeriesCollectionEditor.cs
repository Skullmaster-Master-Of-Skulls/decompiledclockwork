using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Charting
{
	/// <summary>
	/// Supporting class for Visual Studio design mode.
	/// Used for series collection content manipulations
	/// </summary>
	// Token: 0x0200174D RID: 5965
	internal class SeriesCollectionEditor : CollectionEditor
	{
		/// <summary>
		/// Create a instance of SeriesCollectionEditor class
		/// </summary>
		// Token: 0x0600E8CC RID: 59596 RVA: 0x003445FC File Offset: 0x003427FC
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public SeriesCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>
		/// Called to edit a value in collection editor
		/// </summary>
		/// <param name="context">Object which provide contextual information about a component</param>
		/// <param name="isp">Object which define a mechanism for retrieving a service object</param>
		/// <param name="value">Value</param>
		/// <returns>New value</returns>
		// Token: 0x0600E8CD RID: 59597 RVA: 0x00344608 File Offset: 0x00342808
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider isp, object value)
		{
			this.chartComponent = (IChartComponent)context.Instance;
			return base.EditValue(context, isp, value);
		}

		/// <summary>
		/// Creates a new instance of a column for custom collection
		/// </summary>
		/// <param name="itemType">Type descriptor</param>
		/// <returns>New instance</returns>
		// Token: 0x0600E8CE RID: 59598 RVA: 0x00344634 File Offset: 0x00342834
		protected override object CreateInstance(Type itemType)
		{
			int num = 1;
			bool flag;
			do
			{
				flag = true;
				foreach (ChartSeries chartSeries in this.chartComponent.Chart.Series)
				{
					if (string.Equals(chartSeries.Name, "Series " + num))
					{
						flag = false;
						num++;
						break;
					}
				}
			}
			while (!flag);
			return new ChartSeries("Series " + num, this.chartComponent.Chart.DefaultType, this.chartComponent.Chart.Series);
		}

		/// <summary>
		/// Chart as component object
		/// </summary>
		// Token: 0x040042F4 RID: 17140
		private IChartComponent chartComponent;
	}
}
