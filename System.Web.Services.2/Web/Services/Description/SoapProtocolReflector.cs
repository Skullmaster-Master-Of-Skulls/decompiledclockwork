using System;
using System.Collections;
using System.Reflection;
using System.Web.Services.Configuration;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x02000097 RID: 151
	internal class SoapProtocolReflector : ProtocolReflector
	{
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0002DE54 File Offset: 0x0002C054
		internal override WsiProfiles ConformsTo
		{
			get
			{
				return WsiProfiles.BasicProfile1_1;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0002B7A0 File Offset: 0x000299A0
		public override string ProtocolName
		{
			get
			{
				return "Soap";
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0002DE57 File Offset: 0x0002C057
		internal SoapReflectedMethod SoapMethod
		{
			get
			{
				return this.soapMethod;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0002DE60 File Offset: 0x0002C060
		internal SoapReflectionImporter SoapImporter
		{
			get
			{
				SoapReflectionImporter soapReflectionImporter = base.ReflectionContext[typeof(SoapReflectionImporter)] as SoapReflectionImporter;
				if (soapReflectionImporter == null)
				{
					soapReflectionImporter = SoapReflector.CreateSoapImporter(base.DefaultNamespace, SoapReflector.ServiceDefaultIsEncoded(base.ServiceType));
					base.ReflectionContext[typeof(SoapReflectionImporter)] = soapReflectionImporter;
				}
				return soapReflectionImporter;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0002DEBC File Offset: 0x0002C0BC
		internal SoapSchemaExporter SoapExporter
		{
			get
			{
				SoapSchemaExporter soapSchemaExporter = base.ReflectionContext[typeof(SoapSchemaExporter)] as SoapSchemaExporter;
				if (soapSchemaExporter == null)
				{
					soapSchemaExporter = new SoapSchemaExporter(base.ServiceDescription.Types.Schemas);
					base.ReflectionContext[typeof(SoapSchemaExporter)] = soapSchemaExporter;
				}
				return soapSchemaExporter;
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0002DF14 File Offset: 0x0002C114
		protected override bool ReflectMethod()
		{
			this.soapMethod = base.ReflectionContext[base.Method] as SoapReflectedMethod;
			if (this.soapMethod == null)
			{
				this.soapMethod = SoapReflector.ReflectMethod(base.Method, false, base.ReflectionImporter, this.SoapImporter, base.DefaultNamespace);
				base.ReflectionContext[base.Method] = this.soapMethod;
				this.soapMethod.portType = ((base.Binding != null) ? base.Binding.Type : null);
			}
			WebMethodAttribute methodAttribute = base.Method.MethodAttribute;
			base.OperationBinding.Extensions.Add(this.CreateSoapOperationBinding(this.soapMethod.rpc ? SoapBindingStyle.Rpc : SoapBindingStyle.Document, this.soapMethod.action));
			this.CreateMessage(this.soapMethod.rpc, this.soapMethod.use, this.soapMethod.paramStyle, base.InputMessage, base.OperationBinding.Input, this.soapMethod.requestMappings);
			if (!this.soapMethod.oneWay)
			{
				this.CreateMessage(this.soapMethod.rpc, this.soapMethod.use, this.soapMethod.paramStyle, base.OutputMessage, base.OperationBinding.Output, this.soapMethod.responseMappings);
			}
			this.CreateHeaderMessages(this.soapMethod.name, this.soapMethod.use, this.soapMethod.inHeaderMappings, this.soapMethod.outHeaderMappings, this.soapMethod.headers, this.soapMethod.rpc);
			if (this.soapMethod.rpc && this.soapMethod.use == SoapBindingUse.Encoded && this.soapMethod.methodInfo.OutParameters.Length != 0)
			{
				base.Operation.ParameterOrder = SoapProtocolReflector.GetParameterOrder(this.soapMethod.methodInfo);
			}
			this.AllowExtensionsToReflectMethod();
			return true;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0002E10B File Offset: 0x0002C30B
		protected override void ReflectDescription()
		{
			this.AllowExtensionsToReflectDescription();
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0002E114 File Offset: 0x0002C314
		private void CreateHeaderMessages(string methodName, SoapBindingUse use, XmlMembersMapping inHeaderMappings, XmlMembersMapping outHeaderMappings, SoapReflectedHeader[] headers, bool rpc)
		{
			if (use == SoapBindingUse.Encoded)
			{
				this.SoapExporter.ExportMembersMapping(inHeaderMappings, false);
				if (outHeaderMappings != null)
				{
					this.SoapExporter.ExportMembersMapping(outHeaderMappings, false);
				}
			}
			else
			{
				base.SchemaExporter.ExportMembersMapping(inHeaderMappings);
				if (outHeaderMappings != null)
				{
					base.SchemaExporter.ExportMembersMapping(outHeaderMappings);
				}
			}
			CodeIdentifiers codeIdentifiers = new CodeIdentifiers();
			int num = 0;
			int num2 = 0;
			foreach (SoapReflectedHeader soapReflectedHeader in headers)
			{
				if (soapReflectedHeader.custom)
				{
					XmlMemberMapping xmlMemberMapping;
					if ((soapReflectedHeader.direction & SoapHeaderDirection.In) != (SoapHeaderDirection)0)
					{
						xmlMemberMapping = inHeaderMappings[num++];
						if (soapReflectedHeader.direction != SoapHeaderDirection.In)
						{
							num2++;
						}
					}
					else
					{
						xmlMemberMapping = outHeaderMappings[num2++];
					}
					MessagePart messagePart = new MessagePart();
					messagePart.Name = xmlMemberMapping.XsdElementName;
					if (use == SoapBindingUse.Encoded)
					{
						messagePart.Type = new XmlQualifiedName(xmlMemberMapping.TypeName, xmlMemberMapping.TypeNamespace);
					}
					else
					{
						messagePart.Element = new XmlQualifiedName(xmlMemberMapping.XsdElementName, xmlMemberMapping.Namespace);
					}
					Message message = new Message();
					message.Name = codeIdentifiers.AddUnique(methodName + messagePart.Name, message);
					message.Parts.Add(messagePart);
					base.HeaderMessages.Add(message);
					ServiceDescriptionFormatExtension serviceDescriptionFormatExtension = this.CreateSoapHeaderBinding(new XmlQualifiedName(message.Name, base.Binding.ServiceDescription.TargetNamespace), messagePart.Name, rpc ? xmlMemberMapping.Namespace : null, use);
					if ((soapReflectedHeader.direction & SoapHeaderDirection.In) != (SoapHeaderDirection)0)
					{
						base.OperationBinding.Input.Extensions.Add(serviceDescriptionFormatExtension);
					}
					if ((soapReflectedHeader.direction & SoapHeaderDirection.Out) != (SoapHeaderDirection)0)
					{
						base.OperationBinding.Output.Extensions.Add(serviceDescriptionFormatExtension);
					}
					if ((soapReflectedHeader.direction & SoapHeaderDirection.Fault) != (SoapHeaderDirection)0)
					{
						if (this.soapMethod.IsClaimsConformance)
						{
							throw new InvalidOperationException(Res.GetString("BPConformanceHeaderFault", new object[]
							{
								this.soapMethod.methodInfo.ToString(),
								this.soapMethod.methodInfo.DeclaringType.FullName,
								"Direction",
								typeof(SoapHeaderDirection).Name,
								SoapHeaderDirection.Fault.ToString()
							}));
						}
						base.OperationBinding.Output.Extensions.Add(serviceDescriptionFormatExtension);
					}
				}
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0002E37C File Offset: 0x0002C57C
		private void CreateMessage(bool rpc, SoapBindingUse use, SoapParameterStyle paramStyle, Message message, MessageBinding messageBinding, XmlMembersMapping members)
		{
			bool flag = paramStyle != SoapParameterStyle.Bare;
			if (use == SoapBindingUse.Encoded)
			{
				this.CreateEncodedMessage(message, messageBinding, members, flag && !rpc);
				return;
			}
			this.CreateLiteralMessage(message, messageBinding, members, flag && !rpc, rpc);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0002E3C4 File Offset: 0x0002C5C4
		private void CreateEncodedMessage(Message message, MessageBinding messageBinding, XmlMembersMapping members, bool wrapped)
		{
			this.SoapExporter.ExportMembersMapping(members, wrapped);
			if (wrapped)
			{
				MessagePart messagePart = new MessagePart();
				messagePart.Name = "parameters";
				messagePart.Type = new XmlQualifiedName(members.TypeName, members.TypeNamespace);
				message.Parts.Add(messagePart);
			}
			else
			{
				for (int i = 0; i < members.Count; i++)
				{
					XmlMemberMapping xmlMemberMapping = members[i];
					MessagePart messagePart2 = new MessagePart();
					messagePart2.Name = xmlMemberMapping.XsdElementName;
					messagePart2.Type = new XmlQualifiedName(xmlMemberMapping.TypeName, xmlMemberMapping.TypeNamespace);
					message.Parts.Add(messagePart2);
				}
			}
			messageBinding.Extensions.Add(this.CreateSoapBodyBinding(SoapBindingUse.Encoded, members.Namespace));
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0002E484 File Offset: 0x0002C684
		private void CreateLiteralMessage(Message message, MessageBinding messageBinding, XmlMembersMapping members, bool wrapped, bool rpc)
		{
			if (members.Count == 1 && members[0].Any && members[0].ElementName.Length == 0 && !wrapped)
			{
				string text = base.SchemaExporter.ExportAnyType(members[0].Namespace);
				MessagePart messagePart = new MessagePart();
				messagePart.Name = members[0].MemberName;
				messagePart.Type = new XmlQualifiedName(text, members[0].Namespace);
				message.Parts.Add(messagePart);
			}
			else
			{
				base.SchemaExporter.ExportMembersMapping(members, !rpc);
				if (wrapped)
				{
					MessagePart messagePart2 = new MessagePart();
					messagePart2.Name = "parameters";
					messagePart2.Element = new XmlQualifiedName(members.XsdElementName, members.Namespace);
					message.Parts.Add(messagePart2);
				}
				else
				{
					for (int i = 0; i < members.Count; i++)
					{
						XmlMemberMapping xmlMemberMapping = members[i];
						MessagePart messagePart3 = new MessagePart();
						if (rpc)
						{
							if (xmlMemberMapping.TypeName == null || xmlMemberMapping.TypeName.Length == 0)
							{
								throw new InvalidOperationException(Res.GetString("WsdlGenRpcLitAnonimousType", new object[]
								{
									base.Method.DeclaringType.Name,
									base.Method.Name,
									xmlMemberMapping.MemberName
								}));
							}
							messagePart3.Name = xmlMemberMapping.XsdElementName;
							messagePart3.Type = new XmlQualifiedName(xmlMemberMapping.TypeName, xmlMemberMapping.TypeNamespace);
						}
						else
						{
							messagePart3.Name = XmlConvert.EncodeLocalName(xmlMemberMapping.MemberName);
							messagePart3.Element = new XmlQualifiedName(xmlMemberMapping.XsdElementName, xmlMemberMapping.Namespace);
						}
						message.Parts.Add(messagePart3);
					}
				}
			}
			messageBinding.Extensions.Add(this.CreateSoapBodyBinding(SoapBindingUse.Literal, rpc ? members.Namespace : null));
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0002E674 File Offset: 0x0002C874
		private static string[] GetParameterOrder(LogicalMethodInfo methodInfo)
		{
			ParameterInfo[] parameters = methodInfo.Parameters;
			string[] array = new string[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = parameters[i].Name;
			}
			return array;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0002E6AB File Offset: 0x0002C8AB
		protected override string ReflectMethodBinding()
		{
			return SoapReflector.GetSoapMethodBinding(base.Method);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0002E6B8 File Offset: 0x0002C8B8
		protected override void BeginClass()
		{
			if (base.Binding != null)
			{
				SoapBindingStyle soapBindingStyle;
				if (SoapReflector.GetSoapServiceAttribute(base.ServiceType) is SoapRpcServiceAttribute)
				{
					soapBindingStyle = SoapBindingStyle.Rpc;
				}
				else
				{
					soapBindingStyle = SoapBindingStyle.Document;
				}
				base.Binding.Extensions.Add(this.CreateSoapBinding(soapBindingStyle));
				SoapReflector.IncludeTypes(base.Methods, this.SoapImporter);
			}
			base.Port.Extensions.Add(this.CreateSoapAddressBinding(base.ServiceUrl));
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0002E72C File Offset: 0x0002C92C
		private void AllowExtensionsToReflectMethod()
		{
			if (this.extensions == null)
			{
				TypeElementCollection soapExtensionReflectorTypes = WebServicesSection.Current.SoapExtensionReflectorTypes;
				this.extensions = new SoapExtensionReflector[soapExtensionReflectorTypes.Count];
				for (int i = 0; i < this.extensions.Length; i++)
				{
					SoapExtensionReflector soapExtensionReflector = (SoapExtensionReflector)Activator.CreateInstance(soapExtensionReflectorTypes[i].Type);
					soapExtensionReflector.ReflectionContext = this;
					this.extensions[i] = soapExtensionReflector;
				}
			}
			foreach (SoapExtensionReflector soapExtensionReflector2 in this.extensions)
			{
				soapExtensionReflector2.ReflectMethod();
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0002E7C0 File Offset: 0x0002C9C0
		private void AllowExtensionsToReflectDescription()
		{
			if (this.extensions == null)
			{
				TypeElementCollection soapExtensionReflectorTypes = WebServicesSection.Current.SoapExtensionReflectorTypes;
				this.extensions = new SoapExtensionReflector[soapExtensionReflectorTypes.Count];
				for (int i = 0; i < this.extensions.Length; i++)
				{
					SoapExtensionReflector soapExtensionReflector = (SoapExtensionReflector)Activator.CreateInstance(soapExtensionReflectorTypes[i].Type);
					soapExtensionReflector.ReflectionContext = this;
					this.extensions[i] = soapExtensionReflector;
				}
			}
			foreach (SoapExtensionReflector soapExtensionReflector2 in this.extensions)
			{
				soapExtensionReflector2.ReflectDescription();
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0002E854 File Offset: 0x0002CA54
		protected virtual SoapBinding CreateSoapBinding(SoapBindingStyle style)
		{
			return new SoapBinding
			{
				Transport = "http://schemas.xmlsoap.org/soap/http",
				Style = style
			};
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0002E87C File Offset: 0x0002CA7C
		protected virtual SoapAddressBinding CreateSoapAddressBinding(string serviceUrl)
		{
			SoapAddressBinding soapAddress = new SoapAddressBinding();
			soapAddress.Location = serviceUrl;
			if (base.UriFixups != null)
			{
				base.UriFixups.Add(delegate(Uri current)
				{
					soapAddress.Location = DiscoveryServerType.CombineUris(current, soapAddress.Location);
				});
			}
			return soapAddress;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0002E8CC File Offset: 0x0002CACC
		protected virtual SoapOperationBinding CreateSoapOperationBinding(SoapBindingStyle style, string action)
		{
			return new SoapOperationBinding
			{
				SoapAction = action,
				Style = style
			};
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0002E8F0 File Offset: 0x0002CAF0
		protected virtual SoapBodyBinding CreateSoapBodyBinding(SoapBindingUse use, string ns)
		{
			SoapBodyBinding soapBodyBinding = new SoapBodyBinding();
			soapBodyBinding.Use = use;
			if (use == SoapBindingUse.Encoded)
			{
				soapBodyBinding.Encoding = "http://schemas.xmlsoap.org/soap/encoding/";
			}
			soapBodyBinding.Namespace = ns;
			return soapBodyBinding;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0002AAA9 File Offset: 0x00028CA9
		protected virtual SoapHeaderBinding CreateSoapHeaderBinding(XmlQualifiedName message, string partName, SoapBindingUse use)
		{
			return this.CreateSoapHeaderBinding(message, partName, null, use);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0002E924 File Offset: 0x0002CB24
		protected virtual SoapHeaderBinding CreateSoapHeaderBinding(XmlQualifiedName message, string partName, string ns, SoapBindingUse use)
		{
			SoapHeaderBinding soapHeaderBinding = new SoapHeaderBinding();
			soapHeaderBinding.Message = message;
			soapHeaderBinding.Part = partName;
			soapHeaderBinding.Use = use;
			if (use == SoapBindingUse.Encoded)
			{
				soapHeaderBinding.Encoding = "http://schemas.xmlsoap.org/soap/encoding/";
				soapHeaderBinding.Namespace = ns;
			}
			return soapHeaderBinding;
		}

		// Token: 0x0400043E RID: 1086
		private ArrayList mappings = new ArrayList();

		// Token: 0x0400043F RID: 1087
		private SoapExtensionReflector[] extensions;

		// Token: 0x04000440 RID: 1088
		private SoapReflectedMethod soapMethod;
	}
}
