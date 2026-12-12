namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004C0 RID: 1216
	internal partial class SqlDataSourceConfigureSelectPanel : global::System.Web.UI.Design.Util.WizardPanel
	{
		// Token: 0x06002BFC RID: 11260 RVA: 0x000F3B2C File Offset: 0x000F2B2C
		private void InitializeComponent()
		{
			this._retrieveDataLabel = new global::System.Windows.Forms.Label();
			this._tableRadioButton = new global::System.Windows.Forms.RadioButton();
			this._customSqlRadioButton = new global::System.Windows.Forms.RadioButton();
			this._advancedOptionsButton = new global::System.Windows.Forms.Button();
			this._previewTextBox = new global::System.Windows.Forms.TextBox();
			this._previewLabel = new global::System.Windows.Forms.Label();
			this._tableNameLabel = new global::System.Windows.Forms.Label();
			this._addSortButton = new global::System.Windows.Forms.Button();
			this._addFilterButton = new global::System.Windows.Forms.Button();
			this._selectDistinctCheckBox = new global::System.Windows.Forms.CheckBox();
			this._fieldsCheckedListBox = new global::System.Windows.Forms.CheckedListBox();
			this._fieldsLabel = new global::System.Windows.Forms.Label();
			this._tablesComboBox = new global::System.Web.UI.Design.Util.AutoSizeComboBox();
			this._columnsTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this._optionsTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this._fieldChooserPanel = new global::System.Windows.Forms.Panel();
			this._columnsTableLayoutPanel.SuspendLayout();
			this._optionsTableLayoutPanel.SuspendLayout();
			this._fieldChooserPanel.SuspendLayout();
			base.SuspendLayout();
			this._retrieveDataLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._retrieveDataLabel.Location = new global::System.Drawing.Point(0, 0);
			this._retrieveDataLabel.Name = "_retrieveDataLabel";
			this._retrieveDataLabel.Size = new global::System.Drawing.Size(544, 16);
			this._retrieveDataLabel.TabIndex = 10;
			this._customSqlRadioButton.Location = new global::System.Drawing.Point(7, 19);
			this._customSqlRadioButton.Name = "_customSqlRadioButton";
			this._customSqlRadioButton.Size = new global::System.Drawing.Size(537, 18);
			this._customSqlRadioButton.TabIndex = 20;
			this._customSqlRadioButton.CheckedChanged += new global::System.EventHandler(this.OnCustomSqlRadioButtonCheckedChanged);
			this._tableRadioButton.Location = new global::System.Drawing.Point(7, 38);
			this._tableRadioButton.Name = "_tableRadioButton";
			this._tableRadioButton.Size = new global::System.Drawing.Size(537, 18);
			this._tableRadioButton.TabIndex = 30;
			this._tableRadioButton.CheckedChanged += new global::System.EventHandler(this.OnTableRadioButtonCheckedChanged);
			this._fieldChooserPanel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._fieldChooserPanel.Controls.Add(this._tableNameLabel);
			this._fieldChooserPanel.Controls.Add(this._tablesComboBox);
			this._fieldChooserPanel.Controls.Add(this._fieldsLabel);
			this._fieldChooserPanel.Controls.Add(this._columnsTableLayoutPanel);
			this._fieldChooserPanel.Controls.Add(this._previewLabel);
			this._fieldChooserPanel.Controls.Add(this._previewTextBox);
			this._fieldChooserPanel.Location = new global::System.Drawing.Point(25, 58);
			this._fieldChooserPanel.Name = "_fieldChooserPanel";
			this._fieldChooserPanel.Size = new global::System.Drawing.Size(519, 216);
			this._fieldChooserPanel.TabIndex = 40;
			this._tableNameLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._tableNameLabel.Location = new global::System.Drawing.Point(0, 0);
			this._tableNameLabel.Name = "_tableNameLabel";
			this._tableNameLabel.Size = new global::System.Drawing.Size(519, 16);
			this._tableNameLabel.TabIndex = 10;
			this._tablesComboBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._tablesComboBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._tablesComboBox.Location = new global::System.Drawing.Point(0, 16);
			this._tablesComboBox.Name = "_tablesComboBox";
			this._tablesComboBox.Size = new global::System.Drawing.Size(263, 21);
			this._tablesComboBox.TabIndex = 20;
			this._tablesComboBox.SelectedIndexChanged += new global::System.EventHandler(this.OnTablesComboBoxSelectedIndexChanged);
			this._fieldsLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._fieldsLabel.Location = new global::System.Drawing.Point(0, 42);
			this._fieldsLabel.Name = "_fieldsLabel";
			this._fieldsLabel.Size = new global::System.Drawing.Size(519, 16);
			this._fieldsLabel.TabIndex = 30;
			this._columnsTableLayoutPanel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._columnsTableLayoutPanel.ColumnCount = 2;
			this._columnsTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this._columnsTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this._columnsTableLayoutPanel.Controls.Add(this._optionsTableLayoutPanel, 0, 1);
			this._columnsTableLayoutPanel.Controls.Add(this._fieldsCheckedListBox, 0, 0);
			this._columnsTableLayoutPanel.Controls.Add(this._selectDistinctCheckBox, 1, 0);
			this._columnsTableLayoutPanel.Location = new global::System.Drawing.Point(0, 58);
			this._columnsTableLayoutPanel.Name = "_columnsTableLayoutPanel";
			this._columnsTableLayoutPanel.RowCount = 2;
			this._columnsTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this._columnsTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this._columnsTableLayoutPanel.Size = new global::System.Drawing.Size(519, 100);
			this._columnsTableLayoutPanel.TabIndex = 40;
			this._previewLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._previewLabel.Location = new global::System.Drawing.Point(0, 164);
			this._previewLabel.Name = "_previewLabel";
			this._previewLabel.Size = new global::System.Drawing.Size(519, 16);
			this._previewLabel.TabIndex = 50;
			this._previewTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._previewTextBox.BackColor = global::System.Drawing.SystemColors.Control;
			this._previewTextBox.Location = new global::System.Drawing.Point(0, 180);
			this._previewTextBox.Multiline = true;
			this._previewTextBox.Name = "_previewTextBox";
			this._previewTextBox.ReadOnly = true;
			this._previewTextBox.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this._previewTextBox.Size = new global::System.Drawing.Size(519, 36);
			this._previewTextBox.TabIndex = 60;
			this._previewTextBox.Text = "";
			this._fieldsCheckedListBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._fieldsCheckedListBox.CheckOnClick = true;
			this._fieldsCheckedListBox.IntegralHeight = false;
			this._fieldsCheckedListBox.Location = new global::System.Drawing.Point(0, 0);
			this._fieldsCheckedListBox.MultiColumn = true;
			this._fieldsCheckedListBox.Name = "_fieldsCheckedListBox";
			this._fieldsCheckedListBox.Margin = new global::System.Windows.Forms.Padding(0, 0, 3, 0);
			this._columnsTableLayoutPanel.SetRowSpan(this._fieldsCheckedListBox, 2);
			this._fieldsCheckedListBox.Size = new global::System.Drawing.Size(388, 100);
			this._fieldsCheckedListBox.TabIndex = 10;
			this._fieldsCheckedListBox.ItemCheck += new global::System.Windows.Forms.ItemCheckEventHandler(this.OnFieldsCheckedListBoxItemCheck);
			this._selectDistinctCheckBox.AutoSize = true;
			this._selectDistinctCheckBox.Location = new global::System.Drawing.Point(394, 2);
			this._selectDistinctCheckBox.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this._selectDistinctCheckBox.Name = "_selectDistinctCheckBox";
			this._selectDistinctCheckBox.Size = new global::System.Drawing.Size(15, 14);
			this._selectDistinctCheckBox.TabIndex = 20;
			this._selectDistinctCheckBox.CheckedChanged += new global::System.EventHandler(this.OnSelectDistinctCheckBoxCheckedChanged);
			this._optionsTableLayoutPanel.AutoSize = true;
			this._optionsTableLayoutPanel.ColumnCount = 1;
			this._optionsTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this._optionsTableLayoutPanel.Controls.Add(this._addFilterButton, 0, 0);
			this._optionsTableLayoutPanel.Controls.Add(this._addSortButton, 0, 1);
			this._optionsTableLayoutPanel.Controls.Add(this._advancedOptionsButton, 0, 2);
			this._optionsTableLayoutPanel.Location = new global::System.Drawing.Point(394, 19);
			this._optionsTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this._optionsTableLayoutPanel.Name = "_optionsTableLayoutPanel";
			this._optionsTableLayoutPanel.RowCount = 3;
			this._optionsTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this._optionsTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this._optionsTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this._optionsTableLayoutPanel.Size = new global::System.Drawing.Size(115, 81);
			this._optionsTableLayoutPanel.TabIndex = 30;
			this._addFilterButton.Anchor = global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._addFilterButton.AutoSize = true;
			this._addFilterButton.Location = new global::System.Drawing.Point(0, 2);
			this._addFilterButton.Margin = new global::System.Windows.Forms.Padding(0, 2, 0, 2);
			this._addFilterButton.MinimumSize = new global::System.Drawing.Size(115, 23);
			this._addFilterButton.Name = "_addFilterButton";
			this._addFilterButton.Size = new global::System.Drawing.Size(115, 23);
			this._addFilterButton.TabIndex = 10;
			this._addFilterButton.Click += new global::System.EventHandler(this.OnAddFilterButtonClick);
			this._addSortButton.Anchor = global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._addSortButton.AutoSize = true;
			this._addSortButton.Location = new global::System.Drawing.Point(0, 29);
			this._addSortButton.Margin = new global::System.Windows.Forms.Padding(0, 2, 0, 2);
			this._addSortButton.MinimumSize = new global::System.Drawing.Size(115, 23);
			this._addSortButton.Name = "_addSortButton";
			this._addSortButton.Size = new global::System.Drawing.Size(115, 23);
			this._addSortButton.TabIndex = 20;
			this._addSortButton.Click += new global::System.EventHandler(this.OnAddSortButtonClick);
			this._advancedOptionsButton.Anchor = global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._advancedOptionsButton.AutoSize = true;
			this._advancedOptionsButton.Location = new global::System.Drawing.Point(0, 56);
			this._advancedOptionsButton.Margin = new global::System.Windows.Forms.Padding(0, 2, 0, 2);
			this._advancedOptionsButton.MinimumSize = new global::System.Drawing.Size(115, 23);
			this._advancedOptionsButton.Name = "_advancedOptionsButton";
			this._advancedOptionsButton.Size = new global::System.Drawing.Size(115, 23);
			this._advancedOptionsButton.TabIndex = 30;
			this._advancedOptionsButton.Click += new global::System.EventHandler(this.OnAdvancedOptionsButtonClick);
			base.Controls.Add(this._fieldChooserPanel);
			base.Controls.Add(this._customSqlRadioButton);
			base.Controls.Add(this._tableRadioButton);
			base.Controls.Add(this._retrieveDataLabel);
			base.Name = "SqlDataSourceConfigureSelectPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			this._columnsTableLayoutPanel.ResumeLayout(false);
			this._columnsTableLayoutPanel.PerformLayout();
			this._optionsTableLayoutPanel.ResumeLayout(false);
			this._optionsTableLayoutPanel.PerformLayout();
			this._fieldChooserPanel.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04001DE6 RID: 7654
		private global::System.Windows.Forms.Label _retrieveDataLabel;

		// Token: 0x04001DE7 RID: 7655
		private global::System.Windows.Forms.RadioButton _tableRadioButton;

		// Token: 0x04001DE8 RID: 7656
		private global::System.Windows.Forms.RadioButton _customSqlRadioButton;

		// Token: 0x04001DE9 RID: 7657
		private global::System.Windows.Forms.Button _advancedOptionsButton;

		// Token: 0x04001DEA RID: 7658
		private global::System.Windows.Forms.TextBox _previewTextBox;

		// Token: 0x04001DEB RID: 7659
		private global::System.Windows.Forms.Label _previewLabel;

		// Token: 0x04001DEC RID: 7660
		private global::System.Windows.Forms.Label _tableNameLabel;

		// Token: 0x04001DED RID: 7661
		private global::System.Windows.Forms.Button _addSortButton;

		// Token: 0x04001DEE RID: 7662
		private global::System.Windows.Forms.Button _addFilterButton;

		// Token: 0x04001DEF RID: 7663
		private global::System.Windows.Forms.CheckBox _selectDistinctCheckBox;

		// Token: 0x04001DF0 RID: 7664
		private global::System.Windows.Forms.CheckedListBox _fieldsCheckedListBox;

		// Token: 0x04001DF1 RID: 7665
		private global::System.Windows.Forms.Label _fieldsLabel;

		// Token: 0x04001DF2 RID: 7666
		private global::System.Web.UI.Design.Util.AutoSizeComboBox _tablesComboBox;

		// Token: 0x04001DF3 RID: 7667
		private global::System.Windows.Forms.TableLayoutPanel _columnsTableLayoutPanel;

		// Token: 0x04001DF4 RID: 7668
		private global::System.Windows.Forms.TableLayoutPanel _optionsTableLayoutPanel;

		// Token: 0x04001DF5 RID: 7669
		private global::System.Windows.Forms.Panel _fieldChooserPanel;
	}
}
