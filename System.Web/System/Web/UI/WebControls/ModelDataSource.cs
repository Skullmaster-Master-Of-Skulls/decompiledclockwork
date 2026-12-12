using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>The data source control used by data-bound controls to perform CRUD (create, read, update, delete) operations when model binding is in use. </summary>
	// Token: 0x02000479 RID: 1145
	public class ModelDataSource : IDataSource, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> class.</summary>
		/// <param name="dataControl">The data-bound control.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="dataControl" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06003890 RID: 14480 RVA: 0x000B7EFE File Offset: 0x000B60FE
		public ModelDataSource(Control dataControl)
		{
			if (dataControl == null)
			{
				throw new ArgumentNullException("dataControl");
			}
			this.DataControl = dataControl;
		}

		/// <summary>Updates the required properties for one-way data binding.</summary>
		/// <param name="modelTypeName">The name of the model type.</param>
		/// <param name="selectMethod">The name of the select method.</param>
		// Token: 0x06003891 RID: 14481 RVA: 0x000B7F1B File Offset: 0x000B611B
		public void UpdateProperties(string modelTypeName, string selectMethod)
		{
			this.UpdateProperties(modelTypeName, selectMethod, string.Empty, string.Empty, string.Empty, string.Empty);
		}

		/// <summary>Updates the required properties for two-way data binding.</summary>
		/// <param name="modelTypeName">The name of the model type.</param>
		/// <param name="selectMethod">The name of the select method.</param>
		/// <param name="updateMethod">The name of the update method.</param>
		/// <param name="insertMethod">The name of the insert method.</param>
		/// <param name="deleteMethod">The name of the delete method.</param>
		/// <param name="dataKeyName">The data key name.</param>
		// Token: 0x06003892 RID: 14482 RVA: 0x000B7F39 File Offset: 0x000B6139
		public void UpdateProperties(string modelTypeName, string selectMethod, string updateMethod, string insertMethod, string deleteMethod, string dataKeyName)
		{
			this.View.UpdateProperties(modelTypeName, selectMethod, updateMethod, insertMethod, deleteMethod, dataKeyName);
		}

		/// <summary>Gets the data-bound control that is using this control as a data source when model binding is in use.</summary>
		/// <returns>The data-bound control.</returns>
		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06003893 RID: 14483 RVA: 0x000B7F4F File Offset: 0x000B614F
		// (set) Token: 0x06003894 RID: 14484 RVA: 0x000B7F57 File Offset: 0x000B6157
		public Control DataControl { get; private set; }

		/// <summary>Occurs when model binding is in use and data methods are being called.</summary>
		// Token: 0x140000BD RID: 189
		// (add) Token: 0x06003895 RID: 14485 RVA: 0x000B7F60 File Offset: 0x000B6160
		// (remove) Token: 0x06003896 RID: 14486 RVA: 0x000B7F6E File Offset: 0x000B616E
		public event CallingDataMethodsEventHandler CallingDataMethods
		{
			add
			{
				this.View.CallingDataMethods += value;
			}
			remove
			{
				this.View.CallingDataMethods -= value;
			}
		}

		/// <summary>Gets the default (and only) view object for this data source control.</summary>
		/// <returns>The view object.</returns>
		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06003897 RID: 14487 RVA: 0x000B7F7C File Offset: 0x000B617C
		public virtual ModelDataSourceView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new ModelDataSourceView(this);
				}
				return this._view;
			}
		}

		/// <summary>Returns a value that indicates whether the control is tracking view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is tracking view state; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003898 RID: 14488 RVA: 0x000B7F98 File Offset: 0x000B6198
		protected virtual bool IsTrackingViewState()
		{
			return ((IStateManager)this.View).IsTrackingViewState;
		}

		/// <summary>Loads the previously saved view state.</summary>
		/// <param name="savedState">The saved view state.</param>
		// Token: 0x06003899 RID: 14489 RVA: 0x000B7FA5 File Offset: 0x000B61A5
		protected virtual void LoadViewState(object savedState)
		{
			((IStateManager)this.View).LoadViewState(savedState);
		}

		/// <summary>Saves the state of the control.</summary>
		/// <returns>Returns the control's current view state; otherwise, returns <see langword="null" />, if there is no view state associated with the control.</returns>
		// Token: 0x0600389A RID: 14490 RVA: 0x000B7FB3 File Offset: 0x000B61B3
		protected virtual object SaveViewState()
		{
			return ((IStateManager)this.View).SaveViewState();
		}

		/// <summary>Tracks view-state changes to the control so that they can be stored in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x0600389B RID: 14491 RVA: 0x000B7FC0 File Offset: 0x000B61C0
		protected virtual void TrackViewState()
		{
			((IStateManager)this.View).TrackViewState();
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x000B7FCD File Offset: 0x000B61CD
		private DataSourceView GetView(string viewName)
		{
			return this.View;
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x000B7FD5 File Offset: 0x000B61D5
		private ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[] { "DefaultView" };
			}
			return this._viewNames;
		}

		/// <summary>Occurs when the underlying data source has changed. The change may be due to a change in the control's properties, or a change in the data due to an edit action performed by the data source control.</summary>
		// Token: 0x140000BE RID: 190
		// (add) Token: 0x0600389E RID: 14494 RVA: 0x000B7FF9 File Offset: 0x000B61F9
		// (remove) Token: 0x0600389F RID: 14495 RVA: 0x000B8012 File Offset: 0x000B6212
		event EventHandler DataSourceChanged;

		/// <summary>Returns the view.</summary>
		/// <param name="viewName">The name of the view.</param>
		/// <returns>The view.</returns>
		// Token: 0x060038A0 RID: 14496 RVA: 0x000B802B File Offset: 0x000B622B
		DataSourceView IDataSource.GetView(string viewName)
		{
			return this.GetView(viewName);
		}

		/// <summary>Gets the view names.</summary>
		/// <returns>The view names.</returns>
		// Token: 0x060038A1 RID: 14497 RVA: 0x000B8034 File Offset: 0x000B6234
		ICollection IDataSource.GetViewNames()
		{
			return this.GetViewNames();
		}

		/// <summary>Returns a value that indicates whether the control is tracking view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is tracking view state; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x060038A2 RID: 14498 RVA: 0x000B803C File Offset: 0x000B623C
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState();
			}
		}

		/// <summary>Loads the previously saved view state.</summary>
		/// <param name="savedState">The saved view state.</param>
		// Token: 0x060038A3 RID: 14499 RVA: 0x000B8044 File Offset: 0x000B6244
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		/// <summary>Saves the state of the control.</summary>
		/// <returns>Returns the control's current view state; otherwise, returns <see langword="null" />, if there is no view state associated with the control.</returns>
		// Token: 0x060038A4 RID: 14500 RVA: 0x000B804D File Offset: 0x000B624D
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>Tracks view-state changes to the control so that they can be stored in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x060038A5 RID: 14501 RVA: 0x000B8055 File Offset: 0x000B6255
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400228A RID: 8842
		internal const string DefaultViewName = "DefaultView";

		// Token: 0x0400228B RID: 8843
		private ModelDataSourceView _view;

		// Token: 0x0400228C RID: 8844
		private ICollection _viewNames;

		// Token: 0x0400228D RID: 8845
		private EventHandler DataSourceChanged;
	}
}
