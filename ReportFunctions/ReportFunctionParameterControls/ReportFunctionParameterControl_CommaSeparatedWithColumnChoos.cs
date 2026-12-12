using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AutoComboBox;
using DevComponents.DotNetBar;

namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x0200002E RID: 46
	public partial class ReportFunctionParameterControl_CommaSeparatedWithColumnChooser : UserControl, iReportFunctionParameter
	{
		// Token: 0x060002FA RID: 762 RVA: 0x0003CD09 File Offset: 0x0003BD09
		public ReportFunctionParameterControl_CommaSeparatedWithColumnChooser()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0003CD2C File Offset: 0x0003BD2C
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0003CD44 File Offset: 0x0003BD44
		public TextParameterType TextParameterType
		{
			get
			{
				return this.textParameterType;
			}
			set
			{
				this.textParameterType = value;
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0003CD50 File Offset: 0x0003BD50
		public void SetColumnsToChooseFrom(string sqlCode)
		{
			try
			{
				string text = sqlCode.ToLower();
				int num = text.IndexOf("select");
				if (num >= 0)
				{
					string text2 = text.Substring(num + 6);
					int num2 = text2.IndexOf("from", num + 1);
					if (num2 > 0)
					{
						text2 = text2.Substring(0, num2);
						string[] array = text2.Split(new char[] { ',' });
						this.lv.Items.Clear();
						foreach (string text3 in array)
						{
							string text4 = text3.Trim();
							if (text4.Length > 0)
							{
								int num3 = text4.IndexOf('.');
								if (num3 > 0)
								{
									text4 = text4.Substring(num3 + 1);
								}
								int num4 = text4.IndexOf(" as ");
								if (num4 > 0)
								{
									text4 = text4.Substring(num4 + 4);
								}
								if (text4.IndexOf('@') < 0)
								{
									this.lv.Items.Add(text4);
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0003CECC File Offset: 0x0003BECC
		// (set) Token: 0x060002FF RID: 767 RVA: 0x0003CEE9 File Offset: 0x0003BEE9
		public string Parameter
		{
			get
			{
				return this.txt.Text;
			}
			set
			{
				this.txt.Text = value;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0003CEFC File Offset: 0x0003BEFC
		private void lv_DoubleClick(object sender, EventArgs e)
		{
			if (this.lv.SelectedItems.Count > 0)
			{
				string text = this.lv.SelectedItems[0].Text;
				TextParameterType textParameterType = this.textParameterType;
				if (textParameterType == TextParameterType.CommaSeparatedList)
				{
					if (!this.txt.Text.Contains(text))
					{
						string text2 = this.txt.Text.Trim();
						if (text2.Length > 0)
						{
							text2 += ",";
						}
						this.txt.Text = text2 + text;
					}
				}
			}
		}

		// Token: 0x0400016F RID: 367
		private TextParameterType textParameterType = TextParameterType.CommaSeparatedList;
	}
}
