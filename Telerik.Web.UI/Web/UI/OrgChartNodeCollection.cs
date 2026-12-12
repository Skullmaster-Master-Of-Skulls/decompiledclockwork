using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents collection of <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see> in the <see cref="T:Telerik.Web.UI.RadOrgChart">RadOrgChart</see> control.
	/// </summary>
	// Token: 0x02000BDD RID: 3037
	[XmlRoot("Nodes")]
	public class OrgChartNodeCollection : List<OrgChartNode>, IOrgChartRendererContainer, IXmlSerializable, IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.OrgChartNodeCollection">OrgChartNodeCollection</see> class.
		/// </summary>
		// Token: 0x060073D9 RID: 29657 RVA: 0x001B0B42 File Offset: 0x001AED42
		public OrgChartNodeCollection()
		{
		}

		// Token: 0x060073DA RID: 29658 RVA: 0x001B0B4A File Offset: 0x001AED4A
		internal OrgChartNodeCollection(RadOrgChart orgChart, IOrgChartNodeContainer nodesContainer)
		{
			this.OrgChart = orgChart;
			this.NodesContainer = nodesContainer;
		}

		/// <summary>
		/// Add a new <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see> to the OrgChartNodeCollection if the collection does not contains it.
		/// </summary>
		/// <example>
		/// This example shows how to add a <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see> into OrgChartNodeCollection
		/// </example>
		/// <code lang="C#">
		/// orgChart.Nodes.Add(new OrgChartNode());
		/// </code>
		/// <code lang="VB">
		/// orgChart.Nodes.Add(New OrgChartNode())
		/// </code>
		/// <param name="node">
		/// The added <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see>
		/// </param>
		// Token: 0x060073DB RID: 29659 RVA: 0x001B0B60 File Offset: 0x001AED60
		public new void Add(OrgChartNode node)
		{
			if (!base.Contains(node))
			{
				this.OnNodeAdding(node);
				base.Add(node);
				this.OnNodeAdded(node);
			}
		}

		/// <summary>
		/// Insert a new <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see> to the OrgChartNodeCollection on a specific position.
		/// </summary>
		/// <example>
		/// This example shows how to insert a <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see> into OrgChartNodeCollection on first position
		/// </example>
		/// <code lang="C#">
		/// orgChart.Nodes.Insert(0, new OrgChartNode());
		/// </code>
		/// <code lang="VB">
		/// orgChart.Nodes.Insert(0, New OrgChartNode())
		/// </code>
		/// <param name="index">
		/// Integer position to insert at
		/// </param>
		/// <param name="node">
		/// The added <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see>
		/// </param>
		// Token: 0x060073DC RID: 29660 RVA: 0x001B0B80 File Offset: 0x001AED80
		public new void Insert(int index, OrgChartNode node)
		{
			if ((base.Count > 0 && index < base.Count && index >= 0) || (base.Count == 0 && index == 0))
			{
				this.OnNodeAdding(node);
				base.Insert(index, node);
				this.OnNodeAdded(node);
				return;
			}
			base.Insert(index, node);
		}

		/// <summary>
		/// Add a collection of <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see> to the OrgChartNodeCollection.
		/// </summary>
		/// <param name="collection">
		/// IEnumerable of <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see>
		/// </param>
		// Token: 0x060073DD RID: 29661 RVA: 0x001B0BD0 File Offset: 0x001AEDD0
		public new void AddRange(IEnumerable<OrgChartNode> collection)
		{
			foreach (OrgChartNode orgChartNode in collection)
			{
				this.OnNodeAdding(orgChartNode);
			}
			base.AddRange(collection);
			foreach (OrgChartNode orgChartNode2 in collection)
			{
				this.OnNodeAdded(orgChartNode2);
			}
		}

		/// <summary>
		/// Insert a collection of <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see> to a specified index in the OrgChartNodeCollection.
		/// </summary>
		/// <param name="index">
		/// Integer the position to insert at
		/// </param>
		/// <param name="collection">
		/// IEnumerable of <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see>
		/// </param>
		// Token: 0x060073DE RID: 29662 RVA: 0x001B0C58 File Offset: 0x001AEE58
		public new void InsertRange(int index, IEnumerable<OrgChartNode> collection)
		{
			if ((base.Count > 0 && index < base.Count && index >= 0) || (base.Count == 0 && index == 0))
			{
				foreach (OrgChartNode orgChartNode in collection)
				{
					this.OnNodeAdding(orgChartNode);
				}
			}
			base.InsertRange(index, collection);
		}

		/// <summary>
		/// Remove a <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see> from the OrgChartNodeCollection if the collection contains it.
		/// </summary>
		/// <example>
		/// This example shows how to remove a <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see> from OrgChartNodeCollection
		/// </example>
		/// <code lang="C#">
		/// var node = new OrgChartNode();
		/// node.ColumnCount = 2;
		/// orgChart.Nodes.Remove(node);
		/// </code>
		/// <code lang="VB">
		/// Dim node As New OrgChartNode()
		/// node.ColumnCount = 2
		/// orgChart.Nodes.Remove(node)
		/// </code>
		/// <param name="node">
		/// The removed <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see>
		/// </param>
		// Token: 0x060073DF RID: 29663 RVA: 0x001B0CCC File Offset: 0x001AEECC
		public new void Remove(OrgChartNode node)
		{
			this.OnNodeRemoving(node);
			base.Remove(node);
		}

		/// <summary>
		/// Remove all <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see> that match the passed criteria from the collection.
		/// </summary>
		/// <param name="match">
		/// Predicate to match <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see> for removal
		/// </param>
		// Token: 0x060073E0 RID: 29664 RVA: 0x001B0CE0 File Offset: 0x001AEEE0
		public new void RemoveAll(Predicate<OrgChartNode> match)
		{
			foreach (OrgChartNode orgChartNode in base.FindAll(match))
			{
				this.OnNodeRemoving(orgChartNode);
			}
			base.RemoveAll(match);
		}

		/// <summary>
		/// Remove the <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see> on the specified position in the collection.
		/// </summary>
		/// <param name="index">
		/// Integer index
		/// </param>
		// Token: 0x060073E1 RID: 29665 RVA: 0x001B0D3C File Offset: 0x001AEF3C
		public new void RemoveAt(int index)
		{
			if (base.Count > 0 && index < base.Count && index >= 0)
			{
				this.OnNodeRemoving(base[index]);
			}
			base.RemoveAt(index);
		}

		/// <summary>
		/// Removes a range of <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see> in the collection.
		/// </summary>
		/// <param name="index">
		/// Integer index - the starting point of the range
		/// </param>
		/// <param name="count">
		/// Integer count - the size of the range
		/// </param>
		// Token: 0x060073E2 RID: 29666 RVA: 0x001B0D68 File Offset: 0x001AEF68
		public new void RemoveRange(int index, int count)
		{
			if (base.Count > 0 && index + count < base.Count && index >= 0)
			{
				foreach (OrgChartNode orgChartNode in base.GetRange(index, count))
				{
					this.OnNodeRemoving(orgChartNode);
				}
			}
			base.RemoveAt(index);
		}

		/// <summary>
		/// Remove all <see cref="T:Telerik.Web.UI.OrgChartNode">Nodes</see> in the collection.
		/// </summary>
		// Token: 0x060073E3 RID: 29667 RVA: 0x001B0DDC File Offset: 0x001AEFDC
		public new void Clear()
		{
			foreach (OrgChartNode orgChartNode in this)
			{
				this.OnNodeRemoving(orgChartNode);
			}
			base.Clear();
		}

		/// <summary>
		/// Gets and sets <see cref="T:Telerik.Web.UI.OrgChartNodeCollection">OrgChartNodeCollection's</see> parent container.
		/// </summary>
		// Token: 0x170025B9 RID: 9657
		// (get) Token: 0x060073E4 RID: 29668 RVA: 0x001B0E30 File Offset: 0x001AF030
		// (set) Token: 0x060073E5 RID: 29669 RVA: 0x001B0E38 File Offset: 0x001AF038
		public IOrgChartNodeContainer NodesContainer { get; set; }

		/// <summary>
		/// Check if the <see cref="T:Telerik.Web.UI.OrgChartNodeCollection">OrgChartNodeCollection</see> is the root node collection for <see cref="T:Telerik.Web.UI.RadOrgChart">RadOrgChart</see> control.
		/// </summary>
		// Token: 0x170025BA RID: 9658
		// (get) Token: 0x060073E6 RID: 29670 RVA: 0x001B0E41 File Offset: 0x001AF041
		public bool IsRootNodeCollection
		{
			get
			{
				return this.OrgChart.Nodes == this;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.OrgChartNodeCollectionRenderer">Renderer</see> for OrgChartNodeCollection
		/// </summary>
		// Token: 0x170025BB RID: 9659
		// (get) Token: 0x060073E7 RID: 29671 RVA: 0x001B0E51 File Offset: 0x001AF051
		public OrgChartNodeCollectionRenderer Renderer
		{
			get
			{
				if (this._renderer == null)
				{
					this._renderer = new OrgChartNodeCollectionRenderer();
				}
				return this._renderer;
			}
		}

		/// <summary>
		/// Synchronize <see cref="T:Telerik.Web.UI.OrgChartNodeCollectionRenderer">Renderer's</see> properties during OnPreRender stage.
		/// </summary>
		// Token: 0x060073E8 RID: 29672 RVA: 0x001B0E6C File Offset: 0x001AF06C
		public void SyncRenderedProperties()
		{
			this.Renderer.Level = this.Level;
		}

		// Token: 0x170025BC RID: 9660
		// (get) Token: 0x060073E9 RID: 29673 RVA: 0x001B0E7F File Offset: 0x001AF07F
		// (set) Token: 0x060073EA RID: 29674 RVA: 0x001B0E87 File Offset: 0x001AF087
		internal RadOrgChart OrgChart { get; set; }

		// Token: 0x170025BD RID: 9661
		// (get) Token: 0x060073EB RID: 29675 RVA: 0x001B0E90 File Offset: 0x001AF090
		private int Level
		{
			get
			{
				int num = -1;
				if (base.Count != 0)
				{
					num = base[0].Level;
				}
				return num;
			}
		}

		// Token: 0x060073EC RID: 29676 RVA: 0x001B0EB8 File Offset: 0x001AF0B8
		internal void AssignReferencesToInnerTree(OrgChartNodeCollection nodes, RadOrgChart orgChart)
		{
			foreach (OrgChartNode orgChartNode in nodes)
			{
				orgChartNode.Parent = nodes.NodesContainer;
				orgChartNode.OrgChart = orgChart;
				orgChartNode.GroupItems.Node = orgChartNode;
				orgChartNode.GroupItems.OrgChart = orgChart;
				foreach (OrgChartGroupItem orgChartGroupItem in orgChartNode.GroupItems)
				{
					orgChartGroupItem.OrgChart = orgChart;
					orgChartGroupItem.Node = orgChartNode;
				}
				this.AssignReferencesToInnerTree(orgChartNode.Nodes, orgChart);
			}
		}

		// Token: 0x060073ED RID: 29677 RVA: 0x001B0F84 File Offset: 0x001AF184
		protected void OnNodeAdding(OrgChartNode node)
		{
		}

		// Token: 0x060073EE RID: 29678 RVA: 0x001B0F86 File Offset: 0x001AF186
		protected void OnNodeAdded(OrgChartNode node)
		{
			if (this.OrgChart != null)
			{
				this.AssignReferencesToInnerTree(this, this.OrgChart);
			}
		}

		// Token: 0x060073EF RID: 29679 RVA: 0x001B0FA0 File Offset: 0x001AF1A0
		protected void OnNodeRemoving(OrgChartNode node)
		{
			if (this.Renderer.Controls.Contains(node.Renderer))
			{
				this.Renderer.Controls.Remove(node.Renderer);
			}
			node.Parent = null;
			node.OrgChart = null;
			this.AssignReferencesToInnerTree(node.Nodes, null);
		}

		// Token: 0x060073F0 RID: 29680 RVA: 0x001B0FF6 File Offset: 0x001AF1F6
		XmlSchema IXmlSerializable.GetSchema()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060073F1 RID: 29681 RVA: 0x001B1000 File Offset: 0x001AF200
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			while (reader.Read())
			{
				if (reader.NodeType != XmlNodeType.EndElement && reader.NodeType != XmlNodeType.Comment)
				{
					using (XmlReader xmlReader = reader.ReadSubtree())
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(OrgChartNode));
						OrgChartNode orgChartNode = (OrgChartNode)xmlSerializer.Deserialize(xmlReader);
						this.Add(orgChartNode);
					}
					reader.MoveToContent();
				}
			}
		}

		// Token: 0x060073F2 RID: 29682 RVA: 0x001B1078 File Offset: 0x001AF278
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			this.WriteNodeXml(writer);
		}

		// Token: 0x060073F3 RID: 29683 RVA: 0x001B1084 File Offset: 0x001AF284
		private void WriteNodeXml(XmlWriter writer)
		{
			if (base.Count > 0)
			{
				foreach (OrgChartNode orgChartNode in this)
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(OrgChartNode));
					xmlSerializer.Serialize(writer, orgChartNode);
				}
			}
		}

		// Token: 0x060073F4 RID: 29684 RVA: 0x001B10EC File Offset: 0x001AF2EC
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060073F5 RID: 29685 RVA: 0x001B10F5 File Offset: 0x001AF2F5
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this._renderer != null)
			{
				this._renderer.Dispose();
				this._renderer = null;
			}
		}

		// Token: 0x04001F7A RID: 8058
		private OrgChartNodeCollectionRenderer _renderer;
	}
}
