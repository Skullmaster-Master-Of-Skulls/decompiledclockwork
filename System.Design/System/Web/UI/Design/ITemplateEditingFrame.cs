using System;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design
{
	/// <summary>Provides an interface to manage a template editing area.</summary>
	// Token: 0x02000058 RID: 88
	[Obsolete("Use of this type is not recommended because template editing is handled in ControlDesigner. To support template editing expose template data in the TemplateGroups property and call SetViewFlags(ViewFlags.TemplateEditing, true). http://go.microsoft.com/fwlink/?linkid=14202")]
	public interface ITemplateEditingFrame : IDisposable
	{
		/// <summary>Gets the style for the editing frame.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the Web server control style attributes for the editing frame.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002C1 RID: 705
		Style ControlStyle { get; }

		/// <summary>Gets the name of the editing frame.</summary>
		/// <returns>The name of the editing frame.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002C2 RID: 706
		string Name { get; }

		/// <summary>Gets or sets the initial height of the control.</summary>
		/// <returns>The initial height of the control.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002C3 RID: 707
		// (set) Token: 0x060002C4 RID: 708
		int InitialHeight { get; set; }

		/// <summary>Gets or sets the initial width of the control.</summary>
		/// <returns>The initial width of the control.</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002C5 RID: 709
		// (set) Token: 0x060002C6 RID: 710
		int InitialWidth { get; set; }

		/// <summary>Gets a set of names of templates to use.</summary>
		/// <returns>An array of template names.</returns>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002C7 RID: 711
		string[] TemplateNames { get; }

		/// <summary>Gets the template styles for the control.</summary>
		/// <returns>An array of <see cref="T:System.Web.UI.WebControls.Style" /> objects that represent the template styles for the control.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002C8 RID: 712
		Style[] TemplateStyles { get; }

		/// <summary>Gets or sets the verb that invokes the template.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.TemplateEditingVerb" /> that invokes the template.</returns>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002C9 RID: 713
		// (set) Token: 0x060002CA RID: 714
		TemplateEditingVerb Verb { get; set; }

		/// <summary>Closes the control and optionally saves any changes.</summary>
		/// <param name="saveChanges">
		///   <see langword="true" /> if changes to the document should be saved; otherwise, <see langword="false" />.</param>
		// Token: 0x060002CB RID: 715
		void Close(bool saveChanges);

		/// <summary>Opens and displays the control.</summary>
		// Token: 0x060002CC RID: 716
		void Open();

		/// <summary>Resizes the control to the specified width and height.</summary>
		/// <param name="width">The new width for the control.</param>
		/// <param name="height">The new height for the control.</param>
		// Token: 0x060002CD RID: 717
		void Resize(int width, int height);

		/// <summary>Saves any changes to the document.</summary>
		// Token: 0x060002CE RID: 718
		void Save();

		/// <summary>Changes the name of the control to the specified name.</summary>
		/// <param name="newName">The new name for the control.</param>
		// Token: 0x060002CF RID: 719
		void UpdateControlName(string newName);
	}
}
