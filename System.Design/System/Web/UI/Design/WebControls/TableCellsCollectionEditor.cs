using System;
using System.ComponentModel.Design;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a user interface for editing the collection of cells in a table row.</summary>
	// Token: 0x02000124 RID: 292
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class TableCellsCollectionEditor : CollectionEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.TableCellsCollectionEditor" /> class.</summary>
		/// <param name="type">The type of the collection to edit.</param>
		// Token: 0x06000A9B RID: 2715 RVA: 0x00023ABB File Offset: 0x00021CBB
		public TableCellsCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Indicates whether multiple table cells can be selected at the same time.</summary>
		/// <returns>
		///   <see langword="true" /> if multiple cells can be selected at the same time; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000A9C RID: 2716 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool CanSelectMultipleInstances()
		{
			return false;
		}

		/// <summary>Creates an instance of the editor for use with the specified type.</summary>
		/// <param name="itemType">The <see cref="T:System.Type" /> of the item to create.</param>
		/// <returns>An object of the specified type.</returns>
		// Token: 0x06000A9D RID: 2717 RVA: 0x0002CBAB File Offset: 0x0002ADAB
		protected override object CreateInstance(Type itemType)
		{
			return Activator.CreateInstance(itemType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, null);
		}
	}
}
