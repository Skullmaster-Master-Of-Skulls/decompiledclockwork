using System;
using System.Collections;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000276 RID: 630
	internal sealed class NodeSet
	{
		// Token: 0x06001220 RID: 4640 RVA: 0x0004FBEE File Offset: 0x0004EBEE
		public NodeSet(bool includeComments)
		{
			this.setType = (includeComments ? NodeSet.NodeSetComposition.AllNodes : NodeSet.NodeSetComposition.AllNodesButComments);
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x0004FC04 File Offset: 0x0004EC04
		public NodeSet(bool includeComments, XmlNodeList nodeList)
		{
			this.setType = (includeComments ? NodeSet.NodeSetComposition.ListedNodes : NodeSet.NodeSetComposition.ListedNodesButComments);
			this.set = new Hashtable();
			bool flag = true;
			foreach (object obj in nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				this.set[xmlNode] = null;
				if (flag && xmlNode.OwnerDocument != null)
				{
					this.root = xmlNode.OwnerDocument;
					flag = false;
				}
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x0004FC98 File Offset: 0x0004EC98
		public XmlDocument Root
		{
			get
			{
				return this.root;
			}
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x0004FCA0 File Offset: 0x0004ECA0
		public bool Contains(XmlNode node)
		{
			switch (this.setType)
			{
			case NodeSet.NodeSetComposition.AllNodes:
				return true;
			case NodeSet.NodeSetComposition.AllNodesButComments:
				return node.NodeType != XmlNodeType.Comment;
			case NodeSet.NodeSetComposition.ListedNodes:
				return this.set.ContainsKey(node);
			case NodeSet.NodeSetComposition.ListedNodesButComments:
				return node.NodeType != XmlNodeType.Comment && this.set.ContainsKey(node);
			default:
				return false;
			}
		}

		// Token: 0x04000AF0 RID: 2800
		private XmlDocument root;

		// Token: 0x04000AF1 RID: 2801
		private Hashtable set;

		// Token: 0x04000AF2 RID: 2802
		private NodeSet.NodeSetComposition setType;

		// Token: 0x02000277 RID: 631
		private enum NodeSetComposition
		{
			// Token: 0x04000AF4 RID: 2804
			AllNodes,
			// Token: 0x04000AF5 RID: 2805
			AllNodesButComments,
			// Token: 0x04000AF6 RID: 2806
			ListedNodes,
			// Token: 0x04000AF7 RID: 2807
			ListedNodesButComments
		}
	}
}
