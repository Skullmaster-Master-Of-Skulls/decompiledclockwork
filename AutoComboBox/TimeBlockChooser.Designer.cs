namespace AutoComboBox
{
	// Token: 0x020000E6 RID: 230
	public partial class TimeBlockChooser : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060008E4 RID: 2276 RVA: 0x00044C94 File Offset: 0x00043C94
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00044CD0 File Offset: 0x00043CD0
		private void InitializeComponent()
		{
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.lbl_title = new global::System.Windows.Forms.Label();
			this.btn_clear = new global::System.Windows.Forms.Button();
			this.btn_830_to_430 = new global::System.Windows.Forms.Button();
			this.button1 = new global::System.Windows.Forms.Button();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.lbl_title);
			this.panel1.Controls.Add(this.btn_clear);
			this.panel1.Controls.Add(this.btn_830_to_430);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(540, 18);
			this.panel1.TabIndex = 0;
			this.lbl_title.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lbl_title.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_title.Location = new global::System.Drawing.Point(0, 0);
			this.lbl_title.Name = "lbl_title";
			this.lbl_title.Size = new global::System.Drawing.Size(342, 18);
			this.lbl_title.TabIndex = 3;
			this.lbl_title.Text = "Title";
			this.lbl_title.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_clear.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_clear.Font = new global::System.Drawing.Font("Arial", 6.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btn_clear.Location = new global::System.Drawing.Point(342, 0);
			this.btn_clear.Name = "btn_clear";
			this.btn_clear.Size = new global::System.Drawing.Size(66, 18);
			this.btn_clear.TabIndex = 2;
			this.btn_clear.Text = "CLEAR";
			this.btn_clear.Click += new global::System.EventHandler(this.button3_Click);
			this.btn_830_to_430.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_830_to_430.Font = new global::System.Drawing.Font("Arial", 6.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btn_830_to_430.Location = new global::System.Drawing.Point(408, 0);
			this.btn_830_to_430.Name = "btn_830_to_430";
			this.btn_830_to_430.Size = new global::System.Drawing.Size(66, 18);
			this.btn_830_to_430.TabIndex = 1;
			this.btn_830_to_430.Text = "8:30 - 4:30";
			this.btn_830_to_430.Click += new global::System.EventHandler(this.button2_Click);
			this.button1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.button1.Font = new global::System.Drawing.Font("Arial", 6.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.button1.Location = new global::System.Drawing.Point(474, 0);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(66, 18);
			this.button1.TabIndex = 0;
			this.button1.Text = "ANY TIME";
			this.button1.Visible = false;
			base.Controls.Add(this.panel1);
			this.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Name = "TimeBlockChooser";
			base.Size = new global::System.Drawing.Size(540, 60);
			base.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.TimeBlockChooser_MouseMove);
			base.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.TimeBlockChooser_MouseDown);
			base.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.TimeBlockChooser_MouseUp);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000670 RID: 1648
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000671 RID: 1649
		private global::System.Windows.Forms.Button button1;

		// Token: 0x04000672 RID: 1650
		private global::System.Windows.Forms.Button btn_830_to_430;

		// Token: 0x04000673 RID: 1651
		private global::System.Windows.Forms.Button btn_clear;

		// Token: 0x04000674 RID: 1652
		private global::System.Windows.Forms.Label lbl_title;

		// Token: 0x04000675 RID: 1653
		private global::System.ComponentModel.Container components = null;
	}
}
