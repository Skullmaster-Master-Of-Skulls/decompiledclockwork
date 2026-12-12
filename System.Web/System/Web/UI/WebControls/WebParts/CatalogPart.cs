using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for controls that reside in <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zones, and that provide catalogs of available Web server controls (especially <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls) that users can add to a Web page. </summary>
	// Token: 0x0200052A RID: 1322
	[Bindable(false)]
	[Designer("System.Web.UI.Design.WebControls.WebParts.CatalogPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class CatalogPart : Part
	{
		/// <summary>Gets a string that contains the actual current title of a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control.</summary>
		/// <returns>A string that represents the complete, visible title of the control. The default value is an empty string ("").</returns>
		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x06004304 RID: 17156 RVA: 0x000DC5A4 File Offset: 0x000DA7A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DisplayTitle
		{
			get
			{
				string text = this.Title;
				if (string.IsNullOrEmpty(text))
				{
					text = SR.GetString("Part_Untitled");
				}
				return text;
			}
		}

		/// <summary>Gets a reference to the current instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> class.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> for the current Web page.</returns>
		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x06004305 RID: 17157 RVA: 0x000DC5CC File Offset: 0x000DA7CC
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone that contains a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> that corresponds to the zone that contains the control.</returns>
		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x06004306 RID: 17158 RVA: 0x000DC5D4 File Offset: 0x000DA7D4
		protected CatalogZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		/// <summary>Returns a collection of descriptions of the available <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a catalog.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescriptionCollection" /> that contains a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> for each control in a catalog. </returns>
		// Token: 0x06004307 RID: 17159
		public abstract WebPartDescriptionCollection GetAvailableWebPartDescriptions();

		/// <summary>Retrieves the current state of a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control's parent zone. </summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> that contains the current state of the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone that contains a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control.</returns>
		// Token: 0x06004308 RID: 17160 RVA: 0x000DC5DC File Offset: 0x000DA7DC
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override IDictionary GetDesignModeState()
		{
			IDictionary dictionary = new HybridDictionary(1);
			dictionary["Zone"] = this.Zone;
			return dictionary;
		}

		/// <summary>Retrieves from a catalog the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that is referenced by the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> object passed to the method.</summary>
		/// <param name="description">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> that contains a reference to a specific <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> that is referenced by the object in the <paramref name="description" /> parameter.</returns>
		// Token: 0x06004309 RID: 17161
		public abstract WebPart GetWebPart(WebPartDescription description);

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" />  that contains the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control is <see langword="null" />.</exception>
		// Token: 0x0600430A RID: 17162 RVA: 0x000DC602 File Offset: 0x000DA802
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Zone == null)
			{
				throw new InvalidOperationException(SR.GetString("CatalogPart_MustBeInZone", new object[] { this.ID }));
			}
		}

		/// <summary>Sets design-time data for a control.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IDictionary" /> containing the design-time data for the control.</param>
		// Token: 0x0600430B RID: 17163 RVA: 0x000DC634 File Offset: 0x000DA834
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["Zone"];
				if (obj != null)
				{
					this.SetZone((CatalogZoneBase)obj);
				}
			}
		}

		// Token: 0x0600430C RID: 17164 RVA: 0x000DC65F File Offset: 0x000DA85F
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		// Token: 0x0600430D RID: 17165 RVA: 0x000DC668 File Offset: 0x000DA868
		internal void SetZone(CatalogZoneBase zone)
		{
			this._zone = zone;
		}

		// Token: 0x040025BA RID: 9658
		private WebPartManager _webPartManager;

		// Token: 0x040025BB RID: 9659
		private CatalogZoneBase _zone;
	}
}
