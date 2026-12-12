using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EE RID: 238
	internal class XCommentWrapper : XObjectWrapper
	{
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x000320A3 File Offset: 0x000302A3
		private XComment Text
		{
			get
			{
				return (XComment)base.WrappedNode;
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x000320B0 File Offset: 0x000302B0
		public XCommentWrapper(XComment text)
			: base(text)
		{
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x000320B9 File Offset: 0x000302B9
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x000320C6 File Offset: 0x000302C6
		public override string Value
		{
			get
			{
				return this.Text.Value;
			}
			set
			{
				this.Text.Value = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x000320D4 File Offset: 0x000302D4
		public override IXmlNode ParentNode
		{
			get
			{
				if (this.Text.Parent == null)
				{
					return null;
				}
				return XContainerWrapper.WrapNode(this.Text.Parent);
			}
		}
	}
}
