using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects in a control that acts as a wizard. This class cannot be inherited.</summary>
	// Token: 0x02000515 RID: 1301
	public sealed class WizardStepCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06004206 RID: 16902 RVA: 0x000D7F0A File Offset: 0x000D610A
		internal WizardStepCollection(Wizard wizard)
		{
			this._wizard = wizard;
			wizard.TemplatedSteps.Clear();
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects in the <see cref="T:System.Web.UI.WebControls.Wizard" /> control's <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects in the <see cref="T:System.Web.UI.WebControls.Wizard" /> control.</returns>
		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x06004207 RID: 16903 RVA: 0x000D7F24 File Offset: 0x000D6124
		public int Count
		{
			get
			{
				return this.Views.Count;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects in the collection can be modified.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection can be modified; otherwise, <see langword="false" />. </returns>
		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06004208 RID: 16904 RVA: 0x000D7F31 File Offset: 0x000D6131
		public bool IsReadOnly
		{
			get
			{
				return this.Views.IsReadOnly;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection is synchronized (thread-safe).</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x06004209 RID: 16905 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</returns>
		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x0600420A RID: 16906 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x0600420B RID: 16907 RVA: 0x000D7F3E File Offset: 0x000D613E
		private ViewCollection Views
		{
			get
			{
				return this._wizard.MultiView.Views;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object from the collection at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.WizardStep" /> object to retrieve.</param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object in the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection at the specified index location.</returns>
		// Token: 0x17001368 RID: 4968
		public WizardStepBase this[int index]
		{
			get
			{
				return (WizardStepBase)this.Views[index];
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to the end of the collection.</summary>
		/// <param name="wizardStep">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to append to the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object passed in is <see langword="null" />.</exception>
		// Token: 0x0600420D RID: 16909 RVA: 0x000D7F64 File Offset: 0x000D6164
		public void Add(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			wizardStep.PreventAutoID();
			WizardStepCollection.RemoveIfAlreadyExistsInWizard(wizardStep);
			wizardStep.Owner = this._wizard;
			this.Views.Add(wizardStep);
			this.AddTemplatedWizardStep(wizardStep);
			this.NotifyWizardStepsChanged();
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to the collection at the specified index location.</summary>
		/// <param name="index">The index location at which to insert <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object.</param>
		/// <param name="wizardStep">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to append to the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object passed in is <see langword="null" />.</exception>
		// Token: 0x0600420E RID: 16910 RVA: 0x000D7FB0 File Offset: 0x000D61B0
		public void AddAt(int index, WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			WizardStepCollection.RemoveIfAlreadyExistsInWizard(wizardStep);
			wizardStep.PreventAutoID();
			wizardStep.Owner = this._wizard;
			this.Views.AddAt(index, wizardStep);
			this.AddTemplatedWizardStep(wizardStep);
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x000D8000 File Offset: 0x000D6200
		private void AddTemplatedWizardStep(WizardStepBase wizardStep)
		{
			TemplatedWizardStep templatedWizardStep = wizardStep as TemplatedWizardStep;
			if (templatedWizardStep != null)
			{
				this._wizard.TemplatedSteps.Add(templatedWizardStep);
				this._wizard.RegisterCustomNavigationContainers(templatedWizardStep);
			}
		}

		/// <summary>Removes all <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects from the collection.</summary>
		// Token: 0x06004210 RID: 16912 RVA: 0x000D8034 File Offset: 0x000D6234
		public void Clear()
		{
			this.Views.Clear();
			this._wizard.TemplatedSteps.Clear();
			this.NotifyWizardStepsChanged();
		}

		/// <summary>Determines whether the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection contains a specific <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object.</summary>
		/// <param name="wizardStep">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to find in the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object is found in the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="wizardStep" /> is <see langword="null" />.</exception>
		// Token: 0x06004211 RID: 16913 RVA: 0x000D8057 File Offset: 0x000D6257
		public bool Contains(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			return this.Views.Contains(wizardStep);
		}

		/// <summary>Copies all the items from a <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="array">A zero-based array of <see cref="T:System.Web.UI.WebControls.WizardStepBase" /> objects that receives the items copied from the collection.</param>
		/// <param name="index">The position in the target array at which the array starts receiving the copied items.</param>
		// Token: 0x06004212 RID: 16914 RVA: 0x000D8073 File Offset: 0x000D6273
		public void CopyTo(WizardStepBase[] array, int index)
		{
			this.Views.CopyTo(array, index);
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" />-implemented object that can be used to iterate through the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects in the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" />-implemented object that contains all the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived objects in the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</returns>
		// Token: 0x06004213 RID: 16915 RVA: 0x000D8082 File Offset: 0x000D6282
		public IEnumerator GetEnumerator()
		{
			return this.Views.GetEnumerator();
		}

		/// <summary>Determines the index value that represents the position of the specified <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object in the collection.</summary>
		/// <param name="wizardStep">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to search for in the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</param>
		/// <returns>If found, the zero-based index of the first occurrence of the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object passed in within the current <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object passed in is <see langword="null" />.</exception>
		// Token: 0x06004214 RID: 16916 RVA: 0x000D808F File Offset: 0x000D628F
		public int IndexOf(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			return this.Views.IndexOf(wizardStep);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object into the collection at the specified index location.</summary>
		/// <param name="index">The index location at which to insert the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object.</param>
		/// <param name="wizardStep">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to insert into the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</param>
		// Token: 0x06004215 RID: 16917 RVA: 0x000D80AB File Offset: 0x000D62AB
		public void Insert(int index, WizardStepBase wizardStep)
		{
			this.AddAt(index, wizardStep);
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x000D80B5 File Offset: 0x000D62B5
		internal void NotifyWizardStepsChanged()
		{
			this._wizard.OnWizardStepsChanged();
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object from the collection.</summary>
		/// <param name="wizardStep">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to remove from the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object passed in is <see langword="null" />.</exception>
		// Token: 0x06004217 RID: 16919 RVA: 0x000D80C4 File Offset: 0x000D62C4
		public void Remove(WizardStepBase wizardStep)
		{
			if (wizardStep == null)
			{
				throw new ArgumentNullException("wizardStep");
			}
			this.Views.Remove(wizardStep);
			wizardStep.Owner = null;
			TemplatedWizardStep templatedWizardStep = wizardStep as TemplatedWizardStep;
			if (templatedWizardStep != null)
			{
				this._wizard.TemplatedSteps.Remove(templatedWizardStep);
			}
			this.NotifyWizardStepsChanged();
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object from the collection at the specified location.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.WizardStepBase" />-derived object to remove.</param>
		// Token: 0x06004218 RID: 16920 RVA: 0x000D8114 File Offset: 0x000D6314
		public void RemoveAt(int index)
		{
			WizardStepBase wizardStepBase = this.Views[index] as WizardStepBase;
			if (wizardStepBase != null)
			{
				wizardStepBase.Owner = null;
				TemplatedWizardStep templatedWizardStep = wizardStepBase as TemplatedWizardStep;
				if (templatedWizardStep != null)
				{
					this._wizard.TemplatedSteps.Remove(templatedWizardStep);
				}
			}
			this.Views.RemoveAt(index);
			this.NotifyWizardStepsChanged();
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x000D816B File Offset: 0x000D636B
		private static void RemoveIfAlreadyExistsInWizard(WizardStepBase wizardStep)
		{
			if (wizardStep.Owner != null)
			{
				wizardStep.Owner.WizardSteps.Remove(wizardStep);
			}
		}

		// Token: 0x0600421A RID: 16922 RVA: 0x000D8188 File Offset: 0x000D6388
		private static WizardStepBase GetStepAndVerify(object value)
		{
			WizardStepBase wizardStepBase = value as WizardStepBase;
			if (wizardStepBase == null)
			{
				throw new ArgumentException(SR.GetString("Wizard_WizardStepOnly"));
			}
			return wizardStepBase;
		}

		/// <summary>Copies all the items from a <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection to a one-dimensional array, starting at the specified index in the target array.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the items copied from the <see cref="T:System.Web.UI.WebControls.WizardStepCollection" /> collection.</param>
		/// <param name="index">The position in the target array at which to start receiving the copied content.</param>
		// Token: 0x0600421B RID: 16923 RVA: 0x000D8073 File Offset: 0x000D6273
		void ICollection.CopyTo(Array array, int index)
		{
			this.Views.CopyTo(array, index);
		}

		/// <summary>Gets a value indicating whether the collection has a fixed size.</summary>
		/// <returns>
		///     <see langword="true" /> if the collection has a fixed size; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x0600421C RID: 16924 RVA: 0x00007722 File Offset: 0x00005922
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the object at the specified index in the collection.</summary>
		/// <param name="index">The index of the object to get from the collection.</param>
		/// <returns>The object to be retrieved.</returns>
		// Token: 0x1700136A RID: 4970
		object IList.this[int index]
		{
			get
			{
				return this.Views[index];
			}
			set
			{
				this.RemoveAt(index);
				this.AddAt(index, WizardStepCollection.GetStepAndVerify(value));
			}
		}

		/// <summary>Appends the specified object to the end of the collection.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to append to the end of the collection.</param>
		/// <returns>The position into which the new element was inserted.</returns>
		// Token: 0x0600421F RID: 16927 RVA: 0x000D81D4 File Offset: 0x000D63D4
		int IList.Add(object value)
		{
			WizardStepBase stepAndVerify = WizardStepCollection.GetStepAndVerify(value);
			stepAndVerify.PreventAutoID();
			this.Add(stepAndVerify);
			return this.IndexOf(stepAndVerify);
		}

		/// <summary>Determines whether the collection contains the specified object.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Object" /> is found in the <see cref="T:System.Collections.IList" />; otherwise <see langword="false" />.</returns>
		// Token: 0x06004220 RID: 16928 RVA: 0x000D81FC File Offset: 0x000D63FC
		bool IList.Contains(object value)
		{
			return this.Contains(WizardStepCollection.GetStepAndVerify(value));
		}

		/// <summary>Determines the index value that represents the position of the specified object in the collection.</summary>
		/// <param name="value">The object to search for in the collection.</param>
		/// <returns>The index value of the specified object in the collection.</returns>
		// Token: 0x06004221 RID: 16929 RVA: 0x000D820A File Offset: 0x000D640A
		int IList.IndexOf(object value)
		{
			return this.IndexOf(WizardStepCollection.GetStepAndVerify(value));
		}

		/// <summary>Inserts the specified object in the collection at the specified position.</summary>
		/// <param name="index">The index at which to insert the object into the collection.</param>
		/// <param name="value">The object to insert into the collection.</param>
		// Token: 0x06004222 RID: 16930 RVA: 0x000D8218 File Offset: 0x000D6418
		void IList.Insert(int index, object value)
		{
			this.AddAt(index, WizardStepCollection.GetStepAndVerify(value));
		}

		/// <summary>Removes the specified object from the collection.</summary>
		/// <param name="value">The object to remove from the collection.</param>
		// Token: 0x06004223 RID: 16931 RVA: 0x000D8227 File Offset: 0x000D6427
		void IList.Remove(object value)
		{
			this.Remove(WizardStepCollection.GetStepAndVerify(value));
		}

		// Token: 0x04002552 RID: 9554
		private Wizard _wizard;
	}
}
