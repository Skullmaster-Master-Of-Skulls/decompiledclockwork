using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox.MyControls
{
	// Token: 0x02000038 RID: 56
	public partial class MyDateTimePickerAcc : UserControl, MyDynamicControl
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x00011498 File Offset: 0x00010498
		public MyDateTimePickerAcc()
		{
			this.InitializeComponent();
			this.Date = DateTime.Now;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0001155C File Offset: 0x0001055C
		public object ReportObject
		{
			get
			{
				object obj;
				if (this.Date == DateTime.MinValue)
				{
					obj = null;
				}
				else
				{
					obj = this.Date;
				}
				return obj;
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00011594 File Offset: 0x00010594
		public new string ToString()
		{
			string text;
			if (this.Date != DateTime.MinValue)
			{
				text = this.Date.ToString("yyyy-MM-dd");
			}
			else
			{
				text = "";
			}
			return text;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000115DC File Offset: 0x000105DC
		public void FromString(string s)
		{
			if (s.Length > 0)
			{
				try
				{
					this.Date = DateTime.Parse(s);
				}
				catch
				{
				}
			}
			this.Date = DateTime.MinValue;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00011630 File Offset: 0x00010630
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0001164C File Offset: 0x0001064C
		public DateTime Date
		{
			get
			{
				int num;
				return this.ParseOnscreen(out num);
			}
			set
			{
				this.txt_day.Text = value.ToString(this.displayFormatDay);
				this.txt_month.Text = value.ToString(this.displayFormatMonth);
				this.txt_year.Text = value.ToString(this.disaplyFormatYear);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000116A8 File Offset: 0x000106A8
		private int GetYearOnScreen(out int err)
		{
			int num = 0;
			string text = this.OnlyKeepDigits(this.txt_year.Text);
			int num2;
			if (text.Length < 1)
			{
				num2 = DateTime.Now.Year;
				num = 4;
			}
			else
			{
				num2 = int.Parse(text);
			}
			if (num2 < 50)
			{
				num2 += 2000;
			}
			else if (num2 < 100)
			{
				num2 += 1900;
			}
			err = num;
			return num2;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00011730 File Offset: 0x00010730
		private DateTime ParseOnscreen(out int encounteredError)
		{
			int num = 0;
			int num2;
			int yearOnScreen = this.GetYearOnScreen(out num2);
			num += num2;
			int num3;
			int monthOnScreen = this.GetMonthOnScreen(out num3);
			num += num3;
			string text = this.OnlyKeepDigits(this.txt_day.Text);
			int num4;
			if (text.Length > 0)
			{
				num4 = int.Parse(text);
			}
			else
			{
				num4 = DateTime.Now.Day;
				num++;
			}
			DateTime dateTime;
			try
			{
				int num5 = DateTime.DaysInMonth(yearOnScreen, monthOnScreen);
				if (num4 < 1)
				{
					num++;
					num4 = 1;
				}
				else if (num4 > num5)
				{
					num4 = num5;
					num++;
				}
				encounteredError = num;
				dateTime = new DateTime(yearOnScreen, monthOnScreen, num4);
			}
			catch
			{
				num += 8;
				encounteredError = num;
				dateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
			}
			return dateTime;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00011844 File Offset: 0x00010844
		public bool FilledIn
		{
			get
			{
				return this.Date != DateTime.MinValue;
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00011868 File Offset: 0x00010868
		private int GetMonthOnScreen(out int err)
		{
			int num = 0;
			string text = this.txt_month.Text.Trim();
			string text2 = this.OnlyKeepDigits(text);
			int num2;
			if (text2.Length > 0)
			{
				num2 = int.Parse(text2);
			}
			else if (text.Length > 0)
			{
				text = text.ToLower();
				int num3 = Array.IndexOf<string>(this.months, text);
				if (num3 >= 0)
				{
					num2 = num3 + 1;
				}
				else
				{
					num2 = 0;
					for (int i = 0; i < this.months.Length; i++)
					{
						if (this.months[i].IndexOf(text) == 0)
						{
							num2 = i + 1;
							break;
						}
					}
					if (num2 <= 0)
					{
						num2 = DateTime.Now.Month;
						num += 2;
					}
				}
			}
			else
			{
				num2 = DateTime.Now.Month;
				num += 2;
			}
			err = num;
			return num2;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00011978 File Offset: 0x00010978
		private string OnlyKeepDigits(string s)
		{
			string text = "";
			foreach (char c in s)
			{
				if (char.IsDigit(c))
				{
					text += c;
				}
			}
			return text;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000119D8 File Offset: 0x000109D8
		private void txt_day_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '.' || e.KeyChar == '/' || e.KeyChar == '-')
			{
				base.ActiveControl = this.txt_month;
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00011A1C File Offset: 0x00010A1C
		private void txt_month_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '.' || e.KeyChar == '/' || e.KeyChar == '-')
			{
				base.ActiveControl = this.txt_year;
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00011A60 File Offset: 0x00010A60
		private void txt_year_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '.' || e.KeyChar == '/' || e.KeyChar == '-')
			{
				base.ActiveControl = this.txt_day;
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00011AA4 File Offset: 0x00010AA4
		private void txt_day_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Right)
			{
				base.ActiveControl = this.txt_month;
			}
			else if (e.KeyCode == Keys.Left)
			{
				base.ActiveControl = this.txt_year;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00011AF0 File Offset: 0x00010AF0
		private void txt_month_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Right)
			{
				base.ActiveControl = this.txt_year;
			}
			else if (e.KeyCode == Keys.Left)
			{
				base.ActiveControl = this.txt_day;
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00011B3C File Offset: 0x00010B3C
		private void txt_year_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Right)
			{
				base.ActiveControl = this.txt_day;
			}
			else if (e.KeyCode == Keys.Left)
			{
				base.ActiveControl = this.txt_month;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00011B88 File Offset: 0x00010B88
		private void MyDateTimePickerAcc_Validating(object sender, CancelEventArgs e)
		{
			int num;
			DateTime dateTime = this.ParseOnscreen(out num);
			if (num > 0)
			{
				string text = "";
				if (num % 1 == 1)
				{
					text = "day";
				}
				if (num % 2 == 2)
				{
					if (text.Length > 0)
					{
						text += ", ";
					}
					text += "month";
				}
				if (num % 4 == 4)
				{
					if (text.Length > 0)
					{
						text += ", ";
					}
					text += "year";
				}
				if (num % 8 == 8)
				{
					if (text.Length > 0)
					{
						text += ", ";
					}
					text += "unknown";
				}
				MessageBox.Show(string.Concat(new string[]
				{
					"There was a problem with the date you entered: ",
					text,
					".  The date has been corrected to: ",
					dateTime.ToString("MMMM dd, yyyy"),
					".  If this is not correct please use Shift-Tab to go back and change the date value to the desired date."
				}), "Date error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00011CBC File Offset: 0x00010CBC
		private void txt_month_Leave(object sender, EventArgs e)
		{
			int num;
			int monthOnScreen = this.GetMonthOnScreen(out num);
			DateTime dateTime = new DateTime(DateTime.Now.Year, monthOnScreen, 1);
			this.txt_month.Text = dateTime.ToString(this.displayFormatMonth);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00011D04 File Offset: 0x00010D04
		private void txt_day_Leave(object sender, EventArgs e)
		{
			string text = this.OnlyKeepDigits(this.txt_day.Text);
			if (text.Length < 1)
			{
				text = "1";
			}
			int num = int.Parse(text);
			if (num < 1)
			{
				num = 1;
			}
			else if (num > 31)
			{
				num = 31;
			}
			DateTime dateTime = new DateTime(DateTime.Now.Year, 12, num);
			this.txt_day.Text = dateTime.ToString(this.displayFormatDay);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00011D98 File Offset: 0x00010D98
		private void txt_year_Leave(object sender, EventArgs e)
		{
			int num;
			int yearOnScreen = this.GetYearOnScreen(out num);
			DateTime now = DateTime.Now;
			DateTime dateTime;
			try
			{
				dateTime = new DateTime(yearOnScreen, 1, 1);
			}
			catch
			{
				dateTime = DateTime.Now;
			}
			this.txt_year.Text = dateTime.ToString(this.disaplyFormatYear);
		}

		// Token: 0x040001CB RID: 459
		private string displayFormatMonth = "MMMM";

		// Token: 0x040001CC RID: 460
		private string displayFormatDay = "dd";

		// Token: 0x040001CD RID: 461
		private string disaplyFormatYear = "yyyy";

		// Token: 0x040001CE RID: 462
		private string[] months = new string[]
		{
			"january", "february", "march", "april", "may", "june", "july", "august", "september", "october",
			"november", "december"
		};
	}
}
