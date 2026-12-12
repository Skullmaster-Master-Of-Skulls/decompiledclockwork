using System;
using System.Collections;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000321 RID: 801
	internal class PrintDialogDesigner : ComponentDesigner
	{
		// Token: 0x06001FC9 RID: 8137 RVA: 0x000C0D64 File Offset: 0x000BEF64
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			PrintDialog printDialog = base.Component as PrintDialog;
			if (printDialog != null)
			{
				printDialog.UseEXDialog = true;
			}
		}
	}
}
