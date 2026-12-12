using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Telerik.Charting.Styles;
using Telerik.Charting.Styles.Skins;

namespace Telerik.Charting
{
	/// <summary>
	/// Supporting class for Visual Studio design mode.
	/// Used for skins collection changes
	/// </summary>
	// Token: 0x0200174F RID: 5967
	internal class ChartSkinEditor : UITypeEditor, IDisposable
	{
		/// <summary>
		/// Create a instance of ChartSkinEditor class
		/// </summary>
		// Token: 0x0600E8D2 RID: 59602 RVA: 0x003447F0 File Offset: 0x003429F0
		public ChartSkinEditor()
		{
			this.columnsListing = new ListBox();
			ChartSkinsCollection chartSkinsCollection = new ChartSkinsCollection();
			foreach (string text in chartSkinsCollection.GetNames())
			{
				this.columnsListing.Items.Add(text);
			}
			this.columnsListing.Size = this.columnsListing.PreferredSize;
			this.columnsListing.Height = this.columnsListing.PreferredHeight * 2 / 3;
			this.columnsListing.SelectedIndexChanged += this.columnsListing_SelectedIndexChanged;
		}

		/// <summary>
		/// Used for resize ability
		/// </summary>
		// Token: 0x170046C2 RID: 18114
		// (get) Token: 0x0600E8D3 RID: 59603 RVA: 0x003448AC File Offset: 0x00342AAC
		public override bool IsDropDownResizable
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Return edit style for ListBox
		/// </summary>
		/// <param name="context">Object which provide contextual information about a component</param>
		/// <returns>Edit style</returns>
		// Token: 0x0600E8D4 RID: 59604 RVA: 0x003448AF File Offset: 0x00342AAF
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
		// Token: 0x0600E8D5 RID: 59605 RVA: 0x003448B4 File Offset: 0x00342AB4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			object obj = null;
			if (provider != null)
			{
				this.editorService = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
			}
			if (this.editorService != null)
			{
				this.editorService.DropDownControl(this.columnsListing);
				if (this.columnsListing.SelectedItem != null)
				{
					obj = this.columnsListing.SelectedItem.ToString();
				}
			}
			if (obj != null && obj != value)
			{
				value = obj;
				if (!ChartSkin.IsEmpty(obj.ToString()))
				{
					IComponent component = ChartSkinEditor.GetComponent(provider);
					component.GetType().GetMethod("ClearSkin", BindingFlags.Instance | BindingFlags.Public).Invoke(component, null);
				}
			}
			return value;
		}

		/// <summary>
		/// Added to automatically close dropdown after user selection
		/// </summary>
		/// <param name="sender">Object which generate a event</param>
		/// <param name="e">Event arguments</param>
		// Token: 0x0600E8D6 RID: 59606 RVA: 0x00344953 File Offset: 0x00342B53
		public void columnsListing_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.editorService != null)
			{
				this.editorService.CloseDropDown();
			}
		}

		/// <summary>
		/// Return a component for changes
		/// </summary>
		/// <param name="serviceProvider">Object which defines a mechanism for retrieving a service object.</param>
		/// <returns>Object which provides functionality required by all components</returns>
		// Token: 0x0600E8D7 RID: 59607 RVA: 0x00344968 File Offset: 0x00342B68
		internal static IComponent GetComponent(IServiceProvider serviceProvider)
		{
			ISelectionService selectionService = (ISelectionService)serviceProvider.GetService(typeof(ISelectionService));
			return (IComponent)selectionService.PrimarySelection;
		}

		/// <summary>
		/// Dispose object
		/// </summary>
		// Token: 0x0600E8D8 RID: 59608 RVA: 0x00344996 File Offset: 0x00342B96
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Dispose object
		/// </summary>
		/// <param name="disposing">Should dispose</param>
		// Token: 0x0600E8D9 RID: 59609 RVA: 0x003449A5 File Offset: 0x00342BA5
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
		// Token: 0x040042F6 RID: 17142
		private IWindowsFormsEditorService editorService;

		/// <summary>
		/// ListBox for select value
		/// </summary>
		// Token: 0x040042F7 RID: 17143
		public ListBox columnsListing;
	}
}
