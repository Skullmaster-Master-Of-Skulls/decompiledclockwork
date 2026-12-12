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
	// Token: 0x0200000F RID: 15
	public partial class AppointmentHistory : UserControl
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00007FC1 File Offset: 0x00006FC1
		public AppointmentHistory()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00007FDC File Offset: 0x00006FDC
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00007FF4 File Offset: 0x00006FF4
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

		// Token: 0x1700004B RID: 75
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000801F File Offset: 0x0000701F
		public UnivDataAdapter Da
		{
			set
			{
				this.da = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00008029 File Offset: 0x00007029
		public TripleDESEncryptionClass TripleDES
		{
			set
			{
				this.tripleDES = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00008034 File Offset: 0x00007034
		// (set) Token: 0x060000ED RID: 237 RVA: 0x0000804C File Offset: 0x0000704C
		public string AppTypeIds
		{
			get
			{
				return this.appTypeIds;
			}
			set
			{
				this.appTypeIds = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00008058 File Offset: 0x00007058
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00008075 File Offset: 0x00007075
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

		// Token: 0x060000F0 RID: 240 RVA: 0x00008088 File Offset: 0x00007088
		public void RefreshList()
		{
			this.da.SelectCommand.CommandText = "SELECT a.* FROM apps a WHERE a.personid=@pid AND a.apptypeid IN (SELECT orderid AS apptypeid FROM splitorderids(@apptypeids,',')) ORDER BY a.startdate";
			this.da.SelectCommand.Parameters.Clear();
			this.da.SelectCommand.Parameters.Add("@apptypeids", this.appTypeIds);
			this.da.SelectCommand.Parameters.Add("@pid", this.pid);
			DataTable dataTable = new DataTable();
			this.da.Fill(dataTable);
			dataTable = new DataTable();
			dataTable.Columns.Add("Date", typeof(DateTime));
			dataTable.Columns.Add("Who");
			dataTable.Columns.Add("Type");
			dataTable.Columns.Add("Status");
			dataTable.Rows.Add(new object[]
			{
				new DateTime(2009, 9, 15),
				"Mike Dinunzio",
				"Client interview"
			});
			dataTable.Rows.Add(new object[]
			{
				new DateTime(2009, 10, 31),
				"Mike Dinunzio",
				"Client interview"
			});
			BindingSource bindingSource = new BindingSource();
			bindingSource.DataSource = dataTable;
			this.grid.DataSource = bindingSource;
			this.grid.BestFitColumns();
		}

		// Token: 0x04000072 RID: 114
		private UnivDataAdapter da;

		// Token: 0x04000073 RID: 115
		private TripleDESEncryptionClass tripleDES;

		// Token: 0x04000074 RID: 116
		private int pid;

		// Token: 0x04000075 RID: 117
		private string appTypeIds;
	}
}
