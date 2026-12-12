using System;
using System.Collections;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000694 RID: 1684
	internal sealed class XmlHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
	{
		// Token: 0x0600527E RID: 21118 RVA: 0x0014CFE5 File Offset: 0x0014BFE5
		internal XmlHierarchicalEnumerable(XmlNodeList nodeList)
		{
			this._nodeList = nodeList;
		}

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x0600527F RID: 21119 RVA: 0x0014CFF4 File Offset: 0x0014BFF4
		// (set) Token: 0x06005280 RID: 21120 RVA: 0x0014CFFC File Offset: 0x0014BFFC
		internal string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x06005281 RID: 21121 RVA: 0x0014D188 File Offset: 0x0014C188
		IEnumerator IEnumerable.GetEnumerator()
		{
			XmlHierarchicalEnumerable.GetEnumerator>d__0 getEnumerator>d__ = new XmlHierarchicalEnumerable.GetEnumerator>d__0(0);
			getEnumerator>d__.<>4__this = this;
			return getEnumerator>d__;
		}

		// Token: 0x06005282 RID: 21122 RVA: 0x0014D1A4 File Offset: 0x0014C1A4
		IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
		{
			return (IHierarchyData)enumeratedItem;
		}

		// Token: 0x04002DFD RID: 11773
		private string _path;

		// Token: 0x04002DFE RID: 11774
		private XmlNodeList _nodeList;
	}
}
