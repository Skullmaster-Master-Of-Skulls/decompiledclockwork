using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.Services.Configuration;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.CSharp;

namespace System.Web.Services.Description
{
	/// <summary>Exposes a means of generating client proxy classes for XML Web services.</summary>
	// Token: 0x02000079 RID: 121
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class ServiceDescriptionImporter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> class.</summary>
		// Token: 0x0600039A RID: 922 RVA: 0x0000BC38 File Offset: 0x00009E38
		public ServiceDescriptionImporter()
		{
			Type[] protocolImporterTypes = WebServicesSection.Current.ProtocolImporterTypes;
			this.importers = new ProtocolImporter[protocolImporterTypes.Length];
			for (int i = 0; i < this.importers.Length; i++)
			{
				this.importers[i] = (ProtocolImporter)Activator.CreateInstance(protocolImporterTypes[i]);
				this.importers[i].Initialize(this);
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000BCD8 File Offset: 0x00009ED8
		internal ServiceDescriptionImporter(CodeCompileUnit codeCompileUnit)
			: this()
		{
			this.codeCompileUnit = codeCompileUnit;
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.ServiceDescription" /> instances to be imported.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescriptionCollection" /> instance that contains the <see cref="T:System.Web.Services.Description.ServiceDescription" /> instances slated to be imported by the <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance.</returns>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0000BCE7 File Offset: 0x00009EE7
		public ServiceDescriptionCollection ServiceDescriptions
		{
			get
			{
				return this.serviceDescriptions;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlSchemas" /> used by the <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.ServiceDescriptions" /> property.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlSchemas" /> object that contains the XML schemas used by the <see cref="T:System.Web.Services.Description.ServiceDescription" /> instances in the <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.ServiceDescriptions" /> collection.</returns>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000BCEF File Offset: 0x00009EEF
		public XmlSchemas Schemas
		{
			get
			{
				return this.schemas;
			}
		}

		/// <summary>Gets or sets a value that determines the style of code (client or server) that is generated when the <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.ServiceDescriptions" /> values are imported.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Description.ServiceDescriptionImportStyle" /> values. The default is <see cref="F:System.Web.Services.Description.ServiceDescriptionImportStyle.Client" />.</returns>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000BCF7 File Offset: 0x00009EF7
		// (set) Token: 0x0600039F RID: 927 RVA: 0x0000BCFF File Offset: 0x00009EFF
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

		/// <summary>Gets or sets various options for code generation.</summary>
		/// <returns>A member or combination of members of the <see cref="T:System.Xml.Serialization.CodeGenerationOptions" /> enumeration.</returns>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000BD08 File Offset: 0x00009F08
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x0000BD10 File Offset: 0x00009F10
		[ComVisible(false)]
		public CodeGenerationOptions CodeGenerationOptions
		{
			get
			{
				return this.options;
			}
			set
			{
				this.options = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000BD19 File Offset: 0x00009F19
		internal CodeCompileUnit CodeCompileUnit
		{
			get
			{
				return this.codeCompileUnit;
			}
		}

		/// <summary>Gets or sets the code generator used by the service description importer.</summary>
		/// <returns>The <see cref="T:System.CodeDom.Compiler.ICodeGenerator" /> interface used by the service description importer to generate proxy code.</returns>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000BD21 File Offset: 0x00009F21
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0000BD3C File Offset: 0x00009F3C
		[ComVisible(false)]
		public CodeDomProvider CodeGenerator
		{
			get
			{
				if (this.codeProvider == null)
				{
					this.codeProvider = new CSharpCodeProvider();
				}
				return this.codeProvider;
			}
			set
			{
				this.codeProvider = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0000BD45 File Offset: 0x00009F45
		internal List<Type> Extensions
		{
			get
			{
				if (this.extensions == null)
				{
					this.extensions = new List<Type>();
				}
				return this.extensions;
			}
		}

		/// <summary>Gets or sets the protocol used to access the described XML Web services.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the case-insensitive name of the protocol to be imported.</returns>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000BD60 File Offset: 0x00009F60
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0000BD76 File Offset: 0x00009F76
		public string ProtocolName
		{
			get
			{
				if (this.protocolName != null)
				{
					return this.protocolName;
				}
				return string.Empty;
			}
			set
			{
				this.protocolName = value;
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000BD80 File Offset: 0x00009F80
		private ProtocolImporter FindImporterByName(string protocolName)
		{
			for (int i = 0; i < this.importers.Length; i++)
			{
				ProtocolImporter protocolImporter = this.importers[i];
				if (string.Compare(this.ProtocolName, protocolImporter.ProtocolName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return protocolImporter;
				}
			}
			throw new ArgumentException(Res.GetString("ProtocolWithNameIsNotRecognized1", new object[] { protocolName }), "protocolName");
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000BDDD File Offset: 0x00009FDD
		internal XmlSchemas AllSchemas
		{
			get
			{
				return this.allSchemas;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000BDE5 File Offset: 0x00009FE5
		internal XmlSchemas AbstractSchemas
		{
			get
			{
				return this.abstractSchemas;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0000BDED File Offset: 0x00009FED
		internal XmlSchemas ConcreteSchemas
		{
			get
			{
				return this.concreteSchemas;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.ServiceDescription" /> to the collection of <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.ServiceDescriptions" /> values to be imported.</summary>
		/// <param name="serviceDescription">The <see cref="T:System.Web.Services.Description.ServiceDescription" /> instance to add to the collection </param>
		/// <param name="appSettingUrlKey">Sets the initial value of the <see langword="Url" /> property of the proxy class to be generated from the instance represented by the <paramref name="serviceDescription" /> parameter. Specifies that it should be generated from the web.config file's <see langword="&lt;appsetting&gt;" /> section. </param>
		/// <param name="appSettingBaseUrl">Sets the initial value of the <see langword="Url" /> property of the proxy class to be generated from the instance represented by the <paramref name="serviceDescription" /> parameter. Specifies that it should be constructed from a combination of the value of this parameter and the URL specified by the <see langword="location" /> attribute in the WSDL document. </param>
		// Token: 0x060003AC RID: 940 RVA: 0x0000BDF5 File Offset: 0x00009FF5
		public void AddServiceDescription(ServiceDescription serviceDescription, string appSettingUrlKey, string appSettingBaseUrl)
		{
			if (serviceDescription == null)
			{
				throw new ArgumentNullException("serviceDescription");
			}
			serviceDescription.AppSettingUrlKey = appSettingUrlKey;
			serviceDescription.AppSettingBaseUrl = appSettingBaseUrl;
			this.ServiceDescriptions.Add(serviceDescription);
		}

		/// <summary>Imports the specified <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.ServiceDescriptions" /> values, that generates code as specified by the <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.Style" /> property.</summary>
		/// <param name="codeNamespace">The namespace into which the <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.ServiceDescriptions" /> values are imported. </param>
		/// <param name="codeCompileUnit">The <see cref="T:System.CodeDom.CodeCompileUnit" /> instance in which the code that represents the <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.ServiceDescriptions" /> value is generated. </param>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescriptionImportWarnings" /> value that describes any error that occurred; or 0 if no error occurred.</returns>
		// Token: 0x060003AD RID: 941 RVA: 0x0000BE20 File Offset: 0x0000A020
		public ServiceDescriptionImportWarnings Import(CodeNamespace codeNamespace, CodeCompileUnit codeCompileUnit)
		{
			if (codeCompileUnit != null)
			{
				codeCompileUnit.ReferencedAssemblies.Add("System.dll");
				codeCompileUnit.ReferencedAssemblies.Add("System.Xml.dll");
				codeCompileUnit.ReferencedAssemblies.Add("System.Web.Services.dll");
				codeCompileUnit.ReferencedAssemblies.Add("System.EnterpriseServices.dll");
			}
			return this.Import(codeNamespace, new ImportContext(new CodeIdentifiers(), false), new Hashtable(), new StringCollection());
		}

		/// <summary>Compiles a collection of Web references to produce a client proxy or a server stub.</summary>
		/// <param name="webReferences">A <see cref="T:System.Web.Services.Description.WebReferenceCollection" /> of Web references to compile.</param>
		/// <param name="codeProvider">A <see cref="T:System.CodeDom.Compiler.CodeDomProvider" /> that specifies the code provider.</param>
		/// <param name="codeCompileUnit">A <see cref="T:System.CodeDom.CodeCompileUnit" /> that specifies the unit into which code is compiled.</param>
		/// <param name="options">A <see cref="T:System.Web.Services.Description.WebReferenceOptions" /> that specifies code generation options.</param>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> of compiler warnings.</returns>
		// Token: 0x060003AE RID: 942 RVA: 0x0000BE90 File Offset: 0x0000A090
		public static StringCollection GenerateWebReferences(WebReferenceCollection webReferences, CodeDomProvider codeProvider, CodeCompileUnit codeCompileUnit, WebReferenceOptions options)
		{
			if (codeCompileUnit != null)
			{
				codeCompileUnit.ReferencedAssemblies.Add("System.dll");
				codeCompileUnit.ReferencedAssemblies.Add("System.Xml.dll");
				codeCompileUnit.ReferencedAssemblies.Add("System.Web.Services.dll");
				codeCompileUnit.ReferencedAssemblies.Add("System.EnterpriseServices.dll");
			}
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			foreach (object obj in webReferences)
			{
				WebReference webReference = (WebReference)obj;
				ServiceDescriptionImporter serviceDescriptionImporter = new ServiceDescriptionImporter(codeCompileUnit);
				XmlSchemas xmlSchemas = new XmlSchemas();
				ServiceDescriptionCollection serviceDescriptionCollection = new ServiceDescriptionCollection();
				foreach (object obj2 in webReference.Documents)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
					ServiceDescriptionImporter.AddDocument((string)dictionaryEntry.Key, dictionaryEntry.Value, xmlSchemas, serviceDescriptionCollection, webReference.ValidationWarnings);
				}
				serviceDescriptionImporter.Schemas.Add(xmlSchemas);
				foreach (object obj3 in serviceDescriptionCollection)
				{
					ServiceDescription serviceDescription = (ServiceDescription)obj3;
					serviceDescriptionImporter.AddServiceDescription(serviceDescription, webReference.AppSettingUrlKey, webReference.AppSettingBaseUrl);
				}
				serviceDescriptionImporter.CodeGenerator = codeProvider;
				serviceDescriptionImporter.ProtocolName = webReference.ProtocolName;
				serviceDescriptionImporter.Style = options.Style;
				serviceDescriptionImporter.CodeGenerationOptions = options.CodeGenerationOptions;
				foreach (string text in options.SchemaImporterExtensions)
				{
					serviceDescriptionImporter.Extensions.Add(Type.GetType(text, true));
				}
				ImportContext importContext = ServiceDescriptionImporter.Context(webReference.ProxyCode, hashtable, options.Verbose);
				webReference.Warnings = serviceDescriptionImporter.Import(webReference.ProxyCode, importContext, hashtable2, webReference.ValidationWarnings);
				if (webReference.ValidationWarnings.Count != 0)
				{
					webReference.Warnings |= ServiceDescriptionImportWarnings.SchemaValidation;
				}
			}
			StringCollection stringCollection = new StringCollection();
			if (options.Verbose)
			{
				foreach (object obj4 in hashtable.Values)
				{
					ImportContext importContext2 = (ImportContext)obj4;
					foreach (string text2 in importContext2.Warnings)
					{
						stringCollection.Add(text2);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000C1F0 File Offset: 0x0000A3F0
		internal static ImportContext Context(CodeNamespace ns, Hashtable namespaces, bool verbose)
		{
			if (namespaces[ns.Name] == null)
			{
				namespaces[ns.Name] = new ImportContext(new CodeIdentifiers(), true);
			}
			return (ImportContext)namespaces[ns.Name];
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000C228 File Offset: 0x0000A428
		internal static void AddDocument(string path, object document, XmlSchemas schemas, ServiceDescriptionCollection descriptions, StringCollection warnings)
		{
			ServiceDescription serviceDescription = document as ServiceDescription;
			if (serviceDescription != null)
			{
				descriptions.Add(serviceDescription);
				return;
			}
			XmlSchema xmlSchema = document as XmlSchema;
			if (xmlSchema != null)
			{
				schemas.Add(xmlSchema);
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000C25C File Offset: 0x0000A45C
		private void FindUse(MessagePart part, out bool isEncoded, out bool isLiteral)
		{
			isEncoded = false;
			isLiteral = false;
			string name = part.Message.Name;
			Operation operation = null;
			ServiceDescription serviceDescription = part.Message.ServiceDescription;
			foreach (object obj in serviceDescription.PortTypes)
			{
				PortType portType = (PortType)obj;
				foreach (object obj2 in portType.Operations)
				{
					Operation operation2 = (Operation)obj2;
					foreach (object obj3 in operation2.Messages)
					{
						OperationMessage operationMessage = (OperationMessage)obj3;
						if (operationMessage.Message.Equals(new XmlQualifiedName(part.Message.Name, serviceDescription.TargetNamespace)))
						{
							operation = operation2;
							this.FindUse(operation, serviceDescription, name, ref isEncoded, ref isLiteral);
						}
					}
				}
			}
			if (operation == null)
			{
				this.FindUse(null, serviceDescription, name, ref isEncoded, ref isLiteral);
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000C3B0 File Offset: 0x0000A5B0
		private void FindUse(Operation operation, ServiceDescription description, string messageName, ref bool isEncoded, ref bool isLiteral)
		{
			string targetNamespace = description.TargetNamespace;
			foreach (object obj in description.Bindings)
			{
				Binding binding = (Binding)obj;
				if (operation == null || new XmlQualifiedName(operation.PortType.Name, targetNamespace).Equals(binding.Type))
				{
					foreach (object obj2 in binding.Operations)
					{
						OperationBinding operationBinding = (OperationBinding)obj2;
						if (operationBinding.Input != null)
						{
							foreach (object obj3 in operationBinding.Input.Extensions)
							{
								if (operation != null)
								{
									SoapBodyBinding soapBodyBinding = obj3 as SoapBodyBinding;
									if (soapBodyBinding != null && operation.IsBoundBy(operationBinding))
									{
										if (soapBodyBinding.Use == SoapBindingUse.Encoded)
										{
											isEncoded = true;
										}
										else if (soapBodyBinding.Use == SoapBindingUse.Literal)
										{
											isLiteral = true;
										}
									}
								}
								else
								{
									SoapHeaderBinding soapHeaderBinding = obj3 as SoapHeaderBinding;
									if (soapHeaderBinding != null && soapHeaderBinding.Message.Name == messageName)
									{
										if (soapHeaderBinding.Use == SoapBindingUse.Encoded)
										{
											isEncoded = true;
										}
										else if (soapHeaderBinding.Use == SoapBindingUse.Literal)
										{
											isLiteral = true;
										}
									}
								}
							}
						}
						if (operationBinding.Output != null)
						{
							foreach (object obj4 in operationBinding.Output.Extensions)
							{
								if (operation != null)
								{
									if (operation.IsBoundBy(operationBinding))
									{
										SoapBodyBinding soapBodyBinding2 = obj4 as SoapBodyBinding;
										if (soapBodyBinding2 != null)
										{
											if (soapBodyBinding2.Use == SoapBindingUse.Encoded)
											{
												isEncoded = true;
											}
											else if (soapBodyBinding2.Use == SoapBindingUse.Literal)
											{
												isLiteral = true;
											}
										}
										else if (obj4 is MimeXmlBinding)
										{
											isLiteral = true;
										}
									}
								}
								else
								{
									SoapHeaderBinding soapHeaderBinding2 = obj4 as SoapHeaderBinding;
									if (soapHeaderBinding2 != null && soapHeaderBinding2.Message.Name == messageName)
									{
										if (soapHeaderBinding2.Use == SoapBindingUse.Encoded)
										{
											isEncoded = true;
										}
										else if (soapHeaderBinding2.Use == SoapBindingUse.Literal)
										{
											isLiteral = true;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000C66C File Offset: 0x0000A86C
		private void AddImport(XmlSchema schema, Hashtable imports)
		{
			if (schema == null || imports[schema] != null)
			{
				return;
			}
			imports.Add(schema, schema);
			foreach (XmlSchemaObject xmlSchemaObject in schema.Includes)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)xmlSchemaObject;
				if (xmlSchemaExternal is XmlSchemaImport)
				{
					XmlSchemaImport xmlSchemaImport = (XmlSchemaImport)xmlSchemaExternal;
					foreach (object obj in this.allSchemas.GetSchemas(xmlSchemaImport.Namespace))
					{
						XmlSchema xmlSchema = (XmlSchema)obj;
						this.AddImport(xmlSchema, imports);
					}
				}
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000C740 File Offset: 0x0000A940
		private ServiceDescriptionImportWarnings Import(CodeNamespace codeNamespace, ImportContext importContext, Hashtable exportContext, StringCollection warnings)
		{
			this.allSchemas = new XmlSchemas();
			foreach (object obj in this.schemas)
			{
				XmlSchema xmlSchema = (XmlSchema)obj;
				this.allSchemas.Add(xmlSchema);
			}
			foreach (object obj2 in this.serviceDescriptions)
			{
				ServiceDescription serviceDescription = (ServiceDescription)obj2;
				foreach (object obj3 in serviceDescription.Types.Schemas)
				{
					XmlSchema xmlSchema2 = (XmlSchema)obj3;
					this.allSchemas.Add(xmlSchema2);
				}
			}
			Hashtable hashtable = new Hashtable();
			if (!this.allSchemas.Contains("http://schemas.xmlsoap.org/wsdl/"))
			{
				this.allSchemas.AddReference(ServiceDescription.Schema);
				hashtable[ServiceDescription.Schema] = ServiceDescription.Schema;
			}
			if (!this.allSchemas.Contains("http://schemas.xmlsoap.org/soap/encoding/"))
			{
				this.allSchemas.AddReference(ServiceDescription.SoapEncodingSchema);
				hashtable[ServiceDescription.SoapEncodingSchema] = ServiceDescription.SoapEncodingSchema;
			}
			this.allSchemas.Compile(null, false);
			foreach (object obj4 in this.serviceDescriptions)
			{
				ServiceDescription serviceDescription2 = (ServiceDescription)obj4;
				foreach (object obj5 in serviceDescription2.Messages)
				{
					Message message = (Message)obj5;
					foreach (object obj6 in message.Parts)
					{
						MessagePart messagePart = (MessagePart)obj6;
						bool flag;
						bool flag2;
						this.FindUse(messagePart, out flag, out flag2);
						if (messagePart.Element != null && !messagePart.Element.IsEmpty)
						{
							if (flag)
							{
								throw new InvalidOperationException(Res.GetString("CanTSpecifyElementOnEncodedMessagePartsPart", new object[] { messagePart.Name, message.Name }));
							}
							XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)this.allSchemas.Find(messagePart.Element, typeof(XmlSchemaElement));
							if (xmlSchemaElement != null)
							{
								ServiceDescriptionImporter.AddSchema(xmlSchemaElement.Parent as XmlSchema, flag, flag2, this.abstractSchemas, this.concreteSchemas, hashtable);
								if (xmlSchemaElement.SchemaTypeName != null && !xmlSchemaElement.SchemaTypeName.IsEmpty)
								{
									XmlSchemaType xmlSchemaType = (XmlSchemaType)this.allSchemas.Find(xmlSchemaElement.SchemaTypeName, typeof(XmlSchemaType));
									if (xmlSchemaType != null)
									{
										ServiceDescriptionImporter.AddSchema(xmlSchemaType.Parent as XmlSchema, flag, flag2, this.abstractSchemas, this.concreteSchemas, hashtable);
									}
								}
							}
						}
						if (messagePart.Type != null && !messagePart.Type.IsEmpty)
						{
							XmlSchemaType xmlSchemaType2 = (XmlSchemaType)this.allSchemas.Find(messagePart.Type, typeof(XmlSchemaType));
							if (xmlSchemaType2 != null)
							{
								ServiceDescriptionImporter.AddSchema(xmlSchemaType2.Parent as XmlSchema, flag, flag2, this.abstractSchemas, this.concreteSchemas, hashtable);
							}
						}
					}
				}
			}
			Hashtable hashtable2;
			foreach (XmlSchemas xmlSchemas in new XmlSchemas[] { this.abstractSchemas, this.concreteSchemas })
			{
				hashtable2 = new Hashtable();
				foreach (object obj7 in xmlSchemas)
				{
					XmlSchema xmlSchema3 = (XmlSchema)obj7;
					this.AddImport(xmlSchema3, hashtable2);
				}
				foreach (object obj8 in hashtable2.Keys)
				{
					XmlSchema xmlSchema4 = (XmlSchema)obj8;
					if (hashtable[xmlSchema4] == null && !xmlSchemas.Contains(xmlSchema4))
					{
						xmlSchemas.Add(xmlSchema4);
					}
				}
			}
			hashtable2 = new Hashtable();
			foreach (object obj9 in this.allSchemas)
			{
				XmlSchema xmlSchema5 = (XmlSchema)obj9;
				if (!this.abstractSchemas.Contains(xmlSchema5) && !this.concreteSchemas.Contains(xmlSchema5))
				{
					this.AddImport(xmlSchema5, hashtable2);
				}
			}
			foreach (object obj10 in hashtable2.Keys)
			{
				XmlSchema xmlSchema6 = (XmlSchema)obj10;
				if (hashtable[xmlSchema6] == null)
				{
					if (!this.abstractSchemas.Contains(xmlSchema6))
					{
						this.abstractSchemas.Add(xmlSchema6);
					}
					if (!this.concreteSchemas.Contains(xmlSchema6))
					{
						this.concreteSchemas.Add(xmlSchema6);
					}
				}
			}
			if (this.abstractSchemas.Count > 0)
			{
				foreach (object obj11 in hashtable.Values)
				{
					XmlSchema xmlSchema7 = (XmlSchema)obj11;
					this.abstractSchemas.AddReference(xmlSchema7);
				}
				StringCollection stringCollection = SchemaCompiler.Compile(this.abstractSchemas);
				foreach (string text in stringCollection)
				{
					warnings.Add(text);
				}
			}
			if (this.concreteSchemas.Count > 0)
			{
				foreach (object obj12 in hashtable.Values)
				{
					XmlSchema xmlSchema8 = (XmlSchema)obj12;
					this.concreteSchemas.AddReference(xmlSchema8);
				}
				StringCollection stringCollection2 = SchemaCompiler.Compile(this.concreteSchemas);
				foreach (string text2 in stringCollection2)
				{
					warnings.Add(text2);
				}
			}
			if (this.ProtocolName.Length > 0)
			{
				ProtocolImporter protocolImporter = this.FindImporterByName(this.ProtocolName);
				if (protocolImporter.GenerateCode(codeNamespace, importContext, exportContext))
				{
					return protocolImporter.Warnings;
				}
			}
			else
			{
				for (int j = 0; j < this.importers.Length; j++)
				{
					ProtocolImporter protocolImporter2 = this.importers[j];
					if (protocolImporter2.GenerateCode(codeNamespace, importContext, exportContext))
					{
						return protocolImporter2.Warnings;
					}
				}
			}
			return ServiceDescriptionImportWarnings.NoCodeGenerated;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		private static void AddSchema(XmlSchema schema, bool isEncoded, bool isLiteral, XmlSchemas abstractSchemas, XmlSchemas concreteSchemas, Hashtable references)
		{
			if (schema != null)
			{
				if (isEncoded && !abstractSchemas.Contains(schema))
				{
					if (references.Contains(schema))
					{
						abstractSchemas.AddReference(schema);
					}
					else
					{
						abstractSchemas.Add(schema);
					}
				}
				if (isLiteral && !concreteSchemas.Contains(schema))
				{
					if (references.Contains(schema))
					{
						concreteSchemas.AddReference(schema);
						return;
					}
					concreteSchemas.Add(schema);
				}
			}
		}

		// Token: 0x04000302 RID: 770
		private ServiceDescriptionImportStyle style;

		// Token: 0x04000303 RID: 771
		private ServiceDescriptionCollection serviceDescriptions = new ServiceDescriptionCollection();

		// Token: 0x04000304 RID: 772
		private XmlSchemas schemas = new XmlSchemas();

		// Token: 0x04000305 RID: 773
		private XmlSchemas allSchemas = new XmlSchemas();

		// Token: 0x04000306 RID: 774
		private string protocolName;

		// Token: 0x04000307 RID: 775
		private CodeGenerationOptions options = CodeGenerationOptions.GenerateOldAsync;

		// Token: 0x04000308 RID: 776
		private CodeCompileUnit codeCompileUnit;

		// Token: 0x04000309 RID: 777
		private CodeDomProvider codeProvider;

		// Token: 0x0400030A RID: 778
		private ProtocolImporter[] importers;

		// Token: 0x0400030B RID: 779
		private XmlSchemas abstractSchemas = new XmlSchemas();

		// Token: 0x0400030C RID: 780
		private XmlSchemas concreteSchemas = new XmlSchemas();

		// Token: 0x0400030D RID: 781
		private List<Type> extensions;
	}
}
