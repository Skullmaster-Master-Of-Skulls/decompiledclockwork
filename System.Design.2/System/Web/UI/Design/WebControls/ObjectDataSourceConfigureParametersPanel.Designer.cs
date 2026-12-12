namespace System.Web.UI.Design.WebControls
{
	// Token: 0x02000485 RID: 1157
	internal sealed partial class ObjectDataSourceConfigureParametersPanel : global::System.Web.UI.Design.Util.WizardPanel
	{
		// Token: 0x060029FA RID: 10746 RVA: 0x000E6B18 File Offset: 0x000E5B18
		private void InitializeComponent()
		{
			this._helpLabel = new global::System.Windows.Forms.Label();
			this._parameterEditorUserControl = new global::System.Web.UI.Design.WebControls.ParameterEditorUserControl(this._objectDataSource.Site, this._objectDataSource);
			this._signatureLabel = new global::System.Windows.Forms.Label();
			this._signatureTextBox = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(0, 0);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(544, 45);
			this._helpLabel.TabIndex = 10;
			this._parameterEditorUserControl.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._parameterEditorUserControl.Location = new global::System.Drawing.Point(0, 38);
			this._parameterEditorUserControl.Name = "_parameterEditorUserControl";
			this._parameterEditorUserControl.Size = new global::System.Drawing.Size(544, 152);
			this._parameterEditorUserControl.TabIndex = 20;
			this._parameterEditorUserControl.ParametersChanged += new global::System.EventHandler(this.OnParameterEditorUserControlParametersChanged);
			this._signatureLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._signatureLabel.Location = new global::System.Drawing.Point(0, 214);
			this._signatureLabel.Name = "_signatureLabel";
			this._signatureLabel.Size = new global::System.Drawing.Size(544, 16);
			this._signatureLabel.TabIndex = 30;
			this._signatureTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._signatureTextBox.BackColor = global::System.Drawing.SystemColors.Control;
			this._signatureTextBox.Location = new global::System.Drawing.Point(0, 232);
			this._signatureTextBox.Multiline = true;
			this._signatureTextBox.Name = "_signatureTextBox";
			this._signatureTextBox.ReadOnly = true;
			this._signatureTextBox.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this._signatureTextBox.Size = new global::System.Drawing.Size(544, 42);
			this._signatureTextBox.TabIndex = 40;
			this._signatureTextBox.Text = "";
			base.Controls.Add(this._signatureTextBox);
			base.Controls.Add(this._signatureLabel);
			base.Controls.Add(this._parameterEditorUserControl);
			base.Controls.Add(this._helpLabel);
			base.Name = "ObjectDataSourceConfigureParametersPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			base.ResumeLayout(false);
		}

		// Token: 0x04001CC1 RID: 7361
		private global::System.Windows.Forms.Label _helpLabel;

		// Token: 0x04001CC2 RID: 7362
		private global::System.Windows.Forms.Label _signatureLabel;

		// Token: 0x04001CC3 RID: 7363
		private global::System.Web.UI.Design.WebControls.ParameterEditorUserControl _parameterEditorUserControl;

		// Token: 0x04001CC4 RID: 7364
		private global::System.Windows.Forms.TextBox _signatureTextBox;

		// Token: 0x04001CC5 RID: 7365
		private global::System.Web.UI.WebControls.ObjectDataSource _objectDataSource;
	}
}
