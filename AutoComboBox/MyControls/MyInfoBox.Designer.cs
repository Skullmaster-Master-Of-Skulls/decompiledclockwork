namespace AutoComboBox.MyControls
{
	// Token: 0x02000044 RID: 68
	public partial class MyInfoBox : global::System.Windows.Forms.UserControl, global::System.IDisposable
	{
		// Token: 0x06000277 RID: 631 RVA: 0x000148E8 File Offset: 0x000138E8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				if (this.controlWithUser != null)
				{
					if (this.controlWithUser is global::AutoComboBox.AutoComboBox)
					{
						global::AutoComboBox.AutoComboBox autoComboBox = (global::AutoComboBox.AutoComboBox)this.controlWithUser;
						autoComboBox.UserSelectedSomething -= new global::AutoComboBox.AutoComboBox.UserSelectedHandler(this.cmb_UserSelectedSomething);
						autoComboBox.UserSelectedSameItem -= new global::AutoComboBox.AutoComboBox.UserSelectedSameItemHandler(this.cmb_UserSelectedSomething);
					}
					this.controlWithUser = null;
				}
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00014980 File Offset: 0x00013980
		private void InitializeComponent()
		{
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.btn_edit = new global::System.Windows.Forms.ToolStripButton();
			this.rtf = new global::AutoComboBox.RichTextBoxPrintCtrl();
			this.btn_lookup = new global::System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.btn_edit, this.btn_lookup });
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(230, 25);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.TabStop = true;
			this.btn_edit.Image = global::AutoComboBox.Properties.Resources.document_ok;
			this.btn_edit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_edit.Name = "btn_edit";
			this.btn_edit.Size = new global::System.Drawing.Size(122, 22);
			this.btn_edit.Text = "Edit this information";
			this.btn_edit.Click += new global::System.EventHandler(this.btn_edit_Click);
			this.rtf.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.rtf.HiglightColor = global::AutoComboBox.RtfColor.White;
			this.rtf.Location = new global::System.Drawing.Point(0, 25);
			this.rtf.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.rtf.Name = "rtf";
			this.rtf.ReadOnly = true;
			this.rtf.Size = new global::System.Drawing.Size(230, 24);
			this.rtf.TabIndex = 1;
			this.rtf.Text = "";
			this.rtf.TextColor = global::AutoComboBox.RtfColor.Black;
			this.btn_lookup.Image = global::AutoComboBox.Properties.Resources.news_view;
			this.btn_lookup.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_lookup.Name = "btn_lookup";
			this.btn_lookup.Size = new global::System.Drawing.Size(82, 22);
			this.btn_lookup.Text = "Lookup info";
			this.btn_lookup.Click += new global::System.EventHandler(this.btn_lookup_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.rtf);
			base.Controls.Add(this.toolStrip1);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "MyInfoBox";
			base.Size = new global::System.Drawing.Size(230, 49);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001FE RID: 510
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001FF RID: 511
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04000200 RID: 512
		private global::System.Windows.Forms.ToolStripButton btn_edit;

		// Token: 0x04000201 RID: 513
		private global::AutoComboBox.RichTextBoxPrintCtrl rtf;

		// Token: 0x04000202 RID: 514
		private global::System.Windows.Forms.ToolStripButton btn_lookup;

		// Token: 0x04000208 RID: 520
		private global::System.Windows.Forms.Control controlWithUser = null;
	}
}
