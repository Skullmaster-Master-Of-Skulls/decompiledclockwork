using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DynamicScreens.Properties;
using EncryptionClassLibrary;
using TechnoPro.Common.UI.WinForms.CoreComponents.Controls.Grid;
using UnivOleDb;

namespace DynamicScreens.CustomControls.DynamicControls
{
	// Token: 0x02000045 RID: 69
	public partial class EmailHistory : UserControl
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x00033DFA File Offset: 0x00032DFA
		public EmailHistory()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00033E1C File Offset: 0x00032E1C
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00033E34 File Offset: 0x00032E34
		public int Pid
		{
			get
			{
				return this.pid;
			}
			set
			{
				if (this.pid != value)
				{
					this.pid = value;
					this.RefreshList();
				}
			}
		}

		// Token: 0x1700011C RID: 284
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00033E5F File Offset: 0x00032E5F
		public UnivDataAdapter Da
		{
			set
			{
				this.da = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00033E69 File Offset: 0x00032E69
		public TripleDESEncryptionClass TripleDES
		{
			set
			{
				this.tripleDES = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00033E74 File Offset: 0x00032E74
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00033E8C File Offset: 0x00032E8C
		public EmailHistoryMode EmailHistoryMode
		{
			get
			{
				return this.emailHistoryMode;
			}
			set
			{
				this.emailHistoryMode = value;
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00033E98 File Offset: 0x00032E98
		public void RefreshList()
		{
			if (this.da != null)
			{
				if (this.emailHistoryMode == EmailHistoryMode.Case)
				{
					this.da.SelectCommand.CommandText = "SELECT eh.datesent,p.firstname,p.lastname,et.efrom AS EmailTemplate,eh.etoccbcc FROM emailhistory eh LEFT JOIN people p ON p.personid=eh.sentby LEFT JOIN emailtemplates et ON et.templateid=eh.templateid WHERE eh.infopcid=@id";
				}
				else
				{
					this.da.SelectCommand.CommandText = "SELECT eh.datesent,p.firstname,p.lastname,et.efrom AS EmailTemplate,eh.etoccbcc FROM emailhistory eh LEFT JOIN people p ON p.personid=eh.sentby LEFT JOIN emailtemplates et ON et.templateid=eh.templateid WHERE eh.personid=@id";
				}
				this.da.SelectCommand.Parameters.Clear();
				this.da.SelectCommand.Parameters.Add("@id", this.pid);
				DataTable dataTable = new DataTable();
				this.da.Fill(dataTable);
				BindingSource bindingSource = new BindingSource();
				bindingSource.DataSource = dataTable;
				bindingSource.Sort = "datesent";
				this.grid.DataSource = bindingSource;
				this.grid.BestFitColumns();
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00033F78 File Offset: 0x00032F78
		private void btn_email_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00033F7C File Offset: 0x00032F7C
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x00033F99 File Offset: 0x00032F99
		public string Title
		{
			get
			{
				return this.lbl.Text;
			}
			set
			{
				this.lbl.Text = value;
			}
		}

		// Token: 0x040002C4 RID: 708
		private UnivDataAdapter da;

		// Token: 0x040002C5 RID: 709
		private TripleDESEncryptionClass tripleDES;

		// Token: 0x040002C6 RID: 710
		private int pid;

		// Token: 0x040002C7 RID: 711
		private EmailHistoryMode emailHistoryMode = EmailHistoryMode.Student;
	}
}
