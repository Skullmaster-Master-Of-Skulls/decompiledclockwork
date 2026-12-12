using System;

namespace MailBee.Security
{
	/// <summary>
	/// Specifies the protocols to be used for performing TLS/SSL negotiation and data encryption.
	/// </summary>
	/// <remarks>
	/// <para>The security protocol can be set via <b>SslProtocol</b> property of
	/// <see cref="T:MailBee.SmtpMail.SmtpServer" />, <see cref="T:MailBee.Pop3Mail.Pop3" />, or
	/// <see cref="T:MailBee.ImapMail.Imap" /> classes.</para>
	/// <para>If the mail server does not support automatic protocol negotiation (this usually results
	/// in getting <see cref="T:MailBee.MailBeeSocketResetException" /> thrown during TLS/SSL negotiation),
	/// the developer should mannually specify the protocol to be used (for example <see cref="F:MailBee.Security.SecurityProtocol.Tls1" />).
	/// </para>
	/// <note>In case of UWP platform, MailBee always uses <see cref="F:MailBee.Security.SecurityProtocol.TlsAuto" /> setting.</note>
	/// </remarks>
	// Token: 0x02000123 RID: 291
	[Flags]
	public enum SecurityProtocol
	{
		/// <summary>The most secure protocol supported by the server will be used to authenticate the client and encrypt the data as specified by <see cref="P:System.Net.ServicePointManager.SecurityProtocol" />
		/// setting (if it's available and set). If it's not, <see cref="F:MailBee.Security.SecurityProtocol.TlsAuto" /> will be tried.
		/// For better security, select TLS 1.2 explicitly (provided that the server supports TLS 1.2 as well) or <c>TlsAuto</c> at least.</summary>
		// Token: 0x04000759 RID: 1881
		Auto = 0,
		/// <summary>SSL 2.0 will be used to authenticate the client and encrypt the data. Highly vulnerable!</summary>
		// Token: 0x0400075A RID: 1882
		Ssl2 = 12,
		/// <summary>SSL 3.0 will be used to authenticate the client and encrypt the data. Highly vulnerable!</summary>
		// Token: 0x0400075B RID: 1883
		Ssl3 = 48,
		/// <summary>TLS 1.0 will be used to authenticate the client and encrypt the data. Somewhat vulnerable but still the best option for .NET 4.0 and earlier.</summary>
		// Token: 0x0400075C RID: 1884
		Tls1 = 192,
		/// <summary>TLS 1.1 will be used to authenticate the client and encrypt the data.</summary>
		// Token: 0x0400075D RID: 1885
		Tls11 = 768,
		/// <summary>TLS 1.2 will be used to authenticate the client and encrypt the data. The highest level of security.</summary>
		// Token: 0x0400075E RID: 1886
		Tls12 = 3072,
		/// <summary>
		/// TLS 1.2 will be used if supported by the server. If not, falls back to TLS 1.1 and if it's not supported either, falls back to TLS 1.0. Highly vulnerable
		/// SSL 3.0 and its predecessors will NOT be tried anyway. This option is a decent trade-off between security and compatibility.
		/// </summary>
		// Token: 0x0400075F RID: 1887
		TlsAuto = 4032
	}
}
