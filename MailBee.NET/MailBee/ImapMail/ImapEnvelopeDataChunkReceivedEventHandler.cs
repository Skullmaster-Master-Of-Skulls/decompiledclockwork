using System;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.ImapMail.Imap.EnvelopeDataChunkReceived" /> event.
	/// </summary>
	// Token: 0x02000183 RID: 387
	// (Invoke) Token: 0x06000E34 RID: 3636
	public delegate void ImapEnvelopeDataChunkReceivedEventHandler(object sender, ImapEnvelopeDataChunkReceivedEventArgs e);
}
