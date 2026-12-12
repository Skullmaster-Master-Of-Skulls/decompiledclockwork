using System;
using System.ComponentModel.Design;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a design-time editor in a design host, such as Microsoft Visual Studio 2005, for a <see cref="T:System.Web.UI.WebControls.StyleCollection" /> object.</summary>
	// Token: 0x02000121 RID: 289
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class StyleCollectionEditor : CollectionEditor
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.Design.WebControls.StyleCollectionEditor" /> class.</summary>
		/// <param name="type">The type to create an instance of.</param>
		// Token: 0x06000A92 RID: 2706 RVA: 0x00023ABB File Offset: 0x00021CBB
		public StyleCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Creates a new instance of the specified collection item type.</summary>
		/// <param name="itemType">The type to create an instance of.</param>
		/// <returns>A collection of the specified type.</returns>
		// Token: 0x06000A93 RID: 2707 RVA: 0x0002CBAB File Offset: 0x0002ADAB
		protected override object CreateInstance(Type itemType)
		{
			return Activator.CreateInstance(itemType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, null);
		}
	}
}
