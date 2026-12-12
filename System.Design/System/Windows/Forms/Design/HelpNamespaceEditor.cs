using System;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002EB RID: 747
	internal class HelpNamespaceEditor : FileNameEditor
	{
		// Token: 0x06001E04 RID: 7684 RVA: 0x000B6597 File Offset: 0x000B4797
		protected override void InitializeDialog(OpenFileDialog openFileDialog)
		{
			openFileDialog.Filter = SR.GetString("HelpProviderEditorFilter");
			openFileDialog.Title = SR.GetString("HelpProviderEditorTitle");
		}
	}
}
