using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing.Design;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor for the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> object that is specified by the <see langword="Parameters" /> properties of the associated data source control.</summary>
	// Token: 0x020000F5 RID: 245
	public class ParameterCollectionEditor : UITypeEditor
	{
		/// <summary>Edits the elements of the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> objects of the associated data source control.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object used to acquire context information.</param>
		/// <param name="provider">An object implementing the <see cref="T:System.IServiceProvider" /> through which editing services can be obtained.</param>
		/// <param name="value">The object to edit the value for.</param>
		/// <returns>The new <paramref name="value" />; otherwise, if the value of the object has not changed, <paramref name="value" /> unchanged.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000883 RID: 2179 RVA: 0x0003027C File Offset: 0x0002E47C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			ParameterCollection parameterCollection = value as ParameterCollection;
			if (parameterCollection == null)
			{
				throw new ArgumentException(SR.GetString("ParameterCollectionEditor_InvalidParameters"), "value");
			}
			Control control = context.Instance as Control;
			ControlDesigner controlDesigner = null;
			if (control != null && control.Site != null)
			{
				IDesignerHost designerHost = (IDesignerHost)control.Site.GetService(typeof(IDesignerHost));
				if (designerHost != null)
				{
					controlDesigner = designerHost.GetDesigner(control) as ControlDesigner;
				}
			}
			ParameterCollectionEditorForm parameterCollectionEditorForm = new ParameterCollectionEditorForm(provider, parameterCollection, controlDesigner);
			DialogResult dialogResult = parameterCollectionEditorForm.ShowDialog();
			if (dialogResult == DialogResult.OK && context != null)
			{
				context.OnComponentChanged();
			}
			return value;
		}

		/// <summary>Gets the editing style that is associated with this editor.</summary>
		/// <param name="context">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that indicates the context of the object being edited.</param>
		/// <returns>The editing style that is associated with this editor.</returns>
		// Token: 0x06000884 RID: 2180 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
