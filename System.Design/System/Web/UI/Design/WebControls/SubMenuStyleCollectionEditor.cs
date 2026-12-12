using System;
using System.ComponentModel.Design;
using System.Design;
using System.Reflection;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor for the <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> object in the associated <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
	// Token: 0x02000122 RID: 290
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class SubMenuStyleCollectionEditor : CollectionEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.SubMenuStyleCollectionEditor" /> class.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the collection to edit.</param>
		// Token: 0x06000A94 RID: 2708 RVA: 0x00023ABB File Offset: 0x00021CBB
		public SubMenuStyleCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Gets a value indicating whether multiple <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> elements can be selected in the editor at one time.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x06000A95 RID: 2709 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool CanSelectMultipleInstances()
		{
			return false;
		}

		/// <summary>Creates a new form to display and edit the current <see cref="T:System.Web.UI.WebControls.SubMenuStyleCollection" /> collection.</summary>
		/// <returns>An instance of the <see cref="T:System.ComponentModel.Design.CollectionEditor.CollectionForm" /> to use as the <see cref="T:System.Web.UI.Design.WebControls.SubMenuStyleCollectionEditor" />.</returns>
		// Token: 0x06000A96 RID: 2710 RVA: 0x00043320 File Offset: 0x00041520
		protected override CollectionEditor.CollectionForm CreateCollectionForm()
		{
			CollectionEditor.CollectionForm collectionForm = base.CreateCollectionForm();
			collectionForm.Text = SR.GetString("CollectionEditorCaption", new object[] { "SubMenuStyle" });
			return collectionForm;
		}

		/// <summary>Creates a new instance of the specified collection item type.</summary>
		/// <param name="itemType">The <see cref="T:System.Type" /> of the item to create.</param>
		/// <returns>A new instance of the specified type, which should be <see cref="T:System.Web.UI.WebControls.SubMenuStyle" />.</returns>
		// Token: 0x06000A97 RID: 2711 RVA: 0x0002CBAB File Offset: 0x0002ADAB
		protected override object CreateInstance(Type itemType)
		{
			return Activator.CreateInstance(itemType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, null);
		}

		/// <summary>Gets the data types that this collection editor can create.</summary>
		/// <returns>A type array of the data types the <see cref="T:System.Web.UI.Design.WebControls.SubMenuStyleCollectionEditor" /> can create.</returns>
		// Token: 0x06000A98 RID: 2712 RVA: 0x00043353 File Offset: 0x00041553
		protected override Type[] CreateNewItemTypes()
		{
			return new Type[] { typeof(SubMenuStyle) };
		}
	}
}
