using System;
using System.Globalization;
using System.Text.RegularExpressions;
using a.i;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for examining a time stamp representing a moment when the message
	/// was received by a mail gateway or a mail server.
	/// <seealso cref="T:MailBee.Mime.TimeStampCollection" />
	/// </summary>
	/// <remarks>
	/// <para>When a mail message gets sent, it passes through one or more mail servers (gateways) during the delivery.
	/// Each mail server usually alters the message by adding a new Received header which contains the information about this server
	/// and time stamp of the moment when the message passed through this server. <see cref="T:MailBee.Mime.TimeStamp" />
	/// class represents the information extracted from a single Received header during parsing the message.</para>
	/// <para>All <see cref="T:MailBee.Mime.TimeStamp" /> objects are stored in <see cref="T:MailBee.Mime.TimeStampCollection" /> which represents
	/// all Received headers of the message. You can access this collection using <see cref="P:MailBee.Mime.MailMessage.TimeStamps" /> property.</para>
	/// <para>The first <see cref="T:MailBee.Mime.TimeStamp" /> object in the collection usually represents the moment when the message was received
	/// by the destination mail server. MailBee uses this <see cref="T:MailBee.Mime.TimeStamp" /> object to obtain <see cref="P:MailBee.Mime.MailMessage.DateReceived" /> value.</para>
	/// <note>Some mail servers do not add Received headers. Thus, no time stamps will be available to the application. In this case, the only way to
	/// obtain the date when the message was received is to get <see cref="T:MailBee.ImapMail.Envelope" /> of the message using IMAP and get the date from
	/// <see cref="P:MailBee.ImapMail.Envelope.DateReceived" /> property. Also, even if Received header itself is available, some of its fields may be missing.</note>
	/// </remarks>
	/// <example>This sample loads the message from .EML file and displays all the values extracted from the time stamps of this message.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class)
	/// MailMessage msg = new MailMessage();
	/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
	/// foreach (TimeStamp ts in msg.TimeStamps)
	/// {
	/// 	Console.WriteLine(string.Format("Bias: {0}\r\nBy: {1}\r\nDate: {2}\r\nDateAsString: {3}\r\nFor: {4}\r\nFrom: {5}\r\nID: {6}\r\nWith: {7}",
	/// 		ts.Bias, ts.By, ts.Date.ToString(), ts.DateAsString, ts.For, ts.From, ts.ID, ts.With));
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.Mime
	///
	/// ' The actual code (put it into a method of your class)
	/// Dim msg As New MailMessage
	/// msg.LoadMessage("C:\Docs\TestMail.eml")
	/// For Each ts As TimeStamp In msg.TimeStamps
	/// 	Console.WriteLine(String.Format("Bias: {0}\r\nBy: {1}\r\nDate: {2}\r\nDateAsString: {3}\r\nFor: {4}\r\nFrom: {5}\r\nID: {6}\r\nWith: {7}", _
	/// 		ts.Bias, ts.By, ts.Date.ToString(), ts.DateAsString, ts.For, ts.From, ts.ID, ts.With))
	/// Next
	/// </code>
	/// </example>
	// Token: 0x0200056B RID: 1387
	public class TimeStamp
	{
		// Token: 0x06002E15 RID: 11797 RVA: 0x000DE0D8 File Offset: 0x000DD0D8
		internal TimeStamp()
		{
		}

		/// <summary>
		/// Gets the time offset in hours.
		/// </summary>
		/// <value>
		/// An integer number representing the timezone offset in hours.
		/// </value>
		/// <remarks>
		/// <para>For instance, for <i>Sat, 25 Dec 2004 09:59:47 -0500</i> date,
		/// the time offset is <i>-0500</i> and this property will return <i>-5</i> value.</para>
		/// <para>If the timezone contains not only hours but minutes as well (such as <i>-0530</i>),
		/// this property will still return <i>-5</i>. You can get the original timezone value from
		/// <see cref="P:MailBee.Mime.TimeStamp.DateAsString" /> property if you need to precisely handle timezone offset values.
		/// Anyway, <see cref="P:MailBee.Mime.TimeStamp.Date" /> property will always return the correct date (if the <see cref="P:MailBee.Mime.TimeStamp.DateAsString" />
		/// itself if correct).
		/// </para>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> topic.
		/// </example>
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x000DE12D File Offset: 0x000DD12D
		public int Bias
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the name of the domain which received the message and added the time stamp.
		/// </summary>
		/// <value>
		/// A string containing the domain name taken from <i>By</i> field of the Received header, or an empty string if not available.
		/// </value>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> topic.
		/// </example>
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x000DE135 File Offset: 0x000DD135
		public string By
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the date and time when the message was received by the mail server.
		/// <seealso cref="P:MailBee.Mime.TimeStamp.DateAsString" />
		/// </summary>
		/// <value>The date and time when the message was received by the mail server.</value>
		/// <exception cref="T:MailBee.MailBeeDateParsingException">A date parsing error occurred.</exception>
		/// <remarks>
		/// To get this date as a string, use <see cref="P:MailBee.Mime.TimeStamp.DateAsString" /> property. <see cref="P:MailBee.Mime.TimeStamp.Date" /> property
		/// simply parses <see cref="P:MailBee.Mime.TimeStamp.DateAsString" /> value and returns it as <see cref="T:System.DateTime" />.
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> class overview.
		/// </example>
		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x000DE140 File Offset: 0x000DD140
		public DateTime Date
		{
			get
			{
				g g = global::a.i.g.a;
				if (this.i != null && this.i.ParentCollection != null && this.i.ParentCollection.MimePart != null && this.i.ParentCollection.MimePart.ParentMessage != null && this.i.ParentCollection.MimePart.ParentMessage.Parser != null && this.i.ParentCollection.MimePart.ParentMessage.Parser.DatesAsUtc)
				{
					g = global::a.i.g.b;
				}
				return k.a(this.c, g);
			}
		}

		/// <summary>
		/// Gets the string containing the date and time when the message was received by the mail server.
		/// <seealso cref="P:MailBee.Mime.TimeStamp.Date" />
		/// </summary>
		/// <value>A string containing the date and time when the message was received by the mail server.</value>
		/// <remarks>
		/// <para>This value is returned in the same format as it is specified in the Received header itself (e.g. <i>Sat, 4 Dec 2004 09:59:47 -0500</i>).</para>
		/// <para>You can use <see cref="P:MailBee.Mime.TimeStamp.Date" /> property to get this date as <see cref="T:System.DateTime" />.</para>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> topic.
		/// </example>
		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06002E19 RID: 11801 RVA: 0x000DE1D8 File Offset: 0x000DD1D8
		public string DateAsString
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the e-mail address of the recipient as a string.
		/// </summary>
		/// <value>
		/// A string containing the e-mail address of the intended recipient of the message, or an empty string if the recipient is not
		/// specified in the Received header.
		/// </value>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> topic.
		/// </example>
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x000DE1E0 File Offset: 0x000DD1E0
		public string For
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the name and/or IP address of the source host from which the message was sent.
		/// </summary>
		/// <value>
		/// Contains the sender's mail server domain name and/or IP address as specified in the Received header, or an empty string
		/// if <i>from</i> field is missing in the Received header.
		/// </value>
		/// <remarks>
		/// <para>Typical examples of this property value: <i>mail.domain.com ([1.2.3.4])</i>,
		/// <i>MYSERVER (mail.domain.com [1.2.3.4])</i>, etc. There is no strict format for this value.</para>
		/// <para>This value does not necessarily denote the original host which sent this message. Instead, it contains the name
		/// of the host which delivered the message to the host which added this time stamp to the message. If the delivery chain
		/// consists of many servers, <see cref="P:MailBee.Mime.TimeStamp.From" /> server simply denotes the previous link in the chain.</para>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> topic.
		/// </example>
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x000DE1E8 File Offset: 0x000DD1E8
		public string From
		{
			get
			{
				return this.e;
			}
		}

		/// <summary>
		/// Gets the IPv4 address extracted from From part of the timestamp.
		/// </summary>
		/// <value>The first occurrence of IPv4 address in <see cref="P:MailBee.Mime.TimeStamp.From" /> string, or an empty string if not available.</value>
		/// <remarks>
		/// If the entire Received timestamp is like this
		/// <c>Received: from SMTPS01 (11.66.222.111) by HUB1.domain.com (10.20.30.40) with Microsoft SMTP Server id 12.34.46.57; Wed, 6 Apr 2016 16:44:13 +0530</c>,
		/// this property will return <c>11.66.222.111</c>.</remarks>
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x000DE1F0 File Offset: 0x000DD1F0
		public string IP
		{
			get
			{
				if (this.f == null)
				{
					if (this.e != null && this.e != string.Empty)
					{
						this.f = TimeStamp.a(this.e);
					}
					if (this.f == null)
					{
						this.f = string.Empty;
					}
				}
				return this.f;
			}
		}

		/// <summary>
		/// Gets the unique message identifier assigned by the mail server.
		/// </summary>
		/// <value>
		/// A string containing the unique message identifier assigned by the mail server, or an empty string if <i>id</i>
		/// field is missing in the Received header.
		/// </value>
		/// <remarks>This value is neither <see cref="P:MailBee.Mime.MailMessage.MessageID" /> nor Unique-ID assigned by the destination mail server
		/// to the message when it gets added into the mailbox. Also, if the message contains multiple Received headers, their
		/// <see cref="P:MailBee.Mime.TimeStamp.ID" /> values are usually different.</remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> topic.
		/// </example>
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x000DE249 File Offset: 0x000DD249
		public string ID
		{
			get
			{
				return this.g;
			}
		}

		/// <summary>
		/// Gets the name of the protocol or service which was used to transmit the message.
		/// </summary>
		/// <value>
		/// A string containing the name of the mail transmitting protocol or service, or an empty string if
		/// <i>with</i> field is missing in the Received header.
		/// </value>
		/// <remarks>Typical examples of this property value: <i>SMTP</i>, <i>HTTP</i>, <i>MyMailServer ESMTP</i>, etc.</remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> topic.
		/// </example>
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x000DE251 File Offset: 0x000DD251
		public string With
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x000DE25C File Offset: 0x000DD25C
		internal static TimeStamp a(string A_0, Header A_1)
		{
			TimeStamp timeStamp = new TimeStamp();
			timeStamp.i = A_1;
			char[] array = new char[] { ' ', '\t', '\r', '\n', ';' };
			Match match = m.a.a.Match(A_0);
			if (match.Groups["date"].Value.Length > 0)
			{
				timeStamp.c = match.Groups["date"].Value.Trim(array);
				A_0 = A_0.Substring(0, match.Groups["date"].Index) + A_0.Substring(match.Groups["date"].Index + match.Groups["date"].Length);
			}
			string[] array2 = m.a.b.Split(A_0);
			for (int i = 0; i < array2.Length - 1; i++)
			{
				string text = array2[i].Trim();
				if (text.Length != 0)
				{
					string text2 = text.ToLower();
					string text3 = array2[i + 1].Trim(array);
					if (text2.StartsWith("("))
					{
						text2 = text2.Substring(1);
						if (text3.EndsWith(")"))
						{
							text3 = text3.Substring(0, text3.Length - 1);
						}
					}
					if (!(text2 == "from"))
					{
						if (!(text2 == "by"))
						{
							if (!(text2 == "via"))
							{
								if (!(text2 == "with"))
								{
									if (!(text2 == "id"))
									{
										if (text2 == "for")
										{
											timeStamp.d = text3;
										}
									}
									else
									{
										timeStamp.g = text3;
									}
								}
								else
								{
									timeStamp.h = text3;
								}
							}
						}
						else
						{
							timeStamp.b = text3;
						}
					}
					else
					{
						timeStamp.e = text3;
					}
				}
			}
			match = m.a.c.Match(timeStamp.c);
			if (match.Success)
			{
				try
				{
					timeStamp.a = int.Parse(match.Value.Remove(3, 2), CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
			}
			return timeStamp;
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x000DE488 File Offset: 0x000DD488
		internal static string a(string A_0)
		{
			Match match = new Regex("\\b\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\b", RegexOptions.Compiled | RegexOptions.Singleline).Match(A_0);
			if (match != null)
			{
				return match.Value;
			}
			return null;
		}

		// Token: 0x04001FB3 RID: 8115
		private int a;

		// Token: 0x04001FB4 RID: 8116
		private string b = string.Empty;

		// Token: 0x04001FB5 RID: 8117
		private string c = string.Empty;

		// Token: 0x04001FB6 RID: 8118
		private string d = string.Empty;

		// Token: 0x04001FB7 RID: 8119
		private string e = string.Empty;

		// Token: 0x04001FB8 RID: 8120
		private string f;

		// Token: 0x04001FB9 RID: 8121
		private string g = string.Empty;

		// Token: 0x04001FBA RID: 8122
		private string h = string.Empty;

		// Token: 0x04001FBB RID: 8123
		private Header i;
	}
}
