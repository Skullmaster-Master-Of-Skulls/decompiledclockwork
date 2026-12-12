using System;
using System.Collections.Generic;
using System.util;

namespace iTextSharp.text
{
	/// Wrapper that allows to add properties to 'basic building block' objects.
	/// Before iText 1.5 every 'basic building block' implemented the MarkupAttributes interface.
	/// By setting attributes, you could add markup to the corresponding XML and/or HTML tag.
	/// This functionality was hardly used by anyone, so it was removed, and replaced by
	/// the MarkedObject functionality.
	// Token: 0x020003BD RID: 957
	public class MarkedObject : IElement
	{
		/// This constructor is for internal use only.
		// Token: 0x06002144 RID: 8516 RVA: 0x000C97F0 File Offset: 0x000C87F0
		protected MarkedObject()
		{
			this.element = null;
		}

		/// Creates a MarkedObject.
		// Token: 0x06002145 RID: 8517 RVA: 0x000C980A File Offset: 0x000C880A
		public MarkedObject(IElement element)
		{
			this.element = element;
		}

		/// Gets all the chunks in this element.
		///
		/// @return  an <CODE>ArrayList</CODE>
		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x000C9824 File Offset: 0x000C8824
		public virtual List<Chunk> Chunks
		{
			get
			{
				return this.element.Chunks;
			}
		}

		/// Processes the element by adding it (or the different parts) to an
		/// <CODE>ElementListener</CODE>.
		///
		/// @param       listener        an <CODE>ElementListener</CODE>
		/// @return <CODE>true</CODE> if the element was processed successfully
		// Token: 0x06002147 RID: 8519 RVA: 0x000C9834 File Offset: 0x000C8834
		public virtual bool Process(IElementListener listener)
		{
			bool flag;
			try
			{
				flag = listener.Add(this.element);
			}
			catch (DocumentException)
			{
				flag = false;
			}
			return flag;
		}

		/// Gets the type of the text element.
		///
		/// @return  a type
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x000C9868 File Offset: 0x000C8868
		public virtual int Type
		{
			get
			{
				return 50;
			}
		}

		/// @see com.lowagie.text.Element#isContent()
		/// @since   iText 2.0.8
		// Token: 0x06002149 RID: 8521 RVA: 0x000C986C File Offset: 0x000C886C
		public bool IsContent()
		{
			return true;
		}

		/// @see com.lowagie.text.Element#isNestable()
		/// @since   iText 2.0.8
		// Token: 0x0600214A RID: 8522 RVA: 0x000C986F File Offset: 0x000C886F
		public bool IsNestable()
		{
			return true;
		}

		/// @return the markupAttributes
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x000C9872 File Offset: 0x000C8872
		public virtual Properties MarkupAttributes
		{
			get
			{
				return this.markupAttributes;
			}
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x000C987A File Offset: 0x000C887A
		public virtual void SetMarkupAttribute(string key, string value)
		{
			this.markupAttributes.Add(key, value);
		}

		/// The element that is wrapped in a MarkedObject. 
		// Token: 0x040016F1 RID: 5873
		protected internal IElement element;

		/// Contains extra markupAttributes 
		// Token: 0x040016F2 RID: 5874
		protected internal Properties markupAttributes = new Properties();
	}
}
