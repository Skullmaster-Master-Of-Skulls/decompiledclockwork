using System;
using System.Net;
using System.Net.Mail;

namespace NLog.Internal
{
	/// <summary>
	/// Supports mocking of SMTP Client code.
	/// </summary>
	// Token: 0x02000093 RID: 147
	internal interface ISmtpClient : IDisposable
	{
		/// <summary>
		/// Specifies how outgoing email messages will be handled.
		/// </summary>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060004B3 RID: 1203
		// (set) Token: 0x060004B4 RID: 1204
		SmtpDeliveryMethod DeliveryMethod { get; set; }

		/// <summary>
		/// Gets or sets the name or IP address of the host used for SMTP transactions.
		/// </summary>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060004B5 RID: 1205
		// (set) Token: 0x060004B6 RID: 1206
		string Host { get; set; }

		/// <summary>
		/// Gets or sets the port used for SMTP transactions.
		/// </summary>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060004B7 RID: 1207
		// (set) Token: 0x060004B8 RID: 1208
		int Port { get; set; }

		/// <summary>
		/// Gets or sets a value that specifies the amount of time after which a synchronous <see cref="M:NLog.Internal.ISmtpClient.Send(System.Net.Mail.MailMessage)">Send</see> call times out.
		/// </summary>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060004B9 RID: 1209
		// (set) Token: 0x060004BA RID: 1210
		int Timeout { get; set; }

		/// <summary>
		/// Gets or sets the credentials used to authenticate the sender.
		/// </summary>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060004BB RID: 1211
		// (set) Token: 0x060004BC RID: 1212
		ICredentialsByHost Credentials { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060004BD RID: 1213
		// (set) Token: 0x060004BE RID: 1214
		bool EnableSsl { get; set; }

		/// <summary>
		/// Sends an e-mail message to an SMTP server for delivery. These methods block while the message is being transmitted.
		/// </summary>
		/// <param name="msg">
		///   <typeparam>System.Net.Mail.MailMessage
		///     <name>MailMessage</name>
		/// </typeparam> A <see cref="T:System.Net.Mail.MailMessage">MailMessage</see> that contains the message to send.</param>
		// Token: 0x060004BF RID: 1215
		void Send(MailMessage msg);

		/// <summary>
		/// Gets or sets the folder where applications save mail messages to be processed by the local SMTP server.
		/// </summary>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060004C0 RID: 1216
		// (set) Token: 0x060004C1 RID: 1217
		string PickupDirectoryLocation { get; set; }
	}
}
