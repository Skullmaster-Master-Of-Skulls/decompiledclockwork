using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox
{
	// Token: 0x020000AD RID: 173
	public partial class DateScopePicker : UserControl
	{
		// Token: 0x06000674 RID: 1652 RVA: 0x00033C44 File Offset: 0x00032C44
		public DateScopePicker(DateScopes _DateScopes)
		{
			this.InitializeComponent();
			this.dateScopes = _DateScopes;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00034188 File Offset: 0x00033188
		private void DateScopePicker_Load(object sender, EventArgs e)
		{
			if (this.dateScopes != null)
			{
				if (this.dateScopes.Count() > 1)
				{
					this.cmb_availableDateRanges.Visible = true;
					this.lbl_availableDateRange.Visible = false;
					foreach (DateScope dateScope in this.dateScopes.dateScopes)
					{
						this.cmb_availableDateRanges.Items.Add(dateScope);
					}
					this.cmb_availableDateRanges.SelectedItem = this.dateScopes.dateScope;
				}
				else if (this.dateScopes.Count() > 1)
				{
					this.lbl_availableDateRange.Text = this.dateScopes.dateScopes[0].description;
				}
			}
			this.DateScopeChanged();
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0003426C File Offset: 0x0003326C
		private void DateScopeChanged()
		{
			if (this.dateScopes.dateScope != null)
			{
				if (this.dateScopes.startDate.Year == this.dateScopes.endDate.Year)
				{
					this.lbl_yearRange.Text = this.dateScopes.startDate.ToString("yyyy");
				}
				else
				{
					this.lbl_yearRange.Text = this.dateScopes.startDate.ToString("yyyy") + " - " + this.dateScopes.endDate.ToString("yyyy");
				}
			}
			else
			{
				this.lbl_yearRange.Text = "";
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00034334 File Offset: 0x00033334
		private void btn_now_Click(object sender, EventArgs e)
		{
			this.dateScopes.SetScope(DateTime.Now);
			this.DateScopeChanged();
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0003434F File Offset: 0x0003334F
		private void btn_yearUp_Click(object sender, EventArgs e)
		{
			this.dateScopes.MoveScope(1);
			this.DateScopeChanged();
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00034366 File Offset: 0x00033366
		private void btn_yearDown_Click(object sender, EventArgs e)
		{
			this.dateScopes.MoveScope(-1);
			this.DateScopeChanged();
		}

		// Token: 0x0400050E RID: 1294
		public const int COLS_dateRangeID = 0;

		// Token: 0x0400050F RID: 1295
		public const int COLS_description = 1;

		// Token: 0x04000510 RID: 1296
		public const int COLS_startMonth = 2;

		// Token: 0x04000511 RID: 1297
		public const int COLS_endMonth = 3;

		// Token: 0x04000512 RID: 1298
		public const int COLS_numYearsBetween = 4;

		// Token: 0x04000513 RID: 1299
		public const int COLS_useCode = 5;

		// Token: 0x04000514 RID: 1300
		public const int COLS_startDay = 6;

		// Token: 0x04000515 RID: 1301
		public const int COLS_endDay = 7;

		// Token: 0x0400051D RID: 1309
		private DateScopes dateScopes;
	}
}
