using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox
{
	// Token: 0x020000D3 RID: 211
	public partial class SessionChooser2 : UserControl
	{
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0003F040 File Offset: 0x0003E040
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x0003F05D File Offset: 0x0003E05D
		public bool ShowAllSessionsVisible
		{
			get
			{
				return this.chk_allSessions.Visible;
			}
			set
			{
				this.chk_allSessions.Visible = value;
			}
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0003F070 File Offset: 0x0003E070
		public SessionChooser2()
		{
			this.InitializeComponent();
			this.sessions = new DataTable();
			this.dtpNowAdjusted = DateTime.Now;
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0003F0D4 File Offset: 0x0003E0D4
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x0003F0F1 File Offset: 0x0003E0F1
		public bool AllSessionsEnabled
		{
			get
			{
				return this.chk_allSessions.Visible;
			}
			set
			{
				this.chk_allSessions.Visible = value;
			}
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0003F104 File Offset: 0x0003E104
		public void Init(DataTable sessions, DateTime dtpNowAdjusted, bool allowedToChangeDefaultForEveryone)
		{
			this.sessions = sessions;
			this.dtpNowAdjusted = dtpNowAdjusted;
			this.SetSession(dtpNowAdjusted, true);
			if (allowedToChangeDefaultForEveryone)
			{
				this.lbl_spacer.Visible = true;
				this.btn_changeDefaultForEveryone.Visible = true;
			}
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0003F150 File Offset: 0x0003E150
		public void SetTermForSession(string sessionTerm)
		{
			if (!string.IsNullOrEmpty(sessionTerm))
			{
				this.lbl_sessionCaption.Text = char.ToUpper(sessionTerm[0]) + sessionTerm.Substring(1);
				this.chk_allSessions.Text = string.Format("All {0}s", sessionTerm);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600080C RID: 2060 RVA: 0x0003F93C File Offset: 0x0003E93C
		// (remove) Token: 0x0600080D RID: 2061 RVA: 0x0003F978 File Offset: 0x0003E978
		public event SessionChooser2.SessionMoved MoveBack = null;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600080E RID: 2062 RVA: 0x0003F9B4 File Offset: 0x0003E9B4
		// (remove) Token: 0x0600080F RID: 2063 RVA: 0x0003F9F0 File Offset: 0x0003E9F0
		public event SessionChooser2.SessionMoved MoveForward = null;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000810 RID: 2064 RVA: 0x0003FA2C File Offset: 0x0003EA2C
		// (remove) Token: 0x06000811 RID: 2065 RVA: 0x0003FA68 File Offset: 0x0003EA68
		public event SessionChooser2.SessionMoved MoveNow = null;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000812 RID: 2066 RVA: 0x0003FAA4 File Offset: 0x0003EAA4
		// (remove) Token: 0x06000813 RID: 2067 RVA: 0x0003FAE0 File Offset: 0x0003EAE0
		public event SessionChooser2.SessionMoved AllSessionsCheckedChanged = null;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000814 RID: 2068 RVA: 0x0003FB1C File Offset: 0x0003EB1C
		// (remove) Token: 0x06000815 RID: 2069 RVA: 0x0003FB58 File Offset: 0x0003EB58
		public event SessionChooser2.SessionMoved DtpNowAdjustedChanged = null;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000816 RID: 2070 RVA: 0x0003FB94 File Offset: 0x0003EB94
		// (remove) Token: 0x06000817 RID: 2071 RVA: 0x0003FBD0 File Offset: 0x0003EBD0
		public event EventHandler SetAsDefaultForEveryone = null;

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0003FC0C File Offset: 0x0003EC0C
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x0003FC24 File Offset: 0x0003EC24
		public DateTime DtpNowAdjusted
		{
			get
			{
				return this.dtpNowAdjusted;
			}
			set
			{
				this.dtpNowAdjusted = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0003FC30 File Offset: 0x0003EC30
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x0003FC48 File Offset: 0x0003EC48
		public DataTable Sessions
		{
			get
			{
				return this.sessions;
			}
			set
			{
				this.sessions = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x0003FC54 File Offset: 0x0003EC54
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x0003FC71 File Offset: 0x0003EC71
		public bool AllSessionsChecked
		{
			get
			{
				return this.chk_allSessions.Checked;
			}
			set
			{
				this.chk_allSessions.Checked = value;
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0003FC84 File Offset: 0x0003EC84
		public void SetSession(DateTime newNowAdjusted, bool isInitial)
		{
			DateTime dateTime = this.dtpNowAdjusted;
			this.dtpNowAdjusted = newNowAdjusted;
			object[] startEndSessionDates = SessionChooser2.GetStartEndSessionDates(this.sessions, this.dtpNowAdjusted);
			this.lbl_session.Tag = startEndSessionDates;
			DateTime dateTime2 = (DateTime)startEndSessionDates[0];
			this.dtpNowAdjusted = dateTime2;
			if (startEndSessionDates[2] != null)
			{
				DataRow dataRow = (DataRow)startEndSessionDates[2];
				this.lbl_session.Text = (string)dataRow[1] + " " + dateTime2.Year.ToString();
			}
			else
			{
				this.lbl_session.Text = "Unknown " + dateTime2.Year.ToString();
			}
			if (!isInitial)
			{
				this.FireDtpNowAdjustedChanged(new SessionEventArgs(this.dtpNowAdjusted, this.dtpNowAdjusted));
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0003FD64 File Offset: 0x0003ED64
		private void FireSetAsDefaultForEveryone()
		{
			if (this.SetAsDefaultForEveryone != null)
			{
				this.SetAsDefaultForEveryone(this, new EventArgs());
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0003FD94 File Offset: 0x0003ED94
		private void FireDtpNowAdjustedChanged(SessionEventArgs e)
		{
			if (this.DtpNowAdjustedChanged != null)
			{
				this.DtpNowAdjustedChanged(this, e);
			}
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0003FDC0 File Offset: 0x0003EDC0
		private void FireMoveBack(SessionEventArgs e)
		{
			if (this.MoveBack != null)
			{
				this.MoveBack(this, e);
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0003FDEC File Offset: 0x0003EDEC
		private void FireMoveForward(SessionEventArgs e)
		{
			if (this.MoveForward != null)
			{
				this.MoveForward(this, e);
			}
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0003FE18 File Offset: 0x0003EE18
		private void FireMoveNow(SessionEventArgs e)
		{
			if (this.MoveNow != null)
			{
				this.MoveNow(this, e);
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0003FE44 File Offset: 0x0003EE44
		private void FireAllSessionsCheckedChanged(SessionEventArgs e)
		{
			if (this.AllSessionsCheckedChanged != null)
			{
				this.AllSessionsCheckedChanged(this, e);
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0003FE70 File Offset: 0x0003EE70
		public static object[] GetStartEndSessionDates(DataTable sessions, DateTime nowAdjusted)
		{
			int month = nowAdjusted.Month;
			int day = nowAdjusted.Day;
			int year = nowAdjusted.Year;
			DateTime dateTime = nowAdjusted;
			DateTime dateTime2 = nowAdjusted;
			DataRow dataRow = null;
			foreach (object obj in sessions.Rows)
			{
				DataRow dataRow2 = (DataRow)obj;
				int num = (int)dataRow2[2];
				int num2 = (int)dataRow2[4];
				int num3 = (int)dataRow2[3];
				int num4 = (int)dataRow2[5];
				if (num2 < num)
				{
					if (month >= num && day >= num3)
					{
						dateTime = new DateTime(year, num, num3, 0, 0, 0);
						dateTime2 = new DateTime(year + 1, num2, num4, 23, 59, 59);
						dataRow = dataRow2;
						break;
					}
					if (month <= num2 && day <= num4)
					{
						dateTime = new DateTime(year - 1, num, num3, 0, 0, 0);
						dateTime2 = new DateTime(year, num2, num4, 23, 59, 59);
						dataRow = dataRow2;
						break;
					}
				}
				else
				{
					DateTime dateTime3 = new DateTime(2000, month, day);
					DateTime dateTime4 = new DateTime(2000, num, num3);
					DateTime dateTime5 = new DateTime(2000, num2, num4);
					if (dateTime3 >= dateTime4 && dateTime3 <= dateTime5)
					{
						dateTime = new DateTime(year, num, num3, 0, 0, 0);
						dateTime2 = new DateTime(year, num2, num4, 23, 59, 59);
						dataRow = dataRow2;
						break;
					}
				}
			}
			return new object[] { dateTime, dateTime2, dataRow };
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00040084 File Offset: 0x0003F084
		private void btn_now_Click(object sender, EventArgs e)
		{
			DateTime dateTime = this.dtpNowAdjusted;
			this.SetSession(DateTime.Now, false);
			this.FireMoveNow(new SessionEventArgs(dateTime, this.dtpNowAdjusted));
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x000400BC File Offset: 0x0003F0BC
		private void btn_sessionForward_Click(object sender, EventArgs e)
		{
			if (this.lbl_session.Tag != null)
			{
				DateTime dateTime = this.dtpNowAdjusted;
				object[] array = (object[])this.lbl_session.Tag;
				DataRow dataRow = (DataRow)array[2];
				this.dtpNowAdjusted = ((DateTime)array[1]).AddDays(1.0);
				this.SetSession(this.dtpNowAdjusted, false);
				this.FireMoveForward(new SessionEventArgs(dateTime, this.dtpNowAdjusted));
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00040144 File Offset: 0x0003F144
		private void btn_sessionBack_Click(object sender, EventArgs e)
		{
			if (this.lbl_session.Tag != null)
			{
				DateTime dateTime = this.dtpNowAdjusted;
				object[] array = (object[])this.lbl_session.Tag;
				DataRow dataRow = (DataRow)array[2];
				this.dtpNowAdjusted = ((DateTime)array[0]).AddDays(-1.0);
				this.SetSession(this.dtpNowAdjusted, false);
				this.FireMoveBack(new SessionEventArgs(dateTime, this.dtpNowAdjusted));
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x000401CC File Offset: 0x0003F1CC
		public DateTime[] GetCurrentSessionDates()
		{
			DateTime[] array2;
			if (this.lbl_session.Tag != null)
			{
				object[] array = (object[])this.lbl_session.Tag;
				array2 = new DateTime[]
				{
					(DateTime)array[0],
					(DateTime)array[1]
				};
			}
			else
			{
				array2 = new DateTime[] { this.dtpNowAdjusted, this.dtpNowAdjusted };
			}
			return array2;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00040264 File Offset: 0x0003F264
		public DateTime GetCurrentSessionStartDate()
		{
			DateTime[] currentSessionDates = this.GetCurrentSessionDates();
			return currentSessionDates[0];
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0004028C File Offset: 0x0003F28C
		public DateTime GetCurrentSessionEndDate()
		{
			DateTime[] currentSessionDates = this.GetCurrentSessionDates();
			return currentSessionDates[1];
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x000402B4 File Offset: 0x0003F2B4
		private void chk_allSessions_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.chk_allSessions.Checked;
			this.lbl_session.Enabled = flag;
			this.btn_now.Enabled = flag;
			this.btn_sessionBack.Enabled = flag;
			this.btn_sessionForward.Enabled = flag;
			this.FireAllSessionsCheckedChanged(new SessionEventArgs(this.dtpNowAdjusted, this.dtpNowAdjusted));
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0004031D File Offset: 0x0003F31D
		private void lbl_session_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00040320 File Offset: 0x0003F320
		private void btn_changeDefaultForEveryone_Click(object sender, EventArgs e)
		{
			this.FireSetAsDefaultForEveryone();
		}

		// Token: 0x04000615 RID: 1557
		private DateTime dtpNowAdjusted;

		// Token: 0x04000618 RID: 1560
		private DataTable sessions;

		// Token: 0x020000D4 RID: 212
		// (Invoke) Token: 0x06000830 RID: 2096
		public delegate void SessionMoved(object sender, SessionEventArgs e);
	}
}
