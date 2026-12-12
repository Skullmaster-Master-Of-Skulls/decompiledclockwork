using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F2 RID: 242
	internal class XAttributeWrapper : XObjectWrapper
	{
		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x0003231A File Offset: 0x0003051A
		private XAttribute Attribute
		{
			get
			{
				return (XAttribute)base.WrappedNode;
			}
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00032327 File Offset: 0x00030527
		public XAttributeWrapper(XAttribute attribute)
			: base(attribute)
		{
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x00032330 File Offset: 0x00030530
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x0003233D File Offset: 0x0003053D
		public override string Value
		{
			get
			{
				return this.Attribute.Value;
			}
			set
			{
				this.Attribute.Value = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x0003234B File Offset: 0x0003054B
		public override string LocalName
		{
			get
			{
				return this.Attribute.Name.LocalName;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0003235D File Offset: 0x0003055D
		public override string NamespaceUri
		{
			get
			{
				return this.Attribute.Name.NamespaceName;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x0003236F File Offset: 0x0003056F
		public override IXmlNode ParentNode
		{
			get
			{
				if (this.Attribute.Parent == null)
				{
					return null;
				}
				return XContainerWrapper.WrapNode(this.Attribute.Parent);
			}
		}
	}
}
