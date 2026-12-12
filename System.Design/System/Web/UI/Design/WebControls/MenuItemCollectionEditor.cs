using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor for the collection that is specified by the <see cref="P:System.Web.UI.WebControls.Menu.Items" /> property of the associated <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
	// Token: 0x020000E8 RID: 232
	public class MenuItemCollectionEditor : UITypeEditor
	{
		/// <summary>Edits the value of the menu item collection of the associated control.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that is used to acquire context information.</param>
		/// <param name="provider">An object implementing the <see cref="T:System.IServiceProvider" /> through which editing services can be obtained.</param>
		/// <param name="value">The object to edit the value for.</param>
		/// <returns>The new <paramref name="value" />; otherwise, if the value of the object has not changed, <paramref name="value" /> unchanged.</returns>
		// Token: 0x060007F2 RID: 2034 RVA: 0x0002BB74 File Offset: 0x00029D74
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			Menu menu = (Menu)context.Instance;
			MenuDesigner menuDesigner = (MenuDesigner)designerHost.GetDesigner(menu);
			menuDesigner.InvokeMenuItemCollectionEditor();
			return value;
		}

		/// <summary>Gets the editing style that is associated with this editor.</summary>
		/// <param name="context">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that indicates the context of the object being edited.</param>
		/// <returns>Always returns <see cref="F:System.Drawing.Design.UITypeEditorEditStyle.Modal" />.</returns>
		// Token: 0x060007F3 RID: 2035 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
