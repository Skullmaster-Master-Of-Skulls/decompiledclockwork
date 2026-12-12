using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.Services.Description;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000CF RID: 207
	internal class DocumentationServerType : ServerType
	{
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x000381AB File Offset: 0x000363AB
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x000381B3 File Offset: 0x000363B3
		public List<Action<Uri>> UriFixups { get; private set; }

		// Token: 0x06000749 RID: 1865 RVA: 0x000381BC File Offset: 0x000363BC
		private void AddUriFixup(Action<Uri> fixup)
		{
			if (this.UriFixups != null)
			{
				this.UriFixups.Add(fixup);
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000381D4 File Offset: 0x000363D4
		internal DocumentationServerType(Type type, string uri, bool excludeSchemeHostPortFromCachingKey)
			: base(typeof(DocumentationServerProtocol))
		{
			if (excludeSchemeHostPortFromCachingKey)
			{
				this.UriFixups = new List<Action<Uri>>();
			}
			Uri uri2 = new Uri(uri, true);
			uri = uri2.GetLeftPart(UriPartial.Path);
			this.methodInfo = new LogicalMethodInfo(typeof(DocumentationServerProtocol).GetMethod("Documentation", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			ServiceDescriptionReflector serviceDescriptionReflector = new ServiceDescriptionReflector(this.UriFixups);
			serviceDescriptionReflector.Reflect(type, uri);
			this.schemas = serviceDescriptionReflector.Schemas;
			this.serviceDescriptions = serviceDescriptionReflector.ServiceDescriptions;
			this.schemasWithPost = serviceDescriptionReflector.SchemasWithPost;
			this.serviceDescriptionsWithPost = serviceDescriptionReflector.ServiceDescriptionsWithPost;
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00038275 File Offset: 0x00036475
		internal LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.methodInfo;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0003827D File Offset: 0x0003647D
		internal XmlSchemas Schemas
		{
			get
			{
				return this.schemas;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00038285 File Offset: 0x00036485
		internal ServiceDescriptionCollection ServiceDescriptions
		{
			get
			{
				return this.serviceDescriptions;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0003828D File Offset: 0x0003648D
		internal ServiceDescriptionCollection ServiceDescriptionsWithPost
		{
			get
			{
				return this.serviceDescriptionsWithPost;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00038295 File Offset: 0x00036495
		internal XmlSchemas SchemasWithPost
		{
			get
			{
				return this.schemasWithPost;
			}
		}

		// Token: 0x040004E1 RID: 1249
		private ServiceDescriptionCollection serviceDescriptions;

		// Token: 0x040004E2 RID: 1250
		private ServiceDescriptionCollection serviceDescriptionsWithPost;

		// Token: 0x040004E3 RID: 1251
		private XmlSchemas schemas;

		// Token: 0x040004E4 RID: 1252
		private XmlSchemas schemasWithPost;

		// Token: 0x040004E5 RID: 1253
		private LogicalMethodInfo methodInfo;
	}
}
