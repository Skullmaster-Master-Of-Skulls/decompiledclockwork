using System;
using System.Collections;
using System.Xml;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a tabular data source view on XML data for an <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control.</summary>
	// Token: 0x02000523 RID: 1315
	public sealed class XmlDataSourceView : DataSourceView
	{
		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.XmlDataSourceView" /> class, and associates the specified <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> with it.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> that the <see cref="T:System.Web.UI.WebControls.XmlDataSourceView" /> is associated with. </param>
		/// <param name="name">The name of the view. </param>
		// Token: 0x060042AE RID: 17070 RVA: 0x000D9787 File Offset: 0x000D7987
		public XmlDataSourceView(XmlDataSource owner, string name)
			: base(owner, name)
		{
			this._owner = owner;
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x000D9798 File Offset: 0x000D7998
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			arguments.RaiseUnsupportedCapabilitiesError(this);
			XmlNode xmlDocument = this._owner.GetXmlDocument();
			XmlNodeList xmlNodeList;
			if (this._owner.XPath.Length != 0)
			{
				xmlNodeList = xmlDocument.SelectNodes(this._owner.XPath);
			}
			else
			{
				xmlNodeList = xmlDocument.SelectNodes("/node()/node()");
			}
			return new XmlDataSourceView.XmlDataSourceNodeDescriptorEnumeration(xmlNodeList);
		}

		/// <summary>Retrieves a list of data rows from the underlying XML.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object that is used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> collection of data items.</returns>
		// Token: 0x060042B0 RID: 17072 RVA: 0x000B9054 File Offset: 0x000B7254
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x0400257C RID: 9596
		private XmlDataSource _owner;

		// Token: 0x020009DE RID: 2526
		private class XmlDataSourceNodeDescriptorEnumeration : ICollection, IEnumerable
		{
			// Token: 0x06006CDF RID: 27871 RVA: 0x00185BEE File Offset: 0x00183DEE
			public XmlDataSourceNodeDescriptorEnumeration(XmlNodeList nodes)
			{
				this._nodes = nodes;
			}

			// Token: 0x06006CE0 RID: 27872 RVA: 0x00185C04 File Offset: 0x00183E04
			IEnumerator IEnumerable.GetEnumerator()
			{
				foreach (object obj in this._nodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType == XmlNodeType.Element)
					{
						yield return new XmlDataSourceNodeDescriptor(xmlNode);
					}
				}
				IEnumerator enumerator = null;
				yield break;
				yield break;
			}

			// Token: 0x17001DF8 RID: 7672
			// (get) Token: 0x06006CE1 RID: 27873 RVA: 0x00185C14 File Offset: 0x00183E14
			int ICollection.Count
			{
				get
				{
					if (this._count == -1)
					{
						this._count = 0;
						foreach (object obj in this._nodes)
						{
							XmlNode xmlNode = (XmlNode)obj;
							if (xmlNode.NodeType == XmlNodeType.Element)
							{
								this._count++;
							}
						}
					}
					return this._count;
				}
			}

			// Token: 0x17001DF9 RID: 7673
			// (get) Token: 0x06006CE2 RID: 27874 RVA: 0x00007722 File Offset: 0x00005922
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001DFA RID: 7674
			// (get) Token: 0x06006CE3 RID: 27875 RVA: 0x0000298D File Offset: 0x00000B8D
			object ICollection.SyncRoot
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06006CE4 RID: 27876 RVA: 0x00185C94 File Offset: 0x00183E94
			void ICollection.CopyTo(Array array, int index)
			{
				foreach (object obj in ((IEnumerable)this))
				{
					array.SetValue(obj, index++);
				}
			}

			// Token: 0x040039F1 RID: 14833
			private XmlNodeList _nodes;

			// Token: 0x040039F2 RID: 14834
			private int _count = -1;
		}
	}
}
