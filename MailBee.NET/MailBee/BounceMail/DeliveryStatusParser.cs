using System;
using a.k;
using MailBee.Mime;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Provides a method for examining e-mail messages for delivery or non-delivery notifications.
	/// </summary>
	/// <remarks>
	/// <para>This is the main class in the namespace. It provides facilities for extracting DSN information from e-mails.</para>
	/// <note>This class is not supported in .NET Core and UWP apps yet.</note>
	/// <para>The delivery status notification (DSN) is a reply from the recipient's mail software to the original message sender.
	/// This reply contains the mail delivery status of the original message: delivered successfully or bounced (failed,
	/// temporary undelivered, virus found or message treated as SPAM, etc).</para>
	/// <para>Typical usage of this class if for mass mailing: you can easily detect e-mail addresses
	/// which could not receive e-mails and remove such addresses from your database to prevent
	/// further sending to these addresses. You can also track delivery (or non-deivery) of important e-mails.</para>
	/// <para>To test whether the e-mail message is a delivery notification and examine its details, use
	/// <see cref="M:MailBee.BounceMail.DeliveryStatusParser.Process(MailBee.Mime.MailMessage)" /> method.</para>
	/// <para>If you send e-mails with <see cref="T:MailBee.SmtpMail.Smtp" /> component and then process bounces with
	/// <see cref="T:MailBee.BounceMail.DeliveryStatusParser" />, you can tune how destination mail servers should return bounces back to you
	/// by setting properties of <see cref="P:MailBee.SmtpMail.Smtp.DeliveryNotification" /> object prior to sending an e-mail.
	/// For instance, you can set <see cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.TrackingID" /> for outgoing messages
	/// and then look for this ID in bounced messages using <see cref="P:MailBee.BounceMail.DsnAttachment.OriginalEnvelopeID" /> property.</para>
	/// <note>There is no single standard of DSN messages. Instead, there are many hundreds of them,
	/// and new ones appear all the time. MailBee stores DSN formats as XML database where each entry
	/// is a template of a DSN message. By default, DSN templates database is installed in <c>BounceDatabase</c> folder
	/// of MailBee.NET Objects installation (for instance, <c>C:\Program Files\MailBee.NET Objects\BounceDatabase</c>). If you encounter a format which
	/// is not supported by the current database, contact us so that we would be able to update the database.</note>
	/// <para>MailBee supports two formats of bounce database: folder tree of .XML files (where all.xml is root) and a single .xdb file. Single file is easier
	/// to use while "folder tree" version is easier to modify. .xdb version also supports loading from other storage, not just file.
	/// See <see cref="M:MailBee.BounceMail.DeliveryStatusParser.#ctor(System.Byte[])" /> for details. "Folder tree" version, on other hand, supports loading multiple databases (e.g. standard and custom databases)
	/// at once. In most cases, .xdb is more convenient.
	/// </para>
	/// </remarks>
	/// <example>
	/// <para>This sample tests all e-mails in the folder whether they are bounced messages
	/// and extracts all failed e-mail addresses contained in each bounced message.</para>
	/// <para>It's assumed the e-mail samples are .EML files located in C:\Temp\IncomingMail folder.
	/// The DSN formats database resides in C:\Temp\BounceDatabase\bouncedatabase.xdb file.</para>
	/// <para>This sample focuses on bounced messages. Autoreply messages is a special case, see notes in <see cref="P:MailBee.BounceMail.RecipientStatus.EmailAddress" /> topic
	/// on how to extract email address for out-of-office replies.</para>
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
	/// 		DeliveryStatusParser parser = new DeliveryStatusParser(File.ReadAllBytes(@"C:\Temp\BounceDatabase\bouncedatabase.xdb"));
	///
	/// 		string[] files = Directory.GetFiles(@"C:\Temp\IncomingMail", "*.eml");
	/// 		MailMessage msg = new MailMessage();
	///
	/// 		// Check if e-mails are DSNs.
	/// 		foreach (string file in files)
	/// 		{
	/// 			msg.LoadMessage(file);
	/// 			Result result = parser.Process(msg);
	///
	/// 			Console.WriteLine("\r\nProcessed e-mail: " + file);
	///
	/// 			if (result == null)
	/// 			{
	/// 				Console.WriteLine("------------------------------------------------------");
	/// 				Console.WriteLine("This message doesn't have DSN message part.");
	/// 				Console.WriteLine("------------------------------------------------------");
	/// 			}
	/// 			else
	/// 			{
	/// 				// Get header params from the original e-mail message (for which the DSN message was sent).
	/// 				if (result.OriginalMessage != null)
	/// 				{
	/// 					Console.WriteLine("-------------- Original message headers ------------");
	/// 					Console.WriteLine("\tTo:	 \t" + result.OriginalMessage.To.AsString);
	/// 					Console.WriteLine("\tFrom:   \t" + result.OriginalMessage.From.AsString);
	/// 					Console.WriteLine("\tSubject:\t" + result.OriginalMessage.Subject);
	/// 					Console.WriteLine("----------------------------------------------------");
	/// 				}
	///
	/// 				// Get the details for each e-mail address listed in the DSN.
	/// 				foreach (RecipientStatus res in result.Recipients)
	/// 				{
	/// 					Console.WriteLine("E-mail address: \t" + res.EmailAddress);
	/// 					Console.WriteLine("Status:         \tis " + (res.IsBounced ? "bounced" : "delivered successfully"));
	///
	/// 					Console.WriteLine("Common reason:  \t" + res.Common.ToString());
	/// 					Console.WriteLine("Detailed reason:\t" + res.Detailed.ToString());
	/// 					Console.WriteLine("Description:    \t" + res.Description);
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
	/// 		Dim parser As DeliveryStatusParser = New DeliveryStatusParser(File.ReadAllBytes("C:\Temp\BounceDatabase\bouncedatabase.xdb"))
	///
	/// 		Dim files() As String = Directory.GetFiles("C:\Temp\IncomingMail", "*.eml")
	/// 		Dim msg As MailMessage = New MailMessage
	///
	/// 		' Check if e-mails are DSNs.
	/// 		For Each file As String In files
	/// 			msg.LoadMessage(file)
	/// 			Dim result As Result = parser.Process(msg)
	///
	/// 			Console.WriteLine(ControlChars.CrLf &amp; "Processed e-mail: " &amp; file)
	///
	/// 			If result Is Nothing Then
	/// 				Console.WriteLine("------------------------------------------------------")
	/// 				Console.WriteLine("This message doesn't have DSN message part.")
	/// 				Console.WriteLine("------------------------------------------------------")
	/// 			Else
	/// 				' Get header params from the original e-mail message (for which the DSN message was sent).
	/// 				If Not result.OriginalMessage Is Nothing Then
	/// 					Console.WriteLine("-------------- Original message headers ------------")
	/// 					Console.WriteLine(ControlChars.Tab &amp; "To:     " &amp; ControlChars.Tab &amp; result.OriginalMessage.To.AsString)
	/// 					Console.WriteLine(ControlChars.Tab &amp; "From:   " &amp; ControlChars.Tab &amp; result.OriginalMessage.From.AsString)
	/// 					Console.WriteLine(ControlChars.Tab &amp; "Subject:" &amp; ControlChars.Tab &amp; result.OriginalMessage.Subject)
	/// 					Console.WriteLine("----------------------------------------------------")
	/// 				End If
	///
	/// 				' Get the details for each e-mail address listed in the DSN.
	/// 				For Each res As RecipientStatus In result.Recipients
	/// 					Console.WriteLine("E-mail address: " &amp; ControlChars.Tab &amp; res.EmailAddress)
	/// 					Console.Write("Status:		 " &amp; ControlChars.Tab &amp; "is ")
	/// 					If res.IsBounced Then Console.WriteLine("bounced") Else Console.WriteLine("delivered successfully")
	///
	/// 					Console.WriteLine("Common reason:  " &amp; ControlChars.Tab &amp; res.Common.ToString())
	/// 					Console.WriteLine("Detailed reason:" &amp; ControlChars.Tab &amp; res.Detailed.ToString())
	/// 					Console.WriteLine("Description:	" &amp; ControlChars.Tab &amp; res.Description)
	/// 				Next
	/// 			End If
	/// 		Next
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x02000079 RID: 121
	public class DeliveryStatusParser
	{
		/// <summary>
		/// Loads DSN XML templates database from a set of XML files and creates <see cref="T:MailBee.BounceMail.DeliveryStatusParser" /> object.
		/// <seealso cref="M:MailBee.BounceMail.DeliveryStatusParser.Process(MailBee.Mime.MailMessage)" />
		/// </summary>
		/// <param name="databaseLocations">The semicolon-separated list of full or relative paths to
		/// the database files.</param>
		/// <param name="allowFailedDatabases">If <b>false</b>, this method will throw <see cref="T:MailBee.MailBeeIOException" />
		/// when at least one database could not be loaded; otherwise, the exception will be thrown only if
		/// all databases failed to load. Has no effect if only one database file was specified in <paramref name="databaseLocations" />.
		/// </param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="databaseLocations" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">Could not load the database file(s).</exception>
		/// <remarks>
		/// <para>MailBee is shipped with a set of database files located in <c>BounceDatabase</c> folder of MailBee.NET Objects installation.
		/// "all.xml" file is the root file of this database and therefore should be specified as <paramref name="databaseLocations" /> value. Thus,
		/// the typical <paramref name="databaseLocations" /> path is somewhat like <c>C:\Program Files\MailBee.NET Objects\BounceDatabase\all.xml</c>.</para>
		/// <para>It's also possible to create user-defined databases and use multiple databases.
		/// <paramref name="databaseLocations" /> format is the same as
		/// Microsoft Windows environment PATH variable. (i.e. "Path1;Path2;...;PathN").
		/// You can change the order of processing templates from different databases by changing the order in which databases
		/// are listed in <paramref name="databaseLocations" /> value.</para>
		/// <note>If you're using the default bounce templates database in your application which will be redistributed, you should include all the contents of BounceDatabase folder
		/// with your application. Redistributing all.xml file is not enough as it contains references to other files and sub-folders in BounceDatabase folder.</note>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.BounceMail.DeliveryStatusParser" /> topic.
		/// </example>
		// Token: 0x060003FC RID: 1020 RVA: 0x0000A5AC File Offset: 0x000095AC
		public DeliveryStatusParser(string databaseLocations, bool allowFailedDatabases)
		{
			if (databaseLocations == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (databaseLocations == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			this.a = new c(databaseLocations.Split(new char[] { ';' }), allowFailedDatabases);
		}

		/// <summary>
		/// Loads DSN XML templates database from XML data and creates <see cref="T:MailBee.BounceMail.DeliveryStatusParser" /> object.
		/// </summary>
		/// <param name="xmlDatabase">Byte array in .xdb format.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="xmlDatabase" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <remarks>.xdb file joins the contents of multiple XML files into one. This overload lets you use a single .xdb file
		/// as bounce database or load it from the resources of your application. Also, you can load the file asynchronously.</remarks>
		/// <example>
		/// This code snippet reads the .xdb file and initializes the <see cref="T:MailBee.BounceMail.DeliveryStatusParser" />.
		/// <code lang="C#">
		/// DeliveryStatusParser parser = new DeliveryStatusParser(File.ReadAllBytes(@"C:\Program Files\MailBee.NET Objects\BounceDatabase\bouncedatabase.xdb"));
		/// </code>
		/// <code lang="VB">
		/// Dim parser As New DeliveryStatusParser(File.ReadAllBytes("C:\Program Files\MailBee.NET Objects\BounceDatabase\bouncedatabase.xdb"))
		/// </code>
		/// </example>
		// Token: 0x060003FD RID: 1021 RVA: 0x0000A5FC File Offset: 0x000095FC
		public DeliveryStatusParser(byte[] xmlDatabase)
		{
			if (xmlDatabase == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.a = new c(xmlDatabase);
		}

		/// <summary>
		/// Examines the specified <see cref="T:MailBee.Mime.MailMessage" /> for delivery status notification (DSN) and returns its details.
		/// </summary>
		/// <param name="message">The <see cref="T:MailBee.Mime.MailMessage" /> object to be examined.</param>
		/// <returns>DSN details extracted from the specified e-mail message, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the message does not contain any DSN.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic)</exception>
		/// <remarks>
		/// It's possible that the message is DSN of rare format which is not yet known to MailBee.
		/// In this case, contact us so that we would be able to add this format into DSN template database.
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.BounceMail.DeliveryStatusParser" /> topic.
		/// </example>
		// Token: 0x060003FE RID: 1022 RVA: 0x0000A61C File Offset: 0x0000961C
		public Result Process(MailMessage message)
		{
			if (message == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (this.a == null)
			{
				throw new MailBeeInvalidStateException(11);
			}
			Result result = new Result(message, this.a, false, -1);
			if (result.Recipients.Count == 0)
			{
				return null;
			}
			return result;
		}

		/// <summary>
		/// Examines the specified <see cref="T:MailBee.Mime.MailMessage" /> for delivery status notification (DSN) and returns its details, limiting the amount of time to process each bounce format.
		/// </summary>
		/// <param name="message">The <see cref="T:MailBee.Mime.MailMessage" /> object to be examined.</param>
		/// <param name="timeout">Maximum timeout in milliseconds to get response for one template. In most cases, value of 300 is enough. You may increase it for very slow systems.</param>
		/// <returns>DSN details extracted from the specified e-mail message, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the message does not contain any DSN.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic) or <paramref name="timeout" /> is less than 0.</exception>
		/// <remarks>
		/// This is a workaround method can be used in rare cases when the standard method <see cref="M:MailBee.BounceMail.DeliveryStatusParser.Process(MailBee.Mime.MailMessage)" /> takes too long time if it encounters a specific bounce e-mail which is hard
		/// to process with the current regular expression (each bounce format is represented by a regular expression). In such cases, the method simply aborts the current regular expression check and continues to the next one. No exception is thrown.
		/// </remarks>
		// Token: 0x060003FF RID: 1023 RVA: 0x0000A664 File Offset: 0x00009664
		public Result ProcessWithTimeout(MailMessage message, int timeout)
		{
			if (message == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (timeout < 0)
			{
				throw new MailBeeInvalidArgumentException(23);
			}
			if (this.a == null)
			{
				throw new MailBeeInvalidStateException(11);
			}
			Result result = new Result(message, this.a, true, timeout);
			if (result.Recipients.Count == 0)
			{
				return null;
			}
			return result;
		}

		// Token: 0x040001B5 RID: 437
		private c a;
	}
}
