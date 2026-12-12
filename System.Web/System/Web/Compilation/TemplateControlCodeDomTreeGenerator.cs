using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000864 RID: 2148
	internal abstract class TemplateControlCodeDomTreeGenerator : BaseTemplateCodeDomTreeGenerator
	{
		// Token: 0x17001C79 RID: 7289
		// (get) Token: 0x0600656D RID: 25965 RVA: 0x00164A36 File Offset: 0x00162C36
		private TemplateControlParser Parser
		{
			get
			{
				return this._tcParser;
			}
		}

		// Token: 0x0600656E RID: 25966 RVA: 0x00164A3E File Offset: 0x00162C3E
		internal TemplateControlCodeDomTreeGenerator(TemplateControlParser tcParser)
			: base(tcParser)
		{
			this._tcParser = tcParser;
		}

		// Token: 0x0600656F RID: 25967 RVA: 0x00164A50 File Offset: 0x00162C50
		protected override void BuildInitStatements(CodeStatementCollection trueStatements, CodeStatementCollection topLevelStatements)
		{
			base.BuildInitStatements(trueStatements, topLevelStatements);
			if (this._stringResourceBuilder.HasStrings)
			{
				CodeMemberField codeMemberField = new CodeMemberField(typeof(object), "__stringResource");
				codeMemberField.Attributes |= MemberAttributes.Static;
				this._sourceDataClass.Members.Add(codeMemberField);
				trueStatements.Add(new CodeAssignStatement
				{
					Left = new CodeFieldReferenceExpression(this._classTypeExpr, "__stringResource"),
					Right = new CodeMethodInvokeExpression
					{
						Method = 
						{
							TargetObject = new CodeThisReferenceExpression(),
							MethodName = "ReadStringResource"
						}
					}
				});
			}
			CodeTypeReference codeTypeReference = CodeDomUtility.BuildGlobalCodeTypeReference(this.Parser.BaseType);
			CodeAssignStatement codeAssignStatement = new CodeAssignStatement(new CodePropertyReferenceExpression(new CodeCastExpression(codeTypeReference, new CodeThisReferenceExpression()), "AppRelativeVirtualPath"), new CodePrimitiveExpression(this.Parser.CurrentVirtualPath.AppRelativeVirtualPathString));
			if (!this._designerMode && this.Parser.CodeFileVirtualPath != null)
			{
				codeAssignStatement.LinePragma = BaseCodeDomTreeGenerator.CreateCodeLinePragmaHelper(this.Parser.CodeFileVirtualPath.VirtualPathString, 912304);
			}
			topLevelStatements.Add(codeAssignStatement);
		}

		// Token: 0x06006570 RID: 25968 RVA: 0x00164B84 File Offset: 0x00162D84
		protected override void BuildMiscClassMembers()
		{
			base.BuildMiscClassMembers();
			if (!this._designerMode)
			{
				this.BuildAutomaticEventHookup();
			}
			this.BuildApplicationInstanceProperty();
			if (this._designerMode)
			{
				this.GenerateDummyBindMethodsAtDesignTime();
			}
			this.BuildSourceDataTreeFromBuilder(this.Parser.RootBuilder, false, false, null);
			if (!this._designerMode)
			{
				this.BuildFrameworkInitializeMethod();
			}
		}

		// Token: 0x06006571 RID: 25969 RVA: 0x00164BDC File Offset: 0x00162DDC
		internal void BuildStronglyTypedProperty(string propertyName, Type propertyType)
		{
			if (this._usingVJSCompiler)
			{
				return;
			}
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Attributes &= (MemberAttributes)(-61441);
			codeMemberProperty.Attributes &= (MemberAttributes)(-16);
			codeMemberProperty.Attributes |= (MemberAttributes)24594;
			codeMemberProperty.Name = propertyName;
			codeMemberProperty.Type = new CodeTypeReference(propertyType);
			CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(new CodeBaseReferenceExpression(), propertyName);
			codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(new CodeCastExpression(propertyType, codePropertyReferenceExpression)));
			this._intermediateClass.Members.Add(codeMemberProperty);
		}

		// Token: 0x06006572 RID: 25970 RVA: 0x00164C74 File Offset: 0x00162E74
		private void GenerateDummyBindMethodsAtDesignTime()
		{
			this.GenerateBindMethod(true);
			this.GenerateBindMethod(false);
		}

		// Token: 0x06006573 RID: 25971 RVA: 0x00164C84 File Offset: 0x00162E84
		private void GenerateBindMethod(bool addFormatParameter)
		{
			if (this._sourceDataClass == null)
			{
				return;
			}
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
			codeMemberMethod.Name = "Bind";
			codeMemberMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(string), "expression"));
			if (addFormatParameter)
			{
				codeMemberMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(string), "format"));
			}
			codeMemberMethod.ReturnType = new CodeTypeReference(typeof(string));
			codeMemberMethod.Statements.Add(new CodeMethodReturnStatement(new CodePrimitiveExpression(string.Empty)));
			this._sourceDataClass.Members.Add(codeMemberMethod);
		}

		// Token: 0x06006574 RID: 25972 RVA: 0x00164D30 File Offset: 0x00162F30
		private void BuildFrameworkInitializeMethod()
		{
			if (this._sourceDataClass == null)
			{
				return;
			}
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
			base.AddDebuggerNonUserCodeAttribute(codeMemberMethod);
			codeMemberMethod.Attributes &= (MemberAttributes)(-61441);
			codeMemberMethod.Attributes &= (MemberAttributes)(-16);
			codeMemberMethod.Attributes |= (MemberAttributes)12292;
			codeMemberMethod.Name = "FrameworkInitialize";
			this.BuildFrameworkInitializeMethodContents(codeMemberMethod);
			if (!this._designerMode && this.Parser.CodeFileVirtualPath != null)
			{
				codeMemberMethod.LinePragma = BaseCodeDomTreeGenerator.CreateCodeLinePragmaHelper(this.Parser.CodeFileVirtualPath.VirtualPathString, 912304);
			}
			this._sourceDataClass.Members.Add(codeMemberMethod);
		}

		// Token: 0x06006575 RID: 25973 RVA: 0x00164DE8 File Offset: 0x00162FE8
		protected virtual void BuildFrameworkInitializeMethodContents(CodeMemberMethod method)
		{
			CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), method.Name, new CodeExpression[0]);
			method.Statements.Add(new CodeExpressionStatement(codeMethodInvokeExpression));
			if (this._stringResourceBuilder.HasStrings)
			{
				CodeMethodInvokeExpression codeMethodInvokeExpression2 = new CodeMethodInvokeExpression(new CodeThisReferenceExpression(), "SetStringResourcePointer", new CodeExpression[0]);
				codeMethodInvokeExpression2.Parameters.Add(new CodeFieldReferenceExpression(this._classTypeExpr, "__stringResource"));
				codeMethodInvokeExpression2.Parameters.Add(new CodePrimitiveExpression(0));
				method.Statements.Add(new CodeExpressionStatement(codeMethodInvokeExpression2));
			}
			CodeMethodInvokeExpression codeMethodInvokeExpression3 = new CodeMethodInvokeExpression();
			codeMethodInvokeExpression3.Method.TargetObject = new CodeThisReferenceExpression();
			codeMethodInvokeExpression3.Method.MethodName = "__BuildControlTree";
			codeMethodInvokeExpression3.Parameters.Add(new CodeThisReferenceExpression());
			method.Statements.Add(new CodeExpressionStatement(codeMethodInvokeExpression3));
		}

		// Token: 0x06006576 RID: 25974 RVA: 0x00164ED0 File Offset: 0x001630D0
		private void BuildAutomaticEventHookup()
		{
			if (this._sourceDataClass == null)
			{
				return;
			}
			if (!this.Parser.FAutoEventWireup)
			{
				CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
				codeMemberProperty.Attributes &= (MemberAttributes)(-61441);
				codeMemberProperty.Attributes &= (MemberAttributes)(-16);
				codeMemberProperty.Attributes |= (MemberAttributes)12292;
				codeMemberProperty.Name = "SupportAutoEvents";
				codeMemberProperty.Type = new CodeTypeReference(typeof(bool));
				codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(new CodePrimitiveExpression(false)));
				this._sourceDataClass.Members.Add(codeMemberProperty);
				return;
			}
		}

		// Token: 0x06006577 RID: 25975 RVA: 0x00164F80 File Offset: 0x00163180
		private void BuildApplicationInstanceProperty()
		{
			Type globalAsaxType = BuildManager.GetGlobalAsaxType();
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Attributes &= (MemberAttributes)(-61441);
			codeMemberProperty.Attributes &= (MemberAttributes)(-16);
			codeMemberProperty.Attributes |= (MemberAttributes)12290;
			if (this._designerMode)
			{
				base.ApplyEditorBrowsableCustomAttribute(codeMemberProperty);
			}
			codeMemberProperty.Name = "ApplicationInstance";
			codeMemberProperty.Type = new CodeTypeReference(globalAsaxType);
			CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "Context");
			codePropertyReferenceExpression = new CodePropertyReferenceExpression(codePropertyReferenceExpression, "ApplicationInstance");
			codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(new CodeCastExpression(globalAsaxType, codePropertyReferenceExpression)));
			this._intermediateClass.Members.Add(codeMemberProperty);
		}

		// Token: 0x06006578 RID: 25976 RVA: 0x00165038 File Offset: 0x00163238
		protected override void BuildDefaultConstructor()
		{
			base.BuildDefaultConstructor();
			if (BinaryCompatibility.Current.TargetsAtLeastFramework472 && !this._designerMode && this._sourceDataClass != null)
			{
				foreach (ConstructorInfo constructorInfo in this.Parser.BaseType.GetConstructors(BindingFlags.Instance | BindingFlags.Public))
				{
					if (constructorInfo.GetParameters().Length != 0)
					{
						this.AddConstructorToSource(constructorInfo);
					}
				}
			}
		}

		// Token: 0x06006579 RID: 25977 RVA: 0x0016509C File Offset: 0x0016329C
		private void AddConstructorToSource(ConstructorInfo ctor)
		{
			CodeConstructor codeConstructor = new CodeConstructor();
			base.AddDebuggerNonUserCodeAttribute(codeConstructor);
			codeConstructor.Attributes &= (MemberAttributes)(-61441);
			codeConstructor.Attributes |= MemberAttributes.Public;
			foreach (ParameterInfo parameterInfo in ctor.GetParameters())
			{
				CodeParameterDeclarationExpression codeParameterDeclarationExpression = new CodeParameterDeclarationExpression(parameterInfo.ParameterType, parameterInfo.Name);
				foreach (CustomAttributeData customAttributeData in parameterInfo.CustomAttributes)
				{
					List<CodeAttributeArgument> list = new List<CodeAttributeArgument>();
					foreach (CustomAttributeTypedArgument customAttributeTypedArgument in customAttributeData.ConstructorArguments)
					{
						list.Add(new CodeAttributeArgument(new CodePrimitiveExpression(customAttributeTypedArgument.Value)));
					}
					foreach (CustomAttributeNamedArgument customAttributeNamedArgument in customAttributeData.NamedArguments)
					{
						list.Add(new CodeAttributeArgument(customAttributeNamedArgument.MemberName, new CodePrimitiveExpression(customAttributeNamedArgument.TypedValue.Value)));
					}
					CodeAttributeDeclaration codeAttributeDeclaration = new CodeAttributeDeclaration(new CodeTypeReference(customAttributeData.AttributeType), list.ToArray());
					codeParameterDeclarationExpression.CustomAttributes.Add(codeAttributeDeclaration);
				}
				if (parameterInfo.HasDefaultValue)
				{
					CodeAttributeDeclaration codeAttributeDeclaration2 = new CodeAttributeDeclaration(new CodeTypeReference(typeof(DefaultParameterValueAttribute)), new CodeAttributeArgument[]
					{
						new CodeAttributeArgument(new CodePrimitiveExpression(parameterInfo.DefaultValue))
					});
					codeParameterDeclarationExpression.CustomAttributes.Add(codeAttributeDeclaration2);
				}
				codeConstructor.Parameters.Add(codeParameterDeclarationExpression);
				codeConstructor.BaseConstructorArgs.Add(new CodeVariableReferenceExpression(parameterInfo.Name));
			}
			codeConstructor.Statements.Add(BaseCodeDomTreeGenerator.CreateInitInvoke());
			this._sourceDataClass.Members.Add(codeConstructor);
		}

		// Token: 0x04003433 RID: 13363
		private const string stringResourcePointerName = "__stringResource";

		// Token: 0x04003434 RID: 13364
		private TemplateControlParser _tcParser;

		// Token: 0x04003435 RID: 13365
		private const string literalMemoryBlockName = "__literals";

		// Token: 0x04003436 RID: 13366
		internal const int badBaseClassLineMarker = 912304;
	}
}
