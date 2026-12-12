using System;
using System.ComponentModel.Design;
using System.Design;
using System.Reflection;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a design-time editor in a design host such as Visual Studio 2005 for a <see cref="T:System.Web.UI.WebControls.WizardStepCollection" />.</summary>
	// Token: 0x0200013A RID: 314
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class WizardStepCollectionEditor : CollectionEditor
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.Design.WebControls.WizardStepCollectionEditor" /> class using the given <see cref="T:System.Type" />.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of items in the collection.</param>
		// Token: 0x06000B51 RID: 2897 RVA: 0x00023ABB File Offset: 0x00021CBB
		public WizardStepCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Indicates whether multiple instances may be selected.</summary>
		/// <returns>
		///   <see langword="true" /> if multiple items can be selected at once; otherwise, <see langword="false" />. This implementation always returns <see langword="false" />.</returns>
		// Token: 0x06000B52 RID: 2898 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool CanSelectMultipleInstances()
		{
			return false;
		}

		/// <summary>Creates a new form to display and edit the current collection.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.CollectionEditor.CollectionForm" /> to provide as the user interface for editing the collection.</returns>
		// Token: 0x06000B53 RID: 2899 RVA: 0x000496B0 File Offset: 0x000478B0
		protected override CollectionEditor.CollectionForm CreateCollectionForm()
		{
			CollectionEditor.CollectionForm collectionForm = base.CreateCollectionForm();
			collectionForm.Text = SR.GetString("CollectionEditorCaption", new object[] { "WizardStep" });
			return collectionForm;
		}

		/// <summary>Creates an instance of the collection of the specified <see cref="T:System.Type" />.</summary>
		/// <param name="itemType">The <see cref="T:System.Type" /> of collection to create.</param>
		/// <returns>A collection of the specified <paramref name="itemType" />.</returns>
		// Token: 0x06000B54 RID: 2900 RVA: 0x0002CBAB File Offset: 0x0002ADAB
		protected override object CreateInstance(Type itemType)
		{
			return Activator.CreateInstance(itemType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, null);
		}

		/// <summary>Retrieves the data types this collection can contain.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects.</returns>
		// Token: 0x06000B55 RID: 2901 RVA: 0x000496E3 File Offset: 0x000478E3
		protected override Type[] CreateNewItemTypes()
		{
			return new Type[]
			{
				typeof(WizardStep),
				typeof(TemplatedWizardStep)
			};
		}
	}
}
