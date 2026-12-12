using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using a;
using a.i;

namespace MailBee.Mime
{
	/// <summary>
	/// Represents a collection of all the headers of a mail message or a MIME part.
	/// <seealso cref="T:MailBee.Mime.MailMessage" />
	/// <seealso cref="T:MailBee.Mime.Header" />
	/// </summary>
	/// <remarks>
	/// This collection can be used to examine, modify, add or remove headers to the mail message or its
	/// individual parts (such as attachments).
	/// <para>
	/// For mail messages, this collection is available through the
	/// <see cref="P:MailBee.Mime.MailMessage.Headers">MailMessage.Headers</see>.
	/// </para>
	/// <para>For individual MIME parts, the developer can access headers via <see cref="P:MailBee.Mime.MimePart.Headers">MimePart.Headers</see> property.
	/// </para>
	/// <para><see cref="T:MailBee.Mime.Attachment" /> and <see cref="T:MailBee.Mime.TextBodyPart" /> objects also support <see cref="P:MailBee.Mime.MimePart.Headers">MimePart.Headers</see> property.</para>
	/// <para>To get the headers section of the message as string, use <see cref="P:MailBee.Mime.MailMessage.RawHeader">MailMessage.RawHeader</see> property. <see cref="T:MailBee.Mime.MimePart" />
	/// class also supports such property. Please note that <b>RawHeader</b> properties will return empty string if the source
	/// of the message is not available (this is common when you're composing a new message rather than examining an existing one).</para>
	/// </remarks>
	/// <example>
	/// The example is available in <see cref="T:MailBee.Mime.Header" /> class overview.
	/// </example>
	// Token: 0x02000549 RID: 1353
	public class HeaderCollection : CollectionBase
	{
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06002C26 RID: 11302 RVA: 0x000D16FE File Offset: 0x000D06FE
		// (set) Token: 0x06002C27 RID: 11303 RVA: 0x000D1706 File Offset: 0x000D0706
		internal MimePart MimePart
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

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06002C28 RID: 11304 RVA: 0x000D1710 File Offset: 0x000D0710
		// (set) Token: 0x06002C29 RID: 11305 RVA: 0x000D1780 File Offset: 0x000D0780
		internal bool NeedToRebuild
		{
			get
			{
				if (!this.b)
				{
					using (IEnumerator enumerator = base.List.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (((Header)enumerator.Current).NeedToRebuild)
							{
								this.b = true;
								break;
							}
						}
					}
				}
				return this.b;
			}
			set
			{
				if (!value)
				{
					foreach (object obj in base.List)
					{
						((Header)obj).NeedToRebuild = value;
					}
				}
				this.b = value;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06002C2A RID: 11306 RVA: 0x000D17E4 File Offset: 0x000D07E4
		internal global::a.i.i RawHeaders
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x000D17EC File Offset: 0x000D07EC
		public HeaderCollection()
		{
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x000D17FF File Offset: 0x000D07FF
		internal HeaderCollection(MimePart A_0)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Gets or sets the <see cref="T:MailBee.Mime.Header" /> object in the collection at the specified zero-based index.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <param name="index">The zero-based index of the header in the headers collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.Mime.Header" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">If the specified index doesn't exist.</exception>
		/// <example>This sample loads the message from .EML file and displays all headers of this message.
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
		/// for (int i = 0; i &lt; msg.Headers.Count; i++)
		/// {
		/// 	Console.WriteLine(string.Format("{0}: {1}", msg.Headers[i].Name, msg.Headers[i].Value));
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
		/// For i = 0 To msg.Headers.Count - 1
		/// 	Console.WriteLine(String.Format("{0}: {1}", msg.Headers(i).Name, msg.Headers(i).Value))
		/// Next
		/// </code>
		/// </example>
		// Token: 0x17000505 RID: 1285
		public Header this[int index]
		{
			get
			{
				return (Header)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:MailBee.Mime.Header" /> object of the collection by the header name.
		/// <seealso cref="M:MailBee.Mime.HeaderCollection.Items(System.String)" />
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// </summary>
		/// <param name="name">The name of the header. Some examples: <i>To</i>, <i>Content-Type</i>, <i>X-UIDL</i>.</param>
		/// <value>
		/// The <see cref="T:MailBee.Mime.Header" /> object representing the header with the specified name, or a null reference (<b>Nothing</b> in Visual Basic) if no such header exists in the collection.
		/// </value>
		/// <remarks>
		/// If the collection contains several headers with the specified name, the first matching header will be returned.
		/// To access multiple headers with the same name, the developer should use <see cref="M:MailBee.Mime.HeaderCollection.Items(System.String)" /> method.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the value of <i>Subject:</i> header of the message.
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
		/// // Get the header value by its name.
		/// string subjectHeaderValue = msg.Headers["Subject"];
		///
		/// // If this header exists...
		/// if (subjectHeaderValue != null)
		/// {
		/// 	// Show the header of the message.
		/// 	Console.WriteLine("Message subject: " + subjectHeaderValue);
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
		/// ' Get the header value by its name.
		/// Dim subjectHeaderValue As String = msg.Headers("Subject")
		///
		/// ' If this header exists...
		/// If Not subjectHeaderValue Is Nothing Then
		/// 	' Show the header of the message.
		/// 	Console.WriteLine("Message subject: " &amp; subjectHeaderValue)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x17000506 RID: 1286
		public string this[string name]
		{
			get
			{
				foreach (object obj in base.List)
				{
					Header header = (Header)obj;
					if (header.Name != null && string.Compare(header.Name, name, true) == 0)
					{
						return header.Value;
					}
				}
				return null;
			}
			set
			{
				bool flag = false;
				for (int i = 0; i < base.List.Count; i++)
				{
					if (string.Compare(((Header)base.List[i]).Name, name, true) == 0)
					{
						((Header)base.List[i]).Value = value;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					this.Add(name, value, false);
				}
			}
		}

		/// <summary>
		/// Returns the collection of headers having the given name.
		/// <seealso cref="P:MailBee.Mime.HeaderCollection.Item(System.String)" />
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// </summary>
		/// <param name="name">The name of the header.</param>
		/// <returns>
		/// A <see cref="T:MailBee.Mime.HeaderCollection" /> object containing the headers having the specified name, or
		/// a null reference (<b>Nothing</b> in Visual Basic) if such headers do not exist in the collection.
		/// </returns>
		/// <remarks>This method should be used if the mail message contains several headers with the same name and the developer
		/// wants to examine them all. In other cases, it's easier to use <see cref="P:MailBee.Mime.HeaderCollection.Item(System.String)" /> property.</remarks>
		/// <example>This sample loads the message from .EML file and displays "Received" headers of the message.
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
		/// // Access the list of "Received" headers.
		/// HeaderCollection receivedHeaders = msg.Headers.Items("Received");
		///
		/// if (receivedHeaders != null)
		/// {
		/// 	// For each header...
		/// 	foreach (Header hdr in receivedHeaders)
		/// 	{
		/// 		// Show the name and the value of the header.
		/// 		Console.WriteLine(string.Format("{0}: {1}", hdr.Name, hdr.Value));
		/// 	}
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
		/// ' Access the list of "Received" headers.
		/// Dim receivedHeaders As HeaderCollection = msg.Headers.Items("Received")
		///
		/// If Not receivedHeaders Is Nothing Then
		/// 	' For each header...
		/// 	For Each hdr As Header In receivedHeaders
		/// 		' Show the name and the value of the header.
		/// 		Console.WriteLine(String.Format("{0}: {1}", hdr.Name, hdr.Value))
		/// 	Next
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002C31 RID: 11313 RVA: 0x000D1920 File Offset: 0x000D0920
		public HeaderCollection Items(string name)
		{
			HeaderCollection headerCollection = null;
			foreach (object obj in base.List)
			{
				Header header = (Header)obj;
				if (string.Compare(header.Name, name, true) == 0)
				{
					if (headerCollection == null)
					{
						headerCollection = new HeaderCollection();
					}
					headerCollection.b(header);
				}
			}
			return headerCollection;
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x000D1998 File Offset: 0x000D0998
		internal int b(Header A_0)
		{
			this.b = true;
			A_0.ParentCollection = this;
			return base.List.Add(A_0);
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x000D19B4 File Offset: 0x000D09B4
		internal void a(HeaderCollection A_0)
		{
			foreach (object obj in A_0)
			{
				Header header = (Header)obj;
				this.b(header);
				this.b = true;
			}
		}

		/// <summary>
		/// Adds a header to the collection.
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// </summary>
		/// <param name="name">The name of the header.</param>
		/// <param name="value">The value of the header.</param>
		/// <param name="overwrite">If <b>true</b> all found headers having the specified name are removed,
		/// while only one header will be inserted instead of them; otherwise, another header having the same name will be
		/// added.</param>
		/// <returns>
		/// <b>true</b> if the header was successfully added; otherwise, <b>false</b>.
		/// </returns>
		/// <example>This sample creates a new message and adds a header to this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create a MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add a header.
		/// msg.Headers.Add("MyHeader", "Some value for my own header", false);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create a MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add a header.
		/// msg.Headers.Add("MyHeader", "Some value for my own header", False)
		/// </code>
		/// </example>
		// Token: 0x06002C34 RID: 11316 RVA: 0x000D1A10 File Offset: 0x000D0A10
		public bool Add(string name, string value, bool overwrite)
		{
			return this.Add(name, value, overwrite, base.List.Count);
		}

		/// <summary>
		/// Adds a header to the collection at the specified position.
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// </summary>
		/// <param name="name">The name of the header.</param>
		/// <param name="value">The value of the header.</param>
		/// <param name="overwrite">If <b>true</b> all found headers having the specified name are removed,
		/// while only one header will be inserted instead of them; otherwise, another header having the same name will be
		/// added.</param>
		/// <param name="index">The zero-based index of the newly added header in the collection.</param>
		/// <returns>
		/// <b>true</b> if the header was successfully added; otherwise, <b>false</b>.
		/// </returns>
		/// <example>This sample creates a new message and adds a header at the beginning of the message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create a MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add a header.
		/// msg.Headers.Add("MyHeader", "Some value for my own header", false, 0);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create a MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add a header.
		/// msg.Headers.Add("MyHeader", "Some value for my own header", False, 0)
		/// </code>
		/// </example>
		// Token: 0x06002C35 RID: 11317 RVA: 0x000D1A28 File Offset: 0x000D0A28
		public bool Add(string name, string value, bool overwrite, int index)
		{
			if (index < 0 || index > base.List.Count)
			{
				throw new MailBeeInvalidArgumentException(23);
			}
			if (overwrite)
			{
				this.Remove(name);
			}
			Header header = Header.a(string.Format("{0}: {1}", name, value));
			if (index < base.List.Count)
			{
				this.a(index, header);
				this.b = true;
			}
			else
			{
				header.NeedToRebuild = true;
				this.b(header);
			}
			return true;
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x000D1A9F File Offset: 0x000D0A9F
		internal int d(Header A_0)
		{
			return base.List.IndexOf(A_0);
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000D1AAD File Offset: 0x000D0AAD
		internal void a(int A_0, Header A_1)
		{
			this.b = true;
			A_1.ParentCollection = this;
			base.List.Insert(A_0, A_1);
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x000D1ACA File Offset: 0x000D0ACA
		internal void a(Header A_0)
		{
			base.List.Remove(A_0);
			this.b = true;
		}

		/// <summary>
		/// Removes the header from the collection at the given zero-based index.
		/// <seealso cref="M:MailBee.Mime.HeaderCollection.Remove(System.String)" />
		/// </summary>
		/// <param name="index">The zero-based index of the message header in the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <example>This sample loads the message from .EML file and removes the first header of the message.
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
		/// // When the first header exists...
		/// if (msg.Headers.Count &gt; 0)
		/// {
		/// 	// Remove the first header.
		/// 	msg.Headers.RemoveAt(0);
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
		/// ' When the first header exists...
		/// If (msg.Headers.Count &gt; 0) Then
		/// 	' Remove the first header.
		/// 	msg.Headers.RemoveAt(0)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002C39 RID: 11321 RVA: 0x000D1ADF File Offset: 0x000D0ADF
		public new void RemoveAt(int index)
		{
			base.List.RemoveAt(index);
			this.b = true;
		}

		/// <summary>
		/// Clears the collection of the headers.
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// </summary>
		/// <example>This sample loads the message from .EML file and removes all headers from this message.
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
		/// // Remove all headers.
		/// msg.Headers.Clear();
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
		/// ' Remove all headers.
		/// msg.Headers.Clear()
		/// </code>
		/// </example>
		// Token: 0x06002C3A RID: 11322 RVA: 0x000D1AF4 File Offset: 0x000D0AF4
		public new void Clear()
		{
			base.List.Clear();
			this.b = true;
		}

		/// <summary>
		/// Removes the header from the collection by the given name.
		/// <seealso cref="M:MailBee.Mime.HeaderCollection.RemoveAt(System.Int32)" />
		/// </summary>
		/// <param name="name">The name of the header.</param>
		/// <returns>
		/// <b>true</b> if the header with the specified name was found and removed; otherwise, <b>false</b>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// All headers having the specified name will be removed from the collection. To remove only one header having the specified name
		/// the developer should use the <see cref="M:MailBee.Mime.HeaderCollection.RemoveAt(System.Int32)" /> method.
		/// </para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and removes Subject header from this message.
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
		/// // When specified header exists...
		/// if (msg.Headers["Subject"] != null)
		/// {
		/// 	// Remove the specified header.
		/// 	msg.Headers.Remove("Subject");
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
		/// ' When specified header exists...
		/// If Not msg.Headers("Subject") Is Nothing Then
		/// 	' Remove the specified header.
		/// 	msg.Headers.Remove("Subject")
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002C3B RID: 11323 RVA: 0x000D1B08 File Offset: 0x000D0B08
		public bool Remove(string name)
		{
			if (name == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			int i = 0;
			bool flag = false;
			while (i < base.Count)
			{
				if (string.Compare(this[i].Name, name, true) == 0)
				{
					this.RemoveAt(i);
					flag = true;
				}
				else
				{
					i++;
				}
			}
			return flag;
		}

		/// <summary>
		/// Removes any custom headers from the collection of the message headers.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// </summary>
		/// <remarks>
		/// Removes the <see cref="T:MailBee.Mime.Header" /> objects with non-standard names from the collection of the message headers.
		/// The following headers are standard (and thus will not be removed by this method):
		/// <list type="bullet">
		/// <item><description>BCC</description></item>
		/// <item><description>CC</description></item>
		/// <item><description>Content-Type</description></item>
		/// <item><description>Date</description></item>
		/// <item><description>From</description></item>
		/// <item><description>Message-ID</description></item>
		/// <item><description>MIME-Version</description></item>
		/// <item><description>Organization</description></item>
		/// <item><description>Reply-To</description></item>
		/// <item><description>Return-Path</description></item>
		/// <item><description>Subject</description></item>
		/// <item><description>To</description></item>
		/// <item><description>X-Mailer</description></item>
		/// <item><description>X-MSMail-Priority</description></item>
		/// <item><description>X-Priority</description></item>
		/// </list>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and removes the custom headers from this message.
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
		/// // Remove all non-standard headers from the collection.
		/// msg.Headers.RemoveCustomHeaders();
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
		/// ' Remove all non-standard headers from the collection.
		/// msg.Headers.RemoveCustomHeaders()
		/// </code>
		/// </example>
		// Token: 0x06002C3C RID: 11324 RVA: 0x000D1B54 File Offset: 0x000D0B54
		public void RemoveCustomHeaders()
		{
			StringCollection stringCollection = new StringCollection();
			stringCollection.AddRange(global::a.i.f.a);
			HeaderCollection headerCollection = new HeaderCollection();
			foreach (object obj in base.List)
			{
				Header header = (Header)obj;
				if (!stringCollection.Contains(header.Name.ToLower()))
				{
					headerCollection.b(header);
				}
			}
			foreach (object obj2 in headerCollection)
			{
				Header header2 = (Header)obj2;
				base.List.Remove(header2);
				this.b = true;
			}
		}

		/// <summary>
		/// Removes all route headers from the collection.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// </summary>
		/// <remarks>
		/// Removes all <see cref="T:MailBee.Mime.Header" /> objects having <i>Return-Path</i> or <i>Received</i> names.
		/// </remarks>
		/// <example>The following example demonstrates how the all route headers can be removed:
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
		/// // Remove all route headers.
		/// msg.Headers.RemoveRouteHeaders();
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
		/// ' Remove all route headers.
		/// msg.Headers.RemoveRouteHeaders()
		/// </code>
		/// </example>
		// Token: 0x06002C3D RID: 11325 RVA: 0x000D1C30 File Offset: 0x000D0C30
		public void RemoveRouteHeaders()
		{
			StringCollection stringCollection = new StringCollection();
			string[] array = new string[] { "return-path", "received" };
			stringCollection.AddRange(array);
			HeaderCollection headerCollection = new HeaderCollection();
			foreach (object obj in base.List)
			{
				Header header = (Header)obj;
				if (stringCollection.Contains(header.Name.ToLower()))
				{
					headerCollection.b(header);
				}
			}
			foreach (object obj2 in headerCollection)
			{
				Header header2 = (Header)obj2;
				base.List.Remove(header2);
				this.b = true;
			}
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x000D1D24 File Offset: 0x000D0D24
		internal bool c(Header A_0)
		{
			return base.List.Contains(A_0);
		}

		/// <summary>
		/// Checks whether a header with the given name exists in the collection.
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <param name="name">The name of the header.</param>
		/// <returns>
		/// <b>true</b> if the collection contains the header with the specified name; otherwise, <b>false</b>.
		/// </returns>
		/// <example>This sample creates the new message and adds a custom header if it does not yet exist.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// MailMessage msg = new MailMessage();
		/// if (!msg.Headers.Exists("X-MyHeader"))
		/// {
		/// 	msg.Headers.Add("X-MyHeader", "some value for the header", false);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim msg As New MailMessage
		/// If (Not msg.Headers.Exists("X-MyHeader")) Then
		/// 	msg.Headers.Add("X-MyHeader", "some value for the header", False)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002C3F RID: 11327 RVA: 0x000D1D34 File Offset: 0x000D0D34
		public bool Exists(string name)
		{
			if (name == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			using (IEnumerator enumerator = base.List.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (string.Compare(((Header)enumerator.Current).Name, name, true) == 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x000D1DA8 File Offset: 0x000D0DA8
		internal Header a(string A_0)
		{
			foreach (object obj in base.List)
			{
				Header header = (Header)obj;
				if (header.Name != null && header.Name != null && string.Compare(header.Name, A_0, true) == 0)
				{
					return header;
				}
			}
			return null;
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x000D1E20 File Offset: 0x000D0E20
		internal int a(string A_0, int A_1)
		{
			for (int i = A_1; i > -1; i--)
			{
				Header header = (Header)base.List[i];
				if (header.Name != null && header.Name != null && string.Compare(header.Name, A_0, true) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x000D1E70 File Offset: 0x000D0E70
		internal static HeaderCollection a(string A_0, MimePart A_1)
		{
			HeaderCollection headerCollection = new HeaderCollection(A_1);
			headerCollection.c.a(A_0);
			if (A_0 == null || A_0.Length == 0)
			{
				return headerCollection;
			}
			StringCollection stringCollection = new StringCollection();
			foreach (string text in A_0.Split(new char[] { '\n' }))
			{
				if (text.Length > 0)
				{
					if (text[text.Length - 1] == '\r')
					{
						stringCollection.Add(text.Substring(0, text.Length - 1));
					}
					else
					{
						stringCollection.Add(text);
					}
				}
			}
			int j = 0;
			while (j < stringCollection.Count)
			{
				if (stringCollection[j].Length > 0 && (stringCollection[j][0] == ' ' || stringCollection[j][0] == '\t') && j > 0)
				{
					StringCollection stringCollection2 = stringCollection;
					int i = j - 1;
					stringCollection2[i] += string.Format(CultureInfo.InvariantCulture, "\r\n{0}", new object[] { stringCollection[j] });
					stringCollection.RemoveAt(j);
				}
				else
				{
					j++;
				}
			}
			Encoding encoding = null;
			if (A_1 != null && A_1.ParentMessage != null && A_1.ParentMessage.Parser != null)
			{
				encoding = A_1.ParentMessage.Parser.EncodingOverride;
			}
			foreach (string text2 in stringCollection)
			{
				Header header = Header.a(text2, true, encoding);
				if (header != null)
				{
					headerCollection.b(header);
				}
			}
			headerCollection.b = false;
			return headerCollection;
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x000D2030 File Offset: 0x000D1030
		internal string a()
		{
			if (!this.NeedToRebuild)
			{
				if (this.a != null && this.a.ParentMessage != null && this.a.ParentMessage.Charset != null && this.a.ParentMessage.Charset.Length > 0)
				{
					Encoding encoding = bb.a(this.a.ParentMessage.Charset);
					if (global::a.i.h.a(encoding))
					{
						encoding = Encoding.UTF8;
					}
					bool flag = true;
					for (int i = 0; i < this.c.c().Length; i++)
					{
						if (this.c.c()[i] > '\u007f')
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						encoding = Encoding.ASCII;
					}
					global::a.i.i i2 = new global::a.i.i(this.c.c(), encoding);
					this.c.a(Global.DefaultEncoding.GetString(i2.g(), 0, i2.g().Length));
				}
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in base.List)
				{
					Header header = (Header)obj;
					if (header.Value != null && header.Value.Length != 0)
					{
						if (this.a != null && this.a.ParentMessage != null)
						{
							string charset = this.a.ParentMessage.Charset;
							if (charset == null || charset == string.Empty)
							{
								stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}\r\n", new object[] { header.a(MailTransferEncoding.QuotedPrintable, global::a.i.h.b(Global.DefaultEncoding)) }));
							}
							else
							{
								header.NeedToEncode = true;
								stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}\r\n", new object[] { header.a(MailTransferEncoding.QuotedPrintable, charset) }));
							}
						}
						else
						{
							stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}\r\n", new object[] { header.a(MailTransferEncoding.None, global::a.i.h.b(Global.DefaultEncoding)) }));
						}
					}
				}
				this.c.a(stringBuilder.Append("\r\n").ToString());
			}
			return this.c.c();
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000D22B4 File Offset: 0x000D12B4
		internal void a(XmlWriter A_0)
		{
			A_0.WriteStartElement("Headers");
			foreach (object obj in base.List)
			{
				((Header)obj).a(A_0);
			}
			A_0.WriteEndElement();
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x000D231C File Offset: 0x000D131C
		internal static HeaderCollection b(XmlReader A_0)
		{
			HeaderCollection headerCollection = new HeaderCollection();
			A_0.Read();
			while (A_0.Name == "Header")
			{
				headerCollection.b(Header.b(A_0));
			}
			A_0.Read();
			headerCollection.a();
			return headerCollection;
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x000D2368 File Offset: 0x000D1368
		internal Task b(XmlWriter A_0)
		{
			HeaderCollection.b b;
			b.d = this;
			b.c = A_0;
			b.b = AsyncTaskMethodBuilder.Create();
			b.a = -1;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<HeaderCollection.b>(ref b);
			return b.b.Task;
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x000D23B8 File Offset: 0x000D13B8
		internal static Task<HeaderCollection> a(XmlReader A_0)
		{
			HeaderCollection.a a;
			a.c = A_0;
			a.b = AsyncTaskMethodBuilder<HeaderCollection>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<HeaderCollection> asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<HeaderCollection.a>(ref a);
			return a.b.Task;
		}

		// Token: 0x04001EAE RID: 7854
		private MimePart a;

		// Token: 0x04001EAF RID: 7855
		private bool b;

		// Token: 0x04001EB0 RID: 7856
		private global::a.i.i c = new global::a.i.i();
	}
}
