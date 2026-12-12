using System;
using System.Collections;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for examining the collection of <see cref="T:MailBee.Mime.MimePart" /> objects.
	/// <seealso cref="T:MailBee.Mime.MimePart" />
	/// </summary>
	/// <example>This sample loads the message from .EML file and displays Content-Type of all MIME parts.
	/// <code lang="C#">
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class)
	///
	/// // Load the message from file.
	/// MailMessage msg = new MailMessage();
	/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
	///
	/// // For every part...
	/// foreach (MimePart part in msg.MimePartTree.GetAllParts())
	/// {
	/// 	// ...show its Content-Type.
	/// 	Console.WriteLine("The type is " + part.ContentType);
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
	/// ' For every part...
	/// For Each part As MimePart In msg.MimePartTree.GetAllParts()
	/// 	' ...show its Content-Type.
	/// 	Console.WriteLine("The type is " &amp; part.ContentType)
	/// Next
	/// </code>
	/// </example>
	// Token: 0x02000566 RID: 1382
	public class MimePartCollection : CollectionBase
	{
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x000DD54C File Offset: 0x000DC54C
		// (set) Token: 0x06002DD4 RID: 11732 RVA: 0x000DD5B4 File Offset: 0x000DC5B4
		internal bool NeedToRebuild
		{
			get
			{
				using (IEnumerator enumerator = base.List.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((MimePart)enumerator.Current).NeedToRebuild)
						{
							this.a = true;
							break;
						}
					}
				}
				return this.a;
			}
			set
			{
				foreach (object obj in base.List)
				{
					((MimePart)obj).NeedToRebuild = value;
				}
				this.a = value;
			}
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x000DD614 File Offset: 0x000DC614
		internal MimePartCollection()
		{
		}

		/// <summary>
		/// Gets the MIME part at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index of the MIME part in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.Mime.MimePart" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <example>This sample loads the message from .EML file and displays Content-Type of
		/// all MIME parts.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// MimePartCollection subParts = msg.MimePartTree.GetAllParts();
		/// for (int i = 0; i &lt; subParts.Count; i++)
		/// {
		/// 	MimePart part = subParts[i];
		/// 	Console.WriteLine(part.ContentType);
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
		/// Dim i As Integer
		/// Dim subParts As MimePartCollection = msg.MimePartTree.GetAllParts()
		/// For i = 0 To subParts.Count - 1
		/// 	Dim part As MimePart = subParts(i)
		/// 	Console.WriteLine(part.ContentType)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x17000589 RID: 1417
		public MimePart this[int index]
		{
			get
			{
				return (MimePart)base.List[index];
			}
		}

		/// <summary>
		/// Gets the MIME part by the specified Content-Type.
		/// </summary>
		/// <param name="name">The Content-Type of the MIME part to be searched in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.Mime.MimePart" /> object which has <see cref="P:MailBee.Mime.MimePart.ContentType" /> value equal to the specified <paramref name="name" />;
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the collection does not contain such <see cref="T:MailBee.Mime.MimePart" /> objects.
		/// </value>
		/// <remarks>
		/// <para>The search is case-sensitive. For instance, if <paramref name="name" /> is <i>text/plain</i> while
		/// <see cref="P:MailBee.Mime.MimePart.ContentType" /> of the MIME part is <i>TEXT/PLAIN</i>, that <see cref="T:MailBee.Mime.MimePart" />
		/// object will still be returned.</para>
		/// <para>If multiple <see cref="T:MailBee.Mime.MimePart" /> objects in the collection meet the specified search condition, only the first found object
		/// will be returned.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the size of XML body of the message if any.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// MimePart xmlPart = msg.MimePartTree.GetAllParts()["text/xml"];
		/// if (xmlPart != null)
		/// {
		/// 	Console.WriteLine(xmlPart.Size.ToString());
		/// }
		/// else
		/// {
		/// 	Console.WriteLine("No such MimePart.");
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
		/// Dim xmlPart As MimePart = msg.MimePartTree.GetAllParts()("text/xml")
		/// If Not xmlPart Is Nothing Then
		/// 	Console.WriteLine(xmlPart.Size.ToString())
		/// Else
		/// 	Console.WriteLine("No such MimePart.")
		/// End If
		/// </code>
		/// </example>
		// Token: 0x1700058A RID: 1418
		public MimePart this[string name]
		{
			get
			{
				foreach (object obj in base.List)
				{
					MimePart mimePart = (MimePart)obj;
					if (mimePart.ContentTypeHeader != null && mimePart.ContentTypeHeader.Value != null && string.Compare(mimePart.ContentTypeHeader.Value, name, true) == 0)
					{
						return mimePart;
					}
				}
				return null;
			}
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x000DD6B4 File Offset: 0x000DC6B4
		internal int b(MimePart A_0)
		{
			this.a = true;
			return base.List.Add(A_0);
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x000DD6C9 File Offset: 0x000DC6C9
		internal int d(MimePart A_0)
		{
			return base.List.IndexOf(A_0);
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x000DD6D7 File Offset: 0x000DC6D7
		internal void a(int A_0, MimePart A_1)
		{
			base.List.Insert(A_0, A_1);
			this.a = true;
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000DD6ED File Offset: 0x000DC6ED
		internal void a(MimePart A_0)
		{
			base.List.Remove(A_0);
			this.a = true;
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x000DD702 File Offset: 0x000DC702
		internal void b()
		{
			base.List.Clear();
			this.a = true;
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000DD716 File Offset: 0x000DC716
		internal void a(int A_0)
		{
			base.List.RemoveAt(A_0);
			this.a = true;
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x000DD72B File Offset: 0x000DC72B
		internal bool c(MimePart A_0)
		{
			return base.List.Contains(A_0);
		}

		// Token: 0x04001FA1 RID: 8097
		private bool a;
	}
}
