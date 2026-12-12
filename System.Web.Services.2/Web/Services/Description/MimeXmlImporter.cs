using System;
using System.CodeDom;
using System.Data;
using System.Data.Design;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x0200004A RID: 74
	internal class MimeXmlImporter : MimeImporter
	{
		// Token: 0x060001DF RID: 479 RVA: 0x00002BE8 File Offset: 0x00000DE8
		internal override MimeParameterCollection ImportParameters()
		{
			return null;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00007794 File Offset: 0x00005994
		internal override MimeReturn ImportReturn()
		{
			MimeContentBinding mimeContentBinding = (MimeContentBinding)base.ImportContext.OperationBinding.Output.Extensions.Find(typeof(MimeContentBinding));
			if (mimeContentBinding != null)
			{
				if (!ContentType.MatchesBase(mimeContentBinding.Type, "text/xml"))
				{
					return null;
				}
				return new MimeReturn
				{
					TypeName = typeof(XmlElement).FullName,
					ReaderType = typeof(XmlReturnReader)
				};
			}
			else
			{
				MimeXmlBinding mimeXmlBinding = (MimeXmlBinding)base.ImportContext.OperationBinding.Output.Extensions.Find(typeof(MimeXmlBinding));
				if (mimeXmlBinding == null)
				{
					return null;
				}
				MimeXmlReturn mimeXmlReturn = new MimeXmlReturn();
				int count = base.ImportContext.OutputMessage.Parts.Count;
				if (count != 0)
				{
					MessagePart messagePart;
					if (count != 1)
					{
						messagePart = base.ImportContext.OutputMessage.FindPartByName(mimeXmlBinding.Part);
					}
					else if (mimeXmlBinding.Part == null || mimeXmlBinding.Part.Length == 0)
					{
						messagePart = base.ImportContext.OutputMessage.Parts[0];
					}
					else
					{
						messagePart = base.ImportContext.OutputMessage.FindPartByName(mimeXmlBinding.Part);
					}
					mimeXmlReturn.TypeMapping = this.Importer.ImportTypeMapping(messagePart.Element);
					mimeXmlReturn.TypeName = mimeXmlReturn.TypeMapping.TypeFullName;
					mimeXmlReturn.ReaderType = typeof(XmlReturnReader);
					this.Exporter.AddMappingMetadata(mimeXmlReturn.Attributes, mimeXmlReturn.TypeMapping, string.Empty);
					return mimeXmlReturn;
				}
				throw new InvalidOperationException(Res.GetString("MessageHasNoParts1", new object[] { base.ImportContext.InputMessage.Name }));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000794C File Offset: 0x00005B4C
		private XmlSchemaImporter Importer
		{
			get
			{
				if (this.importer == null)
				{
					this.importer = new XmlSchemaImporter(base.ImportContext.ConcreteSchemas, base.ImportContext.ServiceImporter.CodeGenerationOptions, base.ImportContext.ServiceImporter.CodeGenerator, base.ImportContext.ImportContext);
					foreach (Type type in base.ImportContext.ServiceImporter.Extensions)
					{
						this.importer.Extensions.Add(type.FullName, type);
					}
					this.importer.Extensions.Add(new TypedDataSetSchemaImporterExtension());
					this.importer.Extensions.Add(new DataSetSchemaImporterExtension());
				}
				return this.importer;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00007A38 File Offset: 0x00005C38
		private XmlCodeExporter Exporter
		{
			get
			{
				if (this.exporter == null)
				{
					this.exporter = new XmlCodeExporter(base.ImportContext.CodeNamespace, base.ImportContext.ServiceImporter.CodeCompileUnit, base.ImportContext.ServiceImporter.CodeGenerator, base.ImportContext.ServiceImporter.CodeGenerationOptions, base.ImportContext.ExportContext);
				}
				return this.exporter;
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00007AA4 File Offset: 0x00005CA4
		internal override void GenerateCode(MimeReturn[] importedReturns, MimeParameterCollection[] importedParameters)
		{
			for (int i = 0; i < importedReturns.Length; i++)
			{
				if (importedReturns[i] is MimeXmlReturn)
				{
					this.GenerateCode((MimeXmlReturn)importedReturns[i]);
				}
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00007AD7 File Offset: 0x00005CD7
		private void GenerateCode(MimeXmlReturn importedReturn)
		{
			this.Exporter.ExportTypeMapping(importedReturn.TypeMapping);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00007AEC File Offset: 0x00005CEC
		internal override void AddClassMetadata(CodeTypeDeclaration codeClass)
		{
			foreach (object obj in this.Exporter.IncludeMetadata)
			{
				CodeAttributeDeclaration codeAttributeDeclaration = (CodeAttributeDeclaration)obj;
				codeClass.CustomAttributes.Add(codeAttributeDeclaration);
			}
		}

		// Token: 0x04000275 RID: 629
		private XmlSchemaImporter importer;

		// Token: 0x04000276 RID: 630
		private XmlCodeExporter exporter;
	}
}
