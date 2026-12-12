using System;
using System.Security;
using System.Threading;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x02000490 RID: 1168
	internal class MessageBoxPopup
	{
		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06002B3F RID: 11071 RVA: 0x000C4A15 File Offset: 0x000C2C15
		// (set) Token: 0x06002B40 RID: 11072 RVA: 0x000C4A1D File Offset: 0x000C2C1D
		public int ReturnValue { get; set; }

		// Token: 0x06002B41 RID: 11073 RVA: 0x000C4A26 File Offset: 0x000C2C26
		[SecurityCritical]
		public MessageBoxPopup(string body, string title, int flags)
		{
			this.m_Event = new AutoResetEvent(false);
			this.m_Body = body;
			this.m_Title = title;
			this.m_Flags = flags;
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x000C4A50 File Offset: 0x000C2C50
		public int ShowMessageBox()
		{
			Thread thread = new Thread(new ThreadStart(this.DoPopup));
			thread.Start();
			this.m_Event.WaitOne();
			return this.ReturnValue;
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x000C4A87 File Offset: 0x000C2C87
		[SecuritySafeCritical]
		public void DoPopup()
		{
			this.ReturnValue = SafeNativeMethods.MessageBox(IntPtr.Zero, this.m_Body, this.m_Title, this.m_Flags);
			this.m_Event.Set();
		}

		// Token: 0x04002666 RID: 9830
		private AutoResetEvent m_Event;

		// Token: 0x04002667 RID: 9831
		private string m_Body;

		// Token: 0x04002668 RID: 9832
		private string m_Title;

		// Token: 0x04002669 RID: 9833
		private int m_Flags;
	}
}
