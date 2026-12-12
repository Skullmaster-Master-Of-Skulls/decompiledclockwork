using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Web.Services.Description;
using System.Web.Services.Discovery;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000CC RID: 204
	internal class DiscoveryServerType : ServerType
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0003765C File Offset: 0x0003585C
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x00037664 File Offset: 0x00035864
		public List<Action<Uri>> UriFixups { get; private set; }

		// Token: 0x06000731 RID: 1841 RVA: 0x0003766D File Offset: 0x0003586D
		private void AddUriFixup(Action<Uri> fixup)
		{
			if (this.UriFixups != null)
			{
				this.UriFixups.Add(fixup);
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00037684 File Offset: 0x00035884
		internal DiscoveryServerType(Type type, string uri, bool excludeSchemeHostPortFromCachingKey)
			: base(typeof(DiscoveryServerProtocol))
		{
			if (excludeSchemeHostPortFromCachingKey)
			{
				this.UriFixups = new List<Action<Uri>>();
			}
			Uri uri2 = new Uri(uri, true);
			uri = uri2.GetLeftPart(UriPartial.Path);
			this.methodInfo = new LogicalMethodInfo(typeof(DiscoveryServerProtocol).GetMethod("Discover", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			ServiceDescriptionReflector serviceDescriptionReflector = new ServiceDescriptionReflector(this.UriFixups);
			serviceDescriptionReflector.Reflect(type, uri);
			XmlSchemas schemas = serviceDescriptionReflector.Schemas;
			this.description = serviceDescriptionReflector.ServiceDescription;
			XmlSerializer serializer = ServiceDescription.Serializer;
			this.AddSchemaImports(schemas, uri, serviceDescriptionReflector.ServiceDescriptions);
			for (int i = 1; i < serviceDescriptionReflector.ServiceDescriptions.Count; i++)
			{
				ServiceDescription serviceDescription = serviceDescriptionReflector.ServiceDescriptions[i];
				Import import = new Import();
				import.Namespace = serviceDescription.TargetNamespace;
				string text = "wsdl" + i.ToString(CultureInfo.InvariantCulture);
				import.Location = uri + "?wsdl=" + text;
				this.AddUriFixup(delegate(Uri current)
				{
					import.Location = DiscoveryServerType.CombineUris(current, import.Location);
				});
				serviceDescriptionReflector.ServiceDescription.Imports.Add(import);
				this.wsdlTable.Add(text, serviceDescription);
			}
			this.discoDoc = new DiscoveryDocument();
			ContractReference contractReference = new ContractReference(uri + "?wsdl", uri);
			this.AddUriFixup(delegate(Uri current)
			{
				contractReference.Ref = DiscoveryServerType.CombineUris(current, contractReference.Ref);
				contractReference.DocRef = DiscoveryServerType.CombineUris(current, contractReference.DocRef);
			});
			this.discoDoc.References.Add(contractReference);
			foreach (object obj in serviceDescriptionReflector.ServiceDescription.Services)
			{
				Service service = (Service)obj;
				foreach (object obj2 in service.Ports)
				{
					Port port = (Port)obj2;
					SoapAddressBinding soapAddressBinding = (SoapAddressBinding)port.Extensions.Find(typeof(SoapAddressBinding));
					if (soapAddressBinding != null)
					{
						global::System.Web.Services.Discovery.SoapBinding binding = new global::System.Web.Services.Discovery.SoapBinding();
						binding.Binding = port.Binding;
						binding.Address = soapAddressBinding.Location;
						this.AddUriFixup(delegate(Uri current)
						{
							binding.Address = DiscoveryServerType.CombineUris(current, binding.Address);
						});
						this.discoDoc.References.Add(binding);
					}
				}
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00037974 File Offset: 0x00035B74
		internal void AddExternal(XmlSchema schema, string ns, string location)
		{
			if (schema == null)
			{
				return;
			}
			if (schema.TargetNamespace == ns)
			{
				XmlSchemaInclude include = new XmlSchemaInclude();
				include.SchemaLocation = location;
				this.AddUriFixup(delegate(Uri current)
				{
					include.SchemaLocation = DiscoveryServerType.CombineUris(current, include.SchemaLocation);
				});
				schema.Includes.Add(include);
				return;
			}
			XmlSchemaImport import = new XmlSchemaImport();
			import.SchemaLocation = location;
			this.AddUriFixup(delegate(Uri current)
			{
				import.SchemaLocation = DiscoveryServerType.CombineUris(current, import.SchemaLocation);
			});
			import.Namespace = ns;
			schema.Includes.Add(import);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00037A24 File Offset: 0x00035C24
		private void AddSchemaImports(XmlSchemas schemas, string uri, ServiceDescriptionCollection descriptions)
		{
			int num = 0;
			foreach (object obj in schemas)
			{
				XmlSchema xmlSchema = (XmlSchema)obj;
				if (xmlSchema != null)
				{
					if (xmlSchema.Id == null || xmlSchema.Id.Length == 0)
					{
						XmlSchema xmlSchema2 = xmlSchema;
						string text = "schema";
						int num2;
						num = (num2 = num + 1);
						xmlSchema2.Id = text + num2.ToString(CultureInfo.InvariantCulture);
					}
					string text2 = uri + "?schema=" + xmlSchema.Id;
					foreach (object obj2 in descriptions)
					{
						ServiceDescription serviceDescription = (ServiceDescription)obj2;
						if (serviceDescription.Types.Schemas.Count == 0)
						{
							XmlSchema xmlSchema3 = new XmlSchema();
							xmlSchema3.TargetNamespace = serviceDescription.TargetNamespace;
							xmlSchema.ElementFormDefault = XmlSchemaForm.Qualified;
							this.AddExternal(xmlSchema3, xmlSchema.TargetNamespace, text2);
							serviceDescription.Types.Schemas.Add(xmlSchema3);
						}
						else
						{
							this.AddExternal(serviceDescription.Types.Schemas[0], xmlSchema.TargetNamespace, text2);
						}
					}
					this.schemaTable.Add(xmlSchema.Id, xmlSchema);
				}
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00037BB4 File Offset: 0x00035DB4
		internal XmlSchema GetSchema(string id)
		{
			return (XmlSchema)this.schemaTable[id];
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00037BC7 File Offset: 0x00035DC7
		internal ServiceDescription GetServiceDescription(string id)
		{
			return (ServiceDescription)this.wsdlTable[id];
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x00037BDA File Offset: 0x00035DDA
		internal ServiceDescription Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00037BE2 File Offset: 0x00035DE2
		internal LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.methodInfo;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x00037BEA File Offset: 0x00035DEA
		internal DiscoveryDocument Disco
		{
			get
			{
				return this.discoDoc;
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00037BF2 File Offset: 0x00035DF2
		internal static string CombineUris(Uri schemeHostPort, string absolutePathAndQuery)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}://{1}{2}", new object[]
			{
				schemeHostPort.Scheme,
				schemeHostPort.Authority,
				new Uri(absolutePathAndQuery).PathAndQuery
			});
		}

		// Token: 0x040004D9 RID: 1241
		private ServiceDescription description;

		// Token: 0x040004DA RID: 1242
		private LogicalMethodInfo methodInfo;

		// Token: 0x040004DB RID: 1243
		private Hashtable schemaTable = new Hashtable();

		// Token: 0x040004DC RID: 1244
		private Hashtable wsdlTable = new Hashtable();

		// Token: 0x040004DD RID: 1245
		private DiscoveryDocument discoDoc;
	}
}
