using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x0200007C RID: 124
	internal class ServiceDescriptionSerializationWriter : XmlSerializationWriter
	{
		// Token: 0x060003DC RID: 988 RVA: 0x0000D7A7 File Offset: 0x0000B9A7
		public void Write125_definitions(object o)
		{
			base.WriteStartDocument();
			if (o == null)
			{
				base.WriteNullTagLiteral("definitions", "http://schemas.xmlsoap.org/wsdl/");
				return;
			}
			base.TopLevelElement();
			this.Write124_ServiceDescription("definitions", "http://schemas.xmlsoap.org/wsdl/", (ServiceDescription)o, true, false);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000D7E4 File Offset: 0x0000B9E4
		private void Write124_ServiceDescription(string n, string ns, ServiceDescription o, bool isNullable, bool needType)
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
				if (!(type == typeof(ServiceDescription)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("ServiceDescription", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("targetNamespace", "", o.TargetNamespace);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				ImportCollection imports = o.Imports;
				if (imports != null)
				{
					for (int k = 0; k < ((ICollection)imports).Count; k++)
					{
						this.Write4_Import("import", "http://schemas.xmlsoap.org/wsdl/", imports[k], false, false);
					}
				}
				this.Write67_Types("types", "http://schemas.xmlsoap.org/wsdl/", o.Types, false, false);
				MessageCollection messages = o.Messages;
				if (messages != null)
				{
					for (int l = 0; l < ((ICollection)messages).Count; l++)
					{
						this.Write69_Message("message", "http://schemas.xmlsoap.org/wsdl/", messages[l], false, false);
					}
				}
				PortTypeCollection portTypes = o.PortTypes;
				if (portTypes != null)
				{
					for (int m = 0; m < ((ICollection)portTypes).Count; m++)
					{
						this.Write75_PortType("portType", "http://schemas.xmlsoap.org/wsdl/", portTypes[m], false, false);
					}
				}
				BindingCollection bindings = o.Bindings;
				if (bindings != null)
				{
					for (int num = 0; num < ((ICollection)bindings).Count; num++)
					{
						this.Write117_Binding("binding", "http://schemas.xmlsoap.org/wsdl/", bindings[num], false, false);
					}
				}
				ServiceCollection services = o.Services;
				if (services != null)
				{
					for (int num2 = 0; num2 < ((ICollection)services).Count; num2++)
					{
						this.Write123_Service("service", "http://schemas.xmlsoap.org/wsdl/", services[num2], false, false);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000DA8C File Offset: 0x0000BC8C
		private void Write123_Service(string n, string ns, Service o, bool isNullable, bool needType)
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
				if (!(type == typeof(Service)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("Service", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				PortCollection ports = o.Ports;
				if (ports != null)
				{
					for (int k = 0; k < ((ICollection)ports).Count; k++)
					{
						this.Write122_Port("port", "http://schemas.xmlsoap.org/wsdl/", ports[k], false, false);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000DC14 File Offset: 0x0000BE14
		private void Write122_Port(string n, string ns, Port o, bool isNullable, bool needType)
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
				if (!(type == typeof(Port)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("Port", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("binding", "", base.FromXmlQualifiedName(o.Binding));
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						object obj = extensions[j];
						if (obj is Soap12AddressBinding)
						{
							this.Write121_Soap12AddressBinding("address", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12AddressBinding)obj, false, false);
						}
						else if (obj is HttpAddressBinding)
						{
							this.Write118_HttpAddressBinding("address", "http://schemas.xmlsoap.org/wsdl/http/", (HttpAddressBinding)obj, false, false);
						}
						else if (obj is SoapAddressBinding)
						{
							this.Write119_SoapAddressBinding("address", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapAddressBinding)obj, false, false);
						}
						else if (obj is XmlElement)
						{
							XmlElement xmlElement = (XmlElement)obj;
							if (xmlElement == null && xmlElement != null)
							{
								throw base.CreateInvalidAnyTypeException(xmlElement);
							}
							base.WriteElementLiteral(xmlElement, "", null, false, true);
						}
						else if (obj != null)
						{
							throw base.CreateUnknownTypeException(obj);
						}
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000DDF8 File Offset: 0x0000BFF8
		private void Write119_SoapAddressBinding(string n, string ns, SoapAddressBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(SoapAddressBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SoapAddressBinding", "http://schemas.xmlsoap.org/wsdl/soap/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("location", "", o.Location);
			base.WriteEndElement(o);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000DE9C File Offset: 0x0000C09C
		private void Write118_HttpAddressBinding(string n, string ns, HttpAddressBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(HttpAddressBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("HttpAddressBinding", "http://schemas.xmlsoap.org/wsdl/http/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("location", "", o.Location);
			base.WriteEndElement(o);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000DF40 File Offset: 0x0000C140
		private void Write121_Soap12AddressBinding(string n, string ns, Soap12AddressBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(Soap12AddressBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("Soap12AddressBinding", "http://schemas.xmlsoap.org/wsdl/soap12/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("location", "", o.Location);
			base.WriteEndElement(o);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000DFE4 File Offset: 0x0000C1E4
		private void Write117_Binding(string n, string ns, Binding o, bool isNullable, bool needType)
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
				if (!(type == typeof(Binding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("Binding", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("type", "", base.FromXmlQualifiedName(o.Type));
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						object obj = extensions[j];
						if (obj is Soap12Binding)
						{
							this.Write84_Soap12Binding("binding", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12Binding)obj, false, false);
						}
						else if (obj is HttpBinding)
						{
							this.Write77_HttpBinding("binding", "http://schemas.xmlsoap.org/wsdl/http/", (HttpBinding)obj, false, false);
						}
						else if (obj is SoapBinding)
						{
							this.Write80_SoapBinding("binding", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapBinding)obj, false, false);
						}
						else if (obj is XmlElement)
						{
							XmlElement xmlElement = (XmlElement)obj;
							if (xmlElement == null && xmlElement != null)
							{
								throw base.CreateInvalidAnyTypeException(xmlElement);
							}
							base.WriteElementLiteral(xmlElement, "", null, false, true);
						}
						else if (obj != null)
						{
							throw base.CreateUnknownTypeException(obj);
						}
					}
				}
				OperationBindingCollection operations = o.Operations;
				if (operations != null)
				{
					for (int k = 0; k < ((ICollection)operations).Count; k++)
					{
						this.Write116_OperationBinding("operation", "http://schemas.xmlsoap.org/wsdl/", operations[k], false, false);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000E204 File Offset: 0x0000C404
		private void Write116_OperationBinding(string n, string ns, OperationBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(OperationBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("OperationBinding", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						object obj = extensions[j];
						if (obj is Soap12OperationBinding)
						{
							this.Write88_Soap12OperationBinding("operation", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12OperationBinding)obj, false, false);
						}
						else if (obj is HttpOperationBinding)
						{
							this.Write85_HttpOperationBinding("operation", "http://schemas.xmlsoap.org/wsdl/http/", (HttpOperationBinding)obj, false, false);
						}
						else if (obj is SoapOperationBinding)
						{
							this.Write86_SoapOperationBinding("operation", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapOperationBinding)obj, false, false);
						}
						else if (obj is XmlElement)
						{
							XmlElement xmlElement = (XmlElement)obj;
							if (xmlElement == null && xmlElement != null)
							{
								throw base.CreateInvalidAnyTypeException(xmlElement);
							}
							base.WriteElementLiteral(xmlElement, "", null, false, true);
						}
						else if (obj != null)
						{
							throw base.CreateUnknownTypeException(obj);
						}
					}
				}
				this.Write110_InputBinding("input", "http://schemas.xmlsoap.org/wsdl/", o.Input, false, false);
				this.Write111_OutputBinding("output", "http://schemas.xmlsoap.org/wsdl/", o.Output, false, false);
				FaultBindingCollection faults = o.Faults;
				if (faults != null)
				{
					for (int k = 0; k < ((ICollection)faults).Count; k++)
					{
						this.Write115_FaultBinding("fault", "http://schemas.xmlsoap.org/wsdl/", faults[k], false, false);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000E438 File Offset: 0x0000C638
		private void Write115_FaultBinding(string n, string ns, FaultBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(FaultBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("FaultBinding", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						object obj = extensions[j];
						if (obj is Soap12FaultBinding)
						{
							this.Write114_Soap12FaultBinding("fault", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12FaultBinding)obj, false, false);
						}
						else if (obj is SoapFaultBinding)
						{
							this.Write112_SoapFaultBinding("fault", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapFaultBinding)obj, false, false);
						}
						else if (obj is XmlElement)
						{
							XmlElement xmlElement = (XmlElement)obj;
							if (xmlElement == null && xmlElement != null)
							{
								throw base.CreateInvalidAnyTypeException(xmlElement);
							}
							base.WriteElementLiteral(xmlElement, "", null, false, true);
						}
						else if (obj != null)
						{
							throw base.CreateUnknownTypeException(obj);
						}
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000E5D8 File Offset: 0x0000C7D8
		private void Write112_SoapFaultBinding(string n, string ns, SoapFaultBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(SoapFaultBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SoapFaultBinding", "http://schemas.xmlsoap.org/wsdl/soap/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			if (o.Use != SoapBindingUse.Default)
			{
				base.WriteAttribute("use", "", this.Write98_SoapBindingUse(o.Use));
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("namespace", "", o.Namespace);
			if (o.Encoding != null && o.Encoding.Length != 0)
			{
				base.WriteAttribute("encodingStyle", "", o.Encoding);
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000E6E0 File Offset: 0x0000C8E0
		private string Write98_SoapBindingUse(SoapBindingUse v)
		{
			string text;
			if (v != SoapBindingUse.Encoded)
			{
				if (v != SoapBindingUse.Literal)
				{
					throw base.CreateInvalidEnumValueException(((long)v).ToString(CultureInfo.InvariantCulture), "System.Web.Services.Description.SoapBindingUse");
				}
				text = "literal";
			}
			else
			{
				text = "encoded";
			}
			return text;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000E728 File Offset: 0x0000C928
		private void Write114_Soap12FaultBinding(string n, string ns, Soap12FaultBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(Soap12FaultBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("Soap12FaultBinding", "http://schemas.xmlsoap.org/wsdl/soap12/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			if (o.Use != SoapBindingUse.Default)
			{
				base.WriteAttribute("use", "", this.Write100_SoapBindingUse(o.Use));
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("namespace", "", o.Namespace);
			if (o.Encoding != null && o.Encoding.Length != 0)
			{
				base.WriteAttribute("encodingStyle", "", o.Encoding);
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000E830 File Offset: 0x0000CA30
		private string Write100_SoapBindingUse(SoapBindingUse v)
		{
			string text;
			if (v != SoapBindingUse.Encoded)
			{
				if (v != SoapBindingUse.Literal)
				{
					throw base.CreateInvalidEnumValueException(((long)v).ToString(CultureInfo.InvariantCulture), "System.Web.Services.Description.SoapBindingUse");
				}
				text = "literal";
			}
			else
			{
				text = "encoded";
			}
			return text;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000E878 File Offset: 0x0000CA78
		private void Write111_OutputBinding(string n, string ns, OutputBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(OutputBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("OutputBinding", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						object obj = extensions[j];
						if (obj is Soap12BodyBinding)
						{
							this.Write102_Soap12BodyBinding("body", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12BodyBinding)obj, false, false);
						}
						else if (obj is Soap12HeaderBinding)
						{
							this.Write109_Soap12HeaderBinding("header", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12HeaderBinding)obj, false, false);
						}
						else if (obj is SoapHeaderBinding)
						{
							this.Write106_SoapHeaderBinding("header", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapHeaderBinding)obj, false, false);
						}
						else if (obj is SoapBodyBinding)
						{
							this.Write99_SoapBodyBinding("body", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapBodyBinding)obj, false, false);
						}
						else if (obj is MimeXmlBinding)
						{
							this.Write94_MimeXmlBinding("mimeXml", "http://schemas.xmlsoap.org/wsdl/mime/", (MimeXmlBinding)obj, false, false);
						}
						else if (obj is MimeContentBinding)
						{
							this.Write93_MimeContentBinding("content", "http://schemas.xmlsoap.org/wsdl/mime/", (MimeContentBinding)obj, false, false);
						}
						else if (obj is MimeTextBinding)
						{
							this.Write97_MimeTextBinding("text", "http://microsoft.com/wsdl/mime/textMatching/", (MimeTextBinding)obj, false, false);
						}
						else if (obj is MimeMultipartRelatedBinding)
						{
							this.Write104_MimeMultipartRelatedBinding("multipartRelated", "http://schemas.xmlsoap.org/wsdl/mime/", (MimeMultipartRelatedBinding)obj, false, false);
						}
						else if (obj is XmlElement)
						{
							XmlElement xmlElement = (XmlElement)obj;
							if (xmlElement == null && xmlElement != null)
							{
								throw base.CreateInvalidAnyTypeException(xmlElement);
							}
							base.WriteElementLiteral(xmlElement, "", null, false, true);
						}
						else if (obj != null)
						{
							throw base.CreateUnknownTypeException(obj);
						}
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000EB00 File Offset: 0x0000CD00
		private void Write104_MimeMultipartRelatedBinding(string n, string ns, MimeMultipartRelatedBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(MimeMultipartRelatedBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("MimeMultipartRelatedBinding", "http://schemas.xmlsoap.org/wsdl/mime/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			MimePartCollection parts = o.Parts;
			if (parts != null)
			{
				for (int i = 0; i < ((ICollection)parts).Count; i++)
				{
					this.Write103_MimePart("part", "http://schemas.xmlsoap.org/wsdl/mime/", parts[i], false, false);
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000EBC0 File Offset: 0x0000CDC0
		private void Write103_MimePart(string n, string ns, MimePart o, bool isNullable, bool needType)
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
				if (!(type == typeof(MimePart)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("MimePart", "http://schemas.xmlsoap.org/wsdl/mime/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
			if (extensions != null)
			{
				for (int i = 0; i < ((ICollection)extensions).Count; i++)
				{
					object obj = extensions[i];
					if (obj is Soap12BodyBinding)
					{
						this.Write102_Soap12BodyBinding("body", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12BodyBinding)obj, false, false);
					}
					else if (obj is SoapBodyBinding)
					{
						this.Write99_SoapBodyBinding("body", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapBodyBinding)obj, false, false);
					}
					else if (obj is MimeContentBinding)
					{
						this.Write93_MimeContentBinding("content", "http://schemas.xmlsoap.org/wsdl/mime/", (MimeContentBinding)obj, false, false);
					}
					else if (obj is MimeXmlBinding)
					{
						this.Write94_MimeXmlBinding("mimeXml", "http://schemas.xmlsoap.org/wsdl/mime/", (MimeXmlBinding)obj, false, false);
					}
					else if (obj is MimeTextBinding)
					{
						this.Write97_MimeTextBinding("text", "http://microsoft.com/wsdl/mime/textMatching/", (MimeTextBinding)obj, false, false);
					}
					else if (obj is XmlElement)
					{
						XmlElement xmlElement = (XmlElement)obj;
						if (xmlElement == null && xmlElement != null)
						{
							throw base.CreateInvalidAnyTypeException(xmlElement);
						}
						base.WriteElementLiteral(xmlElement, "", null, false, true);
					}
					else if (obj != null)
					{
						throw base.CreateUnknownTypeException(obj);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000ED68 File Offset: 0x0000CF68
		private void Write97_MimeTextBinding(string n, string ns, MimeTextBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(MimeTextBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("MimeTextBinding", "http://microsoft.com/wsdl/mime/textMatching/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			MimeTextMatchCollection matches = o.Matches;
			if (matches != null)
			{
				for (int i = 0; i < ((ICollection)matches).Count; i++)
				{
					this.Write96_MimeTextMatch("match", "http://microsoft.com/wsdl/mime/textMatching/", matches[i], false, false);
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000EE28 File Offset: 0x0000D028
		private void Write96_MimeTextMatch(string n, string ns, MimeTextMatch o, bool isNullable, bool needType)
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
				if (!(type == typeof(MimeTextMatch)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("MimeTextMatch", "http://microsoft.com/wsdl/mime/textMatching/");
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("type", "", o.Type);
			if (o.Group != 1)
			{
				base.WriteAttribute("group", "", XmlConvert.ToString(o.Group));
			}
			if (o.Capture != 0)
			{
				base.WriteAttribute("capture", "", XmlConvert.ToString(o.Capture));
			}
			if (o.RepeatsString != "1")
			{
				base.WriteAttribute("repeats", "", o.RepeatsString);
			}
			base.WriteAttribute("pattern", "", o.Pattern);
			base.WriteAttribute("ignoreCase", "", XmlConvert.ToString(o.IgnoreCase));
			MimeTextMatchCollection matches = o.Matches;
			if (matches != null)
			{
				for (int i = 0; i < ((ICollection)matches).Count; i++)
				{
					this.Write96_MimeTextMatch("match", "http://microsoft.com/wsdl/mime/textMatching/", matches[i], false, false);
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000EF90 File Offset: 0x0000D190
		private void Write94_MimeXmlBinding(string n, string ns, MimeXmlBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(MimeXmlBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("MimeXmlBinding", "http://schemas.xmlsoap.org/wsdl/mime/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("part", "", o.Part);
			base.WriteEndElement(o);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000F034 File Offset: 0x0000D234
		private void Write93_MimeContentBinding(string n, string ns, MimeContentBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(MimeContentBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("MimeContentBinding", "http://schemas.xmlsoap.org/wsdl/mime/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("part", "", o.Part);
			base.WriteAttribute("type", "", o.Type);
			base.WriteEndElement(o);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000F0EC File Offset: 0x0000D2EC
		private void Write99_SoapBodyBinding(string n, string ns, SoapBodyBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(SoapBodyBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SoapBodyBinding", "http://schemas.xmlsoap.org/wsdl/soap/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			if (o.Use != SoapBindingUse.Default)
			{
				base.WriteAttribute("use", "", this.Write98_SoapBindingUse(o.Use));
			}
			if (o.Namespace != null && o.Namespace.Length != 0)
			{
				base.WriteAttribute("namespace", "", o.Namespace);
			}
			if (o.Encoding != null && o.Encoding.Length != 0)
			{
				base.WriteAttribute("encodingStyle", "", o.Encoding);
			}
			base.WriteAttribute("parts", "", o.PartsString);
			base.WriteEndElement(o);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000F208 File Offset: 0x0000D408
		private void Write102_Soap12BodyBinding(string n, string ns, Soap12BodyBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(Soap12BodyBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("Soap12BodyBinding", "http://schemas.xmlsoap.org/wsdl/soap12/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			if (o.Use != SoapBindingUse.Default)
			{
				base.WriteAttribute("use", "", this.Write100_SoapBindingUse(o.Use));
			}
			if (o.Namespace != null && o.Namespace.Length != 0)
			{
				base.WriteAttribute("namespace", "", o.Namespace);
			}
			if (o.Encoding != null && o.Encoding.Length != 0)
			{
				base.WriteAttribute("encodingStyle", "", o.Encoding);
			}
			base.WriteAttribute("parts", "", o.PartsString);
			base.WriteEndElement(o);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000F324 File Offset: 0x0000D524
		private void Write106_SoapHeaderBinding(string n, string ns, SoapHeaderBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(SoapHeaderBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SoapHeaderBinding", "http://schemas.xmlsoap.org/wsdl/soap/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("message", "", base.FromXmlQualifiedName(o.Message));
			base.WriteAttribute("part", "", o.Part);
			if (o.Use != SoapBindingUse.Default)
			{
				base.WriteAttribute("use", "", this.Write98_SoapBindingUse(o.Use));
			}
			if (o.Encoding != null && o.Encoding.Length != 0)
			{
				base.WriteAttribute("encodingStyle", "", o.Encoding);
			}
			if (o.Namespace != null && o.Namespace.Length != 0)
			{
				base.WriteAttribute("namespace", "", o.Namespace);
			}
			this.Write105_SoapHeaderFaultBinding("headerfault", "http://schemas.xmlsoap.org/wsdl/soap/", o.Fault, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000F474 File Offset: 0x0000D674
		private void Write105_SoapHeaderFaultBinding(string n, string ns, SoapHeaderFaultBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(SoapHeaderFaultBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SoapHeaderFaultBinding", "http://schemas.xmlsoap.org/wsdl/soap/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("message", "", base.FromXmlQualifiedName(o.Message));
			base.WriteAttribute("part", "", o.Part);
			if (o.Use != SoapBindingUse.Default)
			{
				base.WriteAttribute("use", "", this.Write98_SoapBindingUse(o.Use));
			}
			if (o.Encoding != null && o.Encoding.Length != 0)
			{
				base.WriteAttribute("encodingStyle", "", o.Encoding);
			}
			if (o.Namespace != null && o.Namespace.Length != 0)
			{
				base.WriteAttribute("namespace", "", o.Namespace);
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000F5AC File Offset: 0x0000D7AC
		private void Write109_Soap12HeaderBinding(string n, string ns, Soap12HeaderBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(Soap12HeaderBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("Soap12HeaderBinding", "http://schemas.xmlsoap.org/wsdl/soap12/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("message", "", base.FromXmlQualifiedName(o.Message));
			base.WriteAttribute("part", "", o.Part);
			if (o.Use != SoapBindingUse.Default)
			{
				base.WriteAttribute("use", "", this.Write100_SoapBindingUse(o.Use));
			}
			if (o.Encoding != null && o.Encoding.Length != 0)
			{
				base.WriteAttribute("encodingStyle", "", o.Encoding);
			}
			if (o.Namespace != null && o.Namespace.Length != 0)
			{
				base.WriteAttribute("namespace", "", o.Namespace);
			}
			this.Write107_SoapHeaderFaultBinding("headerfault", "http://schemas.xmlsoap.org/wsdl/soap12/", o.Fault, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000F6FC File Offset: 0x0000D8FC
		private void Write107_SoapHeaderFaultBinding(string n, string ns, SoapHeaderFaultBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(SoapHeaderFaultBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SoapHeaderFaultBinding", "http://schemas.xmlsoap.org/wsdl/soap12/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("message", "", base.FromXmlQualifiedName(o.Message));
			base.WriteAttribute("part", "", o.Part);
			if (o.Use != SoapBindingUse.Default)
			{
				base.WriteAttribute("use", "", this.Write100_SoapBindingUse(o.Use));
			}
			if (o.Encoding != null && o.Encoding.Length != 0)
			{
				base.WriteAttribute("encodingStyle", "", o.Encoding);
			}
			if (o.Namespace != null && o.Namespace.Length != 0)
			{
				base.WriteAttribute("namespace", "", o.Namespace);
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000F834 File Offset: 0x0000DA34
		private void Write110_InputBinding(string n, string ns, InputBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(InputBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("InputBinding", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						object obj = extensions[j];
						if (obj is Soap12BodyBinding)
						{
							this.Write102_Soap12BodyBinding("body", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12BodyBinding)obj, false, false);
						}
						else if (obj is Soap12HeaderBinding)
						{
							this.Write109_Soap12HeaderBinding("header", "http://schemas.xmlsoap.org/wsdl/soap12/", (Soap12HeaderBinding)obj, false, false);
						}
						else if (obj is SoapBodyBinding)
						{
							this.Write99_SoapBodyBinding("body", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapBodyBinding)obj, false, false);
						}
						else if (obj is SoapHeaderBinding)
						{
							this.Write106_SoapHeaderBinding("header", "http://schemas.xmlsoap.org/wsdl/soap/", (SoapHeaderBinding)obj, false, false);
						}
						else if (obj is MimeTextBinding)
						{
							this.Write97_MimeTextBinding("text", "http://microsoft.com/wsdl/mime/textMatching/", (MimeTextBinding)obj, false, false);
						}
						else if (obj is HttpUrlReplacementBinding)
						{
							this.Write91_HttpUrlReplacementBinding("urlReplacement", "http://schemas.xmlsoap.org/wsdl/http/", (HttpUrlReplacementBinding)obj, false, false);
						}
						else if (obj is HttpUrlEncodedBinding)
						{
							this.Write90_HttpUrlEncodedBinding("urlEncoded", "http://schemas.xmlsoap.org/wsdl/http/", (HttpUrlEncodedBinding)obj, false, false);
						}
						else if (obj is MimeContentBinding)
						{
							this.Write93_MimeContentBinding("content", "http://schemas.xmlsoap.org/wsdl/mime/", (MimeContentBinding)obj, false, false);
						}
						else if (obj is MimeMultipartRelatedBinding)
						{
							this.Write104_MimeMultipartRelatedBinding("multipartRelated", "http://schemas.xmlsoap.org/wsdl/mime/", (MimeMultipartRelatedBinding)obj, false, false);
						}
						else if (obj is MimeXmlBinding)
						{
							this.Write94_MimeXmlBinding("mimeXml", "http://schemas.xmlsoap.org/wsdl/mime/", (MimeXmlBinding)obj, false, false);
						}
						else if (obj is XmlElement)
						{
							XmlElement xmlElement = (XmlElement)obj;
							if (xmlElement == null && xmlElement != null)
							{
								throw base.CreateInvalidAnyTypeException(xmlElement);
							}
							base.WriteElementLiteral(xmlElement, "", null, false, true);
						}
						else if (obj != null)
						{
							throw base.CreateUnknownTypeException(obj);
						}
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000FB0C File Offset: 0x0000DD0C
		private void Write90_HttpUrlEncodedBinding(string n, string ns, HttpUrlEncodedBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(HttpUrlEncodedBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("HttpUrlEncodedBinding", "http://schemas.xmlsoap.org/wsdl/http/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000FB98 File Offset: 0x0000DD98
		private void Write91_HttpUrlReplacementBinding(string n, string ns, HttpUrlReplacementBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(HttpUrlReplacementBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("HttpUrlReplacementBinding", "http://schemas.xmlsoap.org/wsdl/http/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000FC24 File Offset: 0x0000DE24
		private void Write86_SoapOperationBinding(string n, string ns, SoapOperationBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(SoapOperationBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("SoapOperationBinding", "http://schemas.xmlsoap.org/wsdl/soap/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("soapAction", "", o.SoapAction);
			if (o.Style != SoapBindingStyle.Default)
			{
				base.WriteAttribute("style", "", this.Write79_SoapBindingStyle(o.Style));
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000FCEC File Offset: 0x0000DEEC
		private string Write79_SoapBindingStyle(SoapBindingStyle v)
		{
			string text;
			if (v != SoapBindingStyle.Document)
			{
				if (v != SoapBindingStyle.Rpc)
				{
					throw base.CreateInvalidEnumValueException(((long)v).ToString(CultureInfo.InvariantCulture), "System.Web.Services.Description.SoapBindingStyle");
				}
				text = "rpc";
			}
			else
			{
				text = "document";
			}
			return text;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000FD34 File Offset: 0x0000DF34
		private void Write85_HttpOperationBinding(string n, string ns, HttpOperationBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(HttpOperationBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("HttpOperationBinding", "http://schemas.xmlsoap.org/wsdl/http/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("location", "", o.Location);
			base.WriteEndElement(o);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000FDD8 File Offset: 0x0000DFD8
		private void Write88_Soap12OperationBinding(string n, string ns, Soap12OperationBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(Soap12OperationBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("Soap12OperationBinding", "http://schemas.xmlsoap.org/wsdl/soap12/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("soapAction", "", o.SoapAction);
			if (o.Style != SoapBindingStyle.Default)
			{
				base.WriteAttribute("style", "", this.Write82_SoapBindingStyle(o.Style));
			}
			if (o.SoapActionRequired)
			{
				base.WriteAttribute("soapActionRequired", "", XmlConvert.ToString(o.SoapActionRequired));
			}
			base.WriteEndElement(o);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
		private string Write82_SoapBindingStyle(SoapBindingStyle v)
		{
			string text;
			if (v != SoapBindingStyle.Document)
			{
				if (v != SoapBindingStyle.Rpc)
				{
					throw base.CreateInvalidEnumValueException(((long)v).ToString(CultureInfo.InvariantCulture), "System.Web.Services.Description.SoapBindingStyle");
				}
				text = "rpc";
			}
			else
			{
				text = "document";
			}
			return text;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000FF08 File Offset: 0x0000E108
		private void Write80_SoapBinding(string n, string ns, SoapBinding o, bool isNullable, bool needType)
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
				base.WriteXsiType("SoapBinding", "http://schemas.xmlsoap.org/wsdl/soap/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("transport", "", o.Transport);
			if (o.Style != SoapBindingStyle.Document)
			{
				base.WriteAttribute("style", "", this.Write79_SoapBindingStyle(o.Style));
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000FFD0 File Offset: 0x0000E1D0
		private void Write77_HttpBinding(string n, string ns, HttpBinding o, bool isNullable, bool needType)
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
				if (!(type == typeof(HttpBinding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("HttpBinding", "http://schemas.xmlsoap.org/wsdl/http/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("verb", "", o.Verb);
			base.WriteEndElement(o);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00010074 File Offset: 0x0000E274
		private void Write84_Soap12Binding(string n, string ns, Soap12Binding o, bool isNullable, bool needType)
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
				if (!(type == typeof(Soap12Binding)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, null);
			if (needType)
			{
				base.WriteXsiType("Soap12Binding", "http://schemas.xmlsoap.org/wsdl/soap12/");
			}
			if (o.Required)
			{
				base.WriteAttribute("required", "http://schemas.xmlsoap.org/wsdl/", XmlConvert.ToString(o.Required));
			}
			base.WriteAttribute("transport", "", o.Transport);
			if (o.Style != SoapBindingStyle.Document)
			{
				base.WriteAttribute("style", "", this.Write82_SoapBindingStyle(o.Style));
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001013C File Offset: 0x0000E33C
		private void Write75_PortType(string n, string ns, PortType o, bool isNullable, bool needType)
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
				if (!(type == typeof(PortType)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("PortType", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				OperationCollection operations = o.Operations;
				if (operations != null)
				{
					for (int k = 0; k < ((ICollection)operations).Count; k++)
					{
						this.Write74_Operation("operation", "http://schemas.xmlsoap.org/wsdl/", operations[k], false, false);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x000102C4 File Offset: 0x0000E4C4
		private void Write74_Operation(string n, string ns, Operation o, bool isNullable, bool needType)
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
				if (!(type == typeof(Operation)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("Operation", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.ParameterOrderString != null && o.ParameterOrderString.Length != 0)
			{
				base.WriteAttribute("parameterOrder", "", o.ParameterOrderString);
			}
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				OperationMessageCollection messages = o.Messages;
				if (messages != null)
				{
					for (int k = 0; k < ((ICollection)messages).Count; k++)
					{
						OperationMessage operationMessage = messages[k];
						if (operationMessage is OperationOutput)
						{
							this.Write72_OperationOutput("output", "http://schemas.xmlsoap.org/wsdl/", (OperationOutput)operationMessage, false, false);
						}
						else if (operationMessage is OperationInput)
						{
							this.Write71_OperationInput("input", "http://schemas.xmlsoap.org/wsdl/", (OperationInput)operationMessage, false, false);
						}
						else if (operationMessage != null)
						{
							throw base.CreateUnknownTypeException(operationMessage);
						}
					}
				}
				OperationFaultCollection faults = o.Faults;
				if (faults != null)
				{
					for (int l = 0; l < ((ICollection)faults).Count; l++)
					{
						this.Write73_OperationFault("fault", "http://schemas.xmlsoap.org/wsdl/", faults[l], false, false);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x000104F8 File Offset: 0x0000E6F8
		private void Write73_OperationFault(string n, string ns, OperationFault o, bool isNullable, bool needType)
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
				if (!(type == typeof(OperationFault)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("OperationFault", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("message", "", base.FromXmlQualifiedName(o.Message));
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00010660 File Offset: 0x0000E860
		private void Write71_OperationInput(string n, string ns, OperationInput o, bool isNullable, bool needType)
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
				if (!(type == typeof(OperationInput)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("OperationInput", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("message", "", base.FromXmlQualifiedName(o.Message));
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000107C8 File Offset: 0x0000E9C8
		private void Write72_OperationOutput(string n, string ns, OperationOutput o, bool isNullable, bool needType)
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
				if (!(type == typeof(OperationOutput)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("OperationOutput", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("message", "", base.FromXmlQualifiedName(o.Message));
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00010930 File Offset: 0x0000EB30
		private void Write69_Message(string n, string ns, Message o, bool isNullable, bool needType)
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
				if (!(type == typeof(Message)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("Message", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				MessagePartCollection parts = o.Parts;
				if (parts != null)
				{
					for (int k = 0; k < ((ICollection)parts).Count; k++)
					{
						this.Write68_MessagePart("part", "http://schemas.xmlsoap.org/wsdl/", parts[k], false, false);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00010AB8 File Offset: 0x0000ECB8
		private void Write68_MessagePart(string n, string ns, MessagePart o, bool isNullable, bool needType)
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
				if (!(type == typeof(MessagePart)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("MessagePart", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("element", "", base.FromXmlQualifiedName(o.Element));
			base.WriteAttribute("type", "", base.FromXmlQualifiedName(o.Type));
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00010C3C File Offset: 0x0000EE3C
		private void Write67_Types(string n, string ns, Types o, bool isNullable, bool needType)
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
				if (!(type == typeof(Types)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("Types", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				XmlSchemas schemas = o.Schemas;
				if (schemas != null)
				{
					for (int k = 0; k < ((ICollection)schemas).Count; k++)
					{
						this.Write66_XmlSchema("schema", "http://www.w3.org/2001/XMLSchema", schemas[k], false, false);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00010DAC File Offset: 0x0000EFAC
		private void Write66_XmlSchema(string n, string ns, XmlSchema o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchema)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchema", "http://www.w3.org/2001/XMLSchema");
			}
			if (o.AttributeFormDefault != XmlSchemaForm.None)
			{
				base.WriteAttribute("attributeFormDefault", "", this.Write6_XmlSchemaForm(o.AttributeFormDefault));
			}
			if (o.BlockDefault != XmlSchemaDerivationMethod.None)
			{
				base.WriteAttribute("blockDefault", "", this.Write7_XmlSchemaDerivationMethod(o.BlockDefault));
			}
			if (o.FinalDefault != XmlSchemaDerivationMethod.None)
			{
				base.WriteAttribute("finalDefault", "", this.Write7_XmlSchemaDerivationMethod(o.FinalDefault));
			}
			if (o.ElementFormDefault != XmlSchemaForm.None)
			{
				base.WriteAttribute("elementFormDefault", "", this.Write6_XmlSchemaForm(o.ElementFormDefault));
			}
			base.WriteAttribute("targetNamespace", "", o.TargetNamespace);
			base.WriteAttribute("version", "", o.Version);
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			XmlSchemaObjectCollection includes = o.Includes;
			if (includes != null)
			{
				for (int j = 0; j < ((ICollection)includes).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = includes[j];
					if (xmlSchemaObject is XmlSchemaRedefine)
					{
						this.Write64_XmlSchemaRedefine("redefine", "http://www.w3.org/2001/XMLSchema", (XmlSchemaRedefine)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaImport)
					{
						this.Write13_XmlSchemaImport("import", "http://www.w3.org/2001/XMLSchema", (XmlSchemaImport)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaInclude)
					{
						this.Write12_XmlSchemaInclude("include", "http://www.w3.org/2001/XMLSchema", (XmlSchemaInclude)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			XmlSchemaObjectCollection items = o.Items;
			if (items != null)
			{
				for (int k = 0; k < ((ICollection)items).Count; k++)
				{
					XmlSchemaObject xmlSchemaObject2 = items[k];
					if (xmlSchemaObject2 is XmlSchemaElement)
					{
						this.Write52_XmlSchemaElement("element", "http://www.w3.org/2001/XMLSchema", (XmlSchemaElement)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 is XmlSchemaComplexType)
					{
						this.Write62_XmlSchemaComplexType("complexType", "http://www.w3.org/2001/XMLSchema", (XmlSchemaComplexType)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 is XmlSchemaSimpleType)
					{
						this.Write34_XmlSchemaSimpleType("simpleType", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleType)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 is XmlSchemaAttribute)
					{
						this.Write36_XmlSchemaAttribute("attribute", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttribute)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 is XmlSchemaAttributeGroup)
					{
						this.Write40_XmlSchemaAttributeGroup("attributeGroup", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttributeGroup)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 is XmlSchemaNotation)
					{
						this.Write65_XmlSchemaNotation("notation", "http://www.w3.org/2001/XMLSchema", (XmlSchemaNotation)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 is XmlSchemaGroup)
					{
						this.Write63_XmlSchemaGroup("group", "http://www.w3.org/2001/XMLSchema", (XmlSchemaGroup)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 is XmlSchemaAnnotation)
					{
						this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAnnotation)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject2);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00011140 File Offset: 0x0000F340
		private void Write11_XmlSchemaAnnotation(string n, string ns, XmlSchemaAnnotation o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaAnnotation)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaAnnotation", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			XmlSchemaObjectCollection items = o.Items;
			if (items != null)
			{
				for (int j = 0; j < ((ICollection)items).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = items[j];
					if (xmlSchemaObject is XmlSchemaAppInfo)
					{
						this.Write10_XmlSchemaAppInfo("appinfo", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAppInfo)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaDocumentation)
					{
						this.Write9_XmlSchemaDocumentation("documentation", "http://www.w3.org/2001/XMLSchema", (XmlSchemaDocumentation)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00011270 File Offset: 0x0000F470
		private void Write9_XmlSchemaDocumentation(string n, string ns, XmlSchemaDocumentation o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaDocumentation)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaDocumentation", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("source", "", o.Source);
			base.WriteAttribute("lang", "http://www.w3.org/XML/1998/namespace", o.Language);
			XmlNode[] markup = o.Markup;
			if (markup != null)
			{
				foreach (XmlNode xmlNode in markup)
				{
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = (XmlElement)xmlNode;
						if (xmlElement == null && xmlElement != null)
						{
							throw base.CreateInvalidAnyTypeException(xmlElement);
						}
						base.WriteElementLiteral(xmlElement, "", null, false, true);
					}
					else if (xmlNode != null)
					{
						xmlNode.WriteTo(base.Writer);
					}
					else if (xmlNode != null)
					{
						throw base.CreateUnknownTypeException(xmlNode);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0001137C File Offset: 0x0000F57C
		private void Write10_XmlSchemaAppInfo(string n, string ns, XmlSchemaAppInfo o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaAppInfo)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaAppInfo", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("source", "", o.Source);
			XmlNode[] markup = o.Markup;
			if (markup != null)
			{
				foreach (XmlNode xmlNode in markup)
				{
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = (XmlElement)xmlNode;
						if (xmlElement == null && xmlElement != null)
						{
							throw base.CreateInvalidAnyTypeException(xmlElement);
						}
						base.WriteElementLiteral(xmlElement, "", null, false, true);
					}
					else if (xmlNode != null)
					{
						xmlNode.WriteTo(base.Writer);
					}
					else if (xmlNode != null)
					{
						throw base.CreateUnknownTypeException(xmlNode);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00011474 File Offset: 0x0000F674
		private void Write63_XmlSchemaGroup(string n, string ns, XmlSchemaGroup o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaGroup)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaGroup", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			if (o.Particle is XmlSchemaAll)
			{
				this.Write55_XmlSchemaAll("all", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAll)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaChoice)
			{
				this.Write54_XmlSchemaChoice("choice", "http://www.w3.org/2001/XMLSchema", (XmlSchemaChoice)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaSequence)
			{
				this.Write53_XmlSchemaSequence("sequence", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSequence)o.Particle, false, false);
			}
			else if (o.Particle != null)
			{
				throw base.CreateUnknownTypeException(o.Particle);
			}
			base.WriteEndElement(o);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000115EC File Offset: 0x0000F7EC
		private void Write53_XmlSchemaSequence(string n, string ns, XmlSchemaSequence o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaSequence)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaSequence", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("minOccurs", "", o.MinOccursString);
			base.WriteAttribute("maxOccurs", "", o.MaxOccursString);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			XmlSchemaObjectCollection items = o.Items;
			if (items != null)
			{
				for (int j = 0; j < ((ICollection)items).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = items[j];
					if (xmlSchemaObject is XmlSchemaChoice)
					{
						this.Write54_XmlSchemaChoice("choice", "http://www.w3.org/2001/XMLSchema", (XmlSchemaChoice)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaSequence)
					{
						this.Write53_XmlSchemaSequence("sequence", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSequence)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaGroupRef)
					{
						this.Write44_XmlSchemaGroupRef("group", "http://www.w3.org/2001/XMLSchema", (XmlSchemaGroupRef)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaElement)
					{
						this.Write52_XmlSchemaElement("element", "http://www.w3.org/2001/XMLSchema", (XmlSchemaElement)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAny)
					{
						this.Write46_XmlSchemaAny("any", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAny)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000117D8 File Offset: 0x0000F9D8
		private void Write46_XmlSchemaAny(string n, string ns, XmlSchemaAny o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaAny)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaAny", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("minOccurs", "", o.MinOccursString);
			base.WriteAttribute("maxOccurs", "", o.MaxOccursString);
			base.WriteAttribute("namespace", "", o.Namespace);
			if (o.ProcessContents != XmlSchemaContentProcessing.None)
			{
				base.WriteAttribute("processContents", "", this.Write38_XmlSchemaContentProcessing(o.ProcessContents));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00011904 File Offset: 0x0000FB04
		private string Write38_XmlSchemaContentProcessing(XmlSchemaContentProcessing v)
		{
			string text;
			switch (v)
			{
			case XmlSchemaContentProcessing.Skip:
				text = "skip";
				break;
			case XmlSchemaContentProcessing.Lax:
				text = "lax";
				break;
			case XmlSchemaContentProcessing.Strict:
				text = "strict";
				break;
			default:
				throw base.CreateInvalidEnumValueException(((long)v).ToString(CultureInfo.InvariantCulture), "System.Xml.Schema.XmlSchemaContentProcessing");
			}
			return text;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00011960 File Offset: 0x0000FB60
		private void Write52_XmlSchemaElement(string n, string ns, XmlSchemaElement o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaElement)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaElement", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("minOccurs", "", o.MinOccursString);
			base.WriteAttribute("maxOccurs", "", o.MaxOccursString);
			if (o.IsAbstract)
			{
				base.WriteAttribute("abstract", "", XmlConvert.ToString(o.IsAbstract));
			}
			if (o.Block != XmlSchemaDerivationMethod.None)
			{
				base.WriteAttribute("block", "", this.Write7_XmlSchemaDerivationMethod(o.Block));
			}
			base.WriteAttribute("default", "", o.DefaultValue);
			if (o.Final != XmlSchemaDerivationMethod.None)
			{
				base.WriteAttribute("final", "", this.Write7_XmlSchemaDerivationMethod(o.Final));
			}
			base.WriteAttribute("fixed", "", o.FixedValue);
			if (o.Form != XmlSchemaForm.None)
			{
				base.WriteAttribute("form", "", this.Write6_XmlSchemaForm(o.Form));
			}
			if (o.Name != null && o.Name.Length != 0)
			{
				base.WriteAttribute("name", "", o.Name);
			}
			if (o.IsNillable)
			{
				base.WriteAttribute("nillable", "", XmlConvert.ToString(o.IsNillable));
			}
			base.WriteAttribute("ref", "", base.FromXmlQualifiedName(o.RefName));
			base.WriteAttribute("substitutionGroup", "", base.FromXmlQualifiedName(o.SubstitutionGroup));
			base.WriteAttribute("type", "", base.FromXmlQualifiedName(o.SchemaTypeName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			if (o.SchemaType is XmlSchemaComplexType)
			{
				this.Write62_XmlSchemaComplexType("complexType", "http://www.w3.org/2001/XMLSchema", (XmlSchemaComplexType)o.SchemaType, false, false);
			}
			else if (o.SchemaType is XmlSchemaSimpleType)
			{
				this.Write34_XmlSchemaSimpleType("simpleType", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleType)o.SchemaType, false, false);
			}
			else if (o.SchemaType != null)
			{
				throw base.CreateUnknownTypeException(o.SchemaType);
			}
			XmlSchemaObjectCollection constraints = o.Constraints;
			if (constraints != null)
			{
				for (int j = 0; j < ((ICollection)constraints).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = constraints[j];
					if (xmlSchemaObject is XmlSchemaKeyref)
					{
						this.Write51_XmlSchemaKeyref("keyref", "http://www.w3.org/2001/XMLSchema", (XmlSchemaKeyref)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaUnique)
					{
						this.Write50_XmlSchemaUnique("unique", "http://www.w3.org/2001/XMLSchema", (XmlSchemaUnique)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaKey)
					{
						this.Write49_XmlSchemaKey("key", "http://www.w3.org/2001/XMLSchema", (XmlSchemaKey)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00011CD8 File Offset: 0x0000FED8
		private void Write49_XmlSchemaKey(string n, string ns, XmlSchemaKey o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaKey)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaKey", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			this.Write47_XmlSchemaXPath("selector", "http://www.w3.org/2001/XMLSchema", o.Selector, false, false);
			XmlSchemaObjectCollection fields = o.Fields;
			if (fields != null)
			{
				for (int j = 0; j < ((ICollection)fields).Count; j++)
				{
					this.Write47_XmlSchemaXPath("field", "http://www.w3.org/2001/XMLSchema", (XmlSchemaXPath)fields[j], false, false);
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00011E10 File Offset: 0x00010010
		private void Write47_XmlSchemaXPath(string n, string ns, XmlSchemaXPath o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaXPath)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaXPath", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			if (o.XPath != null && o.XPath.Length != 0)
			{
				base.WriteAttribute("xpath", "", o.XPath);
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00011F04 File Offset: 0x00010104
		private void Write50_XmlSchemaUnique(string n, string ns, XmlSchemaUnique o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaUnique)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaUnique", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			this.Write47_XmlSchemaXPath("selector", "http://www.w3.org/2001/XMLSchema", o.Selector, false, false);
			XmlSchemaObjectCollection fields = o.Fields;
			if (fields != null)
			{
				for (int j = 0; j < ((ICollection)fields).Count; j++)
				{
					this.Write47_XmlSchemaXPath("field", "http://www.w3.org/2001/XMLSchema", (XmlSchemaXPath)fields[j], false, false);
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001203C File Offset: 0x0001023C
		private void Write51_XmlSchemaKeyref(string n, string ns, XmlSchemaKeyref o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaKeyref)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaKeyref", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("refer", "", base.FromXmlQualifiedName(o.Refer));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			this.Write47_XmlSchemaXPath("selector", "http://www.w3.org/2001/XMLSchema", o.Selector, false, false);
			XmlSchemaObjectCollection fields = o.Fields;
			if (fields != null)
			{
				for (int j = 0; j < ((ICollection)fields).Count; j++)
				{
					this.Write47_XmlSchemaXPath("field", "http://www.w3.org/2001/XMLSchema", (XmlSchemaXPath)fields[j], false, false);
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00012190 File Offset: 0x00010390
		private void Write34_XmlSchemaSimpleType(string n, string ns, XmlSchemaSimpleType o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaSimpleType)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaSimpleType", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.Final != XmlSchemaDerivationMethod.None)
			{
				base.WriteAttribute("final", "", this.Write7_XmlSchemaDerivationMethod(o.Final));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			if (o.Content is XmlSchemaSimpleTypeUnion)
			{
				this.Write33_XmlSchemaSimpleTypeUnion("union", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleTypeUnion)o.Content, false, false);
			}
			else if (o.Content is XmlSchemaSimpleTypeRestriction)
			{
				this.Write32_XmlSchemaSimpleTypeRestriction("restriction", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleTypeRestriction)o.Content, false, false);
			}
			else if (o.Content is XmlSchemaSimpleTypeList)
			{
				this.Write17_XmlSchemaSimpleTypeList("list", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleTypeList)o.Content, false, false);
			}
			else if (o.Content != null)
			{
				throw base.CreateUnknownTypeException(o.Content);
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00012330 File Offset: 0x00010530
		private void Write17_XmlSchemaSimpleTypeList(string n, string ns, XmlSchemaSimpleTypeList o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaSimpleTypeList)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaSimpleTypeList", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("itemType", "", base.FromXmlQualifiedName(o.ItemTypeName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			this.Write34_XmlSchemaSimpleType("simpleType", "http://www.w3.org/2001/XMLSchema", o.ItemType, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0001242C File Offset: 0x0001062C
		private void Write32_XmlSchemaSimpleTypeRestriction(string n, string ns, XmlSchemaSimpleTypeRestriction o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaSimpleTypeRestriction)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaSimpleTypeRestriction", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("base", "", base.FromXmlQualifiedName(o.BaseTypeName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			this.Write34_XmlSchemaSimpleType("simpleType", "http://www.w3.org/2001/XMLSchema", o.BaseType, false, false);
			XmlSchemaObjectCollection facets = o.Facets;
			if (facets != null)
			{
				for (int j = 0; j < ((ICollection)facets).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = facets[j];
					if (xmlSchemaObject is XmlSchemaLengthFacet)
					{
						this.Write23_XmlSchemaLengthFacet("length", "http://www.w3.org/2001/XMLSchema", (XmlSchemaLengthFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaTotalDigitsFacet)
					{
						this.Write24_XmlSchemaTotalDigitsFacet("totalDigits", "http://www.w3.org/2001/XMLSchema", (XmlSchemaTotalDigitsFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMaxLengthFacet)
					{
						this.Write22_XmlSchemaMaxLengthFacet("maxLength", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMaxLengthFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaFractionDigitsFacet)
					{
						this.Write20_XmlSchemaFractionDigitsFacet("fractionDigits", "http://www.w3.org/2001/XMLSchema", (XmlSchemaFractionDigitsFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMinLengthFacet)
					{
						this.Write31_XmlSchemaMinLengthFacet("minLength", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMinLengthFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMaxExclusiveFacet)
					{
						this.Write28_XmlSchemaMaxExclusiveFacet("maxExclusive", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMaxExclusiveFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaWhiteSpaceFacet)
					{
						this.Write29_XmlSchemaWhiteSpaceFacet("whiteSpace", "http://www.w3.org/2001/XMLSchema", (XmlSchemaWhiteSpaceFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMinExclusiveFacet)
					{
						this.Write30_XmlSchemaMinExclusiveFacet("minExclusive", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMinExclusiveFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaPatternFacet)
					{
						this.Write25_XmlSchemaPatternFacet("pattern", "http://www.w3.org/2001/XMLSchema", (XmlSchemaPatternFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMinInclusiveFacet)
					{
						this.Write21_XmlSchemaMinInclusiveFacet("minInclusive", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMinInclusiveFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMaxInclusiveFacet)
					{
						this.Write27_XmlSchemaMaxInclusiveFacet("maxInclusive", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMaxInclusiveFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaEnumerationFacet)
					{
						this.Write26_XmlSchemaEnumerationFacet("enumeration", "http://www.w3.org/2001/XMLSchema", (XmlSchemaEnumerationFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00012734 File Offset: 0x00010934
		private void Write26_XmlSchemaEnumerationFacet(string n, string ns, XmlSchemaEnumerationFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaEnumerationFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaEnumerationFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00012834 File Offset: 0x00010A34
		private void Write27_XmlSchemaMaxInclusiveFacet(string n, string ns, XmlSchemaMaxInclusiveFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaMaxInclusiveFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaMaxInclusiveFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00012934 File Offset: 0x00010B34
		private void Write21_XmlSchemaMinInclusiveFacet(string n, string ns, XmlSchemaMinInclusiveFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaMinInclusiveFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaMinInclusiveFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00012A34 File Offset: 0x00010C34
		private void Write25_XmlSchemaPatternFacet(string n, string ns, XmlSchemaPatternFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaPatternFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaPatternFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00012B34 File Offset: 0x00010D34
		private void Write30_XmlSchemaMinExclusiveFacet(string n, string ns, XmlSchemaMinExclusiveFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaMinExclusiveFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaMinExclusiveFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00012C34 File Offset: 0x00010E34
		private void Write29_XmlSchemaWhiteSpaceFacet(string n, string ns, XmlSchemaWhiteSpaceFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaWhiteSpaceFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaWhiteSpaceFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00012D34 File Offset: 0x00010F34
		private void Write28_XmlSchemaMaxExclusiveFacet(string n, string ns, XmlSchemaMaxExclusiveFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaMaxExclusiveFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaMaxExclusiveFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00012E34 File Offset: 0x00011034
		private void Write31_XmlSchemaMinLengthFacet(string n, string ns, XmlSchemaMinLengthFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaMinLengthFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaMinLengthFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00012F34 File Offset: 0x00011134
		private void Write20_XmlSchemaFractionDigitsFacet(string n, string ns, XmlSchemaFractionDigitsFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaFractionDigitsFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaFractionDigitsFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00013034 File Offset: 0x00011234
		private void Write22_XmlSchemaMaxLengthFacet(string n, string ns, XmlSchemaMaxLengthFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaMaxLengthFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaMaxLengthFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00013134 File Offset: 0x00011334
		private void Write24_XmlSchemaTotalDigitsFacet(string n, string ns, XmlSchemaTotalDigitsFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaTotalDigitsFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaTotalDigitsFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00013234 File Offset: 0x00011434
		private void Write23_XmlSchemaLengthFacet(string n, string ns, XmlSchemaLengthFacet o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaLengthFacet)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaLengthFacet", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("value", "", o.Value);
			if (o.IsFixed)
			{
				base.WriteAttribute("fixed", "", XmlConvert.ToString(o.IsFixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00013334 File Offset: 0x00011534
		private void Write33_XmlSchemaSimpleTypeUnion(string n, string ns, XmlSchemaSimpleTypeUnion o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaSimpleTypeUnion)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaSimpleTypeUnion", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			XmlQualifiedName[] memberTypes = o.MemberTypes;
			if (memberTypes != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int j = 0; j < memberTypes.Length; j++)
				{
					XmlQualifiedName xmlQualifiedName = memberTypes[j];
					if (j != 0)
					{
						stringBuilder.Append(" ");
					}
					stringBuilder.Append(base.FromXmlQualifiedName(xmlQualifiedName));
				}
				if (stringBuilder.Length != 0)
				{
					base.WriteAttribute("memberTypes", "", stringBuilder.ToString());
				}
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			XmlSchemaObjectCollection baseTypes = o.BaseTypes;
			if (baseTypes != null)
			{
				for (int k = 0; k < ((ICollection)baseTypes).Count; k++)
				{
					this.Write34_XmlSchemaSimpleType("simpleType", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleType)baseTypes[k], false, false);
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000134AC File Offset: 0x000116AC
		private string Write7_XmlSchemaDerivationMethod(XmlSchemaDerivationMethod v)
		{
			switch (v)
			{
			case XmlSchemaDerivationMethod.Empty:
				return "";
			case XmlSchemaDerivationMethod.Substitution:
				return "substitution";
			case XmlSchemaDerivationMethod.Extension:
				return "extension";
			case XmlSchemaDerivationMethod.Substitution | XmlSchemaDerivationMethod.Extension:
			case XmlSchemaDerivationMethod.Substitution | XmlSchemaDerivationMethod.Restriction:
			case XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction:
			case XmlSchemaDerivationMethod.Substitution | XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction:
				break;
			case XmlSchemaDerivationMethod.Restriction:
				return "restriction";
			case XmlSchemaDerivationMethod.List:
				return "list";
			default:
				if (v == XmlSchemaDerivationMethod.Union)
				{
					return "union";
				}
				if (v == XmlSchemaDerivationMethod.All)
				{
					return "#all";
				}
				break;
			}
			return XmlSerializationWriter.FromEnum((long)v, new string[] { "", "substitution", "extension", "restriction", "list", "union", "#all" }, new long[] { 0L, 1L, 2L, 4L, 8L, 16L, 255L }, "System.Xml.Schema.XmlSchemaDerivationMethod");
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00013590 File Offset: 0x00011790
		private void Write62_XmlSchemaComplexType(string n, string ns, XmlSchemaComplexType o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaComplexType)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaComplexType", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			if (o.Final != XmlSchemaDerivationMethod.None)
			{
				base.WriteAttribute("final", "", this.Write7_XmlSchemaDerivationMethod(o.Final));
			}
			if (o.IsAbstract)
			{
				base.WriteAttribute("abstract", "", XmlConvert.ToString(o.IsAbstract));
			}
			if (o.Block != XmlSchemaDerivationMethod.None)
			{
				base.WriteAttribute("block", "", this.Write7_XmlSchemaDerivationMethod(o.Block));
			}
			if (o.IsMixed)
			{
				base.WriteAttribute("mixed", "", XmlConvert.ToString(o.IsMixed));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			if (o.ContentModel is XmlSchemaSimpleContent)
			{
				this.Write61_XmlSchemaSimpleContent("simpleContent", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleContent)o.ContentModel, false, false);
			}
			else if (o.ContentModel is XmlSchemaComplexContent)
			{
				this.Write58_XmlSchemaComplexContent("complexContent", "http://www.w3.org/2001/XMLSchema", (XmlSchemaComplexContent)o.ContentModel, false, false);
			}
			else if (o.ContentModel != null)
			{
				throw base.CreateUnknownTypeException(o.ContentModel);
			}
			if (o.Particle is XmlSchemaChoice)
			{
				this.Write54_XmlSchemaChoice("choice", "http://www.w3.org/2001/XMLSchema", (XmlSchemaChoice)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaAll)
			{
				this.Write55_XmlSchemaAll("all", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAll)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaSequence)
			{
				this.Write53_XmlSchemaSequence("sequence", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSequence)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaGroupRef)
			{
				this.Write44_XmlSchemaGroupRef("group", "http://www.w3.org/2001/XMLSchema", (XmlSchemaGroupRef)o.Particle, false, false);
			}
			else if (o.Particle != null)
			{
				throw base.CreateUnknownTypeException(o.Particle);
			}
			XmlSchemaObjectCollection attributes = o.Attributes;
			if (attributes != null)
			{
				for (int j = 0; j < ((ICollection)attributes).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = attributes[j];
					if (xmlSchemaObject is XmlSchemaAttributeGroupRef)
					{
						this.Write37_XmlSchemaAttributeGroupRef("attributeGroup", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttributeGroupRef)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAttribute)
					{
						this.Write36_XmlSchemaAttribute("attribute", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttribute)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			this.Write39_XmlSchemaAnyAttribute("anyAttribute", "http://www.w3.org/2001/XMLSchema", o.AnyAttribute, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000138D4 File Offset: 0x00011AD4
		private void Write39_XmlSchemaAnyAttribute(string n, string ns, XmlSchemaAnyAttribute o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaAnyAttribute)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaAnyAttribute", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("namespace", "", o.Namespace);
			if (o.ProcessContents != XmlSchemaContentProcessing.None)
			{
				base.WriteAttribute("processContents", "", this.Write38_XmlSchemaContentProcessing(o.ProcessContents));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000139D4 File Offset: 0x00011BD4
		private void Write36_XmlSchemaAttribute(string n, string ns, XmlSchemaAttribute o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaAttribute)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaAttribute", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("default", "", o.DefaultValue);
			base.WriteAttribute("fixed", "", o.FixedValue);
			if (o.Form != XmlSchemaForm.None)
			{
				base.WriteAttribute("form", "", this.Write6_XmlSchemaForm(o.Form));
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("ref", "", base.FromXmlQualifiedName(o.RefName));
			base.WriteAttribute("type", "", base.FromXmlQualifiedName(o.SchemaTypeName));
			if (o.Use != XmlSchemaUse.None)
			{
				base.WriteAttribute("use", "", this.Write35_XmlSchemaUse(o.Use));
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			this.Write34_XmlSchemaSimpleType("simpleType", "http://www.w3.org/2001/XMLSchema", o.SchemaType, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00013B74 File Offset: 0x00011D74
		private string Write35_XmlSchemaUse(XmlSchemaUse v)
		{
			string text;
			switch (v)
			{
			case XmlSchemaUse.Optional:
				text = "optional";
				break;
			case XmlSchemaUse.Prohibited:
				text = "prohibited";
				break;
			case XmlSchemaUse.Required:
				text = "required";
				break;
			default:
				throw base.CreateInvalidEnumValueException(((long)v).ToString(CultureInfo.InvariantCulture), "System.Xml.Schema.XmlSchemaUse");
			}
			return text;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00013BD0 File Offset: 0x00011DD0
		private string Write6_XmlSchemaForm(XmlSchemaForm v)
		{
			string text;
			if (v != XmlSchemaForm.Qualified)
			{
				if (v != XmlSchemaForm.Unqualified)
				{
					throw base.CreateInvalidEnumValueException(((long)v).ToString(CultureInfo.InvariantCulture), "System.Xml.Schema.XmlSchemaForm");
				}
				text = "unqualified";
			}
			else
			{
				text = "qualified";
			}
			return text;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00013C18 File Offset: 0x00011E18
		private void Write37_XmlSchemaAttributeGroupRef(string n, string ns, XmlSchemaAttributeGroupRef o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaAttributeGroupRef)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaAttributeGroupRef", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("ref", "", base.FromXmlQualifiedName(o.RefName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00013CFC File Offset: 0x00011EFC
		private void Write44_XmlSchemaGroupRef(string n, string ns, XmlSchemaGroupRef o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaGroupRef)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaGroupRef", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("minOccurs", "", o.MinOccursString);
			base.WriteAttribute("maxOccurs", "", o.MaxOccursString);
			base.WriteAttribute("ref", "", base.FromXmlQualifiedName(o.RefName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00013E0C File Offset: 0x0001200C
		private void Write55_XmlSchemaAll(string n, string ns, XmlSchemaAll o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaAll)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaAll", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("minOccurs", "", o.MinOccursString);
			base.WriteAttribute("maxOccurs", "", o.MaxOccursString);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			XmlSchemaObjectCollection items = o.Items;
			if (items != null)
			{
				for (int j = 0; j < ((ICollection)items).Count; j++)
				{
					this.Write52_XmlSchemaElement("element", "http://www.w3.org/2001/XMLSchema", (XmlSchemaElement)items[j], false, false);
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00013F40 File Offset: 0x00012140
		private void Write54_XmlSchemaChoice(string n, string ns, XmlSchemaChoice o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaChoice)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaChoice", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("minOccurs", "", o.MinOccursString);
			base.WriteAttribute("maxOccurs", "", o.MaxOccursString);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			XmlSchemaObjectCollection items = o.Items;
			if (items != null)
			{
				for (int j = 0; j < ((ICollection)items).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = items[j];
					if (xmlSchemaObject is XmlSchemaSequence)
					{
						this.Write53_XmlSchemaSequence("sequence", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSequence)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaChoice)
					{
						this.Write54_XmlSchemaChoice("choice", "http://www.w3.org/2001/XMLSchema", (XmlSchemaChoice)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaGroupRef)
					{
						this.Write44_XmlSchemaGroupRef("group", "http://www.w3.org/2001/XMLSchema", (XmlSchemaGroupRef)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaElement)
					{
						this.Write52_XmlSchemaElement("element", "http://www.w3.org/2001/XMLSchema", (XmlSchemaElement)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAny)
					{
						this.Write46_XmlSchemaAny("any", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAny)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001412C File Offset: 0x0001232C
		private void Write58_XmlSchemaComplexContent(string n, string ns, XmlSchemaComplexContent o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaComplexContent)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaComplexContent", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("mixed", "", XmlConvert.ToString(o.IsMixed));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			if (o.Content is XmlSchemaComplexContentRestriction)
			{
				this.Write57_Item("restriction", "http://www.w3.org/2001/XMLSchema", (XmlSchemaComplexContentRestriction)o.Content, false, false);
			}
			else if (o.Content is XmlSchemaComplexContentExtension)
			{
				this.Write56_Item("extension", "http://www.w3.org/2001/XMLSchema", (XmlSchemaComplexContentExtension)o.Content, false, false);
			}
			else if (o.Content != null)
			{
				throw base.CreateUnknownTypeException(o.Content);
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001427C File Offset: 0x0001247C
		private void Write56_Item(string n, string ns, XmlSchemaComplexContentExtension o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaComplexContentExtension)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaComplexContentExtension", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("base", "", base.FromXmlQualifiedName(o.BaseTypeName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			if (o.Particle is XmlSchemaAll)
			{
				this.Write55_XmlSchemaAll("all", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAll)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaSequence)
			{
				this.Write53_XmlSchemaSequence("sequence", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSequence)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaChoice)
			{
				this.Write54_XmlSchemaChoice("choice", "http://www.w3.org/2001/XMLSchema", (XmlSchemaChoice)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaGroupRef)
			{
				this.Write44_XmlSchemaGroupRef("group", "http://www.w3.org/2001/XMLSchema", (XmlSchemaGroupRef)o.Particle, false, false);
			}
			else if (o.Particle != null)
			{
				throw base.CreateUnknownTypeException(o.Particle);
			}
			XmlSchemaObjectCollection attributes = o.Attributes;
			if (attributes != null)
			{
				for (int j = 0; j < ((ICollection)attributes).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = attributes[j];
					if (xmlSchemaObject is XmlSchemaAttribute)
					{
						this.Write36_XmlSchemaAttribute("attribute", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttribute)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAttributeGroupRef)
					{
						this.Write37_XmlSchemaAttributeGroupRef("attributeGroup", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttributeGroupRef)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			this.Write39_XmlSchemaAnyAttribute("anyAttribute", "http://www.w3.org/2001/XMLSchema", o.AnyAttribute, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x000144C0 File Offset: 0x000126C0
		private void Write57_Item(string n, string ns, XmlSchemaComplexContentRestriction o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaComplexContentRestriction)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaComplexContentRestriction", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("base", "", base.FromXmlQualifiedName(o.BaseTypeName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			if (o.Particle is XmlSchemaAll)
			{
				this.Write55_XmlSchemaAll("all", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAll)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaSequence)
			{
				this.Write53_XmlSchemaSequence("sequence", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSequence)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaChoice)
			{
				this.Write54_XmlSchemaChoice("choice", "http://www.w3.org/2001/XMLSchema", (XmlSchemaChoice)o.Particle, false, false);
			}
			else if (o.Particle is XmlSchemaGroupRef)
			{
				this.Write44_XmlSchemaGroupRef("group", "http://www.w3.org/2001/XMLSchema", (XmlSchemaGroupRef)o.Particle, false, false);
			}
			else if (o.Particle != null)
			{
				throw base.CreateUnknownTypeException(o.Particle);
			}
			XmlSchemaObjectCollection attributes = o.Attributes;
			if (attributes != null)
			{
				for (int j = 0; j < ((ICollection)attributes).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = attributes[j];
					if (xmlSchemaObject is XmlSchemaAttribute)
					{
						this.Write36_XmlSchemaAttribute("attribute", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttribute)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAttributeGroupRef)
					{
						this.Write37_XmlSchemaAttributeGroupRef("attributeGroup", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttributeGroupRef)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			this.Write39_XmlSchemaAnyAttribute("anyAttribute", "http://www.w3.org/2001/XMLSchema", o.AnyAttribute, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00014704 File Offset: 0x00012904
		private void Write61_XmlSchemaSimpleContent(string n, string ns, XmlSchemaSimpleContent o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaSimpleContent)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaSimpleContent", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			if (o.Content is XmlSchemaSimpleContentExtension)
			{
				this.Write60_Item("extension", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleContentExtension)o.Content, false, false);
			}
			else if (o.Content is XmlSchemaSimpleContentRestriction)
			{
				this.Write59_Item("restriction", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleContentRestriction)o.Content, false, false);
			}
			else if (o.Content != null)
			{
				throw base.CreateUnknownTypeException(o.Content);
			}
			base.WriteEndElement(o);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00014838 File Offset: 0x00012A38
		private void Write59_Item(string n, string ns, XmlSchemaSimpleContentRestriction o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaSimpleContentRestriction)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaSimpleContentRestriction", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("base", "", base.FromXmlQualifiedName(o.BaseTypeName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			this.Write34_XmlSchemaSimpleType("simpleType", "http://www.w3.org/2001/XMLSchema", o.BaseType, false, false);
			XmlSchemaObjectCollection facets = o.Facets;
			if (facets != null)
			{
				for (int j = 0; j < ((ICollection)facets).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = facets[j];
					if (xmlSchemaObject is XmlSchemaMinLengthFacet)
					{
						this.Write31_XmlSchemaMinLengthFacet("minLength", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMinLengthFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMaxLengthFacet)
					{
						this.Write22_XmlSchemaMaxLengthFacet("maxLength", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMaxLengthFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaLengthFacet)
					{
						this.Write23_XmlSchemaLengthFacet("length", "http://www.w3.org/2001/XMLSchema", (XmlSchemaLengthFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaFractionDigitsFacet)
					{
						this.Write20_XmlSchemaFractionDigitsFacet("fractionDigits", "http://www.w3.org/2001/XMLSchema", (XmlSchemaFractionDigitsFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaTotalDigitsFacet)
					{
						this.Write24_XmlSchemaTotalDigitsFacet("totalDigits", "http://www.w3.org/2001/XMLSchema", (XmlSchemaTotalDigitsFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMinExclusiveFacet)
					{
						this.Write30_XmlSchemaMinExclusiveFacet("minExclusive", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMinExclusiveFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMaxInclusiveFacet)
					{
						this.Write27_XmlSchemaMaxInclusiveFacet("maxInclusive", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMaxInclusiveFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMaxExclusiveFacet)
					{
						this.Write28_XmlSchemaMaxExclusiveFacet("maxExclusive", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMaxExclusiveFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaMinInclusiveFacet)
					{
						this.Write21_XmlSchemaMinInclusiveFacet("minInclusive", "http://www.w3.org/2001/XMLSchema", (XmlSchemaMinInclusiveFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaWhiteSpaceFacet)
					{
						this.Write29_XmlSchemaWhiteSpaceFacet("whiteSpace", "http://www.w3.org/2001/XMLSchema", (XmlSchemaWhiteSpaceFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaEnumerationFacet)
					{
						this.Write26_XmlSchemaEnumerationFacet("enumeration", "http://www.w3.org/2001/XMLSchema", (XmlSchemaEnumerationFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaPatternFacet)
					{
						this.Write25_XmlSchemaPatternFacet("pattern", "http://www.w3.org/2001/XMLSchema", (XmlSchemaPatternFacet)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			XmlSchemaObjectCollection attributes = o.Attributes;
			if (attributes != null)
			{
				for (int k = 0; k < ((ICollection)attributes).Count; k++)
				{
					XmlSchemaObject xmlSchemaObject2 = attributes[k];
					if (xmlSchemaObject2 is XmlSchemaAttribute)
					{
						this.Write36_XmlSchemaAttribute("attribute", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttribute)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 is XmlSchemaAttributeGroupRef)
					{
						this.Write37_XmlSchemaAttributeGroupRef("attributeGroup", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttributeGroupRef)xmlSchemaObject2, false, false);
					}
					else if (xmlSchemaObject2 != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject2);
					}
				}
			}
			this.Write39_XmlSchemaAnyAttribute("anyAttribute", "http://www.w3.org/2001/XMLSchema", o.AnyAttribute, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00014BD8 File Offset: 0x00012DD8
		private void Write60_Item(string n, string ns, XmlSchemaSimpleContentExtension o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaSimpleContentExtension)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaSimpleContentExtension", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("base", "", base.FromXmlQualifiedName(o.BaseTypeName));
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			XmlSchemaObjectCollection attributes = o.Attributes;
			if (attributes != null)
			{
				for (int j = 0; j < ((ICollection)attributes).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = attributes[j];
					if (xmlSchemaObject is XmlSchemaAttribute)
					{
						this.Write36_XmlSchemaAttribute("attribute", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttribute)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAttributeGroupRef)
					{
						this.Write37_XmlSchemaAttributeGroupRef("attributeGroup", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttributeGroupRef)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			this.Write39_XmlSchemaAnyAttribute("anyAttribute", "http://www.w3.org/2001/XMLSchema", o.AnyAttribute, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00014D54 File Offset: 0x00012F54
		private void Write65_XmlSchemaNotation(string n, string ns, XmlSchemaNotation o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaNotation)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaNotation", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			base.WriteAttribute("public", "", o.Public);
			base.WriteAttribute("system", "", o.System);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00014E5C File Offset: 0x0001305C
		private void Write40_XmlSchemaAttributeGroup(string n, string ns, XmlSchemaAttributeGroup o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaAttributeGroup)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaAttributeGroup", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("name", "", o.Name);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			XmlSchemaObjectCollection attributes = o.Attributes;
			if (attributes != null)
			{
				for (int j = 0; j < ((ICollection)attributes).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = attributes[j];
					if (xmlSchemaObject is XmlSchemaAttributeGroupRef)
					{
						this.Write37_XmlSchemaAttributeGroupRef("attributeGroup", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttributeGroupRef)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAttribute)
					{
						this.Write36_XmlSchemaAttribute("attribute", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttribute)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			this.Write39_XmlSchemaAnyAttribute("anyAttribute", "http://www.w3.org/2001/XMLSchema", o.AnyAttribute, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00014FD4 File Offset: 0x000131D4
		private void Write12_XmlSchemaInclude(string n, string ns, XmlSchemaInclude o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaInclude)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaInclude", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("schemaLocation", "", o.SchemaLocation);
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x000150B0 File Offset: 0x000132B0
		private void Write13_XmlSchemaImport(string n, string ns, XmlSchemaImport o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaImport)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaImport", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("schemaLocation", "", o.SchemaLocation);
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("namespace", "", o.Namespace);
			this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", o.Annotation, false, false);
			base.WriteEndElement(o);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000151A4 File Offset: 0x000133A4
		private void Write64_XmlSchemaRedefine(string n, string ns, XmlSchemaRedefine o, bool isNullable, bool needType)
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
				if (!(type == typeof(XmlSchemaRedefine)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.EscapeName = false;
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("XmlSchemaRedefine", "http://www.w3.org/2001/XMLSchema");
			}
			base.WriteAttribute("schemaLocation", "", o.SchemaLocation);
			base.WriteAttribute("id", "", o.Id);
			XmlAttribute[] unhandledAttributes = o.UnhandledAttributes;
			if (unhandledAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in unhandledAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			XmlSchemaObjectCollection items = o.Items;
			if (items != null)
			{
				for (int j = 0; j < ((ICollection)items).Count; j++)
				{
					XmlSchemaObject xmlSchemaObject = items[j];
					if (xmlSchemaObject is XmlSchemaSimpleType)
					{
						this.Write34_XmlSchemaSimpleType("simpleType", "http://www.w3.org/2001/XMLSchema", (XmlSchemaSimpleType)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaComplexType)
					{
						this.Write62_XmlSchemaComplexType("complexType", "http://www.w3.org/2001/XMLSchema", (XmlSchemaComplexType)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaGroup)
					{
						this.Write63_XmlSchemaGroup("group", "http://www.w3.org/2001/XMLSchema", (XmlSchemaGroup)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAttributeGroup)
					{
						this.Write40_XmlSchemaAttributeGroup("attributeGroup", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAttributeGroup)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject is XmlSchemaAnnotation)
					{
						this.Write11_XmlSchemaAnnotation("annotation", "http://www.w3.org/2001/XMLSchema", (XmlSchemaAnnotation)xmlSchemaObject, false, false);
					}
					else if (xmlSchemaObject != null)
					{
						throw base.CreateUnknownTypeException(xmlSchemaObject);
					}
				}
			}
			base.WriteEndElement(o);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00015364 File Offset: 0x00013564
		private void Write4_Import(string n, string ns, Import o, bool isNullable, bool needType)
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
				if (!(type == typeof(Import)))
				{
					throw base.CreateUnknownTypeException(o);
				}
			}
			base.WriteStartElement(n, ns, o, false, o.Namespaces);
			if (needType)
			{
				base.WriteXsiType("Import", "http://schemas.xmlsoap.org/wsdl/");
			}
			XmlAttribute[] extensibleAttributes = o.ExtensibleAttributes;
			if (extensibleAttributes != null)
			{
				foreach (XmlAttribute xmlAttribute in extensibleAttributes)
				{
					base.WriteXmlAttribute(xmlAttribute, o);
				}
			}
			base.WriteAttribute("namespace", "", o.Namespace);
			base.WriteAttribute("location", "", o.Location);
			if (o.DocumentationElement != null || o.DocumentationElement == null)
			{
				base.WriteElementLiteral(o.DocumentationElement, "documentation", "http://schemas.xmlsoap.org/wsdl/", false, true);
				ServiceDescriptionFormatExtensionCollection extensions = o.Extensions;
				if (extensions != null)
				{
					for (int j = 0; j < ((ICollection)extensions).Count; j++)
					{
						if (!(extensions[j] is XmlNode) && extensions[j] != null)
						{
							throw base.CreateInvalidAnyTypeException(extensions[j]);
						}
						base.WriteElementLiteral((XmlNode)extensions[j], "", null, false, true);
					}
				}
				base.WriteEndElement(o);
				return;
			}
			throw base.CreateInvalidAnyTypeException(o.DocumentationElement);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000722D File Offset: 0x0000542D
		protected override void InitCallbacks()
		{
		}
	}
}
