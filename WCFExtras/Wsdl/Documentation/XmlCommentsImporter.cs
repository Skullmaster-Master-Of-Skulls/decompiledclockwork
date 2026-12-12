using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.Web.Services.Description;
using System.Xml;
using System.Xml.Schema;
using WCFExtras.Utils;

namespace WCFExtras.Wsdl.Documentation
{
	// Token: 0x02000011 RID: 17
	public class XmlCommentsImporter : IServiceBehavior, IWsdlImportExtension
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00003A04 File Offset: 0x00001C04
		void IWsdlImportExtension.BeforeImport(ServiceDescriptionCollection wsdlDocuments, XmlSchemaSet xmlSchemas, ICollection<XmlElement> policy)
		{
			this.wsdlDocuments = wsdlDocuments;
			this.xmlSchemas = xmlSchemas;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003A30 File Offset: 0x00001C30
		internal static void AddXmlComment(CodeTypeMember member, string documentation, ImportOptions options)
		{
			IEnumerable<string> enumerable = XmlCommentsUtils.ParseAndReformatComment(documentation, options.Format, options.WrapLongLines);
			CodeCommentStatement[] array = enumerable.Select<string, CodeCommentStatement>((string s) => new CodeCommentStatement(s, true)).ToArray<CodeCommentStatement>();
			member.Comments.AddRange(array);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003A8C File Offset: 0x00001C8C
		private static string GetDocumentation(DocumentableItem item)
		{
			string text;
			if (item.DocumentationElement != null)
			{
				text = item.DocumentationElement.InnerText;
			}
			else
			{
				text = item.Documentation;
			}
			return text;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003AC0 File Offset: 0x00001CC0
		void IWsdlImportExtension.ImportContract(WsdlImporter importer, WsdlContractConversionContext context)
		{
			string text = XmlCommentsImporter.GetDocumentation(context.WsdlPortType);
			context.Contract.Behaviors.Add(new XmlCommentsSvcExtension(this, text));
			foreach (object obj in context.WsdlPortType.Operations)
			{
				Operation operation = (Operation)obj;
				text = XmlCommentsImporter.GetDocumentation(operation);
				if (!string.IsNullOrEmpty(text))
				{
					OperationDescription operationDescription = context.Contract.Operations.Find(operation.Name);
					operationDescription.Behaviors.Add(new XmlCommentsOpExtension(this, text));
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003B90 File Offset: 0x00001D90
		void IWsdlImportExtension.ImportEndpoint(WsdlImporter importer, WsdlEndpointConversionContext context)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003B93 File Offset: 0x00001D93
		void IServiceBehavior.AddBindingParameters(global::System.ServiceModel.Description.ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003B96 File Offset: 0x00001D96
		void IServiceBehavior.ApplyDispatchBehavior(global::System.ServiceModel.Description.ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003B99 File Offset: 0x00001D99
		void IServiceBehavior.Validate(global::System.ServiceModel.Description.ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
		{
		}

		// Token: 0x04000010 RID: 16
		internal static ImportOptions options = new ImportOptions();

		// Token: 0x04000011 RID: 17
		internal ServiceDescriptionCollection wsdlDocuments;

		// Token: 0x04000012 RID: 18
		internal XmlSchemaSet xmlSchemas;
	}
}
