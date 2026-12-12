using System;
using System.CodeDom;
using System.Configuration;

namespace System.Web.Services.Description
{
	// Token: 0x0200004D RID: 77
	internal class ProtocolImporterUtil
	{
		// Token: 0x0600021E RID: 542 RVA: 0x000020FD File Offset: 0x000002FD
		private ProtocolImporterUtil()
		{
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00008DB8 File Offset: 0x00006FB8
		internal static void GenerateConstructorStatements(CodeConstructor ctor, string url, string appSettingUrlKey, string appSettingBaseUrl, bool soap11)
		{
			bool flag = url != null && url.Length > 0;
			bool flag2 = appSettingUrlKey != null && appSettingUrlKey.Length > 0;
			CodeAssignStatement codeAssignStatement = null;
			if (!flag && !flag2)
			{
				return;
			}
			CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "Url");
			if (flag)
			{
				CodeExpression codeExpression = new CodePrimitiveExpression(url);
				codeAssignStatement = new CodeAssignStatement(codePropertyReferenceExpression, codeExpression);
			}
			if (flag && !flag2)
			{
				ctor.Statements.Add(codeAssignStatement);
				return;
			}
			if (flag2)
			{
				CodeVariableReferenceExpression codeVariableReferenceExpression = new CodeVariableReferenceExpression("urlSetting");
				CodeTypeReferenceExpression codeTypeReferenceExpression = new CodeTypeReferenceExpression(typeof(ConfigurationManager));
				CodePropertyReferenceExpression codePropertyReferenceExpression2 = new CodePropertyReferenceExpression(codeTypeReferenceExpression, "AppSettings");
				CodeExpression codeExpression = new CodeIndexerExpression(codePropertyReferenceExpression2, new CodeExpression[]
				{
					new CodePrimitiveExpression(appSettingUrlKey)
				});
				ctor.Statements.Add(new CodeVariableDeclarationStatement(typeof(string), "urlSetting", codeExpression));
				if (appSettingBaseUrl == null || appSettingBaseUrl.Length == 0)
				{
					codeExpression = codeVariableReferenceExpression;
				}
				else
				{
					if (url == null || url.Length == 0)
					{
						throw new ArgumentException(Res.GetString("IfAppSettingBaseUrlArgumentIsSpecifiedThen0"));
					}
					string text = new Uri(appSettingBaseUrl).MakeRelative(new Uri(url));
					CodeExpression[] array = new CodeExpression[]
					{
						codeVariableReferenceExpression,
						new CodePrimitiveExpression(text)
					};
					codeExpression = new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(typeof(string)), "Concat", array);
				}
				CodeStatement[] array2 = new CodeStatement[]
				{
					new CodeAssignStatement(codePropertyReferenceExpression, codeExpression)
				};
				CodeBinaryOperatorExpression codeBinaryOperatorExpression = new CodeBinaryOperatorExpression(codeVariableReferenceExpression, CodeBinaryOperatorType.IdentityInequality, new CodePrimitiveExpression(null));
				if (flag)
				{
					ctor.Statements.Add(new CodeConditionStatement(codeBinaryOperatorExpression, array2, new CodeStatement[] { codeAssignStatement }));
					return;
				}
				ctor.Statements.Add(new CodeConditionStatement(codeBinaryOperatorExpression, array2));
			}
		}
	}
}
