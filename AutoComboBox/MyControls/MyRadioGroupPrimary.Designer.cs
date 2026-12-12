namespace AutoComboBox.MyControls
{
	// Token: 0x0200000F RID: 15
	public partial class MyRadioGroupPrimary : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x06000051 RID: 81 RVA: 0x00003B08 File Offset: 0x00002B08
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003B40 File Offset: 0x00002B40
		private void InitializeComponent()
		{
			this.orientedTextLabel2 = new global::CustomControl.OrientAbleTextControls.OrientedTextLabel();
			this.orientedTextLabel1 = new global::CustomControl.OrientAbleTextControls.OrientedTextLabel();
			base.SuspendLayout();
			this.orientedTextLabel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.orientedTextLabel2.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.orientedTextLabel2.Font = new global::System.Drawing.Font("Arial Narrow", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.orientedTextLabel2.Location = new global::System.Drawing.Point(35, 0);
			this.orientedTextLabel2.Name = "orientedTextLabel2";
			this.orientedTextLabel2.RotationAngle = -60.0;
			this.orientedTextLabel2.Size = new global::System.Drawing.Size(42, 62);
			this.orientedTextLabel2.TabIndex = 1;
			this.orientedTextLabel2.Text = "Secondary";
			this.orientedTextLabel2.TextDirection = global::CustomControl.OrientAbleTextControls.Direction.AntiClockwise;
			this.orientedTextLabel2.TextOrientation = global::CustomControl.OrientAbleTextControls.Orientation.Rotate;
			this.orientedTextLabel2.Click += new global::System.EventHandler(this.orientedTextLabel2_Click);
			this.orientedTextLabel1.BackColor = global::System.Drawing.Color.Transparent;
			this.orientedTextLabel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.orientedTextLabel1.Font = new global::System.Drawing.Font("Arial Narrow", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.orientedTextLabel1.Location = new global::System.Drawing.Point(0, 0);
			this.orientedTextLabel1.Name = "orientedTextLabel1";
			this.orientedTextLabel1.RotationAngle = -60.0;
			this.orientedTextLabel1.Size = new global::System.Drawing.Size(35, 62);
			this.orientedTextLabel1.TabIndex = 0;
			this.orientedTextLabel1.Text = "Primary";
			this.orientedTextLabel1.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.orientedTextLabel1.TextDirection = global::CustomControl.OrientAbleTextControls.Direction.AntiClockwise;
			this.orientedTextLabel1.TextOrientation = global::CustomControl.OrientAbleTextControls.Orientation.Rotate;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.orientedTextLabel2);
			base.Controls.Add(this.orientedTextLabel1);
			base.Name = "MyRadioGroupPrimary";
			base.Size = new global::System.Drawing.Size(320, 62);
			base.ResumeLayout(false);
		}

		// Token: 0x04000067 RID: 103
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000068 RID: 104
		private global::CustomControl.OrientAbleTextControls.OrientedTextLabel orientedTextLabel1;

		// Token: 0x04000069 RID: 105
		private global::CustomControl.OrientAbleTextControls.OrientedTextLabel orientedTextLabel2;
	}
}
