using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides an editing user interface (UI) for the column collection of a <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
	// Token: 0x020000AA RID: 170
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DataGridColumnCollectionEditor : UITypeEditor
	{
		/// <summary>Edits the specified value using the specified context descriptor and service provider.</summary>
		/// <param name="context">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object indicating the context of the object being edited.</param>
		/// <param name="provider">The <see cref="T:System.IServiceProvider" /> object containing a reference to the associated designer.</param>
		/// <param name="value">The object to edit.</param>
		/// <returns>The final value of the object after it has been edited.</returns>
		// Token: 0x0600052B RID: 1323 RVA: 0x00018F9C File Offset: 0x0001719C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			DataGrid dataGrid = (DataGrid)context.Instance;
			BaseDataListDesigner baseDataListDesigner = (BaseDataListDesigner)designerHost.GetDesigner(dataGrid);
			baseDataListDesigner.InvokePropertyBuilder(DataGridComponentEditor.IDX_COLUMNS);
			return value;
		}

		/// <summary>Gets the editing style associated with this editor, using the specified <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object.</summary>
		/// <param name="context">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that indicates the context of the object being edited.</param>
		/// <returns>The <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> value representing the editing style of this editor. The default is <see langword="Modal" />.</returns>
		// Token: 0x0600052C RID: 1324 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
