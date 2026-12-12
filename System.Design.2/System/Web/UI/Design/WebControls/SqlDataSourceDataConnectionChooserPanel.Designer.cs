namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004C9 RID: 1225
	internal partial class SqlDataSourceDataConnectionChooserPanel : global::System.Web.UI.Design.WebControls.SqlDataSourceConnectionPanel
	{
		// Token: 0x06002C56 RID: 11350 RVA: 0x000F9360 File Offset: 0x000F8360
		private void InitializeComponent()
		{
			this._chooseLabel = new global::System.Windows.Forms.Label();
			this._connectionsComboBox = new global::System.Web.UI.Design.Util.AutoSizeComboBox();
			this._newConnectionButton = new global::System.Windows.Forms.Button();
			this._connectionTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this._detailsButton = new global::System.Web.UI.Design.WebControls.SqlDataSourceDataConnectionChooserPanel.DetailsButton();
			this._connectionStringLabel = new global::System.Windows.Forms.Label();
			this._dividerLabel = new global::System.Windows.Forms.Label();
			this._connectionStringTextBox = new global::System.Windows.Forms.TextBox();
			this._connectionTableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			this._chooseLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._chooseLabel.Location = new global::System.Drawing.Point(0, 0);
			this._chooseLabel.Name = "_chooseLabel";
			this._chooseLabel.Size = new global::System.Drawing.Size(544, 16);
			this._chooseLabel.TabIndex = 10;
			this._connectionTableLayoutPanel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._connectionTableLayoutPanel.ColumnCount = 2;
			this._connectionTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this._connectionTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this._connectionTableLayoutPanel.Controls.Add(this._newConnectionButton, 1, 0);
			this._connectionTableLayoutPanel.Controls.Add(this._connectionsComboBox, 0, 0);
			this._connectionTableLayoutPanel.Location = new global::System.Drawing.Point(0, 18);
			this._connectionTableLayoutPanel.Name = "_connectionTableLayoutPanel";
			this._connectionTableLayoutPanel.RowCount = 1;
			this._connectionTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this._connectionTableLayoutPanel.Size = new global::System.Drawing.Size(544, 23);
			this._connectionTableLayoutPanel.TabIndex = 20;
			this._connectionsComboBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._connectionsComboBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._connectionsComboBox.Location = new global::System.Drawing.Point(0, 0);
			this._connectionsComboBox.Margin = new global::System.Windows.Forms.Padding(0, 0, 3, 0);
			this._connectionsComboBox.Name = "_connectionsComboBox";
			this._connectionsComboBox.Size = new global::System.Drawing.Size(463, 21);
			this._connectionsComboBox.Sorted = true;
			this._connectionsComboBox.TabIndex = 10;
			this._connectionsComboBox.SelectedIndexChanged += new global::System.EventHandler(this.OnConnectionsComboBoxSelectedIndexChanged);
			this._newConnectionButton.AutoSize = true;
			this._newConnectionButton.AutoSizeMode = global::System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this._newConnectionButton.Location = new global::System.Drawing.Point(469, 0);
			this._newConnectionButton.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this._newConnectionButton.MinimumSize = new global::System.Drawing.Size(75, 23);
			this._newConnectionButton.Name = "_newConnectionButton";
			this._newConnectionButton.Padding = new global::System.Windows.Forms.Padding(10, 0, 10, 0);
			this._newConnectionButton.Size = new global::System.Drawing.Size(75, 23);
			this._newConnectionButton.TabIndex = 20;
			this._newConnectionButton.Click += new global::System.EventHandler(this.OnNewConnectionButtonClick);
			this._detailsButton.Location = new global::System.Drawing.Point(0, 51);
			this._detailsButton.Name = "_detailsButton";
			this._detailsButton.Size = new global::System.Drawing.Size(15, 15);
			this._detailsButton.TabIndex = 30;
			this._detailsButton.Click += new global::System.EventHandler(this.OnDetailsButtonClick);
			this._connectionStringLabel.AutoSize = true;
			this._connectionStringLabel.Location = new global::System.Drawing.Point(21, 51);
			this._connectionStringLabel.Name = "_connectionStringLabel";
			this._connectionStringLabel.Padding = new global::System.Windows.Forms.Padding(0, 0, 6, 0);
			this._connectionStringLabel.Size = new global::System.Drawing.Size(92, 16);
			this._connectionStringLabel.TabIndex = 40;
			this._dividerLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._dividerLabel.BackColor = global::System.Drawing.SystemColors.ControlDark;
			this._dividerLabel.Location = new global::System.Drawing.Point(30, 57);
			this._dividerLabel.Name = "_dividerLabel";
			this._dividerLabel.Size = new global::System.Drawing.Size(514, 1);
			this._dividerLabel.TabIndex = 50;
			this._connectionStringTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._connectionStringTextBox.BackColor = global::System.Drawing.SystemColors.Control;
			this._connectionStringTextBox.Location = new global::System.Drawing.Point(21, 71);
			this._connectionStringTextBox.Multiline = true;
			this._connectionStringTextBox.Name = "_connectionStringTextBox";
			this._connectionStringTextBox.ReadOnly = true;
			this._connectionStringTextBox.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this._connectionStringTextBox.Size = new global::System.Drawing.Size(523, 90);
			this._connectionStringTextBox.TabIndex = 60;
			this._connectionStringTextBox.Text = "";
			this._connectionStringTextBox.Visible = false;
			base.Controls.Add(this._connectionStringLabel);
			base.Controls.Add(this._dividerLabel);
			base.Controls.Add(this._detailsButton);
			base.Controls.Add(this._connectionStringTextBox);
			base.Controls.Add(this._chooseLabel);
			base.Controls.Add(this._connectionTableLayoutPanel);
			base.Name = "SqlDataSourceDataConnectionChooserPanel";
			base.Size = new global::System.Drawing.Size(544, 274);
			this._connectionTableLayoutPanel.ResumeLayout(false);
			this._connectionTableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001E37 RID: 7735
		private global::System.Web.UI.Design.Util.AutoSizeComboBox _connectionsComboBox;

		// Token: 0x04001E38 RID: 7736
		private global::System.Windows.Forms.Label _chooseLabel;

		// Token: 0x04001E39 RID: 7737
		private global::System.Windows.Forms.Button _newConnectionButton;

		// Token: 0x04001E3A RID: 7738
		private global::System.Windows.Forms.TextBox _connectionStringTextBox;

		// Token: 0x04001E3B RID: 7739
		private global::System.Windows.Forms.Label _connectionStringLabel;

		// Token: 0x04001E3C RID: 7740
		private global::System.Windows.Forms.TableLayoutPanel _connectionTableLayoutPanel;

		// Token: 0x04001E3D RID: 7741
		private global::System.Windows.Forms.Label _dividerLabel;

		// Token: 0x04001E3E RID: 7742
		private global::System.Web.UI.Design.WebControls.SqlDataSourceDataConnectionChooserPanel.DetailsButton _detailsButton;
	}
}
