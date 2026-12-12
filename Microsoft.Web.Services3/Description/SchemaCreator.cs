using System;
using System.Collections;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Security;

namespace Microsoft.Web.Services3.Description
{
	// Token: 0x02000072 RID: 114
	internal class SchemaCreator
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000F5A3 File Offset: 0x0000E5A3
		public bool AddTrust
		{
			get
			{
				return this._addTrust;
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000F5AB File Offset: 0x0000E5AB
		public void AddTypeInfo(Type type, XmlRootAttribute attribute)
		{
			this._typeInfos.Add(new SchemaCreator.TypeInfo(type, attribute));
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000F5C0 File Offset: 0x0000E5C0
		public void GenerateSchemas(string defaultNamespace)
		{
			XmlReflectionImporter xmlReflectionImporter = new XmlReflectionImporter();
			XmlSchemaExporter xmlSchemaExporter = new XmlSchemaExporter(this._schemas);
			foreach (object obj in this._typeInfos)
			{
				SchemaCreator.TypeInfo typeInfo = (SchemaCreator.TypeInfo)obj;
				if (!typeInfo.Type.IsNotPublic && !typeInfo.Type.IsInterface)
				{
					if (typeInfo.Type == typeof(RequestSecurityToken) || typeInfo.Type == typeof(RequestSecurityTokenResponse))
					{
						this._addTrust = true;
					}
					else
					{
						XmlTypeMapping xmlTypeMapping = xmlReflectionImporter.ImportTypeMapping(typeInfo.Type, typeInfo.XmlRootAttribute, defaultNamespace);
						if (xmlTypeMapping.ElementName != null && xmlTypeMapping.ElementName.Length > 0)
						{
							xmlSchemaExporter.ExportTypeMapping(xmlTypeMapping);
						}
						else
						{
							XmlReflectionMember[] array = new XmlReflectionMember[]
							{
								new XmlReflectionMember()
							};
							array[0].MemberName = typeInfo.Type.Name;
							array[0].MemberType = typeInfo.Type;
							if (array[0].MemberType.IsByRef)
							{
								array[0].MemberType = array[0].MemberType.GetElementType();
							}
							XmlMembersMapping xmlMembersMapping = xmlReflectionImporter.ImportMembersMapping(typeInfo.Type.Name, defaultNamespace, array, false);
							xmlSchemaExporter.ExportMembersMapping(xmlMembersMapping);
						}
					}
				}
			}
			this._schemas.Compile(null, false);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000F748 File Offset: 0x0000E748
		internal void AddAnySchema(string targetNamespace)
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema.TargetNamespace = targetNamespace;
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			xmlSchemaComplexType.Name = "AnySchema";
			xmlSchema.Items.Add(xmlSchemaComplexType);
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccursString = "unbounded";
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			this._schemas.Add(xmlSchema);
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000F7CB File Offset: 0x0000E7CB
		public XmlSchemas Schemas
		{
			get
			{
				return this._schemas;
			}
		}

		// Token: 0x04000417 RID: 1047
		private ArrayList _typeInfos = new ArrayList();

		// Token: 0x04000418 RID: 1048
		private XmlSchemas _schemas = new XmlSchemas();

		// Token: 0x04000419 RID: 1049
		private bool _addTrust;

		// Token: 0x02000073 RID: 115
		public class TypeInfo
		{
			// Token: 0x060003F2 RID: 1010 RVA: 0x0000F7F1 File Offset: 0x0000E7F1
			public TypeInfo(Type type, XmlRootAttribute attribute)
			{
				this._type = type;
				this._xmlRootAttribute = attribute;
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0000F807 File Offset: 0x0000E807
			public Type Type
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0000F80F File Offset: 0x0000E80F
			public XmlRootAttribute XmlRootAttribute
			{
				get
				{
					return this._xmlRootAttribute;
				}
			}

			// Token: 0x0400041A RID: 1050
			private Type _type;

			// Token: 0x0400041B RID: 1051
			private XmlRootAttribute _xmlRootAttribute;
		}
	}
}
