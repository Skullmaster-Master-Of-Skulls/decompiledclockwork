using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox
{
	// Token: 0x02000088 RID: 136
	public partial class SchoolYearChooserCtrl : UserControl
	{
		// Token: 0x0600056C RID: 1388 RVA: 0x0002D4E0 File Offset: 0x0002C4E0
		public SchoolYearChooserCtrl(DateScopes dateScopes)
		{
			this.InitializeComponent();
			this.dateScopes = dateScopes;
			if (dateScopes != null)
			{
				this.originalStartDate = dateScopes.startDate;
				this.originalEndDate = dateScopes.endDate;
			}
			else
			{
				this.originalStartDate = DateTime.Now;
				this.originalEndDate = DateTime.Now.AddYears(1);
			}
			this.UpdateDates();
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0002DA64 File Offset: 0x0002CA64
		public void UpdateDates()
		{
			if (this.dateScopes == null)
			{
				this.lbl_year.Text = "-";
			}
			else
			{
				this.lbl_year.Text = this.dateScopes.startDate.Year.ToString() + " - " + this.dateScopes.endDate.Year.ToString();
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0002DADC File Offset: 0x0002CADC
		private void btn_moveRight_Click(object sender, EventArgs e)
		{
			if (this.dateScopes != null)
			{
				this.dateScopes.startDate = this.dateScopes.startDate.AddYears(1);
				this.dateScopes.endDate = this.dateScopes.endDate.AddYears(1);
				this.UpdateDates();
			}
			else
			{
				this.lbl_year.Text = "-";
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0002DB50 File Offset: 0x0002CB50
		private void btn_moveLeft_Click(object sender, EventArgs e)
		{
			if (this.dateScopes != null)
			{
				this.dateScopes.startDate = this.dateScopes.startDate.AddYears(-1);
				this.dateScopes.endDate = this.dateScopes.endDate.AddYears(-1);
				this.UpdateDates();
			}
			else
			{
				this.lbl_year.Text = "-";
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0002DBC1 File Offset: 0x0002CBC1
		private void btn_now_Click(object sender, EventArgs e)
		{
			this.dateScopes.startDate = this.originalStartDate;
			this.dateScopes.endDate = this.originalEndDate;
			this.UpdateDates();
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0002DBF0 File Offset: 0x0002CBF0
		public DateScopes DateScopes
		{
			get
			{
				return this.dateScopes;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0002DC08 File Offset: 0x0002CC08
		public DateTime StartDate
		{
			get
			{
				DateTime dateTime;
				if (this.dateScopes == null)
				{
					dateTime = DateTime.MinValue;
				}
				else
				{
					dateTime = this.dateScopes.startDate;
				}
				return dateTime;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0002DC40 File Offset: 0x0002CC40
		public DateTime EndDate
		{
			get
			{
				DateTime dateTime;
				if (this.dateScopes == null)
				{
					dateTime = DateTime.MinValue;
				}
				else
				{
					dateTime = this.dateScopes.endDate;
				}
				return dateTime;
			}
		}

		// Token: 0x04000489 RID: 1161
		private DateScopes dateScopes = null;

		// Token: 0x0400048A RID: 1162
		private DateTime originalStartDate;

		// Token: 0x0400048B RID: 1163
		private DateTime originalEndDate;
	}
}
