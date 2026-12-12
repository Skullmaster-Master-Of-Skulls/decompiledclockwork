using System;
using System.ComponentModel;

namespace System.Web.UI.Adapters
{
	/// <summary>Customizes rendering for the derived control to which the adapter is attached, to modify the default markup or behavior for specific browsers, and is the base class from which all control adapters inherit.</summary>
	// Token: 0x02000336 RID: 822
	public abstract class ControlAdapter
	{
		/// <summary>Gets a reference to the control to which this control adapter is attached.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Control" /> to which this <see cref="T:System.Web.UI.Adapters.ControlAdapter" /> is attached.</returns>
		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06002607 RID: 9735 RVA: 0x0007D568 File Offset: 0x0007B768
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected Control Control
		{
			get
			{
				return this._control;
			}
		}

		/// <summary>Gets a reference to the page where the control associated with this adapter resides.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Page" /> that provides access to the page instance where the associated control is situated.</returns>
		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x0007D570 File Offset: 0x0007B770
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected Page Page
		{
			get
			{
				if (this.Control != null)
				{
					return this.Control.Page;
				}
				return null;
			}
		}

		/// <summary>Gets a reference to the page adapter for the page where the associated control resides.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Adapters.PageAdapter" /> for the page where the control associated with the current <see cref="T:System.Web.UI.Adapters.ControlAdapter" /> is situated.</returns>
		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06002609 RID: 9737 RVA: 0x0007D587 File Offset: 0x0007B787
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected PageAdapter PageAdapter
		{
			get
			{
				if (this.Control != null && this.Control.Page != null)
				{
					return this.Control.Page.PageAdapter;
				}
				return null;
			}
		}

		/// <summary>Gets a reference to the browser capabilities of the client making the current HTTP request.</summary>
		/// <returns>An <see cref="T:System.Web.HttpBrowserCapabilities" /> specifying client browser and markup capabilities.</returns>
		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x0007D5B0 File Offset: 0x0007B7B0
		protected HttpBrowserCapabilities Browser
		{
			get
			{
				if (this._browser == null)
				{
					if (this.Page.RequestInternal != null)
					{
						this._browser = this.Page.RequestInternal.Browser;
					}
					else
					{
						HttpContext httpContext = HttpContext.Current;
						if (httpContext != null && httpContext.Request != null)
						{
							this._browser = httpContext.Request.Browser;
						}
					}
				}
				return this._browser;
			}
		}

		/// <summary>Overrides the <see cref="M:System.Web.UI.Control.OnInit(System.EventArgs)" /> method for the associated control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600260B RID: 9739 RVA: 0x0007D612 File Offset: 0x0007B812
		protected internal virtual void OnInit(EventArgs e)
		{
			this.Control.OnInit(e);
		}

		/// <summary>Overrides the <see cref="M:System.Web.UI.Control.OnLoad(System.EventArgs)" /> method for the associated control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600260C RID: 9740 RVA: 0x0007D620 File Offset: 0x0007B820
		protected internal virtual void OnLoad(EventArgs e)
		{
			this.Control.OnLoad(e);
		}

		/// <summary>Overrides the <see cref="M:System.Web.UI.Control.OnPreRender(System.EventArgs)" /> method for the associated control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600260D RID: 9741 RVA: 0x0007D62E File Offset: 0x0007B82E
		protected internal virtual void OnPreRender(EventArgs e)
		{
			this.Control.OnPreRender(e);
		}

		/// <summary>Generates the target-specific markup for the control to which the control adapter is attached.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> to use to render the target-specific output. </param>
		// Token: 0x0600260E RID: 9742 RVA: 0x0007D63C File Offset: 0x0007B83C
		protected internal virtual void Render(HtmlTextWriter writer)
		{
			if (this._control != null)
			{
				this._control.Render(writer);
			}
		}

		/// <summary>Generates the target-specific markup for the child controls in a composite control to which the control adapter is attached.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> to use to render the target-specific output. </param>
		// Token: 0x0600260F RID: 9743 RVA: 0x0007D652 File Offset: 0x0007B852
		protected virtual void RenderChildren(HtmlTextWriter writer)
		{
			if (this._control != null)
			{
				this._control.RenderChildren(writer);
			}
		}

		/// <summary>Overrides the <see cref="M:System.Web.UI.Control.OnUnload(System.EventArgs)" /> method for the associated control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002610 RID: 9744 RVA: 0x0007D668 File Offset: 0x0007B868
		protected internal virtual void OnUnload(EventArgs e)
		{
			this.Control.OnUnload(e);
		}

		/// <summary>Called prior to the rendering of a control. In a derived adapter class, generates opening tags that are required by a specific target but not needed by HTML browsers.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		// Token: 0x06002611 RID: 9745 RVA: 0x0007D676 File Offset: 0x0007B876
		protected internal virtual void BeginRender(HtmlTextWriter writer)
		{
			writer.BeginRender();
		}

		/// <summary>Creates the target-specific child controls for a composite control.</summary>
		// Token: 0x06002612 RID: 9746 RVA: 0x0007D67E File Offset: 0x0007B87E
		protected internal virtual void CreateChildControls()
		{
			this.Control.CreateChildControls();
		}

		/// <summary>Called after the rendering of a control. In a derived adapter class, generates closing tags that are required by a specific target but not needed by HTML browsers.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		// Token: 0x06002613 RID: 9747 RVA: 0x0007D68B File Offset: 0x0007B88B
		protected internal virtual void EndRender(HtmlTextWriter writer)
		{
			writer.EndRender();
		}

		/// <summary>Loads adapter control state information that was saved by <see cref="M:System.Web.UI.Adapters.ControlAdapter.SaveAdapterControlState" /> during a previous request to the page where the control associated with this control adapter resides.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that contains the adapter's control state information as a <see cref="T:System.Web.UI.StateBag" />. </param>
		// Token: 0x06002614 RID: 9748 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void LoadAdapterControlState(object state)
		{
		}

		/// <summary>Loads adapter view state information that was saved by <see cref="M:System.Web.UI.Adapters.ControlAdapter.SaveAdapterViewState" /> during a previous request to the page where the control associated with this control adapter resides.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that contains the adapter view state information as a <see cref="T:System.Web.UI.StateBag" />. </param>
		// Token: 0x06002615 RID: 9749 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void LoadAdapterViewState(object state)
		{
		}

		/// <summary>Saves control state information for the control adapter.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the adapter's control state information as a <see cref="T:System.Web.UI.StateBag" />. </returns>
		// Token: 0x06002616 RID: 9750 RVA: 0x0000298D File Offset: 0x00000B8D
		protected internal virtual object SaveAdapterControlState()
		{
			return null;
		}

		/// <summary>Saves view state information for the control adapter.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the adapter view state information as a <see cref="T:System.Web.UI.StateBag" />. </returns>
		// Token: 0x06002617 RID: 9751 RVA: 0x0000298D File Offset: 0x00000B8D
		protected internal virtual object SaveAdapterViewState()
		{
			return null;
		}

		// Token: 0x04001DB0 RID: 7600
		private HttpBrowserCapabilities _browser;

		// Token: 0x04001DB1 RID: 7601
		internal Control _control;
	}
}
