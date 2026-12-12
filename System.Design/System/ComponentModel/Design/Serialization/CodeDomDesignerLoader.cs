using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Specialized;
using System.Design;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Internal.Performance;

namespace System.ComponentModel.Design.Serialization
{
	/// <summary>Provides the base class for implementing a CodeDOM-based designer loader.</summary>
	// Token: 0x020001F0 RID: 496
	[SecurityCritical]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class CodeDomDesignerLoader : BasicDesignerLoader, INameCreationService, IDesignerSerializationService
	{
		/// <summary>Gets the <see cref="P:System.ComponentModel.Design.Serialization.CodeDomDesignerLoader.CodeDomProvider" /> this designer loader will use.</summary>
		/// <returns>The <see cref="P:System.ComponentModel.Design.Serialization.CodeDomDesignerLoader.CodeDomProvider" /> this designer loader will use</returns>
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060012A9 RID: 4777
		protected abstract CodeDomProvider CodeDomProvider { get; }

		/// <summary>Gets the type resolution service to be used with this designer loader.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.Design.ITypeResolutionService" /> that the CodeDOM serializers will use when resolving types.</returns>
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060012AA RID: 4778
		protected abstract ITypeResolutionService TypeResolutionService { get; }

		// Token: 0x060012AB RID: 4779 RVA: 0x0006C514 File Offset: 0x0006A714
		private void ClearDocument()
		{
			if (this._documentType != null)
			{
				base.LoaderHost.RemoveService(typeof(CodeTypeDeclaration));
				this._documentType = null;
				this._documentNamespace = null;
				this._documentCompileUnit = null;
				this._rootSerializer = null;
				this._typeSerializer = null;
			}
		}

		/// <summary>Releases the resources used by the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomDesignerLoader" /> class.</summary>
		// Token: 0x060012AC RID: 4780 RVA: 0x0006C564 File Offset: 0x0006A764
		public override void Dispose()
		{
			IDesignerHost designerHost = base.GetService(typeof(IDesignerHost)) as IDesignerHost;
			IComponentChangeService componentChangeService = base.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
			if (componentChangeService != null)
			{
				componentChangeService.ComponentRemoved -= this.OnComponentRemoved;
				componentChangeService.ComponentRename -= this.OnComponentRename;
			}
			if (designerHost != null)
			{
				designerHost.RemoveService(typeof(INameCreationService));
				designerHost.RemoveService(typeof(IDesignerSerializationService));
				designerHost.RemoveService(typeof(ComponentSerializationService));
				if (this._state[CodeDomDesignerLoader.StateOwnTypeResolution])
				{
					designerHost.RemoveService(typeof(ITypeResolutionService));
					this._state[CodeDomDesignerLoader.StateOwnTypeResolution] = false;
				}
			}
			if (this._extenderProviderService != null)
			{
				foreach (IExtenderProvider extenderProvider in this._extenderProviders)
				{
					this._extenderProviderService.RemoveExtenderProvider(extenderProvider);
				}
			}
			base.Dispose();
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x0006C660 File Offset: 0x0006A860
		private bool HasRootDesignerAttribute(Type t)
		{
			AttributeCollection attributes = TypeDescriptor.GetAttributes(t);
			for (int i = 0; i < attributes.Count; i++)
			{
				DesignerAttribute designerAttribute = attributes[i] as DesignerAttribute;
				if (designerAttribute != null)
				{
					Type type = Type.GetType(designerAttribute.DesignerBaseTypeName);
					if (type != null && type == typeof(IRootDesigner))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x0006C6C0 File Offset: 0x0006A8C0
		private void EnsureDocument(IDesignerSerializationManager manager)
		{
			if (this._documentCompileUnit == null)
			{
				this._documentCompileUnit = this.Parse();
				if (this._documentCompileUnit == null)
				{
					throw new NotSupportedException(SR.GetString("CodeDomDesignerLoaderNoLanguageSupport"))
					{
						HelpLink = "CodeDomDesignerLoaderNoLanguageSupport"
					};
				}
			}
			if (this._documentType == null)
			{
				ArrayList arrayList = null;
				bool flag = true;
				if (this._documentCompileUnit.UserData[typeof(InvalidOperationException)] != null)
				{
					InvalidOperationException ex = this._documentCompileUnit.UserData[typeof(InvalidOperationException)] as InvalidOperationException;
					if (ex != null)
					{
						this._documentCompileUnit = null;
						throw ex;
					}
				}
				foreach (object obj in this._documentCompileUnit.Namespaces)
				{
					CodeNamespace codeNamespace = (CodeNamespace)obj;
					foreach (object obj2 in codeNamespace.Types)
					{
						CodeTypeDeclaration codeTypeDeclaration = (CodeTypeDeclaration)obj2;
						Type type = null;
						foreach (object obj3 in codeTypeDeclaration.BaseTypes)
						{
							CodeTypeReference codeTypeReference = (CodeTypeReference)obj3;
							Type type2 = base.LoaderHost.GetType(CodeDomSerializerBase.GetTypeNameFromCodeTypeReference(manager, codeTypeReference));
							if (type2 != null && !type2.IsInterface)
							{
								type = type2;
								break;
							}
							if (type2 == null)
							{
								if (arrayList == null)
								{
									arrayList = new ArrayList();
								}
								arrayList.Add(SR.GetString("CodeDomDesignerLoaderDocumentFailureTypeNotFound", new object[] { codeTypeDeclaration.Name, codeTypeReference.BaseType }));
							}
						}
						if (type != null)
						{
							bool flag2 = false;
							AttributeCollection attributes = TypeDescriptor.GetAttributes(type);
							foreach (object obj4 in attributes)
							{
								Attribute attribute = (Attribute)obj4;
								if (attribute is RootDesignerSerializerAttribute)
								{
									RootDesignerSerializerAttribute rootDesignerSerializerAttribute = (RootDesignerSerializerAttribute)attribute;
									string serializerBaseTypeName = rootDesignerSerializerAttribute.SerializerBaseTypeName;
									if (serializerBaseTypeName != null && base.LoaderHost.GetType(serializerBaseTypeName) == typeof(CodeDomSerializer))
									{
										Type type3 = base.LoaderHost.GetType(rootDesignerSerializerAttribute.SerializerTypeName);
										if (type3 != null && type3 != typeof(RootCodeDomSerializer))
										{
											flag2 = true;
											if (flag)
											{
												this._rootSerializer = (CodeDomSerializer)Activator.CreateInstance(type3, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null);
												break;
											}
											throw new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderSerializerTypeNotFirstType", new object[] { codeTypeDeclaration.Name }));
										}
									}
								}
							}
							if (this._rootSerializer == null && this.HasRootDesignerAttribute(type))
							{
								this._typeSerializer = manager.GetSerializer(type, typeof(TypeCodeDomSerializer)) as TypeCodeDomSerializer;
								if (!flag && this._typeSerializer != null)
								{
									this._typeSerializer = null;
									this._documentCompileUnit = null;
									throw new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderSerializerTypeNotFirstType", new object[] { codeTypeDeclaration.Name }));
								}
							}
							if (this._rootSerializer == null && this._typeSerializer == null)
							{
								if (arrayList == null)
								{
									arrayList = new ArrayList();
								}
								if (flag2)
								{
									arrayList.Add(SR.GetString("CodeDomDesignerLoaderDocumentFailureTypeDesignerNotInstalled", new object[] { codeTypeDeclaration.Name, type.FullName }));
								}
								else
								{
									arrayList.Add(SR.GetString("CodeDomDesignerLoaderDocumentFailureTypeNotDesignable", new object[] { codeTypeDeclaration.Name, type.FullName }));
								}
							}
						}
						if (this._rootSerializer != null || this._typeSerializer != null)
						{
							this._documentNamespace = codeNamespace;
							this._documentType = codeTypeDeclaration;
							break;
						}
						flag = false;
					}
					if (this._documentType != null)
					{
						break;
					}
				}
				if (this._documentType == null)
				{
					this._documentCompileUnit = null;
					Exception ex2;
					if (arrayList != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (object obj5 in arrayList)
						{
							string text = (string)obj5;
							stringBuilder.Append("\r\n");
							stringBuilder.Append(text);
						}
						ex2 = new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderNoRootSerializerWithFailures", new object[] { stringBuilder.ToString() }));
						ex2.HelpLink = "CodeDomDesignerLoaderNoRootSerializer";
					}
					else
					{
						ex2 = new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderNoRootSerializer"));
						ex2.HelpLink = "CodeDomDesignerLoaderNoRootSerializer";
					}
					throw ex2;
				}
				base.LoaderHost.AddService(typeof(CodeTypeDeclaration), this._documentType);
			}
			CodeDomDesignerLoader.codemarkers.CodeMarker(7526);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0006CC18 File Offset: 0x0006AE18
		private bool IntegrateSerializedTree(IDesignerSerializationManager manager, CodeTypeDeclaration newDecl)
		{
			this.EnsureDocument(manager);
			CodeTypeDeclaration documentType = this._documentType;
			bool flag = false;
			bool flag2 = false;
			CodeDomProvider codeDomProvider = this.CodeDomProvider;
			if (codeDomProvider != null)
			{
				flag = (codeDomProvider.LanguageOptions & LanguageOptions.CaseInsensitive) > LanguageOptions.None;
			}
			if (!string.Equals(documentType.Name, newDecl.Name, flag ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
			{
				documentType.Name = newDecl.Name;
				flag2 = true;
			}
			if (!documentType.Attributes.Equals(newDecl.Attributes))
			{
				documentType.Attributes = newDecl.Attributes;
				flag2 = true;
			}
			int num = 0;
			bool flag3 = false;
			int num2 = 0;
			bool flag4 = false;
			IDictionary dictionary = new HybridDictionary(documentType.Members.Count, flag);
			int count = documentType.Members.Count;
			for (int i = 0; i < count; i++)
			{
				CodeTypeMember codeTypeMember = documentType.Members[i];
				string text;
				if (codeTypeMember is CodeConstructor)
				{
					text = ".ctor";
				}
				else if (codeTypeMember is CodeTypeConstructor)
				{
					text = ".cctor";
				}
				else
				{
					text = codeTypeMember.Name;
				}
				dictionary[text] = i;
				if (codeTypeMember is CodeMemberField)
				{
					if (!flag3)
					{
						num = i;
					}
				}
				else if (num > 0)
				{
					flag3 = true;
				}
				if (codeTypeMember is CodeMemberMethod)
				{
					if (!flag4)
					{
						num2 = i;
					}
				}
				else if (num2 > 0)
				{
					flag4 = true;
				}
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in newDecl.Members)
			{
				CodeTypeMember codeTypeMember2 = (CodeTypeMember)obj;
				string text2;
				if (codeTypeMember2 is CodeConstructor)
				{
					text2 = ".ctor";
				}
				else
				{
					text2 = codeTypeMember2.Name;
				}
				object obj2 = dictionary[text2];
				if (obj2 != null)
				{
					int num3 = (int)obj2;
					CodeTypeMember codeTypeMember3 = documentType.Members[num3];
					if (codeTypeMember3 != codeTypeMember2)
					{
						if (codeTypeMember2 is CodeMemberField)
						{
							if (codeTypeMember3 is CodeMemberField)
							{
								CodeMemberField codeMemberField = (CodeMemberField)codeTypeMember3;
								CodeMemberField codeMemberField2 = (CodeMemberField)codeTypeMember2;
								if (string.Equals(codeMemberField2.Name, codeMemberField.Name) && codeMemberField2.Attributes == codeMemberField.Attributes && CodeDomDesignerLoader.TypesEqual(codeMemberField2.Type, codeMemberField.Type))
								{
									continue;
								}
								documentType.Members[num3] = codeTypeMember2;
							}
							else
							{
								arrayList.Add(codeTypeMember2);
							}
						}
						else if (codeTypeMember2 is CodeMemberMethod)
						{
							if (codeTypeMember3 is CodeMemberMethod && !(codeTypeMember3 is CodeConstructor))
							{
								CodeMemberMethod codeMemberMethod = (CodeMemberMethod)codeTypeMember3;
								CodeMemberMethod codeMemberMethod2 = (CodeMemberMethod)codeTypeMember2;
								codeMemberMethod.Statements.Clear();
								codeMemberMethod.Statements.AddRange(codeMemberMethod2.Statements);
							}
						}
						else
						{
							documentType.Members[num3] = codeTypeMember2;
						}
						flag2 = true;
					}
				}
				else
				{
					arrayList.Add(codeTypeMember2);
				}
			}
			foreach (object obj3 in arrayList)
			{
				CodeTypeMember codeTypeMember4 = (CodeTypeMember)obj3;
				if (codeTypeMember4 is CodeMemberField)
				{
					if (num >= documentType.Members.Count)
					{
						documentType.Members.Add(codeTypeMember4);
					}
					else
					{
						documentType.Members.Insert(num, codeTypeMember4);
					}
					num++;
					num2++;
					flag2 = true;
				}
				else if (codeTypeMember4 is CodeMemberMethod)
				{
					if (num2 >= documentType.Members.Count)
					{
						documentType.Members.Add(codeTypeMember4);
					}
					else
					{
						documentType.Members.Insert(num2, codeTypeMember4);
					}
					num2++;
					flag2 = true;
				}
				else
				{
					documentType.Members.Add(codeTypeMember4);
					flag2 = true;
				}
			}
			return flag2;
		}

		/// <summary>Initializes services.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.ComponentModel.Design.Serialization.IDesignerLoaderHost" /> has not been initialized, or the designer loader did not supply a type resolution service, which is required for CodeDom serialization.</exception>
		// Token: 0x060012B0 RID: 4784 RVA: 0x0006CFF8 File Offset: 0x0006B1F8
		protected override void Initialize()
		{
			base.Initialize();
			ServiceCreatorCallback serviceCreatorCallback = new ServiceCreatorCallback(this.OnCreateService);
			base.LoaderHost.AddService(typeof(ComponentSerializationService), serviceCreatorCallback);
			base.LoaderHost.AddService(typeof(INameCreationService), this);
			base.LoaderHost.AddService(typeof(IDesignerSerializationService), this);
			if (base.GetService(typeof(ITypeResolutionService)) == null)
			{
				ITypeResolutionService typeResolutionService = this.TypeResolutionService;
				if (typeResolutionService == null)
				{
					throw new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderNoTypeResolution"));
				}
				base.LoaderHost.AddService(typeof(ITypeResolutionService), typeResolutionService);
				this._state[CodeDomDesignerLoader.StateOwnTypeResolution] = true;
			}
			this._extenderProviderService = base.GetService(typeof(IExtenderProviderService)) as IExtenderProviderService;
			if (this._extenderProviderService != null)
			{
				this._extenderProviders = new IExtenderProvider[]
				{
					new CodeDomDesignerLoader.ModifiersExtenderProvider(),
					new CodeDomDesignerLoader.ModifiersInheritedExtenderProvider()
				};
				foreach (IExtenderProvider extenderProvider in this._extenderProviders)
				{
					this._extenderProviderService.AddExtenderProvider(extenderProvider);
				}
			}
		}

		/// <summary>Returns a value indicating whether a reload is required.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.ComponentModel.Design.Serialization.CodeDomDesignerLoader.CodeDomProvider" /> decides a reload is required; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The language did not provide a code parser for this file; this file type may not support a designer.</exception>
		/// <exception cref="T:System.InvalidOperationException">The class can be designed, but it is not the first class in the file, or the designer could not be shown for this file because none of the classes within it can be designed.</exception>
		// Token: 0x060012B1 RID: 4785 RVA: 0x0006D114 File Offset: 0x0006B314
		protected override bool IsReloadNeeded()
		{
			if (!base.IsReloadNeeded())
			{
				return false;
			}
			if (this._documentType == null)
			{
				return true;
			}
			ICodeDomDesignerReload codeDomDesignerReload = this.CodeDomProvider as ICodeDomDesignerReload;
			if (codeDomDesignerReload == null)
			{
				return true;
			}
			bool flag = true;
			string name = this._documentType.Name;
			try
			{
				this.ClearDocument();
				this.EnsureDocument(base.GetService(typeof(IDesignerSerializationManager)) as IDesignerSerializationManager);
			}
			catch
			{
			}
			if (this._documentCompileUnit != null)
			{
				flag = codeDomDesignerReload.ShouldReloadDesigner(this._documentCompileUnit);
				flag |= this._documentType == null || !this._documentType.Name.Equals(name);
			}
			return flag;
		}

		/// <summary>Notifies the designer loader that loading is about to begin.</summary>
		// Token: 0x060012B2 RID: 4786 RVA: 0x0006D1C4 File Offset: 0x0006B3C4
		protected override void OnBeginLoad()
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)base.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentRemoved -= this.OnComponentRemoved;
				componentChangeService.ComponentRename -= this.OnComponentRename;
			}
			base.OnBeginLoad();
		}

		/// <summary>Notifies the designer loader that unloading is about to begin.</summary>
		// Token: 0x060012B3 RID: 4787 RVA: 0x0006D214 File Offset: 0x0006B414
		protected override void OnBeginUnload()
		{
			base.OnBeginUnload();
			this.ClearDocument();
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0006D224 File Offset: 0x0006B424
		private void OnComponentRemoved(object sender, ComponentEventArgs e)
		{
			string name = e.Component.Site.Name;
			this.RemoveDeclaration(name);
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0006D249 File Offset: 0x0006B449
		private void OnComponentRename(object sender, ComponentRenameEventArgs e)
		{
			this.OnComponentRename(e.Component, e.OldName, e.NewName);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0006D263 File Offset: 0x0006B463
		private object OnCreateService(IServiceContainer container, Type serviceType)
		{
			if (serviceType == typeof(ComponentSerializationService))
			{
				return new CodeDomComponentSerializationService(base.LoaderHost);
			}
			return null;
		}

		/// <summary>Notifies the designer loader that loading is complete.</summary>
		/// <param name="successful">
		///   <see langword="true" /> to indicate that the load completed successfully; otherwise, <see langword="false" />.</param>
		/// <param name="errors">An <see cref="T:System.Collections.ICollection" /> of objects (usually exceptions) that were reported as errors.</param>
		// Token: 0x060012B7 RID: 4791 RVA: 0x0006D284 File Offset: 0x0006B484
		protected override void OnEndLoad(bool successful, ICollection errors)
		{
			base.OnEndLoad(successful, errors);
			if (successful)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)base.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.ComponentRemoved += this.OnComponentRemoved;
					componentChangeService.ComponentRename += this.OnComponentRename;
				}
			}
		}

		/// <summary>Parses the text or other persistent storage and returns a <see cref="T:System.CodeDom.CodeCompileUnit" />.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeCompileUnit" /> resulting from a parse operation.</returns>
		// Token: 0x060012B8 RID: 4792
		protected abstract CodeCompileUnit Parse();

		/// <summary>Requests serialization of the root component of the designer.</summary>
		/// <param name="manager">The <see cref="T:System.ComponentModel.Design.Serialization.IDesignerSerializationManager" /> from which to request the serializer.</param>
		/// <exception cref="T:System.NotSupportedException">The language did not provide a code parser for this file; this file type may not support a designer.</exception>
		/// <exception cref="T:System.InvalidOperationException">The class can be designed, but it is not the first class in the file, or the designer could not be shown for this file because none of the classes within it can be designed.</exception>
		// Token: 0x060012B9 RID: 4793 RVA: 0x0006D2DC File Offset: 0x0006B4DC
		protected override void PerformFlush(IDesignerSerializationManager manager)
		{
			CodeTypeDeclaration codeTypeDeclaration = null;
			if (this._rootSerializer != null)
			{
				codeTypeDeclaration = this._rootSerializer.Serialize(manager, base.LoaderHost.RootComponent) as CodeTypeDeclaration;
			}
			else if (this._typeSerializer != null)
			{
				codeTypeDeclaration = this._typeSerializer.Serialize(manager, base.LoaderHost.RootComponent, base.LoaderHost.Container.Components);
			}
			CodeDomDesignerLoader.codemarkers.CodeMarker(7513);
			if (codeTypeDeclaration != null && this.IntegrateSerializedTree(manager, codeTypeDeclaration))
			{
				CodeDomDesignerLoader.codemarkers.CodeMarker(7515);
				this.Write(this._documentCompileUnit);
			}
		}

		/// <summary>Parses code from a CodeDOM provider.</summary>
		/// <param name="manager">The <see cref="T:System.ComponentModel.Design.Serialization.IDesignerSerializationManager" /> from which to request the serializer.</param>
		/// <exception cref="T:System.NotSupportedException">The language did not provide a code parser for this file; this file type may not support a designer.</exception>
		/// <exception cref="T:System.InvalidOperationException">The class can be designed, but it is not the first class in the file, or the designer could not be shown for this file because none of the classes within it can be designed.</exception>
		// Token: 0x060012BA RID: 4794 RVA: 0x0006D37C File Offset: 0x0006B57C
		protected override void PerformLoad(IDesignerSerializationManager manager)
		{
			this.EnsureDocument(manager);
			CodeDomDesignerLoader.codemarkers.CodeMarker(7527);
			if (this._rootSerializer != null)
			{
				this._rootSerializer.Deserialize(manager, this._documentType);
			}
			else
			{
				this._typeSerializer.Deserialize(manager, this._documentType);
			}
			CodeDomDesignerLoader.codemarkers.CodeMarker(7528);
			string text = string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[]
			{
				this._documentNamespace.Name,
				this._documentType.Name
			});
			base.SetBaseComponentClassName(text);
		}

		/// <summary>Raises the <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentRename" /> event.</summary>
		/// <param name="component">The component to rename.</param>
		/// <param name="oldName">The original name of the component.</param>
		/// <param name="newName">The new name of the component.</param>
		// Token: 0x060012BB RID: 4795 RVA: 0x0006D41C File Offset: 0x0006B61C
		protected virtual void OnComponentRename(object component, string oldName, string newName)
		{
			if (base.LoaderHost.RootComponent == component)
			{
				if (this._documentType != null)
				{
					this._documentType.Name = newName;
					return;
				}
			}
			else if (this._documentType != null)
			{
				CodeTypeMemberCollection members = this._documentType.Members;
				for (int i = 0; i < members.Count; i++)
				{
					if (members[i] is CodeMemberField && members[i].Name.Equals(oldName) && ((CodeMemberField)members[i]).Type.BaseType.Equals(TypeDescriptor.GetClassName(component)))
					{
						members[i].Name = newName;
						return;
					}
				}
			}
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0006D4C8 File Offset: 0x0006B6C8
		private void RemoveDeclaration(string name)
		{
			if (this._documentType != null)
			{
				CodeTypeMemberCollection members = this._documentType.Members;
				for (int i = 0; i < members.Count; i++)
				{
					if (members[i] is CodeMemberField && members[i].Name.Equals(name))
					{
						((IList)members).RemoveAt(i);
						return;
					}
				}
			}
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0006D524 File Offset: 0x0006B724
		private void ThrowMissingService(Type serviceType)
		{
			throw new InvalidOperationException(SR.GetString("BasicDesignerLoaderMissingService", new object[] { serviceType.Name }))
			{
				HelpLink = "BasicDesignerLoaderMissingService"
			};
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x0006D55C File Offset: 0x0006B75C
		private static bool TypesEqual(CodeTypeReference typeLeft, CodeTypeReference typeRight)
		{
			if (typeLeft.ArrayRank != typeRight.ArrayRank)
			{
				return false;
			}
			if (!typeLeft.BaseType.Equals(typeRight.BaseType))
			{
				return false;
			}
			if (typeLeft.TypeArguments != null && typeRight.TypeArguments == null)
			{
				return false;
			}
			if (typeLeft.TypeArguments == null && typeRight.TypeArguments != null)
			{
				return false;
			}
			if (typeLeft.TypeArguments != null && typeRight.TypeArguments != null)
			{
				if (typeLeft.TypeArguments.Count != typeRight.TypeArguments.Count)
				{
					return false;
				}
				for (int i = 0; i < typeLeft.TypeArguments.Count; i++)
				{
					if (!CodeDomDesignerLoader.TypesEqual(typeLeft.TypeArguments[i], typeRight.TypeArguments[i]))
					{
						return false;
					}
				}
			}
			return typeLeft.ArrayRank <= 0 || CodeDomDesignerLoader.TypesEqual(typeLeft.ArrayElementType, typeRight.ArrayElementType);
		}

		/// <summary>Writes compile-unit changes to persistent storage.</summary>
		/// <param name="unit">The <see cref="T:System.CodeDom.CodeCompileUnit" /> to be persisted.</param>
		// Token: 0x060012BF RID: 4799
		protected abstract void Write(CodeCompileUnit unit);

		/// <summary>Deserializes the specified serialization data object and returns a collection of objects represented by that data.</summary>
		/// <param name="serializationData">An object consisting of serialized data.</param>
		/// <returns>A collection of objects represented by <paramref name="serializationData" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="serializationData" /> is not a <see cref="T:System.ComponentModel.Design.Serialization.SerializationStore" />.</exception>
		// Token: 0x060012C0 RID: 4800 RVA: 0x0006D630 File Offset: 0x0006B830
		ICollection IDesignerSerializationService.Deserialize(object serializationData)
		{
			if (!(serializationData is SerializationStore))
			{
				throw new ArgumentException(SR.GetString("CodeDomDesignerLoaderBadSerializationObject"))
				{
					HelpLink = "CodeDomDesignerLoaderBadSerializationObject"
				};
			}
			ComponentSerializationService componentSerializationService = base.GetService(typeof(ComponentSerializationService)) as ComponentSerializationService;
			if (componentSerializationService == null)
			{
				this.ThrowMissingService(typeof(ComponentSerializationService));
			}
			return componentSerializationService.Deserialize((SerializationStore)serializationData, base.LoaderHost.Container);
		}

		/// <summary>Serializes the specified collection of objects and stores them in a serialization data object.</summary>
		/// <param name="objects">A collection of objects to serialize.</param>
		/// <returns>An object that contains the serialized state of the specified collection of objects.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.ComponentModel.Design.Serialization.ComponentSerializationService" /> was not found.</exception>
		// Token: 0x060012C1 RID: 4801 RVA: 0x0006D6A4 File Offset: 0x0006B8A4
		object IDesignerSerializationService.Serialize(ICollection objects)
		{
			if (objects == null)
			{
				objects = new object[0];
			}
			ComponentSerializationService componentSerializationService = base.GetService(typeof(ComponentSerializationService)) as ComponentSerializationService;
			if (componentSerializationService == null)
			{
				this.ThrowMissingService(typeof(ComponentSerializationService));
			}
			SerializationStore serializationStore = componentSerializationService.CreateStore();
			using (serializationStore)
			{
				foreach (object obj in objects)
				{
					componentSerializationService.Serialize(serializationStore, obj);
				}
			}
			return serializationStore;
		}

		/// <summary>Creates a new name that is unique to all components in the specified container.</summary>
		/// <param name="container">The container where the new object is added.</param>
		/// <param name="dataType">The data type of the object that receives the name.</param>
		/// <returns>A unique name for the data type.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dataType" /> is <see langword="null" />.</exception>
		// Token: 0x060012C2 RID: 4802 RVA: 0x0006D750 File Offset: 0x0006B950
		string INameCreationService.CreateName(IContainer container, Type dataType)
		{
			if (dataType == null)
			{
				throw new ArgumentNullException("dataType");
			}
			string text = dataType.Name;
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			for (int i = 0; i < text.Length; i++)
			{
				if (!char.IsUpper(text[i]) || (i != 0 && i != text.Length - 1 && !char.IsUpper(text[i + 1])))
				{
					stringBuilder.Append(text.Substring(i));
					break;
				}
				stringBuilder.Append(char.ToLower(text[i], CultureInfo.CurrentCulture));
			}
			stringBuilder.Replace('`', '_');
			text = stringBuilder.ToString();
			CodeTypeDeclaration documentType = this._documentType;
			Hashtable hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
			if (documentType != null)
			{
				foreach (object obj in documentType.Members)
				{
					CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
					hashtable[codeTypeMember.Name] = codeTypeMember;
				}
			}
			string text2;
			if (container != null)
			{
				int num = 0;
				bool flag;
				do
				{
					num++;
					flag = false;
					text2 = string.Format(CultureInfo.CurrentCulture, "{0}{1}", new object[]
					{
						text,
						num.ToString(CultureInfo.InvariantCulture)
					});
					if (container != null && container.Components[text2] != null)
					{
						flag = true;
					}
					if (!flag && hashtable[text2] != null)
					{
						flag = true;
					}
				}
				while (flag);
			}
			else
			{
				text2 = text;
			}
			if (this._codeGenerator == null)
			{
				CodeDomProvider codeDomProvider = this.CodeDomProvider;
				if (codeDomProvider != null)
				{
					this._codeGenerator = codeDomProvider.CreateGenerator();
				}
			}
			if (this._codeGenerator != null)
			{
				text2 = this._codeGenerator.CreateValidIdentifier(text2);
			}
			return text2;
		}

		/// <summary>Gets a value indicating whether the specified name is valid.</summary>
		/// <param name="name">The name to validate.</param>
		/// <returns>
		///   <see langword="true" /> if the name is valid; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x060012C3 RID: 4803 RVA: 0x0006D918 File Offset: 0x0006BB18
		bool INameCreationService.IsValidName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				return false;
			}
			if (this._codeGenerator == null)
			{
				CodeDomProvider codeDomProvider = this.CodeDomProvider;
				if (codeDomProvider != null)
				{
					this._codeGenerator = codeDomProvider.CreateGenerator();
				}
			}
			if (this._codeGenerator != null)
			{
				if (!this._codeGenerator.IsValidIdentifier(name))
				{
					return false;
				}
				if (!this._codeGenerator.IsValidIdentifier(name + "Handler"))
				{
					return false;
				}
			}
			if (!this.Loading)
			{
				CodeTypeDeclaration documentType = this._documentType;
				if (documentType != null)
				{
					foreach (object obj in documentType.Members)
					{
						CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
						if (string.Equals(codeTypeMember.Name, name, StringComparison.OrdinalIgnoreCase))
						{
							return false;
						}
					}
				}
				if (this.Modified && base.LoaderHost.Container.Components[name] != null)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Gets a value indicating whether the specified name is valid.</summary>
		/// <param name="name">The name to validate.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is not a valid identifier, or there is already a component with the same name.</exception>
		// Token: 0x060012C4 RID: 4804 RVA: 0x0006DA24 File Offset: 0x0006BC24
		void INameCreationService.ValidateName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.GetString("CodeDomDesignerLoaderInvalidBlankIdentifier"))
				{
					HelpLink = "CodeDomDesignerLoaderInvalidIdentifier"
				};
			}
			if (this._codeGenerator == null)
			{
				CodeDomProvider codeDomProvider = this.CodeDomProvider;
				if (codeDomProvider != null)
				{
					this._codeGenerator = codeDomProvider.CreateGenerator();
				}
			}
			if (this._codeGenerator != null)
			{
				this._codeGenerator.ValidateIdentifier(name);
				try
				{
					this._codeGenerator.ValidateIdentifier(name + "_");
				}
				catch
				{
					throw new ArgumentException(SR.GetString("CodeDomDesignerLoaderInvalidIdentifier", new object[] { name }))
					{
						HelpLink = "CodeDomDesignerLoaderInvalidIdentifier"
					};
				}
			}
			if (!this.Loading)
			{
				bool flag = false;
				CodeTypeDeclaration documentType = this._documentType;
				if (documentType != null)
				{
					foreach (object obj in documentType.Members)
					{
						CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
						if (string.Equals(codeTypeMember.Name, name, StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag && this.Modified && base.LoaderHost.Container.Components[name] != null)
				{
					flag = true;
				}
				if (flag)
				{
					throw new ArgumentException(SR.GetString("CodeDomDesignerLoaderDupComponentName", new object[] { name }))
					{
						HelpLink = "CodeDomDesignerLoaderDupComponentName"
					};
				}
			}
		}

		// Token: 0x04000A24 RID: 2596
		private static TraceSwitch traceCDLoader = new TraceSwitch("CodeDomDesignerLoader", "Trace CodeDomDesignerLoader");

		// Token: 0x04000A25 RID: 2597
		private static CodeMarkers codemarkers = CodeMarkers.Instance;

		// Token: 0x04000A26 RID: 2598
		private static readonly int StateCodeDomDirty = BitVector32.CreateMask();

		// Token: 0x04000A27 RID: 2599
		private static readonly int StateCodeParserChecked = BitVector32.CreateMask(CodeDomDesignerLoader.StateCodeDomDirty);

		// Token: 0x04000A28 RID: 2600
		private static readonly int StateOwnTypeResolution = BitVector32.CreateMask(CodeDomDesignerLoader.StateCodeParserChecked);

		// Token: 0x04000A29 RID: 2601
		private BitVector32 _state;

		// Token: 0x04000A2A RID: 2602
		private IExtenderProvider[] _extenderProviders;

		// Token: 0x04000A2B RID: 2603
		private IExtenderProviderService _extenderProviderService;

		// Token: 0x04000A2C RID: 2604
		private ICodeGenerator _codeGenerator;

		// Token: 0x04000A2D RID: 2605
		private CodeDomSerializer _rootSerializer;

		// Token: 0x04000A2E RID: 2606
		private TypeCodeDomSerializer _typeSerializer;

		// Token: 0x04000A2F RID: 2607
		private CodeCompileUnit _documentCompileUnit;

		// Token: 0x04000A30 RID: 2608
		private CodeNamespace _documentNamespace;

		// Token: 0x04000A31 RID: 2609
		private CodeTypeDeclaration _documentType;

		// Token: 0x020004B1 RID: 1201
		[ProvideProperty("Modifiers", typeof(IComponent))]
		[ProvideProperty("GenerateMember", typeof(IComponent))]
		private class ModifiersExtenderProvider : IExtenderProvider
		{
			// Token: 0x06002BEF RID: 11247 RVA: 0x00106348 File Offset: 0x00104548
			public bool CanExtend(object o)
			{
				IComponent component = o as IComponent;
				if (component == null)
				{
					return false;
				}
				IComponent baseComponent = this.GetBaseComponent(component);
				return o != baseComponent && TypeDescriptor.GetAttributes(o)[typeof(InheritanceAttribute)].Equals(InheritanceAttribute.NotInherited);
			}

			// Token: 0x06002BF0 RID: 11248 RVA: 0x00106394 File Offset: 0x00104594
			private IComponent GetBaseComponent(IComponent c)
			{
				IComponent component = null;
				if (c == null)
				{
					return null;
				}
				if (this._host == null)
				{
					ISite site = c.Site;
					if (site != null)
					{
						this._host = (IDesignerHost)site.GetService(typeof(IDesignerHost));
					}
				}
				if (this._host != null)
				{
					component = this._host.RootComponent;
				}
				return component;
			}

			// Token: 0x06002BF1 RID: 11249 RVA: 0x001063EC File Offset: 0x001045EC
			[DesignOnly(true)]
			[DefaultValue(true)]
			[SRDescription("CodeDomDesignerLoaderPropGenerateMember")]
			[Category("Design")]
			[HelpKeyword("Designer_GenerateMember")]
			public bool GetGenerateMember(IComponent comp)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					if (dictionaryService != null)
					{
						object value = dictionaryService.GetValue("GenerateMember");
						if (value is bool)
						{
							return (bool)value;
						}
					}
				}
				return true;
			}

			// Token: 0x06002BF2 RID: 11250 RVA: 0x00106438 File Offset: 0x00104638
			[DesignOnly(true)]
			[TypeConverter(typeof(CodeDomDesignerLoader.ModifierConverter))]
			[DefaultValue(MemberAttributes.Private)]
			[SRDescription("CodeDomDesignerLoaderPropModifiers")]
			[Category("Design")]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			[HelpKeyword("Designer_Modifiers")]
			public MemberAttributes GetModifiers(IComponent comp)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					if (dictionaryService != null)
					{
						object value = dictionaryService.GetValue("Modifiers");
						if (value is MemberAttributes)
						{
							return (MemberAttributes)value;
						}
					}
				}
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(comp);
				PropertyDescriptor propertyDescriptor = properties["DefaultModifiers"];
				if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(MemberAttributes))
				{
					return (MemberAttributes)propertyDescriptor.GetValue(comp);
				}
				return MemberAttributes.Private;
			}

			// Token: 0x06002BF3 RID: 11251 RVA: 0x001064C8 File Offset: 0x001046C8
			public void SetGenerateMember(IComponent comp, bool generate)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					bool generateMember = this.GetGenerateMember(comp);
					if (dictionaryService != null)
					{
						dictionaryService.SetValue("GenerateMember", generate);
					}
					if (generateMember && !generate)
					{
						CodeTypeDeclaration codeTypeDeclaration = site.GetService(typeof(CodeTypeDeclaration)) as CodeTypeDeclaration;
						string name = site.Name;
						if (codeTypeDeclaration != null && name != null)
						{
							foreach (object obj in codeTypeDeclaration.Members)
							{
								CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
								CodeMemberField codeMemberField = codeTypeMember as CodeMemberField;
								if (codeMemberField != null && codeMemberField.Name.Equals(name))
								{
									codeTypeDeclaration.Members.Remove(codeMemberField);
									break;
								}
							}
						}
					}
				}
			}

			// Token: 0x06002BF4 RID: 11252 RVA: 0x001065C0 File Offset: 0x001047C0
			public void SetModifiers(IComponent comp, MemberAttributes modifiers)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					if (dictionaryService != null)
					{
						dictionaryService.SetValue("Modifiers", modifiers);
					}
				}
			}

			// Token: 0x04001E84 RID: 7812
			private IDesignerHost _host;
		}

		// Token: 0x020004B2 RID: 1202
		[ProvideProperty("Modifiers", typeof(IComponent))]
		private class ModifiersInheritedExtenderProvider : IExtenderProvider
		{
			// Token: 0x06002BF6 RID: 11254 RVA: 0x00106604 File Offset: 0x00104804
			public bool CanExtend(object o)
			{
				IComponent component = o as IComponent;
				if (component == null)
				{
					return false;
				}
				IComponent baseComponent = this.GetBaseComponent(component);
				if (o == baseComponent)
				{
					return false;
				}
				AttributeCollection attributes = TypeDescriptor.GetAttributes(o);
				return !attributes[typeof(InheritanceAttribute)].Equals(InheritanceAttribute.NotInherited);
			}

			// Token: 0x06002BF7 RID: 11255 RVA: 0x00106654 File Offset: 0x00104854
			private IComponent GetBaseComponent(IComponent c)
			{
				IComponent component = null;
				if (c == null)
				{
					return null;
				}
				if (this._host == null)
				{
					ISite site = c.Site;
					if (site != null)
					{
						this._host = (IDesignerHost)site.GetService(typeof(IDesignerHost));
					}
				}
				if (this._host != null)
				{
					component = this._host.RootComponent;
				}
				return component;
			}

			// Token: 0x06002BF8 RID: 11256 RVA: 0x001066AC File Offset: 0x001048AC
			[DesignOnly(true)]
			[TypeConverter(typeof(CodeDomDesignerLoader.ModifierConverter))]
			[DefaultValue(MemberAttributes.Private)]
			[SRDescription("CodeDomDesignerLoaderPropModifiers")]
			[Category("Design")]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public MemberAttributes GetModifiers(IComponent comp)
			{
				IComponent baseComponent = this.GetBaseComponent(comp);
				Type type = baseComponent.GetType();
				ISite site = comp.Site;
				if (site != null)
				{
					string name = site.Name;
					if (name != null)
					{
						FieldInfo field = TypeDescriptor.GetReflectionType(type).GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
						if (field != null)
						{
							if (field.IsPrivate)
							{
								return MemberAttributes.Private;
							}
							if (field.IsPublic)
							{
								return MemberAttributes.Public;
							}
							if (field.IsFamily)
							{
								return MemberAttributes.Family;
							}
							if (field.IsAssembly)
							{
								return MemberAttributes.Assembly;
							}
							if (field.IsFamilyOrAssembly)
							{
								return MemberAttributes.FamilyOrAssembly;
							}
							if (field.IsFamilyAndAssembly)
							{
								return MemberAttributes.FamilyAndAssembly;
							}
						}
						else
						{
							PropertyInfo property = TypeDescriptor.GetReflectionType(type).GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
							if (property != null)
							{
								MethodInfo[] accessors = property.GetAccessors(true);
								if (accessors != null && accessors.Length != 0)
								{
									MethodInfo methodInfo = accessors[0];
									if (methodInfo != null)
									{
										if (methodInfo.IsPrivate)
										{
											return MemberAttributes.Private;
										}
										if (methodInfo.IsPublic)
										{
											return MemberAttributes.Public;
										}
										if (methodInfo.IsFamily)
										{
											return MemberAttributes.Family;
										}
										if (methodInfo.IsAssembly)
										{
											return MemberAttributes.Assembly;
										}
										if (methodInfo.IsFamilyOrAssembly)
										{
											return MemberAttributes.FamilyOrAssembly;
										}
										if (methodInfo.IsFamilyAndAssembly)
										{
											return MemberAttributes.FamilyAndAssembly;
										}
									}
								}
							}
						}
					}
				}
				return MemberAttributes.Private;
			}

			// Token: 0x04001E85 RID: 7813
			private IDesignerHost _host;
		}

		// Token: 0x020004B3 RID: 1203
		private class ModifierConverter : TypeConverter
		{
			// Token: 0x06002BFA RID: 11258 RVA: 0x001067F5 File Offset: 0x001049F5
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return this.GetConverter(context).CanConvertFrom(context, sourceType);
			}

			// Token: 0x06002BFB RID: 11259 RVA: 0x00106805 File Offset: 0x00104A05
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return this.GetConverter(context).CanConvertTo(context, destinationType);
			}

			// Token: 0x06002BFC RID: 11260 RVA: 0x00106815 File Offset: 0x00104A15
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				return this.GetConverter(context).ConvertFrom(context, culture, value);
			}

			// Token: 0x06002BFD RID: 11261 RVA: 0x00106826 File Offset: 0x00104A26
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				return this.GetConverter(context).ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x06002BFE RID: 11262 RVA: 0x00106839 File Offset: 0x00104A39
			public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
			{
				return this.GetConverter(context).CreateInstance(context, propertyValues);
			}

			// Token: 0x06002BFF RID: 11263 RVA: 0x0010684C File Offset: 0x00104A4C
			private TypeConverter GetConverter(ITypeDescriptorContext context)
			{
				TypeConverter typeConverter = null;
				if (context != null)
				{
					CodeDomProvider codeDomProvider = (CodeDomProvider)context.GetService(typeof(CodeDomProvider));
					if (codeDomProvider != null)
					{
						typeConverter = codeDomProvider.GetConverter(typeof(MemberAttributes));
					}
				}
				if (typeConverter == null)
				{
					typeConverter = TypeDescriptor.GetConverter(typeof(MemberAttributes));
				}
				return typeConverter;
			}

			// Token: 0x06002C00 RID: 11264 RVA: 0x0010689C File Offset: 0x00104A9C
			public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
			{
				return this.GetConverter(context).GetCreateInstanceSupported(context);
			}

			// Token: 0x06002C01 RID: 11265 RVA: 0x001068AB File Offset: 0x00104AAB
			public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
			{
				return this.GetConverter(context).GetProperties(context, value, attributes);
			}

			// Token: 0x06002C02 RID: 11266 RVA: 0x001068BC File Offset: 0x00104ABC
			public override bool GetPropertiesSupported(ITypeDescriptorContext context)
			{
				return this.GetConverter(context).GetPropertiesSupported(context);
			}

			// Token: 0x06002C03 RID: 11267 RVA: 0x001068CC File Offset: 0x00104ACC
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				TypeConverter.StandardValuesCollection standardValuesCollection = this.GetConverter(context).GetStandardValues(context);
				if (standardValuesCollection != null && standardValuesCollection.Count > 0)
				{
					bool flag = false;
					foreach (object obj in standardValuesCollection)
					{
						MemberAttributes memberAttributes = (MemberAttributes)obj;
						if ((memberAttributes & MemberAttributes.AccessMask) == (MemberAttributes)0)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						ArrayList arrayList = new ArrayList(standardValuesCollection.Count);
						foreach (object obj2 in standardValuesCollection)
						{
							MemberAttributes memberAttributes2 = (MemberAttributes)obj2;
							if ((memberAttributes2 & MemberAttributes.AccessMask) != (MemberAttributes)0 && memberAttributes2 != MemberAttributes.AccessMask)
							{
								arrayList.Add(memberAttributes2);
							}
						}
						standardValuesCollection = new TypeConverter.StandardValuesCollection(arrayList);
					}
				}
				return standardValuesCollection;
			}

			// Token: 0x06002C04 RID: 11268 RVA: 0x001069CC File Offset: 0x00104BCC
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return this.GetConverter(context).GetStandardValuesExclusive(context);
			}

			// Token: 0x06002C05 RID: 11269 RVA: 0x001069DB File Offset: 0x00104BDB
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return this.GetConverter(context).GetStandardValuesSupported(context);
			}

			// Token: 0x06002C06 RID: 11270 RVA: 0x001069EA File Offset: 0x00104BEA
			public override bool IsValid(ITypeDescriptorContext context, object value)
			{
				return this.GetConverter(context).IsValid(context, value);
			}
		}
	}
}
