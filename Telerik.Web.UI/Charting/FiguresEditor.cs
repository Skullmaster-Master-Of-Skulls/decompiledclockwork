using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Telerik.Charting.Styles;

namespace Telerik.Charting
{
	/// <summary>
	/// Supporting class for Visual Studio design mode.
	/// Used for figure change
	/// </summary>
	// Token: 0x02001754 RID: 5972
	internal class FiguresEditor : UITypeEditor, IDisposable
	{
		/// <summary>
		/// Create new instance of FiguresEditor class
		/// </summary>
		// Token: 0x0600E8E6 RID: 59622 RVA: 0x00344C8B File Offset: 0x00342E8B
		public FiguresEditor()
		{
			this.columnsListing = new ListBox();
			this.columnsListing.SelectedIndexChanged += this.columnsListing_SelectedIndexChanged;
		}

		/// <summary>
		/// Return edit style for ListBox
		/// </summary>
		/// <param name="context">Object which provide contextual information about a component</param>
		/// <returns>Edit style</returns>
		// Token: 0x0600E8E7 RID: 59623 RVA: 0x00344CC0 File Offset: 0x00342EC0
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		/// <summary>
		/// Call when value change
		/// </summary>
		/// <param name="context">Object which provide contextual information about a component</param>
		/// <param name="provider">Object which define a mechanism for retrieving a service object</param>
		/// <param name="value">Value</param>
		/// <returns>New value</returns>
		// Token: 0x0600E8E8 RID: 59624 RVA: 0x00344CC4 File Offset: 0x00342EC4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			this.style = (Style)context.Instance;
			this.oldValue = value.ToString();
			if (provider != null)
			{
				this.editorService = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
			}
			if (this.editorService != null)
			{
				this.columnsListing.Items.Clear();
				if ((this.style is StyleLabelTitle) | (this.style is StyleMarker) | (this.style is StyleLabel) | (this.style is StyleSeries) | (this.style is StyleSeriesItem) | (this.style is StyleMarkerSeriesPoint))
				{
					foreach (string text in this.style.Chart.Figures.Figures)
					{
						this.columnsListing.Items.Add(text);
					}
					foreach (CustomFigure customFigure in this.style.Chart.CustomFigures)
					{
						if (!this.columnsListing.Items.Contains(customFigure.Name))
						{
							this.columnsListing.Items.Add(customFigure.Name);
						}
					}
				}
				this.columnsListing.Size = this.columnsListing.PreferredSize;
				this.columnsListing.Height = this.columnsListing.PreferredHeight;
				this.editorService.DropDownControl(this.columnsListing);
				if (this.columnsListing.SelectedItem != null)
				{
					value = this.columnsListing.SelectedItem;
				}
			}
			return value;
		}

		/// <summary>
		/// Added to automatically close dropdown after user selection
		/// </summary>
		/// <param name="sender">Object which generate a event</param>
		/// <param name="e">Event arguments</param>
		// Token: 0x0600E8E9 RID: 59625 RVA: 0x00344EAC File Offset: 0x003430AC
		public void columnsListing_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.editorService != null)
			{
				this.editorService.CloseDropDown();
			}
		}

		/// <summary>
		/// Dispose object
		/// </summary>
		// Token: 0x0600E8EA RID: 59626 RVA: 0x00344EC1 File Offset: 0x003430C1
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Dispose object
		/// </summary>
		/// <param name="disposing">Should dispose</param>
		// Token: 0x0600E8EB RID: 59627 RVA: 0x00344ED0 File Offset: 0x003430D0
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.columnsListing.Dispose();
			}
		}

		/// <summary>
		/// Object which Provides an interface for a System.Drawing.Design.UITypeEditor to display
		/// Windows Forms or to display a control in a drop-down area from a property
		/// grid control in design mode.
		/// </summary>
		// Token: 0x040042FC RID: 17148
		private IWindowsFormsEditorService editorService;

		/// <summary>
		/// ListBox for select value
		/// </summary>
		// Token: 0x040042FD RID: 17149
		public ListBox columnsListing;

		/// <summary>
		/// Previous value
		/// </summary>
		// Token: 0x040042FE RID: 17150
		public string oldValue = string.Empty;

		/// <summary>
		/// Style object
		/// </summary>
		// Token: 0x040042FF RID: 17151
		private Style style;
	}
}
