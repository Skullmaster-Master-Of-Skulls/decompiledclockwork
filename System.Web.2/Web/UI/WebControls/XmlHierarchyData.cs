using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000695 RID: 1685
	internal sealed class XmlHierarchyData : IHierarchyData, ICustomTypeDescriptor
	{
		// Token: 0x06005283 RID: 21123 RVA: 0x0014D1AC File Offset: 0x0014C1AC
		internal XmlHierarchyData(XmlHierarchicalEnumerable parent, XmlNode item)
		{
			this._parent = parent;
			this._item = item;
		}

		// Token: 0x06005284 RID: 21124 RVA: 0x0014D1C2 File Offset: 0x0014C1C2
		private string CreateRecursivePath(XmlNode node)
		{
			if (node.ParentNode == null)
			{
				return string.Empty;
			}
			return this.CreateRecursivePath(node.ParentNode) + this.FindNodePosition(node);
		}

		// Token: 0x06005285 RID: 21125 RVA: 0x0014D1EC File Offset: 0x0014C1EC
		private string FindNodePosition(XmlNode node)
		{
			XmlNodeList childNodes = node.ParentNode.ChildNodes;
			int num = 0;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes[i].NodeType == XmlNodeType.Element)
				{
					num++;
				}
				if (childNodes[i] == node)
				{
					return "/*[position()=" + Convert.ToString(num, CultureInfo.InvariantCulture) + "]";
				}
			}
			throw new ArgumentException(SR.GetString("XmlHierarchyData_CouldNotFindNode"));
		}

		// Token: 0x06005286 RID: 21126 RVA: 0x0014D25F File Offset: 0x0014C25F
		public override string ToString()
		{
			return this._item.Name;
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x06005287 RID: 21127 RVA: 0x0014D26C File Offset: 0x0014C26C
		bool IHierarchyData.HasChildren
		{
			get
			{
				return this._item.HasChildNodes;
			}
		}

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x06005288 RID: 21128 RVA: 0x0014D279 File Offset: 0x0014C279
		object IHierarchyData.Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x06005289 RID: 21129 RVA: 0x0014D284 File Offset: 0x0014C284
		string IHierarchyData.Path
		{
			get
			{
				if (this._path == null)
				{
					if (this._parent != null)
					{
						if (this._parent.Path == null)
						{
							this._parent.Path = this.CreateRecursivePath(this._item.ParentNode);
						}
						this._path = this._parent.Path + this.FindNodePosition(this._item);
					}
					else
					{
						this._path = this.CreateRecursivePath(this._item);
					}
				}
				return this._path;
			}
		}

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x0600528A RID: 21130 RVA: 0x0014D306 File Offset: 0x0014C306
		string IHierarchyData.Type
		{
			get
			{
				return this._item.Name;
			}
		}

		// Token: 0x0600528B RID: 21131 RVA: 0x0014D313 File Offset: 0x0014C313
		IHierarchicalEnumerable IHierarchyData.GetChildren()
		{
			return new XmlHierarchicalEnumerable(this._item.ChildNodes);
		}

		// Token: 0x0600528C RID: 21132 RVA: 0x0014D328 File Offset: 0x0014C328
		IHierarchyData IHierarchyData.GetParent()
		{
			XmlNode parentNode = this._item.ParentNode;
			if (parentNode == null)
			{
				return null;
			}
			return new XmlHierarchyData(null, parentNode);
		}

		// Token: 0x0600528D RID: 21133 RVA: 0x0014D34D File Offset: 0x0014C34D
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x0600528E RID: 21134 RVA: 0x0014D354 File Offset: 0x0014C354
		string ICustomTypeDescriptor.GetClassName()
		{
			return base.GetType().Name;
		}

		// Token: 0x0600528F RID: 21135 RVA: 0x0014D361 File Offset: 0x0014C361
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06005290 RID: 21136 RVA: 0x0014D364 File Offset: 0x0014C364
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x06005291 RID: 21137 RVA: 0x0014D367 File Offset: 0x0014C367
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06005292 RID: 21138 RVA: 0x0014D36A File Offset: 0x0014C36A
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Name");
		}

		// Token: 0x06005293 RID: 21139 RVA: 0x0014D376 File Offset: 0x0014C376
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x06005294 RID: 21140 RVA: 0x0014D379 File Offset: 0x0014C379
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		// Token: 0x06005295 RID: 21141 RVA: 0x0014D37C File Offset: 0x0014C37C
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attrs)
		{
			return null;
		}

		// Token: 0x06005296 RID: 21142 RVA: 0x0014D37F File Offset: 0x0014C37F
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x06005297 RID: 21143 RVA: 0x0014D388 File Offset: 0x0014C388
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attrFilter)
		{
			List<PropertyDescriptor> list = new List<PropertyDescriptor>();
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Name"));
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Value"));
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#InnerText"));
			XmlAttributeCollection attributes = this._item.Attributes;
			if (attributes != null)
			{
				for (int i = 0; i < attributes.Count; i++)
				{
					list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor(attributes[i].Name));
				}
			}
			return new PropertyDescriptorCollection(list.ToArray());
		}

		// Token: 0x06005298 RID: 21144 RVA: 0x0014D40D File Offset: 0x0014C40D
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd is XmlHierarchyData.XmlHierarchyDataPropertyDescriptor)
			{
				return this;
			}
			return null;
		}

		// Token: 0x04002DFF RID: 11775
		private XmlNode _item;

		// Token: 0x04002E00 RID: 11776
		private XmlHierarchicalEnumerable _parent;

		// Token: 0x04002E01 RID: 11777
		private string _path;

		// Token: 0x02000696 RID: 1686
		private class XmlHierarchyDataPropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06005299 RID: 21145 RVA: 0x0014D41A File Offset: 0x0014C41A
			public XmlHierarchyDataPropertyDescriptor(string name)
				: base(name, null)
			{
				this._name = name;
			}

			// Token: 0x17001503 RID: 5379
			// (get) Token: 0x0600529A RID: 21146 RVA: 0x0014D42B File Offset: 0x0014C42B
			public override Type ComponentType
			{
				get
				{
					return typeof(XmlHierarchyData);
				}
			}

			// Token: 0x17001504 RID: 5380
			// (get) Token: 0x0600529B RID: 21147 RVA: 0x0014D437 File Offset: 0x0014C437
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001505 RID: 5381
			// (get) Token: 0x0600529C RID: 21148 RVA: 0x0014D43A File Offset: 0x0014C43A
			public override Type PropertyType
			{
				get
				{
					return typeof(string);
				}
			}

			// Token: 0x0600529D RID: 21149 RVA: 0x0014D446 File Offset: 0x0014C446
			public override bool CanResetValue(object o)
			{
				return false;
			}

			// Token: 0x0600529E RID: 21150 RVA: 0x0014D44C File Offset: 0x0014C44C
			public override object GetValue(object o)
			{
				XmlHierarchyData xmlHierarchyData = o as XmlHierarchyData;
				if (xmlHierarchyData != null)
				{
					string name;
					if ((name = this._name) != null)
					{
						if (name == "#Name")
						{
							return xmlHierarchyData._item.Name;
						}
						if (name == "#Value")
						{
							return xmlHierarchyData._item.Value;
						}
						if (name == "#InnerText")
						{
							return xmlHierarchyData._item.InnerText;
						}
					}
					XmlAttributeCollection attributes = xmlHierarchyData._item.Attributes;
					if (attributes != null)
					{
						XmlAttribute xmlAttribute = attributes[this._name];
						if (xmlAttribute != null)
						{
							return xmlAttribute.Value;
						}
					}
				}
				return string.Empty;
			}

			// Token: 0x0600529F RID: 21151 RVA: 0x0014D4E5 File Offset: 0x0014C4E5
			public override void ResetValue(object o)
			{
			}

			// Token: 0x060052A0 RID: 21152 RVA: 0x0014D4E7 File Offset: 0x0014C4E7
			public override void SetValue(object o, object value)
			{
			}

			// Token: 0x060052A1 RID: 21153 RVA: 0x0014D4E9 File Offset: 0x0014C4E9
			public override bool ShouldSerializeValue(object o)
			{
				return true;
			}

			// Token: 0x04002E02 RID: 11778
			private string _name;
		}
	}
}
