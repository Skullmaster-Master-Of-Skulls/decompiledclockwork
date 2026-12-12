using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000685 RID: 1669
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WizardStepCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x060051E3 RID: 20963 RVA: 0x0014B56A File Offset: 0x0014A56A
		internal WizardStepCollection(Wizard wizard)
		{
			this._wizard = wizard;
			wizard.TemplatedSteps.Clear();
		}

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x060051E4 RID: 20964 RVA: 0x0014B584 File Offset: 0x0014A584
		public int Count
		{
			get
			{
				return this.Views.Count;
			}
		}

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x060051E5 RID: 20965 RVA: 0x0014B591 File Offset: 0x0014A591
		public bool IsReadOnly
		{
			get
			{
				return this.Views.IsReadOnly;
			}
		}

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x060051E6 RID: 20966 RVA: 0x0014B59E File Offset: 0x0014A59E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x060051E7 RID: 20967 RVA: 0x0014B5A1 File Offset: 0x0014A5A1
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x060051E8 RID: 20968 RVA: 0x0014B5A4 File Offset: 0x0014A5A4
		private ViewCollection Views
		{
			get
			{
				return this._wizard.MultiView.Views;
			}
		}

		// Token: 0x170014D9 RID: 5337
		public WizardStepBase this[int index]
		{
			get
			{
				return (WizardStepBase)this.Views[index];
			}
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x0014B5CC File Offset: 0x0014A5CC
		public void Add(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			wizardStep.PreventAutoID();
			this.RemoveIfAlreadyExistsInWizard(wizardStep);
			wizardStep.Owner = this._wizard;
			this.Views.Add(wizardStep);
			if (wizardStep is TemplatedWizardStep)
			{
				this._wizard.TemplatedSteps.Add(wizardStep);
				this._wizard.RegisterCustomNavigationContainers((TemplatedWizardStep)wizardStep);
			}
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x0014B640 File Offset: 0x0014A640
		public void AddAt(int index, WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			this.RemoveIfAlreadyExistsInWizard(wizardStep);
			wizardStep.PreventAutoID();
			wizardStep.Owner = this._wizard;
			this.Views.AddAt(index, wizardStep);
			if (wizardStep is TemplatedWizardStep)
			{
				this._wizard.TemplatedSteps.Add(wizardStep);
				this._wizard.RegisterCustomNavigationContainers((TemplatedWizardStep)wizardStep);
			}
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x060051EC RID: 20972 RVA: 0x0014B6B2 File Offset: 0x0014A6B2
		public void Clear()
		{
			this.Views.Clear();
			this._wizard.TemplatedSteps.Clear();
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x060051ED RID: 20973 RVA: 0x0014B6D5 File Offset: 0x0014A6D5
		public bool Contains(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			return this.Views.Contains(wizardStep);
		}

		// Token: 0x060051EE RID: 20974 RVA: 0x0014B6F1 File Offset: 0x0014A6F1
		public void CopyTo(WizardStepBase[] array, int index)
		{
			this.Views.CopyTo(array, index);
		}

		// Token: 0x060051EF RID: 20975 RVA: 0x0014B700 File Offset: 0x0014A700
		public IEnumerator GetEnumerator()
		{
			return this.Views.GetEnumerator();
		}

		// Token: 0x060051F0 RID: 20976 RVA: 0x0014B70D File Offset: 0x0014A70D
		public int IndexOf(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			return this.Views.IndexOf(wizardStep);
		}

		// Token: 0x060051F1 RID: 20977 RVA: 0x0014B729 File Offset: 0x0014A729
		public void Insert(int index, WizardStepBase wizardStep)
		{
			this.AddAt(index, wizardStep);
		}

		// Token: 0x060051F2 RID: 20978 RVA: 0x0014B733 File Offset: 0x0014A733
		internal void NotifyWizardStepsChanged()
		{
			this._wizard.OnWizardStepsChanged();
		}

		// Token: 0x060051F3 RID: 20979 RVA: 0x0014B740 File Offset: 0x0014A740
		public void Remove(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			this.Views.Remove(wizardStep);
			wizardStep.Owner = null;
			if (wizardStep is TemplatedWizardStep)
			{
				this._wizard.TemplatedSteps.Remove(wizardStep);
			}
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x0014B790 File Offset: 0x0014A790
		public void RemoveAt(int index)
		{
			WizardStepBase wizardStepBase = this.Views[index] as WizardStepBase;
			if (wizardStepBase != null)
			{
				wizardStepBase.Owner = null;
				if (wizardStepBase is TemplatedWizardStep)
				{
					this._wizard.TemplatedSteps.Remove(wizardStepBase);
				}
			}
			this.Views.RemoveAt(index);
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x060051F5 RID: 20981 RVA: 0x0014B7E4 File Offset: 0x0014A7E4
		private void RemoveIfAlreadyExistsInWizard(WizardStepBase wizardStep)
		{
			if (wizardStep.Owner != null)
			{
				wizardStep.Owner.WizardSteps.Remove(wizardStep);
			}
		}

		// Token: 0x060051F6 RID: 20982 RVA: 0x0014B800 File Offset: 0x0014A800
		private WizardStepBase GetStepAndVerify(object value)
		{
			WizardStepBase wizardStepBase = value as WizardStepBase;
			if (wizardStepBase == null)
			{
				throw new ArgumentException(SR.GetString("Wizard_WizardStepOnly"));
			}
			return wizardStepBase;
		}

		// Token: 0x060051F7 RID: 20983 RVA: 0x0014B828 File Offset: 0x0014A828
		void ICollection.CopyTo(Array array, int index)
		{
			this.Views.CopyTo(array, index);
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x060051F8 RID: 20984 RVA: 0x0014B837 File Offset: 0x0014A837
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170014DB RID: 5339
		object IList.this[int index]
		{
			get
			{
				return this.Views[index];
			}
			set
			{
				this.RemoveAt(index);
				this.AddAt(index, this.GetStepAndVerify(value));
			}
		}

		// Token: 0x060051FB RID: 20987 RVA: 0x0014B860 File Offset: 0x0014A860
		int IList.Add(object value)
		{
			WizardStepBase stepAndVerify = this.GetStepAndVerify(value);
			stepAndVerify.PreventAutoID();
			this.Add(stepAndVerify);
			return this.IndexOf(stepAndVerify);
		}

		// Token: 0x060051FC RID: 20988 RVA: 0x0014B889 File Offset: 0x0014A889
		bool IList.Contains(object value)
		{
			return this.Contains(this.GetStepAndVerify(value));
		}

		// Token: 0x060051FD RID: 20989 RVA: 0x0014B898 File Offset: 0x0014A898
		int IList.IndexOf(object value)
		{
			return this.IndexOf(this.GetStepAndVerify(value));
		}

		// Token: 0x060051FE RID: 20990 RVA: 0x0014B8A7 File Offset: 0x0014A8A7
		void IList.Insert(int index, object value)
		{
			this.AddAt(index, this.GetStepAndVerify(value));
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x0014B8B7 File Offset: 0x0014A8B7
		void IList.Remove(object value)
		{
			this.Remove(this.GetStepAndVerify(value));
		}

		// Token: 0x04002DD3 RID: 11731
		private Wizard _wizard;
	}
}
