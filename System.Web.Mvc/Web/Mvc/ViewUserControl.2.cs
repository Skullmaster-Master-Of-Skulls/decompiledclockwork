using System;

namespace System.Web.Mvc
{
	/// <summary>Represents the information that is required in order to build a strongly typed user control.</summary>
	/// <typeparam name="TModel">The type of the model.</typeparam>
	// Token: 0x0200018D RID: 397
	public class ViewUserControl<TModel> : ViewUserControl
	{
		/// <summary>Gets the AJAX script for the view.</summary>
		/// <returns>The AJAX script for the view.</returns>
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0001E247 File Offset: 0x0001C447
		public new AjaxHelper<TModel> Ajax
		{
			get
			{
				if (this._ajaxHelper == null)
				{
					this._ajaxHelper = new AjaxHelper<TModel>(base.ViewContext, this);
				}
				return this._ajaxHelper;
			}
		}

		/// <summary>Gets the HTML for the view.</summary>
		/// <returns>The HTML for the view.</returns>
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0001E269 File Offset: 0x0001C469
		public new HtmlHelper<TModel> Html
		{
			get
			{
				if (this._htmlHelper == null)
				{
					this._htmlHelper = new HtmlHelper<TModel>(base.ViewContext, this);
				}
				return this._htmlHelper;
			}
		}

		/// <summary>Gets the model.</summary>
		/// <returns>A reference to the data model.</returns>
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0001E28B File Offset: 0x0001C48B
		public new TModel Model
		{
			get
			{
				return this.ViewData.Model;
			}
		}

		/// <summary>Gets or sets the view data.</summary>
		/// <returns>The view data.</returns>
		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0001E298 File Offset: 0x0001C498
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x0001E2A6 File Offset: 0x0001C4A6
		public new ViewDataDictionary<TModel> ViewData
		{
			get
			{
				base.EnsureViewData();
				return this._viewData;
			}
			set
			{
				this.SetViewData(value);
			}
		}

		/// <summary>Sets the view data for the view.</summary>
		/// <param name="viewData">The view data.</param>
		// Token: 0x06000B5F RID: 2911 RVA: 0x0001E2AF File Offset: 0x0001C4AF
		protected override void SetViewData(ViewDataDictionary viewData)
		{
			this._viewData = new ViewDataDictionary<TModel>(viewData);
			base.SetViewData(this._viewData);
		}

		// Token: 0x04000304 RID: 772
		private AjaxHelper<TModel> _ajaxHelper;

		// Token: 0x04000305 RID: 773
		private HtmlHelper<TModel> _htmlHelper;

		// Token: 0x04000306 RID: 774
		private ViewDataDictionary<TModel> _viewData;
	}
}
