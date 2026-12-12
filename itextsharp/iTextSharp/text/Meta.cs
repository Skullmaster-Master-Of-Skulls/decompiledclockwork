using System;
using System.Collections.Generic;
using System.Text;

namespace iTextSharp.text
{
	/// <summary>
	/// This is an Element that contains
	/// some meta information about the document.
	/// </summary>
	/// <remarks>
	/// An object of type Meta can not be constructed by the user.
	/// Userdefined meta information should be placed in a Header-object.
	/// Meta is reserved for: Subject, Keywords, Author, Title, Producer
	/// and Creationdate information.
	/// </remarks>
	/// <seealso cref="T:iTextSharp.text.Element" />
	/// <seealso cref="T:iTextSharp.text.Header" />
	// Token: 0x020003BC RID: 956
	public class Meta : IElement
	{
		/// <summary>
		/// Constructs a Meta.
		/// </summary>
		/// <param name="type">the type of meta-information</param>
		/// <param name="content">the content</param>
		// Token: 0x06002138 RID: 8504 RVA: 0x000C9684 File Offset: 0x000C8684
		public Meta(int type, string content)
		{
			this.type = type;
			this.content = new StringBuilder(content);
		}

		/// <summary>
		/// Constructs a Meta.
		/// </summary>
		/// <param name="tag">the tagname of the meta-information</param>
		/// <param name="content">the content</param>
		// Token: 0x06002139 RID: 8505 RVA: 0x000C969F File Offset: 0x000C869F
		public Meta(string tag, string content)
		{
			this.type = Meta.GetType(tag);
			this.content = new StringBuilder(content);
		}

		/// <summary>
		/// Processes the element by adding it (or the different parts) to a
		/// IElementListener.
		/// </summary>
		/// <param name="listener">the IElementListener</param>
		/// <returns>true if the element was processed successfully</returns>
		// Token: 0x0600213A RID: 8506 RVA: 0x000C96C0 File Offset: 0x000C86C0
		public bool Process(IElementListener listener)
		{
			bool flag;
			try
			{
				flag = listener.Add(this);
			}
			catch (DocumentException)
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Gets the type of the text element.
		/// </summary>
		/// <value>a type</value>
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x0600213B RID: 8507 RVA: 0x000C96F0 File Offset: 0x000C86F0
		public int Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// Gets all the chunks in this element.
		/// </summary>
		/// <value>an ArrayList</value>
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x000C96F8 File Offset: 0x000C86F8
		public List<Chunk> Chunks
		{
			get
			{
				return new List<Chunk>();
			}
		}

		/// @see com.lowagie.text.Element#isContent()
		/// @since   iText 2.0.8
		// Token: 0x0600213D RID: 8509 RVA: 0x000C96FF File Offset: 0x000C86FF
		public bool IsContent()
		{
			return false;
		}

		/// @see com.lowagie.text.Element#isNestable()
		/// @since   iText 2.0.8
		// Token: 0x0600213E RID: 8510 RVA: 0x000C9702 File Offset: 0x000C8702
		public bool IsNestable()
		{
			return false;
		}

		/// <summary>
		/// appends some text to this Meta.
		/// </summary>
		/// <param name="str">a string</param>
		/// <returns>a StringBuilder</returns>
		// Token: 0x0600213F RID: 8511 RVA: 0x000C9705 File Offset: 0x000C8705
		public StringBuilder Append(string str)
		{
			return this.content.Append(str);
		}

		/// <summary>
		/// Returns the content of the meta information.
		/// </summary>
		/// <value>a string</value>
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x000C9713 File Offset: 0x000C8713
		public string Content
		{
			get
			{
				return this.content.ToString();
			}
		}

		/// <summary>
		/// Returns the name of the meta information.
		/// </summary>
		/// <value>a string</value>
		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x000C9720 File Offset: 0x000C8720
		public virtual string Name
		{
			get
			{
				switch (this.type)
				{
				case 1:
					return "title";
				case 2:
					return "subject";
				case 3:
					return "keywords";
				case 4:
					return "author";
				case 5:
					return "producer";
				case 6:
					return "creationdate";
				default:
					return "unknown";
				}
			}
		}

		/// <summary>
		/// Returns the name of the meta information.
		/// </summary>
		/// <param name="tag">name to match</param>
		/// <returns>a string</returns>
		// Token: 0x06002142 RID: 8514 RVA: 0x000C9780 File Offset: 0x000C8780
		public static int GetType(string tag)
		{
			if ("subject".Equals(tag))
			{
				return 2;
			}
			if ("keywords".Equals(tag))
			{
				return 3;
			}
			if ("author".Equals(tag))
			{
				return 4;
			}
			if ("title".Equals(tag))
			{
				return 1;
			}
			if ("producer".Equals(tag))
			{
				return 5;
			}
			if ("creationdate".Equals(tag))
			{
				return 6;
			}
			return 0;
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x000C97E8 File Offset: 0x000C87E8
		public override string ToString()
		{
			return base.ToString();
		}

		/// <summary> This is the type of Meta-information this object contains. </summary>
		// Token: 0x040016EF RID: 5871
		private int type;

		/// <summary> This is the content of the Meta-information. </summary>
		// Token: 0x040016F0 RID: 5872
		private StringBuilder content;
	}
}
