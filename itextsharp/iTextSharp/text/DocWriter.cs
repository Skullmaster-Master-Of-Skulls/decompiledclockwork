using System;
using System.IO;
using System.util;
using iTextSharp.text.pdf;

namespace iTextSharp.text
{
	/// <summary>
	/// An abstract Writer class for documents.
	/// </summary>
	/// <remarks>
	/// DocWriter is the abstract class of several writers such
	/// as PdfWriter and HtmlWriter.
	/// A DocWriter can be added as a DocListener
	/// to a certain Document by getting an instance (see method
	/// GetInstance() in the specific writer-classes).
	/// Every Element added to the original Document
	/// will be written to the stream of the listening
	/// DocWriter.
	/// </remarks>
	/// <seealso cref="T:iTextSharp.text.Document" />
	/// <seealso cref="T:iTextSharp.text.IDocListener" />
	// Token: 0x020000D2 RID: 210
	public abstract class DocWriter : IDocListener, IElementListener
	{
		// Token: 0x06000741 RID: 1857 RVA: 0x00026475 File Offset: 0x00025475
		protected DocWriter()
		{
		}

		/// <summary>
		/// Constructs a DocWriter.
		/// </summary>
		/// <param name="document">The Document that has to be written</param>
		/// <param name="os">The Stream the writer has to write to.</param>
		// Token: 0x06000742 RID: 1858 RVA: 0x00026484 File Offset: 0x00025484
		protected DocWriter(Document document, Stream os)
		{
			this.document = document;
			this.os = new OutputStreamCounter(os);
		}

		/// <summary>
		/// Signals that an Element was added to the Document.
		/// </summary>
		/// <remarks>
		/// This method should be overriden in the specific DocWriter classes
		/// derived from this abstract class.
		/// </remarks>
		/// <param name="element"></param>
		/// <returns>false</returns>
		// Token: 0x06000743 RID: 1859 RVA: 0x000264A6 File Offset: 0x000254A6
		public virtual bool Add(IElement element)
		{
			return false;
		}

		/// <summary>
		/// Signals that the Document was opened.
		/// </summary>
		// Token: 0x06000744 RID: 1860 RVA: 0x000264A9 File Offset: 0x000254A9
		public virtual void Open()
		{
			this.open = true;
		}

		/// <summary>
		/// Sets the pagesize.
		/// </summary>
		/// <param name="pageSize">the new pagesize</param>
		/// <returns>a boolean</returns>
		// Token: 0x06000745 RID: 1861 RVA: 0x000264B2 File Offset: 0x000254B2
		public virtual bool SetPageSize(Rectangle pageSize)
		{
			this.pageSize = pageSize;
			return true;
		}

		/// <summary>
		/// Sets the margins.
		/// </summary>
		/// <remarks>
		/// This does nothing. Has to be overridden if needed.
		/// </remarks>
		/// <param name="marginLeft">the margin on the left</param>
		/// <param name="marginRight">the margin on the right</param>
		/// <param name="marginTop">the margin on the top</param>
		/// <param name="marginBottom">the margin on the bottom</param>
		/// <returns></returns>
		// Token: 0x06000746 RID: 1862 RVA: 0x000264BC File Offset: 0x000254BC
		public virtual bool SetMargins(float marginLeft, float marginRight, float marginTop, float marginBottom)
		{
			return false;
		}

		/// <summary>
		/// Signals that an new page has to be started.
		/// </summary>
		/// <remarks>
		/// This does nothing. Has to be overridden if needed.
		/// </remarks>
		/// <returns>true if the page was added, false if not.</returns>
		// Token: 0x06000747 RID: 1863 RVA: 0x000264BF File Offset: 0x000254BF
		public virtual bool NewPage()
		{
			return this.open;
		}

		/// <summary>
		/// Sets the page number to 0.
		/// </summary>
		/// <remarks>
		/// This method should be overriden in the specific DocWriter classes
		/// derived from this abstract class if they actually support the use of
		/// pagenumbers.
		/// </remarks>
		// Token: 0x06000748 RID: 1864 RVA: 0x000264CC File Offset: 0x000254CC
		public virtual void ResetPageCount()
		{
		}

