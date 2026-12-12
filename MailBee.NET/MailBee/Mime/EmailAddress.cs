using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using a;
using a.i;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods used to parse, examine and construct a single e-mail address.
	/// <seealso cref="T:MailBee.Mime.MailMessage" />
	/// <seealso cref="T:MailBee.Mime.EmailAddressCollection" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// In the most cases, the developer does not need to directly create an <see cref="T:MailBee.Mime.EmailAddress" /> object
	/// to specify e-mail addresses because the most methods and properties which deal with e-mail addresses also accept string inputs as
	/// e-mail address values.
	/// </para>
	/// <para>
	/// <see cref="T:MailBee.Mime.EmailAddress" /> class offers <see cref="P:MailBee.Mime.EmailAddress.AsString" /> property for this. For instance,
	/// to specify <see cref="P:MailBee.Mime.MailMessage.From">MailMessage.From</see> as a string, set <c>msg.From.AsString</c> value (assuming <c>msg</c> is MailMessage instance).
	/// </para>
	/// <para>
	/// Multiple e-mail addresses (such as the list of To, CC or BCC recipients) can be stored in
	/// <see cref="T:MailBee.Mime.EmailAddressCollection" /> of <see cref="T:MailBee.Mime.EmailAddress" /> objects.
	/// </para>
	/// <para>If you need to deal with international e-mail addresses (IDN domains), use <see cref="M:MailBee.Mime.EmailAddress.FromIdnAddress" /> and <see cref="M:MailBee.Mime.EmailAddress.ToIdnAddress" /> methods
	/// to convert e-mail addresses between human-readable and SMTP-safe formats.</para>
	/// </remarks>
	/// <example>
	/// This sample loads a message from .EML file and displays e-mail address details for each recipient.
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
	// Token: 0x0200052D RID: 1325
	public class EmailAddress
	{
		// Token: 0x06002BC4 RID: 11204 RVA: 0x000CED86 File Offset: 0x000CDD86
		public EmailAddress()
		{
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x000CEDAF File Offset: 0x000CDDAF
		internal EmailAddress(Header A_0)
		{
			this.d = A_0;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object with the specified e-mail address.
		/// <seealso cref="M:MailBee.Mime.EmailAddress.Parse(System.String)" />
		/// </summary>
		/// <param name="email">The actual e-mail address (such as <i>johndoe@domain.com</i>).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>To build an <see cref="T:MailBee.Mime.EmailAddress" /> object from the full e-mail address (such as
		/// "John Doe, Jr." &lt;jdoe@domain.com&gt;), the developer can use <see cref="M:MailBee.Mime.EmailAddress.Parse(System.String)" /> method.
		/// </remarks>
		/// <example>This sample creates a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress("john_doe@domain.com");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adr As New EmailAddress("john_doe@domain.com")
		/// </code>
		/// </example>
		// Token: 0x06002BC6 RID: 11206 RVA: 0x000CEDDF File Offset: 0x000CDDDF
		public EmailAddress(string email)
		{
			if (email == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.b = email;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object from the specified e-mail address and display name.
		/// <seealso cref="T:MailBee.Mime.EmailAddressCollection" />
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <param name="email">The actual e-mail address (such as <i>johndoe@domain.com</i>).</param>
		/// <param name="displayName">The name which is displayed with the actual e-mail address (such as <i>John Doe</i>).
		/// If a null reference (<b>Nothing</b> in Visual Basic), no display name will be assigned to the e-mail address.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample creates a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress("john_doe@domain.com", "John Doe");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adr As New EmailAddress("john_doe@domain.com", "John Doe")
		/// </code>
		/// </example>
		// Token: 0x06002BC7 RID: 11207 RVA: 0x000CEE1C File Offset: 0x000CDE1C
		public EmailAddress(string email, string displayName)
		{
			if (email == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (displayName == null)
			{
				displayName = string.Empty;
			}
			this.b = email;
			this.a = displayName;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object from the specified e-mail address parts.
		/// <seealso cref="T:MailBee.Mime.EmailAddressCollection" />
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <param name="email">The actual e-mail address (such as <i>johndoe@domain.com</i>).</param>
		/// <param name="displayName">The name which is displayed with the actual e-mail address (such as <i>John Doe</i>).
		/// If a null reference (<b>Nothing</b> in Visual Basic), no display name will be assigned to the e-mail address.</param>
		/// <param name="remarks">The remarks which are displayed with the actual e-mail address (such as <i>ABC Company</i>).
		/// If a null reference (<b>Nothing</b> in Visual Basic), no remarks will be assigned to the e-mail address.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample creates a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress("john_doe@domain.com", "John Doe", "ABC Company");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adr As New EmailAddress("john_doe@domain.com", "John Doe", "ABC Company")
		/// </code>
		/// </example>
		// Token: 0x06002BC8 RID: 11208 RVA: 0x000CEE74 File Offset: 0x000CDE74
		public EmailAddress(string email, string displayName, string remarks)
		{
			if (email == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (displayName == null)
			{
				displayName = string.Empty;
			}
			if (remarks == null)
			{
				remarks = string.Empty;
			}
			this.b = email;
			this.a = displayName;
			this.c = remarks;
		}

		/// <summary>
		/// Gets or sets the full e-mail address (with optional remarks and display name) as a string.
		/// <seealso cref="P:MailBee.Mime.EmailAddress.Email" />
		/// <seealso cref="P:MailBee.Mime.EmailAddress.DisplayName" />
		/// </summary>
		/// <value>
		/// A string containing all the full e-mail address
		/// (including display name and remarks if availalble).
		/// </value>
		/// <remarks>
		/// Typical values you can assign to this property:
		/// <list type="bullet">
		/// <item><description>jdoe@domain.com</description></item>
		/// <item><description>&lt;jdoe@domain.com&gt;</description></item>
		/// <item><description>John Doe &lt;jdoe@domain.com&gt;</description></item>
		/// <item><description>"John Doe, Jr." &lt;jdoe@domain.com&gt;</description></item>
		/// <item><description>"John Doe, Jr." &lt;jdoe@domain.com&gt; (ABC Company)</description></item>
		/// </list>
		/// Once this property is set, the <see cref="P:MailBee.Mime.EmailAddress.DisplayName" />,
		/// <see cref="P:MailBee.Mime.EmailAddress.Email" /> and <see cref="P:MailBee.Mime.EmailAddress.Remarks" /> property values will be updated as well.
		/// </remarks>
		/// <example>This sample creates a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object and displays the actual e-mail address part (without display name, etc).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress();
		///
		/// // Set e-mail.
		/// adr.AsString = "\"John Doe\" &lt;jdoe@domain.com&gt;";
		///
		/// // Show the actual e-mail address without any additional information.
		/// Console.WriteLine(adr.Email);
		///
		/// // As a result, "jdoe@domain.com" string will be printed in the console window.
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create new EmailAddress object.
		/// Dim adr = New EmailAddress
		///
		/// ' Set e-mail.
		/// adr.AsString = """John Doe"" &lt;jdoe@domain.com&gt;"
		///
		/// ' Show the actual e-mail address without any additional information.
		/// Console.WriteLine(adr.Email)
		///
		/// ' As a result, "jdoe@domain.com" string will be printed in the console window.
		/// </code>
		/// </example>
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x000CEEDC File Offset: 0x000CDEDC
		// (set) Token: 0x06002BCA RID: 11210 RVA: 0x000CEF50 File Offset: 0x000CDF50
		public string AsString
		{
			get
			{
				if (this.d != null && this.d.ParentCollection != null && this.d.ParentCollection.MimePart != null && this.d.ParentCollection.MimePart.ParentMessage != null)
				{
					return this.d.ParentCollection.MimePart.ParentMessage.f(this.ToString());
				}
				return this.ToString();
			}
			set
			{
				EmailAddress emailAddress = EmailAddress.Parse(value);
				this.Email = emailAddress.Email;
				this.DisplayName = emailAddress.DisplayName;
				this.Remarks = emailAddress.Remarks;
				this.a();
			}
		}

		/// <summary>
		/// Gets or sets the name which is displayed with the e-mail address.
		/// <seealso cref="P:MailBee.Mime.EmailAddress.AsString" />
		/// <seealso cref="P:MailBee.Mime.EmailAddress.Email" />
		/// </summary>
		/// <value>
		/// A string containing the display name of the current e-mail address. The default value is an empty string.
		/// </value>
		/// <remarks>
		/// For instance, if the full e-mail address string is <i>Support Team &lt;support@domain.com&gt; (My Company)</i>,
		/// the <i>Support Team</i> is a display name.
		/// </remarks>
		/// <example>This sample creates a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object and displays the full address (including display name).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress();
		///
		/// // Add display name.
		/// adr.DisplayName = "John Doe";
		///
		/// // Add e-mail address.
		/// adr.Email = "doe@domain.com";
		///
		/// // Add remarks.
		/// adr.Remarks = "ABC Company";
		///
		/// // Show entire e-mail address string.
		/// Console.WriteLine(adr.ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create new EmailAddress object.
		/// Dim adr As New EmailAddress
		///
		/// ' Add display name.
		/// adr.DisplayName = "John Doe"
		///
		/// ' Add e-mail address.
		/// adr.Email = "doe@domain.com"
		///
		/// ' Add remarks.
		/// adr.Remarks = "ABC Company"
		///
		/// ' Show entire e-mail address string.
		/// Console.WriteLine(adr.ToString())
		/// </code>
		/// </example>
		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06002BCB RID: 11211 RVA: 0x000CEF90 File Offset: 0x000CDF90
		// (set) Token: 0x06002BCC RID: 11212 RVA: 0x000CF002 File Offset: 0x000CE002
		public string DisplayName
		{
			get
			{
				if (this.d != null && this.d.ParentCollection != null && this.d.ParentCollection.MimePart != null && this.d.ParentCollection.MimePart.ParentMessage != null)
				{
					return this.d.ParentCollection.MimePart.ParentMessage.f(this.a);
				}
				return this.a;
			}
			set
			{
				this.a = value;
				this.a();
			}
		}

		/// <summary>
		/// Gets or sets the actual e-mail address as a string.
		/// <seealso cref="P:MailBee.Mime.EmailAddress.AsString" />
		/// <seealso cref="P:MailBee.Mime.EmailAddress.DisplayName" />
		/// </summary>
		/// <value>
		/// A string containing the actual e-mail address (without <see cref="P:MailBee.Mime.EmailAddress.DisplayName" /> and <see cref="P:MailBee.Mime.EmailAddress.Remarks" />).
		/// </value>
		/// <remarks>
		/// <para>For instance, if the full e-mail address string is <i>Support Team &lt;support@domain.com&gt; (My Company)</i>,
		/// the actual e-mail address is <i>support@domain.com</i>.</para>
		/// <para>If you need to deal with international e-mail addresses (IDN domains), consider <see cref="M:MailBee.Mime.EmailAddress.FromIdnAddress" /> and <see cref="M:MailBee.Mime.EmailAddress.ToIdnAddress" /> methods.</para>
		/// </remarks>
		/// <example>This sample creates a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object and displays the full address (including e-mail address).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress();
		///
		/// // Add display name.
		/// adr.DisplayName = "John Doe";
		///
		/// // Add e-mail address.
		/// adr.Email = "doe@domain.com";
		///
		/// // Add remarks.
		/// adr.Remarks = "ABC Company";
		///
		/// // Show entire e-mail address string.
		/// Console.WriteLine(adr.ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create new EmailAddress object.
		/// Dim adr As New EmailAddress
		///
		/// ' Add display name.
		/// adr.DisplayName = "John Doe"
		///
		/// ' Add e-mail address.
		/// adr.Email = "doe@domain.com"
		///
		/// ' Add remarks.
		/// adr.Remarks = "ABC Company"
		///
		/// ' Show entire e-mail address string.
		/// Console.WriteLine(adr.ToString())
		/// </code>
		/// </example>
		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x000CF014 File Offset: 0x000CE014
		// (set) Token: 0x06002BCE RID: 11214 RVA: 0x000CF086 File Offset: 0x000CE086
		public string Email
		{
			get
			{
				if (this.d != null && this.d.ParentCollection != null && this.d.ParentCollection.MimePart != null && this.d.ParentCollection.MimePart.ParentMessage != null)
				{
					return this.d.ParentCollection.MimePart.ParentMessage.f(this.b);
				}
				return this.b;
			}
			set
			{
				this.b = value;
				this.a();
			}
		}

		/// <summary>
		/// Contains the additional information (remarks) about the e-mail address.
		/// <seealso cref="P:MailBee.Mime.EmailAddress.AsString" />
		/// <seealso cref="P:MailBee.Mime.EmailAddress.Email" />
		/// </summary>
		/// <value>
		/// A string containing the remarks about e-mail address.
		/// </value>
		/// <remarks>
		/// For instance, if the full e-mail address string is <i>Support Team &lt;support@domain.com&gt; (My Company)</i>,
		/// the remarks are <i>My Company</i>.
		/// </remarks>
		/// <example>This sample creates a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object and displays the full address (including display name and remarks).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress();
		///
		/// // Add display name.
		/// adr.DisplayName = "John Doe";
		///
		/// // Add e-mail address.
		/// adr.Email = "doe@domain.com";
		///
		/// // Add remarks.
		/// adr.Remarks = "ABC Company";
		///
		/// // Show entire e-mail address string.
		/// Console.WriteLine(adr.ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create new EmailAddress object.
		/// Dim adr As New EmailAddress
		///
		/// ' Add display name.
		/// adr.DisplayName = "John Doe"
		///
		/// ' Add e-mail address.
		/// adr.Email = "doe@domain.com"
		///
		/// ' Add remarks.
		/// adr.Remarks = "ABC Company"
		///
		/// ' Show entire e-mail address string.
		/// Console.WriteLine(adr.ToString())
		/// </code>
		/// </example>
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x000CF098 File Offset: 0x000CE098
		// (set) Token: 0x06002BD0 RID: 11216 RVA: 0x000CF10A File Offset: 0x000CE10A
		public string Remarks
		{
			get
			{
				if (this.d != null && this.d.ParentCollection != null && this.d.ParentCollection.MimePart != null && this.d.ParentCollection.MimePart.ParentMessage != null)
				{
					return this.d.ParentCollection.MimePart.ParentMessage.f(this.c);
				}
				return this.c;
			}
			set
			{
				this.c = value;
				this.a();
			}
		}

		/// <summary>
		/// Gets the account name of the specified e-mail address as a string.
		/// <seealso cref="M:MailBee.Mime.EmailAddress.GetAccountName" />
		/// <seealso cref="M:MailBee.Mime.EmailAddress.GetDomainFromEmail(System.String)" />
		/// </summary>
		/// <param name="email">The e-mail address as a string.</param>
		/// <returns>
		/// A string containing the account name of the specified e-mail address.
		/// </returns>
		/// <remarks>
		/// <para>
		/// For instance, the <i>account</i> value will be returned for the <i>account@domain.com</i> e-mail address.
		/// To get the domain part, the developer should use the <see cref="M:MailBee.Mime.EmailAddress.GetDomainFromEmail(System.String)" /> method.
		/// </para>
		/// <para>To get account name part or domain part of the existing <see cref="T:MailBee.Mime.EmailAddress" /> object, the developer
		/// can use <see cref="M:MailBee.Mime.EmailAddress.GetAccountName" /> or <see cref="M:MailBee.Mime.EmailAddress.GetDomain" /> methods.</para>
		/// </remarks>
		/// <example>This sample extracts the account and domain names from the specified e-mail address.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// Console.WriteLine(EmailAddress.GetAccountNameFromEmail("user1@domain.com"));
		/// Console.WriteLine(EmailAddress.GetDomainFromEmail("user1@domain.com"));
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Console.WriteLine(EmailAddress.GetAccountNameFromEmail("user1@domain.com"))
		/// Console.WriteLine(EmailAddress.GetDomainFromEmail("user1@domain.com"))
		/// </code>
		/// </example>
		// Token: 0x06002BD1 RID: 11217 RVA: 0x000CF11C File Offset: 0x000CE11C
		public static string GetAccountNameFromEmail(string email)
		{
			if (email == null)
			{
				return null;
			}
			int num = email.IndexOf('@');
			if (num < 0)
			{
				return email;
			}
			return email.Substring(0, num);
		}

		/// <summary>
		/// Gets the domain name of the specified e-mail address as a string.
		/// <seealso cref="M:MailBee.Mime.EmailAddress.GetDomain" />
		/// <seealso cref="M:MailBee.Mime.EmailAddress.GetAccountNameFromEmail(System.String)" />
		/// </summary>
		/// <param name="email">The e-mail address as a string.</param>
		/// <returns>
		/// A string containing the domain name of the specified e-mail address.
		/// </returns>
		/// <remarks>
		/// <para>
		/// For instance, the <i>domain</i> value will be returned for the <i>account@domain.com</i> e-mail address.
		/// To get the account name from specified e-mail address the developer should use the <see cref="M:MailBee.Mime.EmailAddress.GetAccountNameFromEmail(System.String)" /> method of the <see cref="T:MailBee.Mime.EmailAddress" /> object.
		/// </para>
		/// <para>To get an account name part or domain part of the existing <see cref="T:MailBee.Mime.EmailAddress" /> object, the developer
		/// can use <see cref="M:MailBee.Mime.EmailAddress.GetAccountName" /> or <see cref="M:MailBee.Mime.EmailAddress.GetDomain" /> methods.</para>
		/// </remarks>
		/// <example>This sample extracts the account and domain names from the specified e-mail address.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// Console.WriteLine(EmailAddress.GetAccountNameFromEmail("user1@domain.com"));
		/// Console.WriteLine(EmailAddress.GetDomainFromEmail("user1@domain.com"));
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Console.WriteLine(EmailAddress.GetAccountNameFromEmail("user1@domain.com"))
		/// Console.WriteLine(EmailAddress.GetDomainFromEmail("user1@domain.com"))
		/// </code>
		/// </example>
		// Token: 0x06002BD2 RID: 11218 RVA: 0x000CF148 File Offset: 0x000CE148
		public static string GetDomainFromEmail(string email)
		{
			if (email == null)
			{
				return null;
			}
			int num = email.IndexOf('@');
			if (num < 0)
			{
				return string.Empty;
			}
			return email.Substring(num + 1);
		}

		/// <summary>
		/// Gets the account name of the e-mail address.
		/// <seealso cref="M:MailBee.Mime.EmailAddress.GetDomain" />
		/// <seealso cref="M:MailBee.Mime.EmailAddress.GetAccountNameFromEmail(System.String)" />
		/// </summary>
		/// <returns>
		/// A string containing the account name of the e-mail address.
		/// </returns>
		/// <remarks>
		/// <para>
		/// For instance, the <i>account</i> value will be returned for the <i>account@domain.com</i> e-mail.
		/// To get the domain name, the developer should use the <see cref="M:MailBee.Mime.EmailAddress.GetDomain" /> method.
		/// </para>
		/// <para>
		/// To extract account name from the supplied e-mail address without creating an instance of <see cref="T:MailBee.Mime.EmailAddress" /> class, use <see cref="M:MailBee.Mime.EmailAddress.GetAccountNameFromEmail(System.String)" /> method.
		/// </para>
		/// </remarks>
		/// <example>This sample creates a new e-mail address and displays the account name of this address.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress();
		///
		/// // Add display name.
		/// adr.DisplayName = "John Doe";
		///
		/// // Add e-mail address.
		/// adr.Email = "jdoe@domain.com";
		///
		/// // Add remarks.
		/// adr.Remarks = "ABC Company";
		///
		/// // Show account name string.
		/// Console.WriteLine(adr.GetAccountName());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create new EmailAddress object.
		/// Dim adr As New EmailAddress
		///
		/// ' Add display name.
		/// adr.DisplayName = "John Doe"
		///
		/// ' Add e-mail address.
		/// adr.Email = "jdoe@domain.com"
		///
		/// ' Add remarks.
		/// adr.Remarks = "ABC Company"
		///
		/// ' Show account name string.
		/// Console.WriteLine(adr.GetAccountName())
		/// </code>
		/// </example>
		// Token: 0x06002BD3 RID: 11219 RVA: 0x000CF176 File Offset: 0x000CE176
		public string GetAccountName()
		{
			return EmailAddress.GetAccountNameFromEmail(this.b);
		}

		/// <summary>
		/// Gets the domain name of the e-mail address.
		/// <seealso cref="M:MailBee.Mime.EmailAddress.GetAccountName" />
		/// </summary>
		/// <returns>
		/// A string containing the domain name of the e-mail address.
		/// </returns>
		/// <remarks>
		/// For instance, the <i>domain</i> value will be returned for the <i>account@domain.com</i> e-mail.
		/// To get the account name, the developer should use the <see cref="M:MailBee.Mime.EmailAddress.GetAccountName" /> method.
		/// </remarks>
		/// <example>This sample creates a new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object and displays the domain name of this address.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress();
		///
		/// // Add display name.
		/// adr.DisplayName = "John Doe";
		///
		/// // Add e-mail address.
		/// adr.Email = "jdoe@domain.com";
		///
		/// // Add remarks.
		/// adr.Remarks = "ABC Company";
		///
		/// // Show domain name string.
		/// Console.WriteLine(adr.GetDomain());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create new EmailAddress object.
		/// Dim adr As New EmailAddress
		///
		/// ' Add display name.
		/// adr.DisplayName = "John Doe"
		///
		/// ' Add e-mail address.
		/// adr.Email = "jdoe@domain.com"
		///
		/// ' Add remarks.
		/// adr.Remarks = "ABC Company"
		///
		/// ' Show domain name string.
		/// Console.WriteLine(adr.GetDomain())
		/// </code>
		/// </example>
		// Token: 0x06002BD4 RID: 11220 RVA: 0x000CF183 File Offset: 0x000CE183
		public string GetDomain()
		{
			return EmailAddress.GetDomainFromEmail(this.b);
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x000CF190 File Offset: 0x000CE190
		// (set) Token: 0x06002BD6 RID: 11222 RVA: 0x000CF198 File Offset: 0x000CE198
		internal Header EmailAddressHeader
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		/// <summary>
		/// Returns the e-mail address as a string.
		/// <seealso cref="P:MailBee.Mime.EmailAddress.AsString" />
		/// <seealso cref="P:MailBee.Mime.EmailAddress.Email" />
		/// <seealso cref="P:MailBee.Mime.EmailAddress.DisplayName" />
		/// </summary>
		/// <returns>A string containing the full e-mail address (including display name and remarks if any).</returns>
		/// <remarks>
		/// The return value of this method is equivalent to the <see cref="P:MailBee.Mime.EmailAddress.AsString" /> property value. However,
		/// with <see cref="P:MailBee.Mime.EmailAddress.AsString" /> property, the developer can both get and set the e-mail address.
		/// </remarks>
		/// <example>This sample creates the new instance of the <see cref="T:MailBee.Mime.EmailAddress" /> object and converts it into a string.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = new EmailAddress();
		///
		/// // Set the display name.
		/// adr.DisplayName = "John Doe";
		///
		/// // Set the e-mail address.
		/// adr.Email = "jdoe@domain.com";
		///
		/// // Set the remarks.
		/// adr.Remarks = "ABC Company";
		///
		/// // Show full e-mail address.
		/// Console.WriteLine(adr.ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create new EmailAddress object.
		/// Dim adr As New EmailAddress
		///
		/// ' Set the display name.
		/// adr.DisplayName = "John Doe"
		///
		/// ' Set the e-mail address.
		/// adr.Email = "jdoe@domain.com"
		///
		/// ' Set the remarks.
		/// adr.Remarks = "ABC Company"
		///
		/// ' Show full e-mail address.
		/// Console.WriteLine(adr.ToString())
		/// </code>
		/// </example>
		// Token: 0x06002BD7 RID: 11223 RVA: 0x000CF1A4 File Offset: 0x000CE1A4
		public override string ToString()
		{
			string text = string.Empty;
			if (this.a != null && this.a.Length != 0 && this.c != null && this.c.Length != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, "\"{0}\" <{1}> ({2})", new object[]
				{
					global::a.i.k.a(this.a, new char[] { '"', '\\' }),
					this.b,
					global::a.i.k.a(this.c, new char[] { '(', ')', '\\' })
				});
			}
			else if (this.a != null && this.a.Length != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, "\"{0}\" <{1}>", new object[]
				{
					global::a.i.k.a(this.a, new char[] { '"', '\\' }),
					this.b
				});
			}
			else if (this.c != null && this.c.Length != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, "{1} ({0})", new object[]
				{
					global::a.i.k.a(this.c, new char[] { '"', '\\' }),
					EmailAddress.b(this.b)
				});
			}
			else if (this.b != null && this.b.Length != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { EmailAddress.b(this.b) });
			}
			if (this.d != null && this.d.ParentCollection != null && this.d.ParentCollection.MimePart != null && this.d.ParentCollection.MimePart.ParentMessage != null && this.d.ParentCollection.MimePart.ParentMessage.Parser != null && this.d.ParentCollection.MimePart.ParentMessage.Parser.HeadersAsHtml)
			{
				return global::a.i.b.j(text);
			}
			return text;
		}

		/// <summary>
		/// Defines an implicit conversion of an e-mail address into a string.
		/// </summary>
		/// <param name="email">The e-mail address to convert into a string.</param>
		/// <returns>A string containing the full e-mail address (including display name and remarks if any), or a null reference (<b>Nothing</b> in Visual Basic) if <paramref name="email" /> is null.</returns>
		// Token: 0x06002BD8 RID: 11224 RVA: 0x000CF3B1 File Offset: 0x000CE3B1
		public static implicit operator string(EmailAddress email)
		{
			if (email != null)
			{
				return email.ToString();
			}
			return null;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000CF3C0 File Offset: 0x000CE3C0
		internal string a(MailTransferEncoding A_0, string A_1)
		{
			string text = string.Empty;
			if (this.a != null && this.a.Length != 0 && this.c != null && this.c.Length != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, "\"{0}\" <{1}> ({2})", new object[]
				{
					global::a.i.h.a(this.a, A_0, A_1, HeaderEncodingOptions.None),
					this.b,
					global::a.i.h.a(this.c, A_0, A_1, HeaderEncodingOptions.None)
				});
			}
			else if (this.a != null && this.a.Length != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, "\"{0}\" <{1}>", new object[]
				{
					global::a.i.h.a(this.a, A_0, A_1, HeaderEncodingOptions.None),
					this.b
				});
			}
			else if (this.b != null && this.b.Length != 0)
			{
				string text2 = EmailAddress.b(this.b);
				if (A_1 != null)
				{
					byte[] bytes = bb.a(A_1).GetBytes(this.b);
					text2 = Global.DefaultEncoding.GetString(bytes, 0, bytes.Length);
				}
				text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { text2 });
			}
			return text;
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x000CF4EB File Offset: 0x000CE4EB
		private static string b(string A_0)
		{
			if (A_0.IndexOfAny(new char[] { ' ', '\t' }) >= 0)
			{
				return string.Format("<{0}>", A_0);
			}
			return A_0;
		}

		/// <summary>
		/// Parses an e-mail address string and returns <see cref="T:MailBee.Mime.EmailAddress" /> object which represents the given e-mail addresses.
		/// </summary>
		/// <param name="addressString">The full e-mail address string (with optional remarks and friendly name) to parse.</param>
		/// <returns><see cref="T:MailBee.Mime.EmailAddress" /> object representing <paramref name="addressString" /> address.</returns>
		/// <example>This sample creates a new instance of <see cref="T:MailBee.Mime.EmailAddress" /> object from string.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// EmailAddress adr = EmailAddress.Parse("User &lt;user@domain.com&gt;");
		/// Console.WriteLine(adr.DisplayName);
		/// Console.WriteLine(adr.Email);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim adr As EmailAddress = EmailAddress.Parse("User &lt;user@domain.com&gt;")
		/// Console.WriteLine(adr.DisplayName)
		/// Console.WriteLine(adr.Email)
		/// </code>
		/// </example>
		// Token: 0x06002BDB RID: 11227 RVA: 0x000CF513 File Offset: 0x000CE513
		public static EmailAddress Parse(string addressString)
		{
			return EmailAddress.a(addressString, null);
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000CF51C File Offset: 0x000CE51C
		internal static EmailAddress a(string A_0, Header A_1)
		{
			EmailAddress emailAddress = new EmailAddress();
			if (A_0 == null)
			{
				return emailAddress;
			}
			emailAddress.EmailAddressHeader = A_1;
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			int num = 0;
			for (int i = 0; i < A_0.Length; i++)
			{
				char c = A_0[i];
				if (c <= '(')
				{
					if (c != '"')
					{
						if (c == '(')
						{
							if (!flag && !flag2 && !flag3)
							{
								flag3 = true;
								num = i;
							}
						}
					}
					else if (!flag && !flag2 && !flag3)
					{
						flag = true;
						num = i;
					}
					else if (!flag2 && !flag3)
					{
						int num2 = i;
						text = A_0.Substring(num + 1, num2 - num - 1);
						A_0 = A_0.Remove(num, num2 - num + 1);
						i = 0;
						num = 0;
						flag = false;
					}
				}
				else if (c != ')')
				{
					switch (c)
					{
					case '<':
						if (!flag && !flag2 && !flag3)
						{
							flag2 = true;
							num = i;
						}
						break;
					case '=':
						if (i < A_0.Length - 2 && A_0[i + 1] == '?')
						{
							while (i < A_0.Length - 2)
							{
								int num3 = A_0.IndexOf("?=", i + 2);
								if (num3 <= -1)
								{
									break;
								}
								if (num3 <= 2 || A_0[num3 - 2] != '?')
								{
									i = num3 + 1;
									break;
								}
								i = num3;
							}
						}
						break;
					case '>':
						if (flag2)
						{
							int num2 = i;
							text2 = A_0.Substring(num + 1, num2 - num - 1);
							A_0 = A_0.Remove(num, num2 - num + 1);
							A_0 = A_0.Insert(num, " ");
							i = 0;
							num = 0;
							flag2 = false;
						}
						break;
					default:
						if (c == '\\')
						{
							i++;
						}
						break;
					}
				}
				else if (flag3)
				{
					int num2 = i;
					text3 = A_0.Substring(num + 1, num2 - num - 1);
					A_0 = A_0.Remove(num, num2 - num + 1);
					i = 0;
					num = 0;
					flag3 = false;
				}
			}
			if (text2.Length > 0 && text.Length == 0)
			{
				if (text3.Length == 0)
				{
					text = A_0.Replace(text2, string.Empty);
				}
				else
				{
					text = A_0.Replace(text2, string.Empty).Replace(text3, string.Empty).Trim();
				}
			}
			if (text2.Length == 0)
			{
				string[] array = new string[] { A_0, text, text3 };
				for (int j = 0; j < array.Length; j++)
				{
					Match match = global::a.i.m.a.Match(array[j]);
					if (match != null && match.Success)
					{
						text2 = match.Value;
						if (array[j] == text)
						{
							text = string.Empty;
						}
						if (array[j] == text3)
						{
							text3 = string.Empty;
						}
					}
					else
					{
						text2 = A_0;
					}
					if (text2.Length > 0)
					{
						break;
					}
				}
				if (text2.Length == 0)
				{
					text2 = A_0;
				}
			}
			Encoding encoding = null;
			if (A_1 != null && A_1.ParentCollection != null && A_1.ParentCollection.MimePart != null && A_1.ParentCollection.MimePart.ParentMessage != null && A_1.ParentCollection.MimePart.ParentMessage.Parser != null)
			{
				encoding = A_1.ParentCollection.MimePart.ParentMessage.Parser.EncodingOverride;
			}
			string text4 = EmailAddress.a(text2, encoding);
			if (string.Compare(text4, EmailAddress.a(text2), true) != 0)
			{
				return EmailAddress.a(text4, A_1);
			}
			emailAddress.b = text2.Trim(new char[] { ' ', '<', '>' }).Replace("\r", "").Replace("\n", "");
			emailAddress.a = EmailAddress.a(text.Trim(), encoding);
			emailAddress.c = EmailAddress.a(text3.Trim(), encoding);
			return emailAddress;
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000CF918 File Offset: 0x000CE918
		private static string a(string A_0, Encoding A_1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			Match match = global::a.i.m.b.Match(A_0);
			if (match.Success)
			{
				while (match.Success)
				{
					int num2 = match.Index - num;
					stringBuilder.Append(EmailAddress.a(A_0.Substring(num, num2)));
					num = match.Index + match.Length;
					string text = match.Value;
					text = global::a.i.h.a(text, A_1);
					if (text.Length >= 2 && text.StartsWith("\"") && text.EndsWith("\""))
					{
						text = EmailAddress.a(text);
					}
					stringBuilder.Append(text);
					match = match.NextMatch();
				}
				if (num < A_0.Length - 1)
				{
					stringBuilder.Append(EmailAddress.a(A_0.Substring(num)));
				}
			}
			else
			{
				stringBuilder.Append(EmailAddress.a(A_0));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000CFA04 File Offset: 0x000CEA04
		private static string a(string A_0)
		{
			if (A_0 == null || A_0 == string.Empty)
			{
				return string.Empty;
			}
			return A_0.Replace("\\\"", "\"").Replace("\\(", "(").Replace("\\)", ")")
				.Replace("\\\\", "\\");
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000CFA64 File Offset: 0x000CEA64
		internal void a()
		{
			if (this.d != null)
			{
				this.d.d();
			}
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000CFA7C File Offset: 0x000CEA7C
		internal void b()
		{
			if (this.d != null)
			{
				EmailAddress emailAddress = EmailAddress.Parse(this.d.Value.Replace("\r\n", string.Empty));
				this.b = emailAddress.Email;
				this.a = emailAddress.DisplayName;
				this.c = emailAddress.Remarks;
			}
		}

		/// <summary>
		/// Converts domain part of e-mail address string into IDN format.
		/// </summary>
		/// <param name="email">E-mail address string.</param>
		/// <returns>E-mail address string whose domain part is encoded in Punycode.</returns>
		/// <remarks>
		/// <para>You can use this method to get an international e-mail address string in SMTP friendly format (called Punycode).
		/// It's safe to use this method for addresses which don't contain any international characters, you'll just get the same output as input.</para>
		/// <para>This method converts "user@яндекс.рф" to "user@xn--d1acpjx3f.xn--p1ai". Only domain part (after "@") is converted.</para>
		/// <para>If you have an <see cref="T:MailBee.Mime.EmailAddress" /> object (not just a string) which you want to convert, you can use <see cref="M:MailBee.Mime.EmailAddress.ToIdnAddress" /> method instead.</para>
		/// <note>Punycode works for domain part only. See <see cref="M:MailBee.Mime.EmailAddress.ToIdnAddress" /> method documentation on how to deal with e-mail addresses
		/// having international chars in username (not just in domain).</note>
		/// </remarks>
		// Token: 0x06002BE1 RID: 11233 RVA: 0x000CFAD8 File Offset: 0x000CEAD8
		public static string EscapeIdnDomain(string email)
		{
			if (email == null)
			{
				throw new ArgumentNullException("email");
			}
			IdnMapping idnMapping = new IdnMapping();
			int num = email.LastIndexOf('@');
			if (num < 0)
			{
				return email;
			}
			return email.Substring(0, num + 1) + idnMapping.GetAscii(email.Substring(num + 1));
		}

		/// <summary>
		/// Converts domain part of e-mail address string from IDN format into Unicode.
		/// </summary>
		/// <param name="email">E-mail address string with domain part in Punycode format.</param>
		/// <returns>E-mail address string whose domain part is not encoded in Punycode.</returns>
		/// <remarks>
		/// <para>You can use this method to convert e-mail address string you received from external sources (such as in e-incoming mails)
		/// back to human-readable format. It's safe to use this method for addresses which don't contain any Punycode sequences, you'll just get the same output as input.</para>
		/// <para>This method converts "user@xn--d1acpjx3f.xn--p1ai" to "user@яндекс.рф". Only domain part (after "@") is converted.</para>
		/// <para>If you have an <see cref="T:MailBee.Mime.EmailAddress" /> object (not just a string) which you want to convert, you can use <see cref="M:MailBee.Mime.EmailAddress.FromIdnAddress" /> method instead.</para>
		/// </remarks>
		// Token: 0x06002BE2 RID: 11234 RVA: 0x000CFB28 File Offset: 0x000CEB28
		public static string UnescapeIdnDomain(string email)
		{
			if (email == null)
			{
				throw new ArgumentNullException("email");
			}
			IdnMapping idnMapping = new IdnMapping();
			int num = email.LastIndexOf('@');
			if (num < 0)
			{
				return email;
			}
			return email.Substring(0, num + 1) + idnMapping.GetUnicode(email.Substring(num + 1));
		}

		/// <summary>
		/// Gets a new <see cref="T:MailBee.Mime.EmailAddress" /> object which is a copy of the current object with the domain part converted into IDN format.
		/// <seealso cref="M:MailBee.Mime.EmailAddressCollection.ToIdnAddress" />
		/// </summary>
		/// <returns>A reference to newly created <see cref="T:MailBee.Mime.EmailAddress" /> which is a copy of the current object with the domain part converted into Punycode.</returns>
		/// <remarks>
		/// <para>If you have an e-mail address which may potentially have international characters in the domain part, you should call this method to make this
		/// address safe for SMTP servers and use the resulting object instead of the original <see cref="T:MailBee.Mime.EmailAddress" /> object.</para>
		/// <para>It's safe to use this method for addresses which don't contain any international characters, you'll just get the new object which has the same values as the
		/// current one (it will still be a new <see cref="T:MailBee.Mime.EmailAddress" /> object, not a reference to the original <see cref="T:MailBee.Mime.EmailAddress" /> object).</para>
		/// <para>In case if you have just an e-mail address string, not an <see cref="T:MailBee.Mime.EmailAddress" /> object, you can use <see cref="M:MailBee.Mime.EmailAddress.EscapeIdnDomain(System.String)" /> method instead.</para>
		/// <note>Punycode works for domain part only. If you want to send to an e-mail address having international chars in username (not just in domain), you need to set
		/// <see cref="P:MailBee.SmtpMail.Smtp.RequestEncoding" /> property to <see cref="P:System.Text.Encoding.UTF8" />. Still no guarantee this will work as many SMTP servers can't deal
		/// with international characters in an e-mail address. When they support this, they usually expose UTF8SMTP or SMTPUTF8 capability in EHLO response.</note>
		/// </remarks>
		// Token: 0x06002BE3 RID: 11235 RVA: 0x000CFB76 File Offset: 0x000CEB76
		public EmailAddress ToIdnAddress()
		{
			return new EmailAddress(EmailAddress.EscapeIdnDomain(this.Email), this.DisplayName, this.Remarks);
		}

		/// <summary>
		/// Gets a new <see cref="T:MailBee.Mime.EmailAddress" /> object which is a copy of the current object with the domain part converted from IDN format.
		/// <seealso cref="M:MailBee.Mime.EmailAddressCollection.FromIdnAddress" />
		/// </summary>
		/// <returns>A reference to newly created <see cref="T:MailBee.Mime.EmailAddress" /> which is a copy of the current object with the domain part converted from Punycode.</returns>
		/// <remarks>
		/// <para>If you have an e-mail address which may potentially have Punycode sequences (ASCII-encoded international characters) in the domain part, you can call this method
		/// to make this address human-readable and use the resulting object instead of the original <see cref="T:MailBee.Mime.EmailAddress" /> object.</para>
		/// <para>It's safe to use this method for addresses which don't contain any international characters, you'll just get the new object which has the same values as the
		/// current one (it will still be a new <see cref="T:MailBee.Mime.EmailAddress" /> object, not a reference to the original <see cref="T:MailBee.Mime.EmailAddress" /> object).</para>
		/// <para>In case if you have just an e-mail address string, not an <see cref="T:MailBee.Mime.EmailAddress" /> object, you can use <see cref="M:MailBee.Mime.EmailAddress.UnescapeIdnDomain(System.String)" /> method instead.</para>
		/// </remarks>
		// Token: 0x06002BE4 RID: 11236 RVA: 0x000CFB94 File Offset: 0x000CEB94
		public EmailAddress FromIdnAddress()
		{
			return new EmailAddress(EmailAddress.UnescapeIdnDomain(this.Email), this.DisplayName, this.Remarks);
		}

		// Token: 0x04001E1B RID: 7707
		private string a = string.Empty;

		// Token: 0x04001E1C RID: 7708
		private string b = string.Empty;

		// Token: 0x04001E1D RID: 7709
		private string c = string.Empty;

		// Token: 0x04001E1E RID: 7710
		private Header d;
	}
}
