namespace System.Web.UI.Design.WebControls
{
	// Token: 0x0200010E RID: 270
	internal partial class SqlDataSourceCustomCommandEditor : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060009AF RID: 2479 RVA: 0x0003BC64 File Offset: 0x00039E64
		private void InitializeComponent()
		{
			this._commandTextBox = new global::System.Windows.Forms.TextBox();
			this._queryBuilderButton = new global::System.Windows.Forms.Button();
			this._sqlRadioButton = new global::System.Windows.Forms.RadioButton();
			this._storedProcedureRadioButton = new global::System.Windows.Forms.RadioButton();
			this._storedProcedureComboBox = new global::System.Web.UI.Design.Util.AutoSizeComboBox();
			this._storedProcedurePanel = new global::System.Windows.Forms.Panel();
			this._sqlPanel = new global::System.Windows.Forms.Panel();
			this._storedProcedurePanel.SuspendLayout();
			this._sqlPanel.SuspendLayout();
			base.SuspendLayout();
			this._sqlRadioButton.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._sqlRadioButton.Location = new global::System.Drawing.Point(12, 12);
			this._sqlRadioButton.Name = "_sqlRadioButton";
			this._sqlRadioButton.Size = new global::System.Drawing.Size(489, 20);
			this._sqlRadioButton.TabIndex = 10;
			this._sqlRadioButton.CheckedChanged += new global::System.EventHandler(this.OnSqlRadioButtonCheckedChanged);
			this._sqlPanel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._sqlPanel.Controls.Add(this._queryBuilderButton);
			this._sqlPanel.Controls.Add(this._commandTextBox);
			this._sqlPanel.Location = new global::System.Drawing.Point(28, 32);
			this._sqlPanel.Name = "_sqlPanel";
			this._sqlPanel.Size = new global::System.Drawing.Size(480, 121);
			this._sqlPanel.TabIndex = 20;
			this._storedProcedureRadioButton.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._storedProcedureRadioButton.Location = new global::System.Drawing.Point(12, 160);
			this._storedProcedureRadioButton.Name = "_storedProcedureRadioButton";
			this._storedProcedureRadioButton.Size = new global::System.Drawing.Size(489, 20);
			this._storedProcedureRadioButton.TabIndex = 30;
			this._storedProcedurePanel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._storedProcedurePanel.Controls.Add(this._storedProcedureComboBox);
			this._storedProcedurePanel.Location = new global::System.Drawing.Point(28, 180);
			this._storedProcedurePanel.Name = "_storedProcedurePanel";
			this._storedProcedurePanel.Size = new global::System.Drawing.Size(265, 21);
			this._storedProcedurePanel.TabIndex = 40;
			this._commandTextBox.AcceptsReturn = true;
			this._commandTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._commandTextBox.Location = new global::System.Drawing.Point(0, 0);
			this._commandTextBox.Multiline = true;
			this._commandTextBox.Name = "_commandTextBox";
			this._commandTextBox.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this._commandTextBox.Size = new global::System.Drawing.Size(480, 93);
			this._commandTextBox.TabIndex = 20;
			this._commandTextBox.TextChanged += new global::System.EventHandler(this.OnCommandTextBoxTextChanged);
			this._queryBuilderButton.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this._queryBuilderButton.Location = new global::System.Drawing.Point(330, 98);
			this._queryBuilderButton.Name = "_queryBuilderButton";
			this._queryBuilderButton.Size = new global::System.Drawing.Size(150, 23);
			this._queryBuilderButton.TabIndex = 30;
			this._queryBuilderButton.Click += new global::System.EventHandler(this.OnQueryBuilderButtonClick);
			this._storedProcedureComboBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._storedProcedureComboBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._storedProcedureComboBox.Location = new global::System.Drawing.Point(0, 0);
			this._storedProcedureComboBox.Name = "_storedProcedureComboBox";
			this._storedProcedureComboBox.Size = new global::System.Drawing.Size(265, 21);
			this._storedProcedureComboBox.TabIndex = 10;
			this._storedProcedureComboBox.SelectedIndexChanged += new global::System.EventHandler(this.OnStoredProcedureComboBoxSelectedIndexChanged);
			base.Controls.Add(this._sqlRadioButton);
			base.Controls.Add(this._sqlPanel);
			base.Controls.Add(this._storedProcedureRadioButton);
			base.Controls.Add(this._storedProcedurePanel);
			base.Name = "SqlDataSourceCustomCommandEditor";
			base.Size = new global::System.Drawing.Size(522, 230);
			this._storedProcedurePanel.ResumeLayout(false);
			this._sqlPanel.ResumeLayout(false);
			this._sqlPanel.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040005CB RID: 1483
		private global::System.Windows.Forms.TextBox _commandTextBox;

		// Token: 0x040005CC RID: 1484
		private global::System.Windows.Forms.Button _queryBuilderButton;

		// Token: 0x040005CD RID: 1485
		private global::System.Windows.Forms.RadioButton _sqlRadioButton;

		// Token: 0x040005CE RID: 1486
		private global::System.Windows.Forms.RadioButton _storedProcedureRadioButton;

		// Token: 0x040005CF RID: 1487
		private global::System.Web.UI.Design.Util.AutoSizeComboBox _storedProcedureComboBox;

		// Token: 0x040005D0 RID: 1488
		private global::System.Windows.Forms.Panel _sqlPanel;

		// Token: 0x040005D1 RID: 1489
		private global::System.Windows.Forms.Panel _storedProcedurePanel;
	}
}
