using System;
using System.ComponentModel.Design;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a user interface for editing rows of a table.</summary>
	// Token: 0x02000126 RID: 294
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class TableRowsCollectionEditor : CollectionEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.TableRowsCollectionEditor" /> class.</summary>
		/// <param name="type">The type of the collection to edit.</param>
		// Token: 0x06000AA0 RID: 2720 RVA: 0x00023ABB File Offset: 0x00021CBB
		public TableRowsCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Indicates whether multiple instances may be selected.</summary>
		/// <returns>
		///   <see langword="true" /> if multiple items can be selected at once; otherwise, <see langword="false" />. This implementation always returns <see langword="false" />.</returns>
		// Token: 0x06000AA1 RID: 2721 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool CanSelectMultipleInstances()
		{
			return false;
		}

		/// <summary>Creates an instance of the specified type.</summary>
		/// <param name="itemType">The <see cref="T:System.Type" /> of the item to create.</param>
		/// <returns>An object of the specified type.</returns>
		// Token: 0x06000AA2 RID: 2722 RVA: 0x0002CBAB File Offset: 0x0002ADAB
		protected override object CreateInstance(Type itemType)
		{
			return Activator.CreateInstance(itemType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, null);
		}
	}
}
