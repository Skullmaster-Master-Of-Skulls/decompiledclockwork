using System;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides an editor in a design host such as Visual Studio 2005 to edit the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> object of a <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> Web server control.</summary>
	// Token: 0x020000B1 RID: 177
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class CreateUserWizardStepCollectionEditor : WizardStepCollectionEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.CreateUserWizardStepCollectionEditor" /> class using the given <see cref="T:System.Type" />.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the items in the collection associated with the collection editor.</param>
		// Token: 0x0600057A RID: 1402 RVA: 0x0001C156 File Offset: 0x0001A356
		public CreateUserWizardStepCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Gets the <see langword="Help" /> keyword used to display the Help topic or topic list when users click the Help button or press the F1 key in the editor's dialog box.</summary>
		/// <returns>The <see langword="Help" /> keyword to display the Help topic or topic list when Help is requested from the editor.</returns>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001C15F File Offset: 0x0001A35F
		protected override string HelpTopic
		{
			get
			{
				return "net.Asp.CreateUserWizard.StepCollectionEditor";
			}
		}

		/// <summary>Returns a value indicating whether a provided object can be removed from the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WizardStep" /> object to determine whether it can be removed from the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WizardStep" /> can be removed from the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600057C RID: 1404 RVA: 0x0001C166 File Offset: 0x0001A366
		protected override bool CanRemoveInstance(object value)
		{
			return !(value is CompleteWizardStep) && !(value is CreateUserWizardStep);
		}

		/// <summary>Creates a modal dialog box for editing the contents of a collection of <see cref="T:System.Web.UI.WebControls.CreateUserWizardStep" /> objects.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.CollectionEditor.CollectionForm" /> object.</returns>
		// Token: 0x0600057D RID: 1405 RVA: 0x0001C180 File Offset: 0x0001A380
		protected override CollectionEditor.CollectionForm CreateCollectionForm()
		{
			CollectionEditor.CollectionForm collectionForm = base.CreateCollectionForm();
			collectionForm.Text = SR.GetString("CreateUserWizardStepCollectionEditor_Caption");
			return collectionForm;
		}
	}
}
