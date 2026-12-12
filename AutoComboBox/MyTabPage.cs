using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox
{
	// Token: 0x020000CA RID: 202
	public partial class MyTabPage : UserControl
	{
		// Token: 0x060007C6 RID: 1990 RVA: 0x0003DFB5 File Offset: 0x0003CFB5
		public MyTabPage()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0003DFD0 File Offset: 0x0003CFD0
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x0003DFE8 File Offset: 0x0003CFE8
		public new string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0003DFF2 File Offset: 0x0003CFF2
		public MyTabPage(string text)
		{
			this.text = text;
			this.InitializeComponent();
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0003E07C File Offset: 0x0003D07C
		public static MyTabPage FindParentTabPage(Control containedControl)
		{
			MyTabPage myTabPage;
			if (containedControl is MyTabPage)
			{
				myTabPage = (MyTabPage)containedControl;
			}
			else if (containedControl.Parent == null)
			{
				myTabPage = null;
			}
			else
			{
				myTabPage = MyTabPage.FindParentTabPage(containedControl.Parent);
			}
			return myTabPage;
		}

		// Token: 0x040005ED RID: 1517
		private string text;
	}
}
