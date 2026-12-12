using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000522 RID: 1314
	internal sealed class XmlDataSourceNodeDescriptor : ICustomTypeDescriptor, IXPathNavigable
	{
		// Token: 0x060042A0 RID: 17056 RVA: 0x000D9702 File Offset: 0x000D7902
		public XmlDataSourceNodeDescriptor(XmlNode node)
		{
			this._node = node;
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x000D9711 File Offset: 0x000D7911
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x060042A2 RID: 17058 RVA: 0x000A988D File Offset: 0x000A7A8D
		string ICustomTypeDescriptor.GetClassName()
		{
			return base.GetType().Name;
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x0000298D File Offset: 0x00000B8D
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x0000298D File Offset: 0x00000B8D
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x0000298D File Offset: 0x00000B8D
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x0000298D File Offset: 0x00000B8D
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x0000298D File Offset: 0x00000B8D
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x0000298D File Offset: 0x00000B8D
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x0000298D File Offset: 0x00000B8D
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attrs)
		{
			return null;
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x0009EA39 File Offset: 0x0009CC39
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x000D9718 File Offset: 0x000D7918
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attrFilter)
		{
			List<PropertyDescriptor> list = new List<PropertyDescriptor>();
			XmlAttributeCollection attributes = this._node.Attributes;
			if (attributes != null)
			{
				for (int i = 0; i < attributes.Count; i++)
				{
					list.Add(new XmlDataSourceNodeDescriptor.XmlDataSourcePropertyDescriptor(attributes[i].Name));
				}
			}
			return new PropertyDescriptorCollection(list.ToArray());
		}

		// Token: 0x060042AC RID: 17068 RVA: 0x000D976D File Offset: 0x000D796D
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd is XmlDataSourceNodeDescriptor.XmlDataSourcePropertyDescriptor)
			{
				return this;
			}
			return null;
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x000D977A File Offset: 0x000D797A
		XPathNavigator IXPathNavigable.CreateNavigator()
		{
			return this._node.CreateNavigator();
		}

		// Token: 0x0400257B RID: 9595
		private XmlNode _node;

		// Token: 0x020009DD RID: 2525
		private class XmlDataSourcePropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06006CD6 RID: 27862 RVA: 0x00185B81 File Offset: 0x00183D81
			public XmlDataSourcePropertyDescriptor(string name)
				: base(name, null)
			{
				this._name = name;
			}

			// Token: 0x17001DF5 RID: 7669
			// (get) Token: 0x06006CD7 RID: 27863 RVA: 0x00185B92 File Offset: 0x00183D92
			public override Type ComponentType
			{
				get
				{
					return typeof(XmlDataSourceNodeDescriptor);
				}
			}

			// Token: 0x17001DF6 RID: 7670
			// (get) Token: 0x06006CD8 RID: 27864 RVA: 0x000097B7 File Offset: 0x000079B7
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001DF7 RID: 7671
			// (get) Token: 0x06006CD9 RID: 27865 RVA: 0x00185B9E File Offset: 0x00183D9E
			public override Type PropertyType
			{
				get
				{
					return typeof(string);
				}
			}

			// Token: 0x06006CDA RID: 27866 RVA: 0x00007722 File Offset: 0x00005922
			public override bool CanResetValue(object o)
			{
				return false;
			}

			// Token: 0x06006CDB RID: 27867 RVA: 0x00185BAC File Offset: 0x00183DAC
			public override object GetValue(object o)
			{
				XmlDataSourceNodeDescriptor xmlDataSourceNodeDescriptor = o as XmlDataSourceNodeDescriptor;
				if (xmlDataSourceNodeDescriptor != null)
				{
					XmlAttributeCollection attributes = xmlDataSourceNodeDescriptor._node.Attributes;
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

			// Token: 0x06006CDC RID: 27868 RVA: 0x00006164 File Offset: 0x00004364
			public override void ResetValue(object o)
			{
			}

			// Token: 0x06006CDD RID: 27869 RVA: 0x00006164 File Offset: 0x00004364
			public override void SetValue(object o, object value)
			{
			}

			// Token: 0x06006CDE RID: 27870 RVA: 0x000097B7 File Offset: 0x000079B7
			public override bool ShouldSerializeValue(object o)
			{
				return true;
			}

			// Token: 0x040039F0 RID: 14832
			private string _name;
		}
	}
}
