namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004DE RID: 1246
	internal partial class SqlDataSourceSaveConfiguredConnectionPanel : global::System.Web.UI.Design.Util.WizardPanel
	{
		// Token: 0x06002CAF RID: 11439 RVA: 0x000FC278 File Offset: 0x000FB278
		private void InitializeComponent()
		{
			this._saveLabel = new global::System.Windows.Forms.Label();
			this._saveCheckBox = new global::System.Windows.Forms.CheckBox();
			this._nameTextBox = new global::System.Windows.Forms.TextBox();
			this._helpLabel = new global::System.Windows.Forms.Label();
			this._nameHelpLabel = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(0, 0);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(544, 56);
			this._helpLabel.TabIndex = 10;
			this._saveLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._saveLabel.Location = new global::System.Drawing.Point(0, 75);
			this._saveLabel.Name = "_saveLabel";
			this._saveLabel.Size = new global::System.Drawing.Size(544, 16);
			this._saveLabel.TabIndex = 20;
			this._saveCheckBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._saveCheckBox.Location = new global::System.Drawing.Point(0, 93);
			this._saveCheckBox.Name = "_saveCheckBox";
			this._saveCheckBox.Size = new global::System.Drawing.Size(544, 18);
			this._saveCheckBox.TabIndex = 30;
			this._saveCheckBox.CheckedChanged += new global::System.EventHandler(this.OnSaveCheckBoxCheckedChanged);
			this._nameHelpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._nameHelpLabel.Location = new global::System.Drawing.Point(0, 0);
			this._nameHelpLabel.Name = "_nameHelpLabel";
			this._nameHelpLabel.Size = new global::System.Drawing.Size(0, 0);
			this._nameHelpLabel.TabIndex = 40;
			this._nameTextBox.Location = new global::System.Drawing.Point(19, 113);
			this._nameTextBox.Name = "_nameTextBox";
			this._nameTextBox.Size = new global::System.Drawing.Size(300, 20);
			this._nameTextBox.TabIndex = 50;
			this._nameTextBox.TextChanged += new global::System.EventHandler(this.OnNameTextBoxTextChanged);
			base.Controls.Add(this._nameHelpLabel);
			base.Controls.Add(this._saveCheckBox);
			base.Controls.Add(this._saveLabel);
			base.Controls.Add(this._nameTextBox);
			base.Controls.Add(this._helpLabel);
			base.Name = "SqlDataSourceSaveConfiguredConnectionPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001E82 RID: 7810
		private global::System.Windows.Forms.Label _helpLabel;

		// Token: 0x04001E83 RID: 7811
		private global::System.Windows.Forms.Label _saveLabel;

		// Token: 0x04001E84 RID: 7812
		private global::System.Windows.Forms.CheckBox _saveCheckBox;

		// Token: 0x04001E85 RID: 7813
		private global::System.Windows.Forms.TextBox _nameTextBox;

		// Token: 0x04001E86 RID: 7814
		private global::System.Windows.Forms.Label _nameHelpLabel;
	}
}
