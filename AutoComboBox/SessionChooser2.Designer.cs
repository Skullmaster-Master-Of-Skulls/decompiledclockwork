namespace AutoComboBox
{
	// Token: 0x020000D3 RID: 211
	public partial class SessionChooser2 : global::System.Windows.Forms.UserControl
	{
		// Token: 0x0600080A RID: 2058 RVA: 0x0003F1AC File Offset: 0x0003E1AC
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

		// Token: 0x0600080B RID: 2059 RVA: 0x0003F1E8 File Offset: 0x0003E1E8
		private void InitializeComponent()
		{
			this.btn_sessionForward = new global::System.Windows.Forms.Button();
			this.btn_now = new global::System.Windows.Forms.Button();
			this.btn_sessionBack = new global::System.Windows.Forms.Button();
			this.lbl_session = new global::System.Windows.Forms.Label();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.lbl_sessionCaption = new global::System.Windows.Forms.Label();
			this.chk_allSessions = new global::System.Windows.Forms.CheckBox();
			this.btn_changeDefaultForEveryone = new global::System.Windows.Forms.Button();
			this.lbl_spacer = new global::System.Windows.Forms.Label();
			this.panel3.SuspendLayout();
			base.SuspendLayout();
			this.btn_sessionForward.AccessibleDescription = "Next session";
			this.btn_sessionForward.AccessibleName = "Next session";
			this.btn_sessionForward.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_sessionForward.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btn_sessionForward.Font = new global::System.Drawing.Font("Marlett", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 2);
			this.btn_sessionForward.Location = new global::System.Drawing.Point(321, 15);
			this.btn_sessionForward.Name = "btn_sessionForward";
			this.btn_sessionForward.Size = new global::System.Drawing.Size(30, 27);
			this.btn_sessionForward.TabIndex = 47;
			this.btn_sessionForward.Text = "4";
			this.btn_sessionForward.Click += new global::System.EventHandler(this.btn_sessionForward_Click);
			this.btn_now.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_now.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btn_now.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btn_now.Location = new global::System.Drawing.Point(279, 15);
			this.btn_now.Name = "btn_now";
			this.btn_now.Size = new global::System.Drawing.Size(42, 27);
			this.btn_now.TabIndex = 48;
			this.btn_now.Text = "No&w";
			this.btn_now.Click += new global::System.EventHandler(this.btn_now_Click);
			this.btn_sessionBack.AccessibleDescription = "Previous session";
			this.btn_sessionBack.AccessibleName = "Previous session";
			this.btn_sessionBack.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_sessionBack.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btn_sessionBack.Font = new global::System.Drawing.Font("Marlett", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 2);
			this.btn_sessionBack.Location = new global::System.Drawing.Point(249, 15);
			this.btn_sessionBack.Name = "btn_sessionBack";
			this.btn_sessionBack.Size = new global::System.Drawing.Size(30, 27);
			this.btn_sessionBack.TabIndex = 46;
			this.btn_sessionBack.Text = "3";
			this.btn_sessionBack.Click += new global::System.EventHandler(this.btn_sessionBack_Click);
			this.lbl_session.BackColor = global::System.Drawing.SystemColors.Highlight;
			this.lbl_session.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.lbl_session.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lbl_session.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_session.ForeColor = global::System.Drawing.SystemColors.HighlightText;
			this.lbl_session.Location = new global::System.Drawing.Point(0, 15);
			this.lbl_session.Name = "lbl_session";
			this.lbl_session.Size = new global::System.Drawing.Size(249, 27);
			this.lbl_session.TabIndex = 45;
			this.lbl_session.Text = "Unknown";
			this.lbl_session.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lbl_session.Click += new global::System.EventHandler(this.lbl_session_Click);
			this.panel3.Controls.Add(this.lbl_sessionCaption);
			this.panel3.Controls.Add(this.chk_allSessions);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(351, 15);
			this.panel3.TabIndex = 44;
			this.lbl_sessionCaption.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lbl_sessionCaption.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_sessionCaption.Location = new global::System.Drawing.Point(0, 0);
			this.lbl_sessionCaption.Name = "lbl_sessionCaption";
			this.lbl_sessionCaption.Size = new global::System.Drawing.Size(263, 15);
			this.lbl_sessionCaption.TabIndex = 7;
			this.lbl_sessionCaption.Text = "Session:";
			this.lbl_sessionCaption.TextAlign = global::System.Drawing.ContentAlignment.BottomLeft;
			this.chk_allSessions.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.chk_allSessions.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chk_allSessions.Location = new global::System.Drawing.Point(263, 0);
			this.chk_allSessions.Name = "chk_allSessions";
			this.chk_allSessions.Size = new global::System.Drawing.Size(88, 15);
			this.chk_allSessions.TabIndex = 37;
			this.chk_allSessions.Text = "All Sessions";
			this.chk_allSessions.CheckedChanged += new global::System.EventHandler(this.chk_allSessions_CheckedChanged);
			this.btn_changeDefaultForEveryone.AccessibleDescription = "Set this as default for everyone";
			this.btn_changeDefaultForEveryone.AccessibleName = "Set this as default for everyone";
			this.btn_changeDefaultForEveryone.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_changeDefaultForEveryone.Location = new global::System.Drawing.Point(373, 0);
			this.btn_changeDefaultForEveryone.Name = "btn_changeDefaultForEveryone";
			this.btn_changeDefaultForEveryone.Size = new global::System.Drawing.Size(52, 42);
			this.btn_changeDefaultForEveryone.TabIndex = 49;
			this.btn_changeDefaultForEveryone.Text = "Set as default";
			this.btn_changeDefaultForEveryone.UseVisualStyleBackColor = true;
			this.btn_changeDefaultForEveryone.Visible = false;
			this.btn_changeDefaultForEveryone.Click += new global::System.EventHandler(this.btn_changeDefaultForEveryone_Click);
			this.lbl_spacer.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lbl_spacer.Location = new global::System.Drawing.Point(351, 0);
			this.lbl_spacer.Name = "lbl_spacer";
			this.lbl_spacer.Size = new global::System.Drawing.Size(22, 42);
			this.lbl_spacer.TabIndex = 50;
			this.lbl_spacer.Visible = false;
			base.Controls.Add(this.lbl_session);
			base.Controls.Add(this.btn_sessionBack);
			base.Controls.Add(this.btn_now);
			base.Controls.Add(this.btn_sessionForward);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.lbl_spacer);
			base.Controls.Add(this.btn_changeDefaultForEveryone);
			this.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Name = "SessionChooser2";
			base.Size = new global::System.Drawing.Size(425, 42);
			this.panel3.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000607 RID: 1543
		private global::System.ComponentModel.Container components = null;

		// Token: 0x04000608 RID: 1544
		private global::System.Windows.Forms.Button btn_sessionForward;

		// Token: 0x04000609 RID: 1545
		private global::System.Windows.Forms.Button btn_now;

		// Token: 0x0400060A RID: 1546
		private global::System.Windows.Forms.Button btn_sessionBack;

		// Token: 0x0400060B RID: 1547
		private global::System.Windows.Forms.Label lbl_session;

		// Token: 0x0400060C RID: 1548
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x0400060D RID: 1549
		private global::System.Windows.Forms.CheckBox chk_allSessions;

		// Token: 0x0400060E RID: 1550
		private global::System.Windows.Forms.Label lbl_sessionCaption;

		// Token: 0x04000616 RID: 1558
		private global::System.Windows.Forms.Button btn_changeDefaultForEveryone;

		// Token: 0x04000617 RID: 1559
		private global::System.Windows.Forms.Label lbl_spacer;
	}
}
