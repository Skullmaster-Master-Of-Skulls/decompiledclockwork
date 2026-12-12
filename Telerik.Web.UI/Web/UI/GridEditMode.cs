using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>To display the grid column editors inline when switching grid item in edit
	///     mode (see the screenshot below), you simply need to change the
	///     <strong>EditMode</strong> property to <strong>InPlace</strong>.</para>
	/// 	<div class="LanguageSpecific" name="Code_VB">
	/// 		<table class="CodeContainerTable" cellspacing="0" cellpadding="0" border="0">
	/// 			<tbody>
	/// 				<tr>
	/// 					<td nowrap="nowrap">
	/// 						<pre>
	/// 							<code>
	/// &lt;radg:RadGrid id=<font class="string" color="black">"RadGrid1"</font> runat=<font class="string" color="black">"server"</font>&gt;<br />&lt;MasterTableView AutoGenerateColumns=<font class="string" color="black">"True"</font> EditMode=<font color="black"><font class="string">"InPlace"</font> /&gt;<br />&lt;/radg:RadGrid&gt;</font>
	/// 							</code>
	/// 						</pre>
	/// 					</td>
	/// 				</tr>
	/// 			</tbody>
	/// 		</table>
	/// 	</div>
	/// 	<para class=""><img alt="A row in edit mode" src="Images/grd_EditMode_markedup.png" border="0" /></para>
	/// 	<para>To display the grid column editors in auto-generated form when switching grid
	///     item in edit mode (see the screenshot below), you simply need to change the
	///     MasterTableView <strong>EditMode</strong> property to
	///     <strong>EditForms</strong>.</para>
	/// 	<div class="LanguageSpecific">
	/// 		<table class="CodeContainerTable" cellspacing="0" cellpadding="0" border="0">
	/// 			<tbody>
	/// 				<tr>
	/// 					<td nowrap="nowrap">
	/// 						<pre>
	/// 							<code>
	/// &lt;radg:RadGrid id=<font class="string" color="black">"RadGrid1"</font> runat=<font class="string" color="black">"server"</font>&gt;<br />&lt;MasterTableView AutoGenerateColumns=<font class="string" color="black">"True"</font> EditMode=<font color="black"><font class="string">"EditForms"</font> /&gt;<br />&lt;/radg:RadGrid&gt;</font>
	/// 							</code>
	/// 						</pre>
	/// 					</td>
	/// 				</tr>
	/// 			</tbody>
	/// 		</table>
	/// 	</div><img alt="Edit in forms mode" src="images/grd_EditInForms_thumb.png" border="0" />
	/// </summary>
	// Token: 0x02001184 RID: 4484
	public enum GridEditMode
	{
		/// <summary>
		/// Telerik RadGrid will display the column editors inline when switching
		/// grid item in edit mode
		/// </summary>
		// Token: 0x04003037 RID: 12343
		InPlace,
		/// <summary>
		/// Telerik RadGrid will display the grid column editors in
		/// auto-generated form when switching grid item in edit mode
		/// </summary>
		// Token: 0x04003038 RID: 12344
		EditForms,
		// Token: 0x04003039 RID: 12345
		PopUp,
		// Token: 0x0400303A RID: 12346
		Batch
	}
}
