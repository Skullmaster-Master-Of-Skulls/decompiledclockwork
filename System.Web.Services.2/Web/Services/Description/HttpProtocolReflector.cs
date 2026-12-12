using System;
using System.Reflection;
using System.Web.Services.Configuration;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Schema;

namespace System.Web.Services.Description
{
	// Token: 0x02000036 RID: 54
	internal abstract class HttpProtocolReflector : ProtocolReflector
	{
		// Token: 0x0600016F RID: 367 RVA: 0x00006AEC File Offset: 0x00004CEC
		protected HttpProtocolReflector()
		{
			Type[] mimeReflectorTypes = WebServicesSection.Current.MimeReflectorTypes;
			this.reflectors = new MimeReflector[mimeReflectorTypes.Length];
			for (int i = 0; i < this.reflectors.Length; i++)
			{
				MimeReflector mimeReflector = (MimeReflector)Activator.CreateInstance(mimeReflectorTypes[i]);
				mimeReflector.ReflectionContext = this;
				this.reflectors[i] = mimeReflector;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00006B4C File Offset: 0x00004D4C
		protected bool ReflectMimeParameters()
		{
			bool flag = false;
			for (int i = 0; i < this.reflectors.Length; i++)
			{
				if (this.reflectors[i].ReflectParameters())
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00006B80 File Offset: 0x00004D80
		protected bool ReflectMimeReturn()
		{
			if (base.Method.ReturnType == typeof(void))
			{
				Message outputMessage = base.OutputMessage;
				return true;
			}
			bool flag = false;
			for (int i = 0; i < this.reflectors.Length; i++)
			{
				if (this.reflectors[i].ReflectReturn())
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00006BDB File Offset: 0x00004DDB
		protected bool ReflectUrlParameters()
		{
			if (!HttpServerProtocol.AreUrlParametersSupported(base.Method))
			{
				return false;
			}
			this.ReflectStringParametersMessage();
			base.OperationBinding.Input.Extensions.Add(new HttpUrlEncodedBinding());
			return true;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00006C10 File Offset: 0x00004E10
		internal void ReflectStringParametersMessage()
		{
			Message inputMessage = base.InputMessage;
			foreach (ParameterInfo parameterInfo in base.Method.InParameters)
			{
				MessagePart messagePart = new MessagePart();
				messagePart.Name = XmlConvert.EncodeLocalName(parameterInfo.Name);
				if (parameterInfo.ParameterType.IsArray)
				{
					string text = base.DefaultNamespace;
					if (text.EndsWith("/", StringComparison.Ordinal))
					{
						text += "AbstractTypes";
					}
					else
					{
						text += "/AbstractTypes";
					}
					string text2 = "StringArray";
					if (!base.ServiceDescription.Types.Schemas.Contains(text))
					{
						XmlSchema xmlSchema = new XmlSchema();
						xmlSchema.TargetNamespace = text;
						base.ServiceDescription.Types.Schemas.Add(xmlSchema);
						XmlSchemaElement xmlSchemaElement = new XmlSchemaElement();
						xmlSchemaElement.Name = "String";
						xmlSchemaElement.SchemaTypeName = new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
						xmlSchemaElement.MinOccurs = 0m;
						xmlSchemaElement.MaxOccurs = decimal.MaxValue;
						XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
						xmlSchemaSequence.Items.Add(xmlSchemaElement);
						XmlSchemaComplexContentRestriction xmlSchemaComplexContentRestriction = new XmlSchemaComplexContentRestriction();
						xmlSchemaComplexContentRestriction.BaseTypeName = new XmlQualifiedName("Array", "http://schemas.xmlsoap.org/soap/encoding/");
						xmlSchemaComplexContentRestriction.Particle = xmlSchemaSequence;
						XmlSchemaImport xmlSchemaImport = new XmlSchemaImport();
						xmlSchemaImport.Namespace = xmlSchemaComplexContentRestriction.BaseTypeName.Namespace;
						XmlSchemaComplexContent xmlSchemaComplexContent = new XmlSchemaComplexContent();
						xmlSchemaComplexContent.Content = xmlSchemaComplexContentRestriction;
						XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
						xmlSchemaComplexType.Name = text2;
						xmlSchemaComplexType.ContentModel = xmlSchemaComplexContent;
						xmlSchema.Items.Add(xmlSchemaComplexType);
						xmlSchema.Includes.Add(xmlSchemaImport);
					}
					messagePart.Type = new XmlQualifiedName(text2, text);
				}
				else
				{
					messagePart.Type = new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
				}
				inputMessage.Parts.Add(messagePart);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00006E0C File Offset: 0x0000500C
		internal string MethodUrl
		{
			get
			{
				WebMethodAttribute methodAttribute = base.Method.MethodAttribute;
				string text = methodAttribute.MessageName;
				if (text.Length == 0)
				{
					text = base.Method.Name;
				}
				return "/" + text;
			}
		}

		// Token: 0x04000258 RID: 600
		private MimeReflector[] reflectors;
	}
}
