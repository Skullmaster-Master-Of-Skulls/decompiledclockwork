using System;

namespace System.Web.UI
{
	// Token: 0x020002B3 RID: 691
	internal interface IScriptManager
	{
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001FAD RID: 8109
		bool SupportsPartialRendering { get; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001FAE RID: 8110
		bool IsInAsyncPostBack { get; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001FAF RID: 8111
		bool EnableCdn { get; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001FB0 RID: 8112
		bool EnableCdnFallback { get; }

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001FB1 RID: 8113
		bool IsDebuggingEnabled { get; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001FB2 RID: 8114
		bool IsSecureConnection { get; }

		// Token: 0x06001FB3 RID: 8115
		void RegisterArrayDeclaration(Control control, string arrayName, string arrayValue);

		// Token: 0x06001FB4 RID: 8116
		void RegisterClientScriptBlock(Control control, Type type, string key, string script, bool addScriptTags);

		// Token: 0x06001FB5 RID: 8117
		void RegisterClientScriptInclude(Control control, Type type, string key, string url);

		// Token: 0x06001FB6 RID: 8118
		void RegisterClientScriptResource(Control control, Type type, string resourceName);

		// Token: 0x06001FB7 RID: 8119
		void RegisterDispose(Control control, string disposeScript);

		// Token: 0x06001FB8 RID: 8120
		void RegisterExpandoAttribute(Control control, string controlId, string attributeName, string attributeValue, bool encode);

		// Token: 0x06001FB9 RID: 8121
		void RegisterHiddenField(Control control, string hiddenFieldName, string hiddenFieldValue);

		// Token: 0x06001FBA RID: 8122
		void RegisterOnSubmitStatement(Control control, Type type, string key, string script);

		// Token: 0x06001FBB RID: 8123
		void RegisterPostBackControl(Control control);

		// Token: 0x06001FBC RID: 8124
		void RegisterStartupScript(Control control, Type type, string key, string script, bool addScriptTags);

		// Token: 0x06001FBD RID: 8125
		void SetFocusInternal(string clientID);
	}
}
