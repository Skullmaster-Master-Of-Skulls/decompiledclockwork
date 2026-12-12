namespace System.Web.UI.Design.WebControls
{
	// Token: 0x02000095 RID: 149
	internal partial class AccessDataSourceConnectionChooserPanel : global::System.Web.UI.Design.WebControls.SqlDataSourceConnectionPanel
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x00014174 File Offset: 0x00012374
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

		// Token: 0x040001C6 RID: 454
		private global::System.Windows.Forms.Label _dataFileLabel;

		// Token: 0x040001C7 RID: 455
		private global::System.Windows.Forms.TextBox _dataFileTextBox;

		// Token: 0x040001C8 RID: 456
		private global::System.Windows.Forms.Button _selectFileButton;

		// Token: 0x040001C9 RID: 457
		private global::System.Windows.Forms.Label _helpLabel;
	}
}
