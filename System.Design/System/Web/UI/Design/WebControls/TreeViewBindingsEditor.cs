using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a design-time data bindings editor in a design host, such as Microsoft Visual Studio 2005, for a <see cref="T:System.Web.UI.Design.WebControls.TreeViewDesigner" /> object.</summary>
	// Token: 0x0200012B RID: 299
	public class TreeViewBindingsEditor : UITypeEditor
	{
		/// <summary>Edits the value of the specified object using the specified service provider and context.</summary>
		/// <param name="context">The type descriptor context.</param>
		/// <param name="provider">The service provider.</param>
		/// <param name="value">The value to edit.</param>
		// Token: 0x06000ABE RID: 2750 RVA: 0x000444AC File Offset: 0x000426AC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			TreeView treeView = (TreeView)context.Instance;
			TreeViewDesigner treeViewDesigner = (TreeViewDesigner)designerHost.GetDesigner(treeView);
			treeViewDesigner.InvokeTreeViewBindingsEditor();
			return value;
		}

		/// <summary>Retrieves the edit style that is used by the <see cref="Overload:System.Web.UI.Design.WebControls.TreeViewBindingsEditor.EditValue" /> method.</summary>
		/// <param name="context">The type descriptor context.</param>
		// Token: 0x06000ABF RID: 2751 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
