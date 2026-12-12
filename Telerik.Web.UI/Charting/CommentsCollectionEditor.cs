using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Charting
{
	/// <summary>
	/// Supporting class for Visual Studio design mode.
	/// Used for comments(additional labels) collection changes
	/// </summary>
	// Token: 0x02001751 RID: 5969
	internal class CommentsCollectionEditor : CollectionEditor
	{
		/// <summary>
		/// Create a instance of CustomPaletteCollectionEditor class
		/// </summary>
		/// <param name="type">Type descriptor</param>
		// Token: 0x0600E8DC RID: 59612 RVA: 0x003449C5 File Offset: 0x00342BC5
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public CommentsCollectionEditor(Type type)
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
		// Token: 0x0600E8DD RID: 59613 RVA: 0x003449D0 File Offset: 0x00342BD0
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider isp, object value)
		{
			this.chartComponent = (IChartComponent)context.Instance;
			return base.EditValue(context, isp, value);
		}

		/// <summary>
		/// Chart component object
		/// </summary>
		// Token: 0x040042F8 RID: 17144
		private IChartComponent chartComponent;
	}
}
