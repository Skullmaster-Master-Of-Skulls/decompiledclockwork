using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the primary control in the Web Parts control set for hosting <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls on a Web page.</summary>
	// Token: 0x0200053A RID: 1338
	[Designer("System.Web.UI.Design.WebControls.WebParts.EditorZoneDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class EditorZone : EditorZoneBase
	{
		/// <summary>Creates all the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls declared within a zone template in page persistence format.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> that contains references to all the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls declared within the zone template.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control does not have an ID.</exception>
		// Token: 0x0600444F RID: 17487 RVA: 0x000E21FC File Offset: 0x000E03FC
		protected override EditorPartCollection CreateEditorParts()
		{
			EditorPartCollection editorPartCollection = new EditorPartCollection();
			if (this._zoneTemplate != null)
			{
				Control control = new NonParentingControl();
				this._zoneTemplate.InstantiateIn(control);
				if (control.HasControls())
				{
					foreach (object obj in control.Controls)
					{
						Control control2 = (Control)obj;
						EditorPart editorPart = control2 as EditorPart;
						if (editorPart != null)
						{
							editorPartCollection.Add(editorPart);
						}
						else
						{
							LiteralControl literalControl = control2 as LiteralControl;
							if ((literalControl == null || literalControl.Text.Trim().Length != 0) && !base.DesignMode)
							{
								throw new InvalidOperationException(SR.GetString("EditorZone_OnlyEditorParts", new object[] { this.ID }));
							}
						}
					}
				}
			}
			return editorPartCollection;
		}

		/// <summary>Provides a template to contain child controls within an <see cref="T:System.Web.UI.WebControls.WebParts.EditorZone" /> control in page persistence format.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> zone template that acts as a container for child controls in the zone.</returns>
		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x06004450 RID: 17488 RVA: 0x000E22E0 File Offset: 0x000E04E0
		// (set) Token: 0x06004451 RID: 17489 RVA: 0x000E22E8 File Offset: 0x000E04E8
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(EditorZone))]
		[TemplateInstance(TemplateInstance.Single)]
		public virtual ITemplate ZoneTemplate
		{
			get
			{
				return this._zoneTemplate;
			}
			set
			{
				base.InvalidateEditorParts();
				this._zoneTemplate = value;
			}
		}

		// Token: 0x04002623 RID: 9763
		private ITemplate _zoneTemplate;
	}
}