		/// <summary>
		/// Sets the page number.
		/// </summary>
		/// <remarks>
		/// This method should be overriden in the specific DocWriter classes
		/// derived from this abstract class if they actually support the use of
		/// pagenumbers.
		/// </remarks>
		// Token: 0x1700017F RID: 383
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x000264CE File Offset: 0x000254CE
		public virtual int PageCount
		{
			set
			{
			}
		}

		/// <summary>
		/// Signals that the Document was closed and that no other
		/// Elements will be added.
		/// </summary>
		// Token: 0x0600074A RID: 1866 RVA: 0x000264D0 File Offset: 0x000254D0
		public virtual void Close()
		{
			this.open = false;
			this.os.Flush();
			if (this.closeStream)
			{
				this.os.Close();
			}
		}

		/// <summary>
		/// Converts a string into a Byte array
		/// according to the ISO-8859-1 codepage.
		/// </summary>
		/// <param name="text">the text to be converted</param>
		/// <returns>the conversion result</returns>
		// Token: 0x0600074B RID: 1867 RVA: 0x000264F8 File Offset: 0x000254F8
		public static byte[] GetISOBytes(string text)
		{
			if (text == null)
			{
				return null;
			}
			int length = text.Length;
			byte[] array = new byte[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = (byte)text[i];
			}
			return array;
		}

		/// <summary>
		/// Let the writer know that all writing has to be paused.
		/// </summary>
		// Token: 0x0600074C RID: 1868 RVA: 0x00026530 File Offset: 0x00025530
		public virtual void Pause()
		{
			this.pause = true;
		}

		/// Checks if writing is paused.
		///
		/// @return       <CODE>true</CODE> if writing temporarely has to be paused, <CODE>false</CODE> otherwise.
		// Token: 0x0600074D RID: 1869 RVA: 0x00026539 File Offset: 0x00025539
		public bool IsPaused()
		{
			return this.pause;
		}

		/// <summary>
		/// Let the writer know that writing may be resumed.
		/// </summary>
		// Token: 0x0600074E RID: 1870 RVA: 0x00026541 File Offset: 0x00025541
		public virtual void Resume()
		{
			this.pause = false;
		}

		/// <summary>
		/// Flushes the Stream.
		/// </summary>
		// Token: 0x0600074F RID: 1871 RVA: 0x0002654A File Offset: 0x0002554A
		public virtual void Flush()
		{
			this.os.Flush();
		}

		/// <summary>
		/// Writes a string to the stream.
		/// </summary>
		/// <param name="str">the string to write</param>
		// Token: 0x06000750 RID: 1872 RVA: 0x00026558 File Offset: 0x00025558
		protected void Write(string str)
		{
			byte[] isobytes = DocWriter.GetISOBytes(str);
			this.os.Write(isobytes, 0, isobytes.Length);
		}

		/// <summary>
		/// Writes a number of tabs.
		/// </summary>
		/// <param name="indent">the number of tabs to add</param>
		// Token: 0x06000751 RID: 1873 RVA: 0x0002657C File Offset: 0x0002557C
		protected void AddTabs(int indent)
		{
			this.os.WriteByte(10);
			for (int i = 0; i < indent; i++)
			{
				this.os.WriteByte(9);
			}
		}

		/// <summary>
		/// Writes a key-value pair to the stream.
		/// </summary>
		/// <param name="key">the name of an attribute</param>
		/// <param name="value">the value of an attribute</param>
		// Token: 0x06000752 RID: 1874 RVA: 0x000265B0 File Offset: 0x000255B0
		protected void Write(string key, string value)
		{
			this.os.WriteByte(32);
			this.Write(key);
			this.os.WriteByte(61);
			this.os.WriteByte(34);
			this.Write(value);
			this.os.WriteByte(34);
		}

		/// <summary>
		/// Writes a starttag to the stream.
		/// </summary>
		/// <param name="tag">the name of the tag</param>
		// Token: 0x06000753 RID: 1875 RVA: 0x000265FF File Offset: 0x000255FF
		protected void WriteStart(string tag)
		{
			this.os.WriteByte(60);
			this.Write(tag);
		}

