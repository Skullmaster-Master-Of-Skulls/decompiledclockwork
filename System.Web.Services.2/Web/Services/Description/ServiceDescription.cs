using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Services.Configuration;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Provides a means of creating and formatting a valid Web Services Description Language (WSDL) document file, complete with appropriate namespaces, elements, and attributes, for describing an XML Web service. This class cannot be inherited.</summary>
	// Token: 0x02000051 RID: 81
	[XmlRoot("definitions", Namespace = "http://schemas.xmlsoap.org/wsdl/")]
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class ServiceDescription : NamedItem
	{
		// Token: 0x0600024F RID: 591 RVA: 0x0000A0D0 File Offset: 0x000082D0
		private static void InstanceValidation(object sender, ValidationEventArgs args)
		{
			ServiceDescription.warnings.Add(Res.GetString("WsdlInstanceValidationDetails", new object[]
			{
				args.Message,
				args.Exception.LineNumber.ToString(CultureInfo.InvariantCulture),
				args.Exception.LinePosition.ToString(CultureInfo.InvariantCulture)
			}));
		}

		/// <summary>Gets or sets the URL of the XML Web service to which the <see cref="T:System.Web.Services.Description.ServiceDescription" /> instance applies.</summary>
		/// <returns>The URL of the XML Web service. The default value is an empty string ("").</returns>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000A137 File Offset: 0x00008337
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000A14D File Offset: 0x0000834D
		[XmlIgnore]
		public string RetrievalUrl
		{
			get
			{
				if (this.retrievalUrl != null)
				{
					return this.retrievalUrl;
				}
				return string.Empty;
			}
			set
			{
				this.retrievalUrl = value;
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000A156 File Offset: 0x00008356
		internal void SetParent(ServiceDescriptionCollection parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionCollection" /> instance of which the <see cref="T:System.Web.Services.Description.ServiceDescription" /> is a member.</summary>
		/// <returns>A collection of service description.</returns>
		/// <exception cref="T:System.NullReferenceException">The <see cref="T:System.Web.Services.Description.ServiceDescription" /> has not been assigned to a parent collection. </exception>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000A15F File Offset: 0x0000835F
		[XmlIgnore]
		public ServiceDescriptionCollection ServiceDescriptions
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets the collection of extensibility elements contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</summary>
		/// <returns>The collection of extensibility elements contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000A167 File Offset: 0x00008367
		[XmlIgnore]
		public override ServiceDescriptionFormatExtensionCollection Extensions
		{
			get
			{
				if (this.extensions == null)
				{
					this.extensions = new ServiceDescriptionFormatExtensionCollection(this);
				}
				return this.extensions;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.Import" /> elements contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</summary>
		/// <returns>A collection of import elements contained in the service description.</returns>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000A183 File Offset: 0x00008383
		[XmlElement("import")]
		public ImportCollection Imports
		{
			get
			{
				if (this.imports == null)
				{
					this.imports = new ImportCollection(this);
				}
				return this.imports;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Description.Types" /> contained by the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.Types" /> instance that represents the data types of both the parameters and return values of the methods exposed by the XML Web service.</returns>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000A19F File Offset: 0x0000839F
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000A1BA File Offset: 0x000083BA
		[XmlElement("types")]
		public Types Types
		{
			get
			{
				if (this.types == null)
				{
					this.types = new Types();
				}
				return this.types;
			}
			set
			{
				this.types = value;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000A1C3 File Offset: 0x000083C3
		private bool ShouldSerializeTypes()
		{
			return this.Types.HasItems();
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.Message" /> elements contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</summary>
		/// <returns>A collection of message elements contained in the service description.</returns>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000A1D0 File Offset: 0x000083D0
		[XmlElement("message")]
		public MessageCollection Messages
		{
			get
			{
				if (this.messages == null)
				{
					this.messages = new MessageCollection(this);
				}
				return this.messages;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.PortType" /> elements contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</summary>
		/// <returns>A collection of <see cref="T:System.Web.Services.Description.PortType" /> elements contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000A1EC File Offset: 0x000083EC
		[XmlElement("portType")]
		public PortTypeCollection PortTypes
		{
			get
			{
				if (this.portTypes == null)
				{
					this.portTypes = new PortTypeCollection(this);
				}
				return this.portTypes;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.Binding" /> elements contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</summary>
		/// <returns>A collection of binding elements contained in the service description.</returns>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000A208 File Offset: 0x00008408
		[XmlElement("binding")]
		public BindingCollection Bindings
		{
			get
			{
				if (this.bindings == null)
				{
					this.bindings = new BindingCollection(this);
				}
				return this.bindings;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.Service" /> instances contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</summary>
		/// <returns>A collection of service instances contained in the service description.</returns>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000A224 File Offset: 0x00008424
		[XmlElement("service")]
		public ServiceCollection Services
		{
			get
			{
				if (this.services == null)
				{
					this.services = new ServiceCollection(this);
				}
				return this.services;
			}
		}

		/// <summary>Gets or sets the XML <see langword="targetNamespace" /> attribute of the <see langword="descriptions" /> tag enclosing a Web Services Description Language (WSDL) file.</summary>
		/// <returns>The URL of the XML Web service described by the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000A240 File Offset: 0x00008440
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000A248 File Offset: 0x00008448
		[XmlAttribute("targetNamespace")]
		public string TargetNamespace
		{
			get
			{
				return this.targetNamespace;
			}
			set
			{
				this.targetNamespace = value;
			}
		}

		/// <summary>Gets the schema associated with this <see cref="T:System.Web.Services.Description.ServiceDescription" />.</summary>
		/// <returns>The schema associated with this <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000A254 File Offset: 0x00008454
		public static XmlSchema Schema
		{
			get
			{
				if (ServiceDescription.schema == null)
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<?xml version='1.0' encoding='UTF-8' ?> \r\n<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'\r\n           xmlns:wsdl='http://schemas.xmlsoap.org/wsdl/'\r\n           targetNamespace='http://schemas.xmlsoap.org/wsdl/'\r\n           elementFormDefault='qualified' >\r\n   \r\n  <xs:complexType mixed='true' name='tDocumentation' >\r\n    <xs:sequence>\r\n      <xs:any minOccurs='0' maxOccurs='unbounded' processContents='lax' />\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name='tDocumented' >\r\n    <xs:annotation>\r\n      <xs:documentation>\r\n      This type is extended by  component types to allow them to be documented\r\n      </xs:documentation>\r\n    </xs:annotation>\r\n    <xs:sequence>\r\n      <xs:element name='documentation' type='wsdl:tDocumentation' minOccurs='0' />\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n <!-- allow extensibility via elements and attributes on all elements swa124 -->\r\n <xs:complexType name='tExtensibleAttributesDocumented' abstract='true' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tDocumented' >\r\n        <xs:annotation>\r\n          <xs:documentation>\r\n          This type is extended by component types to allow attributes from other namespaces to be added.\r\n          </xs:documentation>\r\n        </xs:annotation>\r\n        <xs:sequence>\r\n          <xs:any namespace='##other' minOccurs='0' maxOccurs='unbounded' processContents='lax' />\r\n        </xs:sequence>\r\n        <xs:anyAttribute namespace='##other' processContents='lax' />   \r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name='tExtensibleDocumented' abstract='true' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tDocumented' >\r\n        <xs:annotation>\r\n          <xs:documentation>\r\n          This type is extended by component types to allow elements from other namespaces to be added.\r\n          </xs:documentation>\r\n        </xs:annotation>\r\n        <xs:sequence>\r\n          <xs:any namespace='##other' minOccurs='0' maxOccurs='unbounded' processContents='lax' />\r\n        </xs:sequence>\r\n        <xs:anyAttribute namespace='##other' processContents='lax' />   \r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <!-- original wsdl removed as part of swa124 resolution\r\n  <xs:complexType name='tExtensibleAttributesDocumented' abstract='true' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tDocumented' >\r\n        <xs:annotation>\r\n          <xs:documentation>\r\n          This type is extended by component types to allow attributes from other namespaces to be added.\r\n          </xs:documentation>\r\n        </xs:annotation>\r\n        <xs:anyAttribute namespace='##other' processContents='lax' />    \r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name='tExtensibleDocumented' abstract='true' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tDocumented' >\r\n        <xs:annotation>\r\n          <xs:documentation>\r\n          This type is extended by component types to allow elements from other namespaces to be added.\r\n          </xs:documentation>\r\n        </xs:annotation>\r\n        <xs:sequence>\r\n          <xs:any namespace='##other' minOccurs='0' maxOccurs='unbounded' processContents='lax' />\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n -->\r\n  <xs:element name='definitions' type='wsdl:tDefinitions' >\r\n    <xs:key name='message' >\r\n      <xs:selector xpath='wsdl:message' />\r\n      <xs:field xpath='@name' />\r\n    </xs:key>\r\n    <xs:key name='portType' >\r\n      <xs:selector xpath='wsdl:portType' />\r\n      <xs:field xpath='@name' />\r\n    </xs:key>\r\n    <xs:key name='binding' >\r\n      <xs:selector xpath='wsdl:binding' />\r\n      <xs:field xpath='@name' />\r\n    </xs:key>\r\n    <xs:key name='service' >\r\n      <xs:selector xpath='wsdl:service' />\r\n      <xs:field xpath='@name' />\r\n    </xs:key>\r\n    <xs:key name='import' >\r\n      <xs:selector xpath='wsdl:import' />\r\n      <xs:field xpath='@namespace' />\r\n    </xs:key>\r\n  </xs:element>\r\n\r\n  <xs:group name='anyTopLevelOptionalElement' >\r\n    <xs:annotation>\r\n      <xs:documentation>\r\n      Any top level optional element allowed to appear more then once - any child of definitions element except wsdl:types. Any extensibility element is allowed in any place.\r\n      </xs:documentation>\r\n    </xs:annotation>\r\n    <xs:choice>\r\n      <xs:element name='import' type='wsdl:tImport' />\r\n      <xs:element name='types' type='wsdl:tTypes' />                     \r\n      <xs:element name='message'  type='wsdl:tMessage' >\r\n        <xs:unique name='part' >\r\n          <xs:selector xpath='wsdl:part' />\r\n          <xs:field xpath='@name' />\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name='portType' type='wsdl:tPortType' />\r\n      <xs:element name='binding'  type='wsdl:tBinding' />\r\n      <xs:element name='service'  type='wsdl:tService' >\r\n        <xs:unique name='port' >\r\n          <xs:selector xpath='wsdl:port' />\r\n          <xs:field xpath='@name' />\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:choice>\r\n  </xs:group>\r\n\r\n  <xs:complexType name='tDefinitions' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:sequence>\r\n          <xs:group ref='wsdl:anyTopLevelOptionalElement'  minOccurs='0'   maxOccurs='unbounded' />\r\n        </xs:sequence>\r\n        <xs:attribute name='targetNamespace' type='xs:anyURI' use='optional' />\r\n        <xs:attribute name='name' type='xs:NCName' use='optional' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n   \r\n  <xs:complexType name='tImport' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleAttributesDocumented' >\r\n        <xs:attribute name='namespace' type='xs:anyURI' use='required' />\r\n        <xs:attribute name='location' type='xs:anyURI' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n   \r\n  <xs:complexType name='tTypes' >\r\n    <xs:complexContent>   \r\n      <xs:extension base='wsdl:tExtensibleDocumented' />\r\n    </xs:complexContent>   \r\n  </xs:complexType>\r\n     \r\n  <xs:complexType name='tMessage' >\r\n    <xs:complexContent>   \r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:sequence>\r\n          <xs:element name='part' type='wsdl:tPart' minOccurs='0' maxOccurs='unbounded' />\r\n        </xs:sequence>\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>   \r\n  </xs:complexType>\r\n\r\n  <xs:complexType name='tPart' >\r\n    <xs:complexContent>   \r\n      <xs:extension base='wsdl:tExtensibleAttributesDocumented' >\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n        <xs:attribute name='element' type='xs:QName' use='optional' />\r\n        <xs:attribute name='type' type='xs:QName' use='optional' />    \r\n      </xs:extension>\r\n    </xs:complexContent>   \r\n  </xs:complexType>\r\n\r\n  <xs:complexType name='tPortType' >\r\n    <xs:complexContent>   \r\n      <xs:extension base='wsdl:tExtensibleAttributesDocumented' >\r\n        <xs:sequence>\r\n          <xs:element name='operation' type='wsdl:tOperation' minOccurs='0' maxOccurs='unbounded' />\r\n        </xs:sequence>\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>   \r\n  </xs:complexType>\r\n   \r\n  <xs:complexType name='tOperation' >\r\n    <xs:complexContent>   \r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:sequence>\r\n          <xs:choice>\r\n            <xs:group ref='wsdl:request-response-or-one-way-operation' />\r\n            <xs:group ref='wsdl:solicit-response-or-notification-operation' />\r\n          </xs:choice>\r\n        </xs:sequence>\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n        <xs:attribute name='parameterOrder' type='xs:NMTOKENS' use='optional' />\r\n      </xs:extension>\r\n    </xs:complexContent>   \r\n  </xs:complexType>\r\n    \r\n  <xs:group name='request-response-or-one-way-operation' >\r\n    <xs:sequence>\r\n      <xs:element name='input' type='wsdl:tParam' />\r\n      <xs:sequence minOccurs='0' >\r\n        <xs:element name='output' type='wsdl:tParam' />\r\n        <xs:element name='fault' type='wsdl:tFault' minOccurs='0' maxOccurs='unbounded' />\r\n      </xs:sequence>\r\n    </xs:sequence>\r\n  </xs:group>\r\n\r\n  <xs:group name='solicit-response-or-notification-operation' >\r\n    <xs:sequence>\r\n      <xs:element name='output' type='wsdl:tParam' />\r\n      <xs:sequence minOccurs='0' >\r\n        <xs:element name='input' type='wsdl:tParam' />\r\n        <xs:element name='fault' type='wsdl:tFault' minOccurs='0' maxOccurs='unbounded' />\r\n      </xs:sequence>\r\n    </xs:sequence>\r\n  </xs:group>\r\n        \r\n  <xs:complexType name='tParam' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleAttributesDocumented' >\r\n        <xs:attribute name='name' type='xs:NCName' use='optional' />\r\n        <xs:attribute name='message' type='xs:QName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name='tFault' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleAttributesDocumented' >\r\n        <xs:attribute name='name' type='xs:NCName'  use='required' />\r\n        <xs:attribute name='message' type='xs:QName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n     \r\n  <xs:complexType name='tBinding' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:sequence>\r\n          <xs:element name='operation' type='wsdl:tBindingOperation' minOccurs='0' maxOccurs='unbounded' />\r\n        </xs:sequence>\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n        <xs:attribute name='type' type='xs:QName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n    \r\n  <xs:complexType name='tBindingOperationMessage' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:attribute name='name' type='xs:NCName' use='optional' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  \r\n  <xs:complexType name='tBindingOperationFault' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name='tBindingOperation' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:sequence>\r\n          <xs:element name='input' type='wsdl:tBindingOperationMessage' minOccurs='0' />\r\n          <xs:element name='output' type='wsdl:tBindingOperationMessage' minOccurs='0' />\r\n          <xs:element name='fault' type='wsdl:tBindingOperationFault' minOccurs='0' maxOccurs='unbounded' />\r\n        </xs:sequence>\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n     \r\n  <xs:complexType name='tService' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:sequence>\r\n          <xs:element name='port' type='wsdl:tPort' minOccurs='0' maxOccurs='unbounded' />\r\n        </xs:sequence>\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n     \r\n  <xs:complexType name='tPort' >\r\n    <xs:complexContent>\r\n      <xs:extension base='wsdl:tExtensibleDocumented' >\r\n        <xs:attribute name='name' type='xs:NCName' use='required' />\r\n        <xs:attribute name='binding' type='xs:QName' use='required' />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n\r\n  <xs:attribute name='arrayType' type='xs:string' />\r\n  <xs:attribute name='required' type='xs:boolean' />\r\n  <xs:complexType name='tExtensibilityElement' abstract='true' >\r\n    <xs:attribute ref='wsdl:required' use='optional' />\r\n  </xs:complexType>\r\n\r\n</xs:schema>")))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
						ServiceDescription.schema = XmlSchema.Read(xmlTextReader, null);
					}
				}
				return ServiceDescription.schema;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000A2AC File Offset: 0x000084AC
		internal static XmlSchema SoapEncodingSchema
		{
			get
			{
				if (ServiceDescription.soapEncodingSchema == null)
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<?xml version='1.0' encoding='UTF-8' ?>\r\n<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'\r\n           xmlns:tns='http://schemas.xmlsoap.org/soap/encoding/'\r\n           targetNamespace='http://schemas.xmlsoap.org/soap/encoding/' >\r\n        \r\n <xs:attribute name='root' >\r\n   <xs:simpleType>\r\n     <xs:restriction base='xs:boolean'>\r\n       <xs:pattern value='0|1' />\r\n     </xs:restriction>\r\n   </xs:simpleType>\r\n </xs:attribute>\r\n\r\n  <xs:attributeGroup name='commonAttributes' >\r\n    <xs:attribute name='id' type='xs:ID' />\r\n    <xs:attribute name='href' type='xs:anyURI' />\r\n    <xs:anyAttribute namespace='##other' processContents='lax' />\r\n  </xs:attributeGroup>\r\n   \r\n  <xs:simpleType name='arrayCoordinate' >\r\n    <xs:restriction base='xs:string' />\r\n  </xs:simpleType>\r\n          \r\n  <xs:attribute name='arrayType' type='xs:string' />\r\n  <xs:attribute name='offset' type='tns:arrayCoordinate' />\r\n  \r\n  <xs:attributeGroup name='arrayAttributes' >\r\n    <xs:attribute ref='tns:arrayType' />\r\n    <xs:attribute ref='tns:offset' />\r\n  </xs:attributeGroup>    \r\n  \r\n  <xs:attribute name='position' type='tns:arrayCoordinate' /> \r\n  \r\n  <xs:attributeGroup name='arrayMemberAttributes' >\r\n    <xs:attribute ref='tns:position' />\r\n  </xs:attributeGroup>    \r\n\r\n  <xs:group name='Array' >\r\n    <xs:sequence>\r\n      <xs:any namespace='##any' minOccurs='0' maxOccurs='unbounded' processContents='lax' />\r\n    </xs:sequence>\r\n  </xs:group>\r\n\r\n  <xs:element name='Array' type='tns:Array' />\r\n  <xs:complexType name='Array' >\r\n    <xs:group ref='tns:Array' minOccurs='0' />\r\n    <xs:attributeGroup ref='tns:arrayAttributes' />\r\n    <xs:attributeGroup ref='tns:commonAttributes' />\r\n  </xs:complexType> \r\n  <xs:element name='Struct' type='tns:Struct' />\r\n  <xs:group name='Struct' >\r\n    <xs:sequence>\r\n      <xs:any namespace='##any' minOccurs='0' maxOccurs='unbounded' processContents='lax' />\r\n    </xs:sequence>\r\n  </xs:group>\r\n\r\n  <xs:complexType name='Struct' >\r\n    <xs:group ref='tns:Struct' minOccurs='0' />\r\n    <xs:attributeGroup ref='tns:commonAttributes'/>\r\n  </xs:complexType> \r\n  \r\n  <xs:simpleType name='base64' >\r\n    <xs:restriction base='xs:base64Binary' />\r\n  </xs:simpleType>\r\n\r\n  <xs:element name='duration' type='tns:duration' />\r\n  <xs:complexType name='duration' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:duration' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='dateTime' type='tns:dateTime' />\r\n  <xs:complexType name='dateTime' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:dateTime' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n\r\n\r\n  <xs:element name='NOTATION' type='tns:NOTATION' />\r\n  <xs:complexType name='NOTATION' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:QName' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n  \r\n\r\n  <xs:element name='time' type='tns:time' />\r\n  <xs:complexType name='time' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:time' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='date' type='tns:date' />\r\n  <xs:complexType name='date' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:date' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='gYearMonth' type='tns:gYearMonth' />\r\n  <xs:complexType name='gYearMonth' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:gYearMonth' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='gYear' type='tns:gYear' />\r\n  <xs:complexType name='gYear' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:gYear' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='gMonthDay' type='tns:gMonthDay' />\r\n  <xs:complexType name='gMonthDay' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:gMonthDay' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='gDay' type='tns:gDay' />\r\n  <xs:complexType name='gDay' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:gDay' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='gMonth' type='tns:gMonth' />\r\n  <xs:complexType name='gMonth' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:gMonth' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n  \r\n  <xs:element name='boolean' type='tns:boolean' />\r\n  <xs:complexType name='boolean' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:boolean' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='base64Binary' type='tns:base64Binary' />\r\n  <xs:complexType name='base64Binary' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:base64Binary' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='hexBinary' type='tns:hexBinary' />\r\n  <xs:complexType name='hexBinary' >\r\n    <xs:simpleContent>\r\n     <xs:extension base='xs:hexBinary' >\r\n       <xs:attributeGroup ref='tns:commonAttributes' />\r\n     </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='float' type='tns:float' />\r\n  <xs:complexType name='float' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:float' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='double' type='tns:double' />\r\n  <xs:complexType name='double' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:double' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='anyURI' type='tns:anyURI' />\r\n  <xs:complexType name='anyURI' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:anyURI' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='QName' type='tns:QName' />\r\n  <xs:complexType name='QName' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:QName' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  \r\n  <xs:element name='string' type='tns:string' />\r\n  <xs:complexType name='string' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:string' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='normalizedString' type='tns:normalizedString' />\r\n  <xs:complexType name='normalizedString' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:normalizedString' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='token' type='tns:token' />\r\n  <xs:complexType name='token' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:token' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='language' type='tns:language' />\r\n  <xs:complexType name='language' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:language' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='Name' type='tns:Name' />\r\n  <xs:complexType name='Name' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:Name' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='NMTOKEN' type='tns:NMTOKEN' />\r\n  <xs:complexType name='NMTOKEN' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:NMTOKEN' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='NCName' type='tns:NCName' />\r\n  <xs:complexType name='NCName' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:NCName' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='NMTOKENS' type='tns:NMTOKENS' />\r\n  <xs:complexType name='NMTOKENS' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:NMTOKENS' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='ID' type='tns:ID' />\r\n  <xs:complexType name='ID' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:ID' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='IDREF' type='tns:IDREF' />\r\n  <xs:complexType name='IDREF' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:IDREF' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='ENTITY' type='tns:ENTITY' />\r\n  <xs:complexType name='ENTITY' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:ENTITY' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='IDREFS' type='tns:IDREFS' />\r\n  <xs:complexType name='IDREFS' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:IDREFS' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='ENTITIES' type='tns:ENTITIES' />\r\n  <xs:complexType name='ENTITIES' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:ENTITIES' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='decimal' type='tns:decimal' />\r\n  <xs:complexType name='decimal' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:decimal' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='integer' type='tns:integer' />\r\n  <xs:complexType name='integer' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:integer' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='nonPositiveInteger' type='tns:nonPositiveInteger' />\r\n  <xs:complexType name='nonPositiveInteger' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:nonPositiveInteger' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='negativeInteger' type='tns:negativeInteger' />\r\n  <xs:complexType name='negativeInteger' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:negativeInteger' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='long' type='tns:long' />\r\n  <xs:complexType name='long' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:long' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='int' type='tns:int' />\r\n  <xs:complexType name='int' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:int' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='short' type='tns:short' />\r\n  <xs:complexType name='short' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:short' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='byte' type='tns:byte' />\r\n  <xs:complexType name='byte' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:byte' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='nonNegativeInteger' type='tns:nonNegativeInteger' />\r\n  <xs:complexType name='nonNegativeInteger' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:nonNegativeInteger' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='unsignedLong' type='tns:unsignedLong' />\r\n  <xs:complexType name='unsignedLong' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:unsignedLong' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='unsignedInt' type='tns:unsignedInt' />\r\n  <xs:complexType name='unsignedInt' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:unsignedInt' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='unsignedShort' type='tns:unsignedShort' />\r\n  <xs:complexType name='unsignedShort' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:unsignedShort' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='unsignedByte' type='tns:unsignedByte' />\r\n  <xs:complexType name='unsignedByte' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:unsignedByte' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='positiveInteger' type='tns:positiveInteger' />\r\n  <xs:complexType name='positiveInteger' >\r\n    <xs:simpleContent>\r\n      <xs:extension base='xs:positiveInteger' >\r\n        <xs:attributeGroup ref='tns:commonAttributes' />\r\n      </xs:extension>\r\n    </xs:simpleContent>\r\n  </xs:complexType>\r\n\r\n  <xs:element name='anyType' />\r\n</xs:schema>")))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
						ServiceDescription.soapEncodingSchema = XmlSchema.Read(xmlTextReader, null);
					}
				}
				return ServiceDescription.soapEncodingSchema;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Specialized.StringCollection" /> that contains any validation warnings that were generated during a call to <see cref="M:System.Web.Services.Description.ServiceDescription.Read(System.IO.Stream,System.Boolean)" />, <see cref="M:System.Web.Services.Description.ServiceDescription.Read(System.IO.TextReader,System.Boolean)" />, <see cref="M:System.Web.Services.Description.ServiceDescription.Read(System.String,System.Boolean)" />, or <see cref="M:System.Web.Services.Description.ServiceDescription.Read(System.Xml.XmlReader,System.Boolean)" /> with the <paramref name="validate" /> parameter set to <see langword="true" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that contains any validation warnings that were generated during a call to <see cref="M:System.Web.Services.Description.ServiceDescription.Read(System.IO.Stream,System.Boolean)" />, <see cref="M:System.Web.Services.Description.ServiceDescription.Read(System.IO.TextReader,System.Boolean)" />, <see cref="M:System.Web.Services.Description.ServiceDescription.Read(System.String,System.Boolean)" />, or <see cref="M:System.Web.Services.Description.ServiceDescription.Read(System.Xml.XmlReader,System.Boolean)" /> with the <paramref name="validate" /> parameter set to <see langword="true" />.</returns>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000A304 File Offset: 0x00008504
		[XmlIgnore]
		public StringCollection ValidationWarnings
		{
			get
			{
				if (this.validationWarnings == null)
				{
					this.validationWarnings = new StringCollection();
				}
				return this.validationWarnings;
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000A31F File Offset: 0x0000851F
		internal void SetWarnings(StringCollection warnings)
		{
			this.validationWarnings = warnings;
		}

		/// <summary>Gets the XML serializer used to serialize and deserialize between a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object and a Web Services Description Language (WSDL) document.</summary>
		/// <returns>The XML serializer used to serialize and deserialize between a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object and a Web Services Description Language (WSDL) document.</returns>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000A328 File Offset: 0x00008528
		[XmlIgnore]
		public static XmlSerializer Serializer
		{
			get
			{
				if (ServiceDescription.serializer == null)
				{
					WebServicesSection webServicesSection = WebServicesSection.Current;
					XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
					XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
					xmlSerializerNamespaces.Add("s", "http://www.w3.org/2001/XMLSchema");
					WebServicesSection.LoadXmlFormatExtensions(webServicesSection.GetAllFormatExtensionTypes(), xmlAttributeOverrides, xmlSerializerNamespaces);
					ServiceDescription.namespaces = xmlSerializerNamespaces;
					if (webServicesSection.ServiceDescriptionExtended)
					{
						ServiceDescription.serializer = new XmlSerializer(typeof(ServiceDescription), xmlAttributeOverrides);
					}
					else
					{
						ServiceDescription.serializer = new ServiceDescription.ServiceDescriptionSerializer();
					}
					ServiceDescription.serializer.UnknownElement += RuntimeUtils.OnUnknownElement;
				}
				return ServiceDescription.serializer;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000A3B5 File Offset: 0x000085B5
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000A3BD File Offset: 0x000085BD
		internal string AppSettingBaseUrl
		{
			get
			{
				return this.appSettingBaseUrl;
			}
			set
			{
				this.appSettingBaseUrl = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000A3C6 File Offset: 0x000085C6
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000A3CE File Offset: 0x000085CE
		internal string AppSettingUrlKey
		{
			get
			{
				return this.appSettingUrlKey;
			}
			set
			{
				this.appSettingUrlKey = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000A3D7 File Offset: 0x000085D7
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000A3DF File Offset: 0x000085DF
		internal ServiceDescription Next
		{
			get
			{
				return this.next;
			}
			set
			{
				this.next = value;
			}
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" /> class by directly loading the XML from a <see cref="T:System.IO.TextReader" />.</summary>
		/// <param name="textReader">A <see cref="T:System.IO.TextReader" /> instance, passed by reference, which contains the text to be read. </param>
		/// <returns>An instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x0600026A RID: 618 RVA: 0x0000A3E8 File Offset: 0x000085E8
		public static ServiceDescription Read(TextReader textReader)
		{
			return ServiceDescription.Read(textReader, false);
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" /> class by directly loading the XML from a <see cref="T:System.IO.Stream" /> instance.</summary>
		/// <param name="stream">A <see cref="T:System.IO.Stream" />, passed by reference, which contains the bytes to be read.</param>
		/// <returns>An instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x0600026B RID: 619 RVA: 0x0000A3F1 File Offset: 0x000085F1
		public static ServiceDescription Read(Stream stream)
		{
			return ServiceDescription.Read(stream, false);
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" /> class by directly loading the XML from an <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="reader">An <see cref="T:System.Xml.XmlReader" />, passed by reference, which contains the XML data to be read. </param>
		/// <returns>An instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x0600026C RID: 620 RVA: 0x0000A3FA File Offset: 0x000085FA
		public static ServiceDescription Read(XmlReader reader)
		{
			return ServiceDescription.Read(reader, false);
		}

		/// <summary>Initializes an instance of a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object by directly loading the XML from the specified file.</summary>
		/// <param name="fileName">The path to the file to be read. </param>
		/// <returns>An instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x0600026D RID: 621 RVA: 0x0000A403 File Offset: 0x00008603
		public static ServiceDescription Read(string fileName)
		{
			return ServiceDescription.Read(fileName, false);
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" /> class by directly loading the XML from a <see cref="T:System.IO.TextReader" />.</summary>
		/// <param name="textReader">A <see cref="T:System.IO.TextReader" /> instance, passed by reference, which contains the text to be read. </param>
		/// <param name="validate">A <see cref="T:System.Boolean" /> that indicates whether the XML should be validated against the schema specified by <see cref="P:System.Web.Services.Description.ServiceDescription.Schema" />.</param>
		/// <returns>An instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x0600026E RID: 622 RVA: 0x0000A40C File Offset: 0x0000860C
		public static ServiceDescription Read(TextReader textReader, bool validate)
		{
			return ServiceDescription.Read(new XmlTextReader(textReader)
			{
				WhitespaceHandling = WhitespaceHandling.Significant,
				XmlResolver = null,
				DtdProcessing = DtdProcessing.Prohibit
			}, validate);
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" /> class by directly loading the XML from a <see cref="T:System.IO.Stream" /> instance.</summary>
		/// <param name="stream">A <see cref="T:System.IO.Stream" />, passed by reference, which contains the bytes to be read. </param>
		/// <param name="validate">A <see cref="T:System.Boolean" /> that indicates whether the XML should be validated against the schema specified by <see cref="P:System.Web.Services.Description.ServiceDescription.Schema" />.</param>
		/// <returns>An instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x0600026F RID: 623 RVA: 0x0000A43C File Offset: 0x0000863C
		public static ServiceDescription Read(Stream stream, bool validate)
		{
			return ServiceDescription.Read(new XmlTextReader(stream)
			{
				WhitespaceHandling = WhitespaceHandling.Significant,
				XmlResolver = null,
				DtdProcessing = DtdProcessing.Prohibit
			}, validate);
		}

		/// <summary>Initializes an instance of a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object by directly loading the XML from the specified file.</summary>
		/// <param name="fileName">The path to the file to be read. </param>
		/// <param name="validate">A <see cref="T:System.Boolean" /> that indicates whether the XML should be validated against the schema specified by <see cref="P:System.Web.Services.Description.ServiceDescription.Schema" />.</param>
		/// <returns>An instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x06000270 RID: 624 RVA: 0x0000A46C File Offset: 0x0000866C
		public static ServiceDescription Read(string fileName, bool validate)
		{
			StreamReader streamReader = new StreamReader(fileName, Encoding.Default, true);
			ServiceDescription serviceDescription;
			try
			{
				serviceDescription = ServiceDescription.Read(streamReader, validate);
			}
			finally
			{
				streamReader.Close();
			}
			return serviceDescription;
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" /> class by directly loading the XML from an <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="reader">An <see cref="T:System.Xml.XmlReader" />, passed by reference, which contains the XML data to be read. </param>
		/// <param name="validate">A <see cref="T:System.Boolean" /> that indicates whether the XML should be validated against the schema specified by <see cref="P:System.Web.Services.Description.ServiceDescription.Schema" />.</param>
		/// <returns>An instance of the <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x06000271 RID: 625 RVA: 0x0000A4A8 File Offset: 0x000086A8
		public static ServiceDescription Read(XmlReader reader, bool validate)
		{
			if (validate)
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.ValidationFlags = XmlSchemaValidationFlags.ProcessIdentityConstraints;
				xmlReaderSettings.Schemas.Add(ServiceDescription.Schema);
				xmlReaderSettings.Schemas.Add(SoapBinding.Schema);
				xmlReaderSettings.ValidationEventHandler += ServiceDescription.InstanceValidation;
				ServiceDescription.warnings.Clear();
				XmlReader xmlReader = XmlReader.Create(reader, xmlReaderSettings);
				if (reader.ReadState != ReadState.Initial)
				{
					xmlReader.Read();
				}
				ServiceDescription serviceDescription = (ServiceDescription)ServiceDescription.Serializer.Deserialize(xmlReader);
				serviceDescription.SetWarnings(ServiceDescription.warnings);
				return serviceDescription;
			}
			return (ServiceDescription)ServiceDescription.Serializer.Deserialize(reader);
		}

		/// <summary>Gets a value that indicates whether an <see cref="T:System.Xml.XmlReader" /> represents a valid Web Services Description Language (WSDL) file that can be parsed.</summary>
		/// <param name="reader">An <see cref="T:System.Xml.XmlReader" /></param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> can recognize the node on which the <see cref="T:System.Xml.XmlReader" /> is positioned; otherwise <see langword="false" />.</returns>
		// Token: 0x06000272 RID: 626 RVA: 0x0000A552 File Offset: 0x00008752
		public static bool CanRead(XmlReader reader)
		{
			return ServiceDescription.Serializer.CanDeserialize(reader);
		}

		/// <summary>Writes out the <see cref="T:System.Web.Services.Description.ServiceDescription" /> as a Web Services Description Language (WSDL) file to the specified path.</summary>
		/// <param name="fileName">The path to which the WSDL file is written. </param>
		// Token: 0x06000273 RID: 627 RVA: 0x0000A560 File Offset: 0x00008760
		public void Write(string fileName)
		{
			StreamWriter streamWriter = new StreamWriter(fileName);
			try
			{
				this.Write(streamWriter);
			}
			finally
			{
				streamWriter.Close();
			}
		}

		/// <summary>Writes out the <see cref="T:System.Web.Services.Description.ServiceDescription" /> as a Web Services Description Language (WSDL) file to the <see cref="T:System.IO.TextWriter" />.</summary>
		/// <param name="writer">A <see cref="T:System.IO.TextWriter" /> that contains the WSDL file produced. </param>
		// Token: 0x06000274 RID: 628 RVA: 0x0000A594 File Offset: 0x00008794
		public void Write(TextWriter writer)
		{
			this.Write(new XmlTextWriter(writer)
			{
				Formatting = Formatting.Indented,
				Indentation = 2
			});
		}

		/// <summary>Writes out the <see cref="T:System.Web.Services.Description.ServiceDescription" /> to the specified <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="stream">A <see cref="T:System.IO.Stream" />, passed by reference, which contains the Web Services Description Language (WSDL) file produced. </param>
		// Token: 0x06000275 RID: 629 RVA: 0x0000A5C0 File Offset: 0x000087C0
		public void Write(Stream stream)
		{
			TextWriter textWriter = new StreamWriter(stream);
			this.Write(textWriter);
			textWriter.Flush();
		}

		/// <summary>Writes out the <see cref="T:System.Web.Services.Description.ServiceDescription" /> to the <see cref="T:System.Xml.XmlWriter" /> as a Web Services Description Language (WSDL) file.</summary>
		/// <param name="writer">An <see cref="T:System.Xml.XmlWriter" />, passed by reference, which contains the WSDL file produced. </param>
		// Token: 0x06000276 RID: 630 RVA: 0x0000A5E4 File Offset: 0x000087E4
		public void Write(XmlWriter writer)
		{
			XmlSerializer xmlSerializer = ServiceDescription.Serializer;
			XmlSerializerNamespaces xmlSerializerNamespaces;
			if (base.Namespaces == null || base.Namespaces.Count == 0)
			{
				xmlSerializerNamespaces = new XmlSerializerNamespaces(ServiceDescription.namespaces);
				xmlSerializerNamespaces.Add("wsdl", "http://schemas.xmlsoap.org/wsdl/");
				if (this.TargetNamespace != null && this.TargetNamespace.Length != 0)
				{
					xmlSerializerNamespaces.Add("tns", this.TargetNamespace);
				}
				for (int i = 0; i < this.Types.Schemas.Count; i++)
				{
					string text = this.Types.Schemas[i].TargetNamespace;
					if (text != null && text.Length > 0 && text != this.TargetNamespace && text != "http://schemas.xmlsoap.org/wsdl/")
					{
						xmlSerializerNamespaces.Add("s" + i.ToString(CultureInfo.InvariantCulture), text);
					}
				}
				for (int j = 0; j < this.Imports.Count; j++)
				{
					Import import = this.Imports[j];
					if (import.Namespace.Length > 0)
					{
						xmlSerializerNamespaces.Add("i" + j.ToString(CultureInfo.InvariantCulture), import.Namespace);
					}
				}
			}
			else
			{
				xmlSerializerNamespaces = base.Namespaces;
			}
			xmlSerializer.Serialize(writer, this, xmlSerializerNamespaces);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000A734 File Offset: 0x00008934
		internal static WsiProfiles GetConformanceClaims(XmlElement documentation)
		{
			if (documentation == null)
			{
				return WsiProfiles.None;
			}
			WsiProfiles wsiProfiles = WsiProfiles.None;
			XmlNode nextSibling;
			for (XmlNode xmlNode = documentation.FirstChild; xmlNode != null; xmlNode = nextSibling)
			{
				nextSibling = xmlNode.NextSibling;
				if (xmlNode is XmlElement)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.LocalName == "Claim" && xmlElement.NamespaceURI == "http://ws-i.org/schemas/conformanceClaim/" && "http://ws-i.org/profiles/basic/1.1" == xmlElement.GetAttribute("conformsTo"))
					{
						wsiProfiles |= WsiProfiles.BasicProfile1_1;
					}
				}
			}
			return wsiProfiles;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000A7AC File Offset: 0x000089AC
		internal static void AddConformanceClaims(XmlElement documentation, WsiProfiles claims)
		{
			claims &= WsiProfiles.BasicProfile1_1;
			if (claims == WsiProfiles.None)
			{
				return;
			}
			WsiProfiles conformanceClaims = ServiceDescription.GetConformanceClaims(documentation);
			claims &= ~conformanceClaims;
			if (claims == WsiProfiles.None)
			{
				return;
			}
			XmlDocument ownerDocument = documentation.OwnerDocument;
			if ((claims & WsiProfiles.BasicProfile1_1) != WsiProfiles.None)
			{
				XmlElement xmlElement = ownerDocument.CreateElement("wsi", "Claim", "http://ws-i.org/schemas/conformanceClaim/");
				xmlElement.SetAttribute("conformsTo", "http://ws-i.org/profiles/basic/1.1");
				documentation.InsertBefore(xmlElement, null);
			}
		}

		/// <summary>The XML namespace in which the <see cref="T:System.Web.Services.Description.ServiceDescription" /> class is defined ("http://schemas.xmlsoap.org/wsdl/"). This field is constant.</summary>
		// Token: 0x0400029C RID: 668
		public const string Namespace = "http://schemas.xmlsoap.org/wsdl/";

		// Token: 0x0400029D RID: 669
		internal const string Prefix = "wsdl";

		// Token: 0x0400029E RID: 670
		private Types types;

		// Token: 0x0400029F RID: 671
		private ImportCollection imports;

		// Token: 0x040002A0 RID: 672
		private MessageCollection messages;

		// Token: 0x040002A1 RID: 673
		private PortTypeCollection portTypes;

		// Token: 0x040002A2 RID: 674
		private BindingCollection bindings;

		// Token: 0x040002A3 RID: 675
		private ServiceCollection services;

		// Token: 0x040002A4 RID: 676
		private string targetNamespace;

		// Token: 0x040002A5 RID: 677
		private ServiceDescriptionFormatExtensionCollection extensions;

		// Token: 0x040002A6 RID: 678
		private ServiceDescriptionCollection parent;

		// Token: 0x040002A7 RID: 679
		private string appSettingUrlKey;

		// Token: 0x040002A8 RID: 680
		private string appSettingBaseUrl;

		// Token: 0x040002A9 RID: 681
		private string retrievalUrl;

		// Token: 0x040002AA RID: 682
		private static XmlSerializer serializer;

		// Token: 0x040002AB RID: 683
		private static XmlSerializerNamespaces namespaces;

		// Token: 0x040002AC RID: 684
		private const WsiProfiles SupportedClaims = WsiProfiles.BasicProfile1_1;

		// Token: 0x040002AD RID: 685
		private static XmlSchema schema = null;

		// Token: 0x040002AE RID: 686
		private static XmlSchema soapEncodingSchema = null;

		// Token: 0x040002AF RID: 687
		private StringCollection validationWarnings;

		// Token: 0x040002B0 RID: 688
		private static StringCollection warnings = new StringCollection();

		// Token: 0x040002B1 RID: 689
		private ServiceDescription next;

		// Token: 0x02000143 RID: 323
		internal class ServiceDescriptionSerializer : XmlSerializer
		{
			// Token: 0x06000A57 RID: 2647 RVA: 0x00045C91 File Offset: 0x00043E91
			protected override XmlSerializationReader CreateReader()
			{
				return new ServiceDescriptionSerializationReader();
			}

			// Token: 0x06000A58 RID: 2648 RVA: 0x00045C98 File Offset: 0x00043E98
			protected override XmlSerializationWriter CreateWriter()
			{
				return new ServiceDescriptionSerializationWriter();
			}

			// Token: 0x06000A59 RID: 2649 RVA: 0x00045C9F File Offset: 0x00043E9F
			public override bool CanDeserialize(XmlReader xmlReader)
			{
				return xmlReader.IsStartElement("definitions", "http://schemas.xmlsoap.org/wsdl/");
			}

			// Token: 0x06000A5A RID: 2650 RVA: 0x00045CB1 File Offset: 0x00043EB1
			protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
			{
				((ServiceDescriptionSerializationWriter)writer).Write125_definitions(objectToSerialize);
			}

			// Token: 0x06000A5B RID: 2651 RVA: 0x00045CBF File Offset: 0x00043EBF
			protected override object Deserialize(XmlSerializationReader reader)
			{
				return ((ServiceDescriptionSerializationReader)reader).Read125_definitions();
			}
		}
	}
}
