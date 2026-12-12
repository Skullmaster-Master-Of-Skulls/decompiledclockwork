namespace System.Web.UI.Design.WebControls
{
	// Token: 0x02000483 RID: 1155
	internal sealed partial class ObjectDataSourceChooseTypePanel : global::System.Web.UI.Design.Util.WizardPanel
	{
		// Token: 0x060029E8 RID: 10728 RVA: 0x000E638C File Offset: 0x000E538C
		private void InitializeComponent()
		{
			this._helpLabel = new global::System.Windows.Forms.Label();
			this._nameLabel = new global::System.Windows.Forms.Label();
			this._exampleLabel = new global::System.Windows.Forms.Label();
			this._typeNameTextBox = new global::System.Windows.Forms.TextBox();
			this._typeNameComboBox = new global::System.Web.UI.Design.Util.AutoSizeComboBox();
			this._filterCheckBox = new global::System.Windows.Forms.CheckBox();
			base.SuspendLayout();
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(0, 0);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(544, 60);
			this._helpLabel.TabIndex = 10;
			this._nameLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._nameLabel.Location = new global::System.Drawing.Point(0, 68);
			this._nameLabel.Name = "_nameLabel";
			this._nameLabel.Size = new global::System.Drawing.Size(544, 16);
			this._nameLabel.TabIndex = 20;
			this._typeNameTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._typeNameTextBox.Location = new global::System.Drawing.Point(0, 86);
			this._typeNameTextBox.Name = "_typeNameTextBox";
			this._typeNameTextBox.Size = new global::System.Drawing.Size(300, 20);
			this._typeNameTextBox.TabIndex = 30;
			this._typeNameTextBox.TextChanged += new global::System.EventHandler(this.OnTypeNameTextBoxTextChanged);
			this._typeNameComboBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._typeNameComboBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._typeNameComboBox.Location = new global::System.Drawing.Point(0, 86);
			this._typeNameComboBox.Name = "_typeNameComboBox";
			this._typeNameComboBox.Size = new global::System.Drawing.Size(300, 21);
			this._typeNameComboBox.Sorted = true;
			this._typeNameComboBox.TabIndex = 30;
			this._typeNameComboBox.SelectedIndexChanged += new global::System.EventHandler(this.OnTypeNameComboBoxSelectedIndexChanged);
			this._filterCheckBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
			this._filterCheckBox.Location = new global::System.Drawing.Point(306, 86);
			this._filterCheckBox.Name = "_filterCheckBox";
			this._filterCheckBox.Size = new global::System.Drawing.Size(200, 18);
			this._filterCheckBox.TabIndex = 50;
			this._filterCheckBox.CheckedChanged += new global::System.EventHandler(this.OnFilterCheckBoxCheckedChanged);
			this._exampleLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._exampleLabel.ForeColor = global::System.Drawing.SystemColors.GrayText;
			this._exampleLabel.Location = new global::System.Drawing.Point(0, 122);
			this._exampleLabel.Name = "_exampleLabel";
			this._exampleLabel.Size = new global::System.Drawing.Size(544, 16);
			this._exampleLabel.TabIndex = 60;
			base.Controls.Add(this._filterCheckBox);
			base.Controls.Add(this._typeNameComboBox);
			base.Controls.Add(this._typeNameTextBox);
			base.Controls.Add(this._exampleLabel);
			base.Controls.Add(this._nameLabel);
			base.Controls.Add(this._helpLabel);
			base.Name = "ObjectDataSourceChooseTypePanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001CB2 RID: 7346
		private global::System.Windows.Forms.TextBox _typeNameTextBox;

		// Token: 0x04001CB3 RID: 7347
		private global::System.Windows.Forms.CheckBox _filterCheckBox;

		// Token: 0x04001CB4 RID: 7348
		private global::System.Windows.Forms.Label _helpLabel;

		// Token: 0x04001CB5 RID: 7349
		private global::System.Windows.Forms.Label _nameLabel;

		// Token: 0x04001CB6 RID: 7350
		private global::System.Windows.Forms.Label _exampleLabel;

		// Token: 0x04001CB7 RID: 7351
		private global::System.Web.UI.Design.Util.AutoSizeComboBox _typeNameComboBox;
	}
}
