using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the primary control in the Web Parts control set for hosting <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls on a Web page.</summary>
	// Token: 0x0200052D RID: 1325
	[Designer("System.Web.UI.Design.WebControls.WebParts.CatalogZoneDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class CatalogZone : CatalogZoneBase
	{
		/// <summary>Creates an instance of each <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> type that is declared in the zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartCollection" /> with references to all the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls in the zone.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control does not have an ID.</exception>
		// Token: 0x06004326 RID: 17190 RVA: 0x000DCD1C File Offset: 0x000DAF1C
		protected override CatalogPartCollection CreateCatalogParts()
		{
			CatalogPartCollection catalogPartCollection = new CatalogPartCollection();
			if (this._zoneTemplate != null)
			{
				Control control = new NonParentingControl();
				this._zoneTemplate.InstantiateIn(control);
				if (control.HasControls())
				{
					foreach (object obj in control.Controls)
					{
						Control control2 = (Control)obj;
						CatalogPart catalogPart = control2 as CatalogPart;
						if (catalogPart != null)
						{
							catalogPartCollection.Add(catalogPart);
						}
						else
						{
							LiteralControl literalControl = control2 as LiteralControl;
							if ((literalControl == null || literalControl.Text.Trim().Length != 0) && !base.DesignMode)
							{
								throw new InvalidOperationException(SR.GetString("CatalogZone_OnlyCatalogParts", new object[] { this.ID }));
							}
						}
					}
				}
			}
			return catalogPartCollection;
		}

		/// <summary>Gets or sets a template to contain child controls within a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZone" /> control in page persistence format.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that acts as a container for child controls in the zone.</returns>
		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06004327 RID: 17191 RVA: 0x000DCE00 File Offset: 0x000DB000
		// (set) Token: 0x06004328 RID: 17192 RVA: 0x000DCE08 File Offset: 0x000DB008
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(CatalogZone))]
		[TemplateInstance(TemplateInstance.Single)]
		public virtual ITemplate ZoneTemplate
		{
			get
			{
				return this._zoneTemplate;
			}
			set
			{
				base.InvalidateCatalogParts();
				this._zoneTemplate = value;
			}
		}

		// Token: 0x040025C1 RID: 9665
		private ITemplate _zoneTemplate;
	}
}
