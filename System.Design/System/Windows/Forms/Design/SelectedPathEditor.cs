using System;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200032A RID: 810
	internal class SelectedPathEditor : FolderNameEditor
	{
		// Token: 0x06001FE7 RID: 8167 RVA: 0x000C1381 File Offset: 0x000BF581
		protected override void InitializeDialog(FolderNameEditor.FolderBrowser folderBrowser)
		{
			folderBrowser.Description = SR.GetString("SelectedPathEditorLabel");
		}
	}
}
