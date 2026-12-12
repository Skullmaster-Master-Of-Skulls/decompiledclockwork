using System;
using System.ComponentModel;
using System.Design;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms.Design;

namespace System.Web.UI.Design
{
	/// <summary>Provides a user interface for selecting a URL.</summary>
	// Token: 0x0200007E RID: 126
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class UrlEditor : UITypeEditor
	{
		/// <summary>Gets the caption to display on the selection dialog box.</summary>
		/// <returns>The caption to display on the selection dialog box.</returns>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00012919 File Offset: 0x00010B19
		protected virtual string Caption
		{
			get
			{
				return SR.GetString("UrlPicker_DefaultCaption");
			}
		}

		/// <summary>Gets the options for the URL builder to use.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.UrlBuilderOptions" /> that indicates the options for the URL builder to use.</returns>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000445B File Offset: 0x0000265B
		protected virtual UrlBuilderOptions Options
		{
			get
			{
				return UrlBuilderOptions.None;
			}
		}

		/// <summary>Edits the value of the specified object using the editor style provided by the <see cref="M:System.Web.UI.Design.UrlEditor.GetEditStyle(System.ComponentModel.ITypeDescriptorContext)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that can be used to gain additional context information.</param>
		/// <param name="provider">A service provider object through which editing services may be obtained.</param>
		/// <param name="value">An instance of the value being edited.</param>
		/// <returns>The new value of the object. If the value of the object hasn't changed, this method should return the same object it was passed.</returns>
		// Token: 0x060003D8 RID: 984 RVA: 0x00012928 File Offset: 0x00010B28
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					string text = (string)value;
					string caption = this.Caption;
					string filter = this.Filter;
					text = UrlBuilder.BuildUrl(provider, null, text, caption, filter, this.Options);
					if (text != null)
					{
						value = text;
					}
				}
			}
			return value;
		}

		/// <summary>Gets the file name filter string for the editor. This is used to determine the items that appear in the file list of the dialog box.</summary>
		/// <returns>A string that contains information about the file filtering options available in the dialog box.</returns>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0001297E File Offset: 0x00010B7E
		protected virtual string Filter
		{
			get
			{
				return SR.GetString("UrlPicker_DefaultFilter");
			}
		}

		/// <summary>Gets the editing style of the <see cref="M:System.Web.UI.Design.UrlEditor.EditValue(System.ComponentModel.ITypeDescriptorContext,System.IServiceProvider,System.Object)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that can be used to gain additional context information.</param>
		/// <returns>One of the <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> values indicating the provided editing style. If the method is not supported, this method will return <see cref="F:System.Drawing.Design.UITypeEditorEditStyle.None" />.</returns>
		// Token: 0x060003DA RID: 986 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
