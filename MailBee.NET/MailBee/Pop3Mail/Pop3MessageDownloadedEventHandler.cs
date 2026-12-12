using System;

namespace MailBee.Pop3Mail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.Pop3Mail.Pop3.MessageDownloaded" /> event.
	/// </summary>
	// Token: 0x0200057C RID: 1404
	// (Invoke) Token: 0x06002F36 RID: 12086
	public delegate void Pop3MessageDownloadedEventHandler(object sender, Pop3MessageDownloadedEventArgs e);
}
