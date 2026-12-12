using System;

namespace MailBee.Pop3Mail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> event.
	/// </summary>
	// Token: 0x0200057E RID: 1406
	// (Invoke) Token: 0x06002F3F RID: 12095
	public delegate void Pop3MessageDataChunkReceivedEventHandler(object sender, Pop3MessageDataChunkReceivedEventArgs e);
}
