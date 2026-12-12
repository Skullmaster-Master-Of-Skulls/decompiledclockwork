using System;
using System.CodeDom;
using System.Data.Design;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Web.Services.Description;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Web.Services3.Description
{
	// Token: 0x02000075 RID: 117
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class WseExtensionImporter : SoapExtensionImporter
	{
		// Token: 0x06000404 RID: 1028 RVA: 0x000103BC File Offset: 0x0000F3BC
		public override void ImportMethod(CodeAttributeDeclarationCollection metadata)
		{
			try
			{
				bool flag = false;
				SoapProtocolImporter importContext = base.ImportContext;
				string text = importContext.CodeNamespace.Name;
				if (text.IndexOf(".", StringComparison.Ordinal) != -1)
				{
					text = text.Remove(text.LastIndexOf(".", StringComparison.Ordinal));
					if (WseExtensionImporter.IsWseReferencedImplementation != null)
					{
						flag = WseExtensionImporter.IsWseReferencedImplementation(text);
					}
				}
				if (!flag && WseExtensionImporter.IsWseReferencedActiveProjectImplementation != null)
				{
					flag = WseExtensionImporter.IsWseReferencedActiveProjectImplementation();
				}
				string configurationFile = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
				if (!flag && Path.GetFileName(configurationFile) == "web.config")
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(configurationFile);
					WseExtensionImporter.ConfigNamespaceManager configNamespaceManager = new WseExtensionImporter.ConfigNamespaceManager(xmlDocument.DocumentElement);
					XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("./config:system.web/config:compilation/config:assemblies/config:add[@assembly=\"Microsoft.Web.Services3, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31BF3856AD364E35\"]", configNamespaceManager);
					if (xmlNode != null)
					{
						flag = true;
					}
				}
				if (flag)
				{
					if (!this._classGenerated)
					{
						this._classGenerated = true;
						if (importContext.CodeNamespace.UserData["WseRecursionGuard"] == null)
						{
							ServiceDescriptionImporter serviceDescriptionImporter = new ServiceDescriptionImporter();
							serviceDescriptionImporter.CodeGenerationOptions = CodeGenerationOptions.GenerateProperties | CodeGenerationOptions.GenerateNewAsync | CodeGenerationOptions.GenerateOrder;
							serviceDescriptionImporter.Style = ServiceDescriptionImportStyle.Client;
							serviceDescriptionImporter.ProtocolName = "Soap";
							XmlSchemas xmlSchemas = new XmlSchemas();
							foreach (object obj in importContext.ServiceDescriptions)
							{
								ServiceDescription serviceDescription = (ServiceDescription)obj;
								xmlSchemas.Add(serviceDescription.Types.Schemas);
								serviceDescriptionImporter.ServiceDescriptions.Add(serviceDescription);
							}
							foreach (object obj2 in importContext.Schemas)
							{
								XmlSchema xmlSchema = (XmlSchema)obj2;
								if (!xmlSchemas.Contains(xmlSchema))
								{
									serviceDescriptionImporter.Schemas.Add(xmlSchema);
								}
							}
							CodeNamespace codeNamespace = new CodeNamespace();
							CodeCompileUnit codeCompileUnit = new CodeCompileUnit();
							codeCompileUnit.Namespaces.Add(codeNamespace);
							foreach (object obj3 in importContext.CodeNamespace.UserData.Keys)
							{
								if (importContext.CodeNamespace.UserData[obj3] != null)
								{
									codeNamespace.UserData[obj3] = importContext.CodeNamespace.UserData[obj3];
								}
							}
							codeNamespace.UserData["WseRecursionGuard"] = new object();
							TypedDataSetSchemaImporterExtension typedDataSetSchemaImporterExtension = (TypedDataSetSchemaImporterExtension)typeof(SoapProtocolImporter).InvokeMember("TypedDataSetSchemaImporterExtension", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetProperty, null, importContext, null, CultureInfo.InvariantCulture);
							Type typeFromHandle = typeof(SoapProtocolImporter);
							string text2 = "typedDataSetSchemaImporterExtension";
							BindingFlags bindingFlags = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField;
							Binder binder = null;
							object obj4 = importContext;
							object[] array = new object[1];
							typeFromHandle.InvokeMember(text2, bindingFlags, binder, obj4, array, CultureInfo.InvariantCulture);
							serviceDescriptionImporter.Import(codeNamespace, codeCompileUnit);
							typeof(SoapProtocolImporter).InvokeMember("typedDataSetSchemaImporterExtension", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, importContext, new object[] { typedDataSetSchemaImporterExtension }, CultureInfo.InvariantCulture);
							for (int i = 0; i < codeNamespace.Types.Count; i++)
							{
								CodeTypeDeclaration codeTypeDeclaration = codeNamespace.Types[i];
								if (codeTypeDeclaration.BaseTypes != null && codeTypeDeclaration.BaseTypes.Count > 0 && codeTypeDeclaration.BaseTypes[0].BaseType == "System.Web.Services.Protocols.SoapHttpClientProtocol")
								{
									CodeTypeDeclaration codeTypeDeclaration2 = codeTypeDeclaration;
									codeTypeDeclaration2.Name = codeTypeDeclaration.Name + "Wse";
									codeTypeDeclaration2.BaseTypes[0] = new CodeTypeReference("Microsoft.Web.Services3.WebServicesClientProtocol");
									importContext.CodeNamespace.Types.Add(codeTypeDeclaration2);
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0400041C RID: 1052
		private const string RecursionGuard = "WseRecursionGuard";

		// Token: 0x0400041D RID: 1053
		private const string WebConfig = "web.config";

		// Token: 0x0400041E RID: 1054
		public static WseExtensionImporter.IsWseReferenced IsWseReferencedImplementation;

		// Token: 0x0400041F RID: 1055
		public static WseExtensionImporter.IsWseReferencedInActiveProject IsWseReferencedActiveProjectImplementation;

		// Token: 0x04000420 RID: 1056
		private bool _classGenerated;

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x06000407 RID: 1031
		public delegate bool IsWseReferenced(string rootNamespace);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x0600040B RID: 1035
		public delegate bool IsWseReferencedInActiveProject();

		// Token: 0x02000078 RID: 120
		private class ConfigNamespaceManager : XmlNamespaceManager
		{
			// Token: 0x0600040E RID: 1038 RVA: 0x000107F8 File Offset: 0x0000F7F8
			public ConfigNamespaceManager(XmlElement ele)
				: base(new NameTable())
			{
				base.AddNamespace("config", ele.NamespaceURI);
			}
		}
	}
}
