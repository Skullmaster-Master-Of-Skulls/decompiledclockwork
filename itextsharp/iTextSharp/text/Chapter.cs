using System;
using System.Collections.Generic;

namespace iTextSharp.text
{
	/// <summary>
	/// A Chapter is a special Section.
	/// </summary>
	/// <remarks>
	/// A chapter number has to be created using a Paragraph as title
	/// and an int as chapter number. The chapter number is shown be
	/// default. If you don't want to see the chapter number, you have to set the
	/// numberdepth to 0.
	/// </remarks>
	/// <example>
	/// <code>
	/// Paragraph title2 = new Paragraph("This is Chapter 2", FontFactory.GetFont(FontFactory.HELVETICA, 18, Font.BOLDITALIC, new Color(0, 0, 255)));
	/// <strong>Chapter chapter2 = new Chapter(title2, 2);
	/// chapter2.SetNumberDepth(0);</strong>
	/// Paragraph someText = new Paragraph("This is some text");
	/// <strong>chapter2.Add(someText);</strong>
	/// Paragraph title21 = new Paragraph("This is Section 1 in Chapter 2", FontFactory.GetFont(FontFactory.HELVETICA, 16, Font.BOLD, new Color(255, 0, 0)));
	/// Section section1 = <strong>chapter2.AddSection(title21);</strong>
	/// Paragraph someSectionText = new Paragraph("This is some silly paragraph in a chapter and/or section. It contains some text to test the functionality of Chapters and Section.");
	/// section1.Add(someSectionText);
	/// </code>
	/// </example>
	// Token: 0x02000336 RID: 822
	public class Chapter : Section
	{
		/// Constructs a new <CODE>Chapter</CODE>.
		/// @param   number      the Chapter number
		// Token: 0x06001DA0 RID: 7584 RVA: 0x000B1EE1 File Offset: 0x000B0EE1
		public Chapter(int number)
			: base(null, 1)
		{
			this.numbers = new List<int>();
			this.numbers.Add(number);
			this.triggerNewPage = true;
		}

		/// <summary>
		/// Constructs a new Chapter.
		/// </summary>
		/// <param name="title">the Chapter title (as a Paragraph)</param>
		/// <param name="number">the Chapter number</param>
		/// <overoads>
		/// Has three overloads.
		/// </overoads>
		// Token: 0x06001DA1 RID: 7585 RVA: 0x000B1F09 File Offset: 0x000B0F09
		public Chapter(Paragraph title, int number)
			: base(title, 1)
		{
			this.numbers = new List<int>();
			this.numbers.Add(number);
			this.triggerNewPage = true;
		}

		/// <summary>
		/// Constructs a new Chapter.
		/// </summary>
		/// <param name="title">the Chapter title (as a string)</param>
		/// <param name="number">the Chapter number</param>
		/// <overoads>
		/// Has three overloads.
		/// </overoads>
		// Token: 0x06001DA2 RID: 7586 RVA: 0x000B1F31 File Offset: 0x000B0F31
		public Chapter(string title, int number)
			: this(new Paragraph(title), number)
		{
		}

		/// <summary>
		/// Gets the type of the text element.
		/// </summary>
		/// <value>a type</value>
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x000B1F40 File Offset: 0x000B0F40
		public override int Type
		{
			get
			{
				return 16;
			}
		}

		/// @see com.lowagie.text.Element#isNestable()
		/// @since   iText 2.0.8
		// Token: 0x06001DA4 RID: 7588 RVA: 0x000B1F44 File Offset: 0x000B0F44
		public override bool IsNestable()
		{
			return false;
		}
	}
}
