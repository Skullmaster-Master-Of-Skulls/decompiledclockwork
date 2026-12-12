namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020000F0 RID: 240
	internal sealed partial class ObjectDataSourceMethodEditor : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000866 RID: 2150 RVA: 0x0002F6E8 File Offset: 0x0002D8E8
		private void InitializeComponent()
		{
			this._helpLabel = new global::System.Windows.Forms.Label();
			this._methodLabel = new global::System.Windows.Forms.Label();
			this._signatureLabel = new global::System.Windows.Forms.Label();
			this._methodComboBox = new global::System.Web.UI.Design.Util.AutoSizeComboBox();
			this._signatureTextBox = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this._helpLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._helpLabel.Location = new global::System.Drawing.Point(12, 12);
			this._helpLabel.Name = "_helpLabel";
			this._helpLabel.Size = new global::System.Drawing.Size(487, 80);
			this._helpLabel.TabIndex = 10;
			this._methodLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._methodLabel.Location = new global::System.Drawing.Point(12, 98);
			this._methodLabel.Name = "_methodLabel";
			this._methodLabel.Size = new global::System.Drawing.Size(487, 16);
			this._methodLabel.TabIndex = 20;
			this._methodComboBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._methodComboBox.Location = new global::System.Drawing.Point(12, 116);
			this._methodComboBox.Name = "_methodComboBox";
			this._methodComboBox.Size = new global::System.Drawing.Size(300, 21);
			this._methodComboBox.Sorted = true;
			this._methodComboBox.TabIndex = 30;
			this._methodComboBox.SelectedIndexChanged += new global::System.EventHandler(this.OnMethodComboBoxSelectedIndexChanged);
			this._signatureLabel.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._signatureLabel.Location = new global::System.Drawing.Point(12, 145);
			this._signatureLabel.Name = "_signatureLabel";
			this._signatureLabel.Size = new global::System.Drawing.Size(487, 16);
			this._signatureLabel.TabIndex = 40;
			this._signatureTextBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this._signatureTextBox.BackColor = global::System.Drawing.SystemColors.Control;
			this._signatureTextBox.Location = new global::System.Drawing.Point(12, 163);
			this._signatureTextBox.Multiline = true;
			this._signatureTextBox.Name = "_signatureTextBox";
			this._signatureTextBox.ReadOnly = true;
			this._signatureTextBox.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this._signatureTextBox.Size = new global::System.Drawing.Size(487, 48);
			this._signatureTextBox.TabIndex = 50;
			this._signatureTextBox.Text = "";
			base.Controls.Add(this._signatureTextBox);
			base.Controls.Add(this._methodComboBox);
			base.Controls.Add(this._signatureLabel);
			base.Controls.Add(this._methodLabel);
			base.Controls.Add(this._helpLabel);
			base.Name = "ObjectDataSourceMethodEditor";
			base.Size = new global::System.Drawing.Size(511, 220);
			base.ResumeLayout(false);
		}

		// Token: 0x040004E8 RID: 1256
		private global::System.Windows.Forms.Label _helpLabel;

		// Token: 0x040004E9 RID: 1257
		private global::System.Windows.Forms.Label _methodLabel;

		// Token: 0x040004EA RID: 1258
		private global::System.Web.UI.Design.Util.AutoSizeComboBox _methodComboBox;

		// Token: 0x040004EB RID: 1259
		private global::System.Windows.Forms.Label _signatureLabel;

		// Token: 0x040004EC RID: 1260
		private global::System.Windows.Forms.TextBox _signatureTextBox;
	}
}
