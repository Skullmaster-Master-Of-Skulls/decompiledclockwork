namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004D4 RID: 1236
	internal partial class SqlDataSourceParameterValueEditorForm : global::System.Web.UI.Design.Util.DesignerForm
	{
		// Token: 0x06002C75 RID: 11381 RVA: 0x000FA3C8 File Offset: 0x000F93C8
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn = new global::System.Windows.Forms.DataGridViewComboBoxColumn();
			global::System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn2 = new global::System.Windows.Forms.DataGridViewComboBoxColumn();
			global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this._parametersDataGridView = new global::System.Windows.Forms.DataGridView();
			this._helpLabel = new global::System.Windows.Forms.Label();
			this._cancelButton = new global::System.Windows.Forms.Button();
			this._okButton = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(12, 12);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(460, 32);
			this._helpLabel.TabIndex = 10;
			this._parametersDataGridView.AllowUserToAddRows = false;
			this._parametersDataGridView.AllowUserToDeleteRows = false;
			this._parametersDataGridView.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._parametersDataGridView.AutoGenerateColumns = false;
			this._parametersDataGridView.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridViewTextBoxColumn.DataPropertyName = "Name";
			dataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle;
			dataGridViewTextBoxColumn.Name = "_parameterNameColumn";
			dataGridViewTextBoxColumn.ReadOnly = true;
			dataGridViewTextBoxColumn.ValueType = typeof(string);
			dataGridViewComboBoxColumn.DataPropertyName = "Type";
			dataGridViewComboBoxColumn.DefaultCellStyle = dataGridViewCellStyle;
			dataGridViewComboBoxColumn.Name = "_parameterTypeColumn";
			dataGridViewComboBoxColumn.ValueType = typeof(string);
			dataGridViewComboBoxColumn2.DataPropertyName = "DbType";
			dataGridViewComboBoxColumn2.DefaultCellStyle = dataGridViewCellStyle;
			dataGridViewComboBoxColumn2.Name = "_parameterDbTypeColumn";
			dataGridViewComboBoxColumn2.ValueType = typeof(string);
			dataGridViewTextBoxColumn2.DataPropertyName = "DefaultValue";
			dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle;
			dataGridViewTextBoxColumn2.Name = "_parameterValueColumn";
			dataGridViewTextBoxColumn2.ValueType = typeof(string);
			this._parametersDataGridView.EditMode = global::System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
			this._parametersDataGridView.Columns.Add(dataGridViewTextBoxColumn);
			this._parametersDataGridView.Columns.Add(dataGridViewComboBoxColumn);
			this._parametersDataGridView.Columns.Add(dataGridViewComboBoxColumn2);
			this._parametersDataGridView.Columns.Add(dataGridViewTextBoxColumn2);
			this._parametersDataGridView.Location = new global::System.Drawing.Point(12, 51);
			this._parametersDataGridView.MultiSelect = false;
			this._parametersDataGridView.Name = "_parametersDataGridView";
			this._parametersDataGridView.RowHeadersVisible = false;
			this._parametersDataGridView.Size = new global::System.Drawing.Size(460, 215);
			this._parametersDataGridView.TabIndex = 20;
			this._okButton.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this._okButton.Location = new global::System.Drawing.Point(316, 280);
			this._okButton.Name = "_okButton";
			this._okButton.TabIndex = 30;
			this._okButton.Click += new global::System.EventHandler(this.OnOkButtonClick);
			this._cancelButton.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this._cancelButton.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this._cancelButton.Location = new global::System.Drawing.Point(397, 280);
			this._cancelButton.Name = "_cancelButton";
			this._cancelButton.TabIndex = 40;
			this._cancelButton.Click += new global::System.EventHandler(this.OnCancelButtonClick);
			base.AcceptButton = this._okButton;
			base.CancelButton = this._cancelButton;
			base.ClientSize = new global::System.Drawing.Size(484, 315);
			base.Controls.Add(this._okButton);
			base.Controls.Add(this._cancelButton);
			base.Controls.Add(this._helpLabel);
			base.Controls.Add(this._parametersDataGridView);
			this.MinimumSize = new global::System.Drawing.Size(484, 315);
			base.Name = "SqlDataSourceParameterValueEditorForm";
			base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Show;
			base.InitializeForm();
			base.ResumeLayout(false);
		}

		// Token: 0x04001E58 RID: 7768
		private global::System.Windows.Forms.DataGridView _parametersDataGridView;

		// Token: 0x04001E59 RID: 7769
		private global::System.Windows.Forms.Label _helpLabel;

		// Token: 0x04001E5A RID: 7770
		private global::System.Windows.Forms.Button _cancelButton;

		// Token: 0x04001E5B RID: 7771
		private global::System.Windows.Forms.Button _okButton;
	}
}
