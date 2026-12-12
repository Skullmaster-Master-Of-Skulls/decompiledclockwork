using System;
using System.Web.ModelBinding;

namespace System.Web.UI.WebControls
{
	/// <summary>Used to invoke the <see cref="M:System.Web.UI.Page.UpdateModel``1(``0)" /> or <see cref="M:System.Web.UI.Page.TryUpdateModel``1(``0)" /> method when the <see cref="T:System.Web.UI.Page" /> object is not directly accessible.</summary>
	// Token: 0x0200047B RID: 1147
	public class ModelMethodContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ModelMethodContext" /> class.</summary>
		/// <param name="page">The page object.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="page" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06003901 RID: 14593 RVA: 0x000B99BA File Offset: 0x000B7BBA
		public ModelMethodContext(Page page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			this._page = page;
		}

		/// <summary>Gets the model state.</summary>
		/// <returns>The model state.</returns>
		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06003902 RID: 14594 RVA: 0x000B99D7 File Offset: 0x000B7BD7
		public ModelStateDictionary ModelState
		{
			get
			{
				return this._page.ModelState;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.ModelMethodContext" /> object that corresponds to the <see cref="T:System.Web.UI.Page" /> object that is in the <see cref="P:System.Web.HttpContext.Current" /> property.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.ModelMethodContext" /> object., or <see langword="null" /> if the current request is not for a page.</returns>
		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06003903 RID: 14595 RVA: 0x000B99E4 File Offset: 0x000B7BE4
		public static ModelMethodContext Current
		{
			get
			{
				Page page = HttpContext.Current.Handler as Page;
				if (page != null)
				{
					return new ModelMethodContext(page);
				}
				return null;
			}
		}

		/// <summary>Updates the specified model instance using values from a value provider.</summary>
		/// <param name="model">The model.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		// Token: 0x06003904 RID: 14596 RVA: 0x000B9A0C File Offset: 0x000B7C0C
		public virtual void UpdateModel<TModel>(TModel model) where TModel : class
		{
			this._page.UpdateModel<TModel>(model);
		}

		/// <summary>Updates the specified model instance using values from the specified value provider.</summary>
		/// <param name="model">The model.</param>
		/// <param name="valueProvider">The value provider.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		// Token: 0x06003905 RID: 14597 RVA: 0x000B9A1A File Offset: 0x000B7C1A
		public virtual void UpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			this._page.UpdateModel<TModel>(model, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from a value provider.</summary>
		/// <param name="model">The model.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <returns>
		///     <see langword="true" /> if model binding is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003906 RID: 14598 RVA: 0x000B9A29 File Offset: 0x000B7C29
		public virtual bool TryUpdateModel<TModel>(TModel model) where TModel : class
		{
			return this._page.TryUpdateModel<TModel>(model);
		}

		/// <summary>Updates the specified model instance using values from the specified value provider.</summary>
		/// <param name="model">The model.</param>
		/// <param name="valueProvider">The value provider.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <returns>
		///     <see langword="true" /> if model binding is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003907 RID: 14599 RVA: 0x000B9A37 File Offset: 0x000B7C37
		public virtual bool TryUpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			return this._page.TryUpdateModel<TModel>(model, valueProvider);
		}

		// Token: 0x0400229F RID: 8863
		private Page _page;
	}
}
