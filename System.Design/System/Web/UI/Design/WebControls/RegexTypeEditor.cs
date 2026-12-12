using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a user interface for editing regular expressions.</summary>
	// Token: 0x020000FD RID: 253
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class RegexTypeEditor : UITypeEditor
	{
		/// <summary>Edits the value of the given regular expression object using the given service provider and context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can provide additional context information.</param>
		/// <param name="provider">A service provider.</param>
		/// <param name="value">The regular expression object whose value is to be edited.</param>
		/// <returns>The new value of the object. If the value of the object hasn't changed, this method returns the same object it received.</returns>
		// Token: 0x060008E3 RID: 2275 RVA: 0x00033C84 File Offset: 0x00031E84
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					ISite site = null;
					if (context.Instance is IComponent)
					{
						site = ((IComponent)context.Instance).Site;
					}
					else if (context.Instance is object[])
					{
						object[] array = (object[])context.Instance;
						if (array[0] is IComponent)
						{
							site = ((IComponent)array[0]).Site;
						}
					}
					RegexEditorDialog regexEditorDialog = new RegexEditorDialog(site);
					regexEditorDialog.RegularExpression = value.ToString();
					if (regexEditorDialog.ShowDialog() == DialogResult.OK)
					{
						value = regexEditorDialog.RegularExpression;
					}
				}
			}
			return value;
		}

		/// <summary>Gets the editor style used by the <see cref="M:System.Web.UI.Design.WebControls.RegexTypeEditor.EditValue(System.ComponentModel.ITypeDescriptorContext,System.IServiceProvider,System.Object)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>A <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> value that indicates the editor style used by the method.</returns>
		// Token: 0x060008E4 RID: 2276 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
