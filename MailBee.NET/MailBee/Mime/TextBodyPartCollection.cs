using System;
using System.Collections;
using System.Text;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for managing and examining the collection of <see cref="T:MailBee.Mime.TextBodyPart" /> objects.
	/// <seealso cref="P:MailBee.Mime.MailMessage.BodyParts" />
	/// <seealso cref="T:MailBee.Mime.TextBodyPart" />
	/// </summary>
	/// <remarks>
	/// To access text parts of the message, use <see cref="P:MailBee.Mime.MailMessage.BodyParts">MailMessage.BodyParts</see> property.
	/// Also, <see cref="T:MailBee.Mime.MailMessage" /> object provides <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> and <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" />
	/// properties for quick access to the HTML and plain-text body of the message.
	/// </remarks>
	/// <example>This sample loads the message from .EML file and displays the contents of all text parts of this message.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class).
	/// MailMessage msg = new MailMessage();
	/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
	/// foreach (TextBodyPart textPart in msg.BodyParts)
	/// {
	/// 	Console.WriteLine("Part type: " + textPart.AsMimePart.ContentType);
	/// 	Console.WriteLine(textPart.Text);
	/// 	Console.WriteLine();
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.Mime
	///
	/// ' The actual code (put it into a method of your class).
	/// ' Load the message from file.
	/// Dim msg As New MailMessage
	/// msg.LoadMessage("C:\Docs\TestMail.eml")
	/// For Each textPart As TextBodyPart In msg.BodyParts
	/// 	Console.WriteLine("Part type: " &amp; textPart.AsMimePart.ContentType)
	/// 	Console.WriteLine(textPart.Text)
	/// 	Console.WriteLine()
	/// Next
	/// </code>
	/// </example>
	// Token: 0x0200056A RID: 1386
	public class TextBodyPartCollection : CollectionBase
	{
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06002E02 RID: 11778 RVA: 0x000DDB8C File Offset: 0x000DCB8C
		// (set) Token: 0x06002E03 RID: 11779 RVA: 0x000DDB94 File Offset: 0x000DCB94
		internal bool NeedToRebuild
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

		// Token: 0x06002E04 RID: 11780 RVA: 0x000DDBA0 File Offset: 0x000DCBA0
		internal TextBodyPartCollection()
		{
			this.b.IsCollectionMember = false;
			this.b.RootCollection = this;
			this.c.IsCollectionMember = false;
			this.c.RootCollection = this;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x000DDC03 File Offset: 0x000DCC03
		internal TextBodyPartCollection(MailMessage A_0)
			: this()
		{
			this.d = A_0;
		}

		/// <summary>
		/// Gets a reference to the HTML text part of the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.BodyParts" />
		/// </summary>
		/// <value>
		/// A reference to <see cref="T:MailBee.Mime.TextBodyPart" /> object representing the HTML body and its headers.
		/// </value>
		/// <remarks>
		/// <para>If the message contains more than one HTML body, this property will return the first found.
		/// If the message does not contain HTML body, accessing this property will create new one.</para>
		/// <para>If the above behaviour is not suitable for your case, you can always iterate through the collection
		/// and examine each text part as it appears in the message.</para>
		/// </remarks>
		/// <example>This sample creates a new message with HTML body part and saves this message to disk.
		/// In real-world apps, however, it would be easier to set HTML body contents using <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> property.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.BodyParts.Html.Text = "&lt;i&gt;Hello&lt;/i&gt;, &lt;b&gt;World&lt;/b&gt;!";
		/// msg.SaveMessage(@"C:\Docs\TestMail.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.BodyParts.Html.Text = "&lt;i&gt;Hello&lt;/i&gt;, &lt;b&gt;World&lt;/b&gt;!"
		/// msg.SaveMessage("C:\Docs\TestMail.eml")
		/// </code>
		/// </example>
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06002E06 RID: 11782 RVA: 0x000DDC12 File Offset: 0x000DCC12
		public TextBodyPart Html
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets a reference to the plain-text part of the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.BodyParts" />
		/// </summary>
		/// <value>
		/// A reference to <see cref="T:MailBee.Mime.TextBodyPart" /> object representing the plain-text body and its headers.
		/// </value>
		/// <remarks>
		/// <para>If the message contains more than one plain-text body, this property will return the first found.
		/// If the message does not contain plain-text body, accessing this property will create new one.</para>
		/// <para>If the above behaviour is not suitable for your case, you can always iterate through the collection
		/// and examine each text part as it appears in the message.</para>
		/// </remarks>
		/// <example>This sample creates a new message with the plain-text body and saves it to disk.
		/// In real-world apps, however, it would be easier to set plain-text body contents using <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" /> property.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)�
		/// MailMessage msg = new MailMessage();
		/// msg.BodyParts.Plain.Text = "Hello, World!";
		/// msg.SaveMessage(@"C:\Docs\TestMail.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.BodyParts.Plain.Text = "Hello, World!"
		/// msg.SaveMessage("C:\Docs\TestMail.eml")
		/// </code>
		/// </example>
		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06002E07 RID: 11783 RVA: 0x000DDC1A File Offset: 0x000DCC1A
		public TextBodyPart Plain
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:MailBee.Mime.TextBodyPart" /> object in the collection at the specified zero-based index.
		/// <seealso cref="T:MailBee.Mime.TextBodyPart" />
		/// </summary>
		/// <param name="index">The zero-based index of the text part in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.Mime.TextBodyPart" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <example>This sample loads the message from .EML file and displays the content of the first text body of the message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// if (msg.BodyParts.Count &gt; 0)
		/// {
		/// 	Console.WriteLine(msg.BodyParts[0].Text);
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
		/// If (msg.BodyParts.Count &gt; 0) Then
		/// 	Console.WriteLine(msg.BodyParts(0).Text)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x1700059D RID: 1437
		public TextBodyPart this[int index]
		{
			get
			{
				return (TextBodyPart)base.List[index];
			}
			set
			{
				base.List[index] = value;
				if (this.d != null)
				{
					this.d.MimeParts.NeedToRebuild = true;
				}
				this.a = true;
			}
		}

		/// <summary>
		/// Gets a reference to the <see cref="T:MailBee.Mime.TextBodyPart" /> object representing the text part of the specified content type.
		/// <seealso cref="P:MailBee.Mime.MailMessage.ContentType" />
		/// </summary>
		/// <param name="contentType">A string containing the content type of the text part to be searched (such as <i>text/plain</i>).</param>
		/// <value>
		/// A <see cref="T:MailBee.Mime.TextBodyPart" /> object  representing the text part of the specified content type, or
		/// a null reference (<b>Nothing</b> in Visual Basic) if the text part of the specified content type does not exist in the collection.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="contentType" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample loads the message from .EML file and displays the contents of XML body of the message (if any).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// if (msg.BodyParts["text/xml"] != null)
		/// {
		/// 	Console.WriteLine(msg.BodyParts["text/xml"].Text);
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
		/// If Not msg.BodyParts("text/xml") Is Nothing Then
		/// 	Console.WriteLine(msg.BodyParts("text/xml").Text)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x1700059E RID: 1438
		public TextBodyPart this[string contentType]
		{
			get
			{
				if (contentType == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				foreach (object obj in base.List)
				{
					TextBodyPart textBodyPart = (TextBodyPart)obj;
					if (textBodyPart.Headers.a("Content-Type") != null && string.Compare(textBodyPart.Headers.a("Content-Type").Value, contentType, true) == 0)
					{
						return textBodyPart;
					}
				}
				return null;
			}
		}

		/// <overloads>Adds a text body part to the collection.</overloads>
		/// <summary>
		/// Adds the specified <see cref="T:MailBee.Mime.TextBodyPart" /> object to the collection.
		/// <seealso cref="T:MailBee.Mime.TextBodyPart" />
		/// </summary>
		/// <param name="part">A <see cref="T:MailBee.Mime.TextBodyPart" /> object to be added.</param>
		/// <returns>A reference to the added text body part (which is <paramref name="part" /> object).</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="part" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample creates a new message, loads another message from .EML file, and adds
		/// all text parts of the second message to the <see cref="T:MailBee.Mime.TextBodyPartCollection" /> of the first message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg1 = new MailMessage();
		/// MailMessage msg2 = new MailMessage();
		/// msg2.LoadMessage(@"C:\Docs\TestMail.eml");
		/// for (int i = 0; i &lt; msg2.BodyParts.Count; i++)
		/// {
		/// 	msg1.BodyParts.Add(msg2.BodyParts[i]);
		/// }
		/// msg1.SaveMessage(@"C:\Temp\Result.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim i As Integer
		/// Dim msg1 As New MailMessage
		/// Dim msg2 As New MailMessage
		/// msg2.LoadMessage("C:\Docs\TestMail.eml")
		/// For i = 0 To msg2.BodyParts.Count - 1
		/// 	msg1.BodyParts.Add(msg2.BodyParts(i))
		/// Next
		/// msg1.SaveMessage("C:\Temp\Result.eml")
		/// </code>
		/// </example>
		// Token: 0x06002E0B RID: 11787 RVA: 0x000DDCF8 File Offset: 0x000DCCF8
		public TextBodyPart Add(TextBodyPart part)
		{
			return this.a(part, false);
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x000DDD04 File Offset: 0x000DCD04
		private TextBodyPart a(TextBodyPart A_0, bool A_1)
		{
			if (A_0 == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if ((string.Compare(A_0.AsMimePart.ContentType, "text/plain", true) == 0 || A_0.AsMimePart.ContentType == string.Empty) && !this.b.IsCollectionMember)
			{
				if (this.d != null && this.d.Parser != null && this.d.Parser.FixCrLf)
				{
					StringBuilder stringBuilder = new StringBuilder(A_0.Text);
					stringBuilder.Replace("\r", "");
					stringBuilder.Replace("\n", "\r\n");
					A_0.Text = stringBuilder.ToString();
				}
				this.b = A_0;
			}
			if (string.Compare(A_0.AsMimePart.ContentType, "text/html", true) == 0 && !this.c.IsCollectionMember)
			{
				this.c = A_0;
			}
			if (A_1)
			{
				base.List.Insert(0, A_0);
			}
			else
			{
				base.List.Add(A_0);
			}
			A_0.RootCollection = this;
			A_0.AsMimePart.ParentMessage = this.d;
			A_0.IsCollectionMember = true;
			if (this.d != null)
			{
				if (!this.d.MimeParts.c(A_0.AsMimePart))
				{
					this.d.MimeParts.b(A_0.AsMimePart);
					this.a = true;
				}
				if (this.d.Charset != null && this.d.Charset.Length != 0 && (A_0.Charset == null || A_0.Charset == string.Empty))
				{
					A_0.CharsetInternal = this.d.Charset;
				}
			}
			return A_0;
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000DDEB6 File Offset: 0x000DCEB6
		internal TextBodyPart c(TextBodyPart A_0)
		{
			return this.a(A_0, true);
		}

		/// <summary>
		/// Creates a new text body part of the specified content type and appends it to the collection.
		/// <seealso cref="T:MailBee.Mime.TextBodyPart" />
		/// </summary>
		/// <param name="contentType">A string specifying the content type of the text part to be created.</param>
		/// <returns>A reference to the newly added text body part.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="contentType" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample creates a new message, adds XML part to the message, and saves this message to disk.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.BodyParts.Add("text/xml");
		/// msg.BodyParts["text/xml"].Text = "&lt;?xml version=\"1.0\" ?&gt;";
		/// msg.SaveMessage(@"C:\Temp\TestMail.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.BodyParts.Add("text/xml")
		/// msg.BodyParts("text/xml").Text = "&lt;?xml version=""1.0"" ?&gt;"
		/// msg.SaveMessage("C:\Temp\TestMail.eml")
		/// </code>
		/// </example>
		// Token: 0x06002E0E RID: 11790 RVA: 0x000DDEC0 File Offset: 0x000DCEC0
		public TextBodyPart Add(string contentType)
		{
			return this.Add(contentType, null, false);
		}

		/// <summary>
		/// Creates a new text body part having the specified parameters and appends it to the collection.
		/// <seealso cref="T:MailBee.Mime.TextBodyPart" />
		/// </summary>
		/// <param name="contentType">A string specifying the content type of the text part to be created.</param>
		/// <param name="customHeaders">A reference to the collection of user-defined headers to be placed into the header section of the text part,
		/// a null reference (<b>Nothing</b> in Visual Basic) if no user-defined headers available.</param>
		/// <param name="noDefaultHeaders">Indicates whether to add the standard headers.</param>
		/// <returns>A reference to the newly added text body part.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="contentType" /> is a null reference (<b>Nothing</b> in Visual Basic) and <paramref name="noDefaultHeaders" /> is <b>false</b>.</exception>
		/// <remarks>
		/// By default, the newly created text part will contain Content-Type and (optionally) Content-Transfer-Encoding headers.
		/// If <paramref name="noDefaultHeaders" /> was <b>true</b>, these headers will not be added and <paramref name="contentType" /> value will be ignored.
		/// </remarks>
		/// <example>This sample creates a new message, sets plain-text body and alternative XML body with user-defined header, and saves it to disk.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Create a message and set plain-text body.
		/// MailMessage msg = new MailMessage();
		/// msg.BodyPlainText = "See XML body";
		///
		/// // Prepare custom headers for XML part.
		/// HeaderCollection userDefined = new HeaderCollection();
		/// userDefined.Add("Content-Class", "document", true);
		///
		/// // Create XML part and set its contents.
		/// msg.BodyParts.Add("text/xml", userDefined, false).Text = "&lt;?xml version=\"1.0\" ?&gt;";
		///
		/// // Save the message to disk.
		/// msg.SaveMessage(@"C:\Docs\TestMail.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Create a message and set plain-text body.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.BodyPlainText = "See XML body"
		///
		/// ' Prepare custom headers for XML part.
		/// Dim userDefined As HeaderCollection = New HeaderCollection
		/// userDefined.Add("Content-Class", "document", True)
		///
		/// ' Create XML part and set its contents.
		/// msg.BodyParts.Add("text/xml", userDefined, False).Text = "&lt;?xml version=""1.0"" ?&gt;"
		///
		/// ' Save the message to disk.
		/// msg.SaveMessage("C:\Docs\TestMail.eml")
		/// </code>
		/// </example>
		// Token: 0x06002E0F RID: 11791 RVA: 0x000DDECC File Offset: 0x000DCECC
		public TextBodyPart Add(string contentType, HeaderCollection customHeaders, bool noDefaultHeaders)
		{
			if (contentType == null && !noDefaultHeaders)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			TextBodyPart textBodyPart = new TextBodyPart(contentType, customHeaders, noDefaultHeaders);
			return this.Add(textBodyPart);
		}

		/// <summary>
		/// Removes all the text parts from the message.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <example>This sample loads the message from .EML file and removes all the text parts from this message.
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
		/// // Remove all the text parts.
		/// msg.BodyParts.Clear();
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
		/// ' Remove all the text parts.
		/// msg.BodyParts.Clear()
		/// </code>
		/// </example>
		// Token: 0x06002E10 RID: 11792 RVA: 0x000DDEF8 File Offset: 0x000DCEF8
		public new void Clear()
		{
			foreach (object obj in base.List)
			{
				TextBodyPart textBodyPart = (TextBodyPart)obj;
				if (this.d != null && this.d.MimeParts.c(textBodyPart.AsMimePart))
				{
					MimePart.a(this.d.MimePart, textBodyPart.AsMimePart);
					this.d.MimeParts.a(textBodyPart.AsMimePart);
				}
			}
			base.List.Clear();
			this.b = new TextBodyPart("text/plain");
			this.c = new TextBodyPart("text/html");
			this.b.IsCollectionMember = false;
			this.b.RootCollection = this;
			this.c.IsCollectionMember = false;
			this.c.RootCollection = this;
			this.a = true;
		}

		/// <summary>
		/// Removes the text part of the specified content type from the message.
		/// </summary>
		/// <param name="contentType">A string specifying the content type of text part to be removed.</param>
		/// <returns>
		/// <b>true</b> if the <see cref="T:MailBee.Mime.TextBodyPart" /> object having the specified content type was found in the collection;
		/// otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="contentType" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// If more than one text part of the specified content type exist in the collection,
		/// only the first found text part will be deleted. To delete other text body parts of the specified content
		/// type, call this method until it starts returning <b>false</b>.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and removes all HTML text parts from the message.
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
		/// // Remove all HTML parts from the message.
		/// while (msg.BodyParts.Remove("text/html"));
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// ' Remove all HTML parts from the message.
		/// While msg.BodyParts.Remove("text/html")
		/// End While
		/// </code>
		/// </example>
		// Token: 0x06002E11 RID: 11793 RVA: 0x000DDFF8 File Offset: 0x000DCFF8
		public bool Remove(string contentType)
		{
			if (contentType == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			TextBodyPart textBodyPart = this[contentType];
			if (this.b(textBodyPart))
			{
				this.a(textBodyPart);
				return true;
			}
			return false;
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x000DE02C File Offset: 0x000DD02C
		internal void a(TextBodyPart A_0)
		{
			if (A_0 == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Remove(A_0);
			if (this.d != null && this.d.MimeParts.c(A_0.AsMimePart))
			{
				this.d.MimeParts.a(A_0.AsMimePart);
				MimePart.a(this.d.MimePart, A_0.AsMimePart);
			}
			this.a = true;
		}

		/// <summary>
		/// Removes the text part at the specified zero-based index from the collection.
		/// </summary>
		/// <param name="index">The zero-based index of the text part in the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <example>This sample loads the message from .EML file and removes the first text part of this message.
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
		/// // Remove the first body part from the collection.
		/// if (msg.BodyParts.Count &gt; 0)
		/// {
		/// 	msg.BodyParts.RemoveAt(0);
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
		/// ' Remove the first body part from the collection.
		/// If (msg.BodyParts.Count &gt; 0) Then
		/// 	msg.BodyParts.RemoveAt(0)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002E13 RID: 11795 RVA: 0x000DE0A4 File Offset: 0x000DD0A4
		public new void RemoveAt(int index)
		{
			TextBodyPart textBodyPart = (TextBodyPart)base.List[index];
			this.a(textBodyPart);
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000DE0CA File Offset: 0x000DD0CA
		internal bool b(TextBodyPart A_0)
		{
			return base.List.Contains(A_0);
		}

		// Token: 0x04001FAF RID: 8111
		private bool a;

		// Token: 0x04001FB0 RID: 8112
		private TextBodyPart b = new TextBodyPart("text/plain");

		// Token: 0x04001FB1 RID: 8113
		private TextBodyPart c = new TextBodyPart("text/html");

		// Token: 0x04001FB2 RID: 8114
		private MailMessage d;
	}
}
