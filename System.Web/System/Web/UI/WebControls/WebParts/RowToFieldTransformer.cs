using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Transforms data in a Web Parts connection from a provider that implements the <see cref="T:System.Web.UI.WebControls.WebParts.IWebPartRow" /> interface to a consumer expecting data through the <see cref="T:System.Web.UI.WebControls.WebParts.IWebPartField" /> interface.</summary>
	// Token: 0x02000568 RID: 1384
	[WebPartTransformer(typeof(IWebPartRow), typeof(IWebPartField))]
	public sealed class RowToFieldTransformer : WebPartTransformer, IWebPartField
	{
		/// <summary>Displays an ASP.NET control that configures a <see cref="T:System.Web.UI.WebControls.WebParts.RowToFieldTransformer" /> transformer in the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionsZone" /> zone.</summary>
		/// <returns>An ASP.NET control that configures a <see cref="T:System.Web.UI.WebControls.WebParts.RowToFieldTransformer" />.</returns>
		// Token: 0x0600463A RID: 17978 RVA: 0x000E7418 File Offset: 0x000E5618
		public override Control CreateConfigurationControl()
		{
			return new RowToFieldTransformer.RowToFieldConfigurationWizard(this);
		}

		/// <summary>Gets or sets the name of the value to transform.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of the field to transform.</returns>
		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x0600463B RID: 17979 RVA: 0x000E7420 File Offset: 0x000E5620
		// (set) Token: 0x0600463C RID: 17980 RVA: 0x000E7436 File Offset: 0x000E5636
		public string FieldName
		{
			get
			{
				if (this._fieldName == null)
				{
					return string.Empty;
				}
				return this._fieldName;
			}
			set
			{
				this._fieldName = value;
			}
		}

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x0600463D RID: 17981 RVA: 0x000E743F File Offset: 0x000E563F
		private PropertyDescriptorCollection ProviderSchema
		{
			get
			{
				if (this._provider == null)
				{
					return null;
				}
				return this._provider.Schema;
			}
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x000E7458 File Offset: 0x000E5658
		private void GetRowData(object rowData)
		{
			object obj = null;
			if (rowData != null)
			{
				PropertyDescriptor schema = ((IWebPartField)this).Schema;
				if (schema != null)
				{
					obj = schema.GetValue(rowData);
				}
			}
			this._callback(obj);
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x000E7488 File Offset: 0x000E5688
		protected internal override void LoadConfigurationState(object savedState)
		{
			this._fieldName = (string)savedState;
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x000E7496 File Offset: 0x000E5696
		protected internal override object SaveConfigurationState()
		{
			return this._fieldName;
		}

		/// <summary>Provides an object for transforming the data.</summary>
		/// <param name="providerData">The provider data to be transformed.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the data to be transformed.</returns>
		// Token: 0x06004641 RID: 17985 RVA: 0x000E749E File Offset: 0x000E569E
		public override object Transform(object providerData)
		{
			this._provider = (IWebPartRow)providerData;
			return this;
		}

		/// <summary>Returns the value of the field that is being used by the interface as the basis of a connection between two Web Parts controls.</summary>
		/// <param name="callback">The delegate instance to be used when retrieving a value.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="callback" /> equals <see langword="null" />.</exception>
		// Token: 0x06004642 RID: 17986 RVA: 0x000E74AD File Offset: 0x000E56AD
		void IWebPartField.GetFieldValue(FieldCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (this._provider != null)
			{
				this._callback = callback;
				this._provider.GetRowData(new RowCallback(this.GetRowData));
				return;
			}
			callback(null);
		}

		/// <summary>Gets the schema information for a data field that is used to share data between two Web Parts controls.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptor" /> describing the data schema.</returns>
		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x06004643 RID: 17987 RVA: 0x000E74EC File Offset: 0x000E56EC
		PropertyDescriptor IWebPartField.Schema
		{
			get
			{
				PropertyDescriptorCollection providerSchema = this.ProviderSchema;
				if (providerSchema == null)
				{
					return null;
				}
				return providerSchema.Find(this.FieldName, true);
			}
		}

		// Token: 0x04002691 RID: 9873
		private IWebPartRow _provider;

		// Token: 0x04002692 RID: 9874
		private string _fieldName;

		// Token: 0x04002693 RID: 9875
		private FieldCallback _callback;

		// Token: 0x020009EF RID: 2543
		private sealed class RowToFieldConfigurationWizard : TransformerConfigurationWizardBase
		{
			// Token: 0x06006D19 RID: 27929 RVA: 0x0018640D File Offset: 0x0018460D
			public RowToFieldConfigurationWizard(RowToFieldTransformer owner)
			{
				this._owner = owner;
			}

			// Token: 0x17001E0A RID: 7690
			// (get) Token: 0x06006D1A RID: 27930 RVA: 0x0000298D File Offset: 0x00000B8D
			protected override PropertyDescriptorCollection ConsumerSchema
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17001E0B RID: 7691
			// (get) Token: 0x06006D1B RID: 27931 RVA: 0x0018641C File Offset: 0x0018461C
			protected override PropertyDescriptorCollection ProviderSchema
			{
				get
				{
					return this._owner.ProviderSchema;
				}
			}

			// Token: 0x06006D1C RID: 27932 RVA: 0x0018642C File Offset: 0x0018462C
			protected override void CreateWizardSteps()
			{
				WizardStep wizardStep = new WizardStep();
				this._fieldName = new DropDownList();
				this._fieldName.ID = "FieldName";
				if (base.OldProviderNames != null)
				{
					for (int i = 0; i < base.OldProviderNames.Length / 2; i++)
					{
						ListItem listItem = new ListItem(base.OldProviderNames[2 * i], base.OldProviderNames[2 * i + 1]);
						if (string.Equals(listItem.Value, this._owner.FieldName, StringComparison.OrdinalIgnoreCase))
						{
							listItem.Selected = true;
						}
						this._fieldName.Items.Add(listItem);
					}
				}
				else
				{
					this._fieldName.Items.Add(new ListItem(SR.GetString("RowToFieldTransformer_NoProviderSchema")));
					this._fieldName.Enabled = false;
				}
				Label label = new Label();
				label.Text = SR.GetString("RowToFieldTransformer_FieldName");
				label.AssociatedControlID = this._fieldName.ID;
				wizardStep.Controls.Add(label);
				wizardStep.Controls.Add(new LiteralControl(" "));
				wizardStep.Controls.Add(this._fieldName);
				this.WizardSteps.Add(wizardStep);
			}

			// Token: 0x06006D1D RID: 27933 RVA: 0x00186558 File Offset: 0x00184758
			protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
			{
				string text = null;
				if (this._fieldName.Enabled)
				{
					text = this._fieldName.SelectedValue;
				}
				this._owner.FieldName = text;
				base.OnFinishButtonClick(e);
			}

			// Token: 0x04003A1B RID: 14875
			private DropDownList _fieldName;

			// Token: 0x04003A1C RID: 14876
			private RowToFieldTransformer _owner;

			// Token: 0x04003A1D RID: 14877
			private const string fieldNameID = "FieldName";
		}
	}
}
