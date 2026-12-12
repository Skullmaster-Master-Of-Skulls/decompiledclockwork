using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents an HTML text node.
	/// </summary>
	// Token: 0x02000014 RID: 20
	public class HtmlTextNode : HtmlNode
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000B189 File Offset: 0x00009389
		internal HtmlTextNode(HtmlDocument ownerdocument, int index)
			: base(HtmlNodeType.Text, ownerdocument, index)
		{
		}

		/// <summary>
		/// Gets or Sets the HTML between the start and end tags of the object. In the case of a text node, it is equals to OuterHtml.
		/// </summary>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000B194 File Offset: 0x00009394
		// (set) Token: 0x06000186 RID: 390 RVA: 0x0000B19C File Offset: 0x0000939C
		public override string InnerHtml
		{
			get
			{
				return this.OuterHtml;
			}
			set
			{
				this._text = value;
			}
		}

		/// <summary>
		/// Gets or Sets the object and its content in HTML.
		/// </summary>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000B1A5 File Offset: 0x000093A5
		public override string OuterHtml
		{
			get
			{
				if (this._text == null)
				{
					return base.OuterHtml;
				}
				return this._text;
			}
		}

		/// <summary>
		/// Gets or Sets the text of the node.
		/// </summary>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000B1A5 File Offset: 0x000093A5
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0000B19C File Offset: 0x0000939C
		public string Text
		{
			get
			{
				if (this._text == null)
				{
					return base.OuterHtml;
				}
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x04000087 RID: 135
		private string _text;
	}
}
