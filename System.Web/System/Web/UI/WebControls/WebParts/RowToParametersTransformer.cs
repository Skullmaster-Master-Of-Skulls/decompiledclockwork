using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Transforms data in a Web Parts connection from a provider that implements the <see cref="T:System.Web.UI.WebControls.WebParts.IWebPartRow" /> interface to a consumer expecting to receive data from a provider that implements the <see cref="T:System.Web.UI.WebControls.WebParts.IWebPartParameters" /> interface.</summary>
	// Token: 0x02000569 RID: 1385
	[WebPartTransformer(typeof(IWebPartRow), typeof(IWebPartParameters))]
	public sealed class RowToParametersTransformer : WebPartTransformer, IWebPartParameters
	{
		/// <summary>Provides an ASP.NET control that allows the user to configure a <see cref="T:System.Web.UI.WebControls.WebParts.RowToParametersTransformer" /> transformer in the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionsZone" /> zone.</summary>
		/// <returns>An ASP.NET control that displays a user interface (UI) that allows the user to configure a <see cref="T:System.Web.UI.WebControls.WebParts.RowToParametersTransformer" />.</returns>
		// Token: 0x06004645 RID: 17989 RVA: 0x000E751A File Offset: 0x000E571A
		public override Control CreateConfigurationControl()
		{
			return new RowToParametersTransformer.RowToParametersConfigurationWizard(this);
		}

		/// <summary>Gets or sets the list of names in the consumer that will receive the values from the provider.</summary>
		/// <returns>An array of <see cref="T:System.String" /> values representing the consumer fields.</returns>
		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x06004646 RID: 17990 RVA: 0x000E7522 File Offset: 0x000E5722
		// (set) Token: 0x06004647 RID: 17991 RVA: 0x000E7543 File Offset: 0x000E5743
		[TypeConverter(typeof(StringArrayConverter))]
		public string[] ConsumerFieldNames
		{
			get
			{
				if (this._consumerFieldNames == null)
				{
					return new string[0];
				}
				return (string[])this._consumerFieldNames.Clone();
			}
			set
			{
				this._consumerFieldNames = ((value != null) ? ((string[])value.Clone()) : null);
			}
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06004648 RID: 17992 RVA: 0x000E755C File Offset: 0x000E575C
		private PropertyDescriptorCollection ConsumerSchema
		{
			get
			{
				return this._consumerSchema;
			}
		}

		/// <summary>Gets or sets the list of field names from the provider.</summary>
		/// <returns>An array of <see cref="T:System.String" /> values representing the provider fields.</returns>
		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x06004649 RID: 17993 RVA: 0x000E7564 File Offset: 0x000E5764
		// (set) Token: 0x0600464A RID: 17994 RVA: 0x000E7585 File Offset: 0x000E5785
		[TypeConverter(typeof(StringArrayConverter))]
		public string[] ProviderFieldNames
		{
			get
			{
				if (this._providerFieldNames == null)
				{
					return new string[0];
				}
				return (string[])this._providerFieldNames.Clone();
			}
			set
			{
				this._providerFieldNames = ((value != null) ? ((string[])value.Clone()) : null);
			}
		}

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x0600464B RID: 17995 RVA: 0x000E759E File Offset: 0x000E579E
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

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x0600464C RID: 17996 RVA: 0x000E75B8 File Offset: 0x000E57B8
		private PropertyDescriptorCollection SelectedProviderSchema
		{
			get
			{
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				PropertyDescriptorCollection providerSchema = this.ProviderSchema;
				if (providerSchema != null && this._providerFieldNames != null && this._providerFieldNames.Length != 0)
				{
					foreach (string text in this._providerFieldNames)
					{
						PropertyDescriptor propertyDescriptor = providerSchema.Find(text, true);
						if (propertyDescriptor == null)
						{
							return new PropertyDescriptorCollection(null);
						}
						propertyDescriptorCollection.Add(propertyDescriptor);
					}
				}
				return propertyDescriptorCollection;
			}
		}

		// Token: 0x0600464D RID: 17997 RVA: 0x000E7624 File Offset: 0x000E5824
		private void CheckFieldNamesLength()
		{
			int num = ((this._consumerFieldNames != null) ? this._consumerFieldNames.Length : 0);
			int num2 = ((this._providerFieldNames != null) ? this._providerFieldNames.Length : 0);
			if (num != num2)
			{
				throw new InvalidOperationException(SR.GetString("RowToParametersTransformer_DifferentFieldNamesLength"));
			}
		}

		// Token: 0x0600464E RID: 17998 RVA: 0x000E7670 File Offset: 0x000E5870
		private void GetRowData(object rowData)
		{
			IDictionary dictionary = null;
			if (rowData != null)
			{
				PropertyDescriptorCollection schema = ((IWebPartParameters)this).Schema;
				dictionary = new HybridDictionary(schema.Count);
				if (schema.Count > 0)
				{
					PropertyDescriptorCollection selectedProviderSchema = this.SelectedProviderSchema;
					if (selectedProviderSchema != null && selectedProviderSchema.Count > 0 && selectedProviderSchema.Count == schema.Count)
					{
						for (int i = 0; i < selectedProviderSchema.Count; i++)
						{
							PropertyDescriptor propertyDescriptor = selectedProviderSchema[i];
							PropertyDescriptor propertyDescriptor2 = schema[i];
							dictionary[propertyDescriptor2.Name] = propertyDescriptor.GetValue(rowData);
						}
					}
				}
			}
			this._callback(dictionary);
		}

		// Token: 0x0600464F RID: 17999 RVA: 0x000E7704 File Offset: 0x000E5904
		protected internal override void LoadConfigurationState(object savedState)
		{
			if (savedState != null)
			{
				string[] array = (string[])savedState;
				int num = array.Length;
				if (num % 2 != 0)
				{
					throw new InvalidOperationException(SR.GetString("RowToParametersTransformer_DifferentFieldNamesLength"));
				}
				int num2 = num / 2;
				this._consumerFieldNames = new string[num2];
				this._providerFieldNames = new string[num2];
				for (int i = 0; i < num2; i++)
				{
					this._consumerFieldNames[i] = array[2 * i];
					this._providerFieldNames[i] = array[2 * i + 1];
				}
			}
		}

		// Token: 0x06004650 RID: 18000 RVA: 0x000E7778 File Offset: 0x000E5978
		protected internal override object SaveConfigurationState()
		{
			this.CheckFieldNamesLength();
			int num = ((this._consumerFieldNames != null) ? this._consumerFieldNames.Length : 0);
			if (num > 0)
			{
				string[] array = new string[num * 2];
				for (int i = 0; i < num; i++)
				{
					array[2 * i] = this._consumerFieldNames[i];
					array[2 * i + 1] = this._providerFieldNames[i];
				}
				return array;
			}
			return null;
		}

		/// <summary>Provides an object for transforming the data.</summary>
		/// <param name="providerData">The provider data to be transformed.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the data to be transformed.</returns>
		// Token: 0x06004651 RID: 18001 RVA: 0x000E77D7 File Offset: 0x000E59D7
		public override object Transform(object providerData)
		{
			this._provider = (IWebPartRow)providerData;
			return this;
		}

		/// <summary>Gets the value of the data from the connection provider.</summary>
		/// <param name="callback">The delegate instance to be used when retrieving a value.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="callback" /> equals <see langword="null" />.</exception>
		// Token: 0x06004652 RID: 18002 RVA: 0x000E77E8 File Offset: 0x000E59E8
		void IWebPartParameters.GetParametersData(ParametersCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this.CheckFieldNamesLength();
			if (this._provider != null)
			{
				this._callback = callback;
				this._provider.GetRowData(new RowCallback(this.GetRowData));
				return;
			}
			callback(null);
		}

		/// <summary>Gets the schema information for a data field that is used to share data between two Web Parts controls.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> containing the data schema.</returns>
		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x06004653 RID: 18003 RVA: 0x000E7838 File Offset: 0x000E5A38
		PropertyDescriptorCollection IWebPartParameters.Schema
		{
			get
			{
				this.CheckFieldNamesLength();
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				if (this._consumerSchema != null && this._consumerFieldNames != null && this._consumerFieldNames.Length != 0)
				{
					foreach (string text in this._consumerFieldNames)
					{
						PropertyDescriptor propertyDescriptor = this._consumerSchema.Find(text, true);
						if (propertyDescriptor == null)
						{
							return new PropertyDescriptorCollection(null);
						}
						propertyDescriptorCollection.Add(propertyDescriptor);
					}
				}
				return propertyDescriptorCollection;
			}
		}

		/// <summary>Sets the property descriptors for the properties that the consumer receives when the <see cref="M:System.Web.UI.WebControls.WebParts.IWebPartParameters.GetParametersData(System.Web.UI.WebControls.WebParts.ParametersCallback)" /> method is called.</summary>
		/// <param name="schema">The <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> object returned by <see cref="P:System.Web.UI.WebControls.WebParts.RowToParametersTransformer.System#Web#UI#WebControls#WebParts#IWebPartParameters#Schema" />.</param>
		// Token: 0x06004654 RID: 18004 RVA: 0x000E78A8 File Offset: 0x000E5AA8
		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
			this._consumerSchema = schema;
		}

		// Token: 0x04002694 RID: 9876
		private IWebPartRow _provider;

		// Token: 0x04002695 RID: 9877
		private string[] _consumerFieldNames;

		// Token: 0x04002696 RID: 9878
		private string[] _providerFieldNames;

		// Token: 0x04002697 RID: 9879
		private PropertyDescriptorCollection _consumerSchema;

		// Token: 0x04002698 RID: 9880
		private ParametersCallback _callback;

		// Token: 0x020009F0 RID: 2544
		private sealed class RowToParametersConfigurationWizard : TransformerConfigurationWizardBase
		{
			// Token: 0x06006D1E RID: 27934 RVA: 0x00186593 File Offset: 0x00184793
			public RowToParametersConfigurationWizard(RowToParametersTransformer owner)
			{
				this._owner = owner;
			}

			// Token: 0x17001E0C RID: 7692
			// (get) Token: 0x06006D1F RID: 27935 RVA: 0x001865A2 File Offset: 0x001847A2
			protected override PropertyDescriptorCollection ConsumerSchema
			{
				get
				{
					return this._owner.ConsumerSchema;
				}
			}

			// Token: 0x17001E0D RID: 7693
			// (get) Token: 0x06006D20 RID: 27936 RVA: 0x001865AF File Offset: 0x001847AF
			protected override PropertyDescriptorCollection ProviderSchema
			{
				get
				{
					return this._owner.ProviderSchema;
				}
			}

			// Token: 0x06006D21 RID: 27937 RVA: 0x001865BC File Offset: 0x001847BC
			protected override void CreateWizardSteps()
			{
				int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
				if (num > 0)
				{
					this._consumerFieldNames = new DropDownList[num / 2];
					ListItem[] array = null;
					int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
					if (num2 > 0)
					{
						array = new ListItem[num2 / 2];
						for (int i = 0; i < num2 / 2; i++)
						{
							array[i] = new ListItem(base.OldConsumerNames[2 * i], base.OldConsumerNames[2 * i + 1]);
						}
					}
					for (int j = 0; j < num / 2; j++)
					{
						WizardStep wizardStep = new WizardStep();
						wizardStep.Controls.Add(new LiteralControl(SR.GetString("RowToParametersTransformer_ProviderFieldName") + " "));
						Label label = new Label();
						label.Text = HttpUtility.HtmlEncode(base.OldProviderNames[2 * j]);
						label.Font.Bold = true;
						wizardStep.Controls.Add(label);
						wizardStep.Controls.Add(new LiteralControl("<br />"));
						DropDownList dropDownList = new DropDownList();
						dropDownList.ID = "ConsumerFieldName" + j.ToString();
						if (array != null)
						{
							dropDownList.Items.Add(new ListItem());
							string[] providerFieldNames = this._owner._providerFieldNames;
							string[] consumerFieldNames = this._owner._consumerFieldNames;
							string text = base.OldProviderNames[2 * j + 1];
							string text2 = null;
							if (providerFieldNames != null)
							{
								for (int k = 0; k < providerFieldNames.Length; k++)
								{
									if (string.Equals(providerFieldNames[k], text, StringComparison.OrdinalIgnoreCase) && consumerFieldNames != null && consumerFieldNames.Length > k)
									{
										text2 = consumerFieldNames[k];
										break;
									}
								}
							}
							foreach (ListItem listItem in array)
							{
								ListItem listItem2 = new ListItem(listItem.Text, listItem.Value);
								if (string.Equals(listItem2.Value, text2, StringComparison.OrdinalIgnoreCase))
								{
									listItem2.Selected = true;
								}
								dropDownList.Items.Add(listItem2);
							}
						}
						else
						{
							dropDownList.Items.Add(new ListItem(SR.GetString("RowToParametersTransformer_NoConsumerSchema")));
							dropDownList.Enabled = false;
						}
						this._consumerFieldNames[j] = dropDownList;
						Label label2 = new Label();
						label2.Text = SR.GetString("RowToParametersTransformer_ConsumerFieldName");
						label2.AssociatedControlID = dropDownList.ID;
						wizardStep.Controls.Add(label2);
						wizardStep.Controls.Add(new LiteralControl(" "));
						wizardStep.Controls.Add(dropDownList);
						this.WizardSteps.Add(wizardStep);
					}
					return;
				}
				WizardStep wizardStep2 = new WizardStep();
				wizardStep2.Controls.Add(new LiteralControl(SR.GetString("RowToParametersTransformer_NoProviderSchema")));
				this.WizardSteps.Add(wizardStep2);
			}

			// Token: 0x06006D22 RID: 27938 RVA: 0x00186890 File Offset: 0x00184A90
			protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
				if (num > 0)
				{
					for (int i = 0; i < this._consumerFieldNames.Length; i++)
					{
						DropDownList dropDownList = this._consumerFieldNames[i];
						if (dropDownList.Enabled)
						{
							string selectedValue = dropDownList.SelectedValue;
							if (!string.IsNullOrEmpty(selectedValue))
							{
								arrayList.Add(base.OldProviderNames[2 * i + 1]);
								arrayList2.Add(selectedValue);
							}
						}
					}
				}
				this._owner.ConsumerFieldNames = (string[])arrayList2.ToArray(typeof(string));
				this._owner.ProviderFieldNames = (string[])arrayList.ToArray(typeof(string));
				base.OnFinishButtonClick(e);
			}

			// Token: 0x04003A1E RID: 14878
			private DropDownList[] _consumerFieldNames;

			// Token: 0x04003A1F RID: 14879
			private RowToParametersTransformer _owner;

			// Token: 0x04003A20 RID: 14880
			private const string consumerFieldNameID = "ConsumerFieldName";
		}
	}
}
