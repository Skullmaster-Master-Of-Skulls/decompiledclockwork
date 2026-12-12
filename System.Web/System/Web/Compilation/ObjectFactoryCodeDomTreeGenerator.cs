using System;
using System.CodeDom;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200084E RID: 2126
	internal class ObjectFactoryCodeDomTreeGenerator
	{
		// Token: 0x060064DD RID: 25821 RVA: 0x001612DC File Offset: 0x0015F4DC
		internal ObjectFactoryCodeDomTreeGenerator(string outputAssemblyName)
		{
			this._codeCompileUnit = new CodeCompileUnit();
			CodeNamespace codeNamespace = new CodeNamespace("__ASP");
			this._codeCompileUnit.Namespaces.Add(codeNamespace);
			string text = "FastObjectFactory_" + Util.MakeValidTypeNameFromString(outputAssemblyName).ToLower(CultureInfo.InvariantCulture);
			this._factoryClass = new CodeTypeDeclaration(text);
			this._factoryClass.TypeAttributes &= ~TypeAttributes.Public;
			CodeSnippetTypeMember codeSnippetTypeMember = new CodeSnippetTypeMember(string.Empty);
			codeSnippetTypeMember.LinePragma = new CodeLinePragma("c:\\\\dummy.txt", 1);
			this._factoryClass.Members.Add(codeSnippetTypeMember);
			CodeConstructor codeConstructor = new CodeConstructor();
			codeConstructor.Attributes |= MemberAttributes.Private;
			this._factoryClass.Members.Add(codeConstructor);
			codeNamespace.Types.Add(this._factoryClass);
		}

		// Token: 0x060064DE RID: 25822 RVA: 0x001613BC File Offset: 0x0015F5BC
		internal void AddFactoryMethod(string typeToCreate, CodeCompileUnit ccu = null)
		{
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
			codeMemberMethod.Name = ObjectFactoryCodeDomTreeGenerator.GetCreateMethodNameForType(typeToCreate);
			codeMemberMethod.ReturnType = new CodeTypeReference(typeof(object));
			codeMemberMethod.Attributes = MemberAttributes.Static;
			ObjectFactoryCodeDomTreeGenerator.AddCreateTypeInstanceStatement(typeToCreate, ccu, codeMemberMethod.Statements);
			this._factoryClass.Members.Add(codeMemberMethod);
		}

		// Token: 0x060064DF RID: 25823 RVA: 0x00161418 File Offset: 0x0015F618
		private static void AddCreateTypeInstanceStatement(string typeToCreate, CodeCompileUnit ccu, CodeStatementCollection statements)
		{
			if (BinaryCompatibility.Current.TargetsAtLeastFramework472 && ccu != null)
			{
				CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(new CodeTypeReferenceExpression("System.Web.HttpRuntime"), "WebObjectActivator");
				statements.Add(new CodeVariableDeclarationStatement(typeof(IServiceProvider), "__activator"));
				CodeVariableReferenceExpression codeVariableReferenceExpression = new CodeVariableReferenceExpression("__activator");
				statements.Add(new CodeAssignStatement(codeVariableReferenceExpression, codePropertyReferenceExpression));
				CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(codeVariableReferenceExpression, "GetService", new CodeExpression[]
				{
					new CodeTypeOfExpression(typeToCreate)
				});
				CodeConditionStatement codeConditionStatement = new CodeConditionStatement
				{
					Condition = new CodeBinaryOperatorExpression(codeVariableReferenceExpression, CodeBinaryOperatorType.IdentityInequality, new CodePrimitiveExpression(null))
				};
				codeConditionStatement.TrueStatements.Add(new CodeMethodReturnStatement(codeMethodInvokeExpression));
				if (ObjectFactoryCodeDomTreeGenerator.DoesGeneratedCodeHaveDefaultCtor(typeToCreate, ccu))
				{
					CodeObjectCreateExpression codeObjectCreateExpression = new CodeObjectCreateExpression(typeToCreate, new CodeExpression[0]);
					codeConditionStatement.FalseStatements.Add(new CodeMethodReturnStatement(codeObjectCreateExpression));
				}
				else
				{
					CodeThrowExceptionStatement codeThrowExceptionStatement = new CodeThrowExceptionStatement(new CodeObjectCreateExpression(new CodeTypeReference(typeof(InvalidOperationException)), new CodeExpression[]
					{
						new CodePrimitiveExpression(SR.GetString("Could_not_create_type_instance", new object[] { typeToCreate }))
					}));
					codeConditionStatement.FalseStatements.Add(codeThrowExceptionStatement);
				}
				statements.Add(codeConditionStatement);
				return;
			}
			CodeObjectCreateExpression codeObjectCreateExpression2 = new CodeObjectCreateExpression(typeToCreate, new CodeExpression[0]);
			statements.Add(new CodeMethodReturnStatement(codeObjectCreateExpression2));
		}

		// Token: 0x060064E0 RID: 25824 RVA: 0x00161568 File Offset: 0x0015F768
		private static bool DoesGeneratedCodeHaveDefaultCtor(string typeToCreate, CodeCompileUnit ccu)
		{
			for (int i = 0; i < ccu.Namespaces.Count; i++)
			{
				CodeNamespace codeNamespace = ccu.Namespaces[i];
				for (int j = 0; j < codeNamespace.Types.Count; j++)
				{
					CodeTypeDeclaration codeTypeDeclaration = codeNamespace.Types[j];
					if (StringUtil.Equals(typeToCreate, codeNamespace.Name + "." + codeTypeDeclaration.Name))
					{
						foreach (object obj in codeTypeDeclaration.Members)
						{
							CodeConstructor codeConstructor = obj as CodeConstructor;
							if (codeConstructor != null && (codeConstructor.Attributes & MemberAttributes.Public) == MemberAttributes.Public && ObjectFactoryCodeDomTreeGenerator.DoesAllConstructorParametersHaveDefaultValue(codeConstructor))
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060064E1 RID: 25825 RVA: 0x00161660 File Offset: 0x0015F860
		private static bool DoesAllConstructorParametersHaveDefaultValue(CodeConstructor ctor)
		{
			foreach (object obj in ctor.Parameters)
			{
				CodeParameterDeclarationExpression codeParameterDeclarationExpression = (CodeParameterDeclarationExpression)obj;
				bool flag = false;
				foreach (object obj2 in codeParameterDeclarationExpression.CustomAttributes)
				{
					CodeAttributeDeclaration codeAttributeDeclaration = (CodeAttributeDeclaration)obj2;
					CodeTypeReference attributeType = codeAttributeDeclaration.AttributeType;
					if (((attributeType != null) ? attributeType.BaseType : null) == ObjectFactoryCodeDomTreeGenerator.optionalAttributeTypeName)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060064E2 RID: 25826 RVA: 0x0016172C File Offset: 0x0015F92C
		private static string GetCreateMethodNameForType(string typeToCreate)
		{
			return "Create_" + Util.MakeValidTypeNameFromString(typeToCreate);
		}

		// Token: 0x17001C67 RID: 7271
		// (get) Token: 0x060064E3 RID: 25827 RVA: 0x0016173E File Offset: 0x0015F93E
		internal CodeCompileUnit CodeCompileUnit
		{
			get
			{
				return this._codeCompileUnit;
			}
		}

		// Token: 0x060064E4 RID: 25828 RVA: 0x00161748 File Offset: 0x0015F948
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal static InstantiateObject GetFastObjectCreationDelegate(Type t)
		{
			Assembly assembly = t.Assembly;
			string text = Util.GetAssemblyShortName(t.Assembly);
			text = text.ToLower(CultureInfo.InvariantCulture);
			Type type = assembly.GetType("__ASP.FastObjectFactory_" + Util.MakeValidTypeNameFromString(text));
			if (type == null)
			{
				return null;
			}
			string createMethodNameForType = ObjectFactoryCodeDomTreeGenerator.GetCreateMethodNameForType(t.FullName);
			InstantiateObject instantiateObject;
			try
			{
				instantiateObject = (InstantiateObject)Delegate.CreateDelegate(typeof(InstantiateObject), type, createMethodNameForType);
			}
			catch
			{
				instantiateObject = null;
			}
			return instantiateObject;
		}

		// Token: 0x04003406 RID: 13318
		private CodeCompileUnit _codeCompileUnit;

		// Token: 0x04003407 RID: 13319
		private CodeTypeDeclaration _factoryClass;

		// Token: 0x04003408 RID: 13320
		private const string factoryClassNameBase = "FastObjectFactory_";

		// Token: 0x04003409 RID: 13321
		private const string factoryFullClassNameBase = "__ASP.FastObjectFactory_";

		// Token: 0x0400340A RID: 13322
		private static readonly string optionalAttributeTypeName = typeof(OptionalAttribute).FullName;
	}
}
