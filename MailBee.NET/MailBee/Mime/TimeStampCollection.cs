using System;
using System.Collections;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for examining the collection of <see cref="T:MailBee.Mime.TimeStamp" /> objects.
	/// <seealso cref="P:MailBee.Mime.MailMessage.TimeStamps" />
	/// <seealso cref="T:MailBee.Mime.TimeStamp" />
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
	/// <para>Because <see cref="T:MailBee.Mime.TimeStampCollection" /> object contains all the time stamps associated with the message,
	/// you can easily find out the full route of the message from its sender to its recipient, determine
	/// if there had been any delays during the delivery, etc.</para>
	/// </remarks>
	/// <example>This sample loads the message from .EML file and, for each of the time stamps, displays the information (if available)
	/// about the host which sent or relayed this message.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class).
	/// MailMessage msg = new MailMessage();
	/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
	/// foreach (TimeStamp ts in msg.TimeStamps)
	/// {
	/// 	Console.WriteLine(ts.From);
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.Mime
	///
	/// ' The actual code (put it into a method of your class).
	/// Dim msg As New MailMessage
	/// msg.LoadMessage("C:\Docs\TestMail.eml")
	/// For Each ts As TimeStamp In msg.TimeStamps
	/// 	Console.WriteLine(ts.From)
	/// Next
	/// </code>
	/// </example>
	// Token: 0x0200056C RID: 1388
	public class TimeStampCollection : CollectionBase
	{
		// Token: 0x06002E21 RID: 11809 RVA: 0x000DE4B3 File Offset: 0x000DD4B3
		internal TimeStampCollection()
		{
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x000DE4BB File Offset: 0x000DD4BB
		internal void a(TimeStamp A_0)
		{
			base.List.Add(A_0);
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.Mime.TimeStamp" /> object at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index of the <see cref="T:MailBee.Mime.TimeStamp" /> object in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.Mime.TimeStamp" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x170005A8 RID: 1448
		public TimeStamp this[int index]
		{
			get
			{
				return (TimeStamp)base.List[index];
			}
		}
	}
}
