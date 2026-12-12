using System;
using System.Collections;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for managing and examining the collection of <see cref="T:MailBee.Mime.MailMessage" /> objects.
	/// <seealso cref="T:MailBee.Mime.MailMessage" />
	/// </summary>
	/// <remarks>This collection is not read-only. You can add messages to this collection using <see cref="M:MailBee.Mime.MailMessageCollection.Add(MailBee.Mime.MailMessage)" /> method
	/// and reverse the collection using <see cref="M:MailBee.Mime.MailMessageCollection.Reverse" /> method. <see cref="M:MailBee.Mime.MailMessageCollection.Reverse" /> method is useful if you have received a list
	/// of messages from the mail server (for instance, using <see cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" /> method) and new messages
	/// appear last in this list. To make newer messages be listed first, call <see cref="M:MailBee.Mime.MailMessageCollection.Reverse" /> on the returned collection.</remarks>
	/// <example> This sample loads the message from .EML file and adds this message to a new collection.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class).
	/// MailMessage msg = new MailMessage();
	/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
	/// MailMessageCollection msgColl = new MailMessageCollection();
	/// msgColl.Add(msg);
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.Mime
	///
	/// ' The actual code (put it into a method of your class).
	/// Dim msg As New MailMessage
	/// msg.LoadMessage("C:\Docs\TestMail.eml")
	/// Dim msgColl = New MailMessageCollection
	/// msgColl.Add(msg)
	/// </code>
	/// </example>
	// Token: 0x0200055F RID: 1375
	public class MailMessageCollection : CollectionBase
	{
		/// <summary>
		/// Gets or sets the <see cref="T:MailBee.Mime.MailMessage" /> object at the specified zero-based index in the collection.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <param name="index">The zero-based index of the <see cref="T:MailBee.Mime.MailMessage" /> object in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.Mime.MailMessage" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x17000547 RID: 1351
		public MailMessage this[int index]
		{
			get
			{
				return (MailMessage)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <overloads>Adds the specified <see cref="T:MailBee.Mime.MailMessage" /> or <see cref="T:MailBee.Mime.MailMessageCollection" /> object to the collection.</overloads>
		/// <summary>
		/// Adds the specified <see cref="T:MailBee.Mime.MailMessage" /> object to the collection.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <param name="message">The <see cref="T:MailBee.Mime.MailMessage" /> object to be added to the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessageCollection" /> topic.</example>
		// Token: 0x06002D3F RID: 11583 RVA: 0x000DAC7C File Offset: 0x000D9C7C
		public void Add(MailMessage message)
		{
			if (message == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Add(message);
		}

		/// <summary>
		/// Adds the contents of the specified <see cref="T:MailBee.Mime.MailMessageCollection" /> the current collection.
		/// </summary>
		/// <param name="messages">The <see cref="T:MailBee.Mime.MailMessageCollection" /> object whose items should be added to the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="messages" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06002D40 RID: 11584 RVA: 0x000DAC98 File Offset: 0x000D9C98
		public void Add(MailMessageCollection messages)
		{
			if (messages == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			foreach (object obj in messages)
			{
				MailMessage mailMessage = (MailMessage)obj;
				base.List.Add(mailMessage);
			}
		}

		/// <summary>
		/// Reverses the order of the list of the messages that are stored in the collection.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />
		/// </summary>
		/// <remarks>For instance, this method can be used to display the list of message received from mail server
		/// in descending order (from new to old ones). By default, mail server returns messages in ascending order (from old to new ones).
		/// This method allows the developer to have this collection re-sorted in descending order.</remarks>
		/// <example> The sample creates new collection, loads 4 messages from .EML files,
		/// adds these messages to the collection, and displays the subjects of these messages. Then, the collection is
		/// reversed and the subjects of the messages are shown again (in reverse order).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessageCollection msgColl = new MailMessageCollection();
		/// MailMessage msg = new MailMessage();
		/// for (int i = 1; i &lt; 5; i++)
		/// {
		/// 	msg.LoadMessage(string.Format(@"C:\Docs\TestMail{0}.eml", i));
		/// 	msgColl.Add(msg);
		/// }
		/// foreach (MailMessage m in msgColl)
		/// {
		/// 	Console.WriteLine(m.Subject);
		/// }
		/// msgColl.Reverse();
		/// foreach (MailMessage m in msgColl)
		/// {
		/// 	Console.WriteLine(m.Subject);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msgColl As MailMessageCollection = New MailMessageCollection
		/// Dim msg As New MailMessage
		/// Dim i As Integer
		/// For i = 1 To 4
		/// 	msg.LoadMessage(String.Format("C:\Docs\TestMail{0}.eml", i))
		/// 	msgColl.Add(msg)
		/// Next
		/// For Each m As MailMessage In msgColl
		/// 	Console.WriteLine(m.Subject)
		/// Next
		/// msgColl.Reverse()
		/// For Each m As MailMessage In msgColl
		/// 	Console.WriteLine(m.Subject)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06002D41 RID: 11585 RVA: 0x000DAD00 File Offset: 0x000D9D00
		public void Reverse()
		{
			base.InnerList.Reverse();
		}
	}
}
