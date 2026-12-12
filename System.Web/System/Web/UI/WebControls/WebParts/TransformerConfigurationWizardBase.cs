using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200056F RID: 1391
	internal abstract class TransformerConfigurationWizardBase : Wizard, ITransformerConfigurationControl
	{
		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x06004695 RID: 18069
		protected abstract PropertyDescriptorCollection ConsumerSchema { get; }

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x06004696 RID: 18070 RVA: 0x000E96C3 File Offset: 0x000E78C3
		// (set) Token: 0x06004697 RID: 18071 RVA: 0x000E96CB File Offset: 0x000E78CB
		protected string[] OldConsumerNames
		{
			get
			{
				return this._oldConsumerNames;
			}
			set
			{
				this._oldConsumerNames = value;
			}
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06004698 RID: 18072 RVA: 0x000E96D4 File Offset: 0x000E78D4
		// (set) Token: 0x06004699 RID: 18073 RVA: 0x000E96DC File Offset: 0x000E78DC
		protected string[] OldProviderNames
		{
			get
			{
				return this._oldProviderNames;
			}
			set
			{
				this._oldProviderNames = value;
			}
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x0600469A RID: 18074
		protected abstract PropertyDescriptorCollection ProviderSchema { get; }

		// Token: 0x14000110 RID: 272
		// (add) Token: 0x0600469B RID: 18075 RVA: 0x000E96E5 File Offset: 0x000E78E5
		// (remove) Token: 0x0600469C RID: 18076 RVA: 0x000E96F8 File Offset: 0x000E78F8
		public event EventHandler Cancelled
		{
			add
			{
				base.Events.AddHandler(TransformerConfigurationWizardBase.EventCancelled, value);
			}
			remove
			{
				base.Events.RemoveHandler(TransformerConfigurationWizardBase.EventCancelled, value);
			}
		}

		// Token: 0x14000111 RID: 273
		// (add) Token: 0x0600469D RID: 18077 RVA: 0x000E970B File Offset: 0x000E790B
		// (remove) Token: 0x0600469E RID: 18078 RVA: 0x000E971E File Offset: 0x000E791E
		public event EventHandler Succeeded
		{
			add
			{
				base.Events.AddHandler(TransformerConfigurationWizardBase.EventSucceeded, value);
			}
			remove
			{
				base.Events.RemoveHandler(TransformerConfigurationWizardBase.EventSucceeded, value);
			}
		}

		// Token: 0x0600469F RID: 18079
		protected abstract void CreateWizardSteps();

		// Token: 0x060046A0 RID: 18080 RVA: 0x000E9734 File Offset: 0x000E7934
		protected internal override void LoadControlState(object savedState)
		{
			if (savedState == null)
			{
				this.CreateWizardSteps();
				base.LoadControlState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 3)
			{
				throw new ArgumentException(SR.GetString("Invalid_ControlState"));
			}
			if (array[1] != null)
			{
				this.OldProviderNames = (string[])array[1];
			}
			if (array[2] != null)
			{
				this.OldConsumerNames = (string[])array[2];
			}
			this.CreateWizardSteps();
			base.LoadControlState(array[0]);
		}

		// Token: 0x060046A1 RID: 18081 RVA: 0x000E97A4 File Offset: 0x000E79A4
		protected override void OnCancelButtonClick(EventArgs e)
		{
			this.OnCancelled(EventArgs.Empty);
			base.OnCancelButtonClick(e);
		}

		// Token: 0x060046A2 RID: 18082 RVA: 0x000E97B8 File Offset: 0x000E79B8
		private void OnCancelled(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TransformerConfigurationWizardBase.EventCancelled];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060046A3 RID: 18083 RVA: 0x000E97E6 File Offset: 0x000E79E6
		protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
		{
			this.OnSucceeded(EventArgs.Empty);
			base.OnFinishButtonClick(e);
		}

		// Token: 0x060046A4 RID: 18084 RVA: 0x000E97FC File Offset: 0x000E79FC
		protected internal override void OnInit(EventArgs e)
		{
			this.DisplayCancelButton = true;
			this.DisplaySideBar = false;
			if (this.Page != null)
			{
				this.Page.RegisterRequiresControlState(this);
				this.Page.PreRenderComplete += this.OnPagePreRenderComplete;
			}
			base.OnInit(e);
		}

		// Token: 0x060046A5 RID: 18085 RVA: 0x000E984C File Offset: 0x000E7A4C
		private void OnPagePreRenderComplete(object sender, EventArgs e)
		{
			string[] array = this.ConvertSchemaToArray(this.ProviderSchema);
			string[] array2 = this.ConvertSchemaToArray(this.ConsumerSchema);
			if (this.StringArraysDifferent(array, this.OldProviderNames) || this.StringArraysDifferent(array2, this.OldConsumerNames) || this.WizardSteps.Count == 0)
			{
				this.OldProviderNames = array;
				this.OldConsumerNames = array2;
				this.WizardSteps.Clear();
				base.ClearChildState();
				this.CreateWizardSteps();
				this.ActiveStepIndex = 0;
			}
		}

		// Token: 0x060046A6 RID: 18086 RVA: 0x000E98CC File Offset: 0x000E7ACC
		private string[] ConvertSchemaToArray(PropertyDescriptorCollection schema)
		{
			string[] array = null;
			if (schema != null && schema.Count > 0)
			{
				array = new string[schema.Count * 2];
				for (int i = 0; i < schema.Count; i++)
				{
					PropertyDescriptor propertyDescriptor = schema[i];
					if (propertyDescriptor != null)
					{
						array[2 * i] = propertyDescriptor.DisplayName;
						array[2 * i + 1] = propertyDescriptor.Name;
					}
				}
			}
			return array;
		}

		// Token: 0x060046A7 RID: 18087 RVA: 0x000E992C File Offset: 0x000E7B2C
		private void OnSucceeded(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TransformerConfigurationWizardBase.EventSucceeded];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060046A8 RID: 18088 RVA: 0x000E995C File Offset: 0x000E7B5C
		protected internal override object SaveControlState()
		{
			object[] array = new object[]
			{
				base.SaveControlState(),
				this.OldProviderNames,
				this.OldConsumerNames
			};
			for (int i = 0; i < 3; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x060046A9 RID: 18089 RVA: 0x000E99A0 File Offset: 0x000E7BA0
		private bool StringArraysDifferent(string[] arrA, string[] arrB)
		{
			int num = ((arrA == null) ? 0 : arrA.Length);
			int num2 = ((arrB == null) ? 0 : arrB.Length);
			if (num != num2)
			{
				return true;
			}
			for (int i = 0; i < num2; i++)
			{
				if (arrA[i] != arrB[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040026AE RID: 9902
		private string[] _oldProviderNames;

		// Token: 0x040026AF RID: 9903
		private string[] _oldConsumerNames;

		// Token: 0x040026B0 RID: 9904
		private const int baseIndex = 0;

		// Token: 0x040026B1 RID: 9905
		private const int oldProviderNamesIndex = 1;

		// Token: 0x040026B2 RID: 9906
		private const int oldConsumerNamesIndex = 2;

		// Token: 0x040026B3 RID: 9907
		private const int controlStateArrayLength = 3;

		// Token: 0x040026B4 RID: 9908
		private static readonly object EventCancelled = new object();

		// Token: 0x040026B5 RID: 9909
		private static readonly object EventSucceeded = new object();
	}
}
