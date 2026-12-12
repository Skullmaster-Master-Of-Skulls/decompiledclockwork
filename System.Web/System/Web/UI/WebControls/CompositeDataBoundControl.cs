using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the base class for a tabular data-bound control that is composed of other server controls.</summary>
	// Token: 0x0200039D RID: 925
	public abstract class CompositeDataBoundControl : DataBoundControl, INamingContainer
	{
		/// <summary>Gets a value that indicates whether model binding is in use.</summary>
		/// <returns>
		///     <see langword="true" /> if model binding is in use; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06002C3A RID: 11322 RVA: 0x000903FF File Offset: 0x0008E5FF
		protected override bool IsUsingModelBinders
		{
			get
			{
				return !string.IsNullOrEmpty(this.SelectMethod) || !string.IsNullOrEmpty(this.UpdateMethod) || !string.IsNullOrEmpty(this.DeleteMethod) || !string.IsNullOrEmpty(this.InsertMethod);
			}
		}

		/// <summary>Gets or sets the name of the method to call in order to update data.</summary>
		/// <returns>The name of the method.</returns>
		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06002C3B RID: 11323 RVA: 0x00090438 File Offset: 0x0008E638
		// (set) Token: 0x06002C3C RID: 11324 RVA: 0x00090449 File Offset: 0x0008E649
		protected internal string UpdateMethod
		{
			get
			{
				return this._updateMethod ?? string.Empty;
			}
			set
			{
				if (!string.Equals(this._updateMethod, value, StringComparison.OrdinalIgnoreCase))
				{
					this._updateMethod = value;
					this.OnDataPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the name of the method to call in order to delete data.</summary>
		/// <returns>The name of the method.</returns>
		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06002C3D RID: 11325 RVA: 0x00090467 File Offset: 0x0008E667
		// (set) Token: 0x06002C3E RID: 11326 RVA: 0x00090478 File Offset: 0x0008E678
		protected internal string DeleteMethod
		{
			get
			{
				return this._deleteMethod ?? string.Empty;
			}
			set
			{
				if (!string.Equals(this._deleteMethod, value, StringComparison.OrdinalIgnoreCase))
				{
					this._deleteMethod = value;
					this.OnDataPropertyChanged();
				}
			}
		}

		/// <summary>Gets or sets the name of the method to call in order to insert data.</summary>
		/// <returns>The name of the method.</returns>
		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x00090496 File Offset: 0x0008E696
		// (set) Token: 0x06002C40 RID: 11328 RVA: 0x000904A7 File Offset: 0x0008E6A7
		protected internal string InsertMethod
		{
			get
			{
				return this._insertMethod ?? string.Empty;
			}
			set
			{
				if (!string.Equals(this._insertMethod, value, StringComparison.OrdinalIgnoreCase))
				{
					this._insertMethod = value;
					this.OnDataPropertyChanged();
				}
			}
		}

		/// <summary>Gets a collection of the child controls within the composite data-bound control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> that represents the child controls within the composite data-bound control.</returns>
		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x0008538E File Offset: 0x0008358E
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		/// <summary>Creates the control hierarchy that is used to render a composite data-bound control based on the values that are stored in view state.</summary>
		// Token: 0x06002C42 RID: 11330 RVA: 0x000904C8 File Offset: 0x0008E6C8
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			object obj = this.ViewState["_!ItemCount"];
			if (obj == null && base.RequiresDataBinding)
			{
				this.EnsureDataBound();
			}
			if (obj != null && (int)obj != -1)
			{
				DummyDataSource dummyDataSource = new DummyDataSource((int)obj);
				this.CreateChildControls(dummyDataSource, false);
				base.ClearChildViewState();
			}
		}

		/// <summary>When overridden in an abstract class, creates the control hierarchy that is used to render the composite data-bound control based on the values from the specified data source.</summary>
		/// <param name="dataSource">An <see cref="T:System.Collections.IEnumerable" /> that contains the values to bind to the control.</param>
		/// <param name="dataBinding">
		///       <see langword="true" /> to indicate that the <see cref="M:System.Web.UI.WebControls.CompositeDataBoundControl.CreateChildControls(System.Collections.IEnumerable,System.Boolean)" /> is called during data binding; otherwise, <see langword="false" />.</param>
		/// <returns>The number of items created by the <see cref="M:System.Web.UI.WebControls.CompositeDataBoundControl.CreateChildControls(System.Collections.IEnumerable,System.Boolean)" />.</returns>
		// Token: 0x06002C43 RID: 11331
		protected abstract int CreateChildControls(IEnumerable dataSource, bool dataBinding);

		/// <summary>Binds the data from the data source to the composite data-bound control.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IEnumerable" /> that contains the values to bind to the composite data-bound control.</param>
		// Token: 0x06002C44 RID: 11332 RVA: 0x0009052C File Offset: 0x0008E72C
		protected internal override void PerformDataBinding(IEnumerable data)
		{
			base.PerformDataBinding(data);
			this.Controls.Clear();
			base.ClearChildViewState();
			this.TrackViewState();
			int num = this.CreateChildControls(data, true);
			base.ChildControlsCreated = true;
			this.ViewState["_!ItemCount"] = num;
		}

		// Token: 0x04001F27 RID: 7975
		internal const string ItemCountViewStateKey = "_!ItemCount";

		// Token: 0x04001F28 RID: 7976
		private string _updateMethod;

		// Token: 0x04001F29 RID: 7977
		private string _insertMethod;

		// Token: 0x04001F2A RID: 7978
		private string _deleteMethod;
	}
}
