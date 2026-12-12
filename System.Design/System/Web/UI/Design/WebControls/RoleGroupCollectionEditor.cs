using System;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a design-time editor for the <see cref="T:System.Web.UI.WebControls.RoleGroupCollection" /> class.</summary>
	// Token: 0x02000100 RID: 256
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class RoleGroupCollectionEditor : CollectionEditor
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.Design.WebControls.RoleGroupCollectionEditor" /> class.</summary>
		/// <param name="type">The type of objects in the collection.</param>
		// Token: 0x0600090E RID: 2318 RVA: 0x00023ABB File Offset: 0x00021CBB
		public RoleGroupCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Provides a value indicating whether the editor allows selection of multiple items in the collection.</summary>
		/// <returns>
		///   <see langword="false" />.</returns>
		// Token: 0x0600090F RID: 2319 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool CanSelectMultipleInstances()
		{
			return false;
		}
	}
}
