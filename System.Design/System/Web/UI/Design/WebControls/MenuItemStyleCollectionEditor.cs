using System;
using System.ComponentModel.Design;
using System.Design;
using System.Reflection;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor for <see cref="T:System.Web.UI.WebControls.MenuItemStyleCollection" /> objects in the associated <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
	// Token: 0x020000EA RID: 234
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class MenuItemStyleCollectionEditor : CollectionEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.MenuItemStyleCollectionEditor" /> class.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the collection to edit.</param>
		// Token: 0x06000809 RID: 2057 RVA: 0x00023ABB File Offset: 0x00021CBB
		public MenuItemStyleCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Gets a value indicating whether multiple <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> elements can be selected in the editor at one time.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x0600080A RID: 2058 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool CanSelectMultipleInstances()
		{
			return false;
		}

		/// <summary>Creates a new form to display and edit the current <see cref="T:System.Web.UI.WebControls.MenuItemStyleCollection" /> object.</summary>
		/// <returns>An instance of the <see cref="T:System.ComponentModel.Design.CollectionEditor.CollectionForm" /> to use as the <see cref="T:System.Web.UI.Design.WebControls.MenuItemStyleCollectionEditor" />.</returns>
		// Token: 0x0600080B RID: 2059 RVA: 0x0002CB78 File Offset: 0x0002AD78
		protected override CollectionEditor.CollectionForm CreateCollectionForm()
		{
			CollectionEditor.CollectionForm collectionForm = base.CreateCollectionForm();
			collectionForm.Text = SR.GetString("CollectionEditorCaption", new object[] { "MenuItemStyle" });
			return collectionForm;
		}

		/// <summary>Creates a new instance of the specified collection item type.</summary>
		/// <param name="itemType">The <see cref="T:System.Type" /> of item to create.</param>
		/// <returns>A new instance of the specified type, <see cref="T:System.Web.UI.WebControls.MenuItemStyle" />.</returns>
		// Token: 0x0600080C RID: 2060 RVA: 0x0002CBAB File Offset: 0x0002ADAB
		protected override object CreateInstance(Type itemType)
		{
			return Activator.CreateInstance(itemType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, null);
		}

		/// <summary>Gets the data types that this collection editor can create.</summary>
		/// <returns>A type array of the data types the <see cref="T:System.Web.UI.Design.WebControls.MenuItemStyleCollectionEditor" /> can create.</returns>
		// Token: 0x0600080D RID: 2061 RVA: 0x0002CBBB File Offset: 0x0002ADBB
		protected override Type[] CreateNewItemTypes()
		{
			return new Type[] { typeof(MenuItemStyle) };
		}
	}
}
