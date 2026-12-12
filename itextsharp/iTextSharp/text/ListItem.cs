using System;

namespace iTextSharp.text
{
	/// <summary>
	/// A ListItem is a Paragraph
	/// that can be added to a List.
	/// </summary>
	/// <example>
	/// <B>Example 1:</B>
	/// <code>
	/// List list = new List(true, 20);
	/// list.Add(<strong>new ListItem("First line")</strong>);
	/// list.Add(<strong>new ListItem("The second line is longer to see what happens once the end of the line is reached. Will it start on a new line?")</strong>);
	/// list.Add(<strong>new ListItem("Third line")</strong>);
	/// </code>
	///
	/// The result of this code looks like this:
	/// <OL>
	///        <LI>
	///            First line
	///        </LI>
	///        <LI>
	///            The second line is longer to see what happens once the end of the line is reached. Will it start on a new line?
	///        </LI>
	///        <LI>
	///            Third line
	///        </LI>
	///    </OL>
	///
	/// <B>Example 2:</B>
	/// <code>
	/// List overview = new List(false, 10);
	/// overview.Add(<strong>new ListItem("This is an item")</strong>);
	/// overview.Add("This is another item");
	/// </code>
	///
	/// The result of this code looks like this:
	/// <UL>
	///        <LI>
	///            This is an item
	///        </LI>
	///        <LI>
	///            This is another item
	///        </LI>
	///    </UL>
	/// </example>
	/// <seealso cref="T:iTextSharp.text.Element" />
	/// <seealso cref="T:iTextSharp.text.List" />
	/// <seealso cref="T:iTextSharp.text.Paragraph" />
	// Token: 0x020004F1 RID: 1265
	public class ListItem : Paragraph
	{
		/// <summary>
		/// Constructs a ListItem.
		/// </summary>
		// Token: 0x06002B3B RID: 11067 RVA: 0x00105F08 File Offset: 0x00104F08
		public ListItem()
		{
		}

		/// <summary>
		///    Constructs a ListItem with a certain leading.
		/// </summary>
		/// <param name="leading">the leading</param>
		// Token: 0x06002B3C RID: 11068 RVA: 0x00105F10 File Offset: 0x00104F10
		public ListItem(float leading)
			: base(leading)
		{
		}

		/// <summary>
		/// Constructs a ListItem with a certain Chunk.
		/// </summary>
		/// <param name="chunk">a Chunk</param>
		// Token: 0x06002B3D RID: 11069 RVA: 0x00105F19 File Offset: 0x00104F19
		public ListItem(Chunk chunk)
			: base(chunk)
		{
		}

		/// <summary>
		/// Constructs a ListItem with a certain string.
		/// </summary>
		/// <param name="str">a string</param>
		// Token: 0x06002B3E RID: 11070 RVA: 0x00105F22 File Offset: 0x00104F22
		public ListItem(string str)
			: base(str)
		{
		}

		/// <summary>
		/// Constructs a ListItem with a certain string
		/// and a certain Font.
		/// </summary>
		/// <param name="str">a string</param>
		/// <param name="font">a string</param>
		// Token: 0x06002B3F RID: 11071 RVA: 0x00105F2B File Offset: 0x00104F2B
		public ListItem(string str, Font font)
			: base(str, font)
		{
		}

		/// <summary>
		/// Constructs a ListItem with a certain Chunk
		/// and a certain leading.
		/// </summary>
		/// <param name="leading">the leading</param>
		/// <param name="chunk">a Chunk</param>
		// Token: 0x06002B40 RID: 11072 RVA: 0x00105F35 File Offset: 0x00104F35
		public ListItem(float leading, Chunk chunk)
			: base(leading, chunk)
		{
		}

		/// <summary>
		/// Constructs a ListItem with a certain string
		/// and a certain leading.
		/// </summary>
		/// <param name="leading">the leading</param>
		/// <param name="str">a string</param>
		// Token: 0x06002B41 RID: 11073 RVA: 0x00105F3F File Offset: 0x00104F3F
		public ListItem(float leading, string str)
			: base(leading, str)
		{
		}

		/// Constructs a ListItem with a certain leading, string
		/// and Font.
		///
		/// @param    leading        the leading
		/// @param    string        a string
		/// @param    font        a Font
		///             <summary>
		///             Constructs a ListItem with a certain leading, string
		///             and Font.
		///             </summary>
		///             <param name="leading">the leading</param>
		///             <param name="str">a string</param>
		///             <param name="font">a Font</param>
		// Token: 0x06002B42 RID: 11074 RVA: 0x00105F49 File Offset: 0x00104F49
		public ListItem(float leading, string str, Font font)
			: base(leading, str, font)
		{
		}

		/// <summary>
		/// Constructs a ListItem with a certain Phrase.
		/// </summary>
		/// <param name="phrase">a Phrase</param>
		// Token: 0x06002B43 RID: 11075 RVA: 0x00105F54 File Offset: 0x00104F54
		public ListItem(Phrase phrase)
			: base(phrase)
		{
		}

		/// <summary>
		/// Gets the type of the text element.
		/// </summary>
		/// <value>a type</value>
		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002B44 RID: 11076 RVA: 0x00105F5D File Offset: 0x00104F5D
		public override int Type
		{
			get
			{
				return 15;
			}
		}

		/// <summary>
		/// Get/set the listsymbol.
		/// </summary>
		/// <value>a Chunk</value>
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06002B45 RID: 11077 RVA: 0x00105F61 File Offset: 0x00104F61
		// (set) Token: 0x06002B46 RID: 11078 RVA: 0x00105F69 File Offset: 0x00104F69
		public Chunk ListSymbol
		{
			get
			{
				return this.symbol;
			}
			set
			{
				if (this.symbol == null)
				{
					this.symbol = value;
					if (this.symbol.Font.IsStandardFont())
					{
						this.symbol.Font = this.font;
					}
				}
			}
		}

		/// <summary>
		/// Checks if a given tag corresponds with this object.
		/// </summary>
		/// <param name="tag">the given tag</param>
		/// <returns>true if the tag corresponds</returns>
		// Token: 0x06002B47 RID: 11079 RVA: 0x00105F9D File Offset: 0x00104F9D
		public new static bool IsTag(string tag)
		{
			return "listitem".Equals(tag);
		}

		/// Sets the indentation of this paragraph on the left side.
		///
		/// @param	indentation		the new indentation
		// Token: 0x06002B48 RID: 11080 RVA: 0x00105FAA File Offset: 0x00104FAA
		public void SetIndentationLeft(float indentation, bool autoindent)
		{
			if (autoindent)
			{
				base.IndentationLeft = this.ListSymbol.GetWidthPoint();
				return;
			}
			base.IndentationLeft = indentation;
		}

		/// <summary> this is the symbol that wil proceed the listitem. </summary>
		// Token: 0x04001DDD RID: 7645
		protected Chunk symbol;
	}
}
