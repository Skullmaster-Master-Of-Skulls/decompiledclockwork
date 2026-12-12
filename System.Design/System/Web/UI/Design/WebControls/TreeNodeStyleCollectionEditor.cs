using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a design-time editor in a design host, such as Microsoft Visual Studio 2005, for a <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" /> object.</summary>
	// Token: 0x0200012A RID: 298
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class TreeNodeStyleCollectionEditor : StyleCollectionEditor
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.Design.WebControls.TreeNodeStyleCollectionEditor" /> class.</summary>
		/// <param name="type">The type.</param>
		// Token: 0x06000ABC RID: 2748 RVA: 0x00044495 File Offset: 0x00042695
		public TreeNodeStyleCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Gets the data type that this collection edits.</summary>
		/// <returns>The data type that this collection edits.</returns>
		// Token: 0x06000ABD RID: 2749 RVA: 0x0004449E File Offset: 0x0004269E
		protected override Type CreateCollectionItemType()
		{
			return typeof(TreeNodeStyle);
		}
	}
}
