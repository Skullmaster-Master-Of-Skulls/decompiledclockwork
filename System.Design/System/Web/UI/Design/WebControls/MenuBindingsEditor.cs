using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor for the <see cref="P:System.Web.UI.WebControls.Menu.DataBindings" /> collection of the associated <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
	// Token: 0x020000E5 RID: 229
	public class MenuBindingsEditor : UITypeEditor
	{
		/// <summary>Edits the value of the data bindings collection of the associated <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
		/// <param name="context">An object implementing the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> interface that is used to acquire context information.</param>
		/// <param name="provider">An object implementing the <see cref="T:System.IServiceProvider" /> interface, through which editing services can be obtained.</param>
		/// <param name="value">The object to edit the value for.</param>
		/// <returns>The new <paramref name="value" />; otherwise, if the value of the object has not changed, <paramref name="value" /> unchanged.</returns>
		// Token: 0x060007B3 RID: 1971 RVA: 0x0002A168 File Offset: 0x00028368
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			Menu menu = (Menu)context.Instance;
			MenuDesigner menuDesigner = (MenuDesigner)designerHost.GetDesigner(menu);
			menuDesigner.InvokeMenuBindingsEditor();
			return value;
		}

		/// <summary>Gets the editing style that is associated with this editor.</summary>
		/// <param name="context">An object implementing the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> interface that indicates the context of the object being edited.</param>
		/// <returns>The editing style that is associated with this editor.</returns>
		// Token: 0x060007B4 RID: 1972 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
