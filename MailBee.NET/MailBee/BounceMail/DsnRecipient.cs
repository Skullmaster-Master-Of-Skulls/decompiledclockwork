using System;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using a.i;
using a.k;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Contains the delivery status and other details for a single recipient
	/// listed in the DSN attachment.
	/// <seealso cref="T:MailBee.BounceMail.RecipientStatus" />
	/// <seealso cref="T:MailBee.BounceMail.DsnAttachment" />
	/// </summary>
	/// <remarks>
	/// <para>In most cases, it's easier to use <see cref="T:MailBee.BounceMail.RecipientStatus" /> object instead of <see cref="T:MailBee.BounceMail.DsnRecipient" /> because
	/// <see cref="T:MailBee.BounceMail.RecipientStatus" /> is more general. Use <see cref="T:MailBee.BounceMail.DsnRecipient" /> object only if you need to
	/// examine particular fields of the DSN attachment. For general tasks (find the e-mail address for which your e-mail was
	/// not delivered), use <see cref="T:MailBee.BounceMail.RecipientStatus" /> object.</para>
	/// <para>To get <see cref="T:MailBee.BounceMail.DsnRecipient" />, use <see cref="P:MailBee.BounceMail.RecipientStatus.DsnInfo" /> property.
	/// Or, if you have <see cref="T:MailBee.BounceMail.DsnAttachment" /> object, use <see cref="P:MailBee.BounceMail.DsnAttachment.Recipients" /> property
	/// to get the collection of <see cref="T:MailBee.BounceMail.DsnRecipient" />
	/// objects representing all recipients listed in the DSN attachment.</para>
	/// </remarks>
	/// <example>
	/// The example is available in <see cref="P:MailBee.BounceMail.DsnRecipient.Items" /> topic.
	/// </example>
	// Token: 0x0200007C RID: 124
	public class DsnRecipient
	{
		/// <summary>
		/// Indicates if the DSN is linked to a certain <see cref="T:MailBee.BounceMail.RecipientStatus" /> object.
		/// </summary>
		/// <value>
		/// <b>true</b> if DSN is linked to a certain <see cref="T:MailBee.BounceMail.RecipientStatus" /> object; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// If this flag is <b>false</b>, there is no <see cref="T:MailBee.BounceMail.RecipientStatus" /> object in <see cref="P:MailBee.BounceMail.Result.Recipients" /> collection which
		/// corresponds to this DSN. Usually, this flag is <b>true</b> and some <see cref="T:MailBee.BounceMail.RecipientStatus" /> object holds the reference to this DSN via
		/// <see cref="P:MailBee.BounceMail.RecipientStatus.DsnInfo" /> property.
		/// </remarks>
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000A984 File Offset: 0x00009984
		public bool IsLinked
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x17000247 RID: 583
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x0000A98C File Offset: 0x0000998C
		internal bool IsLinkedInternal
		{
			set
			{
				this.e = value;
			}
		}

		/// <summary>
		/// Gets a <see cref="T:System.Collections.Specialized.StringDictionary" /> collection of the DSN fields.
		/// </summary>
		/// <value>
		/// A <see cref="T:System.Collections.Specialized.StringDictionary" /> object with all the fields in the DSN for the given recipient e-mail address.
		/// </value>
		/// <example>
		/// This code sample scans a folder of .EML files and shows their DSN data in different ways.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using System.IO;
		/// using MailBee.Mime;
		/// using MailBee.BounceMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the templates database from file(s).
		/// 		DeliveryStatusParser parser = new DeliveryStatusParser(@"C:\Temp\BounceDatabase\all.xml", true);
		/// 		string[] files = Directory.GetFiles(@"C:\Temp\IncomingMail", "*.eml");
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Process every message in the folder.
		/// 		foreach (string file in files)
		/// 		{
		/// 			msg.LoadMessage(file);
		/// 			Result result = parser.Process(msg);
		///
		/// 			Console.WriteLine("\r\nProcessing of message with filename: " + file);
		///
		/// 			if (result == null || result.DsnStructure == null)
		/// 			{
		/// 				Console.WriteLine("------------------------------------------------------");
		/// 				Console.WriteLine("This message doesn't have DSN MIME part.");
		/// 				Console.WriteLine("------------------------------------------------------");
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine("------------------ DSN part as text ------------------");
		/// 				Console.WriteLine(result.DsnStructure.ToString());
		/// 				Console.WriteLine("------------- DSN header as StringDictionary ---------");
		/// 				foreach (string key in result.DsnStructure.Items.Keys)
		/// 				{
		/// 					Console.WriteLine("DSN item: {0} = {1}", key, result.DsnStructure.Items[key]);
		/// 				}
		/// 				Console.WriteLine("------------------------------------------------------");
		///
		/// 				foreach (RecipientStatus res in result.Recipients)
		/// 				{
		/// 					if (res.DsnInfo != null)
		/// 					{
		/// 						Console.WriteLine("DSN subpart for: {0} e-mail", res.EmailAddress);
		/// 						Console.WriteLine("---------------- DSN subpart as text -----------------");
		/// 						Console.WriteLine(res.DsnInfo.ToString());
		/// 						Console.WriteLine("------------- DSN header as StringDictionary ---------");
		/// 						foreach (string key in res.DsnInfo.Items.Keys)
		/// 						{
		/// 							Console.WriteLine("DSN subpart item: {0} = {1}", key, res.DsnInfo.Items[key]);
		/// 						}
		/// 						Console.WriteLine("------------------------------------------------------");
		/// 					}
		/// 				}
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports Microsoft.VisualBasic
		/// Imports MailBee.Mime
		/// Imports MailBee.BounceMail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		' Load the templates database from file(s).
		/// 		Dim parser As DeliveryStatusParser = New DeliveryStatusParser("C:\Temp\BounceDatabase\all.xml", True)
		/// 		Dim files() As String = Directory.GetFiles("C:\Temp\IncomingMail", "*.eml")
		/// 		Dim msg As MailMessage = New MailMessage
		///
		/// 		' Process every message in the folder.
		/// 		For Each file As String In files
		/// 			msg.LoadMessage(file)
		/// 			Dim result As Result = parser.Process(msg)
		///
		/// 			Console.WriteLine(ControlChars.CrLf &amp; "Processing of message with filename: " &amp; file)
		///
		/// 			If result Is Nothing Or result.DsnStructure Is Nothing Then
		/// 				Console.WriteLine("------------------------------------------------------")
		/// 				Console.WriteLine("This message doesn't have DSN MIME part.")
		/// 				Console.WriteLine("------------------------------------------------------")
		/// 			Else
		/// 				Console.WriteLine("------------------ DSN part as text ------------------")
		/// 				Console.WriteLine(result.DsnStructure.ToString())
		/// 				Console.WriteLine("------------- DSN header as StringDictionary ---------")
		/// 				For Each key As String In result.DsnStructure.Items.Keys
		/// 					Console.WriteLine("Dsn item: {0} = {1}", key, result.DsnStructure.Items(key))
		/// 				Next
		/// 				Console.WriteLine("------------------------------------------------------")
		///
		/// 				For Each res As RecipientStatus In result.Recipients
		/// 					If Not res.DsnInfo Is Nothing Then
		/// 						Console.WriteLine("DSN subpart for: {0} e-mail", res.EmailAddress)
		/// 						Console.WriteLine("---------------- DSN subpart as text -----------------")
		/// 						Console.WriteLine(res.DsnInfo.ToString())
		/// 						Console.WriteLine("------------- DSN header as StringDictionary ---------")
		/// 						For Each key As String In res.DsnInfo.Items.Keys
		/// 							Console.WriteLine("Dsn subpart item: {0} = {1}", key, res.DsnInfo.Items(key))
		/// 						Next
		/// 						Console.WriteLine("------------------------------------------------------")
		/// 					End If
		/// 				Next
		/// 			End If
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000A995 File Offset: 0x00009995
		public StringDictionary Items
		{
			get
			{
				return this.c.b();
			}
		}

		/// <summary>
		/// Gets the type of the original recipient e-mail address as string.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.OriginalRecipientAddress" />
		/// </summary>
		/// <value>
		/// A string value with the type of the original recipient e-mail address from "Original-Recipient" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field indicates the original recipient address type as specified
		/// by the sender of the original message (for which this DSN was issued).</para>
		/// <para>In this example, DSN field is:<br />
		/// Original-Recipient: <b>rfc822</b>; user@test.com<br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000A9A2 File Offset: 0x000099A2
		public string OriginalRecipientType
		{
			get
			{
				return this.c.d("Original-Recipient");
			}
		}

		/// <summary>
		/// Gets the e-mail address of the original recipient.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.OriginalRecipientType" />
		/// </summary>
		/// <value>
		/// A string value with the e-mail address of the original recipient from "Original-Recipient" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field indicates the original recipient address as specified by the sender
		/// of the original message (for which this DSN was issued).</para>
		/// <para>In this example, DSN field is:<br />
		/// Original-Recipient: rfc822; <b>user@test.com</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000A9B4 File Offset: 0x000099B4
		public string OriginalRecipientAddress
		{
			get
			{
				return this.c.c("Original-Recipient");
			}
		}

		/// <summary>
		/// Gets the type of the final recipient e-mail address as string.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.FinalRecipientAddress" />
		/// </summary>
		/// <value>
		/// A string value with the type of the final recipient e-mail address taken from "Final-Recipient" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This address type may differ from the address type originally provided by the
		/// sender, because it may have been transformed during forwarding or gatewaying.</para>
		/// <para>In this example, DSN field is:<br />
		/// Final-Recipient: <b>rfc822</b>; test@test.com<br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000A9C6 File Offset: 0x000099C6
		public string FinalRecipientType
		{
			get
			{
				return this.c.d("Final-Recipient");
			}
		}

		/// <summary>
		/// Gets the e-mail address of the final recipient.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.FinalRecipientType" />
		/// </summary>
		/// <value>
		/// A string value with the e-mail address of the final recipient from "Final-Recipient" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field may differ from the e-mail address originally provided by the
		/// sender, because it may have been transformed during forwarding or gatewaying.</para>
		/// <para>In this example, DSN field is:<br />
		/// Final-Recipient: rfc822; <b>test@test.com</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000A9D8 File Offset: 0x000099D8
		public string FinalRecipientAddress
		{
			get
			{
				return this.c.c("Final-Recipient");
			}
		}

		/// <summary>
		/// Gets the DSN action type for the e-mail address.
		/// </summary>
		/// <value>
		/// The action performed by the Reporting-MTA taken from "Action" DSN field as a result of
		/// its attempt to deliver the message to this recipient address.
		/// </value>
		/// <remarks>
		/// <para>This field MUST be present for each recipient named in the DSN.</para>
		/// <para>In this example, DSN field is:<br />
		/// Action: <b>failed</b><br />
		/// The return value will be defined from the text marked bold.</para>
		/// </remarks>
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000A9EA File Offset: 0x000099EA
		public DsnAction Action
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the string description of the status and the dot-numeric status code.
		/// </summary>
		/// <value>
		/// A string value with the description of the status and the dot-numeric status code
		/// taken from "Status" DSN field.
		/// </value>
		/// <remarks>
		/// <para>
		/// The per-recipient <see cref="P:MailBee.BounceMail.DsnRecipient.Status" /> field contains a transport-independent 
		/// status code which indicates the delivery status of the message to
		/// that recipient.  This field MUST be present for each delivery attempt
		/// which is described by a DSN.
		/// </para>
		/// <para>
		/// Status codes thus consist of three numerical fields separated by dot (".").
		/// The first sub-field indicates whether the delivery attempt was successful
		/// (2 = success, 4 = persistent temporary failure, 5 = permanent failure).
		/// The second sub-field indicates the probable source of any delivery anomalies,
		/// and the third sub-field denotes a precise error condition, if known.
		/// </para>
		/// <para>In this example, DSN field is:<br />
		/// Status: <b>5.1.1</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000A9F2 File Offset: 0x000099F2
		public string Status
		{
			get
			{
				return this.c.b("Status");
			}
		}

		/// <summary>
		/// Gets the remote MTA type.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.RemoteMtaName" />
		/// </summary>
		/// <value>
		/// A string value with the remote MTA type from "Remote-MTA" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>The value associated with this field is a printable
		/// ASCII representation of the type of the "remote" MTA that reported
		/// delivery status to the "reporting" MTA.</para>
		/// <para>In this example, DSN field is:<br />
		/// Remote-MTA: <b>dns</b>; remote.host.net<br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000AA04 File Offset: 0x00009A04
		public string RemoteMtaType
		{
			get
			{
				return this.c.d("RemoteMTA");
			}
		}

		/// <summary>
		/// Gets the remote MTA name.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.RemoteMtaType" />
		/// </summary>
		/// <value>
		/// A string value with printable ASCII representation of the Remote-MTA name from "Remote-MTA" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>The value associated with this field is a printable
		/// ASCII representation of the name of the "remote" MTA that reported
		/// delivery status to the "reporting" MTA.</para>
		/// <para>In this example, DSN field is:<br />
		/// Remote-MTA: dns; <b>remote.host.net</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000AA16 File Offset: 0x00009A16
		public string RemoteMtaName
		{
			get
			{
				return this.c.a("RemoteMTA");
			}
		}

		/// <summary>
		/// Gets the diagnostic code type.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.DiagnosticCode" />
		/// </summary>
		/// <value>
		/// A string value with the diagnostic code type from "Diagnostic-Code" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// When <see cref="P:MailBee.BounceMail.DsnRecipient.Action" /> is <see cref="F:MailBee.BounceMail.DsnAction.Failed" /> or
		/// <see cref="F:MailBee.BounceMail.DsnAction.Delayed" /> for the given recipient, this field contains
		/// the actual diagnostic code type issued by the mail transport.
		/// <para>In this example, DSN field is:<br />
		/// Diagnostic-Code: <b>smtp</b>; Permanent Failure: Other address status<br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000AA28 File Offset: 0x00009A28
		public string DiagnosticCodeType
		{
			get
			{
				return this.c.d("Diagnostic-Code");
			}
		}

		/// <summary>
		/// Gets the diagnostic code.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.DiagnosticCodeType" />
		/// </summary>
		/// <value>
		/// A string value with the diagnostic code from "Diagnostic-Code" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// When <see cref="P:MailBee.BounceMail.DsnRecipient.Action" /> is <see cref="F:MailBee.BounceMail.DsnAction.Failed" /> or
		/// <see cref="F:MailBee.BounceMail.DsnAction.Delayed" /> for the given recipient, this field contains
		/// the actual diagnostic code issued by the mail transport. Since such codes
		/// vary from one mail transport to another, the diagnostic-type subfield is
		/// needed to specify which type of diagnostic code is represented.
		/// <para>In this example, DSN field is:<br />
		/// Diagnostic-Code: smtp; <b>Permanent Failure: Other undefined Status</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000AA3A File Offset: 0x00009A3A
		public string DiagnosticCode
		{
			get
			{
				return this.c.a("Diagnostic-Code");
			}
		}

		/// <summary>
		/// Gets the string representation of the last attempt date of sending.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.LastAttemptDate" />
		/// </summary>
		/// <value>
		/// A string value with the datetime of the last attempt of sending (taken from "Last-Attempt-Date" DSN field),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field gives the date and time of the last attempt to relay, gateway,
		/// or deliver the message (whether successful or unsuccessful) by the Reporting MTA.
		/// This field can be an empty string.</para>
		/// <para>In this example, DSN field is:<br />
		/// Last-Attempt-Date: <b>Wed, 8 Feb 2010 21:01:10 +0000</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000AA4C File Offset: 0x00009A4C
		public string LastAttemptDateAsString
		{
			get
			{
				return this.c.b("Last-Attempt-Date");
			}
		}

		/// <summary>
		/// Gets the last attempt date of sending.
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.LastAttemptDateAsString" />
		/// </summary>
		/// <value>
		/// A <see cref="T:System.DateTime" /> value with the datetime of the last attempt of sending (taken from "Last-Attempt-Date" DSN field),
		/// or <see cref="F:System.DateTime.MinValue" /> if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field gives the date and time of the last attempt to relay, gateway,
		/// or deliver the message (whether successful or unsuccessful) by the Reporting MTA.</para>
		/// <para>In this example, DSN field is:<br />
		/// Last-Attempt-Date: <b>Wed, 8 Feb 2010 21:01:10 +0000</b><br />
		/// The return value will be defined from the text marked bold.</para>
		/// </remarks>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000AA5E File Offset: 0x00009A5E
		public DateTime LastAttemptDate
		{
			get
			{
				if (this.c.b("Last-Attempt-Date") == null)
				{
					return DateTime.MinValue;
				}
				return global::a.i.k.a(this.c.b("Last-Attempt-Date"), global::a.i.g.b);
			}
		}

		/// <summary>
		/// Gets the string representation of "will retry until date".
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.WillRetryUntil" />
		/// </summary>
		/// <value>
		/// A string value taken from "Will-Retry-Until" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>For DSNs of type "delayed", the <see cref="P:MailBee.BounceMail.DsnRecipient.WillRetryUntilAsString" /> field gives the date
		/// after which the Reporting MTA expects to abandon all attempts to deliver the message to
		/// that recipient. The <see cref="P:MailBee.BounceMail.DsnRecipient.WillRetryUntilAsString" /> field is optional for "delay"
		/// DSNs, and MUST NOT appear in other DSNs.</para>
		/// <para>In this example, DSN field is:<br />
		/// Last-Attempt-Date: <b>Wed, 8 Feb 2010 23:01:10 +0000</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000AA8E File Offset: 0x00009A8E
		public string WillRetryUntilAsString
		{
			get
			{
				return this.c.b("Will-Retry-Until");
			}
		}

		/// <summary>
		/// Gets the date of "will retry until date".
		/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.WillRetryUntilAsString" />
		/// </summary>
		/// <value>
		/// A <see cref="T:System.DateTime" /> taken from "Will-Retry-Until" DSN field,
		/// or <see cref="F:System.DateTime.MinValue" /> if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>For DSNs of type "delayed", the <see cref="P:MailBee.BounceMail.DsnRecipient.WillRetryUntil" /> field gives the date
		/// after which the Reporting MTA expects to abandon all attempts to deliver the message to
		/// that recipient. The <see cref="P:MailBee.BounceMail.DsnRecipient.WillRetryUntil" /> field is optional for "delay" DSNs,
		/// and MUST NOT appear in other DSNs.</para>
		/// <para>In this example, DSN field is:<br />
		/// Last-Attempt-Date: <b>Wed, 8 Feb 2010 21:01:10 +0000</b><br />
		/// The return value will be defined from the text marked bold.</para>
		/// </remarks>
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000AAA0 File Offset: 0x00009AA0
		public DateTime WillRetryUntil
		{
			get
			{
				if (this.c.b("Will-Retry-Until") == null)
				{
					return DateTime.MinValue;
				}
				return global::a.i.k.a(this.c.b("Will-Retry-Until"), global::a.i.g.b);
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000AAD0 File Offset: 0x00009AD0
		internal DsnRecipient(DsnAttachment A_0, string A_1)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = new global::a.k.e();
			foreach (string text in Regex.Split(A_1.Replace("\r\n", "\n"), "\n"))
			{
				if (text != string.Empty)
				{
					string[] array2 = text.Split(new char[] { ':' }, 2);
					if (array2.Length == 2)
					{
						this.c.a(array2[0], array2[1]);
					}
				}
			}
			if (this.c.b("Action") != null)
			{
				string text2 = this.c.b("Action").ToLower();
				if (!(text2 == "failed"))
				{
					if (!(text2 == "delayed"))
					{
						if (!(text2 == "delivered"))
						{
							if (!(text2 == "relayed"))
							{
								if (!(text2 == "expanded"))
								{
									this.d = DsnAction.Unknown;
								}
								else
								{
									this.d = DsnAction.Expanded;
								}
							}
							else
							{
								this.d = DsnAction.Relayed;
							}
						}
						else
						{
							this.d = DsnAction.Delivered;
						}
					}
					else
					{
						this.d = DsnAction.Delayed;
					}
				}
				else
				{
					this.d = DsnAction.Failed;
				}
			}
			else
			{
				this.d = DsnAction.Unknown;
			}
			if (this.c.b("Disposition") != null && (this.c.b("Disposition").IndexOf("displayed") != -1 || this.c.b("Disposition").IndexOf("MDN-sent-automatically") != -1))
			{
				this.d = DsnAction.Delivered;
			}
		}

		/// <summary>
		/// Returns all DSN fields as a string.
		/// </summary>
		/// <returns>
		/// A string containing the DSN recipient info as it appears in the DSN source.
		/// </returns>
		// Token: 0x0600041F RID: 1055 RVA: 0x0000AC64 File Offset: 0x00009C64
		public override string ToString()
		{
			return this.b;
		}

		// Token: 0x040001C7 RID: 455
		private DsnAttachment a;

		// Token: 0x040001C8 RID: 456
		private string b;

		// Token: 0x040001C9 RID: 457
		private global::a.k.e c;

		// Token: 0x040001CA RID: 458
		private DsnAction d;

		// Token: 0x040001CB RID: 459
		private bool e;

		// Token: 0x040001CC RID: 460
		private const string f = "Original-Recipient";

		// Token: 0x040001CD RID: 461
		private const string g = "Final-Recipient";

		// Token: 0x040001CE RID: 462
		private const string h = "Action";

		// Token: 0x040001CF RID: 463
		private const string i = "Status";

		// Token: 0x040001D0 RID: 464
		private const string j = "RemoteMTA";

		// Token: 0x040001D1 RID: 465
		private const string k = "Diagnostic-Code";

		// Token: 0x040001D2 RID: 466
		private const string l = "Last-Attempt-Date";

		// Token: 0x040001D3 RID: 467
		private const string m = "Will-Retry-Until";

		// Token: 0x040001D4 RID: 468
		private const string n = "Disposition";
	}
}
