using System;
using System.Design;

namespace System.Web.UI.Design
{
	/// <summary>Defines an editable region of content within the design-time markup for the associated control.</summary>
	// Token: 0x0200006C RID: 108
	public class TemplatedEditableDesignerRegion : EditableDesignerRegion
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplatedEditableDesignerRegion" /> class using the provided template definition.</summary>
		/// <param name="templateDefinition">A <see cref="T:System.Web.UI.Design.TemplateDefinition" /> instance for the template to edit.</param>
		// Token: 0x06000346 RID: 838 RVA: 0x00010FF0 File Offset: 0x0000F1F0
		public TemplatedEditableDesignerRegion(TemplateDefinition templateDefinition)
			: base(templateDefinition.Designer, templateDefinition.Name, templateDefinition.ServerControlsOnly)
		{
			this._templateDefinition = templateDefinition;
		}

		/// <summary>Gets or sets whether the template occurs only once per instance of the containing control, such as a <see langword="header" /> template, or can appear many times according to available data, such as an <see langword="item" /> template.</summary>
		/// <returns>
		///   <see langword="true" /> if the template appears only once; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000347 RID: 839 RVA: 0x00011011 File Offset: 0x0000F211
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00011019 File Offset: 0x0000F219
		public virtual bool IsSingleInstanceTemplate
		{
			get
			{
				return this._isSingleInstance;
			}
			set
			{
				this._isSingleInstance = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the template can be bound to a data source.</summary>
		/// <returns>
		///   <see langword="true" /> if the template represented by the region can be bound to a data source; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set this property.</exception>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00011022 File Offset: 0x0000F222
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0001102F File Offset: 0x0000F22F
		public override bool SupportsDataBinding
		{
			get
			{
				return this._templateDefinition.SupportsDataBinding;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("TemplateEditableDesignerRegion_CannotSetSupportsDataBinding"));
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.Design.TemplateDefinition" /> object describing the template that is referenced by the region.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.TemplateDefinition" /> object.</returns>
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00011040 File Offset: 0x0000F240
		public TemplateDefinition TemplateDefinition
		{
			get
			{
				return this._templateDefinition;
			}
		}

		// Token: 0x0400016E RID: 366
		private TemplateDefinition _templateDefinition;

		// Token: 0x0400016F RID: 367
		private bool _isSingleInstance;
	}
}
