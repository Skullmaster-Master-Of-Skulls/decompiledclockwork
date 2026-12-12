using System;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x0200004B RID: 75
	internal class MimeXmlReflector : MimeReflector
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x00007222 File Offset: 0x00005422
		internal override bool ReflectParameters()
		{
			return false;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007B50 File Offset: 0x00005D50
		internal override bool ReflectReturn()
		{
			MessagePart messagePart = new MessagePart();
			messagePart.Name = "Body";
			base.ReflectionContext.OutputMessage.Parts.Add(messagePart);
			if (typeof(XmlNode).IsAssignableFrom(base.ReflectionContext.Method.ReturnType))
			{
				MimeContentBinding mimeContentBinding = new MimeContentBinding();
				mimeContentBinding.Type = "text/xml";
				mimeContentBinding.Part = messagePart.Name;
				base.ReflectionContext.OperationBinding.Output.Extensions.Add(mimeContentBinding);
			}
			else
			{
				MimeXmlBinding mimeXmlBinding = new MimeXmlBinding();
				mimeXmlBinding.Part = messagePart.Name;
				LogicalMethodInfo method = base.ReflectionContext.Method;
				XmlAttributes xmlAttributes = new XmlAttributes(method.ReturnTypeCustomAttributeProvider);
				XmlTypeMapping xmlTypeMapping = base.ReflectionContext.ReflectionImporter.ImportTypeMapping(method.ReturnType, xmlAttributes.XmlRoot);
				xmlTypeMapping.SetKey(method.GetKey() + ":Return");
				base.ReflectionContext.SchemaExporter.ExportTypeMapping(xmlTypeMapping);
				messagePart.Element = new XmlQualifiedName(xmlTypeMapping.XsdElementName, xmlTypeMapping.Namespace);
				base.ReflectionContext.OperationBinding.Output.Extensions.Add(mimeXmlBinding);
			}
			return true;
		}
	}
}
