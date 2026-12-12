using System;
using System.CodeDom;
using System.Web.Services.Protocols;

namespace System.Web.Services.Description
{
	// Token: 0x02000091 RID: 145
	internal class SoapHttpTransportImporter : SoapTransportImporter
	{
		// Token: 0x06000509 RID: 1289 RVA: 0x0002AFA4 File Offset: 0x000291A4
		public override bool IsSupportedTransport(string transport)
		{
			return transport == "http://schemas.xmlsoap.org/soap/http";
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0002AFB4 File Offset: 0x000291B4
		public override void ImportClass()
		{
			SoapAddressBinding soapAddressBinding = ((base.ImportContext.Port == null) ? null : ((SoapAddressBinding)base.ImportContext.Port.Extensions.Find(typeof(SoapAddressBinding))));
			if (base.ImportContext.Style == ServiceDescriptionImportStyle.Client)
			{
				base.ImportContext.CodeTypeDeclaration.BaseTypes.Add(typeof(SoapHttpClientProtocol).FullName);
				CodeConstructor codeConstructor = WebCodeGenerator.AddConstructor(base.ImportContext.CodeTypeDeclaration, new string[0], new string[0], null, CodeFlags.IsPublic);
				codeConstructor.Comments.Add(new CodeCommentStatement(Res.GetString("CodeRemarks"), true));
				bool flag = true;
				if (base.ImportContext is Soap12ProtocolImporter)
				{
					flag = false;
					CodeTypeReferenceExpression codeTypeReferenceExpression = new CodeTypeReferenceExpression(typeof(SoapProtocolVersion));
					CodeFieldReferenceExpression codeFieldReferenceExpression = new CodeFieldReferenceExpression(codeTypeReferenceExpression, Enum.Format(typeof(SoapProtocolVersion), SoapProtocolVersion.Soap12, "G"));
					CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "SoapVersion");
					CodeAssignStatement codeAssignStatement = new CodeAssignStatement(codePropertyReferenceExpression, codeFieldReferenceExpression);
					codeConstructor.Statements.Add(codeAssignStatement);
				}
				ServiceDescription serviceDescription = base.ImportContext.Binding.ServiceDescription;
				string text = ((soapAddressBinding != null) ? soapAddressBinding.Location : null);
				string appSettingUrlKey = serviceDescription.AppSettingUrlKey;
				string appSettingBaseUrl = serviceDescription.AppSettingBaseUrl;
				ProtocolImporterUtil.GenerateConstructorStatements(codeConstructor, text, appSettingUrlKey, appSettingBaseUrl, flag && !base.ImportContext.IsEncodedBinding);
				return;
			}
			if (base.ImportContext.Style == ServiceDescriptionImportStyle.Server)
			{
				base.ImportContext.CodeTypeDeclaration.BaseTypes.Add(typeof(WebService).FullName);
			}
		}
	}
}
