namespace System.Web.UI.Design.WebControls
{
	// Token: 0x02000490 RID: 1168
	public partial class ParameterEditorUserControl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06002A5F RID: 10847 RVA: 0x000E91A4 File Offset: 0x000E81A4
		private void InitializeComponent()
		{
			this._addButtonPanel = new global::System.Windows.Forms.Panel();
			this._addParameterButton = new global::System.Windows.Forms.Button();
			this._parametersLabel = new global::System.Windows.Forms.Label();
			this._sourceLabel = new global::System.Windows.Forms.Label();
			this._parametersListView = new global::System.Windows.Forms.ListView();
			this._nameColumnHeader = new global::System.Windows.Forms.ColumnHeader("");
			this._valueColumnHeader = new global::System.Windows.Forms.ColumnHeader("");
			this._parameterTypeComboBox = new global::System.Web.UI.Design.Util.AutoSizeComboBox();
			this._moveUpButton = new global::System.Windows.Forms.Button();
			this._moveDownButton = new global::System.Windows.Forms.Button();
			this._deleteParameterButton = new global::System.Windows.Forms.Button();
			this._editorPanel = new global::System.Windows.Forms.Panel();
			this._addButtonPanel.SuspendLayout();
			base.SuspendLayout();
			this._parametersLabel.Location = new global::System.Drawing.Point(0, 0);
			this._parametersLabel.Name = "_parametersLabel";
			this._parametersLabel.Size = new global::System.Drawing.Size(252, 16);
			this._parametersLabel.TabIndex = 10;
			this._parametersListView.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this._parametersListView.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this._nameColumnHeader, this._valueColumnHeader });
			this._parametersListView.FullRowSelect = true;
			this._parametersListView.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this._parametersListView.HideSelection = false;
			this._parametersListView.LabelEdit = true;
			this._parametersListView.Location = new global::System.Drawing.Point(0, 18);
			this._parametersListView.MultiSelect = false;
			this._parametersListView.Name = "_parametersListView";
			this._parametersListView.Size = new global::System.Drawing.Size(252, 234);
			this._parametersListView.TabIndex = 20;
			this._parametersListView.View = global::System.Windows.Forms.View.Details;
			this._parametersListView.SelectedIndexChanged += new global::System.EventHandler(this.OnParametersListViewSelectedIndexChanged);
			this._parametersListView.AfterLabelEdit += new global::System.Windows.Forms.LabelEditEventHandler(this.OnParametersListViewAfterLabelEdit);
			this._nameColumnHeader.Width = 85;
			this._valueColumnHeader.Width = 134;
			this._addButtonPanel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this._addButtonPanel.Controls.Add(this._addParameterButton);
			this._addButtonPanel.Location = new global::System.Drawing.Point(0, 258);
			this._addButtonPanel.Name = "_addButtonPanel";
			this._addButtonPanel.Size = new global::System.Drawing.Size(252, 23);
			this._addButtonPanel.TabIndex = 30;
			this._addParameterButton.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
			this._addParameterButton.AutoSize = true;
			this._addParameterButton.Location = new global::System.Drawing.Point(124, 0);
			this._addParameterButton.Name = "_addParameterButton";
			this._addParameterButton.Size = new global::System.Drawing.Size(128, 23);
			this._addParameterButton.TabIndex = 10;
			this._addParameterButton.Click += new global::System.EventHandler(this.OnAddParameterButtonClick);
			this._moveUpButton.Location = new global::System.Drawing.Point(258, 18);
			this._moveUpButton.Name = "_moveUpButton";
			this._moveUpButton.Size = new global::System.Drawing.Size(26, 23);
			this._moveUpButton.TabIndex = 40;
			this._moveUpButton.Click += new global::System.EventHandler(this.OnMoveUpButtonClick);
			this._moveDownButton.Location = new global::System.Drawing.Point(258, 42);
			this._moveDownButton.Name = "_moveDownButton";
			this._moveDownButton.Size = new global::System.Drawing.Size(26, 23);
			this._moveDownButton.TabIndex = 50;
			this._moveDownButton.Click += new global::System.EventHandler(this.OnMoveDownButtonClick);
			this._deleteParameterButton.Location = new global::System.Drawing.Point(258, 71);
			this._deleteParameterButton.Name = "_deleteParameterButton";
			this._deleteParameterButton.Size = new global::System.Drawing.Size(26, 23);
			this._deleteParameterButton.TabIndex = 60;
			this._deleteParameterButton.Click += new global::System.EventHandler(this.OnDeleteParameterButtonClick);
			this._sourceLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._sourceLabel.Location = new global::System.Drawing.Point(292, 0);
			this._sourceLabel.Name = "_sourceLabel";
			this._sourceLabel.Size = new global::System.Drawing.Size(300, 16);
			this._sourceLabel.TabIndex = 70;
			this._parameterTypeComboBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._parameterTypeComboBox.Location = new global::System.Drawing.Point(292, 18);
			this._parameterTypeComboBox.Name = "_parameterTypeComboBox";
			this._parameterTypeComboBox.Size = new global::System.Drawing.Size(163, 21);
			this._parameterTypeComboBox.TabIndex = 80;
			this._parameterTypeComboBox.SelectedIndexChanged += new global::System.EventHandler(this.OnParameterTypeComboBoxSelectedIndexChanged);
			this._editorPanel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._editorPanel.Location = new global::System.Drawing.Point(292, 47);
			this._editorPanel.Name = "_editorPanel";
			this._editorPanel.Size = new global::System.Drawing.Size(308, 235);
			this._editorPanel.TabIndex = 90;
			base.Controls.Add(this._editorPanel);
			base.Controls.Add(this._addButtonPanel);
			base.Controls.Add(this._deleteParameterButton);
			base.Controls.Add(this._moveDownButton);
			base.Controls.Add(this._moveUpButton);
			base.Controls.Add(this._parameterTypeComboBox);
			base.Controls.Add(this._parametersListView);
			base.Controls.Add(this._sourceLabel);
			base.Controls.Add(this._parametersLabel);
			this.MinimumSize = new global::System.Drawing.Size(460, 126);
			base.Name = "ParameterEditorUserControl";
			base.Size = new global::System.Drawing.Size(600, 280);
			this._addButtonPanel.ResumeLayout(false);
			this._addButtonPanel.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04001CE4 RID: 7396
		private global::System.Windows.Forms.Label _parametersLabel;

		// Token: 0x04001CE5 RID: 7397
		private global::System.Windows.Forms.ListView _parametersListView;

		// Token: 0x04001CE6 RID: 7398
		private global::System.Web.UI.Design.Util.AutoSizeComboBox _parameterTypeComboBox;

		// Token: 0x04001CE7 RID: 7399
		private global::System.Windows.Forms.ColumnHeader _nameColumnHeader;

		// Token: 0x04001CE8 RID: 7400
		private global::System.Windows.Forms.ColumnHeader _valueColumnHeader;

		// Token: 0x04001CE9 RID: 7401
		private global::System.Windows.Forms.Button _moveUpButton;

		// Token: 0x04001CEA RID: 7402
		private global::System.Windows.Forms.Button _moveDownButton;

		// Token: 0x04001CEB RID: 7403
		private global::System.Windows.Forms.Button _deleteParameterButton;

		// Token: 0x04001CEC RID: 7404
		private global::System.Windows.Forms.Button _addParameterButton;

		// Token: 0x04001CED RID: 7405
		private global::System.Windows.Forms.Panel _addButtonPanel;

		// Token: 0x04001CEE RID: 7406
		private global::System.Windows.Forms.Label _sourceLabel;

		// Token: 0x04001CEF RID: 7407
		private global::System.Windows.Forms.Panel _editorPanel;
	}
}
