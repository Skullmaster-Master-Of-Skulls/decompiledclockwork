using System;
using System.Text;

namespace iTextSharp.text
{
	/// <summary>
	/// This is an Element that contains
	/// some userdefined meta information about the document.
	/// </summary>
	/// <example>
	/// <code>
	/// <strong>Header header = new Header("inspired by", "William Shakespeare");</strong>
	/// </code>
	/// </example>
	// Token: 0x020004AB RID: 1195
	public class Header : Meta
	{
		/// <summary>
		/// Constructs a Header.
		/// </summary>
		/// <param name="name">the name of the meta-information</param>
		/// <param name="content">the content</param>
		// Token: 0x0600286C RID: 10348 RVA: 0x000F60D8 File Offset: 0x000F50D8
		public Header(string name, string content)
			: base(0, content)
		{
			this.name = new StringBuilder(name);
		}

		/// <summary>
		/// Returns the name of the meta information.
		/// </summary>
		/// <value>a string</value>
		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x0600286D RID: 10349 RVA: 0x000F60EE File Offset: 0x000F50EE
		public override string Name
		{
			get
			{
				return this.name.ToString();
			}
		}

		/// <summary> This is the content of this chunk of text. </summary>
		// Token: 0x04001CA8 RID: 7336
		private StringBuilder name;
	}
}
