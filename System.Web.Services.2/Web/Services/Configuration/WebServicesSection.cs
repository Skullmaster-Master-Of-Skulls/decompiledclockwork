using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Description;
using System.Web.Services.Discovery;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace System.Web.Services.Configuration
{
	/// <summary>Represents the <see langword="webServices" /> element in the configuration file. This element controls the settings of XML Web services.</summary>
	// Token: 0x0200001F RID: 31
	public sealed class WebServicesSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.WebServicesSection" /> class.</summary>
		// Token: 0x060000A7 RID: 167 RVA: 0x00003524 File Offset: 0x00001724
		public WebServicesSection()
		{
			this.properties.Add(this.conformanceWarnings);
			this.properties.Add(this.protocols);
			this.properties.Add(this.serviceDescriptionFormatExtensionTypes);
			this.properties.Add(this.soapEnvelopeProcessing);
			this.properties.Add(this.soapExtensionImporterTypes);
			this.properties.Add(this.soapExtensionReflectorTypes);
			this.properties.Add(this.soapExtensionTypes);
			this.properties.Add(this.soapTransportImporterTypes);
			this.properties.Add(this.wsdlHelpGenerator);
			this.properties.Add(this.soapServerProtocolFactoryType);
			this.properties.Add(this.diagnostics);
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000394C File Offset: 0x00001B4C
		private static object ClassSyncObject
		{
			get
			{
				if (WebServicesSection.classSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref WebServicesSection.classSyncObject, obj, null);
				}
				return WebServicesSection.classSyncObject;
			}
		}

		/// <summary>Gets the collection of conformance warnings for the Web Service. This property corresponds to the <see langword="configurationWarnings" /> element in the configuration file.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.WsiProfilesElementCollection" /> object that represents the collection of conformance warnings for the Web Service.</returns>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003978 File Offset: 0x00001B78
		[ConfigurationProperty("conformanceWarnings")]
		public WsiProfilesElementCollection ConformanceWarnings
		{
			get
			{
				return (WsiProfilesElementCollection)base[this.conformanceWarnings];
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000398C File Offset: 0x00001B8C
		internal WsiProfiles EnabledConformanceWarnings
		{
			get
			{
				WsiProfiles wsiProfiles = WsiProfiles.None;
				foreach (object obj in this.ConformanceWarnings)
				{
					WsiProfilesElement wsiProfilesElement = (WsiProfilesElement)obj;
					wsiProfiles |= wsiProfilesElement.Name;
				}
				return wsiProfiles;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Configuration.WebServicesSection" /> object that represents the current section.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.WebServicesSection" /> object.</returns>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000039EC File Offset: 0x00001BEC
		public static WebServicesSection Current
		{
			get
			{
				WebServicesSection webServicesSection = null;
				if (Thread.GetDomain().GetData(".appDomain") != null)
				{
					webServicesSection = WebServicesSection.GetConfigFromHttpContext();
				}
				if (webServicesSection == null)
				{
					webServicesSection = (WebServicesSection)PrivilegedConfigurationManager.GetSection("system.web/webServices");
				}
				return webServicesSection;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003A28 File Offset: 0x00001C28
		[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static WebServicesSection GetConfigFromHttpContext()
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				return (WebServicesSection)httpContext.GetSection("system.web/webServices");
			}
			return null;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00003A58 File Offset: 0x00001C58
		internal XmlSerializer DiscoveryDocumentSerializer
		{
			get
			{
				if (this.discoveryDocumentSerializer == null)
				{
					object obj = WebServicesSection.ClassSyncObject;
					lock (obj)
					{
						if (this.discoveryDocumentSerializer == null)
						{
							XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
							XmlAttributes xmlAttributes = new XmlAttributes();
							foreach (Type type in this.DiscoveryReferenceTypes)
							{
								object[] customAttributes = type.GetCustomAttributes(typeof(XmlRootAttribute), false);
								if (customAttributes.Length == 0)
								{
									throw new InvalidOperationException(Res.GetString("WebMissingCustomAttribute", new object[] { type.FullName, "XmlRoot" }));
								}
								string elementName = ((XmlRootAttribute)customAttributes[0]).ElementName;
								string @namespace = ((XmlRootAttribute)customAttributes[0]).Namespace;
								XmlElementAttribute xmlElementAttribute = new XmlElementAttribute(elementName, type);
								xmlElementAttribute.Namespace = @namespace;
								xmlAttributes.XmlElements.Add(xmlElementAttribute);
							}
							xmlAttributeOverrides.Add(typeof(DiscoveryDocument), "References", xmlAttributes);
							this.discoveryDocumentSerializer = new DiscoveryDocumentSerializer();
						}
					}
				}
				return this.discoveryDocumentSerializer;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00003B88 File Offset: 0x00001D88
		internal Type[] DiscoveryReferenceTypes
		{
			get
			{
				return this.discoveryReferenceTypes;
			}
		}

		/// <summary>Gets one of the <see cref="T:System.Web.Services.Configuration.WebServiceProtocols" /> values that indicates the Web service protocol.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Configuration.WebServiceProtocols" /> values.</returns>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003B90 File Offset: 0x00001D90
		public WebServiceProtocols EnabledProtocols
		{
			get
			{
				if (this.enabledProtocols == WebServiceProtocols.Unknown)
				{
					object obj = WebServicesSection.ClassSyncObject;
					lock (obj)
					{
						if (this.enabledProtocols == WebServiceProtocols.Unknown)
						{
							WebServiceProtocols webServiceProtocols = WebServiceProtocols.Unknown;
							foreach (object obj2 in this.Protocols)
							{
								ProtocolElement protocolElement = (ProtocolElement)obj2;
								webServiceProtocols |= protocolElement.Name;
							}
							this.enabledProtocols = webServiceProtocols;
						}
					}
				}
				return this.enabledProtocols;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003C38 File Offset: 0x00001E38
		internal Type[] GetAllFormatExtensionTypes()
		{
			if (this.ServiceDescriptionFormatExtensionTypes.Count == 0)
			{
				return this.defaultFormatTypes;
			}
			Type[] array = new Type[this.defaultFormatTypes.Length + this.ServiceDescriptionFormatExtensionTypes.Count];
			Array.Copy(this.defaultFormatTypes, array, this.defaultFormatTypes.Length);
			for (int i = 0; i < this.ServiceDescriptionFormatExtensionTypes.Count; i++)
			{
				array[i + this.defaultFormatTypes.Length] = this.ServiceDescriptionFormatExtensionTypes[i].Type;
			}
			return array;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003CBC File Offset: 0x00001EBC
		private static XmlFormatExtensionPointAttribute GetExtensionPointAttribute(Type type)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(XmlFormatExtensionPointAttribute), false);
			if (customAttributes.Length == 0)
			{
				throw new ArgumentException(Res.GetString("TheSyntaxOfTypeMayNotBeExtended1", new object[] { type.FullName }), "type");
			}
			return (XmlFormatExtensionPointAttribute)customAttributes[0];
		}

		/// <summary>Retrieves the specified configuration section.</summary>
		/// <param name="config">A <see cref="T:System.Configuration.Configuration" /> object that represents the section to be retrieved.</param>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.WebServicesSection" /> object that represents the section being retrieved.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="config" /> is <see langword="null" />.</exception>
		// Token: 0x060000B2 RID: 178 RVA: 0x00003D0B File Offset: 0x00001F0B
		[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
		public static WebServicesSection GetSection(Configuration config)
		{
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			return (WebServicesSection)config.GetSection("system.web/webServices");
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003D2C File Offset: 0x00001F2C
		protected override void InitializeDefault()
		{
			this.ConformanceWarnings.SetDefaults();
			this.Protocols.SetDefaults();
			if (Thread.GetDomain().GetData(".appDomain") != null)
			{
				this.WsdlHelpGenerator.SetDefaults();
			}
			this.SoapServerProtocolFactoryType.Type = typeof(SoapServerProtocolFactory);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003D80 File Offset: 0x00001F80
		internal static void LoadXmlFormatExtensions(Type[] extensionTypes, XmlAttributeOverrides overrides, XmlSerializerNamespaces namespaces)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add(typeof(ServiceDescription), new XmlAttributes());
			hashtable.Add(typeof(Import), new XmlAttributes());
			hashtable.Add(typeof(Port), new XmlAttributes());
			hashtable.Add(typeof(Service), new XmlAttributes());
			hashtable.Add(typeof(FaultBinding), new XmlAttributes());
			hashtable.Add(typeof(InputBinding), new XmlAttributes());
			hashtable.Add(typeof(OutputBinding), new XmlAttributes());
			hashtable.Add(typeof(OperationBinding), new XmlAttributes());
			hashtable.Add(typeof(Binding), new XmlAttributes());
			hashtable.Add(typeof(OperationFault), new XmlAttributes());
			hashtable.Add(typeof(OperationInput), new XmlAttributes());
			hashtable.Add(typeof(OperationOutput), new XmlAttributes());
			hashtable.Add(typeof(Operation), new XmlAttributes());
			hashtable.Add(typeof(PortType), new XmlAttributes());
			hashtable.Add(typeof(Message), new XmlAttributes());
			hashtable.Add(typeof(MessagePart), new XmlAttributes());
			hashtable.Add(typeof(Types), new XmlAttributes());
			Hashtable hashtable2 = new Hashtable();
			foreach (Type type in extensionTypes)
			{
				if (hashtable2[type] == null)
				{
					hashtable2.Add(type, type);
					object[] array = type.GetCustomAttributes(typeof(XmlFormatExtensionAttribute), false);
					if (array.Length == 0)
					{
						throw new ArgumentException(Res.GetString("RequiredXmlFormatExtensionAttributeIsMissing1", new object[] { type.FullName }), "extensionTypes");
					}
					XmlFormatExtensionAttribute xmlFormatExtensionAttribute = (XmlFormatExtensionAttribute)array[0];
					foreach (Type type2 in xmlFormatExtensionAttribute.ExtensionPoints)
					{
						XmlAttributes xmlAttributes = (XmlAttributes)hashtable[type2];
						if (xmlAttributes == null)
						{
							xmlAttributes = new XmlAttributes();
							hashtable.Add(type2, xmlAttributes);
						}
						XmlElementAttribute xmlElementAttribute = new XmlElementAttribute(xmlFormatExtensionAttribute.ElementName, type);
						xmlElementAttribute.Namespace = xmlFormatExtensionAttribute.Namespace;
						xmlAttributes.XmlElements.Add(xmlElementAttribute);
					}
					array = type.GetCustomAttributes(typeof(XmlFormatExtensionPrefixAttribute), false);
					string[] array2 = new string[array.Length];
					Hashtable hashtable3 = new Hashtable();
					for (int k = 0; k < array.Length; k++)
					{
						XmlFormatExtensionPrefixAttribute xmlFormatExtensionPrefixAttribute = (XmlFormatExtensionPrefixAttribute)array[k];
						array2[k] = xmlFormatExtensionPrefixAttribute.Prefix;
						hashtable3.Add(xmlFormatExtensionPrefixAttribute.Prefix, xmlFormatExtensionPrefixAttribute.Namespace);
					}
					Array.Sort(array2, InvariantComparer.Default);
					for (int l = 0; l < array2.Length; l++)
					{
						namespaces.Add(array2[l], (string)hashtable3[array2[l]]);
					}
				}
			}
			foreach (object obj in hashtable.Keys)
			{
				Type type3 = (Type)obj;
				XmlFormatExtensionPointAttribute extensionPointAttribute = WebServicesSection.GetExtensionPointAttribute(type3);
				XmlAttributes xmlAttributes2 = (XmlAttributes)hashtable[type3];
				if (extensionPointAttribute.AllowElements)
				{
					xmlAttributes2.XmlAnyElements.Add(new XmlAnyElementAttribute());
				}
				overrides.Add(type3, extensionPointAttribute.MemberName, xmlAttributes2);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004120 File Offset: 0x00002320
		internal Type[] MimeImporterTypes
		{
			get
			{
				return this.mimeImporterTypes;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004128 File Offset: 0x00002328
		internal Type[] MimeReflectorTypes
		{
			get
			{
				return this.mimeReflectorTypes;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004130 File Offset: 0x00002330
		internal Type[] ParameterReaderTypes
		{
			get
			{
				return this.parameterReaderTypes;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004138 File Offset: 0x00002338
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004140 File Offset: 0x00002340
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00004204 File Offset: 0x00002404
		internal Type[] ProtocolImporterTypes
		{
			get
			{
				if (this.protocolImporterTypes.Length == 0)
				{
					object obj = WebServicesSection.ClassSyncObject;
					lock (obj)
					{
						if (this.protocolImporterTypes.Length == 0)
						{
							WebServiceProtocols webServiceProtocols = this.EnabledProtocols;
							List<Type> list = new List<Type>();
							if ((webServiceProtocols & WebServiceProtocols.HttpSoap) != WebServiceProtocols.Unknown)
							{
								list.Add(typeof(SoapProtocolImporter));
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpSoap12) != WebServiceProtocols.Unknown)
							{
								list.Add(typeof(Soap12ProtocolImporter));
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpGet) != WebServiceProtocols.Unknown)
							{
								list.Add(typeof(HttpGetProtocolImporter));
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpPost) != WebServiceProtocols.Unknown)
							{
								list.Add(typeof(HttpPostProtocolImporter));
							}
							this.protocolImporterTypes = list.ToArray();
						}
					}
				}
				return this.protocolImporterTypes;
			}
			set
			{
				this.protocolImporterTypes = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004210 File Offset: 0x00002410
		// (set) Token: 0x060000BC RID: 188 RVA: 0x000042D4 File Offset: 0x000024D4
		internal Type[] ProtocolReflectorTypes
		{
			get
			{
				if (this.protocolReflectorTypes.Length == 0)
				{
					object obj = WebServicesSection.ClassSyncObject;
					lock (obj)
					{
						if (this.protocolReflectorTypes.Length == 0)
						{
							WebServiceProtocols webServiceProtocols = this.EnabledProtocols;
							List<Type> list = new List<Type>();
							if ((webServiceProtocols & WebServiceProtocols.HttpSoap) != WebServiceProtocols.Unknown)
							{
								list.Add(typeof(SoapProtocolReflector));
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpSoap12) != WebServiceProtocols.Unknown)
							{
								list.Add(typeof(Soap12ProtocolReflector));
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpGet) != WebServiceProtocols.Unknown)
							{
								list.Add(typeof(HttpGetProtocolReflector));
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpPost) != WebServiceProtocols.Unknown)
							{
								list.Add(typeof(HttpPostProtocolReflector));
							}
							this.protocolReflectorTypes = list.ToArray();
						}
					}
				}
				return this.protocolReflectorTypes;
			}
			set
			{
				this.protocolReflectorTypes = value;
			}
		}

		/// <summary>Gets the transmission protocol that is used to decrypt data sent from a client browser in an HTTP request.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.WebServiceProtocols" /> object that represents the transmission protocol that is used to decrypt data sent from a client browser in an HTTP request.</returns>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000042DD File Offset: 0x000024DD
		[ConfigurationProperty("protocols")]
		public ProtocolElementCollection Protocols
		{
			get
			{
				return (ProtocolElementCollection)base[this.protocols];
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Configuration.SoapEnvelopeProcessingElement" /> for the <see cref="T:System.Web.Services.Configuration.WebServicesSection" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.SoapEnvelopeProcessingElement" /> for the current configuration file.</returns>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000042F0 File Offset: 0x000024F0
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00004303 File Offset: 0x00002503
		[ConfigurationProperty("soapEnvelopeProcessing")]
		public SoapEnvelopeProcessingElement SoapEnvelopeProcessing
		{
			get
			{
				return (SoapEnvelopeProcessingElement)base[this.soapEnvelopeProcessing];
			}
			set
			{
				base[this.soapEnvelopeProcessing] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Configuration.DiagnosticsElement" /> for the <see cref="T:System.Web.Services.Configuration.WebServicesSection" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.DiagnosticsElement" /> for the current configuration file.</returns>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00004312 File Offset: 0x00002512
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00004325 File Offset: 0x00002525
		public DiagnosticsElement Diagnostics
		{
			get
			{
				return (DiagnosticsElement)base[this.diagnostics];
			}
			set
			{
				base[this.diagnostics] = value;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004334 File Offset: 0x00002534
		protected override void Reset(ConfigurationElement parentElement)
		{
			this.serverProtocolFactories = null;
			this.enabledProtocols = WebServiceProtocols.Unknown;
			if (parentElement != null)
			{
				WebServicesSection webServicesSection = (WebServicesSection)parentElement;
				this.discoveryDocumentSerializer = webServicesSection.discoveryDocumentSerializer;
			}
			base.Reset(parentElement);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000436C File Offset: 0x0000256C
		internal Type[] ReturnWriterTypes
		{
			get
			{
				return this.returnWriterTypes;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004374 File Offset: 0x00002574
		internal ServerProtocolFactory[] ServerProtocolFactories
		{
			get
			{
				if (this.serverProtocolFactories == null)
				{
					object obj = WebServicesSection.ClassSyncObject;
					lock (obj)
					{
						if (this.serverProtocolFactories == null)
						{
							WebServiceProtocols webServiceProtocols = this.EnabledProtocols;
							List<ServerProtocolFactory> list = new List<ServerProtocolFactory>();
							if ((webServiceProtocols & WebServiceProtocols.AnyHttpSoap) != WebServiceProtocols.Unknown)
							{
								list.Add((ServerProtocolFactory)Activator.CreateInstance(this.SoapServerProtocolFactory));
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpPost) != WebServiceProtocols.Unknown)
							{
								list.Add(new HttpPostServerProtocolFactory());
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpPostLocalhost) != WebServiceProtocols.Unknown)
							{
								list.Add(new HttpPostLocalhostServerProtocolFactory());
							}
							if ((webServiceProtocols & WebServiceProtocols.HttpGet) != WebServiceProtocols.Unknown)
							{
								list.Add(new HttpGetServerProtocolFactory());
							}
							if ((webServiceProtocols & WebServiceProtocols.Documentation) != WebServiceProtocols.Unknown)
							{
								list.Add(new DiscoveryServerProtocolFactory());
								list.Add(new DocumentationServerProtocolFactory());
							}
							this.serverProtocolFactories = list.ToArray();
						}
					}
				}
				return this.serverProtocolFactories;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000444C File Offset: 0x0000264C
		internal bool ServiceDescriptionExtended
		{
			get
			{
				return this.ServiceDescriptionFormatExtensionTypes.Count > 0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Configuration.TypeElementCollection" /> that specifies the service description format extension to run within the scope of the configuration file.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.TypeElementCollection" /> that specifies the service description format extension to run within the scope of the configuration file.</returns>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000445C File Offset: 0x0000265C
		[ConfigurationProperty("serviceDescriptionFormatExtensionTypes")]
		public TypeElementCollection ServiceDescriptionFormatExtensionTypes
		{
			get
			{
				return (TypeElementCollection)base[this.serviceDescriptionFormatExtensionTypes];
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Configuration.TypeElementCollection" /> that specifies the SOAP extensions to run when a service description for an XML Web service within the scope of the configuration file is accessed.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.TypeElementCollection" /> that specifies the SOAP extensions to run when a service description for an XML Web service within the scope of the configuration file is accessed.</returns>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000446F File Offset: 0x0000266F
		[ConfigurationProperty("soapExtensionImporterTypes")]
		public TypeElementCollection SoapExtensionImporterTypes
		{
			get
			{
				return (TypeElementCollection)base[this.soapExtensionImporterTypes];
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Configuration.TypeElementCollection" /> that specifies the SOAP extensions to run when a service description is generated for all XML Web services within the scope of the configuration file.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.TypeElementCollection" /> that specifies the SOAP extensions to run when a service description is generated for all XML Web services within the scope of the configuration file.</returns>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004482 File Offset: 0x00002682
		[ConfigurationProperty("soapExtensionReflectorTypes")]
		public TypeElementCollection SoapExtensionReflectorTypes
		{
			get
			{
				return (TypeElementCollection)base[this.soapExtensionReflectorTypes];
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Configuration.SoapExtensionTypeElementCollection" /> that specifies the SOAP extensions to run with all XML Web services within the scope of the configuration file.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.SoapExtensionTypeElementCollection" /> that specifies the SOAP extensions to run with all XML Web services within the scope of the configuration file.</returns>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00004495 File Offset: 0x00002695
		[ConfigurationProperty("soapExtensionTypes")]
		public SoapExtensionTypeElementCollection SoapExtensionTypes
		{
			get
			{
				return (SoapExtensionTypeElementCollection)base[this.soapExtensionTypes];
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Configuration.TypeElement" /> object that corresponds to the protocol used to call the Web service.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.TypeElement" /> object that corresponds to the protocol used to call the Web service.</returns>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000044A8 File Offset: 0x000026A8
		[ConfigurationProperty("soapServerProtocolFactory")]
		public TypeElement SoapServerProtocolFactoryType
		{
			get
			{
				return (TypeElement)base[this.soapServerProtocolFactoryType];
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000044BC File Offset: 0x000026BC
		internal Type SoapServerProtocolFactory
		{
			get
			{
				if (this.soapServerProtocolFactory == null)
				{
					object obj = WebServicesSection.ClassSyncObject;
					lock (obj)
					{
						if (this.soapServerProtocolFactory == null)
						{
							this.soapServerProtocolFactory = this.SoapServerProtocolFactoryType.Type;
						}
					}
				}
				return this.soapServerProtocolFactory;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Configuration.TypeElementCollection" /> object that represents the SoapTransportImporterTypes configuration element.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.TypeElementCollection" /> object that represents the <see langword="SoapTransportImporterTypes" /> configuration element.</returns>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004528 File Offset: 0x00002728
		[ConfigurationProperty("soapTransportImporterTypes")]
		public TypeElementCollection SoapTransportImporterTypes
		{
			get
			{
				return (TypeElementCollection)base[this.soapTransportImporterTypes];
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000CD RID: 205 RVA: 0x0000453C File Offset: 0x0000273C
		internal Type[] SoapTransportImporters
		{
			get
			{
				Type[] array = new Type[1 + this.SoapTransportImporterTypes.Count];
				array[0] = typeof(SoapHttpTransportImporter);
				for (int i = 0; i < this.SoapTransportImporterTypes.Count; i++)
				{
					array[i + 1] = this.SoapTransportImporterTypes[i].Type;
				}
				return array;
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004598 File Offset: 0x00002798
		private void TurnOnGetAndPost()
		{
			bool flag = (this.EnabledProtocols & WebServiceProtocols.HttpPost) == WebServiceProtocols.Unknown;
			bool flag2 = (this.EnabledProtocols & WebServiceProtocols.HttpGet) == WebServiceProtocols.Unknown;
			if (!flag2 && !flag)
			{
				return;
			}
			ArrayList arrayList = new ArrayList(this.ProtocolImporterTypes);
			ArrayList arrayList2 = new ArrayList(this.ProtocolReflectorTypes);
			if (flag)
			{
				arrayList.Add(typeof(HttpPostProtocolImporter));
				arrayList2.Add(typeof(HttpPostProtocolReflector));
			}
			if (flag2)
			{
				arrayList.Add(typeof(HttpGetProtocolImporter));
				arrayList2.Add(typeof(HttpGetProtocolReflector));
			}
			this.ProtocolImporterTypes = (Type[])arrayList.ToArray(typeof(Type));
			this.ProtocolReflectorTypes = (Type[])arrayList2.ToArray(typeof(Type));
			this.enabledProtocols |= WebServiceProtocols.HttpGet | WebServiceProtocols.HttpPost;
		}

		/// <summary>Gets the Web service Help page (an .aspx file) that is displayed to a browser when the browser navigates directly to an ASMX page.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.WsdlHelpGeneratorElement" /> object that specifies the XML Web service Help page (an .aspx file) that is displayed to a browser when the browser navigates directly to an ASMX XML Web service page.</returns>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0000466A File Offset: 0x0000286A
		[ConfigurationProperty("wsdlHelpGenerator")]
		public WsdlHelpGeneratorElement WsdlHelpGenerator
		{
			get
			{
				return (WsdlHelpGeneratorElement)base[this.wsdlHelpGenerator];
			}
		}

		// Token: 0x0400020D RID: 525
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400020E RID: 526
		private static object classSyncObject;

		// Token: 0x0400020F RID: 527
		private const string SectionName = "system.web/webServices";

		// Token: 0x04000210 RID: 528
		private readonly ConfigurationProperty conformanceWarnings = new ConfigurationProperty("conformanceWarnings", typeof(WsiProfilesElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000211 RID: 529
		private readonly ConfigurationProperty protocols = new ConfigurationProperty("protocols", typeof(ProtocolElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000212 RID: 530
		private readonly ConfigurationProperty serviceDescriptionFormatExtensionTypes = new ConfigurationProperty("serviceDescriptionFormatExtensionTypes", typeof(TypeElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000213 RID: 531
		private readonly ConfigurationProperty soapEnvelopeProcessing = new ConfigurationProperty("soapEnvelopeProcessing", typeof(SoapEnvelopeProcessingElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000214 RID: 532
		private readonly ConfigurationProperty soapExtensionImporterTypes = new ConfigurationProperty("soapExtensionImporterTypes", typeof(TypeElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000215 RID: 533
		private readonly ConfigurationProperty soapExtensionReflectorTypes = new ConfigurationProperty("soapExtensionReflectorTypes", typeof(TypeElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000216 RID: 534
		private readonly ConfigurationProperty soapExtensionTypes = new ConfigurationProperty("soapExtensionTypes", typeof(SoapExtensionTypeElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000217 RID: 535
		private readonly ConfigurationProperty soapTransportImporterTypes = new ConfigurationProperty("soapTransportImporterTypes", typeof(TypeElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000218 RID: 536
		private readonly ConfigurationProperty wsdlHelpGenerator = new ConfigurationProperty("wsdlHelpGenerator", typeof(WsdlHelpGeneratorElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000219 RID: 537
		private readonly ConfigurationProperty soapServerProtocolFactoryType = new ConfigurationProperty("soapServerProtocolFactory", typeof(TypeElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400021A RID: 538
		private readonly ConfigurationProperty diagnostics = new ConfigurationProperty("diagnostics", typeof(DiagnosticsElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400021B RID: 539
		private Type[] defaultFormatTypes = new Type[]
		{
			typeof(HttpAddressBinding),
			typeof(HttpBinding),
			typeof(HttpOperationBinding),
			typeof(HttpUrlEncodedBinding),
			typeof(HttpUrlReplacementBinding),
			typeof(MimeContentBinding),
			typeof(MimeXmlBinding),
			typeof(MimeMultipartRelatedBinding),
			typeof(MimeTextBinding),
			typeof(global::System.Web.Services.Description.SoapBinding),
			typeof(SoapOperationBinding),
			typeof(SoapBodyBinding),
			typeof(SoapFaultBinding),
			typeof(SoapHeaderBinding),
			typeof(SoapAddressBinding),
			typeof(Soap12Binding),
			typeof(Soap12OperationBinding),
			typeof(Soap12BodyBinding),
			typeof(Soap12FaultBinding),
			typeof(Soap12HeaderBinding),
			typeof(Soap12AddressBinding)
		};

		// Token: 0x0400021C RID: 540
		private Type[] discoveryReferenceTypes = new Type[]
		{
			typeof(DiscoveryDocumentReference),
			typeof(ContractReference),
			typeof(SchemaReference),
			typeof(global::System.Web.Services.Discovery.SoapBinding)
		};

		// Token: 0x0400021D RID: 541
		private XmlSerializer discoveryDocumentSerializer;

		// Token: 0x0400021E RID: 542
		private WebServiceProtocols enabledProtocols;

		// Token: 0x0400021F RID: 543
		private Type[] mimeImporterTypes = new Type[]
		{
			typeof(MimeXmlImporter),
			typeof(MimeFormImporter),
			typeof(MimeTextImporter)
		};

		// Token: 0x04000220 RID: 544
		private Type[] mimeReflectorTypes = new Type[]
		{
			typeof(MimeXmlReflector),
			typeof(MimeFormReflector)
		};

		// Token: 0x04000221 RID: 545
		private Type[] parameterReaderTypes = new Type[]
		{
			typeof(UrlParameterReader),
			typeof(HtmlFormParameterReader)
		};

		// Token: 0x04000222 RID: 546
		private Type[] protocolImporterTypes = new Type[0];

		// Token: 0x04000223 RID: 547
		private Type[] protocolReflectorTypes = new Type[0];

		// Token: 0x04000224 RID: 548
		private Type[] returnWriterTypes = new Type[] { typeof(XmlReturnWriter) };

		// Token: 0x04000225 RID: 549
		private ServerProtocolFactory[] serverProtocolFactories;

		// Token: 0x04000226 RID: 550
		private Type soapServerProtocolFactory;
	}
}
