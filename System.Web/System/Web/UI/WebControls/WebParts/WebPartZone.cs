using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the primary control in the Web Parts control set for hosting <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls on a Web page. </summary>
	// Token: 0x020005B7 RID: 1463
	[Designer("System.Web.UI.Design.WebControls.WebParts.WebPartZoneDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class WebPartZone : WebPartZoneBase
	{
		/// <summary>Gets or sets a reference to an <see cref="T:System.Web.UI.ITemplate" /> instance that contains the controls declared in the markup of a Web page.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</returns>
		/// <exception cref="T:System.InvalidOperationException">Registration of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in the zone is already complete.</exception>
		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x060049EB RID: 18923 RVA: 0x000F51EF File Offset: 0x000F33EF
		// (set) Token: 0x060049EC RID: 18924 RVA: 0x000F51F7 File Offset: 0x000F33F7
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		public virtual ITemplate ZoneTemplate
		{
			get
			{
				return this._zoneTemplate;
			}
			set
			{
				if (!base.DesignMode && this._registrationComplete)
				{
					throw new InvalidOperationException(SR.GetString("WebPart_SetZoneTemplateTooLate"));
				}
				this._zoneTemplate = value;
			}
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x000F5220 File Offset: 0x000F3420
		private void AddWebPartToList(WebPartCollection webParts, Control control)
		{
			WebPart webPart = control as WebPart;
			if (webPart == null && !(control is LiteralControl))
			{
				WebPartManager webPartManager = base.WebPartManager;
				if (webPartManager != null)
				{
					webPart = webPartManager.CreateWebPart(control);
				}
				else
				{
					webPart = WebPartManager.CreateWebPartStatic(control);
				}
			}
			if (webPart != null)
			{
				webParts.Add(webPart);
			}
		}

		/// <summary>Overrides the abstract base method and gets the initial set of static <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls contained within the zone's template.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartCollection" /> that contains all the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server controls contained in the zone's template. </returns>
		// Token: 0x060049EE RID: 18926 RVA: 0x000F5268 File Offset: 0x000F3468
		protected internal override WebPartCollection GetInitialWebParts()
		{
			WebPartCollection webPartCollection = new WebPartCollection();
			if (this.ZoneTemplate != null)
			{
				Control control = new NonParentingControl();
				this.ZoneTemplate.InstantiateIn(control);
				if (control.HasControls())
				{
					ControlCollection controls = control.Controls;
					foreach (object obj in controls)
					{
						Control control2 = (Control)obj;
						if (control2 is ContentPlaceHolder)
						{
							if (control2.HasControls())
							{
								Control[] array = new Control[control2.Controls.Count];
								control2.Controls.CopyTo(array, 0);
								foreach (Control control3 in array)
								{
									this.AddWebPartToList(webPartCollection, control3);
								}
							}
						}
						else
						{
							this.AddWebPartToList(webPartCollection, control2);
						}
					}
				}
			}
			return webPartCollection;
		}

		/// <summary>Overrides the base method to indicate that the zone has successfully been registered with the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x060049EF RID: 18927 RVA: 0x000F5358 File Offset: 0x000F3558
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this._registrationComplete = true;
		}

		// Token: 0x040027C0 RID: 10176
		private ITemplate _zoneTemplate;

		// Token: 0x040027C1 RID: 10177
		private bool _registrationComplete;
	}
}
