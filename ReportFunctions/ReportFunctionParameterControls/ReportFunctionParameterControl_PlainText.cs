using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x02000007 RID: 7
	public partial class ReportFunctionParameterControl_PlainText : UserControl, iReportFunctionParameter
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00002A47 File Offset: 0x00001A47
		public ReportFunctionParameterControl_PlainText()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002A60 File Offset: 0x00001A60
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002A7D File Offset: 0x00001A7D
		public string Parameter
		{
			get
			{
				return this.textBox1.Text;
			}
			set
			{
				this.textBox1.Text = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002BA8 File Offset: 0x00001BA8
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002BC8 File Offset: 0x00001BC8
		public bool AllowTab
		{
			get
			{
				return this.textBox1.AcceptsTab;
			}
			set
			{
				if (value)
				{
					this.textBox1.TabStop = false;
					this.textBox1.AcceptsTab = true;
				}
				else
				{
					this.textBox1.TabStop = true;
					this.textBox1.AcceptsTab = false;
				}
			}
		}
	}
}
