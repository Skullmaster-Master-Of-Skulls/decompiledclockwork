using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000478 RID: 1144
	internal sealed class MethodParameterValue : IStateManager
	{
		// Token: 0x06003882 RID: 14466 RVA: 0x000B7DEF File Offset: 0x000B5FEF
		internal void SetOwner(MethodParametersDictionary owner)
		{
			this._owner = owner;
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x000B7DF8 File Offset: 0x000B5FF8
		private void OnParameterChanged()
		{
			if (this._owner != null)
			{
				this._owner.CallOnParametersChanged();
			}
		}

		// Token: 0x06003884 RID: 14468 RVA: 0x000B7E10 File Offset: 0x000B6010
		internal void UpdateValue(object newValue)
		{
			object obj = this.ViewState[MethodParameterValue.s_valueViewStateKey];
			this.ViewState[MethodParameterValue.s_valueViewStateKey] = newValue;
			if ((newValue == null && obj != null) || (newValue != null && !newValue.Equals(obj)))
			{
				this.OnParameterChanged();
			}
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x06003885 RID: 14469 RVA: 0x000B7E57 File Offset: 0x000B6057
		private bool IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06003886 RID: 14470 RVA: 0x000B7E5F File Offset: 0x000B605F
		private StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._tracking)
					{
						this._viewState.TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x000B7E8D File Offset: 0x000B608D
		private void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this.ViewState.LoadViewState(savedState);
			}
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x000B7E9E File Offset: 0x000B609E
		private object SaveViewState()
		{
			if (this._viewState == null)
			{
				return null;
			}
			return this._viewState.SaveViewState();
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x000B7EB5 File Offset: 0x000B60B5
		private void TrackViewState()
		{
			this._tracking = true;
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x0600388A RID: 14474 RVA: 0x000B7ED1 File Offset: 0x000B60D1
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x000B7ED9 File Offset: 0x000B60D9
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x000B7EE2 File Offset: 0x000B60E2
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x000B7EEA File Offset: 0x000B60EA
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x04002286 RID: 8838
		private MethodParametersDictionary _owner;

		// Token: 0x04002287 RID: 8839
		private bool _tracking;

		// Token: 0x04002288 RID: 8840
		private StateBag _viewState;

		// Token: 0x04002289 RID: 8841
		private static readonly string s_valueViewStateKey = "ParameterValue";
	}
}
