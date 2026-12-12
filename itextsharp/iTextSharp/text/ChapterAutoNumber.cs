using System;
using iTextSharp.text.error_messages;

namespace iTextSharp.text
{
	/// Chapter with auto numbering.
	///
	/// @author Michael Niedermair
	// Token: 0x020003BF RID: 959
	public class ChapterAutoNumber : Chapter
	{
		/// Create a new object.
		///
		/// @param para     the Chapter title (as a <CODE>Paragraph</CODE>)
		// Token: 0x06002160 RID: 8544 RVA: 0x000C9B0F File Offset: 0x000C8B0F
		public ChapterAutoNumber(Paragraph para)
			: base(para, 0)
		{
		}

		/// Create a new objet.
		///
		/// @param title     the Chapter title (as a <CODE>String</CODE>)
		// Token: 0x06002161 RID: 8545 RVA: 0x000C9B19 File Offset: 0x000C8B19
		public ChapterAutoNumber(string title)
			: base(title, 0)
		{
		}

		/// Create a new section for this chapter and ad it.
		///
		/// @param title  the Section title (as a <CODE>String</CODE>)
		/// @return Returns the new section.
		// Token: 0x06002162 RID: 8546 RVA: 0x000C9B23 File Offset: 0x000C8B23
		public override Section AddSection(string title)
		{
			if (base.AddedCompletely)
			{
				throw new InvalidOperationException(MessageLocalization.GetComposedMessage("this.largeelement.has.already.been.added.to.the.document"));
			}
			return this.AddSection(title, 2);
		}

		/// Create a new section for this chapter and add it.
		///
		/// @param title  the Section title (as a <CODE>Paragraph</CODE>)
		/// @return Returns the new section.
		// Token: 0x06002163 RID: 8547 RVA: 0x000C9B45 File Offset: 0x000C8B45
		public override Section AddSection(Paragraph title)
		{
			if (base.AddedCompletely)
			{
				throw new InvalidOperationException(MessageLocalization.GetComposedMessage("this.largeelement.has.already.been.added.to.the.document"));
			}
			return this.AddSection(title, 2);
		}

		/// Changes the Chapter number.
		/// @param	number	the new chapter number
		/// @since 2.1.4
		// Token: 0x06002164 RID: 8548 RVA: 0x000C9B67 File Offset: 0x000C8B67
		public int SetAutomaticNumber(int number)
		{
			if (!this.numberSet)
			{
				number++;
				base.SetChapterNumber(number);
				this.numberSet = true;
			}
			return number;
		}

		/// Is the chapter number already set?
		/// @since	2.1.4
		// Token: 0x040016F4 RID: 5876
		protected bool numberSet;
	}
}
