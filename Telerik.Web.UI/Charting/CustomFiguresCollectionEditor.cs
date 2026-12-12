using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Forms;
using Telerik.Charting.Styles;

namespace Telerik.Charting
{
	/// <summary>
	/// Supporting class for Visual Studio design mode.
	/// Used for custom figures collection changes
	/// </summary>
	// Token: 0x02001755 RID: 5973
	internal class CustomFiguresCollectionEditor : CollectionEditor
	{
		/// <summary>
		/// Create new instance of FiguresEditor class
		/// </summary>
		/// <param name="type">Type</param>
		// Token: 0x0600E8EC RID: 59628 RVA: 0x00344EE0 File Offset: 0x003430E0
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public CustomFiguresCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>
		/// Call when value change
		/// </summary>
		/// <param name="context">Object which provide contextual information about a component</param>
		/// <param name="isp">Object which define a mechanism for retrieving a service object</param>
		/// <param name="value">Value</param>
		/// <returns>New value</returns>
		// Token: 0x0600E8ED RID: 59629 RVA: 0x00344EEC File Offset: 0x003430EC
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider isp, object value)
		{
			this.chartComponent = (IChartComponent)context.Instance;
			this.customFiguresCollection = new CustomFiguresCollection();
			CustomFiguresCollection customFiguresCollection = value as CustomFiguresCollection;
			if (customFiguresCollection != null)
			{
				foreach (CustomFigure customFigure in customFiguresCollection)
				{
					this.customFiguresCollection.Add(customFigure);
				}
			}
			this.cancel = false;
			object obj = base.EditValue(context, isp, value);
			if (!this.cancel)
			{
				return obj;
			}
			return this.UndoChanges();
		}

		/// <summary>
		/// Return collection to previous state
		/// </summary>
		/// <returns>Custom figures collection </returns>
		// Token: 0x0600E8EE RID: 59630 RVA: 0x00344F80 File Offset: 0x00343180
		private CustomFiguresCollection UndoChanges()
		{
			this.chartComponent.Chart.Figures.Figures.Clear();
			this.chartComponent.Chart.Figures.Figures.AddRange(DefaultFigures.FiguresList);
			this.chartComponent.Chart.CustomFigures.Clear();
			foreach (CustomFigure customFigure in this.customFiguresCollection)
			{
				this.chartComponent.Chart.Figures.Add(customFigure.Name);
				this.chartComponent.Chart.CustomFigures.Add(customFigure);
			}
			return this.chartComponent.Chart.CustomFigures;
		}

		/// <summary>
		/// Drop changes
		/// </summary>
		// Token: 0x0600E8EF RID: 59631 RVA: 0x00345058 File Offset: 0x00343258
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		protected override void CancelChanges()
		{
			base.CancelChanges();
			this.cancel = true;
		}

		/// <summary>
		/// Creates a new instance of a column for custom collection
		/// </summary>
		/// <param name="itemType">Type</param>
		/// <returns>New instance</returns>
		// Token: 0x0600E8F0 RID: 59632 RVA: 0x00345068 File Offset: 0x00343268
		protected override object CreateInstance(Type itemType)
		{
			CustomShapeEditorForm customShapeEditorForm = new CustomShapeEditorForm();
			CustomFigure customFigure = new CustomFigure();
			if (customShapeEditorForm.ShowDialog() == DialogResult.OK)
			{
				CustomShape customShape = new CustomShape();
				customShape.Points.AddRange(customShapeEditorForm.EditorControl.Points);
				customShape.Dimension = customShapeEditorForm.EditorControl.Dimension;
				int num = 1;
				bool flag;
				do
				{
					flag = true;
					foreach (CustomFigure customFigure2 in this.chartComponent.Chart.CustomFigures)
					{
						if (object.Equals(customFigure2.Name, "Figure" + num))
						{
							flag = false;
							num++;
							break;
						}
					}
				}
				while (!flag);
				customFigure.Name = "Figure" + num;
				customFigure.Description = customShape.SerializeProperties();
				this.chartComponent.Chart.CustomFigures.Add(customFigure);
				return customFigure;
			}
			customFigure.Name = "";
			customFigure.Description = "";
			return customFigure;
		}

		/// <summary>
		/// Chart component object
		/// </summary>
		// Token: 0x04004300 RID: 17152
		private IChartComponent chartComponent;

		/// <summary>
		/// Collection of custom figures
		/// </summary>
		// Token: 0x04004301 RID: 17153
		private CustomFiguresCollection customFiguresCollection;

		/// <summary>
		/// True after cancel button click
		/// </summary>
		// Token: 0x04004302 RID: 17154
		private bool cancel;
	}
}
