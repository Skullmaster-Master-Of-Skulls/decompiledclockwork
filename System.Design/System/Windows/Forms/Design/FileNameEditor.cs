using System;
using System.ComponentModel;
using System.Design;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides a user interface for selecting a file name.</summary>
	// Token: 0x020002E0 RID: 736
	public class FileNameEditor : UITypeEditor
	{
		/// <summary>Edits the specified object using the editor style provided by the <see cref="M:System.Windows.Forms.Design.FileNameEditor.GetEditStyle(System.ComponentModel.ITypeDescriptorContext)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <param name="provider">A service provider object through which editing services may be obtained.</param>
		/// <param name="value">An instance of the value being edited.</param>
		/// <returns>The new value of the object. If the value of the object hasn't changed, this should return the same object it was passed.</returns>
		// Token: 0x06001D7C RID: 7548 RVA: 0x000B1FF0 File Offset: 0x000B01F0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					if (this.openFileDialog == null)
					{
						this.openFileDialog = new OpenFileDialog();
						this.InitializeDialog(this.openFileDialog);
					}
					if (value is string)
					{
						this.openFileDialog.FileName = (string)value;
					}
					if (this.openFileDialog.ShowDialog() == DialogResult.OK)
					{
						value = this.openFileDialog.FileName;
					}
				}
			}
			return value;
		}

		/// <summary>Gets the editing style used by the <see cref="M:System.Windows.Forms.Design.FileNameEditor.EditValue(System.ComponentModel.ITypeDescriptorContext,System.IServiceProvider,System.Object)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>One of the <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> values indicating the provided editing style.</returns>
		// Token: 0x06001D7D RID: 7549 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		/// <summary>Initializes the open file dialog when it is created.</summary>
		/// <param name="openFileDialog">The <see cref="T:System.Windows.Forms.OpenFileDialog" /> to use to select a file name.</param>
		// Token: 0x06001D7E RID: 7550 RVA: 0x000B206D File Offset: 0x000B026D
		protected virtual void InitializeDialog(OpenFileDialog openFileDialog)
		{
			openFileDialog.Filter = SR.GetString("GenericFileFilter");
			openFileDialog.Title = SR.GetString("GenericOpenFile");
		}

		// Token: 0x04001774 RID: 6004
		private OpenFileDialog openFileDialog;
	}
}
