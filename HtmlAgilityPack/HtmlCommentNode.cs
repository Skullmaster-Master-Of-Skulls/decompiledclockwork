using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents an HTML comment.
	/// </summary>
	// Token: 0x02000008 RID: 8
	public class HtmlCommentNode : HtmlNode
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00002AF7 File Offset: 0x00000CF7
		internal HtmlCommentNode(HtmlDocument ownerdocument, int index)
			: base(HtmlNodeType.Comment, ownerdocument, index)
		{
		}

		/// <summary>
		/// Gets or Sets the comment text of the node.
		/// </summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002B02 File Offset: 0x00000D02
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002B19 File Offset: 0x00000D19
		public string Comment
		{
			get
			{
				if (this._comment == null)
				{
					return base.InnerHtml;
				}
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		/// <summary>
		/// Gets or Sets the HTML between the start and end tags of the object. In the case of a text node, it is equals to OuterHtml.
		/// </summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002B02 File Offset: 0x00000D02
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002B19 File Offset: 0x00000D19
		public override string InnerHtml
		{
			get
			{
				if (this._comment == null)
				{
					return base.InnerHtml;
				}
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		/// <summary>
		/// Gets or Sets the object and its content in HTML.
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002B22 File Offset: 0x00000D22
		public override string OuterHtml
		{
			get
			{
				if (this._comment == null)
				{
					return base.OuterHtml;
				}
				return "<!--" + this._comment + "-->";
			}
		}

		// Token: 0x04000017 RID: 23
		private string _comment;
	}
}
