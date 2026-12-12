using System;
using System.Collections.Specialized;
using System.Text;
using System.Text.RegularExpressions;
using a;
using a.i;
using a.k;
using MailBee.Mime;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Represents a Delivery Status Notification attachment in RFC 1894 format.
	/// <seealso cref="T:MailBee.BounceMail.DsnRecipient" />
	/// </summary>
	/// <remarks>
	/// <para>Although there is no single standard for Delivery Status Notification (DSN),
	/// the format described in RFC 1894 is the most popular. Also, many bounced messages of proprietary
	/// formats include RFC 1894 DSN as attachment. This means a bounced message can contain
	/// duplicated information: in the main body and in RFC 1894 DSN attachment.</para>
	/// <para>Thus, a DSN message may include or not include DSN attachment. <see cref="T:MailBee.BounceMail.DsnAttachment" /> object
	/// deals with DSN attachments only.</para>
	/// <para>In most cases, there is no need to create <see cref="T:MailBee.BounceMail.DsnAttachment" /> directly. You can use <see cref="M:MailBee.BounceMail.DeliveryStatusParser.Process(MailBee.Mime.MailMessage)" /> method
	/// and examine each <see cref="T:MailBee.BounceMail.RecipientStatus" /> of <see cref="P:MailBee.BounceMail.Result.Recipients" /> collection of the returned <see cref="T:MailBee.BounceMail.Result" /> object.</para>
	/// <para><see cref="T:MailBee.BounceMail.RecipientStatus" /> object provides <see cref="P:MailBee.BounceMail.RecipientStatus.DsnInfo" /> property which returns <see cref="T:MailBee.BounceMail.DsnAttachment" /> object
	/// (if the message includes a DSN attachment). For instance, you can use it to get <see cref="P:MailBee.BounceMail.DsnAttachment.OriginalEnvelopeID" /> of the message.</para>
	/// <para>You may, however, need to create <see cref="T:MailBee.BounceMail.DsnAttachment" /> object manually
	/// if you got RFC 1894 DSN data from another source, not from <see cref="T:MailBee.Mime.MailMessage" /> object.</para>
	/// <para>The most important properties are <see cref="P:MailBee.BounceMail.DsnAttachment.Recipients" /> (which contains delivery status
	/// and other details for each recipient listed in the DSN) and <see cref="P:MailBee.BounceMail.DsnAttachment.Items" /> which provides
	/// direct access to all fields of the DSN.</para>
	/// </remarks>
	/// <example>
	/// This sample converts a <see cref="T:MailBee.Mime.MimePart" /> into <see cref="T:MailBee.BounceMail.DsnAttachment" /> object
	/// and displays some of its properties. For brevity, we assume <see cref="T:MailBee.Mime.MimePart" /> object
	/// is already available to the application. For instance, you can create it from byte array using
	/// <see cref="M:MailBee.Mime.MimePart.Parse(System.Byte[])" /> method.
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
	/// 		// Assume that MimePart object is already set.
	/// 		MimePart part = ...;
	///
	/// 		DsnAttachment dsnAttach = new DsnAttachment(new Attachment(part), null);
	///
	/// 		Console.WriteLine("------------------ DSN attachment as text ------------------");
	/// 		Console.WriteLine(dsnAttach.ToString());
	/// 		Console.WriteLine("--------------- DSN headers as StringDictionary ------------");
	/// 		foreach (string key in dsnAttach.Items.Keys)
	/// 		{
	/// 			Console.WriteLine("DSN item: {0} = {1}", key, dsnAttach.Items[key]);
	/// 		}
	/// 		Console.WriteLine("------------------------------------------------------------");
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import these namespaces at the top of your code.
	/// Imports System
	/// Imports System.IO
	/// Imports MailBee.Mime
	/// Imports MailBee.BounceMail
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args() As String)
	/// 		' Assume that MimePart object is already set.
	/// 		Dim part As MimePart = ...
	///
	/// 		Dim dsnAttach As DsnAttachment = New DsnAttachment(New Attachment(part), Nothing)
	///
	/// 		Console.WriteLine("------------------ DSN attachment as text ------------------")
	/// 		Console.WriteLine(dsnAttach.ToString())
	/// 		Console.WriteLine("--------------- DSN headers as StringDictionary ------------")
	/// 		For Each key As String In dsnAttach.Items.Keys
	/// 			Console.WriteLine("Dsn item: {0} = {1}", key, dsnAttach.Items(key))
	/// 		Next
	/// 		Console.WriteLine("------------------------------------------------------------")
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x0200007A RID: 122
	public class DsnAttachment
	{
		/// <summary>
		/// Gets the list of all fields in the DSN attachment.
		/// </summary>
		/// <value>
		/// The key-value string collection of all the fields in the DSN attachment.
		/// </value>
		/// <remarks>This collection is alternative to other properties of <see cref="T:MailBee.BounceMail.DsnAttachment" /> class.
		/// Other properties (like <see cref="P:MailBee.BounceMail.DsnAttachment.ArrivalDate" />) return the corresponding value in parsed form.
		/// <see cref="P:MailBee.BounceMail.DsnAttachment.Items" /> property provides access to all the fields as they are specified in the DSN source.
		/// It can also be used to extract those values which are not available through other properties
		/// (for instance, vendor-specific properties which are not defined by RFC 1894).</remarks>
		/// <example>
		/// This code sample shows how to operate with parsed DSN data.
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
		/// 		// Load DSN templates database from file.
		/// 		DeliveryStatusParser parser = new DeliveryStatusParser(@"C:\Temp\BounceDatabase\all.xml", true);
		///
		/// 		string[] files = Directory.GetFiles(@"C:\Temp\IncomingMail", "*.eml");
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Process all .EML files in the folder.
		/// 		foreach (string file in files)
		/// 		{
		/// 			msg.LoadMessage(file);
		/// 			Result result = parser.Process(msg);
		///
		/// 			Console.WriteLine("\r\nProcessed e-mail: " + file);
		///
		/// 			if (result == null || result.DsnStructure == null)
		/// 			{
		/// 				Console.WriteLine("------------------------------------------------------");
		/// 				Console.WriteLine("This message doesn't have DSN message part.");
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
		/// 		' Load DSN templates database from file.
		/// 		Dim parser As DeliveryStatusParser = New DeliveryStatusParser("C:\Temp\BounceDatabase\all.xml", True)
		///
		/// 		Dim files() As String = Directory.GetFiles("C:\Temp\IncomingMail", "*.eml")
		/// 		Dim msg As MailMessage = New MailMessage
		///
		/// 		' Process all .EML files in the folder.
		/// 		For Each file As String In files
		/// 			msg.LoadMessage(file)
		/// 			Dim result As Result = parser.Process(msg)
		///
		/// 			Console.WriteLine(ControlChars.CrLf &amp; "Processed e-mail: " &amp; file)
		///
		/// 			If result Is Nothing Or result.DsnStructure Is Nothing Then
		/// 				Console.WriteLine("------------------------------------------------------")
		/// 				Console.WriteLine("This message doesn't have DSN message part.")
		/// 				Console.WriteLine("------------------------------------------------------")
		/// 			Else
		/// 				Console.WriteLine("------------------ DSN part as text ------------------")
		/// 				Console.WriteLine(result.DsnStructure.ToString())
		/// 				Console.WriteLine("------------- DSN header as StringDictionary ---------")
		/// 				For Each key As String In result.DsnStructure.Items.Keys
		/// 					Console.WriteLine("DSN item: {0} = {1}", key, result.DsnStructure.Items(key))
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
		/// 							Console.WriteLine("DSN subpart item: {0} = {1}", key, res.DsnInfo.Items(key))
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
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000A6B7 File Offset: 0x000096B7
		public StringDictionary Items
		{
			get
			{
				return this.c.b();
			}
		}

		/// <summary>
		/// Gets the list of the delivery statuses of the original e-mail message
		/// to its recipients.
		/// </summary>
		/// <value>
		/// The list containing the delivery status details of the original e-mail message
		/// to those of its recipients which have been handled by the mail server
		/// which sent this DSN e-mail.
		/// </value>
		/// <remarks>
		/// <para>The returned collection contains the delivery status, the e-mail address and other details
		/// for the recipients of the original e-mail message. The original e-mail message is a message
		/// for which this DSN was issued upon delivery (or not delivery) by the mail server which sent this DSN e-mail.</para>
		/// <note>The returned collection does not necessarily contain all the recipients of the original message.
		/// If the message is addressed to e-mail addresses at different domains (i.e. <i>user@domain1.com</i> and
		/// <i>user@domain2.com</i>), their destination mail servers may be different. Thus, each of these servers can
		/// send its own DSN regarding the delivery to the recipient belonging to its own domain.</note>
		/// </remarks>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000A6C4 File Offset: 0x000096C4
		public DsnRecipientCollection Recipients
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the original envelope ID.
		/// </summary>
		/// <value>
		/// A string containing the original envelope ID taken from "Original-Envelope-Id" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field contains an "envelope identifier" which uniquely
		/// identifies the transaction during which the message was submitted by sender.
		/// When sending the original e-mail message, you can specify this ID using
		/// <see cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.TrackingID">Smtp.DeliveryNotification.TrackingID</see> property
		/// (the sending mail server, however, must support DSN extension).</para>
		/// <para>In this example, DSN field is:<br />
		/// Original-Envelope-Id: <b>A406980DD7D140DCAD796DDCE62EF673.MAI@afterlogic.com</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000A6CC File Offset: 0x000096CC
		public string OriginalEnvelopeID
		{
			get
			{
				if (this.c.b("Original-Envelope-Id") != null)
				{
					return this.c.b("Original-Envelope-Id");
				}
				if (this.d.Count > 0)
				{
					return this.d[0].Items["Original-Message-ID"];
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the reporting MTA type.
		/// <seealso cref="P:MailBee.BounceMail.DsnAttachment.ReportingMtaName" />
		/// </summary>
		/// <value>
		/// A string representaion of the message transfer agent type from "Reporting-MTA" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>Reporting MTA is the one which is reporting the results
		/// of delivery attempts described in this DSN. Usually, it's either the destination mail server
		/// (the SMTP MX server which accepts mail for the domain of the recipient e-mail address)
		/// or the sending e-mail server if the destination mail server could not be contacted
		/// (for instance, the recipient domain is invalid).</para>
		/// <para>In this example, DSN field is:<br />
		/// Reporting-MTA: <b>dns</b>; host.home.local<br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000A727 File Offset: 0x00009727
		public string ReportingMtaType
		{
			get
			{
				return this.c.d("Reporting-MTA");
			}
		}

		/// <summary>
		/// Gets the reporting MTA name.
		/// <seealso cref="P:MailBee.BounceMail.DsnAttachment.ReportingMtaType" />
		/// </summary>
		/// <value>
		/// A string representaion of the message transfer agent name from "Reporting-MTA" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>Reporting MTA is the one which is reporting the results
		/// of delivery attempts described in this DSN. See <see cref="P:MailBee.BounceMail.DsnAttachment.ReportingMtaType" /> topic for details.</para>
		/// <para>In this example, DSN field is:<br />
		/// Reporting-MTA: dns; <b>host.home.local</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000A739 File Offset: 0x00009739
		public string ReportingMtaName
		{
			get
			{
				return this.c.a("Reporting-MTA");
			}
		}

		/// <summary>
		/// Gets the DSN gateway type.
		/// <seealso cref="P:MailBee.BounceMail.DsnAttachment.DsnGatewayName" />
		/// </summary>
		/// <value>
		/// A string representaion of the message gateway type from "DSN-Gateway" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field indicates the type of the gateway
		/// or MTA which translated a foreign (non-Internet) delivery status
		/// notification into this DSN.  This field MUST appear in any DSN which
		/// was translated by a gateway from a foreign system into DSN format,
		/// and MUST NOT appear otherwise.</para>
		/// <para>In this example, DSN field is:<br />
		/// DSN-Gateway: <b>dns</b>; gateway.home.local<br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000A74B File Offset: 0x0000974B
		public string DsnGatewayType
		{
			get
			{
				return this.c.d("DSN-Gateway");
			}
		}

		/// <summary>
		/// Gets the DSN gateway name.
		/// <seealso cref="P:MailBee.BounceMail.DsnAttachment.DsnGatewayType" />
		/// </summary>
		/// <value>
		/// A string representaion of the message gateway name from "DSN-Gateway" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field indicates the name of the gateway
		/// or MTA which translated a foreign (non-Internet) delivery status
		/// notification into this DSN.  This field MUST appear in any DSN which
		/// was translated by a gateway from a foreign system into DSN format,
		/// and MUST NOT appear otherwise.</para>
		/// <para>In this example, DSN field is:<br />
		/// DSN-Gateway: dns; <b>gateway.home.local</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000A75D File Offset: 0x0000975D
		public string DsnGatewayName
		{
			get
			{
				return this.c.a("DSN-Gateway");
			}
		}

		/// <summary>
		/// Gets the type of the MTA from which the message was received.
		/// <seealso cref="P:MailBee.BounceMail.DsnAttachment.ReceivedFromMtaName" />
		/// </summary>
		/// <value>
		/// A string representaion of the message transfer agent type from "Received-From-MTA" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>The Received-From MTA is the MTA from which the Reporting MTA received the
		/// message, and accepted responsibility for delivery of the message.</para>
		/// <para>In this example, DSN field is:<br />
		/// Received-From-MTA: <b>dns</b>; host.home.local<br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000A76F File Offset: 0x0000976F
		public string ReceivedFromMtaType
		{
			get
			{
				return this.c.d("Received-From-MTA");
			}
		}

		/// <summary>
		/// Gets the name of the MTA from which the message was received.
		/// <seealso cref="P:MailBee.BounceMail.DsnAttachment.ReceivedFromMtaType" />
		/// </summary>
		/// <value>
		/// A string representaion of the message transfer agent name from "Received-From-MTA" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>The Received-From MTA is the MTA from which the Reporting MTA received the
		/// message, and accepted responsibility for delivery of the message.</para>
		/// <para>In this example, DSN field is:<br />
		/// Received-From-MTA: dns; <b>host.home.local</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000A781 File Offset: 0x00009781
		public string ReceivedFromMtaName
		{
			get
			{
				return this.c.a("Received-From-MTA");
			}
		}

		/// <summary>
		/// Gets the message arrival date as string.
		/// <seealso cref="P:MailBee.BounceMail.DsnAttachment.ArrivalDate" />
		/// </summary>
		/// <value>
		/// A string value of the message arrival moment from "Arrival-Date" DSN field,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field contains string with the date and time at which the message
		/// arrived at the Reporting MTA.</para>
		/// <para>In this example, DSN field is:<br />
		/// Arrival-Date: <b>Wed, 8 Feb 2010 20:01:10 +0000</b><br />
		/// The return value is marked bold.</para>
		/// </remarks>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000A793 File Offset: 0x00009793
		public string ArrivalDateAsString
		{
			get
			{
				return this.c.b("Arrival-Date");
			}
		}

		/// <summary>
		/// Gets the message arrival date.
		/// <seealso cref="P:MailBee.BounceMail.DsnAttachment.ArrivalDateAsString" />
		/// </summary>
		/// <value>
		/// A <see cref="T:System.DateTime" /> value of the message arrival moment from "Arrival-Date" DSN field,
		/// or <see cref="F:System.DateTime.MinValue" /> if no such field contained in the DSN.
		/// </value>
		/// <remarks>
		/// <para>This field indicates the date and time at which the message arrived at the
		/// Reporting MTA.</para>
		/// <para>In this example, DSN field is:<br />
		/// Arrival-Date: <b>Wed, 8 Feb 2010 20:01:10 +0000</b><br />
		/// The return value will be defined from the text marked bold.</para>
		/// </remarks>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000A7A5 File Offset: 0x000097A5
		public DateTime ArrivalDate
		{
			get
			{
				if (this.c.b("Arrival-Date") == null)
				{
					return DateTime.MinValue;
				}
				return global::a.i.k.a(this.c.b("Arrival-Date").Trim(), global::a.i.g.b);
			}
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:MailBee.BounceMail.DsnAttachment" /> class from the specified
		/// attachment.
		/// </summary>
		/// <param name="dsnAttach">The attachment containing DSN data.</param>
		/// <param name="enc">The encoding to use for decoding the attachment data from bytes to strings.
		/// If a null reference (<b>Nothing</b> in Visual Basic), the encoding will be determined from
		/// the attachment header (<see cref="P:MailBee.Mime.MimePart.Charset">Attachment.AsMimePart.Charset</see>).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="dsnAttach" /> is a null reference or its Content-Type is not "message/delivery-status" (not a DSN).</exception>
		/// <remarks>This constructor is useful if you need to create <see cref="T:MailBee.BounceMail.DsnAttachment" /> object
		/// from arbitrary data, not from <see cref="T:MailBee.Mime.MailMessage" /> object. See <see cref="T:MailBee.BounceMail.DsnAttachment" />
		/// class description for details.</remarks>
		// Token: 0x0600040B RID: 1035 RVA: 0x0000A7DC File Offset: 0x000097DC
		public DsnAttachment(Attachment dsnAttach, Encoding enc)
		{
			if (dsnAttach == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (enc == null)
			{
				enc = bb.a(dsnAttach.AsMimePart.Charset);
			}
			if (dsnAttach.ContentType == null || (dsnAttach.ContentType.ToLower() != "message/delivery-status" && dsnAttach.ContentType.ToLower() != "message/disposition-notification"))
			{
				throw new MailBeeInvalidArgumentException(20);
			}
			this.a = dsnAttach;
			this.b = enc;
			this.c = new global::a.k.e();
			this.d = new DsnRecipientCollection();
			string[] array = Regex.Split(Regex.Replace(Regex.Replace(bb.d(this.ToString()), "\r\n +", " "), "\r\n\t+", ""), "\r\n\r\n");
			if (array[0].IndexOf("Reporting-MTA:") != -1 && array[0].IndexOf("Action:") == -1)
			{
				foreach (string text in Regex.Split(array[0], "\r\n"))
				{
					if (text != string.Empty)
					{
						string[] array3 = text.Split(new char[] { ':' }, 2);
						if (array3.Length == 2)
						{
							this.c.a(array3[0], array3[1]);
						}
					}
				}
			}
			for (int j = ((this.c.a() == 0) ? 0 : 1); j < array.Length; j++)
			{
				if (array[j].Trim() != string.Empty)
				{
					this.d.a(new DsnRecipient(this, array[j]));
				}
			}
		}

		/// <summary>
		/// Returns the DSN attachment contents as a string.
		/// </summary>
		/// <returns>
		/// A string containing the DSN attachment body.
		/// </returns>
		// Token: 0x0600040C RID: 1036 RVA: 0x0000A96C File Offset: 0x0000996C
		public override string ToString()
		{
			return this.b.GetString(this.a.GetData());
		}

		// Token: 0x040001B6 RID: 438
		private Attachment a;

		// Token: 0x040001B7 RID: 439
		private Encoding b;

		// Token: 0x040001B8 RID: 440
		private global::a.k.e c;

		// Token: 0x040001B9 RID: 441
		private DsnRecipientCollection d;

		// Token: 0x040001BA RID: 442
		private const string e = "Original-Envelope-Id";

		// Token: 0x040001BB RID: 443
		private const string f = "Original-Message-ID";

		// Token: 0x040001BC RID: 444
		private const string g = "Reporting-MTA";

		// Token: 0x040001BD RID: 445
		private const string h = "DSN-Gateway";

		// Token: 0x040001BE RID: 446
		private const string i = "Received-From-MTA";

		// Token: 0x040001BF RID: 447
		private const string j = "Arrival-Date";
	}
}
