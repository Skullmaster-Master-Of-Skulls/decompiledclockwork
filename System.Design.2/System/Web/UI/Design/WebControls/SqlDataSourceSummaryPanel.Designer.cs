namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004E0 RID: 1248
	internal partial class SqlDataSourceSummaryPanel : global::System.Web.UI.Design.Util.WizardPanel
	{
		// Token: 0x06002CC3 RID: 11459 RVA: 0x000FCB88 File Offset: 0x000FBB88
		private void InitializeComponent()
		{
			this._resultsGridView = new global::System.Windows.Forms.DataGridView();
			this._testQueryButton = new global::System.Windows.Forms.Button();
			this._previewTextBox = new global::System.Windows.Forms.TextBox();
			this._previewLabel = new global::System.Windows.Forms.Label();
			this._helpLabel = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this._resultsGridView).BeginInit();
			base.SuspendLayout();
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(0, 0);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(544, 32);
			this._helpLabel.TabIndex = 10;
			this._resultsGridView.AllowUserToAddRows = false;
			this._resultsGridView.AllowUserToDeleteRows = false;
			this._resultsGridView.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._resultsGridView.Location = new global::System.Drawing.Point(0, 38);
			this._resultsGridView.MultiSelect = false;
			this._resultsGridView.Name = "_resultsGridView";
			this._resultsGridView.ReadOnly = true;
			this._resultsGridView.RowHeadersVisible = false;
			this._resultsGridView.Size = new global::System.Drawing.Size(544, 141);
			this._resultsGridView.TabIndex = 20;
			this._resultsGridView.DataError += new global::System.Windows.Forms.DataGridViewDataErrorEventHandler(this.OnResultsGridViewDataError);
			this._testQueryButton.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this._testQueryButton.Location = new global::System.Drawing.Point(424, 185);
			this._testQueryButton.Name = "_testQueryButton";
			this._testQueryButton.Size = new global::System.Drawing.Size(120, 23);
			this._testQueryButton.TabIndex = 30;
			this._testQueryButton.Click += new global::System.EventHandler(this.OnTestQueryButtonClick);
			this._previewLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._previewLabel.Location = new global::System.Drawing.Point(0, 214);
			this._previewLabel.Name = "_previewLabel";
			this._previewLabel.Size = new global::System.Drawing.Size(544, 16);
			this._previewLabel.TabIndex = 40;
			this._previewTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._previewTextBox.BackColor = global::System.Drawing.SystemColors.Control;
			this._previewTextBox.Location = new global::System.Drawing.Point(0, 232);
			this._previewTextBox.Multiline = true;
			this._previewTextBox.Name = "_previewTextBox";
			this._previewTextBox.ReadOnly = true;
			this._previewTextBox.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this._previewTextBox.Size = new global::System.Drawing.Size(544, 42);
			this._previewTextBox.TabIndex = 50;
			this._previewTextBox.Text = "";
			base.Controls.Add(this._helpLabel);
			base.Controls.Add(this._previewLabel);
			base.Controls.Add(this._previewTextBox);
			base.Controls.Add(this._testQueryButton);
			base.Controls.Add(this._resultsGridView);
			base.Name = "SqlDataSourceSummaryPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			((global::System.ComponentModel.ISupportInitialize)this._resultsGridView).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04001E8F RID: 7823
		private global::System.Windows.Forms.TextBox _previewTextBox;

		// Token: 0x04001E90 RID: 7824
		private global::System.Windows.Forms.Label _previewLabel;

		// Token: 0x04001E91 RID: 7825
		private global::System.Windows.Forms.Button _testQueryButton;

		// Token: 0x04001E92 RID: 7826
		private global::System.Windows.Forms.Label _helpLabel;

		// Token: 0x04001E93 RID: 7827
		private global::System.Windows.Forms.DataGridView _resultsGridView;
	}
}
