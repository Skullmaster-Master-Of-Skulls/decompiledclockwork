using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for managing and examining the collection of the <see cref="T:MailBee.Mime.EmailAddress" /> objects.
	/// <seealso cref="T:MailBee.Mime.MailMessage" />
	/// <seealso cref="T:MailBee.Mime.EmailAddress" />
	/// </summary>
	/// <remarks>
	/// <see cref="T:MailBee.Mime.EmailAddressCollection" /> of <see cref="T:MailBee.Mime.EmailAddress" /> objects stores multiple e-mail addresses (such as the list of To, CC or BCC recipients).
	/// <para>In the most cases, the developer does not need to directly create an <see cref="T:MailBee.Mime.EmailAddress" /> to specify e-mail addresses 
	/// because the most methods and properties which deal with e-mail addresses also accept string inputs as e-mail address values.</para>
	/// <para><see cref="T:MailBee.Mime.EmailAddressCollection" /> class offers <see cref="P:MailBee.Mime.EmailAddressCollection.AsString" /> property for this. For instance, to specify 
	/// <see cref="P:MailBee.Mime.MailMessage.To">MailMessage.To</see> as a string,
	/// set <c>msg.To.AsString</c> value (assuming <c>msg</c> is <see cref="T:MailBee.Mime.MailMessage" /> instance).
	/// </para>
	/// <para>If you need to deal with international e-mail addresses (IDN domains), use <see cref="M:MailBee.Mime.EmailAddressCollection.FromIdnAddress" /> and <see cref="M:MailBee.Mime.EmailAddressCollection.ToIdnAddress" /> methods
	/// to convert e-mail addresses between human-readable and SMTP-safe formats.</para>
	/// </remarks>
	/// <example>This sample loads the message from .EML file and displays the e-mail address of each message recipient.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class)
	///
	/// // Load the message from file.
	/// MailMessage msg = new MailMessage();
	/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
	///
	/// // For every recipient...
	/// foreach (EmailAddress adr in msg.To)
	/// {
	/// 	// Show full information about the recipient's e-mail address.
	/// 	Console.WriteLine("Recipient name: " + adr.DisplayName);
	/// 	Console.WriteLine("Recipient address: " + adr.Email);
	/// 	Console.WriteLine("Recipient info: " + adr.Remarks);
	/// 	Console.WriteLine("Account name: " + adr.GetAccountName());
	/// 	Console.WriteLine("Domain name: " + adr.GetDomain());
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.Mime
	///
	/// ' The actual code (put it into a method of your class)
	///
	/// ' Load the message from file.
	/// Dim msg As New MailMessage
	/// msg.LoadMessage("C:\Docs\TestMail.eml")
	///
	/// ' For every recipient...
	/// For Each adr As EmailAddress In msg.To
	/// 	' Show full information about the recipient's e-mail address.
	/// 	Console.WriteLine("Recipient name: " &amp; adr.DisplayName)
	/// 	Console.WriteLine("Recipient address: " &amp; adr.Email)
	/// 	Console.WriteLine("Recipient info: " &amp; adr.Remarks)
	/// 	Console.WriteLine("Account name: " &amp; adr.GetAccountName())
	/// 	Console.WriteLine("Domain name: " &amp; adr.GetDomain())
	/// Next
	/// </code>
	/// </example>
	// Token: 0x0200052E RID: 1326
	public class EmailAddressCollection : CollectionBase
	{
		// Token: 0x06002BE5 RID: 11237 RVA: 0x000CFBB2 File Offset: 0x000CEBB2
		public EmailAddressCollection()
		{
		}

		/// <summary>
		/// Initializes a new <see cref="T:MailBee.Mime.EmailAddressCollection" /> instance from a string containing e-mail addresses.
		/// <seealso cref="P:MailBee.Mime.EmailAddressCollection.AsString" />
		/// </summary>
		/// <param name="emails">The string containing the list of the e-mail addresses delimited
		/// with comma (,) or semicolon (;). The e-mail addresses may include display names or remarks.</param>
		/// <example>This sample creates a new collection of the e-mail addresses and displays each address in this collection.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddressCollection adrs = new EmailAddressCollection("jdoe@domain1.com, some one &lt;someone@domain2.com&gt;, me@host.com (Comment)");
		/// foreach (EmailAddress address in adrs)
		/// {
		/// 	Console.WriteLine(address.Email);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adrs As EmailAddressCollection = New EmailAddressCollection("jdoe@domain1.com, some one &lt;someone@domain2.com&gt;, me@host.com (Comment)")
		/// For Each address As EmailAddress In adrs
		/// 	Console.WriteLine(address.Email)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06002BE6 RID: 11238 RVA: 0x000CFBBA File Offset: 0x000CEBBA
		public EmailAddressCollection(string emails)
		{
			this.AsString = emails;
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000CFBC9 File Offset: 0x000CEBC9
		internal EmailAddressCollection(Header A_0)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Gets or sets all the e-mail addresses in the collection as a string.
		/// <seealso cref="M:MailBee.Mime.EmailAddressCollection.Add(MailBee.Mime.EmailAddress)" />
		/// </summary>
		/// <value>
		/// A string containing all the full e-mail addresses in the collection (with display names and remarks if any).
		/// </value>
		/// <remarks>
		/// <para>Another way of adding e-mail addresses to the collection is using <see cref="M:MailBee.Mime.EmailAddressCollection.Add(MailBee.Mime.EmailAddress)" /> method.</para>
		/// <para>The e-mail addresses will be delimited with comma (,). However, if the given collection belongs to the <see cref="T:MailBee.Mime.MailMessage" />
		/// object (for instance, represents <see cref="P:MailBee.Mime.MailMessage.To" /> property), the delimiter in the output string
		/// will be either comma (,) or semicolon (;) depending on <see cref="P:MailBee.Mime.MessageBuilderConfig.AddressDelimeter">MailMessage.Builder.AddressDelimeter</see>
		/// property value. Anyway, when parsing an e-mail address string rather than building it, both comma and semicolon are recognized as valid delimiters.</para>
		/// </remarks>
		/// <example>This sample creates a new collection of e-mail addresses and displays each address from this collection.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddressCollection adrs = new EmailAddressCollection("jdoe@domain1.com, some one &lt;someone@domain2.com&gt;, me@host.com (Comment)");
		/// adrs.AsString = @"user1@domain.com, ""User 2"" &lt;user2@domain.com&gt;, user3@domain.com (Domain Company, LLC)";
		/// foreach (EmailAddress address in adrs)
		/// {
		/// 	Console.WriteLine(address.Email);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adrs As EmailAddressCollection = New EmailAddressCollection("jdoe@domain1.com, some one &lt;someone@domain2.com&gt;, me@host.com (Comment)")
		/// adrs.AsString = "user1@domain.com, ""User 2"" &lt;user2@domain.com&gt;, user3@domain.com (Domain Company, LLC)"
		/// For Each address As EmailAddress In adrs
		/// 	Console.WriteLine(address.Email)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x000CFBD8 File Offset: 0x000CEBD8
		// (set) Token: 0x06002BE9 RID: 11241 RVA: 0x000CFBE0 File Offset: 0x000CEBE0
		public string AsString
		{
			get
			{
				return this.ToString();
			}
			set
			{
				base.List.Clear();
				foreach (object obj in EmailAddressCollection.Parse(value))
				{
					EmailAddress emailAddress = (EmailAddress)obj;
					emailAddress.EmailAddressHeader = this.a;
					this.Add(emailAddress);
				}
				this.a();
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x000CFC58 File Offset: 0x000CEC58
		// (set) Token: 0x06002BEB RID: 11243 RVA: 0x000CFC60 File Offset: 0x000CEC60
		internal Header RecipientsHeader
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.Mime.EmailAddress" /> object at the specified zero-based index in the collection.
		/// <seealso cref="T:MailBee.Mime.EmailAddress" />
		/// </summary>
		/// <param name="index">The zero-based index of the e-mail address in the collection.</param>
		/// <value>
		/// An <see cref="T:MailBee.Mime.EmailAddress" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The specified index does not exist.
		/// </exception>
		/// <example>This sample loads the message from .EML file and displays the e-mail address of each message recipient.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// EmailAddressCollection adr = msg.GetAllRecipients();
		/// for (int i = 0; i &lt; msg.GetAllRecipients().Count; i++)
		/// {
		/// 	Console.WriteLine(adr[i]);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// Dim i As Integer
		/// Dim adr As EmailAddressCollection = msg.GetAllRecipients()
		/// For i = 0 To msg.GetAllRecipients().Count
		/// 	Console.WriteLine(adr(i))
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004F6 RID: 1270
		public EmailAddress this[int index]
		{
			get
			{
				return (EmailAddress)base.List[index];
			}
		}

		/// <overloads>Adds an e-mail address or addresses to the collection.</overloads>
		/// <summary>
		/// Adds the specified <see cref="T:MailBee.Mime.EmailAddress" /> object to the collection.
		/// <seealso cref="T:MailBee.Mime.EmailAddress" />
		/// </summary>
		/// <param name="address">The <see cref="T:MailBee.Mime.EmailAddress" /> object to be added.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="address" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample loads creates new message and adds a recipient to this message as a new <see cref="T:MailBee.Mime.EmailAddress" /> object.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// MailMessage msg = new MailMessage();
		///
		/// // Set a new e-mail address.
		/// EmailAddress adr = new EmailAddress("john_doe@domain.com");
		///
		/// // Add the e-mail address to the list of the recipients.
		/// msg.To.Add(adr);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim msg As New MailMessage
		///
		/// ' Set a new e-mail address.
		/// Dim adr As EmailAddress = New EmailAddress("john_doe@domain.com")
		///
		/// ' Add the e-mail address to the list of the recipients.
		/// msg.To.Add(adr)
		/// </code>
		/// </example>
		// Token: 0x06002BED RID: 11245 RVA: 0x000CFC7C File Offset: 0x000CEC7C
		public void Add(EmailAddress address)
		{
			if (address == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			address.EmailAddressHeader = this.a;
			base.List.Add(address);
			this.a();
		}

		/// <summary>
		/// Adds the list of the e-mail addresses specified as <see cref="T:MailBee.Mime.EmailAddressCollection" /> to the current collection.
		/// <seealso cref="P:MailBee.Mime.EmailAddressCollection.AsString" />
		/// </summary>
		/// <param name="addresses">The <see cref="T:MailBee.Mime.EmailAddressCollection" /> object containing the list of the e-mail addresses to be added.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="addresses" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample creates a new collection of the e-mail addresses and populates it with some addresses, loads the message from .EML file,
		/// and adds this collection to the message recipients collection.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddressCollection adrs = new EmailAddressCollection();
		/// adrs.AddFromString("User1 &lt;user1@domain.com&gt;");
		/// adrs.Add("user2@domain.com");
		///
		/// MailMessage msg = new MailMessage();
		/// msg.To.Add(adrs);
		/// foreach (EmailAddress adr in adrs)
		/// {
		/// 	Console.WriteLine(adr.Email);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adrs = New EmailAddressCollection
		/// adrs.AddFromString("User1 &lt;user1@domain.com&gt;")
		/// adrs.Add("user2@domain.com")
		///
		/// Dim msg As New MailMessage
		/// msg.To.Add(adrs)
		/// For Each adr As EmailAddress In adrs
		/// 	Console.WriteLine(adr.Email)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06002BEE RID: 11246 RVA: 0x000CFCA8 File Offset: 0x000CECA8
		public void Add(EmailAddressCollection addresses)
		{
			if (addresses == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			for (int i = 0; i < addresses.Count; i++)
			{
				this.Add(addresses[i]);
			}
		}

		/// <summary>
		/// Adds the specified e-mail address to the collection.
		/// <seealso cref="M:MailBee.Mime.EmailAddressCollection.AddFromString(System.String)" />
		/// </summary>
		/// <param name="email">The string containing the actual e-mail address (such as <i>user@domain.com</i>).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>To add a full e-mail address (such as "John Doe, Jr." &lt;jdoe@domain.com&gt;),
		/// the developer can use <see cref="M:MailBee.Mime.EmailAddressCollection.AddFromString(System.String)" /> method.</remarks>
		/// <example>This sample creates a new message and adds a recipient to this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create a new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add a new mail address to the "To:" collection.
		/// msg.To.Add("john_doe@domain.com");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create a new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add a new mail address to the "To:" collection.
		/// msg.To.Add("john_doe@domain.com")
		/// </code>
		/// </example>
		// Token: 0x06002BEF RID: 11247 RVA: 0x000CFCDE File Offset: 0x000CECDE
		public void Add(string email)
		{
			this.Add(new EmailAddress(email));
		}

		/// <summary>
		/// Adds the e-mail address (specified as actual e-mail address and display name parts) to the collection.
		/// <seealso cref="T:MailBee.Mime.EmailAddress" />
		/// </summary>
		/// <param name="email">The actual e-mail address (such as <i>JohnDoe@domain.com</i>).</param>
		/// <param name="name">The name which is displayed with the actual e-mail address (such as <i>John Doe</i>).
		/// If a null reference (<b>Nothing</b> in Visual Basic), no display name will be assigned to the e-mail address.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample creates a new message and adds a recipient to this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create a new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add a new mail address to the collection.
		/// msg.To.Add("jdoe@domain.com", "John Doe");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create a new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add a new mail address to the collection.
		/// msg.To.Add("jdoe@domain.com", "John Doe")
		/// </code>
		/// </example>
		// Token: 0x06002BF0 RID: 11248 RVA: 0x000CFCEC File Offset: 0x000CECEC
		public void Add(string email, string name)
		{
			this.Add(new EmailAddress(email, name));
		}

		/// <summary>
		/// Adds the e-mail address (specified as actual e-mail address, display name and remarks parts) to the collection.
		/// <seealso cref="T:MailBee.Mime.EmailAddress" />
		/// </summary>
		/// <param name="email">The actual e-mail address (such as <i>JohnDoe@domain.com</i>).</param>
		/// <param name="name">The name which is displayed with the actual e-mail address (such as <i>John Doe</i>).
		/// If a null reference (<b>Nothing</b> in Visual Basic), no display name will be assigned to the e-mail address.</param>
		/// <param name="remarks">The remarks which are displayed with the actual e-mail address (such as <i>ABC Company</i>).
		/// If a null reference (<b>Nothing</b> in Visual Basic), no remarks will be assigned to the e-mail address.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample creates a new message and adds a recipient to this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create a new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add a new mail address to the collection.
		/// msg.To.Add("jdoe@domain.com", "John Doe", "ABC Company");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create a new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add a new mail address to the collection.
		/// msg.To.Add("jdoe@domain.com", "John Doe", "ABC Company")
		/// </code>
		/// </example>
		// Token: 0x06002BF1 RID: 11249 RVA: 0x000CFCFB File Offset: 0x000CECFB
		public void Add(string email, string name, string remarks)
		{
			if (email == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.Add(new EmailAddress(email, name, remarks));
		}

		/// <summary>
		/// Adds the specified full e-mail addresses (including display name if any) to the collection.
		/// <seealso cref="P:MailBee.Mime.EmailAddressCollection.AsString" />
		/// <seealso cref="M:MailBee.Mime.EmailAddress.Parse(System.String)" />
		/// </summary>
		/// <param name="addressString">The string containing the full e-mail addresses delimited with comma (,) or semicolon (;).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="addressString" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>
		/// For instance, if the string is <i>"John Doe" &lt;j.doe@domain.com&gt; (ABC Company)</i>,
		/// a single <see cref="T:MailBee.Mime.EmailAddress" /> object will be appended to the collection and its
		/// <see cref="P:MailBee.Mime.EmailAddress.DisplayName" /> property will be set to <i>John Doe</i>, <see cref="P:MailBee.Mime.EmailAddress.Remarks" /> property
		/// will be set to <i>ABC Company</i>, and the <see cref="P:MailBee.Mime.EmailAddress.Email" /> property will be set to <i>j.doe@domain.com</i> value.
		/// </para>
		/// </remarks>
		/// <example>This sample creates the new message and adds the new recipient's e-mail address to this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create a new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add the mail address to the collection.
		/// msg.To.AddFromString("John Doe &lt;jdoe@domain.com&gt; (ABC Company)");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create a new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add the mail address to the collection.
		/// msg.To.AddFromString("John Doe &lt;jdoe@domain.com&gt; (ABC Company)")
		/// </code>
		/// </example>
		// Token: 0x06002BF2 RID: 11250 RVA: 0x000CFD16 File Offset: 0x000CED16
		public void AddFromString(string addressString)
		{
			if (addressString == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.Add(EmailAddressCollection.a(addressString, this.a));
		}

		/// <summary>
		/// Removes the <see cref="T:MailBee.Mime.EmailAddress" /> object having the the specified zero-based index from the collection.
		/// <seealso cref="M:MailBee.Mime.EmailAddressCollection.Remove(System.String)" />
		/// </summary>
		/// <param name="index">The zero-based index number of the e-mail address in the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <example>This sample loads the message from .EML file and removes the first recipient's e-mail address.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// // If there are any recipients...
		/// if (msg.To.Count &gt; 0)
		/// {
		/// 	// Remove the first recipient.
		/// 	msg.To.RemoveAt(0);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// ' If there are any recipients...
		/// If (msg.To.Count &gt; 0) Then
		/// 	' Remove the first recipient.
		/// 	msg.To.RemoveAt(0)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002BF3 RID: 11251 RVA: 0x000CFD35 File Offset: 0x000CED35
		public new void RemoveAt(int index)
		{
			base.List.RemoveAt(index);
			this.a();
		}

		/// <summary>
		/// Removes the specified e-mail address from the collection.
		/// <seealso cref="M:MailBee.Mime.EmailAddressCollection.RemoveAt(System.Int32)" />
		/// </summary>
		/// <param name="email">Actual e-mail address to be deleted (i.e. <i>user@domain.com</i>).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>If the specified e-mail address appears multiple times in the collection, all such entries will be removed.</para>
		/// <para>To remove the e-mail address from the collection by the index, the developer should use <see cref="M:MailBee.Mime.EmailAddressCollection.RemoveAt(System.Int32)" /> method.</para>
		/// </remarks>
		/// <example>This sample adds some e-mail addresses into To: field and then removes one of them.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// MailMessage msg = new MailMessage();
		///
		/// msg.To.Add("user1@domain.com");
		/// msg.To.Add("user2@domain.com", "User 2");
		/// msg.To.Add("user3@domain.com", null, "User 3");
		///
		/// Console.WriteLine(msg.To.ToString());
		///
		/// msg.To.Remove("user2@domain.com");
		///
		/// Console.WriteLine(msg.To.ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim msg As New MailMessage
		///
		/// msg.To.Add("user1@domain.com")
		/// msg.To.Add("user2@domain.com", "User 2")
		/// msg.To.Add("user3@domain.com", Nothing, "User 3")
		///
		/// Console.WriteLine(msg.To.ToString())
		///
		/// msg.To.Remove("user2@domain.com")
		///
		/// Console.WriteLine(msg.To.ToString())
		/// </code>
		/// </example>
		// Token: 0x06002BF4 RID: 11252 RVA: 0x000CFD4C File Offset: 0x000CED4C
		public void Remove(string email)
		{
			if (email == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			for (int i = 0; i < base.List.Count; i++)
			{
				if (((EmailAddress)base.List[i]).Email == email)
				{
					base.List.RemoveAt(i);
				}
			}
			this.a();
		}

		/// <summary>
		/// Clears the entire collection of the e-mail addresses.
		/// <seealso cref="M:MailBee.Mime.MailMessage.Clear(MailBee.Mime.MessageElements)" />
		/// </summary>
		/// <remarks>
		/// Removes all <see cref="T:MailBee.Mime.EmailAddress" /> objects from the collection.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and removes all the message recipients:
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		///
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// // Remove all recipients from the message.
		/// msg.To.Clear();
		/// msg.Cc.Clear();
		/// msg.Bcc.Clear();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// ' Remove all recipients from the message.
		/// msg.To.Clear()
		/// msg.Cc.Clear()
		/// msg.Bcc.Clear()
		/// </code>
		/// </example>
		// Token: 0x06002BF5 RID: 11253 RVA: 0x000CFDAA File Offset: 0x000CEDAA
		public new void Clear()
		{
			base.List.Clear();
			this.a();
		}

		/// <summary>
		/// Creates a new <see cref="T:MailBee.Mime.EmailAddressCollection" /> instance from the specified string containing the list of e-mail addresses.
		/// <seealso cref="M:MailBee.Mime.EmailAddressCollection.#ctor(System.String)" />
		/// </summary>
		/// <returns><see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing <paramref name="addressString" /> addresses.</returns>
		/// <param name="addressString">The string specifying the list of the e-mail addresses delimited
		/// with comma (<i>,</i>) or semicolon (<i>;</i>).</param>
		/// <example>This sample creates a new collection of full e-mail addresses and displays each actual e-mail address.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddressCollection adrs =
		/// 	EmailAddressCollection.Parse(@"User1 &lt;user1@domain.com&gt;, user2@domain.com");
		/// foreach (EmailAddress adr in adrs)
		/// {
		/// 	Console.WriteLine(adr.Email);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adrs As EmailAddressCollection = _
		/// 	EmailAddressCollection.Parse("User1 &lt;user1@domain.com&gt;, user2@domain.com")
		/// For Each adr As EmailAddress In adrs
		/// 	Console.WriteLine(adr.Email)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06002BF6 RID: 11254 RVA: 0x000CFDBD File Offset: 0x000CEDBD
		public static EmailAddressCollection Parse(string addressString)
		{
			return EmailAddressCollection.a(addressString, null);
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000CFDC8 File Offset: 0x000CEDC8
		internal static EmailAddressCollection a(string A_0, Header A_1)
		{
			EmailAddressCollection emailAddressCollection = new EmailAddressCollection();
			if (A_0 == null)
			{
				return emailAddressCollection;
			}
			emailAddressCollection.RecipientsHeader = A_1;
			if (A_1 != null)
			{
				A_1.ValueInternal = A_0;
			}
			string text = A_0.Trim();
			int num = 0;
			bool flag = false;
			char c = '"';
			bool flag2 = false;
			bool flag3 = false;
			int i = 0;
			while (i < text.Length)
			{
				char c2 = text[i];
				if (c2 <= ',')
				{
					if (c2 != '"')
					{
						switch (c2)
						{
						case '(':
							if (!flag3)
							{
								flag3 = true;
							}
							break;
						case ')':
							if (flag3)
							{
								flag3 = false;
							}
							break;
						case ',':
							goto IL_0145;
						}
					}
					else if (!flag)
					{
						c = text[i];
						flag = true;
					}
					else if (c == text[i] && text[i - 1] != '\\')
					{
						flag = false;
					}
				}
				else
				{
					switch (c2)
					{
					case ';':
						goto IL_0145;
					case '<':
						if (!flag2)
						{
							flag2 = true;
						}
						break;
					case '=':
						if (i < text.Length - 2 && text[i + 1] == '?')
						{
							int num2 = text.IndexOf("?=", i + 2);
							if (num2 > -1)
							{
								i = num2 + 1;
							}
						}
						break;
					case '>':
						if (flag2)
						{
							flag2 = false;
						}
						break;
					default:
						if (c2 == '\\')
						{
							if (flag)
							{
								i++;
							}
						}
						break;
					}
				}
				IL_016F:
				i++;
				continue;
				IL_0145:
				if (!flag2 && !flag3 && !flag)
				{
					int num3 = i;
					emailAddressCollection.Add(EmailAddress.a(text.Substring(num, num3 - num), A_1));
					num = i + 1;
					goto IL_016F;
				}
				goto IL_016F;
			}
			if (num < i)
			{
				emailAddressCollection.Add(EmailAddress.a(text.Substring(num, i - num), A_1));
			}
			return emailAddressCollection;
		}

		/// <summary>
		/// Returns the string containing all the e-mail addresses in the collection.
		/// <seealso cref="P:MailBee.Mime.EmailAddressCollection.AsString" />
		/// </summary>
		/// <returns>
		/// The comma-separated list of the full e-mail addresses (with optional friendly names and remarks) in the collection.
		/// </returns>
		/// <remarks>
		/// By default, the e-mail addresses are delimited with comma (",") character. See <see cref="P:MailBee.Mime.EmailAddressCollection.AsString" /> topic on how
		/// to change the delimiter to semicolon (;).
		/// </remarks>
		/// <example>This sample creates the new collection of the e-mail addresses and displays this collection as string.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddressCollection adrs = new EmailAddressCollection();
		/// adrs.AddFromString("jdoe@domain1.com");
		/// adrs.AddFromString("some one &lt;someone@domain2.com&gt;");
		/// adrs.AddFromString("me@host.com (Comment)");
		/// Console.WriteLine(adrs.ToString());
		///
		/// // Output: jdoe@domain1.com, "some one" &lt;someone@domain2.com&gt;, me@host.com (Comment)
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adrs = New EmailAddressCollection
		/// adrs.AddFromString("jdoe@domain1.com")
		/// adrs.AddFromString("some one &lt;someone@domain2.com&gt;")
		/// adrs.AddFromString("me@host.com (Comment)")
		/// Console.WriteLine(adrs.ToString())
		///
		/// ' Output: jdoe@domain1.com, "some one" &lt;someone@domain2.com&gt;, me@host.com (Comment)
		/// </code>
		/// </example>
		// Token: 0x06002BF8 RID: 11256 RVA: 0x000CFF74 File Offset: 0x000CEF74
		public override string ToString()
		{
			string text = ",";
			if (this.a != null && this.a.ParentCollection != null && this.a.ParentCollection.MimePart != null && this.a.ParentCollection.MimePart.ParentMessage != null && this.a.ParentCollection.MimePart.ParentMessage.Builder != null)
			{
				if (this.a.ParentCollection.MimePart.ParentMessage.Builder.AddressDelimeter == AddressDelimeterChar.Comma)
				{
					text = ",";
				}
				else if (this.a.ParentCollection.MimePart.ParentMessage.Builder.AddressDelimeter == AddressDelimeterChar.Semicolon)
				{
					text = ";";
				}
			}
			return this.a(text, false, MailTransferEncoding.None, null);
		}

		/// <summary>
		/// Defines an implicit conversion of an e-mail address collection into a string.
		/// </summary>
		/// <param name="emails">The e-mail addresses to convert into a string.</param>
		/// <returns>A string containing all the e-mail addresses in the collection, or a null reference (<b>Nothing</b> in Visual Basic) if <paramref name="emails" /> is null.</returns>
		// Token: 0x06002BF9 RID: 11257 RVA: 0x000D0045 File Offset: 0x000CF045
		public static implicit operator string(EmailAddressCollection emails)
		{
			if (emails != null)
			{
				return emails.ToString();
			}
			return null;
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x000D0054 File Offset: 0x000CF054
		internal string a(string A_0, bool A_1, MailTransferEncoding A_2, string A_3)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (base.List.Count > 0)
			{
				foreach (object obj in base.List)
				{
					EmailAddress emailAddress = (EmailAddress)obj;
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1} ", new object[]
					{
						A_1 ? emailAddress.a(A_2, A_3) : emailAddress.ToString(),
						A_0
					}));
				}
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x000D0108 File Offset: 0x000CF108
		internal void a()
		{
			if (this.a != null)
			{
				this.a.d();
			}
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x000D0120 File Offset: 0x000CF120
		internal void c()
		{
			if (this.a != null)
			{
				base.List.Clear();
				foreach (object obj in EmailAddressCollection.Parse(this.a.Value.Replace("\r\n", string.Empty)))
				{
					EmailAddress emailAddress = (EmailAddress)obj;
					emailAddress.EmailAddressHeader = this.a;
					base.List.Add(emailAddress);
				}
			}
		}

		/// <summary>
		/// Gets a new <see cref="T:MailBee.Mime.EmailAddressCollection" /> object which is a copy of the current object with the domain part of each e-mail address converted into IDN format.
		/// </summary>
		/// <returns>A reference to newly created <see cref="T:MailBee.Mime.EmailAddressCollection" /> which is a copy of the current object with the domain part of each e-mail address converted into Punycode.</returns>
		/// <remarks>
		/// <para>If you have an e-mail address collection which may potentially have international characters in the domain part of its contained addresses, you should call this method to make this
		/// address safe for SMTP servers and use the resulting object instead of the original <see cref="T:MailBee.Mime.EmailAddressCollection" /> object. See more at <see cref="M:MailBee.Mime.EmailAddress.ToIdnAddress" /> topic.</para>
		/// </remarks>
		// Token: 0x06002BFD RID: 11261 RVA: 0x000D01B8 File Offset: 0x000CF1B8
		public EmailAddressCollection ToIdnAddress()
		{
			EmailAddressCollection emailAddressCollection = new EmailAddressCollection();
			foreach (object obj in this)
			{
				EmailAddress emailAddress = (EmailAddress)obj;
				emailAddressCollection.Add(emailAddress.ToIdnAddress());
			}
			return emailAddressCollection;
		}

		/// <summary>
		/// Gets a new <see cref="T:MailBee.Mime.EmailAddress" /> object which is a copy of the current object with the domain part of each e-mail address converted from IDN format.
		/// </summary>
		/// <returns>A reference to newly created <see cref="T:MailBee.Mime.EmailAddressCollection" /> which is a copy of the current object with the domain part of each e-mail address converted from Punycode.</returns>
		/// <remarks>
		/// <para>If you have an e-mail address which may potentially have Punycode sequences (ASCII-encoded international characters) in the domain part, you can call this method
		/// to make this address human-readable and use the resulting object instead of the original <see cref="T:MailBee.Mime.EmailAddressCollection" /> object.
		/// See more at <see cref="M:MailBee.Mime.EmailAddress.FromIdnAddress" /> topic.</para>
		/// </remarks>
		// Token: 0x06002BFE RID: 11262 RVA: 0x000D0218 File Offset: 0x000CF218
		public EmailAddressCollection FromIdnAddress()
		{
			EmailAddressCollection emailAddressCollection = new EmailAddressCollection();
			foreach (object obj in this)
			{
				EmailAddress emailAddress = (EmailAddress)obj;
				emailAddressCollection.Add(emailAddress.FromIdnAddress());
			}
			return emailAddressCollection;
		}

		// Token: 0x04001E1F RID: 7711
		private Header a;
	}
}
