using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000ED RID: 237
	internal class XTextWrapper : XObjectWrapper
	{
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00032051 File Offset: 0x00030251
		private XText Text
		{
			get
			{
				return (XText)base.WrappedNode;
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0003205E File Offset: 0x0003025E
		public XTextWrapper(XText text)
			: base(text)
		{
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x00032067 File Offset: 0x00030267
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x00032074 File Offset: 0x00030274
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

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00032082 File Offset: 0x00030282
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
