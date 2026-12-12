using System;

namespace iTextSharp.text
{
	/// <summary>
	/// A class that implements DocListener will perform some
	/// actions when some actions are performed on a Document.
	/// </summary>
	/// <seealso cref="T:iTextSharp.text.IElementListener" />
	/// <seealso cref="T:iTextSharp.text.Document" />
	/// <seealso cref="T:iTextSharp.text.DocWriter" />
	// Token: 0x020000D1 RID: 209
	public interface IDocListener : IElementListener
	{
		/// <summary>
		/// Signals that the Document has been opened and that
		/// Elements can be added.
		/// </summary>
		// Token: 0x06000738 RID: 1848
		void Open();

		/// <summary>
		/// Signals that the Document was closed and that no other
		/// Elements will be added.
		/// </summary>
		/// <remarks>
		/// The output stream of every writer implementing IDocListener will be closed.
		/// </remarks>
		// Token: 0x06000739 RID: 1849
		void Close();

		/// <summary>
		/// Signals that an new page has to be started.
		/// </summary>
		/// <returns>true if the page was added, false if not.</returns>
		// Token: 0x0600073A RID: 1850
		bool NewPage();

		/// <summary>
		/// Sets the pagesize.
		/// </summary>
		/// <param name="pageSize">the new pagesize</param>
		/// <returns>a boolean</returns>
		// Token: 0x0600073B RID: 1851
		bool SetPageSize(Rectangle pageSize);

		/// <summary>
		/// Sets the margins.
		/// </summary>
		/// <param name="marginLeft">the margin on the left</param>
		/// <param name="marginRight">the margin on the right</param>
		/// <param name="marginTop">the margin on the top</param>
		/// <param name="marginBottom">the margin on the bottom</param>
		/// <returns></returns>
		// Token: 0x0600073C RID: 1852
		bool SetMargins(float marginLeft, float marginRight, float marginTop, float marginBottom);

		/// Parameter that allows you to do margin mirroring (odd/even pages)
		/// @param marginMirroring
		/// @return true if succesfull
		// Token: 0x0600073D RID: 1853
		bool SetMarginMirroring(bool marginMirroring);

		/// Parameter that allows you to do top/bottom margin mirroring (odd/even pages)
		/// @param marginMirroringTopBottom
		/// @return true if successful
		/// @since	2.1.6
		// Token: 0x0600073E RID: 1854
		bool SetMarginMirroringTopBottom(bool marginMirroringTopBottom);

		/// <summary>
		/// Sets the page number.
		/// </summary>
		/// <value>the new page number</value>
		// Token: 0x1700017E RID: 382
		// (set) Token: 0x0600073F RID: 1855
		int PageCount { set; }

		/// <summary>
		/// Sets the page number to 0.
		/// </summary>
		// Token: 0x06000740 RID: 1856
		void ResetPageCount();
	}
}
