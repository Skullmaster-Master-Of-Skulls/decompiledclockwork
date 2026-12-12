using System;
using System.Reflection;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200050D RID: 1293
	internal static class ValidatorCompatibilityHelper
	{
		// Token: 0x06004110 RID: 16656 RVA: 0x000D4D24 File Offset: 0x000D2F24
		public static void RegisterArrayDeclaration(Control control, string arrayName, string arrayValue)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterArrayDeclaration", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { control, arrayName, arrayValue });
		}

		// Token: 0x06004111 RID: 16657 RVA: 0x000D4D64 File Offset: 0x000D2F64
		public static void RegisterClientScriptResource(Control control, string resourceName)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterNamedClientScriptResource", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { control, resourceName });
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x000D4DA0 File Offset: 0x000D2FA0
		public static void RegisterClientScriptResource(Control control, Type type, string resourceName)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterClientScriptResource", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { control, type, resourceName });
		}

		// Token: 0x06004113 RID: 16659 RVA: 0x000D4DE0 File Offset: 0x000D2FE0
		public static void RegisterExpandoAttribute(Control control, string controlId, string attributeName, string attributeValue, bool encode)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterExpandoAttribute", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { control, controlId, attributeName, attributeValue, encode });
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x000D4E2C File Offset: 0x000D302C
		public static void RegisterOnSubmitStatement(Control control, Type type, string key, string script)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterOnSubmitStatement", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { control, type, key, script });
		}

		// Token: 0x06004115 RID: 16661 RVA: 0x000D4E70 File Offset: 0x000D3070
		public static void RegisterStartupScript(Control control, Type type, string key, string script, bool addScriptTags)
		{
			Type scriptManagerType = control.Page.ScriptManagerType;
			scriptManagerType.InvokeMember("RegisterStartupScript", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { control, type, key, script, addScriptTags });
		}
	}
}
