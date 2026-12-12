using System;
using System.Collections;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000525 RID: 1317
	internal sealed class XmlHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
	{
		// Token: 0x060042B3 RID: 17075 RVA: 0x000D987D File Offset: 0x000D7A7D
		internal XmlHierarchicalEnumerable(XmlNodeList nodeList)
		{
			this._nodeList = nodeList;
		}

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x060042B4 RID: 17076 RVA: 0x000D988C File Offset: 0x000D7A8C
		// (set) Token: 0x060042B5 RID: 17077 RVA: 0x000D9894 File Offset: 0x000D7A94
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

		// Token: 0x060042B6 RID: 17078 RVA: 0x000D989D File Offset: 0x000D7A9D
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (object obj in this._nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					yield return new XmlHierarchyData(this, xmlNode);
				}
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060042B7 RID: 17079 RVA: 0x000D98AC File Offset: 0x000D7AAC
		IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
		{
			return (IHierarchyData)enumeratedItem;
		}

		// Token: 0x0400257F RID: 9599
		private string _path;

		// Token: 0x04002580 RID: 9600
		private XmlNodeList _nodeList;
	}
}
