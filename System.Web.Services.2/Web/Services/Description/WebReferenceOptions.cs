using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>The <see cref="T:System.Web.Services.Description.WebReferenceOptions" /> class represents code generation options specified in an XML text file.</summary>
	// Token: 0x0200009D RID: 157
	[XmlType("webReferenceOptions", Namespace = "http://microsoft.com/webReference/")]
	[XmlRoot("webReferenceOptions", Namespace = "http://microsoft.com/webReference/")]
	public class WebReferenceOptions
	{
		/// <summary>Gets or sets the <see cref="T:System.Xml.Serialization.CodeGenerationOptions" /> associated with this <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.CodeGenerationOptions" /> associated with this <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</returns>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0002F824 File Offset: 0x0002DA24
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x0002F82C File Offset: 0x0002DA2C
		[XmlElement("codeGenerationOptions")]
		[DefaultValue(CodeGenerationOptions.GenerateOldAsync)]
		public CodeGenerationOptions CodeGenerationOptions
		{
			get
			{
				return this.codeGenerationOptions;
			}
			set
			{
				this.codeGenerationOptions = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Specialized.StringCollection" /> that represents the schema importer extensions associated with this <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that represents the schema importer extensions associated with this <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</returns>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0002F835 File Offset: 0x0002DA35
		[XmlArray("schemaImporterExtensions")]
		[XmlArrayItem("type")]
		public StringCollection SchemaImporterExtensions
		{
			get
			{
				if (this.schemaImporterExtensions == null)
				{
					this.schemaImporterExtensions = new StringCollection();
				}
				return this.schemaImporterExtensions;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Description.ServiceDescriptionImportStyle" /> associated with this <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionImportStyle" /> associated with this <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</returns>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0002F850 File Offset: 0x0002DA50
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0002F858 File Offset: 0x0002DA58
		[DefaultValue(ServiceDescriptionImportStyle.Client)]
		[XmlElement("style")]
		public ServiceDescriptionImportStyle Style
		{
			get
			{
				return this.style;
			}
			set
			{
				this.style = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that indicates whether verbose warning messages are to be generated during compilation of a client proxy or a server stub.</summary>
		/// <returns>
		///     <see langword="true" /> if verbose warning messages are to be generated during compilation of a client proxy or a server stub; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0002F861 File Offset: 0x0002DA61
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0002F869 File Offset: 0x0002DA69
		[XmlElement("verbose")]
		public bool Verbose
		{
			get
			{
				return this.verbose;
			}
			set
			{
				this.verbose = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchema" /> associated with this <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchema" /> associated with this <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</returns>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0002F874 File Offset: 0x0002DA74
		public static XmlSchema Schema
		{
			get
			{
				if (WebReferenceOptions.schema == null)
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<?xml version='1.0' encoding='UTF-8' ?>\r\n<xs:schema xmlns:tns='http://microsoft.com/webReference/' elementFormDefault='qualified' targetNamespace='http://microsoft.com/webReference/' xmlns:xs='http://www.w3.org/2001/XMLSchema'>\r\n  <xs:simpleType name='options'>\r\n    <xs:list>\r\n      <xs:simpleType>\r\n        <xs:restriction base='xs:string'>\r\n          <xs:enumeration value='properties' />\r\n          <xs:enumeration value='newAsync' />\r\n          <xs:enumeration value='oldAsync' />\r\n          <xs:enumeration value='order' />\r\n          <xs:enumeration value='enableDataBinding' />\r\n        </xs:restriction>\r\n      </xs:simpleType>\r\n    </xs:list>\r\n  </xs:simpleType>\r\n  <xs:simpleType name='style'>\r\n    <xs:restriction base='xs:string'>\r\n      <xs:enumeration value='client' />\r\n      <xs:enumeration value='server' />\r\n      <xs:enumeration value='serverInterface' />\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name='webReferenceOptions'>\r\n    <xs:all>\r\n      <xs:element minOccurs='0' default='oldAsync' name='codeGenerationOptions' type='tns:options' />\r\n      <xs:element minOccurs='0' default='client' name='style' type='tns:style' />\r\n      <xs:element minOccurs='0' default='false' name='verbose' type='xs:boolean' />\r\n      <xs:element minOccurs='0' name='schemaImporterExtensions'>\r\n        <xs:complexType>\r\n          <xs:sequence>\r\n            <xs:element minOccurs='0' maxOccurs='unbounded' name='type' type='xs:string' />\r\n          </xs:sequence>\r\n        </xs:complexType>\r\n      </xs:element>\r\n    </xs:all>\r\n  </xs:complexType>\r\n  <xs:element name='webReferenceOptions' type='tns:webReferenceOptions' />\r\n  <xs:complexType name='wsdlParameters'>\r\n    <xs:all>\r\n      <xs:element minOccurs='0' name='appSettingBaseUrl' type='xs:string' />\r\n      <xs:element minOccurs='0' name='appSettingUrlKey' type='xs:string' />\r\n      <xs:element minOccurs='0' name='domain' type='xs:string' />\r\n      <xs:element minOccurs='0' name='out' type='xs:string' />\r\n      <xs:element minOccurs='0' name='password' type='xs:string' />\r\n      <xs:element minOccurs='0' name='proxy' type='xs:string' />\r\n      <xs:element minOccurs='0' name='proxydomain' type='xs:string' />\r\n      <xs:element minOccurs='0' name='proxypassword' type='xs:string' />\r\n      <xs:element minOccurs='0' name='proxyusername' type='xs:string' />\r\n      <xs:element minOccurs='0' name='username' type='xs:string' />\r\n      <xs:element minOccurs='0' name='namespace' type='xs:string' />\r\n      <xs:element minOccurs='0' name='language' type='xs:string' />\r\n      <xs:element minOccurs='0' name='protocol' type='xs:string' />\r\n      <xs:element minOccurs='0' name='nologo' type='xs:boolean' />\r\n      <xs:element minOccurs='0' name='parsableerrors' type='xs:boolean' />\r\n      <xs:element minOccurs='0' name='sharetypes' type='xs:boolean' />\r\n      <xs:element minOccurs='0' name='webReferenceOptions' type='tns:webReferenceOptions' />\r\n      <xs:element minOccurs='0' name='documents'>\r\n        <xs:complexType>\r\n          <xs:sequence>\r\n            <xs:element minOccurs='0' maxOccurs='unbounded' name='document' type='xs:string' />\r\n          </xs:sequence>\r\n        </xs:complexType>\r\n      </xs:element>\r\n    </xs:all>\r\n  </xs:complexType>\r\n  <xs:element name='wsdlParameters' type='tns:wsdlParameters' />\r\n</xs:schema>")))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
						WebReferenceOptions.schema = XmlSchema.Read(xmlTextReader, null);
					}
				}
				return WebReferenceOptions.schema;
			}
		}

		/// <summary>Returns a new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" /> based on the code generation options described in the specified <see cref="T:System.IO.TextReader" />.</summary>
		/// <param name="reader">The <see cref="T:System.IO.TextReader" /> that contains the code generation options.</param>
		/// <param name="validationEventHandler">The <see cref="T:System.Xml.Schema.ValidationEventHandler" /> to be associated with the new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</param>
		/// <returns>A new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" /> based on the code generation options described in the specified <see cref="T:System.IO.TextReader" />.</returns>
		// Token: 0x06000594 RID: 1428 RVA: 0x0002F8CC File Offset: 0x0002DACC
		public static WebReferenceOptions Read(TextReader reader, ValidationEventHandler validationEventHandler)
		{
			return WebReferenceOptions.Read(new XmlTextReader(reader)
			{
				XmlResolver = null,
				DtdProcessing = DtdProcessing.Prohibit
			}, validationEventHandler);
		}

		/// <summary>Returns a new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" /> based on the code generation options described in the specified stream.</summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> that contains the code generation options.</param>
		/// <param name="validationEventHandler">The <see cref="T:System.Xml.Schema.ValidationEventHandler" /> to be associated with the new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</param>
		/// <returns>A new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" /> based on the code generation options described in the specified stream.</returns>
		// Token: 0x06000595 RID: 1429 RVA: 0x0002F8F8 File Offset: 0x0002DAF8
		public static WebReferenceOptions Read(Stream stream, ValidationEventHandler validationEventHandler)
		{
			return WebReferenceOptions.Read(new XmlTextReader(stream)
			{
				XmlResolver = null,
				DtdProcessing = DtdProcessing.Prohibit
			}, validationEventHandler);
		}

		/// <summary>Returns a new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" /> based on the code generation options described in the specified <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="xmlReader">The <see cref="T:System.Xml.XmlReader" /> that contains the code generation options.</param>
		/// <param name="validationEventHandler">The <see cref="T:System.Xml.Schema.ValidationEventHandler" /> to be associated with the new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</param>
		/// <returns>A new instance of <see cref="T:System.Web.Services.Description.WebReferenceOptions" /> based on the code generation options described in the specified <see cref="T:System.Xml.XmlReader" />.</returns>
		// Token: 0x06000596 RID: 1430 RVA: 0x0002F924 File Offset: 0x0002DB24
		public static WebReferenceOptions Read(XmlReader xmlReader, ValidationEventHandler validationEventHandler)
		{
			XmlValidatingReader xmlValidatingReader = new XmlValidatingReader(xmlReader);
			xmlValidatingReader.ValidationType = ValidationType.Schema;
			if (validationEventHandler != null)
			{
				xmlValidatingReader.ValidationEventHandler += validationEventHandler;
			}
			else
			{
				xmlValidatingReader.ValidationEventHandler += WebReferenceOptions.SchemaValidationHandler;
			}
			xmlValidatingReader.Schemas.Add(WebReferenceOptions.Schema);
			webReferenceOptionsSerializer webReferenceOptionsSerializer = new webReferenceOptionsSerializer();
			WebReferenceOptions webReferenceOptions;
			try
			{
				webReferenceOptions = (WebReferenceOptions)webReferenceOptionsSerializer.Deserialize(xmlValidatingReader);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				xmlValidatingReader.Close();
			}
			return webReferenceOptions;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0002F9AC File Offset: 0x0002DBAC
		private static void SchemaValidationHandler(object sender, ValidationEventArgs args)
		{
			if (args.Severity != XmlSeverityType.Error)
			{
				return;
			}
			throw new InvalidOperationException(Res.GetString("WsdlInstanceValidationDetails", new object[]
			{
				args.Message,
				args.Exception.LineNumber.ToString(CultureInfo.InvariantCulture),
				args.Exception.LinePosition.ToString(CultureInfo.InvariantCulture)
			}));
		}

		/// <summary>A <see cref="T:System.String" /> that contains the target namespace for the <see cref="T:System.Web.Services.Description.WebReferenceOptions" />.</summary>
		// Token: 0x04000452 RID: 1106
		public const string TargetNamespace = "http://microsoft.com/webReference/";

		// Token: 0x04000453 RID: 1107
		private static XmlSchema schema;

		// Token: 0x04000454 RID: 1108
		private CodeGenerationOptions codeGenerationOptions = CodeGenerationOptions.GenerateOldAsync;

		// Token: 0x04000455 RID: 1109
		private ServiceDescriptionImportStyle style;

		// Token: 0x04000456 RID: 1110
		private StringCollection schemaImporterExtensions;

		// Token: 0x04000457 RID: 1111
		private bool verbose;
	}
}
