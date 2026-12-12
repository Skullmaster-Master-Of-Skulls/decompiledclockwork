using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x0200002D RID: 45
	public partial class ReportFunctionParameterControl_importFileDb : UserControl, iReportFunctionParameter
	{
		// Token: 0x060002F3 RID: 755 RVA: 0x0003C3D1 File Offset: 0x0003B3D1
		public ReportFunctionParameterControl_importFileDb()
		{
			this.InitializeComponent();
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0003C3EC File Offset: 0x0003B3EC
		public void Initialize(string FileDialogFilter, bool showOptionalDelimiter)
		{
			this.ofd.Filter = FileDialogFilter;
			if (!showOptionalDelimiter)
			{
				this.p_optionalDelimiter.Visible = false;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0003C41C File Offset: 0x0003B41C
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0003C4DC File Offset: 0x0003B4DC
		public string Parameter
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				string newLine = Environment.NewLine;
				stringBuilder.Append(this.txt_filename.Text);
				stringBuilder.Append(newLine);
				stringBuilder.Append(this.chk_1stRowHoldsColumnNames.Checked ? "1" : "0");
				stringBuilder.Append(newLine);
				stringBuilder.Append(this.txt_columnsToEncrypt.Text);
				stringBuilder.Append(newLine);
				stringBuilder.Append(this.txt_clockWorkTableToStore.Text);
				stringBuilder.Append(newLine);
				if (this.p_optionalDelimiter.Visible)
				{
					stringBuilder.Append(this.txt_delimiter.Text);
				}
				return stringBuilder.ToString();
			}
			set
			{
				string[] array = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(value, true);
				if (array.Length > 0)
				{
					this.txt_filename.Text = array[0];
				}
				if (array.Length > 1)
				{
					this.chk_1stRowHoldsColumnNames.Checked = array[1] == "1";
				}
				if (array.Length > 2)
				{
					this.txt_columnsToEncrypt.Text = array[2];
				}
				if (array.Length > 3)
				{
					this.txt_clockWorkTableToStore.Text = array[3];
				}
				if (array.Length > 4 && this.p_optionalDelimiter.Visible)
				{
					this.txt_delimiter.Text = array[4];
				}
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0003C598 File Offset: 0x0003B598
		private void btn_chooseFile_Click(object sender, EventArgs e)
		{
			DialogResult dialogResult = this.ofd.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				this.txt_filename.Text = this.ofd.FileName;
			}
		}
	}
}
