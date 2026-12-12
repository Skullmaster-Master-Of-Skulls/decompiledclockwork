using System;
using a;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.ImapMail.Imap.ServerStatus" /> event.
	/// </summary>
	// Token: 0x02000186 RID: 390
	public class ImapServerStatusEventArgs : CommonEventArgs
	{
		// Token: 0x06000E3F RID: 3647 RVA: 0x00035889 File Offset: 0x00034889
		internal ImapServerStatusEventArgs(string A_0, string A_1, string A_2, string A_3, bc A_4)
			: base(A_4)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
		}

		/// <summary>
		/// Gets the status string of the current response.
		/// </summary>
		/// <value>The string containing the status response string in uppercase form.</value>
		/// <remarks>This can be one of the following values: "OK", "NO", "BAD", "PREAUTH", "BYE", "FLAGS".</remarks>
		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x000358B0 File Offset: 0x000348B0
		public string StatusID
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the contents of the optional response code of the response.
		/// </summary>
		/// <value>The string containing the inner contents of the optional response (the part of the status response enclosed in square brackets),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the response does not have the optional response code.</value>
		/// <remarks>For instance, if the optional response code is "[alert]", this property returns "alert".
		/// The square brackets themselves are not returned.</remarks>
		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x000358B8 File Offset: 0x000348B8
		public string OptionalData
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the human readable part of the status response.
		/// <seealso cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.IsAlert" />
		/// </summary>
		/// <value>The string containing the human readable part of the status response,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the response does not have the human readable part.</value>
		/// <remarks>If <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.IsAlert" /> is <b>true</b>, the application must present
		/// <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.HumanReadable" /> to the user.</remarks>
		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000358C0 File Offset: 0x000348C0
		public string HumanReadable
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the response body.
		/// </summary>
		/// <value>The string containing the rest of the status response beyond the status string and the optional
		/// response code, or a null reference (<b>Nothing</b> in Visual Basic) if the response is a status response or
		/// it does not have any data beyond the status code or the optional response code.</value>
		/// <remarks>
		/// <para>The status responses are "OK", "NO", "BAD", "PREAUTH", "BYE". In these responses,
		/// any additional data beyond the status code or the optional response code is treated
		/// as <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.HumanReadable" /> text. For other responses ("FLAGS"), the rest of the response
		/// will contain information specific to this response (for instance, a set of flags for "FLAGS" response).
		/// This information is in IMAP4 format and is not directly intended to be read by humans, and will be
		/// available in <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.Details" /> property value.</para>
		/// <para>Thus, both <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.Details" /> and <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.HumanReadable" /> properties cannot be non-null for the same response.
		/// If one of these properties is non-null, another will be null. Both properties can be null, however.</para>
		/// </remarks>
		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000358C8 File Offset: 0x000348C8
		public string Details
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets whether the status response is "[ALERT]" response.
		/// <seealso cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.HumanReadable" />
		/// <seealso cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.OptionalData" />
		/// </summary>
		/// <value><b>true</b> if the response contains "[ALERT]" optional response code; otherwise, <b>false</b>.</value>
		/// <remarks>If this property returns <b>true</b>, the <see cref="P:MailBee.ImapMail.ImapServerStatusEventArgs.HumanReadable" /> property value
		/// MUST be presented to the user. For instance, the server may warn its clients that it's going to shutdown soon.</remarks>
		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x000358D0 File Offset: 0x000348D0
		public bool IsAlert
		{
			get
			{
				return this.b != null && this.b.ToUpper() == "ALERT";
			}
		}

		// Token: 0x04000937 RID: 2359
		private string a;

		// Token: 0x04000938 RID: 2360
		private string b;

		// Token: 0x04000939 RID: 2361
		private string c;

		// Token: 0x0400093A RID: 2362
		private string d;
	}
}
