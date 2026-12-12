using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Services.Configuration;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Provides common functionality across communication protocols for generating classes for Web services. </summary>
	// Token: 0x0200004C RID: 76
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public abstract class ProtocolImporter
	{
		// Token: 0x060001EA RID: 490 RVA: 0x00007C8D File Offset: 0x00005E8D
		internal void Initialize(ServiceDescriptionImporter importer)
		{
			this.importer = importer;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionCollection" /> objects that belong to the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance that are searched for bindings from which to generate binding classes.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionCollection" /> objects that belong to the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance that are searched for bindings from which to generate binding classes.</returns>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00007C96 File Offset: 0x00005E96
		public ServiceDescriptionCollection ServiceDescriptions
		{
			get
			{
				return this.importer.ServiceDescriptions;
			}
		}

		/// <summary>Gets all the XML schemas, both abstract and concrete, used by the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance.</summary>
		/// <returns>The XML schemas, both abstract and concrete, used by the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance.</returns>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00007CA3 File Offset: 0x00005EA3
		public XmlSchemas Schemas
		{
			get
			{
				return this.importer.AllSchemas;
			}
		}

		/// <summary>Gets the abstract XML schemas used by the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance.</summary>
		/// <returns>The abstract XML schemas used by the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance</returns>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00007CB0 File Offset: 0x00005EB0
		public XmlSchemas AbstractSchemas
		{
			get
			{
				return this.importer.AbstractSchemas;
			}
		}

		/// <summary>Gets the concrete XML schemas used by the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance.</summary>
		/// <returns>The concrete XML schemas used by the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00007CBD File Offset: 0x00005EBD
		public XmlSchemas ConcreteSchemas
		{
			get
			{
				return this.importer.ConcreteSchemas;
			}
		}

		/// <summary>Gets a representation of the .NET Framework namespace of the binding classes that are being generated.</summary>
		/// <returns>A representation of the .NET Framework namespace of the binding classes that are being generated.</returns>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00007CCA File Offset: 0x00005ECA
		public CodeNamespace CodeNamespace
		{
			get
			{
				return this.codeNamespace;
			}
		}

		/// <summary>Gets a representation of the binding class that is currently being generated.</summary>
		/// <returns>A representation of the binding class that is currently being generated.</returns>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00007CD2 File Offset: 0x00005ED2
		public CodeTypeDeclaration CodeTypeDeclaration
		{
			get
			{
				return this.codeClass;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00007CDA File Offset: 0x00005EDA
		internal CodeTypeDeclarationCollection ExtraCodeClasses
		{
			get
			{
				if (this.classes == null)
				{
					this.classes = new CodeTypeDeclarationCollection();
				}
				return this.classes;
			}
		}

		/// <summary>Gets an enumeration value that indicates whether a client proxy class or an abstract server class is being generated. The values are Client and Server. The value is that of the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance's <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.Style" /> property.</summary>
		/// <returns>An enumeration value that indicates whether a client proxy class or an abstract server class is being generated. The values are Client and Server. The value is that of the associated <see cref="T:System.Web.Services.Description.ServiceDescriptionImporter" /> instance's <see cref="P:System.Web.Services.Description.ServiceDescriptionImporter.Style" /> property.</returns>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00007CF5 File Offset: 0x00005EF5
		public ServiceDescriptionImportStyle Style
		{
			get
			{
				return this.importer.Style;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Web.Services.Description.ServiceDescriptionImportWarnings" /> enumeration value that indicates the types of warnings, if any, issued by the protocol importer while generating binding classes.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescriptionImportWarnings" /> enumeration value that indicates the types of warnings, if any, issued by the protocol importer while generating binding classes.</returns>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00007D02 File Offset: 0x00005F02
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x00007D0A File Offset: 0x00005F0A
		public ServiceDescriptionImportWarnings Warnings
		{
			get
			{
				return this.warnings;
			}
			set
			{
				this.warnings = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.CodeIdentifiers" /> object that generates a unique name for the binding class that is currently being generated.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.CodeIdentifiers" /> object that generates a unique name for the binding class that is currently being generated.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00007D13 File Offset: 0x00005F13
		public CodeIdentifiers ClassNames
		{
			get
			{
				return this.importContext.TypeIdentifiers;
			}
		}

		/// <summary>Gets the name of the binding class method which that the protocol importer is currently generating.</summary>
		/// <returns>The name of the binding class method which that the protocol importer is currently generating.</returns>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00007D20 File Offset: 0x00005F20
		public string MethodName
		{
			get
			{
				return CodeIdentifier.MakeValid(XmlConvert.DecodeName(this.Operation.Name));
			}
		}

		/// <summary>Gets the name of the binding class that is currently being generated.</summary>
		/// <returns>The name of the binding class that is currently being generated.</returns>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00007D37 File Offset: 0x00005F37
		public string ClassName
		{
			get
			{
				return this.className;
			}
		}

		/// <summary>Gets a Web Services Description Language (WSDL) port that contains a reference to the binding that the protocol importer is currently processing to generate a binding class. If more than one port refers to the current binding, the current port is the one in which the binding has most recently been found.</summary>
		/// <returns>The Web Services Description Language (WSDL) port that contains a reference to the binding that the protocol importer is currently processing to generate a binding class. If more than one port refers to the current binding, the current port is the one in which the binding has most recently been found.</returns>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00007D3F File Offset: 0x00005F3F
		public Port Port
		{
			get
			{
				return this.port;
			}
		}

		/// <summary>Gets the Web Services Description Language (WSDL) <see cref="P:System.Web.Services.Description.ProtocolImporter.PortType" /> that is implemented by the binding that the protocol importer is currently processing to generate a binding class.</summary>
		/// <returns>The Web Services Description Language (WSDL) <see cref="P:System.Web.Services.Description.ProtocolImporter.PortType" /> that is implemented by the binding that the protocol importer is currently processing to generate a binding class.</returns>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00007D47 File Offset: 0x00005F47
		public PortType PortType
		{
			get
			{
				return this.portType;
			}
		}

		/// <summary>Gets the Web Services Description Language (WSDL) binding that the protocol importer is currently processing to generate a class.</summary>
		/// <returns>The Web Services Description Language (WSDL) binding that the protocol importer is currently processing to generate a class.</returns>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00007D4F File Offset: 0x00005F4F
		public Binding Binding
		{
			get
			{
				return this.binding;
			}
		}

		/// <summary>Gets the Web Services Description Language (WSDL) service that contains a reference to the binding that the protocol importer is currently processing to generate a binding class.</summary>
		/// <returns>The Web Services Description Language (WSDL) service that contains a reference to the binding that the protocol importer is currently processing to generate a binding class.</returns>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00007D57 File Offset: 0x00005F57
		public Service Service
		{
			get
			{
				return this.service;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00007D5F File Offset: 0x00005F5F
		internal ServiceDescriptionImporter ServiceImporter
		{
			get
			{
				return this.importer;
			}
		}

		/// <summary>Gets the abstract Web Services Description Language (WSDL) operation that the protocol importer is currently processing to generate a method in a binding class.</summary>
		/// <returns>The abstract Web Services Description Language (WSDL) operation that the protocol importer is currently processing to generate a method in a binding class.</returns>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00007D67 File Offset: 0x00005F67
		public Operation Operation
		{
			get
			{
				return this.operation;
			}
		}

		/// <summary>Gets the Web Services Description Language (WSDL) operation binding that the protocol importer is currently processing to generate a method in a binding class.</summary>
		/// <returns>The Web Services Description Language (WSDL) operation binding that the protocol importer is currently processing to generate a method in a binding class.</returns>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00007D6F File Offset: 0x00005F6F
		public OperationBinding OperationBinding
		{
			get
			{
				return this.operationBinding;
			}
		}

		/// <summary>Gets the Web Services Description Language (WSDL) input message for the abstract operation that the protocol importer is currently processing to generate a method in a binding class.</summary>
		/// <returns>The Web Services Description Language (WSDL) input message for the abstract operation that the protocol importer is currently processing to generate a method in a binding class.</returns>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00007D77 File Offset: 0x00005F77
		public Message InputMessage
		{
			get
			{
				return this.inputMessage;
			}
		}

		/// <summary>Gets the Web Services Description Language (WSDL) output message for the abstract operation that the protocol importer is currently processing to generate a method in a binding class.</summary>
		/// <returns>The Web Services Description Language (WSDL) output message for the abstract operation that the protocol importer is currently processing to generate a method in a binding class.</returns>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00007D7F File Offset: 0x00005F7F
		public Message OutputMessage
		{
			get
			{
				return this.outputMessage;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00007D87 File Offset: 0x00005F87
		internal ImportContext ImportContext
		{
			get
			{
				return this.importContext;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00007D8F File Offset: 0x00005F8F
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00007D97 File Offset: 0x00005F97
		internal bool IsEncodedBinding
		{
			get
			{
				return this.encodedBinding;
			}
			set
			{
				this.encodedBinding = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00007DA0 File Offset: 0x00005FA0
		internal Hashtable ExportContext
		{
			get
			{
				if (this.exportContext == null)
				{
					this.exportContext = new Hashtable();
				}
				return this.exportContext;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00007DBB File Offset: 0x00005FBB
		internal CodeIdentifiers MethodNames
		{
			get
			{
				if (this.methodNames == null)
				{
					this.methodNames = new CodeIdentifiers();
				}
				return this.methodNames;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00007DD8 File Offset: 0x00005FD8
		internal bool GenerateCode(CodeNamespace codeNamespace, ImportContext importContext, Hashtable exportContext)
		{
			this.bindingCount = 0;
			this.anyPorts = false;
			this.codeNamespace = codeNamespace;
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			foreach (object obj in this.ServiceDescriptions)
			{
				ServiceDescription serviceDescription = (ServiceDescription)obj;
				foreach (object obj2 in serviceDescription.Services)
				{
					Service service = (Service)obj2;
					foreach (object obj3 in service.Ports)
					{
						Port port = (Port)obj3;
						Binding binding = this.ServiceDescriptions.GetBinding(port.Binding);
						if (!hashtable.Contains(binding))
						{
							PortType portType = this.ServiceDescriptions.GetPortType(binding.Type);
							this.MoveToBinding(service, port, binding, portType);
							if (this.IsBindingSupported())
							{
								this.bindingCount++;
								this.anyPorts = true;
								hashtable.Add(binding, binding);
							}
							else if (binding != null)
							{
								hashtable2[binding] = binding;
							}
						}
					}
				}
			}
			if (this.bindingCount == 0)
			{
				foreach (object obj4 in this.ServiceDescriptions)
				{
					ServiceDescription serviceDescription2 = (ServiceDescription)obj4;
					foreach (object obj5 in serviceDescription2.Bindings)
					{
						Binding binding2 = (Binding)obj5;
						if (!hashtable2.Contains(binding2))
						{
							PortType portType2 = this.ServiceDescriptions.GetPortType(binding2.Type);
							this.MoveToBinding(binding2, portType2);
							if (this.IsBindingSupported())
							{
								this.bindingCount++;
							}
						}
					}
				}
			}
			if (this.bindingCount == 0)
			{
				return codeNamespace.Comments.Count > 0;
			}
			this.importContext = importContext;
			this.exportContext = exportContext;
			this.BeginNamespace();
			hashtable.Clear();
			foreach (object obj6 in this.ServiceDescriptions)
			{
				ServiceDescription serviceDescription3 = (ServiceDescription)obj6;
				if (this.anyPorts)
				{
					using (IEnumerator enumerator7 = serviceDescription3.Services.GetEnumerator())
					{
						while (enumerator7.MoveNext())
						{
							object obj7 = enumerator7.Current;
							Service service2 = (Service)obj7;
							foreach (object obj8 in service2.Ports)
							{
								Port port2 = (Port)obj8;
								Binding binding3 = this.ServiceDescriptions.GetBinding(port2.Binding);
								PortType portType3 = this.ServiceDescriptions.GetPortType(binding3.Type);
								this.MoveToBinding(service2, port2, binding3, portType3);
								if (this.IsBindingSupported() && !hashtable.Contains(binding3))
								{
									this.GenerateClassForBinding();
									hashtable.Add(binding3, binding3);
								}
							}
						}
						continue;
					}
				}
				foreach (object obj9 in serviceDescription3.Bindings)
				{
					Binding binding4 = (Binding)obj9;
					PortType portType4 = this.ServiceDescriptions.GetPortType(binding4.Type);
					this.MoveToBinding(binding4, portType4);
					if (this.IsBindingSupported())
					{
						this.GenerateClassForBinding();
					}
				}
			}
			this.EndNamespace();
			return true;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000082B4 File Offset: 0x000064B4
		private void MoveToBinding(Binding binding, PortType portType)
		{
			this.MoveToBinding(null, null, binding, portType);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000082C0 File Offset: 0x000064C0
		private void MoveToBinding(Service service, Port port, Binding binding, PortType portType)
		{
			this.service = service;
			this.port = port;
			this.portType = portType;
			this.binding = binding;
			this.encodedBinding = false;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000082E8 File Offset: 0x000064E8
		private void MoveToOperation(Operation operation)
		{
			this.operation = operation;
			this.operationBinding = null;
			foreach (object obj in this.binding.Operations)
			{
				OperationBinding operationBinding = (OperationBinding)obj;
				if (operation.IsBoundBy(operationBinding))
				{
					if (this.operationBinding != null)
					{
						throw this.OperationSyntaxException(Res.GetString("DuplicateInputOutputNames0"));
					}
					this.operationBinding = operationBinding;
				}
			}
			if (this.operationBinding == null)
			{
				throw this.OperationSyntaxException(Res.GetString("MissingBinding0"));
			}
			if (operation.Messages.Input != null && this.operationBinding.Input == null)
			{
				throw this.OperationSyntaxException(Res.GetString("MissingInputBinding0"));
			}
			if (operation.Messages.Output != null && this.operationBinding.Output == null)
			{
				throw this.OperationSyntaxException(Res.GetString("MissingOutputBinding0"));
			}
			this.inputMessage = ((operation.Messages.Input == null) ? null : this.ServiceDescriptions.GetMessage(operation.Messages.Input.Message));
			this.outputMessage = ((operation.Messages.Output == null) ? null : this.ServiceDescriptions.GetMessage(operation.Messages.Output.Message));
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00008448 File Offset: 0x00006648
		private void GenerateClassForBinding()
		{
			try
			{
				if (this.bindingCount == 1 && this.service != null && this.Style != ServiceDescriptionImportStyle.ServerInterface)
				{
					this.className = XmlConvert.DecodeName(this.service.Name);
				}
				else
				{
					this.className = this.binding.Name;
					if (this.Style == ServiceDescriptionImportStyle.ServerInterface)
					{
						this.className = "I" + CodeIdentifier.MakePascal(this.className);
					}
				}
				this.className = XmlConvert.DecodeName(this.className);
				this.className = this.ClassNames.AddUnique(CodeIdentifier.MakeValid(this.className), null);
				this.codeClass = this.BeginClass();
				int num = 0;
				int i = 0;
				while (i < this.portType.Operations.Count)
				{
					this.MoveToOperation(this.portType.Operations[i]);
					if (this.IsOperationFlowSupported(this.operation.Messages.Flow))
					{
						goto IL_015D;
					}
					switch (this.operation.Messages.Flow)
					{
					case OperationFlow.OneWay:
						this.UnsupportedOperationWarning(Res.GetString("OneWayIsNotSupported0"));
						break;
					case OperationFlow.Notification:
						this.UnsupportedOperationWarning(Res.GetString("NotificationIsNotSupported0"));
						break;
					case OperationFlow.RequestResponse:
						this.UnsupportedOperationWarning(Res.GetString("RequestResponseIsNotSupported0"));
						break;
					case OperationFlow.SolicitResponse:
						this.UnsupportedOperationWarning(Res.GetString("SolicitResponseIsNotSupported0"));
						break;
					default:
						goto IL_015D;
					}
					IL_022B:
					i++;
					continue;
					IL_015D:
					CodeMemberMethod codeMemberMethod;
					try
					{
						codeMemberMethod = this.GenerateMethod();
					}
					catch (Exception ex)
					{
						if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
						{
							throw;
						}
						throw new InvalidOperationException(Res.GetString("UnableToImportOperation1", new object[] { this.operation.Name }), ex);
					}
					if (codeMemberMethod != null)
					{
						this.AddExtensionWarningComments(this.codeClass.Comments, this.operationBinding.Extensions);
						if (this.operationBinding.Input != null)
						{
							this.AddExtensionWarningComments(this.codeClass.Comments, this.operationBinding.Input.Extensions);
						}
						if (this.operationBinding.Output != null)
						{
							this.AddExtensionWarningComments(this.codeClass.Comments, this.operationBinding.Output.Extensions);
						}
						num++;
						goto IL_022B;
					}
					goto IL_022B;
				}
				bool flag = (this.ServiceImporter.CodeGenerationOptions & CodeGenerationOptions.GenerateNewAsync) != CodeGenerationOptions.None && this.ServiceImporter.CodeGenerator.Supports(GeneratorSupport.DeclareEvents) && this.ServiceImporter.CodeGenerator.Supports(GeneratorSupport.DeclareDelegates);
				if (flag && num > 0 && this.Style == ServiceDescriptionImportStyle.Client)
				{
					CodeAttributeDeclarationCollection codeAttributeDeclarationCollection = new CodeAttributeDeclarationCollection();
					string text = "CancelAsync";
					string text2 = this.MethodNames.AddUnique(text, text);
					CodeMemberMethod codeMemberMethod2 = WebCodeGenerator.AddMethod(this.CodeTypeDeclaration, text2, new CodeFlags[1], new string[] { typeof(object).FullName }, new string[] { "userState" }, typeof(void).FullName, codeAttributeDeclarationCollection, CodeFlags.IsPublic | ((text != text2) ? ((CodeFlags)0) : CodeFlags.IsNew));
					codeMemberMethod2.Comments.Add(new CodeCommentStatement(Res.GetString("CodeRemarks"), true));
					CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), text, new CodeExpression[0]);
					codeMethodInvokeExpression.Parameters.Add(new CodeArgumentReferenceExpression("userState"));
					codeMemberMethod2.Statements.Add(codeMethodInvokeExpression);
				}
				this.EndClass();
				if (this.portType.Operations.Count == 0)
				{
					this.NoMethodsGeneratedWarning();
				}
				this.AddExtensionWarningComments(this.codeClass.Comments, this.binding.Extensions);
				if (this.port != null)
				{
					this.AddExtensionWarningComments(this.codeClass.Comments, this.port.Extensions);
				}
				this.codeNamespace.Types.Add(this.codeClass);
			}
			catch (Exception ex2)
			{
				if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
				{
					throw;
				}
				throw new InvalidOperationException(Res.GetString("UnableToImportBindingFromNamespace2", new object[]
				{
					this.binding.Name,
					this.binding.ServiceDescription.TargetNamespace
				}), ex2);
			}
		}

		/// <summary>For each unhandled extension or XML element in the input extensions collection, turns on a <see cref="F:System.Web.Services.Description.ServiceDescriptionImportWarnings.RequiredExtensionsIgnored" /> or <see cref="F:System.Web.Services.Description.ServiceDescriptionImportWarnings.OptionalExtensionsIgnored" /> warning for each unhandled extension or XML element in the input extensions collection. </summary>
		/// <param name="comments">A <see cref="T:System.CodeDom.CodeCommentStatementCollection" /> that specifies the collection of code comments to which each warning message is added.</param>
		/// <param name="extensions">A <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> that specifies the extensions or XML elements for which warnings should be generated if they are not handled.</param>
		// Token: 0x0600020B RID: 523 RVA: 0x000088C8 File Offset: 0x00006AC8
		public void AddExtensionWarningComments(CodeCommentStatementCollection comments, ServiceDescriptionFormatExtensionCollection extensions)
		{
			foreach (object obj in extensions)
			{
				if (!extensions.IsHandled(obj))
				{
					string text = null;
					string text2 = null;
					if (obj is XmlElement)
					{
						XmlElement xmlElement = (XmlElement)obj;
						text = xmlElement.LocalName;
						text2 = xmlElement.NamespaceURI;
					}
					else if (obj is ServiceDescriptionFormatExtension)
					{
						XmlFormatExtensionAttribute[] array = (XmlFormatExtensionAttribute[])obj.GetType().GetCustomAttributes(typeof(XmlFormatExtensionAttribute), false);
						if (array.Length != 0)
						{
							text = array[0].ElementName;
							text2 = array[0].Namespace;
						}
					}
					if (text != null)
					{
						if (extensions.IsRequired(obj))
						{
							this.warnings |= ServiceDescriptionImportWarnings.RequiredExtensionsIgnored;
							ProtocolImporter.AddWarningComment(comments, Res.GetString("WebServiceDescriptionIgnoredRequired", new object[] { text, text2 }));
						}
						else
						{
							this.warnings |= ServiceDescriptionImportWarnings.OptionalExtensionsIgnored;
							ProtocolImporter.AddWarningComment(comments, Res.GetString("WebServiceDescriptionIgnoredOptional", new object[] { text, text2 }));
						}
					}
				}
			}
		}

		/// <summary>Turns on an <see cref="F:System.Web.Services.Description.ServiceDescriptionImportWarnings.UnsupportedBindingsIgnored" /> warning in the <see cref="T:System.Web.Services.Description.ServiceDescriptionImportWarnings" /> enumeration obtained through the <see cref="P:System.Web.Services.Description.ProtocolImporter.Warnings" /> property. This method also adds a warning message to the comments for the class that is being generated.</summary>
		/// <param name="text">Annotation to be added to the warning message, which already indicates that the binding has been ignored.</param>
		// Token: 0x0600020C RID: 524 RVA: 0x000089F0 File Offset: 0x00006BF0
		public void UnsupportedBindingWarning(string text)
		{
			ProtocolImporter.AddWarningComment((this.codeClass == null) ? this.codeNamespace.Comments : this.codeClass.Comments, Res.GetString("TheBinding0FromNamespace1WasIgnored2", new object[]
			{
				this.Binding.Name,
				this.Binding.ServiceDescription.TargetNamespace,
				text
			}));
			this.warnings |= ServiceDescriptionImportWarnings.UnsupportedBindingsIgnored;
		}

		/// <summary>Turns on an <see cref="F:System.Web.Services.Description.ServiceDescriptionImportWarnings.UnsupportedOperationsIgnored" /> warning in the <see cref="T:System.Web.Services.Description.ServiceDescriptionImportWarnings" /> enumeration obtained through the <see cref="P:System.Web.Services.Description.ProtocolImporter.Warnings" /> property. This method also adds a warning message to the comments for the class that is being generated.</summary>
		/// <param name="text">Annotation to be added to the warning message, which already indicates that the operation binding has been ignored.</param>
		// Token: 0x0600020D RID: 525 RVA: 0x00008A68 File Offset: 0x00006C68
		public void UnsupportedOperationWarning(string text)
		{
			ProtocolImporter.AddWarningComment((this.codeClass == null) ? this.codeNamespace.Comments : this.codeClass.Comments, Res.GetString("TheOperation0FromNamespace1WasIgnored2", new object[]
			{
				this.operation.Name,
				this.operation.PortType.ServiceDescription.TargetNamespace,
				text
			}));
			this.warnings |= ServiceDescriptionImportWarnings.UnsupportedOperationsIgnored;
		}

		/// <summary>Turns on an <see cref="F:System.Web.Services.Description.ServiceDescriptionImportWarnings.UnsupportedOperationsIgnored" /> warning in the <see cref="T:System.Web.Services.Description.ServiceDescriptionImportWarnings" /> enumeration obtained through the <see cref="P:System.Web.Services.Description.ProtocolImporter.Warnings" /> property. This method also adds a warning message to the comments for the class that is being generated.</summary>
		/// <param name="text">Annotation to be added to the warning message, which already indicates that the operation binding has been ignored.</param>
		// Token: 0x0600020E RID: 526 RVA: 0x00008AE4 File Offset: 0x00006CE4
		public void UnsupportedOperationBindingWarning(string text)
		{
			ProtocolImporter.AddWarningComment((this.codeClass == null) ? this.codeNamespace.Comments : this.codeClass.Comments, Res.GetString("TheOperationBinding0FromNamespace1WasIgnored", new object[]
			{
				this.operationBinding.Name,
				this.operationBinding.Binding.ServiceDescription.TargetNamespace,
				text
			}));
			this.warnings |= ServiceDescriptionImportWarnings.UnsupportedOperationsIgnored;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00008B5E File Offset: 0x00006D5E
		private void NoMethodsGeneratedWarning()
		{
			ProtocolImporter.AddWarningComment(this.codeClass.Comments, Res.GetString("NoMethodsWereFoundInTheWSDLForThisProtocol"));
			this.warnings |= ServiceDescriptionImportWarnings.NoMethodsGenerated;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00008B89 File Offset: 0x00006D89
		internal static void AddWarningComment(CodeCommentStatementCollection comments, string text)
		{
			comments.Add(new CodeCommentStatement(Res.GetString("CodegenWarningDetails", new object[] { text })));
		}

		/// <summary>Produces an Exception indicating that the current <see cref="P:System.Web.Services.Description.ProtocolImporter.Operation" /> instance for which a binding class is being generated is invalid within the target namespace.</summary>
		/// <param name="text">Annotation to be added to the exception message, which already indicates that the operation syntax is invalid.</param>
		/// <returns>An Exception indicating that the current <see cref="P:System.Web.Services.Description.ProtocolImporter.Operation" /> instance for which a binding class is being generated is invalid within the target namespace.</returns>
		// Token: 0x06000211 RID: 529 RVA: 0x00008BAC File Offset: 0x00006DAC
		public Exception OperationSyntaxException(string text)
		{
			return new Exception(Res.GetString("TheOperationFromNamespaceHadInvalidSyntax3", new object[]
			{
				this.operation.Name,
				this.operation.PortType.Name,
				this.operation.PortType.ServiceDescription.TargetNamespace,
				text
			}));
		}

		/// <summary>Produces an Exception indicating that the current <see cref="P:System.Web.Services.Description.ProtocolImporter.OperationBinding" /> instance for which a binding class is being generated is invalid within the target namespace.</summary>
		/// <param name="text">Annotation to be added to the exception message, which already indicates that the operation binding syntax is invalid.</param>
		/// <returns>An Exception indicating that the current <see cref="P:System.Web.Services.Description.ProtocolImporter.OperationBinding" /> instance for which a binding class is being generated is invalid within the target namespace.</returns>
		// Token: 0x06000212 RID: 530 RVA: 0x00008C0C File Offset: 0x00006E0C
		public Exception OperationBindingSyntaxException(string text)
		{
			return new Exception(Res.GetString("TheOperationBindingFromNamespaceHadInvalid3", new object[]
			{
				this.operationBinding.Name,
				this.operationBinding.Binding.ServiceDescription.TargetNamespace,
				text
			}));
		}

		/// <summary>Abstract property that concrete derived classes must implement to get the name of the protocol being used.</summary>
		/// <returns>The name of the protocol being used.</returns>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000213 RID: 531
		public abstract string ProtocolName { get; }

		/// <summary>When overridden in a derived class, performs namespace-wide initialization during code generation.</summary>
		// Token: 0x06000214 RID: 532 RVA: 0x00008C58 File Offset: 0x00006E58
		protected virtual void BeginNamespace()
		{
			this.MethodNames.Clear();
		}

		/// <summary>When overridden in a derived class, determines whether a class can be generated for the current binding.</summary>
		/// <returns>True if the binding is supported; otherwise false.</returns>
		// Token: 0x06000215 RID: 533
		protected abstract bool IsBindingSupported();

		/// <summary>When overridden in a derived class, determines whether the current operation's operation flow is supported.</summary>
		/// <param name="flow">An <see cref="T:System.Web.Services.Description.OperationFlow" />  enumeration value that represents a transmission pattern.</param>
		/// <returns>True if the current operation's operation flow is supported.</returns>
		// Token: 0x06000216 RID: 534
		protected abstract bool IsOperationFlowSupported(OperationFlow flow);

		/// <summary>When overridden in a derived class, initializes the generation of a binding class.</summary>
		/// <returns>The generated class.</returns>
		// Token: 0x06000217 RID: 535
		protected abstract CodeTypeDeclaration BeginClass();

		/// <summary>When overridden in a derived class, generates method code for binding classes.</summary>
		/// <returns>The generated method.</returns>
		// Token: 0x06000218 RID: 536
		protected abstract CodeMemberMethod GenerateMethod();

		/// <summary>When overridden in a derived class, processes a binding class.</summary>
		// Token: 0x06000219 RID: 537 RVA: 0x0000722D File Offset: 0x0000542D
		protected virtual void EndClass()
		{
		}

		/// <summary>When overridden in a derived class, performs processing for an entire namespace.</summary>
		// Token: 0x0600021A RID: 538 RVA: 0x00008C68 File Offset: 0x00006E68
		protected virtual void EndNamespace()
		{
			if (this.classes != null)
			{
				foreach (object obj in this.classes)
				{
					CodeTypeDeclaration codeTypeDeclaration = (CodeTypeDeclaration)obj;
					this.codeNamespace.Types.Add(codeTypeDeclaration);
				}
			}
			CodeGenerator.ValidateIdentifiers(this.codeNamespace);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00008CE0 File Offset: 0x00006EE0
		internal static string UniqueName(string baseName, string[] scope)
		{
			CodeIdentifiers codeIdentifiers = new CodeIdentifiers();
			for (int i = 0; i < scope.Length; i++)
			{
				codeIdentifiers.AddUnique(scope[i], scope[i]);
			}
			return codeIdentifiers.AddUnique(baseName, baseName);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00008D18 File Offset: 0x00006F18
		internal static string MethodSignature(string methodName, string returnType, CodeFlags[] parameterFlags, string[] parameterTypes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(returnType);
			stringBuilder.Append(" ");
			stringBuilder.Append(methodName);
			stringBuilder.Append(" (");
			for (int i = 0; i < parameterTypes.Length; i++)
			{
				if ((parameterFlags[i] & CodeFlags.IsByRef) != (CodeFlags)0)
				{
					stringBuilder.Append("ref ");
				}
				else if ((parameterFlags[i] & CodeFlags.IsOut) != (CodeFlags)0)
				{
					stringBuilder.Append("out ");
				}
				stringBuilder.Append(parameterTypes[i]);
				if (i > 0)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x04000277 RID: 631
		private ServiceDescriptionImporter importer;

		// Token: 0x04000278 RID: 632
		private CodeNamespace codeNamespace;

		// Token: 0x04000279 RID: 633
		private CodeIdentifiers methodNames;

		// Token: 0x0400027A RID: 634
		private CodeTypeDeclaration codeClass;

		// Token: 0x0400027B RID: 635
		private CodeTypeDeclarationCollection classes;

		// Token: 0x0400027C RID: 636
		private ServiceDescriptionImportWarnings warnings;

		// Token: 0x0400027D RID: 637
		private Port port;

		// Token: 0x0400027E RID: 638
		private PortType portType;

		// Token: 0x0400027F RID: 639
		private Binding binding;

		// Token: 0x04000280 RID: 640
		private Operation operation;

		// Token: 0x04000281 RID: 641
		private OperationBinding operationBinding;

		// Token: 0x04000282 RID: 642
		private bool encodedBinding;

		// Token: 0x04000283 RID: 643
		private ImportContext importContext;

		// Token: 0x04000284 RID: 644
		private Hashtable exportContext;

		// Token: 0x04000285 RID: 645
		private Service service;

		// Token: 0x04000286 RID: 646
		private Message inputMessage;

		// Token: 0x04000287 RID: 647
		private Message outputMessage;

		// Token: 0x04000288 RID: 648
		private string className;

		// Token: 0x04000289 RID: 649
		private int bindingCount;

		// Token: 0x0400028A RID: 650
		private bool anyPorts;
	}
}
