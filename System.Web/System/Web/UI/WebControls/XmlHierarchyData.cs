using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000526 RID: 1318
	internal sealed class XmlHierarchyData : IHierarchyData, ICustomTypeDescriptor
	{
		// Token: 0x060042B8 RID: 17080 RVA: 0x000D98B4 File Offset: 0x000D7AB4
		internal XmlHierarchyData(XmlHierarchicalEnumerable parent, XmlNode item)
		{
			this._parent = parent;
			this._item = item;
		}

		// Token: 0x060042B9 RID: 17081 RVA: 0x000D98CA File Offset: 0x000D7ACA
		private string CreateRecursivePath(XmlNode node)
		{
			if (node.ParentNode == null)
			{
				return string.Empty;
			}
			return this.CreateRecursivePath(node.ParentNode) + this.FindNodePosition(node);
		}

		// Token: 0x060042BA RID: 17082 RVA: 0x000D98F4 File Offset: 0x000D7AF4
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

		// Token: 0x060042BB RID: 17083 RVA: 0x000D9967 File Offset: 0x000D7B67
		public override string ToString()
		{
			return this._item.Name;
		}

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x060042BC RID: 17084 RVA: 0x000D9974 File Offset: 0x000D7B74
		bool IHierarchyData.HasChildren
		{
			get
			{
				return this._item.HasChildNodes;
			}
		}

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x060042BD RID: 17085 RVA: 0x000D9981 File Offset: 0x000D7B81
		object IHierarchyData.Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x060042BE RID: 17086 RVA: 0x000D998C File Offset: 0x000D7B8C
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

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x060042BF RID: 17087 RVA: 0x000D9967 File Offset: 0x000D7B67
		string IHierarchyData.Type
		{
			get
			{
				return this._item.Name;
			}
		}

		// Token: 0x060042C0 RID: 17088 RVA: 0x000D9A0E File Offset: 0x000D7C0E
		IHierarchicalEnumerable IHierarchyData.GetChildren()
		{
			return new XmlHierarchicalEnumerable(this._item.ChildNodes);
		}

		// Token: 0x060042C1 RID: 17089 RVA: 0x000D9A20 File Offset: 0x000D7C20
		IHierarchyData IHierarchyData.GetParent()
		{
			XmlNode parentNode = this._item.ParentNode;
			if (parentNode == null)
			{
				return null;
			}
			return new XmlHierarchyData(null, parentNode);
		}

		// Token: 0x060042C2 RID: 17090 RVA: 0x000D9711 File Offset: 0x000D7911
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x060042C3 RID: 17091 RVA: 0x000A988D File Offset: 0x000A7A8D
		string ICustomTypeDescriptor.GetClassName()
		{
			return base.GetType().Name;
		}

		// Token: 0x060042C4 RID: 17092 RVA: 0x0000298D File Offset: 0x00000B8D
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x060042C5 RID: 17093 RVA: 0x0000298D File Offset: 0x00000B8D
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x0000298D File Offset: 0x00000B8D
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x060042C7 RID: 17095 RVA: 0x000D9A45 File Offset: 0x000D7C45
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Name");
		}

		// Token: 0x060042C8 RID: 17096 RVA: 0x0000298D File Offset: 0x00000B8D
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x060042C9 RID: 17097 RVA: 0x0000298D File Offset: 0x00000B8D
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x0000298D File Offset: 0x00000B8D
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attrs)
		{
			return null;
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x0009EA39 File Offset: 0x0009CC39
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060042CC RID: 17100 RVA: 0x000D9A54 File Offset: 0x000D7C54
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

		// Token: 0x060042CD RID: 17101 RVA: 0x000D9AD9 File Offset: 0x000D7CD9
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd is XmlHierarchyData.XmlHierarchyDataPropertyDescriptor)
			{
				return this;
			}
			return null;
		}

		// Token: 0x04002581 RID: 9601
		private XmlNode _item;

		// Token: 0x04002582 RID: 9602
		private XmlHierarchicalEnumerable _parent;

		// Token: 0x04002583 RID: 9603
		private string _path;

		// Token: 0x020009E0 RID: 2528
		private class XmlHierarchyDataPropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06006CEC RID: 27884 RVA: 0x00185DF9 File Offset: 0x00183FF9
			public XmlHierarchyDataPropertyDescriptor(string name)
				: base(name, null)
			{
				this._name = name;
			}

			// Token: 0x17001DFD RID: 7677
			// (get) Token: 0x06006CED RID: 27885 RVA: 0x00185E0A File Offset: 0x0018400A
			public override Type ComponentType
			{
				get
				{
					return typeof(XmlHierarchyData);
				}
			}

			// Token: 0x17001DFE RID: 7678
			// (get) Token: 0x06006CEE RID: 27886 RVA: 0x000097B7 File Offset: 0x000079B7
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001DFF RID: 7679
			// (get) Token: 0x06006CEF RID: 27887 RVA: 0x00185B9E File Offset: 0x00183D9E
			public override Type PropertyType
			{
				get
				{
					return typeof(string);
				}
			}

			// Token: 0x06006CF0 RID: 27888 RVA: 0x00007722 File Offset: 0x00005922
			public override bool CanResetValue(object o)
			{
				return false;
			}

			// Token: 0x06006CF1 RID: 27889 RVA: 0x00185E18 File Offset: 0x00184018
			public override object GetValue(object o)
			{
				XmlHierarchyData xmlHierarchyData = o as XmlHierarchyData;
				if (xmlHierarchyData != null)
				{
					string name = this._name;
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

			// Token: 0x06006CF2 RID: 27890 RVA: 0x00006164 File Offset: 0x00004364
			public override void ResetValue(object o)
			{
			}

			// Token: 0x06006CF3 RID: 27891 RVA: 0x00006164 File Offset: 0x00004364
			public override void SetValue(object o, object value)
			{
			}

			// Token: 0x06006CF4 RID: 27892 RVA: 0x000097B7 File Offset: 0x000079B7
			public override bool ShouldSerializeValue(object o)
			{
				return true;
			}

			// Token: 0x040039F7 RID: 14839
			private string _name;
		}
	}
}
