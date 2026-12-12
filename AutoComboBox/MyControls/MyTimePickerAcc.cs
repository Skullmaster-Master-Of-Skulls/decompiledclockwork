using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox.MyControls
{
	// Token: 0x0200008A RID: 138
	public partial class MyTimePickerAcc : UserControl
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x0002E8A3 File Offset: 0x0002D8A3
		public MyTimePickerAcc()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0002E8BC File Offset: 0x0002D8BC
		private void txt_year_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == 'a' || e.KeyChar == 'A')
			{
				this.txt_ampm.Text = "AM";
			}
			else if (e.KeyChar == 'p' || e.KeyChar == 'P')
			{
				this.txt_ampm.Text = "PM";
			}
			e.Handled = true;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0002E938 File Offset: 0x0002D938
		private void txt_hour_Leave(object sender, EventArgs e)
		{
			int num;
			int hourOnscreen = this.GetHourOnscreen(out num);
			this.txt_hour.Text = hourOnscreen.ToString();
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0002E964 File Offset: 0x0002D964
		private int GetHourOnscreen(out int err)
		{
			int num = 0;
			string text = this.OnlyKeepDigits(this.txt_hour.Text);
			int num2;
			if (text.Length > 0)
			{
				num2 = int.Parse(text);
			}
			else
			{
				num++;
				num2 = DateTime.Now.Hour;
			}
			if (num2 < 0)
			{
				num++;
				num2 = 0;
			}
			else if (num2 > 23)
			{
				num++;
				num2 = DateTime.Now.Hour;
			}
			if (num2 > 12)
			{
				num2 -= 12;
				num += 2;
			}
			err = num;
			return num2;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0002EA14 File Offset: 0x0002DA14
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

		// Token: 0x06000583 RID: 1411 RVA: 0x0002EA74 File Offset: 0x0002DA74
		private void txt_minute_Leave(object sender, EventArgs e)
		{
			int num;
			int minuteOnscreen = this.GetMinuteOnscreen(out num);
			if (minuteOnscreen < 10)
			{
				this.txt_minute.Text = "0" + minuteOnscreen.ToString();
			}
			else
			{
				this.txt_minute.Text = minuteOnscreen.ToString();
			}
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0002EACC File Offset: 0x0002DACC
		private int GetMinuteOnscreen(out int err)
		{
			int num = 0;
			string text = this.OnlyKeepDigits(this.txt_minute.Text);
			int num2;
			if (text.Length > 0)
			{
				num2 = int.Parse(text);
			}
			else
			{
				num2 = 0;
				num = 1;
			}
			if (num2 < 0)
			{
				num2 = 0;
				num = 2;
			}
			else if (num2 >= 60)
			{
				num2 = 59;
				num = 3;
			}
			err = num;
			return num2;
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0002EB40 File Offset: 0x0002DB40
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0002EBB8 File Offset: 0x0002DBB8
		public DateTime Time
		{
			get
			{
				int num2;
				int num = this.GetHourOnscreen(out num2);
				if (this.txt_ampm.Text.CompareTo("PM") == 0 && num < 12)
				{
					num += 12;
				}
				int minuteOnscreen = this.GetMinuteOnscreen(out num2);
				DateTime now = DateTime.Now;
				return new DateTime(now.Year, now.Month, now.Day, num, minuteOnscreen, 0);
			}
			set
			{
				int num = value.Hour;
				int minute = value.Minute;
				if (num == 12)
				{
					this.txt_ampm.Text = "PM";
				}
				else if (num > 12)
				{
					this.txt_ampm.Text = "PM";
					num -= 12;
				}
				else
				{
					this.txt_ampm.Text = "AM";
				}
				this.txt_hour.Text = num.ToString();
				this.txt_minute.Text = ((minute < 10) ? ("0" + minute.ToString()) : minute.ToString());
			}
		}
	}
}
