using System;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a base class for a data-binding handler.</summary>
	// Token: 0x02000021 RID: 33
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public abstract class DataBindingHandler
	{
		/// <summary>Binds the specified control.</summary>
		/// <param name="designerHost">The <see cref="T:System.ComponentModel.Design.IDesignerHost" /> for the document.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to bind.</param>
		// Token: 0x06000102 RID: 258
		public abstract void DataBindControl(IDesignerHost designerHost, Control control);
	}
}
