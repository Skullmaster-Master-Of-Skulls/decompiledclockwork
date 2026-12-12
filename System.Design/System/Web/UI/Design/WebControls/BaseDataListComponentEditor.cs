using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor base class for Web server controls that are derived from the <see cref="T:System.Web.UI.WebControls.BaseDataList" /> class.</summary>
	// Token: 0x0200009E RID: 158
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public abstract class BaseDataListComponentEditor : WindowsFormsComponentEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.BaseDataListComponentEditor" /> class.</summary>
		/// <param name="initialPage">The index in the array of page control types, of the initial page to display.</param>
		// Token: 0x060004BF RID: 1215 RVA: 0x00015F76 File Offset: 0x00014176
		public BaseDataListComponentEditor(int initialPage)
		{
			this.initialPage = initialPage;
		}

		/// <summary>Edits the specified component by using the specified context descriptor and parent window.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that can be used to gain additional context information.</param>
		/// <param name="obj">An <see cref="T:System.Object" /> implementing the <see cref="T:System.ComponentModel.IComponent" />, which represents the component to edit.</param>
		/// <param name="parent">The <see cref="T:System.Windows.Forms.IWin32Window" /> that represents the parent window.</param>
		/// <returns>
		///   <see langword="true" /> the component was successfully edited; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004C0 RID: 1216 RVA: 0x00015F88 File Offset: 0x00014188
		public override bool EditComponent(ITypeDescriptorContext context, object obj, IWin32Window parent)
		{
			bool flag = false;
			bool flag2 = false;
			IComponent component = (IComponent)obj;
			ISite site = component.Site;
			if (site != null)
			{
				IDesignerHost designerHost = (IDesignerHost)site.GetService(typeof(IDesignerHost));
				IDesigner designer = designerHost.GetDesigner(component);
				TemplatedControlDesigner templatedControlDesigner = (TemplatedControlDesigner)designer;
				flag2 = templatedControlDesigner.InTemplateModeInternal;
			}
			if (!flag2)
			{
				Type[] componentEditorPages = this.GetComponentEditorPages();
				if (componentEditorPages != null && componentEditorPages.Length != 0)
				{
					ComponentEditorForm componentEditorForm = new ComponentEditorForm(obj, componentEditorPages);
					string @string = SR.GetString("RTL");
					if (!string.Equals(@string, "RTL_False", StringComparison.Ordinal))
					{
						componentEditorForm.RightToLeft = RightToLeft.Yes;
						componentEditorForm.RightToLeftLayout = true;
					}
					if (componentEditorForm.ShowForm(parent, this.GetInitialComponentEditorPageIndex()) == DialogResult.OK)
					{
						flag = true;
					}
				}
			}
			else
			{
				RTLAwareMessageBox.Show(null, SR.GetString("BDL_TemplateModePropBuilder"), SR.GetString("BDL_PropertyBuilder"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0);
			}
			return flag;
		}

		/// <summary>Gets the index of the initial page to display in the component editor.</summary>
		/// <returns>The index of the initial page in the array.</returns>
		// Token: 0x060004C1 RID: 1217 RVA: 0x0001605B File Offset: 0x0001425B
		protected override int GetInitialComponentEditorPageIndex()
		{
			return this.initialPage;
		}

		// Token: 0x04000215 RID: 533
		private int initialPage;
	}
}
