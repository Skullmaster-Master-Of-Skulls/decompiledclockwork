using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000302 RID: 770
	internal sealed class StringPropertyBuilder : ControlBuilder
	{
		// Token: 0x060023AE RID: 9134 RVA: 0x00057078 File Offset: 0x00055278
		internal StringPropertyBuilder()
		{
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x000742C4 File Offset: 0x000724C4
		internal StringPropertyBuilder(string text)
		{
			this._text = text;
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060023B0 RID: 9136 RVA: 0x000742D3 File Offset: 0x000724D3
		public string Text
		{
			get
			{
				if (this._text != null)
				{
					return this._text;
				}
				return string.Empty;
			}
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x000742E9 File Offset: 0x000724E9
		public override void AppendLiteralString(string s)
		{
			if (base.ParentBuilder != null && base.ParentBuilder.HtmlDecodeLiterals())
			{
				s = HttpUtility.HtmlDecode(s);
			}
			this._text = s;
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x0007430F File Offset: 0x0007250F
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			throw new HttpException(SR.GetString("StringPropertyBuilder_CannotHaveChildObjects", new object[]
			{
				base.TagName,
				(base.ParentBuilder != null) ? base.ParentBuilder.TagName : string.Empty
			}));
		}

		// Token: 0x060023B3 RID: 9139 RVA: 0x0007434C File Offset: 0x0007254C
		public override object BuildObject()
		{
			return this.Text;
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x00074354 File Offset: 0x00072554
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
			base.SetControlType(typeof(string));
		}

		// Token: 0x04001CC4 RID: 7364
		private string _text;
	}
}
