using System;

namespace System.Configuration
{
	// Token: 0x0200004E RID: 78
	internal struct CRYPTPROTECT_PROMPTSTRUCT : IDisposable
	{
		// Token: 0x06000338 RID: 824 RVA: 0x000129B6 File Offset: 0x00010BB6
		void IDisposable.Dispose()
		{
			this.hwndApp = IntPtr.Zero;
		}

		// Token: 0x04000243 RID: 579
		public int cbSize;

		// Token: 0x04000244 RID: 580
		public int dwPromptFlags;

		// Token: 0x04000245 RID: 581
		public IntPtr hwndApp;

		// Token: 0x04000246 RID: 582
		public string szPrompt;
	}
}
