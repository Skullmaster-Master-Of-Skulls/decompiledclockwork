using System;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000327 RID: 807
	internal static class RTLAwareMessageBox
	{
		// Token: 0x06001FE0 RID: 8160 RVA: 0x000C1261 File Offset: 0x000BF461
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options)
		{
			if (RTLAwareMessageBox.IsRTLResources)
			{
				options |= MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading;
			}
			return MessageBox.Show(owner, text, caption, buttons, icon, defaultButton, options);
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x000C1283 File Offset: 0x000BF483
		public static bool IsRTLResources
		{
			get
			{
				return SR.GetString("RTL") != "RTL_False";
			}
		}
	}
}
