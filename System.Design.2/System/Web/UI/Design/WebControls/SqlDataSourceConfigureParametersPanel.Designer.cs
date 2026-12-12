namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004BF RID: 1215
	internal partial class SqlDataSourceConfigureParametersPanel : global::System.Web.UI.Design.Util.WizardPanel
	{
		// Token: 0x06002BEE RID: 11246 RVA: 0x000F3568 File Offset: 0x000F2568
		private void InitializeComponent()
		{
			this._previewTextBox = new global::System.Windows.Forms.TextBox();
			this._previewLabel = new global::System.Windows.Forms.Label();
			this._helpLabel = new global::System.Windows.Forms.Label();
			this._parameterEditorUserControl = new global::System.Web.UI.Design.WebControls.ParameterEditorUserControl(this._sqlDataSourceDesigner.Component.Site, (global::System.Web.UI.WebControls.SqlDataSource)this._sqlDataSourceDesigner.Component);
			base.SuspendLayout();
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(0, 0);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(544, 32);
			this._helpLabel.TabIndex = 10;
			this._parameterEditorUserControl.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._parameterEditorUserControl.Location = new global::System.Drawing.Point(0, 38);
			this._parameterEditorUserControl.Name = "_parameterEditorUserControl";
			this._parameterEditorUserControl.Size = new global::System.Drawing.Size(544, 152);
			this._parameterEditorUserControl.TabIndex = 20;
			this._parameterEditorUserControl.ParametersChanged += new global::System.EventHandler(this.OnParameterEditorUserControlParametersChanged);
			this._previewLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._previewLabel.Location = new global::System.Drawing.Point(0, 214);
			this._previewLabel.Name = "_previewLabel";
			this._previewLabel.Size = new global::System.Drawing.Size(544, 16);
			this._previewLabel.TabIndex = 30;
			this._previewTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._previewTextBox.BackColor = global::System.Drawing.SystemColors.Control;
			this._previewTextBox.Location = new global::System.Drawing.Point(0, 232);
			this._previewTextBox.Multiline = true;
			this._previewTextBox.Name = "_previewTextBox";
			this._previewTextBox.ReadOnly = true;
			this._previewTextBox.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this._previewTextBox.Size = new global::System.Drawing.Size(544, 42);
			this._previewTextBox.TabIndex = 40;
			this._previewTextBox.Text = "";
			base.Controls.Add(this._parameterEditorUserControl);
			base.Controls.Add(this._helpLabel);
			base.Controls.Add(this._previewLabel);
			base.Controls.Add(this._previewTextBox);
			base.Name = "SqlDataSourceConfigureParametersPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			base.ResumeLayout(false);
		}

		// Token: 0x04001DDA RID: 7642
		private global::System.Windows.Forms.TextBox _previewTextBox;

		// Token: 0x04001DDB RID: 7643
		private global::System.Windows.Forms.Label _previewLabel;

		// Token: 0x04001DDC RID: 7644
		private global::System.Windows.Forms.Label _helpLabel;

		// Token: 0x04001DDD RID: 7645
		private global::System.Web.UI.Design.WebControls.ParameterEditorUserControl _parameterEditorUserControl;

		// Token: 0x04001DDE RID: 7646
		private global::System.Web.UI.Design.WebControls.SqlDataSourceDesigner _sqlDataSourceDesigner;
	}
}
