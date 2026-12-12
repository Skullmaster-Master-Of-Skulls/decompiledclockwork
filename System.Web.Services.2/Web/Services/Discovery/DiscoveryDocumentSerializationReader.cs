using System;
using System.Collections;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	// Token: 0x020000B2 RID: 178
	internal class DiscoveryDocumentSerializationReader : XmlSerializationReader
	{
		// Token: 0x0600064A RID: 1610 RVA: 0x00034124 File Offset: 0x00032324
		public object Read10_discovery()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id1_discovery || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = this.Read9_DiscoveryDocument(true, true);
			}
			else
			{
				base.UnknownNode(null, "http://schemas.xmlsoap.org/disco/:discovery");
			}
			return obj;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00034194 File Offset: 0x00032394
		private DiscoveryDocument Read9_DiscoveryDocument(bool isNullable, bool checkType)
		{
			XmlQualifiedName xmlQualifiedName = (checkType ? base.GetXsiType() : null);
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType && !(xmlQualifiedName == null) && (xmlQualifiedName.Name != this.id3_DiscoveryDocument || xmlQualifiedName.Namespace != this.id2_Item))
			{
				throw base.CreateUnknownTypeException(xmlQualifiedName);
			}
			if (flag)
			{
				return null;
			}
			DiscoveryDocument discoveryDocument = new DiscoveryDocument();
			IList references = discoveryDocument.References;
			bool[] array = new bool[1];
			while (base.Reader.MoveToNextAttribute())
			{
				if (!base.IsXmlnsAttribute(base.Reader.Name))
				{
					base.UnknownNode(discoveryDocument);
				}
			}
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return discoveryDocument;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					if (base.Reader.LocalName == this.id4_discoveryRef && base.Reader.NamespaceURI == this.id2_Item)
					{
						if (references == null)
						{
							base.Reader.Skip();
						}
						else
						{
							references.Add(this.Read3_DiscoveryDocumentReference(false, true));
						}
					}
					else if (base.Reader.LocalName == this.id5_contractRef && base.Reader.NamespaceURI == this.id6_Item)
					{
						if (references == null)
						{
							base.Reader.Skip();
						}
						else
						{
							references.Add(this.Read5_ContractReference(false, true));
						}
					}
					else if (base.Reader.LocalName == this.id7_schemaRef && base.Reader.NamespaceURI == this.id8_Item)
					{
						if (references == null)
						{
							base.Reader.Skip();
						}
						else
						{
							references.Add(this.Read7_SchemaReference(false, true));
						}
					}
					else if (base.Reader.LocalName == this.id9_soap && base.Reader.NamespaceURI == this.id10_Item)
					{
						if (references == null)
						{
							base.Reader.Skip();
						}
						else
						{
							references.Add(this.Read8_SoapBinding(false, true));
						}
					}
					else
					{
						base.UnknownNode(discoveryDocument, "http://schemas.xmlsoap.org/disco/:discoveryRef, http://schemas.xmlsoap.org/disco/scl/:contractRef, http://schemas.xmlsoap.org/disco/schema/:schemaRef, http://schemas.xmlsoap.org/disco/soap/:soap");
					}
				}
				else
				{
					base.UnknownNode(discoveryDocument, "http://schemas.xmlsoap.org/disco/:discoveryRef, http://schemas.xmlsoap.org/disco/scl/:contractRef, http://schemas.xmlsoap.org/disco/schema/:schemaRef, http://schemas.xmlsoap.org/disco/soap/:soap");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			base.ReadEndElement();
			return discoveryDocument;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0003440C File Offset: 0x0003260C
		private SoapBinding Read8_SoapBinding(bool isNullable, bool checkType)
		{
			XmlQualifiedName xmlQualifiedName = (checkType ? base.GetXsiType() : null);
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType && !(xmlQualifiedName == null) && (xmlQualifiedName.Name != this.id11_SoapBinding || xmlQualifiedName.Namespace != this.id10_Item))
			{
				throw base.CreateUnknownTypeException(xmlQualifiedName);
			}
			if (flag)
			{
				return null;
			}
			SoapBinding soapBinding = new SoapBinding();
			bool[] array = new bool[2];
			while (base.Reader.MoveToNextAttribute())
			{
				if (!array[0] && base.Reader.LocalName == this.id12_address && base.Reader.NamespaceURI == this.id13_Item)
				{
					soapBinding.Address = base.Reader.Value;
					array[0] = true;
				}
				else if (!array[1] && base.Reader.LocalName == this.id14_binding && base.Reader.NamespaceURI == this.id13_Item)
				{
					soapBinding.Binding = base.ToXmlQualifiedName(base.Reader.Value);
					array[1] = true;
				}
				else if (!base.IsXmlnsAttribute(base.Reader.Name))
				{
					base.UnknownNode(soapBinding, ":address, :binding");
				}
			}
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return soapBinding;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(soapBinding, "");
				}
				else
				{
					base.UnknownNode(soapBinding, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			base.ReadEndElement();
			return soapBinding;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000345E0 File Offset: 0x000327E0
		private SchemaReference Read7_SchemaReference(bool isNullable, bool checkType)
		{
			XmlQualifiedName xmlQualifiedName = (checkType ? base.GetXsiType() : null);
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType && !(xmlQualifiedName == null) && (xmlQualifiedName.Name != this.id15_SchemaReference || xmlQualifiedName.Namespace != this.id8_Item))
			{
				throw base.CreateUnknownTypeException(xmlQualifiedName);
			}
			if (flag)
			{
				return null;
			}
			SchemaReference schemaReference = new SchemaReference();
			bool[] array = new bool[2];
			while (base.Reader.MoveToNextAttribute())
			{
				if (!array[0] && base.Reader.LocalName == this.id16_ref && base.Reader.NamespaceURI == this.id13_Item)
				{
					schemaReference.Ref = base.Reader.Value;
					array[0] = true;
				}
				else if (!array[1] && base.Reader.LocalName == this.id17_targetNamespace && base.Reader.NamespaceURI == this.id13_Item)
				{
					schemaReference.TargetNamespace = base.Reader.Value;
					array[1] = true;
				}
				else if (!base.IsXmlnsAttribute(base.Reader.Name))
				{
					base.UnknownNode(schemaReference, ":ref, :targetNamespace");
				}
			}
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return schemaReference;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(schemaReference, "");
				}
				else
				{
					base.UnknownNode(schemaReference, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			base.ReadEndElement();
			return schemaReference;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000347AC File Offset: 0x000329AC
		private ContractReference Read5_ContractReference(bool isNullable, bool checkType)
		{
			XmlQualifiedName xmlQualifiedName = (checkType ? base.GetXsiType() : null);
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType && !(xmlQualifiedName == null) && (xmlQualifiedName.Name != this.id18_ContractReference || xmlQualifiedName.Namespace != this.id6_Item))
			{
				throw base.CreateUnknownTypeException(xmlQualifiedName);
			}
			if (flag)
			{
				return null;
			}
			ContractReference contractReference = new ContractReference();
			bool[] array = new bool[2];
			while (base.Reader.MoveToNextAttribute())
			{
				if (!array[0] && base.Reader.LocalName == this.id16_ref && base.Reader.NamespaceURI == this.id13_Item)
				{
					contractReference.Ref = base.Reader.Value;
					array[0] = true;
				}
				else if (!array[1] && base.Reader.LocalName == this.id19_docRef && base.Reader.NamespaceURI == this.id13_Item)
				{
					contractReference.DocRef = base.Reader.Value;
					array[1] = true;
				}
				else if (!base.IsXmlnsAttribute(base.Reader.Name))
				{
					base.UnknownNode(contractReference, ":ref, :docRef");
				}
			}
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return contractReference;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(contractReference, "");
				}
				else
				{
					base.UnknownNode(contractReference, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			base.ReadEndElement();
			return contractReference;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00034978 File Offset: 0x00032B78
		private DiscoveryDocumentReference Read3_DiscoveryDocumentReference(bool isNullable, bool checkType)
		{
			XmlQualifiedName xmlQualifiedName = (checkType ? base.GetXsiType() : null);
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType && !(xmlQualifiedName == null) && (xmlQualifiedName.Name != this.id20_DiscoveryDocumentReference || xmlQualifiedName.Namespace != this.id2_Item))
			{
				throw base.CreateUnknownTypeException(xmlQualifiedName);
			}
			if (flag)
			{
				return null;
			}
			DiscoveryDocumentReference discoveryDocumentReference = new DiscoveryDocumentReference();
			bool[] array = new bool[1];
			while (base.Reader.MoveToNextAttribute())
			{
				if (!array[0] && base.Reader.LocalName == this.id16_ref && base.Reader.NamespaceURI == this.id13_Item)
				{
					discoveryDocumentReference.Ref = base.Reader.Value;
					array[0] = true;
				}
				else if (!base.IsXmlnsAttribute(base.Reader.Name))
				{
					base.UnknownNode(discoveryDocumentReference, ":ref");
				}
			}
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return discoveryDocumentReference;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(discoveryDocumentReference, "");
				}
				else
				{
					base.UnknownNode(discoveryDocumentReference, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			base.ReadEndElement();
			return discoveryDocumentReference;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000722D File Offset: 0x0000542D
		protected override void InitCallbacks()
		{
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00034AFC File Offset: 0x00032CFC
		protected override void InitIDs()
		{
			this.id1_discovery = base.Reader.NameTable.Add("discovery");
			this.id4_discoveryRef = base.Reader.NameTable.Add("discoveryRef");
			this.id19_docRef = base.Reader.NameTable.Add("docRef");
			this.id8_Item = base.Reader.NameTable.Add("http://schemas.xmlsoap.org/disco/schema/");
			this.id14_binding = base.Reader.NameTable.Add("binding");
			this.id20_DiscoveryDocumentReference = base.Reader.NameTable.Add("DiscoveryDocumentReference");
			this.id17_targetNamespace = base.Reader.NameTable.Add("targetNamespace");
			this.id5_contractRef = base.Reader.NameTable.Add("contractRef");
			this.id10_Item = base.Reader.NameTable.Add("http://schemas.xmlsoap.org/disco/soap/");
			this.id13_Item = base.Reader.NameTable.Add("");
			this.id7_schemaRef = base.Reader.NameTable.Add("schemaRef");
			this.id3_DiscoveryDocument = base.Reader.NameTable.Add("DiscoveryDocument");
			this.id9_soap = base.Reader.NameTable.Add("soap");
			this.id12_address = base.Reader.NameTable.Add("address");
			this.id16_ref = base.Reader.NameTable.Add("ref");
			this.id11_SoapBinding = base.Reader.NameTable.Add("SoapBinding");
			this.id18_ContractReference = base.Reader.NameTable.Add("ContractReference");
			this.id2_Item = base.Reader.NameTable.Add("http://schemas.xmlsoap.org/disco/");
			this.id15_SchemaReference = base.Reader.NameTable.Add("SchemaReference");
			this.id6_Item = base.Reader.NameTable.Add("http://schemas.xmlsoap.org/disco/scl/");
		}

		// Token: 0x04000477 RID: 1143
		private string id1_discovery;

		// Token: 0x04000478 RID: 1144
		private string id4_discoveryRef;

		// Token: 0x04000479 RID: 1145
		private string id19_docRef;

		// Token: 0x0400047A RID: 1146
		private string id8_Item;

		// Token: 0x0400047B RID: 1147
		private string id14_binding;

		// Token: 0x0400047C RID: 1148
		private string id20_DiscoveryDocumentReference;

		// Token: 0x0400047D RID: 1149
		private string id17_targetNamespace;

		// Token: 0x0400047E RID: 1150
		private string id5_contractRef;

		// Token: 0x0400047F RID: 1151
		private string id10_Item;

		// Token: 0x04000480 RID: 1152
		private string id13_Item;

		// Token: 0x04000481 RID: 1153
		private string id7_schemaRef;

		// Token: 0x04000482 RID: 1154
		private string id3_DiscoveryDocument;

		// Token: 0x04000483 RID: 1155
		private string id9_soap;

		// Token: 0x04000484 RID: 1156
		private string id12_address;

		// Token: 0x04000485 RID: 1157
		private string id16_ref;

		// Token: 0x04000486 RID: 1158
		private string id11_SoapBinding;

		// Token: 0x04000487 RID: 1159
		private string id18_ContractReference;

		// Token: 0x04000488 RID: 1160
		private string id2_Item;

		// Token: 0x04000489 RID: 1161
		private string id15_SchemaReference;

		// Token: 0x0400048A RID: 1162
		private string id6_Item;
	}
}
