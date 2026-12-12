using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Web.Services.Configuration;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Messaging;

namespace Microsoft.Web.Services3.Description
{
	// Token: 0x02000074 RID: 116
	internal class WsdlCreator
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x0000F818 File Offset: 0x0000E818
		private string GetTypeName(Type type, string defaultNamespace)
		{
			string text = string.Empty;
			if (!type.IsPublic || type.IsInterface)
			{
				text = type.Name;
			}
			else
			{
				XmlReflectionImporter xmlReflectionImporter = new XmlReflectionImporter();
				XmlTypeMapping xmlTypeMapping = xmlReflectionImporter.ImportTypeMapping(type, defaultNamespace);
				text = xmlTypeMapping.ElementName;
				if (text == null || text.Length == 0)
				{
					text = type.Name;
				}
			}
			return text;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000F870 File Offset: 0x0000E870
		public ServiceDescription GenerateDescription(IDictionary methods, string location, WebServiceProtocols protocols)
		{
			ServiceDescription serviceDescription = new ServiceDescription();
			SchemaCreator schemaCreator = new SchemaCreator();
			Type type = null;
			using (IEnumerator enumerator = methods.Values.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					MethodInfo methodInfo = (MethodInfo)enumerator.Current;
					type = methodInfo.ReflectedType;
				}
			}
			if (type == null)
			{
				throw new ArgumentException(SR.GetString("WSE824"));
			}
			serviceDescription.TargetNamespace = this.CreateTargetNamespace(type);
			if ((protocols & WebServiceProtocols.HttpSoap) != WebServiceProtocols.HttpSoap && (protocols & WebServiceProtocols.HttpSoap12) != WebServiceProtocols.HttpSoap12)
			{
				serviceDescription.Services.Add(this.CreateService(type, serviceDescription.TargetNamespace, null, null, null));
				serviceDescription.Types = new Types();
			}
			else
			{
				serviceDescription.PortTypes.Add(this.CreatePortType(type));
				Binding binding = null;
				Binding binding2 = null;
				if ((protocols & WebServiceProtocols.HttpSoap) == WebServiceProtocols.HttpSoap)
				{
					binding = this.CreateBinding(type, serviceDescription.PortTypes[0], serviceDescription.TargetNamespace, location, SoapProtocolVersion.Soap11);
					serviceDescription.Bindings.Add(binding);
				}
				if ((protocols & WebServiceProtocols.HttpSoap12) == WebServiceProtocols.HttpSoap12)
				{
					binding2 = this.CreateBinding(type, serviceDescription.PortTypes[0], serviceDescription.TargetNamespace, location, SoapProtocolVersion.Soap12);
					serviceDescription.Bindings.Add(binding2);
				}
				bool flag = false;
				ArrayList arrayList = new ArrayList();
				foreach (object obj in methods)
				{
					MethodInfo methodInfo2 = ((DictionaryEntry)obj).Value as MethodInfo;
					Message message = null;
					SoapMethodAttribute soapMethodAttribute = null;
					if (methodInfo2 != null)
					{
						soapMethodAttribute = (SoapMethodAttribute)MemberInfoHelper.GetCustomAttribute(methodInfo2, typeof(SoapMethodAttribute));
					}
					if (soapMethodAttribute != null && soapMethodAttribute.SoapAction != "http://schemas.microsoft.com/wse/2003/06/RequestDescription")
					{
						int num = 0;
						foreach (object obj2 in arrayList)
						{
							string text = (string)obj2;
							if (methodInfo2.Name == text)
							{
								num++;
							}
						}
						arrayList.Add(methodInfo2.Name);
						string text2;
						if (num > 0)
						{
							text2 = string.Concat(new string[] { methodInfo2.Name + num.ToString(CultureInfo.CurrentCulture) });
						}
						else
						{
							text2 = methodInfo2.Name;
						}
						Message message2 = this.CreateInputMessage(methodInfo2, text2, serviceDescription.TargetNamespace, schemaCreator, ref flag);
						serviceDescription.Messages.Add(message2);
						if (methodInfo2.ReturnType != typeof(void))
						{
							message = this.CreateOutputMessage(methodInfo2, text2, serviceDescription.TargetNamespace, schemaCreator, ref flag);
							serviceDescription.Messages.Add(message);
						}
						serviceDescription.PortTypes[0].Operations.Add(this.CreateOperation(methodInfo2, message2, message, methodInfo2.Name, text2, serviceDescription.TargetNamespace));
						if (binding != null)
						{
							binding.Operations.Add(this.CreateOperationBinding(methodInfo2, text2, SoapProtocolVersion.Soap11));
						}
						if (binding2 != null)
						{
							binding2.Operations.Add(this.CreateOperationBinding(methodInfo2, text2, SoapProtocolVersion.Soap12));
						}
					}
				}
				serviceDescription.Services.Add(this.CreateService(type, serviceDescription.TargetNamespace, binding, binding2, location));
				if (flag)
				{
					schemaCreator.AddAnySchema(serviceDescription.TargetNamespace);
				}
				schemaCreator.GenerateSchemas(serviceDescription.TargetNamespace);
				foreach (object obj3 in schemaCreator.Schemas)
				{
					XmlSchema xmlSchema = (XmlSchema)obj3;
					serviceDescription.Types.Schemas.Add(xmlSchema);
				}
				if (schemaCreator.AddTrust)
				{
					Import import = new Import();
					import.Location = "http://schemas.xmlsoap.org/ws/2005/02/trust";
					import.Namespace = "http://schemas.xmlsoap.org/ws/2005/02/trust";
					serviceDescription.Imports.Add(import);
				}
			}
			return serviceDescription;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000FCC8 File Offset: 0x0000ECC8
		private PortType CreatePortType(Type service)
		{
			return new PortType
			{
				Name = service.Name + "PortType"
			};
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000FCF4 File Offset: 0x0000ECF4
		private string CreateTargetNamespace(Type service)
		{
			SoapServiceAttribute soapServiceAttribute = (SoapServiceAttribute)MemberInfoHelper.GetCustomAttribute(service, typeof(SoapServiceAttribute));
			if (soapServiceAttribute == null)
			{
				return "http://tempuri.org/";
			}
			return soapServiceAttribute.TargetNamespace;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000FD28 File Offset: 0x0000ED28
		private Binding CreateBinding(Type service, PortType portType, string targetNamespace, string location, SoapProtocolVersion soapVersion)
		{
			Binding binding = new Binding();
			if (soapVersion == SoapProtocolVersion.Soap12)
			{
				binding.Name = service.Name + "Soap12";
			}
			else
			{
				binding.Name = service.Name + "Soap";
			}
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(portType.Name, targetNamespace);
			binding.Type = xmlQualifiedName;
			SoapBinding soapBinding;
			if (soapVersion == SoapProtocolVersion.Soap12)
			{
				soapBinding = new Soap12Binding();
			}
			else
			{
				soapBinding = new SoapBinding();
			}
			soapBinding.Style = SoapBindingStyle.Document;
			soapBinding.Transport = Utility.GetTransportUri(new Uri(location));
			binding.Extensions.Add(soapBinding);
			return binding;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000FDC0 File Offset: 0x0000EDC0
		private Message CreateInputMessage(MethodInfo method, string messageName, string targetNamespace, SchemaCreator schemaCreator, ref bool anySchemaNeeded)
		{
			ParameterInfo[] parameters = method.GetParameters();
			if (parameters.Length > 1)
			{
				throw new ApplicationException(SR.GetString("WSE819", new object[] { method.Name }));
			}
			Message message = new Message();
			message.Name = messageName + "MessageIn";
			if (parameters != null && parameters.Length != 0)
			{
				ParameterInfo parameterInfo = parameters[0];
				MessagePart messagePart = new MessagePart();
				messagePart.Name = "data";
				if (parameterInfo.ParameterType == typeof(SoapEnvelope))
				{
					XmlQualifiedName xmlQualifiedName = new XmlQualifiedName("AnySchema", targetNamespace);
					messagePart.Type = xmlQualifiedName;
					anySchemaNeeded = true;
				}
				else
				{
					string text = string.Empty;
					string text2 = string.Empty;
					XmlRootAttribute xmlRootAttribute = (XmlRootAttribute)MemberInfoHelper.GetCustomAttribute(parameterInfo.ParameterType, typeof(XmlRootAttribute));
					if (xmlRootAttribute != null)
					{
						text = xmlRootAttribute.ElementName;
						text2 = xmlRootAttribute.Namespace;
					}
					if (text == null || text.Length == 0)
					{
						text = this.GetTypeName(parameterInfo.ParameterType, targetNamespace);
					}
					if (text2 == null || text2.Length == 0)
					{
						text2 = targetNamespace;
					}
					XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(text, text2);
					messagePart.Element = xmlQualifiedName;
					schemaCreator.AddTypeInfo(parameterInfo.ParameterType, xmlRootAttribute);
				}
				message.Parts.Add(messagePart);
			}
			return message;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000FF08 File Offset: 0x0000EF08
		private Message CreateOutputMessage(MethodInfo method, string messageName, string targetNamespace, SchemaCreator schemaCreator, ref bool anySchemaNeeded)
		{
			Message message = new Message();
			Type returnType = method.ReturnType;
			message.Name = messageName + "MessageOut";
			MessagePart messagePart = new MessagePart();
			messagePart.Name = "data";
			if (returnType == typeof(SoapEnvelope))
			{
				XmlQualifiedName xmlQualifiedName = new XmlQualifiedName("AnySchema", targetNamespace);
				messagePart.Type = xmlQualifiedName;
				anySchemaNeeded = true;
			}
			else
			{
				string text = string.Empty;
				string text2 = string.Empty;
				XmlRootAttribute xmlRootAttribute = (XmlRootAttribute)MemberInfoHelper.GetCustomAttribute(returnType, typeof(XmlRootAttribute));
				if (xmlRootAttribute != null)
				{
					text = xmlRootAttribute.ElementName;
					text2 = xmlRootAttribute.Namespace;
				}
				if (text == null || text.Length == 0)
				{
					text = this.GetTypeName(returnType, targetNamespace);
				}
				if (text2 == null || text2.Length == 0)
				{
					text2 = targetNamespace;
				}
				XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(text, text2);
				messagePart.Element = xmlQualifiedName;
				schemaCreator.AddTypeInfo(returnType, xmlRootAttribute);
			}
			message.Parts.Add(messagePart);
			return message;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000FFF8 File Offset: 0x0000EFF8
		private Operation CreateOperation(MethodInfo method, Message inMessage, Message outMessage, string methodName, string messageName, string targetNamespace)
		{
			Operation operation = new Operation();
			operation.Name = methodName;
			OperationMessage operationMessage = new OperationInput();
			operationMessage.Message = new XmlQualifiedName(inMessage.Name, targetNamespace);
			if (messageName != methodName)
			{
				operationMessage.Name = messageName;
				operation.Name = messageName;
			}
			string requestAction = this.GetRequestAction(method);
			this.SetAction(operationMessage, requestAction);
			operation.Messages.Add(operationMessage);
			if (outMessage != null)
			{
				OperationMessage operationMessage2 = new OperationOutput();
				operationMessage2.Message = new XmlQualifiedName(outMessage.Name, targetNamespace);
				if (messageName != methodName)
				{
					operationMessage2.Name = messageName;
				}
				string responseAction = this.GetResponseAction(method);
				this.SetAction(operationMessage2, responseAction);
				operation.Messages.Add(operationMessage2);
			}
			return operation;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x000100B4 File Offset: 0x0000F0B4
		private OperationBinding CreateOperationBinding(MethodInfo method, string messageName, SoapProtocolVersion soapVersion)
		{
			bool flag = soapVersion == SoapProtocolVersion.Soap12;
			OperationBinding operationBinding = new OperationBinding();
			operationBinding.Name = method.Name;
			InputBinding inputBinding = new InputBinding();
			SoapBodyBinding soapBodyBinding;
			if (flag)
			{
				soapBodyBinding = new Soap12BodyBinding();
			}
			else
			{
				soapBodyBinding = new SoapBodyBinding();
			}
			soapBodyBinding.Use = SoapBindingUse.Literal;
			inputBinding.Extensions.Add(soapBodyBinding);
			if (messageName != method.Name)
			{
				inputBinding.Name = messageName;
				operationBinding.Name = messageName;
			}
			operationBinding.Input = inputBinding;
			if (method.ReturnType != typeof(void))
			{
				OutputBinding outputBinding = new OutputBinding();
				outputBinding.Extensions.Add(soapBodyBinding);
				if (messageName != method.Name)
				{
					outputBinding.Name = messageName;
				}
				operationBinding.Output = outputBinding;
			}
			SoapOperationBinding soapOperationBinding;
			if (flag)
			{
				soapOperationBinding = new Soap12OperationBinding();
			}
			else
			{
				soapOperationBinding = new SoapOperationBinding();
			}
			soapOperationBinding.Style = SoapBindingStyle.Document;
			soapOperationBinding.SoapAction = this.GetRequestAction(method);
			operationBinding.Extensions.Add(soapOperationBinding);
			return operationBinding;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x000101A8 File Offset: 0x0000F1A8
		private Service CreateService(Type service, string targetNamespace, Binding soap11Binding, Binding soap12Binding, string location)
		{
			Service service2 = new Service();
			service2.Name = service.Name;
			if (soap11Binding != null)
			{
				service2.Ports.Add(this.CreatePort(service2.Name, location, soap11Binding.Name, targetNamespace, SoapProtocolVersion.Soap11));
			}
			if (soap12Binding != null)
			{
				service2.Ports.Add(this.CreatePort(service2.Name, location, soap12Binding.Name, targetNamespace, SoapProtocolVersion.Soap12));
			}
			return service2;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00010214 File Offset: 0x0000F214
		private Port CreatePort(string soapServiceName, string location, string bindingName, string targetNamespace, SoapProtocolVersion soapVersion)
		{
			Port port = new Port();
			SoapAddressBinding soapAddressBinding;
			if (soapVersion == SoapProtocolVersion.Soap12)
			{
				soapAddressBinding = new Soap12AddressBinding();
				port.Name = soapServiceName + "Soap12";
			}
			else
			{
				soapAddressBinding = new SoapAddressBinding();
				port.Name = soapServiceName + "Soap";
			}
			port.Binding = new XmlQualifiedName(bindingName, targetNamespace);
			soapAddressBinding.Location = location;
			port.Extensions.Add(soapAddressBinding);
			return port;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00010284 File Offset: 0x0000F284
		private string GetRequestAction(MethodInfo method)
		{
			string text = string.Empty;
			foreach (object obj in method.GetCustomAttributes(true))
			{
				SoapMethodAttribute soapMethodAttribute = obj as SoapMethodAttribute;
				if (soapMethodAttribute != null)
				{
					text = soapMethodAttribute.SoapAction;
					break;
				}
			}
			return text;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000102CC File Offset: 0x0000F2CC
		private string GetResponseAction(MethodInfo method)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			object[] customAttributes = method.GetCustomAttributes(true);
			int i = 0;
			while (i < customAttributes.Length)
			{
				object obj = customAttributes[i];
				SoapMethodAttribute soapMethodAttribute = obj as SoapMethodAttribute;
				if (soapMethodAttribute != null)
				{
					text = soapMethodAttribute.SoapAction;
					text2 = soapMethodAttribute.ResponseAction;
					if (text2 == null)
					{
						text2 = text + "Response";
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			return text2;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00010334 File Offset: 0x0000F334
		private void SetAction(DocumentableItem item, string action)
		{
			if (action != null)
			{
				item.ExtensibleAttributes = Array.CreateInstance(typeof(XmlAttribute), 2) as XmlAttribute[];
				XmlDocument xmlDocument = new XmlDocument();
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("wsa", "Action", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
				xmlAttribute.InnerText = action;
				item.ExtensibleAttributes.SetValue(xmlAttribute, 0);
				XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("xmlns:wsa");
				xmlAttribute2.InnerText = "http://schemas.xmlsoap.org/ws/2004/08/addressing";
				item.ExtensibleAttributes.SetValue(xmlAttribute2, 1);
			}
		}
	}
}
