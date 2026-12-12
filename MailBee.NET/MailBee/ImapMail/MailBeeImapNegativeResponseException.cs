using System;
using System.Runtime.Serialization;
using a;
using a.f;

namespace MailBee.ImapMail
{
	/// <summary>
	/// The exception that is thrown when the IMAP server responds with a negative reply (i.e. "BAD" or "NO").
	/// </summary>
	// Token: 0x0200018B RID: 395
	[Serializable]
	public class MailBeeImapNegativeResponseException : MailBeeEmailProtocolNegativeResponseException
	{
		// Token: 0x06000E52 RID: 3666 RVA: 0x00035931 File Offset: 0x00034931
		internal MailBeeImapNegativeResponseException(int A_0, ai A_1, at A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0003593C File Offset: 0x0003493C
		protected MailBeeImapNegativeResponseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Gets the response status code.
		/// </summary>
		/// <value>The string containing uppercased value of the negative status response code: "BAD" or "NO".</value>
		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x00035946 File Offset: 0x00034946
		public string CompletionResult
		{
			get
			{
				return ((global::a.f.a)this.a).l();
			}
		}

		/// <summary>
		/// Gets the contents of the optional response code of the response.
		/// </summary>
		/// <value>The string containing the inner contents of the optional response (the part of the status response enclosed in square brackets),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the response does not have the optional response code.</value>
		/// <remarks>For instance, if the optional response code is "[alert]", this property returns "alert".
		/// The square brackets themselves are not returned.</remarks>
		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x00035958 File Offset: 0x00034958
		public string OptionalResponse
		{
			get
			{
				return ((global::a.f.a)this.a).e();
			}
		}

		/// <summary>
		/// Gets the human readable part of the status response.
		/// </summary>
		/// <value>The string containing the human readable part of the status response,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the response does not have the human readable part.</value>
		/// <remarks>For instance, if the entire status response string is
		/// "MBN00000002 NO incorrect password or account name", this property returns
		/// "incorrect password or account name".</remarks>
		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0003596A File Offset: 0x0003496A
		public string HumanReadable
		{
			get
			{
				return ((global::a.f.a)this.a).r();
			}
		}
	}
}
