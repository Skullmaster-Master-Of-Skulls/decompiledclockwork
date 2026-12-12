namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a reusable <see cref="T:System.Windows.Forms.UserControl" /> object for editing <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> objects.</summary>
	// Token: 0x020000F7 RID: 247
	public partial class ParameterEditorUserControl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000894 RID: 2196 RVA: 0x000308A0 File Offset: 0x0002EAA0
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
			this._parametersListView.Size = new global::System.Drawing.Size(252, 224);
			this._parametersListView.TabIndex = 20;
			this._parametersListView.View = global::System.Windows.Forms.View.Details;
			this._parametersListView.SelectedIndexChanged += new global::System.EventHandler(this.OnParametersListViewSelectedIndexChanged);
			this._parametersListView.AfterLabelEdit += new global::System.Windows.Forms.LabelEditEventHandler(this.OnParametersListViewAfterLabelEdit);
			this._nameColumnHeader.Width = 85;
			this._valueColumnHeader.Width = 134;
			this._addButtonPanel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this._addButtonPanel.Controls.Add(this._addParameterButton);
			this._addButtonPanel.Location = new global::System.Drawing.Point(0, 248);
			this._addButtonPanel.Name = "_addButtonPanel";
			this._addButtonPanel.Size = new global::System.Drawing.Size(252, 30);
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

		// Token: 0x040004F9 RID: 1273
		private global::System.Windows.Forms.Label _parametersLabel;

		// Token: 0x040004FA RID: 1274
		private global::System.Windows.Forms.ListView _parametersListView;

		// Token: 0x040004FB RID: 1275
		private global::System.Web.UI.Design.Util.AutoSizeComboBox _parameterTypeComboBox;

		// Token: 0x040004FC RID: 1276
		private global::System.Windows.Forms.ColumnHeader _nameColumnHeader;

		// Token: 0x040004FD RID: 1277
		private global::System.Windows.Forms.ColumnHeader _valueColumnHeader;

		// Token: 0x040004FE RID: 1278
		private global::System.Windows.Forms.Button _moveUpButton;

		// Token: 0x040004FF RID: 1279
		private global::System.Windows.Forms.Button _moveDownButton;

		// Token: 0x04000500 RID: 1280
		private global::System.Windows.Forms.Button _deleteParameterButton;

		// Token: 0x04000501 RID: 1281
		private global::System.Windows.Forms.Button _addParameterButton;

		// Token: 0x04000502 RID: 1282
		private global::System.Windows.Forms.Panel _addButtonPanel;

		// Token: 0x04000503 RID: 1283
		private global::System.Windows.Forms.Label _sourceLabel;

		// Token: 0x04000504 RID: 1284
		private global::System.Windows.Forms.Panel _editorPanel;
	}
}
