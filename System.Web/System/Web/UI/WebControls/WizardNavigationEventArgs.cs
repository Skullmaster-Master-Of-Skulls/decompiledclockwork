using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="P:System.Web.UI.WebControls.WizardNavigationEventArgs.CurrentStepIndex" /> property and the <see cref="P:System.Web.UI.WebControls.WizardNavigationEventArgs.NextStepIndex" /> property for navigation in wizard controls.</summary>
	// Token: 0x02000517 RID: 1303
	public class WizardNavigationEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WizardNavigationEventArgs" /> class.</summary>
		/// <param name="currentStepIndex">The index of the <see cref="T:System.Web.UI.WebControls.WizardStep" /> object that is currently displayed in the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</param>
		/// <param name="nextStepIndex">The index of the <see cref="T:System.Web.UI.WebControls.WizardStep" /> object that the <see cref="T:System.Web.UI.WebControls.Wizard" /> control will display next.</param>
		// Token: 0x06004225 RID: 16933 RVA: 0x000D8251 File Offset: 0x000D6451
		public WizardNavigationEventArgs(int currentStepIndex, int nextStepIndex)
		{
			this._currentStepIndex = currentStepIndex;
			this._nextStepIndex = nextStepIndex;
		}

		/// <summary>Gets or sets a value indicating whether the navigation to the next step in the wizard should be canceled.</summary>
		/// <returns>
		///     <see langword="true" /> if the navigation to the next step should be canceled; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06004226 RID: 16934 RVA: 0x000D8267 File Offset: 0x000D6467
		// (set) Token: 0x06004227 RID: 16935 RVA: 0x000D826F File Offset: 0x000D646F
		public bool Cancel
		{
			get
			{
				return this._cancel;
			}
			set
			{
				this._cancel = value;
			}
		}

		/// <summary>Gets the index of the <see cref="T:System.Web.UI.WebControls.WizardStep" /> object currently displayed in the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</summary>
		/// <returns>A zero-based index value that represents the <see cref="T:System.Web.UI.WebControls.WizardStep" /> object that is currently displayed in the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</returns>
		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06004228 RID: 16936 RVA: 0x000D8278 File Offset: 0x000D6478
		public int CurrentStepIndex
		{
			get
			{
				return this._currentStepIndex;
			}
		}

		/// <summary>Gets a value that represents the index of the <see cref="T:System.Web.UI.WebControls.WizardStep" /> object that the <see cref="T:System.Web.UI.WebControls.Wizard" /> control will display next.</summary>
		/// <returns>A zero-based index value that represents the <see cref="T:System.Web.UI.WebControls.WizardStep" /> object that the <see cref="T:System.Web.UI.WebControls.Wizard" /> control will display next.</returns>
		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x06004229 RID: 16937 RVA: 0x000D8280 File Offset: 0x000D6480
		public int NextStepIndex
		{
			get
			{
				return this._nextStepIndex;
			}
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x000D8288 File Offset: 0x000D6488
		internal void SetNextStepIndex(int nextStepIndex)
		{
			this._nextStepIndex = nextStepIndex;
		}

		// Token: 0x04002553 RID: 9555
		private int _currentStepIndex;

		// Token: 0x04002554 RID: 9556
		private int _nextStepIndex;

		// Token: 0x04002555 RID: 9557
		private bool _cancel;
	}
}
