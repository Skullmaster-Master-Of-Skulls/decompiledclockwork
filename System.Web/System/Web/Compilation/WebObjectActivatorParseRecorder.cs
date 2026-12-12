using System;
using System.CodeDom;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x020007EF RID: 2031
	internal class WebObjectActivatorParseRecorder : ParseRecorder
	{
		// Token: 0x060060E0 RID: 24800 RVA: 0x0014DF18 File Offset: 0x0014C118
		public override void ProcessGeneratedCode(ControlBuilder builder, CodeCompileUnit codeCompileUnit, CodeTypeDeclaration baseType, CodeTypeDeclaration derivedType, CodeMemberMethod buildMethod, CodeMemberMethod dataBindingMethod)
		{
			if (derivedType != null && typeof(Control).IsAssignableFrom(builder.ControlType) && buildMethod != null)
			{
				CodeAssignStatement codeAssignStatement = WebObjectActivatorParseRecorder.FindControlCreateStatement(builder.ControlType, buildMethod.Statements);
				if (codeAssignStatement != null)
				{
					WebObjectActivatorParseRecorder.ReplaceControlCreateStatement(builder.ControlType, codeAssignStatement, buildMethod.Statements);
				}
			}
			base.ProcessGeneratedCode(builder, codeCompileUnit, baseType, derivedType, buildMethod, dataBindingMethod);
		}

		// Token: 0x060060E1 RID: 24801 RVA: 0x0014DF7C File Offset: 0x0014C17C
		private static CodeAssignStatement FindControlCreateStatement(Type controlType, CodeStatementCollection statements)
		{
			foreach (object obj in statements)
			{
				CodeAssignStatement codeAssignStatement = obj as CodeAssignStatement;
				if (codeAssignStatement != null)
				{
					CodeObjectCreateExpression codeObjectCreateExpression = codeAssignStatement.Right as CodeObjectCreateExpression;
					if (codeObjectCreateExpression != null && codeObjectCreateExpression.CreateType.BaseType == controlType.ToString() && codeObjectCreateExpression.Parameters.Count == 0 && codeAssignStatement.Left is CodeVariableReferenceExpression)
					{
						return codeAssignStatement;
					}
				}
			}
			return null;
		}

		// Token: 0x060060E2 RID: 24802 RVA: 0x0014E01C File Offset: 0x0014C21C
		private static void ReplaceControlCreateStatement(Type ctrlType, CodeAssignStatement objAssignStatement, CodeStatementCollection statements)
		{
			CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(new CodeTypeReferenceExpression("System.Web.HttpRuntime"), "WebObjectActivator");
			CodeVariableReferenceExpression codeVariableReferenceExpression = new CodeVariableReferenceExpression("__activator");
			CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(codePropertyReferenceExpression, "GetService", new CodeExpression[]
			{
				new CodeTypeOfExpression(ctrlType)
			});
			CodeCastExpression codeCastExpression = new CodeCastExpression(new CodeTypeReference(ctrlType), codeMethodInvokeExpression);
			CodeConditionStatement codeConditionStatement = new CodeConditionStatement
			{
				Condition = new CodeBinaryOperatorExpression(codeVariableReferenceExpression, CodeBinaryOperatorType.IdentityInequality, new CodePrimitiveExpression(null))
			};
			codeConditionStatement.TrueStatements.Add(new CodeAssignStatement(objAssignStatement.Left, codeCastExpression));
			if (WebObjectActivatorParseRecorder.DoesTypeHaveDefaultCtor(ctrlType))
			{
				codeConditionStatement.FalseStatements.Add(objAssignStatement);
			}
			else
			{
				CodeThrowExceptionStatement codeThrowExceptionStatement = new CodeThrowExceptionStatement(new CodeObjectCreateExpression(new CodeTypeReference(typeof(InvalidOperationException)), new CodeExpression[]
				{
					new CodePrimitiveExpression(SR.GetString("Could_not_create_type_instance", new object[] { ctrlType }))
				}));
				codeConditionStatement.FalseStatements.Add(codeThrowExceptionStatement);
			}
			int num = statements.IndexOf(objAssignStatement);
			statements.Insert(num, codeConditionStatement);
			statements.Insert(num, new CodeAssignStatement(codeVariableReferenceExpression, codePropertyReferenceExpression));
			statements.Insert(num, new CodeVariableDeclarationStatement(typeof(IServiceProvider), "__activator"));
			statements.Remove(objAssignStatement);
		}

		// Token: 0x060060E3 RID: 24803 RVA: 0x0014E150 File Offset: 0x0014C350
		private static bool DoesTypeHaveDefaultCtor(Type type)
		{
			if (type.GetConstructor(Type.EmptyTypes) != null)
			{
				return true;
			}
			foreach (ConstructorInfo constructorInfo in type.GetConstructors(BindingFlags.Instance | BindingFlags.Public))
			{
				if (WebObjectActivatorParseRecorder.DoesAllConstructorParametersHaveDefaultValue(constructorInfo))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060060E4 RID: 24804 RVA: 0x0014E198 File Offset: 0x0014C398
		private static bool DoesAllConstructorParametersHaveDefaultValue(ConstructorInfo ctor)
		{
			foreach (ParameterInfo parameterInfo in ctor.GetParameters())
			{
				bool flag = false;
				foreach (CustomAttributeData customAttributeData in parameterInfo.CustomAttributes)
				{
					if (customAttributeData.AttributeType == typeof(OptionalAttribute))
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
	}
}
