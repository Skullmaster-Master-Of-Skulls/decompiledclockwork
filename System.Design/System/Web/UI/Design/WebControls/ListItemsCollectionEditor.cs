using System;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor for <see cref="T:System.Web.UI.WebControls.ListItemCollection" /> objects in a control that is derived from the <see cref="T:System.Web.UI.WebControls.ListControl" /> or a similar control.</summary>
	// Token: 0x020000DA RID: 218
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ListItemsCollectionEditor : CollectionEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.ListItemsCollectionEditor" /> class.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the collection to edit.</param>
		// Token: 0x06000769 RID: 1897 RVA: 0x00023ABB File Offset: 0x00021CBB
		public ListItemsCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Gets a value indicating whether multiple <see cref="T:System.Web.UI.WebControls.ListItem" /> elements can be selected at one time.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x0600076A RID: 1898 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool CanSelectMultipleInstances()
		{
			return false;
		}

		/// <summary>Gets the Help topic to display for the <see cref="T:System.Web.UI.Design.WebControls.ListItemsCollectionEditor" /> object.</summary>
		/// <returns>A <see cref="T:System.String" /> that specifies the Help topic to display.</returns>
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00028BA3 File Offset: 0x00026DA3
		protected override string HelpTopic
		{
			get
			{
				return "net.ComponentModel.CollectionEditor";
			}
		}
	}
}
