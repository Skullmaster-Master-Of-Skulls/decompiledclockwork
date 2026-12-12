using System;
using System.Collections.Generic;
using System.Xml;

namespace System.Data
{
	// Token: 0x020000FD RID: 253
	internal sealed class XmlIgnoreNamespaceReader : XmlNodeReader
	{
		// Token: 0x06000ECE RID: 3790 RVA: 0x00226DB8 File Offset: 0x002261B8
		internal XmlIgnoreNamespaceReader(XmlDocument xdoc, string[] namespacesToIgnore)
			: base(xdoc)
		{
			this.namespacesToIgnore = new List<string>(namespacesToIgnore);
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00226DD8 File Offset: 0x002261D8
		public override bool MoveToFirstAttribute()
		{
			return base.MoveToFirstAttribute() && ((!this.namespacesToIgnore.Contains(this.NamespaceURI) && (!(this.NamespaceURI == "http://www.w3.org/XML/1998/namespace") || !(this.LocalName != "lang"))) || this.MoveToNextAttribute());
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00226E38 File Offset: 0x00226238
		public override bool MoveToNextAttribute()
		{
			bool flag;
			bool flag2;
			do
			{
				flag = false;
				flag2 = false;
				if (base.MoveToNextAttribute())
				{
					flag = true;
					if (this.namespacesToIgnore.Contains(this.NamespaceURI) || (this.NamespaceURI == "http://www.w3.org/XML/1998/namespace" && this.LocalName != "lang"))
					{
						flag2 = true;
					}
				}
			}
			while (flag2);
			return flag;
		}

		// Token: 0x04000AA9 RID: 2729
		private List<string> namespacesToIgnore;
	}
}
