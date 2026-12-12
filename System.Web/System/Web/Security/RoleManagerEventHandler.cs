using System;

namespace System.Web.Security
{
	/// <summary>Defines the delegate for the <see cref="E:System.Web.Security.RoleManagerModule.GetRoles" /> event of the <see cref="T:System.Web.Security.RoleManagerModule" /> class.</summary>
	/// <param name="sender">The <see cref="T:System.Web.Security.RoleManagerModule" /> that raised the <see cref="E:System.Web.Security.RoleManagerModule.GetRoles" /> event.</param>
	/// <param name="e">A <see cref="T:System.Web.Security.RoleManagerEventArgs" /> object that contains the event data.</param>
	// Token: 0x020005F1 RID: 1521
	// (Invoke) Token: 0x06004CB8 RID: 19640
	public delegate void RoleManagerEventHandler(object sender, RoleManagerEventArgs e);
}
