namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020003D6 RID: 982
	internal partial class AccessDataSourceConnectionChooserPanel : global::System.Web.UI.Design.WebControls.SqlDataSourceConnectionPanel
	{
		// Token: 0x0600241F RID: 9247 RVA: 0x000C15EC File Offset: 0x000C05EC
		private void InitializeComponent()
		{
			this._dataFileLabel = new global::System.Windows.Forms.Label();
			this._dataFileTextBox = new global::System.Windows.Forms.TextBox();
			this._selectFileButton = new global::System.Windows.Forms.Button();
			this._helpLabel = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this._dataFileLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._dataFileLabel.Location = new global::System.Drawing.Point(0, 0);
			this._dataFileLabel.Name = "_dataFileLabel";
			this._dataFileLabel.Size = new global::System.Drawing.Size(463, 16);
			this._dataFileLabel.TabIndex = 10;
			this._dataFileTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._dataFileTextBox.Location = new global::System.Drawing.Point(0, 18);
			this._dataFileTextBox.Name = "_dataFileTextBox";
			this._dataFileTextBox.Size = new global::System.Drawing.Size(463, 20);
			this._dataFileTextBox.TabIndex = 20;
			this._dataFileTextBox.TextChanged += new global::System.EventHandler(this.OnDataFileTextBoxTextChanged);
			this._selectFileButton.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
			this._selectFileButton.Location = new global::System.Drawing.Point(469, 17);
			this._selectFileButton.Name = "_selectFileButton";
			this._selectFileButton.Size = new global::System.Drawing.Size(75, 23);
			this._selectFileButton.TabIndex = 30;
			this._selectFileButton.Click += new global::System.EventHandler(this.OnSelectFileButtonClick);
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(0, 44);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(463, 32);
			this._helpLabel.TabIndex = 40;
			base.Controls.Add(this._helpLabel);
			base.Controls.Add(this._selectFileButton);
			base.Controls.Add(this._dataFileTextBox);
			base.Controls.Add(this._dataFileLabel);
			base.Name = "AccessDataSourceConnectionChooserPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040018DF RID: 6367
		private global::System.Windows.Forms.Label _dataFileLabel;

		// Token: 0x040018E0 RID: 6368
		private global::System.Windows.Forms.TextBox _dataFileTextBox;

		// Token: 0x040018E1 RID: 6369
		private global::System.Windows.Forms.Button _selectFileButton;

		// Token: 0x040018E2 RID: 6370
		private global::System.Windows.Forms.Label _helpLabel;
	}
}
