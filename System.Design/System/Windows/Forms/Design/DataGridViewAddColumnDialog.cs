using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Design;
using System.Drawing;
using System.Globalization;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002B8 RID: 696
	internal partial class DataGridViewAddColumnDialog : Form
	{
		// Token: 0x06001B82 RID: 7042 RVA: 0x000A372C File Offset: 0x000A192C
		public DataGridViewAddColumnDialog(DataGridViewColumnCollection dataGridViewColumns, DataGridView liveDataGridView)
		{
			this.dataGridViewColumns = dataGridViewColumns;
			this.liveDataGridView = liveDataGridView;
			Font font = Control.DefaultFont;
			IUIService iuiservice = (IUIService)this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iUIServiceType);
			if (iuiservice != null)
			{
				font = (Font)iuiservice.Styles["DialogFont"];
			}
			this.Font = font;
			this.InitializeComponent();
			this.EnableDataBoundSection();
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000A37A8 File Offset: 0x000A19A8
		private void AddColumn()
		{
			Type columnType = ((DataGridViewAddColumnDialog.ComboBoxItem)this.columnTypesCombo.SelectedItem).ColumnType;
			DataGridViewColumn dataGridViewColumn = Activator.CreateInstance(columnType) as DataGridViewColumn;
			bool flag = this.dataGridViewColumns.Count > this.insertAtPosition && this.dataGridViewColumns[this.insertAtPosition].Frozen;
			dataGridViewColumn.Frozen = flag;
			if (!this.persistChangesToDesigner)
			{
				dataGridViewColumn.HeaderText = this.headerTextBox.Text;
				dataGridViewColumn.Name = this.nameTextBox.Text;
				dataGridViewColumn.DisplayIndex = -1;
				this.dataGridViewColumns.Insert(this.insertAtPosition, dataGridViewColumn);
				this.insertAtPosition++;
			}
			dataGridViewColumn.HeaderText = this.headerTextBox.Text;
			dataGridViewColumn.Name = this.nameTextBox.Text;
			dataGridViewColumn.Visible = this.visibleCheckBox.Checked;
			dataGridViewColumn.Frozen = this.frozenCheckBox.Checked || flag;
			dataGridViewColumn.ReadOnly = this.readOnlyCheckBox.Checked;
			if (this.dataBoundColumnRadioButton.Checked && this.dataColumns.SelectedIndex > -1)
			{
				dataGridViewColumn.DataPropertyName = ((DataGridViewAddColumnDialog.ListBoxItem)this.dataColumns.SelectedItem).PropertyName;
			}
			if (this.persistChangesToDesigner)
			{
				try
				{
					dataGridViewColumn.DisplayIndex = -1;
					this.dataGridViewColumns.Insert(this.insertAtPosition, dataGridViewColumn);
					this.insertAtPosition++;
					this.liveDataGridView.Site.Container.Add(dataGridViewColumn, dataGridViewColumn.Name);
				}
				catch (InvalidOperationException ex)
				{
					IUIService iuiservice = (IUIService)this.liveDataGridView.Site.GetService(typeof(IUIService));
					DataGridViewDesigner.ShowErrorDialog(iuiservice, ex, this.liveDataGridView);
					return;
				}
			}
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataGridViewColumn);
			PropertyDescriptor propertyDescriptor = properties["UserAddedColumn"];
			if (propertyDescriptor != null)
			{
				propertyDescriptor.SetValue(dataGridViewColumn, true);
			}
			this.nameTextBox.Text = (this.headerTextBox.Text = this.AssignName());
			this.nameTextBox.Focus();
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000A39D0 File Offset: 0x000A1BD0
		private string AssignName()
		{
			int num = 1;
			string text = "Column" + num.ToString(CultureInfo.InvariantCulture);
			IContainer container = null;
			IDesignerHost designerHost = this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iDesignerHostType) as IDesignerHost;
			if (designerHost != null)
			{
				container = designerHost.Container;
			}
			while (!DataGridViewAddColumnDialog.ValidName(text, this.dataGridViewColumns, container, null, this.liveDataGridView.Columns, !this.persistChangesToDesigner))
			{
				num++;
				text = "Column" + num.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000A3A80 File Offset: 0x000A1C80
		private void EnableDataBoundSection()
		{
			bool flag = this.dataColumns.Items.Count > 0;
			if (flag)
			{
				this.dataBoundColumnRadioButton.Enabled = true;
				this.dataBoundColumnRadioButton.Checked = true;
				this.dataBoundColumnRadioButton.Focus();
				this.headerTextBox.Text = (this.nameTextBox.Text = this.AssignName());
				return;
			}
			this.dataBoundColumnRadioButton.Enabled = false;
			this.unboundColumnRadioButton.Checked = true;
			this.nameTextBox.Focus();
			this.headerTextBox.Text = (this.nameTextBox.Text = this.AssignName());
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000A3B2C File Offset: 0x000A1D2C
		public static ComponentDesigner GetComponentDesignerForType(ITypeResolutionService tr, Type type)
		{
			ComponentDesigner componentDesigner = null;
			DesignerAttribute designerAttribute = null;
			AttributeCollection attributes = TypeDescriptor.GetAttributes(type);
			for (int i = 0; i < attributes.Count; i++)
			{
				DesignerAttribute designerAttribute2 = attributes[i] as DesignerAttribute;
				if (designerAttribute2 != null)
				{
					Type type2 = Type.GetType(designerAttribute2.DesignerBaseTypeName);
					if (type2 != null && type2 == DataGridViewAddColumnDialog.iDesignerType)
					{
						designerAttribute = designerAttribute2;
						break;
					}
				}
			}
			if (designerAttribute != null)
			{
				Type type3;
				if (tr != null)
				{
					type3 = tr.GetType(designerAttribute.DesignerTypeName);
				}
				else
				{
					type3 = Type.GetType(designerAttribute.DesignerTypeName);
				}
				if (type3 != null && typeof(ComponentDesigner).IsAssignableFrom(type3))
				{
					componentDesigner = (ComponentDesigner)Activator.CreateInstance(type3);
				}
			}
			return componentDesigner;
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x000A46AC File Offset: 0x000A28AC
		private void dataBoundColumnRadioButton_CheckedChanged(object sender, EventArgs e)
		{
			this.columnInDataSourceLabel.Enabled = this.dataBoundColumnRadioButton.Checked;
			this.dataColumns.Enabled = this.dataBoundColumnRadioButton.Checked;
			this.dataColumns_SelectedIndexChanged(null, EventArgs.Empty);
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x000A46E8 File Offset: 0x000A28E8
		private void dataColumns_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.dataColumns.SelectedItem == null)
			{
				return;
			}
			this.headerTextBox.Text = (this.nameTextBox.Text = ((DataGridViewAddColumnDialog.ListBoxItem)this.dataColumns.SelectedItem).PropertyName);
			this.SetDefaultDataGridViewColumnType(((DataGridViewAddColumnDialog.ListBoxItem)this.dataColumns.SelectedItem).PropertyType);
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x000A474C File Offset: 0x000A294C
		private void unboundColumnRadioButton_CheckedChanged(object sender, EventArgs e)
		{
			if (this.unboundColumnRadioButton.Checked)
			{
				this.nameTextBox.Text = (this.headerTextBox.Text = this.AssignName());
				this.nameTextBox.Focus();
			}
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x000A4794 File Offset: 0x000A2994
		private void DataGridViewAddColumnDialog_Closed(object sender, EventArgs e)
		{
			if (this.persistChangesToDesigner)
			{
				try
				{
					IComponentChangeService componentChangeService = (IComponentChangeService)this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iComponentChangeServiceType);
					if (componentChangeService == null)
					{
						return;
					}
					DataGridViewColumn[] array = new DataGridViewColumn[this.liveDataGridView.Columns.Count - this.initialDataGridViewColumnsCount];
					for (int i = this.initialDataGridViewColumnsCount; i < this.liveDataGridView.Columns.Count; i++)
					{
						array[i - this.initialDataGridViewColumnsCount] = this.liveDataGridView.Columns[i];
					}
					int j = this.initialDataGridViewColumnsCount;
					while (j < this.liveDataGridView.Columns.Count)
					{
						this.liveDataGridView.Columns.RemoveAt(this.initialDataGridViewColumnsCount);
					}
					PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this.liveDataGridView)["Columns"];
					componentChangeService.OnComponentChanging(this.liveDataGridView, propertyDescriptor);
					for (int k = 0; k < array.Length; k++)
					{
						array[k].DisplayIndex = -1;
					}
					this.liveDataGridView.Columns.AddRange(array);
					componentChangeService.OnComponentChanged(this.liveDataGridView, propertyDescriptor, null, null);
				}
				catch (InvalidOperationException)
				{
				}
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x000A48E4 File Offset: 0x000A2AE4
		private void DataGridViewAddColumnDialog_HelpButtonClicked(object sender, CancelEventArgs e)
		{
			this.DataGridViewAddColumnDialog_HelpRequestHandled();
			e.Cancel = true;
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000A48F3 File Offset: 0x000A2AF3
		private void DataGridViewAddColumnDialog_HelpRequested(object sender, HelpEventArgs e)
		{
			this.DataGridViewAddColumnDialog_HelpRequestHandled();
			e.Handled = true;
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x000A4904 File Offset: 0x000A2B04
		private void DataGridViewAddColumnDialog_HelpRequestHandled()
		{
			IHelpService helpService = this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iHelpServiceType) as IHelpService;
			if (helpService != null)
			{
				helpService.ShowHelpFromKeyword("vs.DataGridViewAddColumnDialog");
			}
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x000A493C File Offset: 0x000A2B3C
		private void DataGridViewAddColumnDialog_Load(object sender, EventArgs e)
		{
			if (this.dataBoundColumnRadioButton.Checked)
			{
				this.headerTextBox.Text = (this.nameTextBox.Text = this.AssignName());
			}
			else
			{
				string text = this.AssignName();
				this.headerTextBox.Text = (this.nameTextBox.Text = text);
			}
			this.PopulateColumnTypesCombo();
			this.PopulateDataColumns();
			this.EnableDataBoundSection();
			this.cancelButton.Text = SR.GetString("DataGridView_Cancel");
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x000A49BF File Offset: 0x000A2BBF
		private void DataGridViewAddColumnDialog_VisibleChanged(object sender, EventArgs e)
		{
			if (base.Visible && base.IsHandleCreated)
			{
				if (this.dataBoundColumnRadioButton.Checked)
				{
					this.dataColumns.Select();
					return;
				}
				this.nameTextBox.Select();
			}
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x000A49F8 File Offset: 0x000A2BF8
		private void nameTextBox_Validating(object sender, CancelEventArgs e)
		{
			IContainer container = null;
			IDesignerHost designerHost = this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iDesignerHostType) as IDesignerHost;
			if (designerHost != null)
			{
				container = designerHost.Container;
			}
			INameCreationService nameCreationService = this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iNameCreationServiceType) as INameCreationService;
			string empty = string.Empty;
			if (!DataGridViewAddColumnDialog.ValidName(this.nameTextBox.Text, this.dataGridViewColumns, container, nameCreationService, this.liveDataGridView.Columns, !this.persistChangesToDesigner, out empty))
			{
				IUIService iuiservice = (IUIService)this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iUIServiceType);
				DataGridViewDesigner.ShowErrorDialog(iuiservice, empty, this.liveDataGridView);
				e.Cancel = true;
			}
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x000A4AB4 File Offset: 0x000A2CB4
		private void PopulateColumnTypesCombo()
		{
			this.columnTypesCombo.Items.Clear();
			IDesignerHost designerHost = (IDesignerHost)this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iDesignerHostType);
			if (designerHost == null)
			{
				return;
			}
			ITypeDiscoveryService typeDiscoveryService = (ITypeDiscoveryService)designerHost.GetService(DataGridViewAddColumnDialog.iTypeDiscoveryServiceType);
			if (typeDiscoveryService == null)
			{
				return;
			}
			ICollection collection = DesignerUtils.FilterGenericTypes(typeDiscoveryService.GetTypes(DataGridViewAddColumnDialog.dataGridViewColumnType, false));
			foreach (object obj in collection)
			{
				Type type = (Type)obj;
				if (!(type == DataGridViewAddColumnDialog.dataGridViewColumnType) && !type.IsAbstract && (type.IsPublic || type.IsNestedPublic))
				{
					DataGridViewColumnDesignTimeVisibleAttribute dataGridViewColumnDesignTimeVisibleAttribute = TypeDescriptor.GetAttributes(type)[DataGridViewAddColumnDialog.dataGridViewColumnDesignTimeVisibleAttributeType] as DataGridViewColumnDesignTimeVisibleAttribute;
					if (dataGridViewColumnDesignTimeVisibleAttribute == null || dataGridViewColumnDesignTimeVisibleAttribute.Visible)
					{
						this.columnTypesCombo.Items.Add(new DataGridViewAddColumnDialog.ComboBoxItem(type));
					}
				}
			}
			this.columnTypesCombo.SelectedIndex = this.TypeToSelectedIndex(typeof(DataGridViewTextBoxColumn));
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x000A4BDC File Offset: 0x000A2DDC
		private void PopulateDataColumns()
		{
			int selectedIndex = this.dataColumns.SelectedIndex;
			this.dataColumns.SelectedIndex = -1;
			this.dataColumns.Items.Clear();
			if (this.liveDataGridView.DataSource != null)
			{
				CurrencyManager currencyManager = null;
				try
				{
					currencyManager = this.BindingContext[this.liveDataGridView.DataSource, this.liveDataGridView.DataMember] as CurrencyManager;
				}
				catch (ArgumentException)
				{
					currencyManager = null;
				}
				PropertyDescriptorCollection propertyDescriptorCollection = ((currencyManager != null) ? currencyManager.GetItemProperties() : null);
				if (propertyDescriptorCollection != null)
				{
					int i = 0;
					while (i < propertyDescriptorCollection.Count)
					{
						if (!typeof(IList).IsAssignableFrom(propertyDescriptorCollection[i].PropertyType))
						{
							goto IL_00C2;
						}
						TypeConverter converter = TypeDescriptor.GetConverter(typeof(Image));
						if (converter.CanConvertFrom(propertyDescriptorCollection[i].PropertyType))
						{
							goto IL_00C2;
						}
						IL_00F0:
						i++;
						continue;
						IL_00C2:
						this.dataColumns.Items.Add(new DataGridViewAddColumnDialog.ListBoxItem(propertyDescriptorCollection[i].PropertyType, propertyDescriptorCollection[i].Name));
						goto IL_00F0;
					}
				}
			}
			if (selectedIndex != -1 && selectedIndex < this.dataColumns.Items.Count)
			{
				this.dataColumns.SelectedIndex = selectedIndex;
				return;
			}
			this.dataColumns.SelectedIndex = ((this.dataColumns.Items.Count > 0) ? 0 : (-1));
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x000A4D3C File Offset: 0x000A2F3C
		private void addButton_Click(object sender, EventArgs e)
		{
			this.cancelButton.Text = SR.GetString("DataGridView_Close");
			this.AddColumn();
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x000465E8 File Offset: 0x000447E8
		private void cancelButton_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x000A4D5C File Offset: 0x000A2F5C
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if ((keyData & Keys.Modifiers) == Keys.None)
			{
				Keys keys = keyData & Keys.KeyCode;
				if (keys == Keys.Return)
				{
					IContainer container = null;
					IDesignerHost designerHost = this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iDesignerHostType) as IDesignerHost;
					if (designerHost != null)
					{
						container = designerHost.Container;
					}
					INameCreationService nameCreationService = this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iNameCreationServiceType) as INameCreationService;
					string empty = string.Empty;
					if (DataGridViewAddColumnDialog.ValidName(this.nameTextBox.Text, this.dataGridViewColumns, container, nameCreationService, this.liveDataGridView.Columns, !this.persistChangesToDesigner, out empty))
					{
						this.AddColumn();
						base.Close();
					}
					else
					{
						IUIService iuiservice = (IUIService)this.liveDataGridView.Site.GetService(DataGridViewAddColumnDialog.iUIServiceType);
						DataGridViewDesigner.ShowErrorDialog(iuiservice, empty, this.liveDataGridView);
					}
					return true;
				}
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x000A4E44 File Offset: 0x000A3044
		internal void Start(int insertAtPosition, bool persistChangesToDesigner)
		{
			this.insertAtPosition = insertAtPosition;
			this.persistChangesToDesigner = persistChangesToDesigner;
			if (this.persistChangesToDesigner)
			{
				this.initialDataGridViewColumnsCount = this.liveDataGridView.Columns.Count;
				return;
			}
			this.initialDataGridViewColumnsCount = -1;
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x000A4E7C File Offset: 0x000A307C
		private void SetDefaultDataGridViewColumnType(Type type)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(Image));
			if (type == typeof(bool) || type == typeof(CheckState))
			{
				this.columnTypesCombo.SelectedIndex = this.TypeToSelectedIndex(typeof(DataGridViewCheckBoxColumn));
				return;
			}
			if (typeof(Image).IsAssignableFrom(type) || converter.CanConvertFrom(type))
			{
				this.columnTypesCombo.SelectedIndex = this.TypeToSelectedIndex(typeof(DataGridViewImageColumn));
				return;
			}
			this.columnTypesCombo.SelectedIndex = this.TypeToSelectedIndex(typeof(DataGridViewTextBoxColumn));
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x000A4F2C File Offset: 0x000A312C
		private int TypeToSelectedIndex(Type type)
		{
			for (int i = 0; i < this.columnTypesCombo.Items.Count; i++)
			{
				if (type == ((DataGridViewAddColumnDialog.ComboBoxItem)this.columnTypesCombo.Items[i]).ColumnType)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x000A4F7C File Offset: 0x000A317C
		public static bool ValidName(string name, DataGridViewColumnCollection columns, IContainer container, INameCreationService nameCreationService, DataGridViewColumnCollection liveColumns, bool allowDuplicateNameInLiveColumnCollection)
		{
			return !columns.Contains(name) && (container == null || container.Components[name] == null || (allowDuplicateNameInLiveColumnCollection && liveColumns != null && liveColumns.Contains(name))) && (nameCreationService == null || nameCreationService.IsValidName(name) || (allowDuplicateNameInLiveColumnCollection && liveColumns != null && liveColumns.Contains(name)));
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x000A4FDC File Offset: 0x000A31DC
		public static bool ValidName(string name, DataGridViewColumnCollection columns, IContainer container, INameCreationService nameCreationService, DataGridViewColumnCollection liveColumns, bool allowDuplicateNameInLiveColumnCollection, out string errorString)
		{
			if (columns.Contains(name))
			{
				errorString = SR.GetString("DataGridViewDuplicateColumnName", new object[] { name });
				return false;
			}
			if (container != null && container.Components[name] != null && (!allowDuplicateNameInLiveColumnCollection || liveColumns == null || !liveColumns.Contains(name)))
			{
				errorString = SR.GetString("DesignerHostDuplicateName", new object[] { name });
				return false;
			}
			if (nameCreationService != null && !nameCreationService.IsValidName(name) && (!allowDuplicateNameInLiveColumnCollection || liveColumns == null || !liveColumns.Contains(name)))
			{
				errorString = SR.GetString("CodeDomDesignerLoaderInvalidIdentifier", new object[] { name });
				return false;
			}
			errorString = string.Empty;
			return true;
		}

		// Token: 0x04001660 RID: 5728
		private DataGridViewColumnCollection dataGridViewColumns;

		// Token: 0x04001661 RID: 5729
		private DataGridView liveDataGridView;

		// Token: 0x04001662 RID: 5730
		private int insertAtPosition = -1;

		// Token: 0x04001663 RID: 5731
		private int initialDataGridViewColumnsCount = -1;

		// Token: 0x04001664 RID: 5732
		private bool persistChangesToDesigner;

		// Token: 0x04001665 RID: 5733
		private static Type dataGridViewColumnType = typeof(DataGridViewColumn);

		// Token: 0x04001666 RID: 5734
		private static Type iDesignerType = typeof(IDesigner);

		// Token: 0x04001667 RID: 5735
		private static Type iTypeResolutionServiceType = typeof(ITypeResolutionService);

		// Token: 0x04001668 RID: 5736
		private static Type iTypeDiscoveryServiceType = typeof(ITypeDiscoveryService);

		// Token: 0x04001669 RID: 5737
		private static Type iComponentChangeServiceType = typeof(IComponentChangeService);

		// Token: 0x0400166A RID: 5738
		private static Type iHelpServiceType = typeof(IHelpService);

		// Token: 0x0400166B RID: 5739
		private static Type iUIServiceType = typeof(IUIService);

		// Token: 0x0400166C RID: 5740
		private static Type iDesignerHostType = typeof(IDesignerHost);

		// Token: 0x0400166D RID: 5741
		private static Type iNameCreationServiceType = typeof(INameCreationService);

		// Token: 0x0400166E RID: 5742
		private static Type dataGridViewColumnDesignTimeVisibleAttributeType = typeof(DataGridViewColumnDesignTimeVisibleAttribute);

		// Token: 0x0400166F RID: 5743
		private static Type[] columnTypes = new Type[]
		{
			typeof(DataGridViewButtonColumn),
			typeof(DataGridViewCheckBoxColumn),
			typeof(DataGridViewComboBoxColumn),
			typeof(DataGridViewImageColumn),
			typeof(DataGridViewLinkColumn),
			typeof(DataGridViewTextBoxColumn)
		};

		// Token: 0x0200054D RID: 1357
		private class ListBoxItem
		{
			// Token: 0x0600312C RID: 12588 RVA: 0x0010CBB4 File Offset: 0x0010ADB4
			public ListBoxItem(Type propertyType, string propertyName)
			{
				this.propertyType = propertyType;
				this.propertyName = propertyName;
			}

			// Token: 0x17000982 RID: 2434
			// (get) Token: 0x0600312D RID: 12589 RVA: 0x0010CBCA File Offset: 0x0010ADCA
			public Type PropertyType
			{
				get
				{
					return this.propertyType;
				}
			}

			// Token: 0x17000983 RID: 2435
			// (get) Token: 0x0600312E RID: 12590 RVA: 0x0010CBD2 File Offset: 0x0010ADD2
			public string PropertyName
			{
				get
				{
					return this.propertyName;
				}
			}

			// Token: 0x0600312F RID: 12591 RVA: 0x0010CBD2 File Offset: 0x0010ADD2
			public override string ToString()
			{
				return this.propertyName;
			}

			// Token: 0x04002121 RID: 8481
			private Type propertyType;

			// Token: 0x04002122 RID: 8482
			private string propertyName;
		}

		// Token: 0x0200054E RID: 1358
		private class ComboBoxItem
		{
			// Token: 0x06003130 RID: 12592 RVA: 0x0010CBDA File Offset: 0x0010ADDA
			public ComboBoxItem(Type columnType)
			{
				this.columnType = columnType;
			}

			// Token: 0x06003131 RID: 12593 RVA: 0x0010CBE9 File Offset: 0x0010ADE9
			public override string ToString()
			{
				return this.columnType.Name;
			}

			// Token: 0x17000984 RID: 2436
			// (get) Token: 0x06003132 RID: 12594 RVA: 0x0010CBF6 File Offset: 0x0010ADF6
			public Type ColumnType
			{
				get
				{
					return this.columnType;
				}
			}

			// Token: 0x04002123 RID: 8483
			private Type columnType;
		}
	}
}
