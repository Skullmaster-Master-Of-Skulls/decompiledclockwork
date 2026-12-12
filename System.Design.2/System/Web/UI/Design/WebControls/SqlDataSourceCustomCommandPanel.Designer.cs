namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004C8 RID: 1224
	internal partial class SqlDataSourceCustomCommandPanel : global::System.Web.UI.Design.Util.WizardPanel
	{
		// Token: 0x06002C4A RID: 11338 RVA: 0x000F8864 File Offset: 0x000F7864
		private void InitializeComponent()
		{
			this._commandsTabControl = new global::System.Windows.Forms.TabControl();
			this._selectTabPage = new global::System.Windows.Forms.TabPage();
			this._selectCommandEditor = new global::System.Web.UI.Design.WebControls.SqlDataSourceCustomCommandEditor();
			this._updateTabPage = new global::System.Windows.Forms.TabPage();
			this._updateCommandEditor = new global::System.Web.UI.Design.WebControls.SqlDataSourceCustomCommandEditor();
			this._insertTabPage = new global::System.Windows.Forms.TabPage();
			this._insertCommandEditor = new global::System.Web.UI.Design.WebControls.SqlDataSourceCustomCommandEditor();
			this._deleteTabPage = new global::System.Windows.Forms.TabPage();
			this._deleteCommandEditor = new global::System.Web.UI.Design.WebControls.SqlDataSourceCustomCommandEditor();
			this._helpLabel = new global::System.Windows.Forms.Label();
			this._commandsTabControl.SuspendLayout();
			this._selectTabPage.SuspendLayout();
			this._updateTabPage.SuspendLayout();
			this._insertTabPage.SuspendLayout();
			this._deleteTabPage.SuspendLayout();
			base.SuspendLayout();
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(0, 0);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(544, 16);
			this._helpLabel.TabIndex = 10;
			this._commandsTabControl.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._commandsTabControl.Controls.Add(this._selectTabPage);
			this._commandsTabControl.Controls.Add(this._updateTabPage);
			this._commandsTabControl.Controls.Add(this._insertTabPage);
			this._commandsTabControl.Controls.Add(this._deleteTabPage);
			this._commandsTabControl.Location = new global::System.Drawing.Point(0, 22);
			this._commandsTabControl.Name = "_commandsTabControl";
			this._commandsTabControl.SelectedIndex = 0;
			this._commandsTabControl.ShowToolTips = true;
			this._commandsTabControl.Size = new global::System.Drawing.Size(544, 252);
			this._commandsTabControl.TabIndex = 20;
			this._selectTabPage.Controls.Add(this._selectCommandEditor);
			this._selectTabPage.Location = new global::System.Drawing.Point(4, 22);
			this._selectTabPage.Name = "_selectTabPage";
			this._selectTabPage.Size = new global::System.Drawing.Size(536, 226);
			this._selectTabPage.TabIndex = 10;
			this._selectTabPage.Text = "SELECT";
			this._selectCommandEditor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this._selectCommandEditor.Location = new global::System.Drawing.Point(0, 0);
			this._selectCommandEditor.Name = "_selectCommandEditor";
			this._selectCommandEditor.TabIndex = 10;
			this._selectCommandEditor.CommandChanged += new global::System.EventHandler(this.OnSelectCommandChanged);
			this._updateTabPage.Controls.Add(this._updateCommandEditor);
			this._updateTabPage.Location = new global::System.Drawing.Point(4, 22);
			this._updateTabPage.Name = "_updateTabPage";
			this._updateTabPage.Size = new global::System.Drawing.Size(536, 226);
			this._updateTabPage.TabIndex = 20;
			this._updateTabPage.Text = "UPDATE";
			this._updateCommandEditor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this._updateCommandEditor.Location = new global::System.Drawing.Point(0, 0);
			this._updateCommandEditor.Name = "_updateCommandEditor";
			this._updateCommandEditor.TabIndex = 10;
			this._insertTabPage.Controls.Add(this._insertCommandEditor);
			this._insertTabPage.Location = new global::System.Drawing.Point(4, 22);
			this._insertTabPage.Name = "_insertTabPage";
			this._insertTabPage.Size = new global::System.Drawing.Size(536, 226);
			this._insertTabPage.TabIndex = 30;
			this._insertTabPage.Text = "INSERT";
			this._insertCommandEditor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this._insertCommandEditor.Location = new global::System.Drawing.Point(0, 0);
			this._insertCommandEditor.Name = "_insertCommandEditor";
			this._insertCommandEditor.TabIndex = 10;
			this._deleteTabPage.Controls.Add(this._deleteCommandEditor);
			this._deleteTabPage.Location = new global::System.Drawing.Point(4, 22);
			this._deleteTabPage.Name = "_deleteTabPage";
			this._deleteTabPage.Size = new global::System.Drawing.Size(522, 226);
			this._deleteTabPage.TabIndex = 40;
			this._deleteTabPage.Text = "DELETE";
			this._deleteCommandEditor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this._deleteCommandEditor.Location = new global::System.Drawing.Point(0, 0);
			this._deleteCommandEditor.Name = "_deleteCommandEditor";
			this._deleteCommandEditor.TabIndex = 10;
			base.Controls.Add(this._helpLabel);
			base.Controls.Add(this._commandsTabControl);
			base.Name = "SqlDataSourceCustomCommandPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			this._commandsTabControl.ResumeLayout(false);
			this._selectTabPage.ResumeLayout(false);
			this._updateTabPage.ResumeLayout(false);
			this._insertTabPage.ResumeLayout(false);
			this._deleteTabPage.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04001E2B RID: 7723
		private global::System.Windows.Forms.TabPage _selectTabPage;

		// Token: 0x04001E2C RID: 7724
		private global::System.Windows.Forms.TabPage _updateTabPage;

		// Token: 0x04001E2D RID: 7725
		private global::System.Windows.Forms.TabPage _insertTabPage;

		// Token: 0x04001E2E RID: 7726
		private global::System.Windows.Forms.TabPage _deleteTabPage;

		// Token: 0x04001E2F RID: 7727
		private global::System.Web.UI.Design.WebControls.SqlDataSourceCustomCommandEditor _selectCommandEditor;

		// Token: 0x04001E30 RID: 7728
		private global::System.Web.UI.Design.WebControls.SqlDataSourceCustomCommandEditor _insertCommandEditor;

		// Token: 0x04001E31 RID: 7729
		private global::System.Web.UI.Design.WebControls.SqlDataSourceCustomCommandEditor _updateCommandEditor;

		// Token: 0x04001E32 RID: 7730
		private global::System.Web.UI.Design.WebControls.SqlDataSourceCustomCommandEditor _deleteCommandEditor;

		// Token: 0x04001E33 RID: 7731
		private global::System.Windows.Forms.TabControl _commandsTabControl;

		// Token: 0x04001E34 RID: 7732
		private global::System.Windows.Forms.Label _helpLabel;
	}
}
