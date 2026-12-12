using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>Specifies where the grouping will be handled. There are two options:</para>
	/// 	<list type="bullet">
	/// 		<item>Server-side - <strong>GridTableView.GroupLoadMode.Server</strong></item>
	/// 		<item>Client-side -
	/// <strong>GridTableView.GroupLoadMode.Client</strong></item></list>
	/// </summary>
	// Token: 0x02001183 RID: 4483
	public enum GridGroupLoadMode
	{
		/// <summary>
		/// This is the default behavior. Groups are expanded after postback to the server
		/// for example: 
		/// <div class="LanguageSpecific" style="DISPLAY: block" name="Code_VB">
		/// 		<table class="CodeContainerTable" cellspacing="0" cellpadding="0" border="0">
		/// 			<tbody>
		/// 				<tr>
		/// 					<td nowrap="nowrap">
		/// 						<code class="VB">
		/// &lt;MasterTableView GroupLoadMode=<font color="black"><font class="string">"Server"</font>&gt;</font>
		/// 						</code></td></tr></tbody></table></div>
		/// </summary>
		// Token: 0x04003034 RID: 12340
		Server,
		/// <summary>
		/// Groups will be expanded client-side and no postback will be performed.<br />
		/// 	<div class="LanguageSpecific" style="DISPLAY: block" name="Code_VB">
		/// 		<table class="CodeContainerTable" cellspacing="0" cellpadding="0" border="0">
		/// 			<tbody>
		/// 				<tr>
		/// 					<td nowrap="nowrap">
		/// 						<code class="VB">
		/// &lt;MasterTableView GroupLoadMode=<font color="black"><font class="string">"Client"</font>&gt;</font>
		/// 						</code></td></tr></tbody></table></div>
		/// and set the client setting <strong>AllowGroupExpandCollapse</strong> to
		/// <strong>true:</strong><br />
		/// 	<div class="LanguageSpecific" style="DISPLAY: block" name="Code_VB">
		/// 		<table class="CodeContainerTable" cellspacing="0" cellpadding="0" border="0">
		/// 			<tbody>
		/// 				<tr>
		/// 					<td nowrap="nowrap">
		/// 						<code class="VB">
		/// &lt;ClientSettings AllowGroupExpandCollapse=<font color="black"><font class="string">"True"</font>&gt;</font>
		/// 						</code></td></tr></tbody></table></div>
		/// </summary>
		// Token: 0x04003035 RID: 12341
		Client
	}
}
