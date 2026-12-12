using System;
using System.Collections;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	// Token: 0x020000B1 RID: 177
	internal class DiscoveryDocumentSerializationWriter : XmlSerializationWriter
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x00033D7B File Offset: 0x00031F7B
		public void Write10_discovery(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteNullTagLiteral("discovery", "http://schemas.xmlsoap.org/disco/");
				return;
			}
			base.TopLevelElement();
			this.Write9_DiscoveryDocument("discovery", "http://schemas.xmlsoap.org/disco/", (DiscoveryDocument)o, true, false);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00033DB8 File Offset: 0x00031FB8
		private void Write9_DiscoveryDocument(string n, string ns, DiscoveryDocument o, bool isNullable, bool needType)
		{
			if (o == null)
			{
				if (isNullable)
				{
					base.WriteNullTagLiteral(n, ns);
				}
				return;
			}
			if (!needType)
			{
				Type type = o.GetType();
				if (!(type == typeof(DiscoveryDocument)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("DiscoveryDocument", "http://schemas.xmlsoap.org/disco/");
			}
			IList references = o.References;
			if (references != null)
			{
				for (int i = 0; i < references.Count; i++)
				{
					object obj = references[i];
					if (obj is SchemaReference)
					{
						this.Write7_SchemaReference("schemaRef", "http://schemas.xmlsoap.org/disco/schema/", (SchemaReference)obj, false, false);
					}
					else if (obj is ContractReference)
					{
						this.Write5_ContractReference("contractRef", "http://schemas.xmlsoap.org/disco/scl/", (ContractReference)obj, false, false);
					}
					else if (obj is DiscoveryDocumentReference)
					{
						this.Write3_DiscoveryDocumentReference("discoveryRef", "http://schemas.xmlsoap.org/disco/", (DiscoveryDocumentReference)obj, false, false);
					}
					else if (obj is SoapBinding)
					{
						this.Write8_SoapBinding("soap", "http://schemas.xmlsoap.org/disco/soap/", (SoapBinding)obj, false, false);
					}
					else if (obj != null)
					{
						throw base.CreateUnknownTypeException(obj);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00033EE0 File Offset: 0x000320E0
		private void Write8_SoapBinding(string n, string ns, SoapBinding o, bool isNullable, bool needType)
		{
			if (o == null)
			{
				if (isNullable)
				{
					base.WriteNullTagLiteral(n, ns);
				}
				return;
			}
			if (!needType)
			{
				Type type = o.GetType();
				if (!(type == typeof(SoapBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SoapBinding", "http://schemas.xmlsoap.org/disco/soap/");
			}
			base.WriteAttribute("address", "", o.Address);
			base.WriteAttribute("binding", "", base.FromXmlQualifiedName(o.Binding));
			base.WriteEndElement(o);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00033F7C File Offset: 0x0003217C
		private void Write3_DiscoveryDocumentReference(string n, string ns, DiscoveryDocumentReference o, bool isNullable, bool needType)
		{
			if (o == null)
			{
				if (isNullable)
				{
					base.WriteNullTagLiteral(n, ns);
				}
				return;
			}
			if (!needType)
			{
				Type type = o.GetType();
				if (!(type == typeof(DiscoveryDocumentReference)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("DiscoveryDocumentReference", "http://schemas.xmlsoap.org/disco/");
			}
			base.WriteAttribute("ref", "", o.Ref);
			base.WriteEndElement(o);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00033FFC File Offset: 0x000321FC
		private void Write5_ContractReference(string n, string ns, ContractReference o, bool isNullable, bool needType)
		{
			if (o == null)
			{
				if (isNullable)
				{
					base.WriteNullTagLiteral(n, ns);
				}
				return;
			}
			if (!needType)
			{
				Type type = o.GetType();
				if (!(type == typeof(ContractReference)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("ContractReference", "http://schemas.xmlsoap.org/disco/scl/");
			}
			base.WriteAttribute("ref", "", o.Ref);
			base.WriteAttribute("docRef", "", o.DocRef);
			base.WriteEndElement(o);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00034090 File Offset: 0x00032290
		private void Write7_SchemaReference(string n, string ns, SchemaReference o, bool isNullable, bool needType)
		{
			if (o == null)
			{
				if (isNullable)
				{
					base.WriteNullTagLiteral(n, ns);
				}
				return;
			}
			if (!needType)
			{
				Type type = o.GetType();
				if (!(type == typeof(SchemaReference)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SchemaReference", "http://schemas.xmlsoap.org/disco/schema/");
			}
			base.WriteAttribute("ref", "", o.Ref);
			base.WriteAttribute("targetNamespace", "", o.TargetNamespace);
			base.WriteEndElement(o);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0000722D File Offset: 0x0000542D
		protected override void InitCallbacks()
		{
		}
	}
}
