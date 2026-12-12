using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides data for a <see cref="E:System.Web.UI.Design.IControlDesignerView.ViewEvent" /> event that is raised when the template mode changes for a control on the design surface.</summary>
	// Token: 0x02000073 RID: 115
	public class TemplateModeChangedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateModeChangedEventArgs" /> class with the specified template group.</summary>
		/// <param name="newTemplateGroup">A new template group that is used to initialize the <see cref="P:System.Web.UI.Design.TemplateModeChangedEventArgs.NewTemplateGroup" />.</param>
		// Token: 0x060003AE RID: 942 RVA: 0x00012157 File Offset: 0x00010357
		public TemplateModeChangedEventArgs(TemplateGroup newTemplateGroup)
		{
			this._newTemplateGroup = newTemplateGroup;
		}

		/// <summary>Gets the template group that was created when you entered template editing mode.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.TemplateGroup" /> if you entered template editing mode with a new template; otherwise, <see langword="null" />.</returns>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00012166 File Offset: 0x00010366
		public TemplateGroup NewTemplateGroup
		{
			get
			{
				return this._newTemplateGroup;
			}
		}

		// Token: 0x04000194 RID: 404
		private TemplateGroup _newTemplateGroup;
	}
}
