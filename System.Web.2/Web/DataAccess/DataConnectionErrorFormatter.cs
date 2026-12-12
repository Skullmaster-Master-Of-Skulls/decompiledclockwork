using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.Handlers;
using System.Web.UI;

namespace System.Web.DataAccess
{
	// Token: 0x02000277 RID: 631
	internal class DataConnectionErrorFormatter : ErrorFormatter
	{
		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x0008E720 File Offset: 0x0008D720
		protected override string ErrorTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x0008E723 File Offset: 0x0008D723
		protected override string Description
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x0008E726 File Offset: 0x0008D726
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("DataAccessError_MiscSectionTitle");
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x0008E734 File Offset: 0x0008D734
		protected override string MiscSectionContent
		{
			get
			{
				int num = 1;
				string text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_1");
				string text2 = "<ol>\n<li>" + text + "</li>\n";
				switch (this._Error)
				{
				case DataConnectionErrorEnum.CanNotCreateDataDir:
					text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_2_CanNotCreateDataDir");
					text2 = text2 + "<li>" + text + "</li>\n";
					text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_2");
					text2 = text2 + "<li>" + text + "</li>\n";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDataDir:
					text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_2");
					text2 = text2 + "<li>" + text + "</li>\n";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDBFile:
					text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_2_CanNotWriteToDBFile_a");
					text2 = text2 + "<li>" + text + "</li>\n";
					text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_2_CanNotWriteToDBFile_b");
					text2 = text2 + "<li>" + text + "</li>\n";
					break;
				}
				text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_3");
				text2 = text2 + "<li>" + text + "<br></li>\n";
				string text3 = AssemblyResourceLoader.GetWebResourceUrl(typeof(Page), "properties_security_tab.gif", true);
				text2 = text2 + "<br><br><IMG SRC=\"" + text3 + "\"><br><br><br>";
				text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_ClickAdd");
				text2 = text2 + "<li>" + text + "</li>\n";
				text3 = AssemblyResourceLoader.GetWebResourceUrl(typeof(Page), "add_permissions_for_users.gif", true);
				text2 = text2 + "<br><br><IMG SRC=\"" + text3 + "\"><br><br>";
				string text4;
				if (!string.IsNullOrEmpty(this._UserName))
				{
					text4 = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_4", this._UserName);
				}
				else
				{
					text4 = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_4_2");
				}
				text2 = text2 + "<li>" + text4 + "</li>\n";
				text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_ClickOK");
				text2 = text2 + "<li>" + text + "</li>\n";
				text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_5");
				text2 = text2 + "<li>" + text + "</li>\n";
				text3 = AssemblyResourceLoader.GetWebResourceUrl(typeof(Page), "properties_security_tab_w_user.gif", true);
				text2 = text2 + "<br><br><IMG SRC=\"" + text3 + "\"><br><br>";
				text = this.GetResourceStringAndSetAdaptiveNumberedText(ref num, "DataAccessError_MiscSection_ClickOK");
				return text2 + "<li>" + text + "</li>\n";
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x0008E985 File Offset: 0x0008D985
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0008E988 File Offset: 0x0008D988
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060020C9 RID: 8393 RVA: 0x0008E98B File Offset: 0x0008D98B
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x0008E990 File Offset: 0x0008D990
		private string GetResourceStringAndSetAdaptiveNumberedText(ref int currentNumber, string resourceId)
		{
			string @string = SR.GetString(resourceId);
			this.SetAdaptiveNumberedText(ref currentNumber, @string);
			return @string;
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x0008E9B0 File Offset: 0x0008D9B0
		private string GetResourceStringAndSetAdaptiveNumberedText(ref int currentNumber, string resourceId, string parameter1)
		{
			string @string = SR.GetString(resourceId, new object[] { parameter1 });
			this.SetAdaptiveNumberedText(ref currentNumber, @string);
			return @string;
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x0008E9DC File Offset: 0x0008D9DC
		private void SetAdaptiveNumberedText(ref int currentNumber, string resourceString)
		{
			string text = currentNumber.ToString(CultureInfo.InvariantCulture) + " " + resourceString;
			this.AdaptiveMiscContent.Add(text);
			currentNumber++;
		}

		// Token: 0x04001ACA RID: 6858
		protected static NameValueCollection s_errMessages = new NameValueCollection();

		// Token: 0x04001ACB RID: 6859
		protected static object s_Lock = new object();

		// Token: 0x04001ACC RID: 6860
		protected string _UserName;

		// Token: 0x04001ACD RID: 6861
		protected DataConnectionErrorEnum _Error;
	}
}
