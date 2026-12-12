using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing.Design;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides an editing user interface (UI) for a data control field.</summary>
	// Token: 0x020000B7 RID: 183
	public class DataControlFieldTypeEditor : UITypeEditor
	{
		/// <summary>Edits the specified value, using the specified <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> and <see cref="T:System.IServiceProvider" /> objects.</summary>
		/// <param name="context">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that indicates the context of the object being edited.</param>
		/// <param name="provider">The <see cref="T:System.IServiceProvider" /> containing a reference to the associated designer.</param>
		/// <param name="value">The object to edit.</param>
		/// <returns>The final value of the object after it has been edited.</returns>
		// Token: 0x060005E0 RID: 1504 RVA: 0x0001EF24 File Offset: 0x0001D124
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			DataBoundControl dataBoundControl = context.Instance as DataBoundControl;
			if (dataBoundControl != null)
			{
				IDesignerHost designerHost = (IDesignerHost)provider.GetService(typeof(IDesignerHost));
				DataBoundControlDesigner designer = (DataBoundControlDesigner)designerHost.GetDesigner(dataBoundControl);
				IComponentChangeService changeService = (IComponentChangeService)provider.GetService(typeof(IComponentChangeService));
				ControlDesigner.InvokeTransactedChange(dataBoundControl, delegate(object callbackContext)
				{
					DataControlFieldsEditor dataControlFieldsEditor = new DataControlFieldsEditor(designer);
					DialogResult dialogResult = UIServiceHelper.ShowDialog(provider, dataControlFieldsEditor);
					if (dialogResult == DialogResult.OK && changeService != null)
					{
						changeService.OnComponentChanged(dataBoundControl, null, null, null);
					}
					return dialogResult == DialogResult.OK;
				}, null, SR.GetString("GridView_EditFieldsTransaction"));
				return value;
			}
			return null;
		}

		/// <summary>Gets the editing style associated with this editor, using the specified <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object.</summary>
		/// <param name="context">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that indicates the context of the object being edited.</param>
		/// <returns>The <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> value representing the editing style of this editor. The default value is <see langword="Modal" />.</returns>
		// Token: 0x060005E1 RID: 1505 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
