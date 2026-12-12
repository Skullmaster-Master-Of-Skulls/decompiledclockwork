using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.Services.Configuration;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Provides a managed way of dynamically viewing, creating or invoking types supported by an XML Web service.</summary>
	// Token: 0x0200007A RID: 122
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class ServiceDescriptionReflector
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000D014 File Offset: 0x0000B214
		internal List<Action<Uri>> UriFixups
		{
			get
			{
				return this.uriFixups;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.Services.Description.ServiceDescriptionCollection" /> associated with the XML Web service.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.Services.Description.ServiceDescriptionCollection" /> associated with the XML Web service.</returns>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000D01C File Offset: 0x0000B21C
		public ServiceDescriptionCollection ServiceDescriptions
		{
			get
			{
				return this.descriptions;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Xml.Serialization.XmlSchemas" /> associated with the XML Web service.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlSchemas" /> collection.</returns>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000D024 File Offset: 0x0000B224
		public XmlSchemas Schemas
		{
			get
			{
				return this.schemas;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000D02C File Offset: 0x0000B22C
		internal ServiceDescriptionCollection ServiceDescriptionsWithPost
		{
			get
			{
				return this.descriptionsWithPost;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000D034 File Offset: 0x0000B234
		internal XmlSchemas SchemasWithPost
		{
			get
			{
				return this.schemasWithPost;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000D03C File Offset: 0x0000B23C
		internal ServiceDescription ServiceDescription
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000D044 File Offset: 0x0000B244
		internal Service Service
		{
			get
			{
				return this.service;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0000D04C File Offset: 0x0000B24C
		internal Type ServiceType
		{
			get
			{
				return this.serviceType;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0000D054 File Offset: 0x0000B254
		internal LogicalMethodInfo[] Methods
		{
			get
			{
				return this.methods;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0000D05C File Offset: 0x0000B25C
		internal string ServiceUrl
		{
			get
			{
				return this.serviceUrl;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000D064 File Offset: 0x0000B264
		internal XmlSchemaExporter SchemaExporter
		{
			get
			{
				return this.exporter;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0000D06C File Offset: 0x0000B26C
		internal XmlReflectionImporter ReflectionImporter
		{
			get
			{
				return this.importer;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000D074 File Offset: 0x0000B274
		internal WebServiceAttribute ServiceAttribute
		{
			get
			{
				return this.serviceAttr;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x0000D07C File Offset: 0x0000B27C
		internal Hashtable ReflectionContext
		{
			get
			{
				if (this.reflectionContext == null)
				{
					this.reflectionContext = new Hashtable();
				}
				return this.reflectionContext;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Description.ServiceDescriptionReflector" /> class.</summary>
		// Token: 0x060003C4 RID: 964 RVA: 0x0000D098 File Offset: 0x0000B298
		public ServiceDescriptionReflector()
		{
			Type[] protocolReflectorTypes = WebServicesSection.Current.ProtocolReflectorTypes;
			this.reflectors = new ProtocolReflector[protocolReflectorTypes.Length];
			for (int i = 0; i < this.reflectors.Length; i++)
			{
				ProtocolReflector protocolReflector = (ProtocolReflector)Activator.CreateInstance(protocolReflectorTypes[i]);
				protocolReflector.Initialize(this);
				this.reflectors[i] = protocolReflector;
			}
			WebServiceProtocols enabledProtocols = WebServicesSection.Current.EnabledProtocols;
			if ((enabledProtocols & WebServiceProtocols.HttpPost) == WebServiceProtocols.Unknown && (enabledProtocols & WebServiceProtocols.HttpPostLocalhost) != WebServiceProtocols.Unknown)
			{
				this.reflectorsWithPost = new ProtocolReflector[this.reflectors.Length + 1];
				for (int j = 0; j < this.reflectorsWithPost.Length - 1; j++)
				{
					ProtocolReflector protocolReflector2 = (ProtocolReflector)Activator.CreateInstance(protocolReflectorTypes[j]);
					protocolReflector2.Initialize(this);
					this.reflectorsWithPost[j] = protocolReflector2;
				}
				ProtocolReflector protocolReflector3 = new HttpPostProtocolReflector();
				protocolReflector3.Initialize(this);
				this.reflectorsWithPost[this.reflectorsWithPost.Length - 1] = protocolReflector3;
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000D194 File Offset: 0x0000B394
		internal ServiceDescriptionReflector(List<Action<Uri>> uriFixups)
			: this()
		{
			this.uriFixups = uriFixups;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000D1A4 File Offset: 0x0000B3A4
		private void ReflectInternal(ProtocolReflector[] reflectors)
		{
			this.description = new ServiceDescription();
			this.description.TargetNamespace = this.serviceAttr.Namespace;
			this.ServiceDescriptions.Add(this.description);
			this.service = new Service();
			string text = this.serviceAttr.Name;
			if (text == null || text.Length == 0)
			{
				text = this.serviceType.Name;
			}
			this.service.Name = XmlConvert.EncodeLocalName(text);
			if (this.serviceAttr.Description != null && this.serviceAttr.Description.Length > 0)
			{
				this.service.Documentation = this.serviceAttr.Description;
			}
			this.description.Services.Add(this.service);
			this.reflectionContext = new Hashtable();
			this.exporter = new XmlSchemaExporter(this.description.Types.Schemas);
			this.importer = SoapReflector.CreateXmlImporter(this.serviceAttr.Namespace, SoapReflector.ServiceDefaultIsEncoded(this.serviceType));
			WebMethodReflector.IncludeTypes(this.methods, this.importer);
			for (int i = 0; i < reflectors.Length; i++)
			{
				reflectors[i].Reflect();
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.Services.Description.ServiceDescription" /> including the specified <see cref="T:System.Type" /> for the XML Web service at the specified URL.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the class or interface to reflect. </param>
		/// <param name="url">The address (URL) of the XML Web service. </param>
		// Token: 0x060003C7 RID: 967 RVA: 0x0000D2E0 File Offset: 0x0000B4E0
		public void Reflect(Type type, string url)
		{
			this.serviceType = type;
			this.serviceUrl = url;
			this.serviceAttr = WebServiceReflector.GetAttribute(type);
			this.methods = WebMethodReflector.GetMethods(type);
			this.CheckForDuplicateMethods(this.methods);
			this.descriptionsWithPost = this.descriptions;
			this.schemasWithPost = this.schemas;
			if (this.reflectorsWithPost != null)
			{
				this.ReflectInternal(this.reflectorsWithPost);
				this.descriptions = new ServiceDescriptionCollection();
				this.schemas = new XmlSchemas();
			}
			this.ReflectInternal(this.reflectors);
			if (this.serviceAttr.Description != null && this.serviceAttr.Description.Length > 0)
			{
				this.ServiceDescription.Documentation = this.serviceAttr.Description;
			}
			this.ServiceDescription.Types.Schemas.Compile(null, false);
			if (this.ServiceDescriptions.Count > 1)
			{
				this.Schemas.Add(this.ServiceDescription.Types.Schemas);
				this.ServiceDescription.Types.Schemas.Clear();
				return;
			}
			if (this.ServiceDescription.Types.Schemas.Count > 0)
			{
				XmlSchema[] array = new XmlSchema[this.ServiceDescription.Types.Schemas.Count];
				this.ServiceDescription.Types.Schemas.CopyTo(array, 0);
				foreach (XmlSchema xmlSchema in array)
				{
					if (XmlSchemas.IsDataSet(xmlSchema))
					{
						this.ServiceDescription.Types.Schemas.Remove(xmlSchema);
						this.Schemas.Add(xmlSchema);
					}
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000D484 File Offset: 0x0000B684
		private void CheckForDuplicateMethods(LogicalMethodInfo[] methods)
		{
			Hashtable hashtable = new Hashtable();
			foreach (LogicalMethodInfo logicalMethodInfo in methods)
			{
				WebMethodAttribute methodAttribute = logicalMethodInfo.MethodAttribute;
				string text = methodAttribute.MessageName;
				if (text.Length == 0)
				{
					text = logicalMethodInfo.Name;
				}
				string text2 = ((logicalMethodInfo.Binding == null) ? text : (logicalMethodInfo.Binding.Name + "." + text));
				LogicalMethodInfo logicalMethodInfo2 = (LogicalMethodInfo)hashtable[text2];
				if (logicalMethodInfo2 != null)
				{
					throw new InvalidOperationException(Res.GetString("BothAndUseTheMessageNameUseTheMessageName3", new object[]
					{
						logicalMethodInfo,
						logicalMethodInfo2,
						XmlConvert.EncodeLocalName(text)
					}));
				}
				hashtable.Add(text2, logicalMethodInfo);
			}
		}

		// Token: 0x0400030E RID: 782
		private ProtocolReflector[] reflectors;

		// Token: 0x0400030F RID: 783
		private ProtocolReflector[] reflectorsWithPost;

		// Token: 0x04000310 RID: 784
		private ServiceDescriptionCollection descriptions = new ServiceDescriptionCollection();

		// Token: 0x04000311 RID: 785
		private XmlSchemas schemas = new XmlSchemas();

		// Token: 0x04000312 RID: 786
		private ServiceDescriptionCollection descriptionsWithPost;

		// Token: 0x04000313 RID: 787
		private XmlSchemas schemasWithPost;

		// Token: 0x04000314 RID: 788
		private WebServiceAttribute serviceAttr;

		// Token: 0x04000315 RID: 789
		private ServiceDescription description;

		// Token: 0x04000316 RID: 790
		private Service service;

		// Token: 0x04000317 RID: 791
		private LogicalMethodInfo[] methods;

		// Token: 0x04000318 RID: 792
		private XmlSchemaExporter exporter;

		// Token: 0x04000319 RID: 793
		private XmlReflectionImporter importer;

		// Token: 0x0400031A RID: 794
		private Type serviceType;

		// Token: 0x0400031B RID: 795
		private string serviceUrl;

		// Token: 0x0400031C RID: 796
		private Hashtable reflectionContext;

		// Token: 0x0400031D RID: 797
		private List<Action<Uri>> uriFixups;
	}
}
