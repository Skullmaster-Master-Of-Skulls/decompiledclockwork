using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AutoComboBox.HelperForms;
using AutoComboBox.Properties;
using TechnoPro.ClockWorkServer.Contracts.DTO.LookupCourses;
using TechnoPro.ClockWorkServer.Contracts.DTO.MiscTableSettings;
using TechnoPro.Common.UI.ClientManager.ClientCaching.cs;
using TechnoPro.Common.UI.ClientManager.WinForms.Core.Impl.LookupCourses;
using TechnoPro.Common.UI.ClientManager.WinForms.Core.Impl.MiscTableSettings;
using TechnoPro.Common.UI.ClientManager.WinForms.Core.LookupCourses;
using TechnoPro.Common.UI.ClientManager.WinForms.Core.Settings;

namespace AutoComboBox.MyControls
{
	// Token: 0x02000065 RID: 101
	public partial class MyDateTimePickerForAccommodationsExpiry : UserControl, MyDynamicControl
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0001C8BC File Offset: 0x0001B8BC
		// (set) Token: 0x06000388 RID: 904 RVA: 0x0001C8D9 File Offset: 0x0001B8D9
		public DateTime Value
		{
			get
			{
				return this.dtp.Value;
			}
			set
			{
				this.dtp.Value = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0001C8EC File Offset: 0x0001B8EC
		// (set) Token: 0x0600038A RID: 906 RVA: 0x0001C909 File Offset: 0x0001B909
		public string Title
		{
			get
			{
				return this.label1.Text;
			}
			set
			{
				this.label1.Text = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0001C91C File Offset: 0x0001B91C
		// (set) Token: 0x0600038C RID: 908 RVA: 0x0001C939 File Offset: 0x0001B939
		public DateTimePickerFormat Format
		{
			get
			{
				return this.dtp.Format;
			}
			set
			{
				this.dtp.Format = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0001C94C File Offset: 0x0001B94C
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0001C969 File Offset: 0x0001B969
		public string CustomFormat
		{
			get
			{
				return this.dtp.CustomFormat;
			}
			set
			{
				this.dtp.CustomFormat = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0001C97C File Offset: 0x0001B97C
		public MyDateTimePicker Dtp
		{
			get
			{
				return this.dtp;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0001C994 File Offset: 0x0001B994
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0001C9AC File Offset: 0x0001B9AC
		public DateDefaultValue DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
			set
			{
				this.defaultValue = value;
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001C9B6 File Offset: 0x0001B9B6
		public MyDateTimePickerForAccommodationsExpiry()
		{
			this.InitializeComponent();
			this.defaultValue = DateDefaultValue.empty;
			this.dtp.Value = DateTime.MinValue;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001C9E8 File Offset: 0x0001B9E8
		string MyDynamicControl.ToString()
		{
			string text;
			if (this.FilledIn)
			{
				text = this.dtp.Value.ToString("yyyy-MM-dd");
			}
			else
			{
				text = "";
			}
			return text;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001CA27 File Offset: 0x0001BA27
		void MyDynamicControl.Refresh()
		{
			this.Refresh();
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000395 RID: 917 RVA: 0x0001CA34 File Offset: 0x0001BA34
		public bool FilledIn
		{
			get
			{
				return this.dtp.Value != DateTime.MinValue;
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001CA5C File Offset: 0x0001BA5C
		public void FromString(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				DateTime dateTime;
				if (DateTime.TryParse(s, out dateTime))
				{
					this.dtp.Value = dateTime;
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0001CA94 File Offset: 0x0001BA94
		public object ReportObject
		{
			get
			{
				object obj;
				if (!this.FilledIn)
				{
					obj = null;
				}
				else
				{
					obj = this.dtp.Value;
				}
				return obj;
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001CAC4 File Offset: 0x0001BAC4
		private void btn_setEndOfCurrentSchoolYear_Click(object sender, EventArgs e)
		{
			this.dtp.Value = this.GetEndOfCurrentTerm();
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001CAD9 File Offset: 0x0001BAD9
		private void btn_setEndOfSchoolYear_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001CADC File Offset: 0x0001BADC
		private DateTime GetEndOfCurrentTerm()
		{
			ISessionClientManager sessionClientManager = new SessionClientManager();
			SessionDTO currentSession = sessionClientManager.GetCurrentSession();
			return currentSession.EndDate;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0001CB04 File Offset: 0x0001BB04
		private DateTime GetEndOfCurrentSchoolYear()
		{
			ISessionClientManager sessionClientManager = new SessionClientManager();
			SessionDTO sessionDTO = sessionClientManager.GetCurrentSession().Clone();
			DateTime now = DateTime.Now;
			for (int i = 0; i < 5; i++)
			{
				DateTime dateTime = new DateTime(now.Year, 2, 1);
				if (sessionDTO.StartDate <= dateTime)
				{
					return sessionDTO.EndDate;
				}
				sessionDTO = sessionClientManager.AddSession(sessionDTO, 1);
			}
			return sessionDTO.EndDate;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0001CB84 File Offset: 0x0001BB84
		public void ClearDate()
		{
			this.dtp.Value = DateTime.MinValue;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001CB98 File Offset: 0x0001BB98
		public void SetDateToEndOfCurrentTerm()
		{
			this.dtp.Value = this.GetEndOfCurrentTerm();
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001CBAD File Offset: 0x0001BBAD
		public void SetDateToEndOfCurrentYear()
		{
			this.dtp.Value = this.GetEndOfCurrentSchoolYear();
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001CBC4 File Offset: 0x0001BBC4
		private void btn_userPresetDate_Click(object sender, EventArgs e)
		{
			IList<DateTime> presetDates = this.GetPresetDates();
			if (presetDates.Count < 1)
			{
				DialogResult dialogResult = MessageBox.Show("There are no preset dates currently stored. Would you like to add a new preset date now?", "No preset dates available", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Yes)
				{
					this.EditPresetDates();
				}
			}
			else
			{
				this.FillPresetDatesContextMenu(presetDates);
				this.cms_presetDates.Show(this.btn_userPresetDate, this.btn_userPresetDate.PointToClient(Cursor.Position));
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001CC3C File Offset: 0x0001BC3C
		private void EditPresetDates()
		{
			FrmAccommodationExpiryPresetDatesEdit frmAccommodationExpiryPresetDatesEdit = new FrmAccommodationExpiryPresetDatesEdit();
			frmAccommodationExpiryPresetDatesEdit.Init(this.GetPresetDates());
			DialogResult dialogResult = frmAccommodationExpiryPresetDatesEdit.ShowDialog(base.TopLevelControl);
			if (dialogResult == DialogResult.OK)
			{
				IList<DateTime> selectedDates = frmAccommodationExpiryPresetDatesEdit.SelectedDates;
				this.SavePresetDates(selectedDates);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001CC84 File Offset: 0x0001BC84
		private IList<DateTime> GetPresetDates()
		{
			IMiscTableSettingsClientManagers miscTableSettingsClientManagers = new MiscTableSettingsClientManagers();
			LoadMiscSettingValueResp loadMiscSettingValueResp = miscTableSettingsClientManagers.LoadMiscSettingValue(new LoadMiscSettingValueReq
			{
				Code = 1256,
				WhoAmI = ClientCache.CurrentInstance.whoAmIId
			});
			string text = loadMiscSettingValueResp.Value ?? "";
			return this.ParsePresetDatesFromString(text);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0001CD00 File Offset: 0x0001BD00
		private void SavePresetDates(IList<DateTime> presetDates)
		{
			IMiscTableSettingsClientManagers miscTableSettingsClientManagers = new MiscTableSettingsClientManagers();
			IMiscTableSettingsClientManagers miscTableSettingsClientManagers2 = miscTableSettingsClientManagers;
			SaveMiscSettingValueReq saveMiscSettingValueReq = new SaveMiscSettingValueReq();
			saveMiscSettingValueReq.Code = 1256;
			saveMiscSettingValueReq.WhoAmI = ClientCache.CurrentInstance.whoAmIId;
			saveMiscSettingValueReq.Value = string.Join("`", presetDates.ToList<DateTime>().ConvertAll<string>((DateTime g) => g.ToString("yyyy-MM-dd")).ToArray());
			miscTableSettingsClientManagers2.SaveMiscSettingValue(saveMiscSettingValueReq);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001CDAC File Offset: 0x0001BDAC
		private void FillPresetDatesContextMenu(IList<DateTime> presetDates)
		{
			this.cms_presetDates.SuspendLayout();
			try
			{
				this.cms_presetDates.Items.Clear();
				foreach (DateTime dateTime in presetDates)
				{
					ToolStripMenuItem mi = new ToolStripMenuItem(dateTime.ToString("MMMM d, yyyy"));
					mi.Tag = dateTime;
					mi.Click += delegate(object sender, EventArgs e)
					{
						this.dtp.Value = (DateTime)mi.Tag;
					};
					this.cms_presetDates.Items.Add(mi);
				}
			}
			finally
			{
				this.cms_presetDates.ResumeLayout();
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001CEB8 File Offset: 0x0001BEB8
		private IList<DateTime> ParsePresetDatesFromString(string presetDatesStr)
		{
			string[] array = presetDatesStr.Split(new char[] { '`' }, StringSplitOptions.RemoveEmptyEntries);
			List<DateTime> list = new List<DateTime>();
			DateTime now = DateTime.Now;
			int year = now.Year;
			foreach (string text in array)
			{
				DateTime dateTime;
				if (DateTime.TryParse(text, out dateTime))
				{
					DateTime dateTime2 = new DateTime(year, dateTime.Month, dateTime.Day);
					if (dateTime2 < now)
					{
						dateTime2 = new DateTime(year + 1, dateTime.Month, dateTime.Day);
					}
					list.Add(dateTime2);
				}
			}
			list.Sort((DateTime d1, DateTime d2) => d1.CompareTo(d2));
			return list;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001CFA4 File Offset: 0x0001BFA4
		private void btn_previousTerm_Click(object sender, EventArgs e)
		{
			ISessionClientManager sessionClientManager = new SessionClientManager();
			DateTime value = this.dtp.Value;
			SessionDTO sessionByDate = sessionClientManager.GetSessionByDate(value);
			SessionDTO sessionDTO = sessionClientManager.SubtractSession(sessionByDate, 1);
			this.dtp.Value = sessionDTO.EndDate;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001CFE8 File Offset: 0x0001BFE8
		private void btn_nextTerm_Click(object sender, EventArgs e)
		{
			ISessionClientManager sessionClientManager = new SessionClientManager();
			DateTime value = this.dtp.Value;
			SessionDTO sessionByDate = sessionClientManager.GetSessionByDate(value);
			SessionDTO sessionDTO = sessionClientManager.AddSession(sessionByDate, 1);
			this.dtp.Value = sessionDTO.EndDate;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001D02B File Offset: 0x0001C02B
		private void btn_editPresetDates_Click(object sender, EventArgs e)
		{
			this.EditPresetDates();
		}

		// Token: 0x0400036D RID: 877
		private DateDefaultValue defaultValue;
	}
}