		/// <summary>
		/// Writes an endtag to the stream.
		/// </summary>
		/// <param name="tag">the name of the tag</param>
		// Token: 0x06000754 RID: 1876 RVA: 0x00026615 File Offset: 0x00025615
		protected void WriteEnd(string tag)
		{
			this.os.WriteByte(60);
			this.os.WriteByte(47);
			this.Write(tag);
			this.os.WriteByte(62);
		}

		/// <summary>
		/// Writes an endtag to the stream.
		/// </summary>
		// Token: 0x06000755 RID: 1877 RVA: 0x00026645 File Offset: 0x00025645
		protected void WriteEnd()
		{
			this.os.WriteByte(32);
			this.os.WriteByte(47);
			this.os.WriteByte(62);
		}

		/// <summary>
		/// Writes the markup attributes of the specified MarkupAttributes
		/// object to the stream.
		/// </summary>
		/// <param name="mAtt">the MarkupAttributes to write.</param>
		/// <returns></returns>
		// Token: 0x06000756 RID: 1878 RVA: 0x00026670 File Offset: 0x00025670
		protected bool WriteMarkupAttributes(Properties markup)
		{
			if (markup == null)
			{
				return false;
			}
			foreach (string text in markup.Keys)
			{
				this.Write(text, markup[text]);
			}
			markup.Clear();
			return true;
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x000266D8 File Offset: 0x000256D8
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x000266E0 File Offset: 0x000256E0
		public virtual bool CloseStream
		{
			get
			{
				return this.closeStream;
			}
			set
			{
				this.closeStream = value;
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x000266E9 File Offset: 0x000256E9
		public virtual bool SetMarginMirroring(bool marginMirroring)
		{
			return false;
		}

		/// @see com.lowagie.text.DocListener#setMarginMirroring(boolean)
		/// @since	2.1.6
		// Token: 0x0600075A RID: 1882 RVA: 0x000266EC File Offset: 0x000256EC
		public virtual bool SetMarginMirroringTopBottom(bool MarginMirroring)
		{
			return false;
		}

		/// <summary> This is some byte that is often used. </summary>
		// Token: 0x0400061C RID: 1564
		public const byte NEWLINE = 10;

		/// <summary> This is some byte that is often used. </summary>
		// Token: 0x0400061D RID: 1565
		public const byte TAB = 9;

		/// <summary> This is some byte that is often used. </summary>
		// Token: 0x0400061E RID: 1566
		public const byte LT = 60;

		/// <summary> This is some byte that is often used. </summary>
		// Token: 0x0400061F RID: 1567
		public const byte SPACE = 32;

		/// <summary> This is some byte that is often used. </summary>
		// Token: 0x04000620 RID: 1568
		public const byte EQUALS = 61;

		/// <summary> This is some byte that is often used. </summary>
		// Token: 0x04000621 RID: 1569
		public const byte QUOTE = 34;

		/// <summary> This is some byte that is often used. </summary>
		// Token: 0x04000622 RID: 1570
		public const byte GT = 62;

		/// <summary> This is some byte that is often used. </summary>
		// Token: 0x04000623 RID: 1571
		public const byte FORWARD = 47;

		/// <summary> The pageSize. </summary>
		// Token: 0x04000624 RID: 1572
		protected Rectangle pageSize;

		/// <summary> This is the document that has to be written. </summary>
		// Token: 0x04000625 RID: 1573
		protected Document document;

		/// <summary> The stream of this writer. </summary>
		// Token: 0x04000626 RID: 1574
		protected OutputStreamCounter os;

		/// <summary> Is the writer open for writing? </summary>
		// Token: 0x04000627 RID: 1575
		protected bool open;

		/// <summary> Do we have to pause all writing actions? </summary>
		// Token: 0x04000628 RID: 1576
		protected bool pause;

		/// Closes the stream on document close 
		// Token: 0x04000629 RID: 1577
		protected bool closeStream = true;
	}
}
