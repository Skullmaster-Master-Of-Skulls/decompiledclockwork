using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Web;
using Spire.License;
using Spire.Xls.Collections;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Sorting;

namespace Spire.Xls
{
	// Token: 0x02000061 RID: 97
	[LicenseProvider(typeof(Spire.License.LicenseProvider))]
	public sealed class Workbook : IDisposable
	{
		/// <summary>
		/// Create a new instance of workbook.
		/// </summary>
		// Token: 0x0600096A RID: 2410 RVA: 0x0005E000 File Offset: 0x0005D000
		public Workbook()
		{
			this.ᜁ = new spr\u2602();
			this.ᜂ = this.ᜁ.ᜂ() as spr\u2158;
			this.ᜁ.ᜀ(false);
			this.excelWorkbook = this.ᜂ.ᜥ().Create() as XlsWorkbook;
			this.excelWorkbook.InnerWorkBook = this;
			this.ᜂ.ᜁ(new PasswordRequiredEventHandler(this.ᜀ));
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0005E08C File Offset: 0x0005D08C
		internal void ᜀ(object A_0, PasswordRequiredEventArgs A_1)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			A_1.NewPassword = this.OpenPassword;
		}

		/// <summary>
		/// Initilize Calc engine
		/// </summary>
		// Token: 0x0600096C RID: 2412 RVA: 0x0005E0D4 File Offset: 0x0005D0D4
		public void InitCalcEngine()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005A:
				this.ᜄ = spr\u1DA0.ᜀ(this.excelWorkbook);
				num = 1;
				break;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					return;
				case 2:
					goto IL_005A;
				}
				if (this.ᜄ != null)
				{
					break;
				}
				num = 2;
			}
		}

		/// <summary>
		/// Caculate all formula for the workbook
		/// </summary>
		// Token: 0x0600096D RID: 2413 RVA: 0x0005E158 File Offset: 0x0005D158
		public void CalculateAllValue()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.InitCalcEngine();
			this.ᜄ.ᜁ().ᜀ.ᜂ(false);
			this.ᜄ.ᜂ();
			this.ᜄ.ᜁ().ᜀ.ᜂ(true);
		}

		/// <summary>
		/// Computes the string formula
		/// </summary>
		/// <param name="text"></param>
		/// <returns></returns>
		// Token: 0x0600096E RID: 2414 RVA: 0x0005E1D0 File Offset: 0x0005D1D0
		public object CaculateFormulaValue(string text)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				}
				break;
			}
			string text2;
			DateTime dateTime;
			bool flag;
			for (;;)
			{
				this.InitCalcEngine();
				text2 = this.ᜄ.ᜁ().ᜀ.ឥ(text);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						double num2;
						if (double.TryParse(text2, out num2))
						{
							num = 3;
							continue;
						}
						num = 5;
						continue;
					}
					case 1:
						goto IL_00AC;
					case 2:
						if (DateTime.TryParse(text2, out dateTime))
						{
							num = 1;
							continue;
						}
						return text2;
					case 3:
						goto IL_008E;
					case 4:
						goto IL_00F2;
					case 5:
						if (true)
						{
						}
						if (bool.TryParse(text2, out flag))
						{
							num = 4;
							continue;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
			IL_008E:
			return double.Parse(text2);
			IL_00AC:
			return dateTime;
			IL_00F2:
			return flag;
		}

		/// <summary>
		/// Creates a font object and add it to the workbook.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600096F RID: 2415 RVA: 0x0005E2D4 File Offset: 0x0005D2D4
		public ExcelFont CreateFont()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return new ExcelFont(this.excelWorkbook.CreateFont());
		}

		/// <summary>
		/// Creates a font object and add it to the workbook.
		/// </summary>
		/// <param name="font">Font to add</param>
		/// <returns></returns>
		// Token: 0x06000970 RID: 2416 RVA: 0x0005E320 File Offset: 0x0005D320
		public ExcelFont CreateFont(Font font)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return new ExcelFont(this.excelWorkbook.CreateFont(font));
		}

		/// <summary>
		/// Create a new worksheet.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000971 RID: 2417 RVA: 0x0005E36C File Offset: 0x0005D36C
		public Worksheet CreateEmptySheet()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.excelWorkbook.Worksheets.Create() as Worksheet;
		}

		/// <summary>
		///  Create a new worksheet.
		/// </summary>
		/// <param name="name">Sheet name.</param>
		/// <returns></returns>
		// Token: 0x06000972 RID: 2418 RVA: 0x0005E3BC File Offset: 0x0005D3BC
		public Worksheet CreateEmptySheet(string name)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.excelWorkbook.Worksheets.Create(name) as Worksheet;
		}

		/// <summary>
		/// Create workbook with specified number of worksheets.
		/// </summary>
		/// <param name="sheetCount"></param>
		// Token: 0x06000973 RID: 2419 RVA: 0x0005E410 File Offset: 0x0005D410
		public void CreateEmptySheets(int sheetCount)
		{
			ExcelVersion version;
			for (;;)
			{
				for (;;)
				{
					if (true)
					{
					}
					version = this.excelWorkbook.Version;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0082;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								this.excelWorkbook.Dispose();
								this.excelWorkbook = null;
								num = 0;
								continue;
							}
							break;
						case 2:
							if (this.excelWorkbook != null)
							{
								num = 1;
								continue;
							}
							goto IL_0084;
						}
						break;
					}
				}
			}
			IL_0082:
			IL_0084:
			this.excelWorkbook = this.ᜂ.ᜥ().Create(sheetCount) as XlsWorkbook;
			this.excelWorkbook.Version = version;
		}

		/// <summary>
		/// Create workbook with specified names of worksheets.
		/// </summary>
		/// <param name="sheetNames"></param>
		// Token: 0x06000974 RID: 2420 RVA: 0x0005E4CC File Offset: 0x0005D4CC
		public void CreateEmptySheets(string[] sheetNames)
		{
			ExcelVersion version;
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					version = this.excelWorkbook.Version;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0082;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							}
							if (false)
							{
							}
							this.excelWorkbook.Dispose();
							this.excelWorkbook = null;
							if (true)
							{
							}
							num = 0;
							continue;
						case 2:
							if (this.excelWorkbook != null)
							{
								num = 1;
								continue;
							}
							goto IL_0084;
						}
						break;
					}
				}
			}
			IL_0082:
			IL_0084:
			this.excelWorkbook = this.ᜂ.ᜥ().Create(sheetNames) as XlsWorkbook;
			this.excelWorkbook.Version = version;
		}

		/// <summary>
		/// Changes the palette for the spreadsheet in the specified index. 
		/// </summary>
		/// <param name="color">Color structure</param>
		/// <param name="index">Palette index,Value should be from 0 to 55</param>
		// Token: 0x06000975 RID: 2421 RVA: 0x0005E588 File Offset: 0x0005D588
		public void ChangePaletteColor(Color color, int index)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.SetPaletteColor(index, color);
		}

		/// <summary>
		/// Copies whole workbook to the clipboard.
		/// </summary>
		// Token: 0x06000976 RID: 2422 RVA: 0x0005E5D0 File Offset: 0x0005D5D0
		public void CopyToClipboard()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.CopyToClipboard();
		}

		/// <summary>
		/// Copies the selected worksheet to clipboard.
		/// </summary>
		/// <param name="worksheet"></param>
		// Token: 0x06000977 RID: 2423 RVA: 0x0005E618 File Offset: 0x0005D618
		public void CopyToClipboard(Worksheet worksheet)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.CopyToClipboard(worksheet);
		}

		/// <summary>
		/// Copies workbook and all its worksheets from the clipboard.
		/// </summary>
		// Token: 0x06000978 RID: 2424 RVA: 0x0005E660 File Offset: 0x0005D660
		public void PasteFromClipboard()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.Paste();
		}

		/// <summary>
		/// Loads a file and imports its data. 
		/// </summary>
		/// <param name="FileName">File name.</param>
		// Token: 0x06000979 RID: 2425 RVA: 0x0005E6A8 File Offset: 0x0005D6A8
		public void LoadFromFile(string fileName)
		{
			int num = 13;
			while (fileName.EndsWith(RecordTableEnumerator.b("浂㵄⭆㩈㍊", num), StringComparison.CurrentCultureIgnoreCase))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					this.LoadFromFile(fileName, ExcelVersion.Version2010);
					return;
				}
			}
			this.LoadFromFile(fileName, ExcelVersion.Version97to2003);
		}

		/// <summary>
		/// Loads a file and imports its data. 
		/// </summary>
		/// <param name="fileName">File name</param>
		/// <param name="version">Excel version</param>
		// Token: 0x0600097A RID: 2426 RVA: 0x0005E718 File Offset: 0x0005D718
		public void LoadFromFile(string fileName, ExcelVersion version)
		{
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005A:
				this.excelWorkbook.Close();
				this.excelWorkbook.Dispose();
				this.excelWorkbook = null;
				num = 2;
				break;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_005A;
				case 2:
					goto IL_0081;
				}
				if (this.excelWorkbook == null)
				{
					break;
				}
				num = 1;
			}
			IL_0081:
			this.excelWorkbook = this.ᜂ.ᜥ().Open(fileName, ExcelParseOptions.Default, false, this.OpenPassword, version) as XlsWorkbook;
		}

		/// <summary>
		/// Loads a file and imports its data. 
		/// </summary>
		/// <param name="fileName">File name</param>
		/// <param name="preserveMode">Preserve mode</param>
		// Token: 0x0600097B RID: 2427 RVA: 0x0005E7D0 File Offset: 0x0005D7D0
		public void LoadFromFile(string fileName, bool preserveMode)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0066;
				case 1:
					IL_0012:
					break;
				case 2:
					goto IL_0098;
				case 3:
					if (preserveMode)
					{
						num = 2;
						continue;
					}
					goto IL_00CC;
				case 4:
					if (true)
					{
					}
					this.excelWorkbook.Close();
					this.excelWorkbook.Dispose();
					this.excelWorkbook = null;
					num = 0;
					continue;
				}
				if (this.excelWorkbook != null)
				{
					num = 4;
					continue;
				}
				IL_0066:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0012;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
			}
			IL_0098:
			this.excelWorkbook = this.ᜂ.ᜥ().Open(fileName, ExcelParseOptions.DoNotParseCharts, false, this.OpenPassword, ExcelVersion.Version97to2003) as XlsWorkbook;
			return;
			IL_00CC:
			this.LoadFromFile(fileName);
		}

		/// <summary>
		/// Loads text files stream with user defined separator. 
		/// </summary>
		/// <param name="fileName">File name</param>
		/// <param name="separator">Delimiter of text file. </param>
		// Token: 0x0600097C RID: 2428 RVA: 0x0005E8B0 File Offset: 0x0005D8B0
		public void LoadFromFile(string fileName, string separator)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005A:
				this.excelWorkbook.Close();
				this.excelWorkbook.Dispose();
				this.excelWorkbook = null;
				num = 0;
				break;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0081;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					goto IL_005A;
				}
				if (this.excelWorkbook == null)
				{
					break;
				}
				num = 2;
			}
			IL_0081:
			this.excelWorkbook = this.ᜂ.ᜥ().Open(fileName, separator) as XlsWorkbook;
		}

		/// <summary>
		/// Loads text files stream with user defined separator.
		/// </summary>
		/// <param name="fileName">File name.</param>
		/// <param name="separator">Delimiter of text file.</param>
		/// <param name="row">Start row.</param>
		/// <param name="column">Start column.</param>
		// Token: 0x0600097D RID: 2429 RVA: 0x0005E960 File Offset: 0x0005D960
		public void LoadFromFile(string fileName, string separator, int row, int column)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0052:
				this.excelWorkbook.Close();
				this.excelWorkbook.Dispose();
				this.excelWorkbook = null;
				num = 0;
				break;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0079;
				case 2:
					goto IL_0052;
				}
				if (this.excelWorkbook == null)
				{
					break;
				}
				num = 2;
			}
			IL_0079:
			if (true)
			{
			}
			this.excelWorkbook = this.ᜂ.ᜥ().Open(fileName, separator, row, column) as XlsWorkbook;
		}

		/// <summary>
		/// Loads a xml file and imports its data. 
		/// </summary>
		/// <param name="fileName">File name.</param>
		// Token: 0x0600097E RID: 2430 RVA: 0x0005EA10 File Offset: 0x0005DA10
		public void LoadFromXml(string fileName)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005A:
				this.excelWorkbook.Close();
				this.excelWorkbook.Dispose();
				this.excelWorkbook = null;
				num = 0;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0081;
				case 2:
					goto IL_005A;
				}
				if (this.excelWorkbook == null)
				{
					break;
				}
				num = 2;
			}
			IL_0081:
			this.excelWorkbook = this.ᜂ.ᜥ().OpenFromXml(fileName, XmlOpenType.MSExcel) as XlsWorkbook;
		}

		/// <summary>
		/// Loads a xml file and imports its data. 
		/// </summary>
		/// <param name="stream">Stream contains data.</param>
		// Token: 0x0600097F RID: 2431 RVA: 0x0005EAC0 File Offset: 0x0005DAC0
		public void LoadFromXml(Stream stream)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0038:
				if (this.excelWorkbook == null)
				{
					goto IL_0083;
				}
				if (true)
				{
				}
				num = 0;
				break;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.excelWorkbook.Close();
					this.excelWorkbook.Dispose();
					this.excelWorkbook = null;
					num = 1;
					continue;
				case 1:
					goto IL_0081;
				}
				break;
			}
			goto IL_0038;
			IL_0081:
			IL_0083:
			this.excelWorkbook = this.ᜂ.ᜥ().OpenFromXml(stream, XmlOpenType.MSExcel) as XlsWorkbook;
		}

		/// <summary>
		/// Load workbook from the stream.
		/// </summary>
		/// <param name="stream">Stream contains data.</param>
		// Token: 0x06000980 RID: 2432 RVA: 0x0005EB70 File Offset: 0x0005DB70
		public void LoadFromStream(Stream stream)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0038:
				if (this.excelWorkbook == null)
				{
					goto IL_0083;
				}
				num = 1;
				break;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0081;
				case 1:
					this.excelWorkbook.Close();
					this.excelWorkbook.Dispose();
					this.excelWorkbook = null;
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0038;
			IL_0081:
			IL_0083:
			this.excelWorkbook = this.ᜂ.ᜥ().Open(stream) as XlsWorkbook;
		}

		/// <summary>
		/// Load workbook from the stream.
		/// </summary>
		/// <param name="stream">Stream contains data</param>
		/// <param name="version">Excel version</param>
		// Token: 0x06000981 RID: 2433 RVA: 0x0005EC1C File Offset: 0x0005DC1C
		public void LoadFromStream(Stream stream, ExcelVersion version)
		{
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0040:
				if (this.excelWorkbook == null)
				{
					goto IL_0083;
				}
				num = 2;
				break;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0081;
				case 2:
					this.excelWorkbook.Close();
					this.excelWorkbook.Dispose();
					this.excelWorkbook = null;
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0040;
			IL_0081:
			IL_0083:
			this.excelWorkbook = this.ᜂ.ᜥ().Open(stream, version) as XlsWorkbook;
		}

		/// <summary>
		/// Load workbook from the stream.
		/// </summary>
		/// <param name="stream">Stream contains data.</param>
		/// <param name="loadStyles">Indicates whether loads styles.</param>
		// Token: 0x06000982 RID: 2434 RVA: 0x0005ECCC File Offset: 0x0005DCCC
		public void LoadFromStream(Stream stream, bool loadStyles)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007D:
				goto IL_007F;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				IL_0030:
				switch (num)
				{
				case 1:
					goto IL_0087;
				case 2:
					this.excelWorkbook.Close();
					this.excelWorkbook.Dispose();
					this.excelWorkbook = null;
					num = 3;
					continue;
				case 3:
					goto IL_007D;
				}
				if (this.excelWorkbook == null)
				{
					goto IL_007F;
				}
				num = 2;
			}
			IL_0087:
			if (true)
			{
			}
			this.excelWorkbook = this.ᜂ.ᜥ().Open(stream, loadStyles ? ExcelParseOptions.Default : ExcelParseOptions.SkipStyles) as XlsWorkbook;
			return;
			IL_007F:
			num = 1;
			goto IL_0030;
		}

		/// <summary>
		/// Load workbook from the excel template.
		/// </summary>
		/// <param name="fileName">File name</param>
		// Token: 0x06000983 RID: 2435 RVA: 0x0005ED90 File Offset: 0x0005DD90
		public void LoadTemplateFromFile(string fileName)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0038:
				if (this.excelWorkbook == null)
				{
					goto IL_007B;
				}
				num = 1;
				break;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0079;
				case 1:
					this.excelWorkbook.Close();
					this.excelWorkbook.Dispose();
					this.excelWorkbook = null;
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0038;
			IL_0079:
			IL_007B:
			if (true)
			{
			}
			this.excelWorkbook = (XlsWorkbook)this.ᜂ.ᜥ().Open(fileName);
		}

		/// <summary>
		/// Load workbook from the excel template.
		/// </summary>
		/// <param name="fileName">File name</param>
		/// <param name="loadStyles">Indicates whehter load styles.</param>
		// Token: 0x06000984 RID: 2436 RVA: 0x0005EE3C File Offset: 0x0005DE3C
		public void LoadTemplateFromFile(string fileName, bool loadStyles)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook = (XlsWorkbook)this.ᜂ.ᜥ().Open(fileName, loadStyles ? ExcelParseOptions.Default : ExcelParseOptions.SkipStyles);
		}

		/// <summary>
		/// Saves changes to the workbook in a different file
		/// </summary>
		/// <param name="FileName">File name.</param>
		// Token: 0x06000985 RID: 2437 RVA: 0x0005EEA0 File Offset: 0x0005DEA0
		public void SaveToFile(string fileName)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.SaveAs(fileName);
		}

		/// <summary>
		/// Saves changes to the workbook in a different file
		/// </summary>
		/// <param name="fileName">File name</param>
		/// <param name="version">Excel version</param>
		// Token: 0x06000986 RID: 2438 RVA: 0x0005EEF0 File Offset: 0x0005DEF0
		public void SaveToFile(string fileName, ExcelVersion version)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.SaveAs(fileName, ExcelSaveType.SaveAsXLS, version);
		}

		/// <summary>
		/// Saves changes to the workbook in a different file
		/// </summary>
		/// <param name="fileName">File name.</param>
		/// <param name="separator"></param>
		// Token: 0x06000987 RID: 2439 RVA: 0x0005EF40 File Offset: 0x0005DF40
		public void SaveToFile(string fileName, string separator)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜀ();
			this.excelWorkbook.SaveAs(fileName, separator);
		}

		/// <summary>
		/// Saves changes to the specified workbook
		/// </summary>
		// Token: 0x06000988 RID: 2440 RVA: 0x0005EF90 File Offset: 0x0005DF90
		public void Save()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.Save();
		}

		/// <summary>
		/// Save workbook as template to file.
		/// </summary>
		/// <param name="fileName">File name.</param>
		// Token: 0x06000989 RID: 2441 RVA: 0x0005EFDC File Offset: 0x0005DFDC
		public void SaveAsTemplate(string fileName)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.SaveAs(fileName, ExcelSaveType.SaveAsTemplate);
		}

		/// <summary>
		/// Save workbook as template to response.
		/// </summary>
		/// <param name="fileName">File name.</param>
		/// <param name="response">Http response.</param>
		// Token: 0x0600098A RID: 2442 RVA: 0x0005F02C File Offset: 0x0005E02C
		public void SaveAsTemplate(string fileName, HttpResponse response)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.SaveAs(fileName, ExcelSaveType.SaveAsTemplate, response);
		}

		/// <summary>
		/// Save workbook to an XML data file. 
		/// </summary>
		/// <param name="fileName">XML file name.</param>
		// Token: 0x0600098B RID: 2443 RVA: 0x0005F07C File Offset: 0x0005E07C
		public void SaveAsXml(string fileName)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.ᜀ(fileName, XmlSaveType.MSExcel);
		}

		/// <summary>
		/// Save workbook as XML format to stream. 
		/// </summary>
		/// <param name="stream">Stream object.</param>
		// Token: 0x0600098C RID: 2444 RVA: 0x0005F0CC File Offset: 0x0005E0CC
		public void SaveAsXml(Stream stream)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.ᜀ(stream, XmlSaveType.MSExcel);
		}

		/// <summary>
		/// Save workbook the stream
		/// </summary>
		/// <param name="Stream">Stream object</param>
		// Token: 0x0600098D RID: 2445 RVA: 0x0005F11C File Offset: 0x0005E11C
		public void SaveToStream(Stream Stream)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.SaveAs(Stream);
		}

		/// <summary>
		/// Save workbook the stream.
		/// </summary>
		/// <param name="stream">Stream object.</param>
		/// <param name="separator">Separator</param>
		// Token: 0x0600098E RID: 2446 RVA: 0x0005F16C File Offset: 0x0005E16C
		public void SaveToStream(Stream stream, string separator)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.SaveAs(stream, separator);
		}

		/// <summary>
		/// Save workbook to the http response.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <param name="response">Http response</param>
		/// <param name="saveType">Save type : attachment or inline mode</param>
		// Token: 0x0600098F RID: 2447 RVA: 0x0005F1BC File Offset: 0x0005E1BC
		public void SaveToHttpResponse(string FileName, HttpResponse response)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.SaveAs(FileName, ExcelSaveType.SaveAsXLS, response);
		}

		/// <summary>
		/// Save workbook to the http response.
		/// </summary>
		/// <param name="FileName">File name</param>
		/// <param name="response">Http response.</param>
		/// <param name="isInlineMode">True - inline mode, False - Attachment mode.</param>
		// Token: 0x06000990 RID: 2448 RVA: 0x0005F20C File Offset: 0x0005E20C
		public void SaveToHttpResponse(string FileName, HttpResponse response, bool isInlineMode)
		{
			for (;;)
			{
				if (true)
				{
				}
				this.ᜀ();
				if (isInlineMode)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0042;
				}
			}
			this.excelWorkbook.ᜀ(FileName, response, HttpDownloadType.Open);
			return;
			IL_0042:
			if (false)
			{
			}
			this.excelWorkbook.ᜀ(FileName, response, HttpDownloadType.PromptDialog);
		}

		/// <summary>
		/// Save workbook to the http response.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <param name="response">Http response</param>
		/// <param name="httpContextType">Http context type</param>
		// Token: 0x06000991 RID: 2449 RVA: 0x0005F270 File Offset: 0x0005E270
		public void SaveToHttpResponse(string FileName, HttpResponse response, HttpContentType httpContextType)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			this.excelWorkbook.ᜀ(FileName, response, httpContextType);
		}

		/// <summary>
		/// Sets write protection password.
		/// </summary>
		/// <param name="password">Password to set</param>
		// Token: 0x06000992 RID: 2450 RVA: 0x0005F2C0 File Offset: 0x0005E2C0
		public void SetWriteProtectionPassword(string password)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.excelWorkbook.SetWriteProtectionPassword(password);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0005F308 File Offset: 0x0005E308
		private void ᜀ(Worksheet A_0)
		{
			int num = 17;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			A_0.Name = RecordTableEnumerator.b("Ɇ㽈⩊⅌㩎ぐ❒㱔㡖㝘筚ੜ㹞፠\u0d62\u0c64०\u0e68", num);
			CellRange cellRange = A_0.Range[1, 2];
			cellRange.Text = RecordTableEnumerator.b("ᑆ㥈≊㽌⩎罐\u0b52ᥔі祘㵚㉜ⵞ䅠䵢⭤≦㵨", num);
			cellRange.Style.Font.IsBold = true;
			cellRange = A_0.Range[2, 2];
			cellRange.Text = RecordTableEnumerator.b("≆摈≊⹌⩎㍐㽒\u2054㉖祘㡚㉜㉞ᅠɢ\u0b64Ṧ䥨❪ᥬ୮彰卲䝴䝶䥸䥺偼", num) + DateTime.Now.Year.ToString() + RecordTableEnumerator.b("杆ࡈ❊⅌潎⍐㩒㉔㽖ⵘ⡚絜ⵞѠ\u1062dᕦὨ\u0e6aὬ୮", num);
			cellRange.Style.Font.IsBold = true;
			A_0.Range[4, 2].Text = RecordTableEnumerator.b("ཆ♈♊⡌潎⅐㉒㉔㉖", num);
			HyperLink hyperLink = A_0.HyperLinks.Add(A_0.Range[5, 2]);
			hyperLink.Type = HyperLinkType.Url;
			hyperLink.Address = RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒≔⁖⹘畚㡜牞ࡠbdզըṪ\u086c䅮ተᱲᡴ", num);
			A_0.Range[7, 2].Text = RecordTableEnumerator.b("ц♈╊㥌⹎㉐❒畔ɖ\u0a58", num);
			HyperLink hyperLink2 = A_0.HyperLinks.Add(A_0.Range[8, 2]);
			hyperLink2.Type = HyperLinkType.Url;
			hyperLink2.Address = RecordTableEnumerator.b("⩆⡈≊⅌㭎㹐楒♔≖⥘⭚㉜ⵞᕠ⍢d䩦hࡪ\u086c൮ᵰٲ\u1074奶\u1a78ᑺၼ", num);
			A_0.Range[10, 2].Text = RecordTableEnumerator.b("Ն㱈㉊浌Ŏ㹐\u2452瑔", num);
			HyperLink hyperLink3 = A_0.HyperLinks.Add(A_0.Range[11, 2]);
			hyperLink3.Type = HyperLinkType.Url;
			hyperLink3.Address = RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒≔⁖⹘畚㡜牞ࡠbdզըṪ\u086c䅮ተᱲᡴ塶㭸\u0e7aѼ偾\uf180\uf682\uf784\ue486\ue188\uea8aﺌ\uea8e벐\uf692\ued94\uf496ﲘ\uf79a난咽캠톢袤즦첨\udfaa肬솮\udeb0쒲鮴\udfb6춸횺톼", num);
			A_0.Activate();
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0005F4F4 File Offset: 0x0005E4F4
		private void ᜀ()
		{
			for (;;)
			{
				LicenseType licenseType = LicenseType.None;
				int num = 5;
				for (;;)
				{
					LicenseType licenseType2;
					switch (num)
					{
					case 0:
						goto IL_0044;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E9;
						default:
							goto IL_0073;
						}
						break;
					case 2:
						licenseType = LicenseType.Runtime;
						num = 4;
						continue;
					case 3:
						num = 7;
						continue;
					case 4:
						goto IL_00E9;
					case 5:
						if (this.ᜅ != null)
						{
							num = 3;
							continue;
						}
						goto IL_0083;
					case 6:
						if (licenseType2 == LicenseType.Runtime)
						{
							num = 1;
							continue;
						}
						goto IL_00EE;
					case 7:
						if (spr\u2067.ᜀ(this.ᜅ))
						{
							num = 2;
							continue;
						}
						goto IL_0083;
					}
					break;
					IL_0044:
					licenseType2 = licenseType;
					num = 6;
					continue;
					IL_00E9:
					goto IL_0044;
					IL_0083:
					License license = null;
					LicenseManager.IsValid(typeof(Workbook), this, out license);
					licenseType = spr\u2067.ᜀ(license);
					num = 0;
				}
			}
			IL_0073:
			if (false)
			{
			}
			if (true)
			{
			}
			return;
			IL_00EE:
			this.ᜀ((Worksheet)this.excelWorkbook.Worksheets.Create());
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0005F60C File Offset: 0x0005E60C
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x0005F650 File Offset: 0x0005E650
		internal XlsWorkbook excelWorkbook
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜃ;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006F:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_003A;
				}
				for (;;)
				{
					IL_0028:
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						if (this.ᜃ != null)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						goto IL_0061;
					}
					goto IL_003A;
				}
				IL_0061:
				this.ᜃ.InnerWorkBook = this;
				goto IL_006F;
				IL_003A:
				this.ᜃ = value;
				num = 1;
				goto IL_0028;
			}
		}

		/// <summary>
		/// Returns a Sheets collection that represents all the worksheets in the specified workbook. Read-only Sheets object.
		/// </summary>
		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0005F6D8 File Offset: 0x0005E6D8
		public WorksheetsCollection Worksheets
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return (WorksheetsCollection)this.excelWorkbook.Worksheets;
			}
		}

		/// <summary>
		/// Returns or sets colors in the palette for the workbook. The palette has 56 entries, each represented by an RGB value. Read/write Object.
		/// </summary>
		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0005F724 File Offset: 0x0005E724
		public Color[] Colors
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.Palette;
			}
		}

		/// <summary>
		/// Returns a Styles collection that represents all the styles in the specified workbook. Read-only.
		/// </summary>
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x0005F76C File Offset: 0x0005E76C
		public StylesCollection Styles
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return (StylesCollection)this.excelWorkbook.Styles;
			}
		}

		/// <summary>
		/// Gets or sets index of the active worksheet.
		/// </summary>
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0005F7B8 File Offset: 0x0005E7B8
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x0005F800 File Offset: 0x0005E800
		public int ActiveSheetIndex
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.ActiveSheetIndex;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.ActiveSheetIndex = value;
			}
		}

		/// <summary>
		/// Returns a Sheets collection that represents all the chart sheets in the specified workbook. Read-only.
		/// </summary>
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0005F848 File Offset: 0x0005E848
		public ChartsCollection Charts
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return (ChartsCollection)this.excelWorkbook.Charts;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x0005F894 File Offset: 0x0005E894
		public PivotCachesCollection PivotCaches
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return (PivotCachesCollection)this.excelWorkbook.PivotCaches;
			}
		}

		/// <summary>
		/// Returns a BuiltInDocumentProperties collection that represents all the built-in document properties for the specified workbook. Read-only.
		/// </summary>
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0005F8E0 File Offset: 0x0005E8E0
		public BuiltInDocumentProperties DocumentProperties
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return (BuiltInDocumentProperties)this.excelWorkbook.BuiltInDocumentProperties;
			}
		}

		/// <summary>
		/// Returns an object that represents the active sheet (the sheet 
		/// on top) in the active workbook or in the specified window or 
		/// workbook. Returns Nothing if no sheet is active. Read-only.
		/// </summary>
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0005F92C File Offset: 0x0005E92C
		public Worksheet ActiveSheet
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return (Worksheet)this.excelWorkbook.ActiveSheet;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0005F978 File Offset: 0x0005E978
		public MarkerDesigner MarkerDesigner
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0038:
					if (this.ᜀ != null)
					{
						goto IL_0074;
					}
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ = new MarkerDesigner(this.excelWorkbook.CreateTemplateMarkersProcessor());
						num = 2;
						continue;
					case 2:
						goto IL_0072;
					}
					break;
				}
				goto IL_0038;
				IL_0072:
				IL_0074:
				if (true)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0005FA08 File Offset: 0x0005EA08
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0005FA50 File Offset: 0x0005EA50
		public ExcelVersion Version
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.Version;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.Version = value;
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0005FA98 File Offset: 0x0005EA98
		public void Dispose()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ.ᜀ(new PasswordRequiredEventHandler(this.ᜀ));
			this.ᜁ.ᜁ();
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0005FAF8 File Offset: 0x0005EAF8
		public INameRanges NameRanges
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.Names;
			}
		}

		/// <summary>
		/// Returns collection of add-in functions. 
		/// </summary>
		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0005FB40 File Offset: 0x0005EB40
		public AddInFunctionsCollection AddInFunctions
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return (AddInFunctionsCollection)this.excelWorkbook.AddInFunctions;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x0005FB8C File Offset: 0x0005EB8C
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x0005FBD4 File Offset: 0x0005EBD4
		internal bool Allow3DRangesInDataValidation
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.excelWorkbook.Allow3DRangesInDataValidation;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.Allow3DRangesInDataValidation = value;
			}
		}

		/// <summary>
		/// Gets Data sorter to sort the data..
		/// </summary>
		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0005FC1C File Offset: 0x0005EC1C
		public DataSorter DataSorter
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.ᜰ();
			}
		}

		/// <summary>
		/// Name which used by macros to access to workbook items.
		/// </summary>
		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0005FC64 File Offset: 0x0005EC64
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x0005FCAC File Offset: 0x0005ECAC
		public string CodeName
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.excelWorkbook.CodeName;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.CodeName = value;
			}
		}

		/// <summary>
		/// True if the workbook uses the 1904 date system. Read/write Boolean.
		/// </summary>
		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0005FCF4 File Offset: 0x0005ECF4
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x0005FD3C File Offset: 0x0005ED3C
		public bool Date1904
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.excelWorkbook.Date1904;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.Date1904 = value;
			}
		}

		/// <summary>
		/// Allows users to disable load of macros from document.
		/// </summary>
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0005FD84 File Offset: 0x0005ED84
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x0005FDCC File Offset: 0x0005EDCC
		public bool DisableMacrosStart
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.DisableMacrosStart;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.excelWorkbook.DisableMacrosStart = value;
			}
		}

		/// <summary>
		/// Gets or sets tab index of selected.
		/// </summary>
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x0005FE14 File Offset: 0x0005EE14
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x0005FE5C File Offset: 0x0005EE5C
		public int SelectedTab
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.excelWorkbook.DisplayedTab;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.DisplayedTab = value;
			}
		}

		/// <summary>
		/// Get or sets a value whether the Workbook tabs are displayed.
		/// </summary>
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x0005FEA4 File Offset: 0x0005EEA4
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x0005FEEC File Offset: 0x0005EEEC
		public bool ShowTabs
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.DisplayWorkbookTabs;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.excelWorkbook.DisplayWorkbookTabs = value;
			}
		}

		/// <summary>
		/// Gets file name.
		/// </summary>
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0005FF34 File Offset: 0x0005EF34
		public string FileName
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.FullFileName;
			}
		}

		/// <summary>
		/// Indicates whether original file contains duplicated external names.
		/// </summary>
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0005FF7C File Offset: 0x0005EF7C
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x0005FFC4 File Offset: 0x0005EFC4
		internal bool HasDuplicatedNames
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.HasDuplicatedNames;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.excelWorkbook.HasDuplicatedNames = value;
			}
		}

		/// <summary>
		/// Indicates whether contains VBA macros.
		/// </summary>
		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0006000C File Offset: 0x0005F00C
		public bool HasMacros
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.HasMacros;
			}
		}

		/// <summary>
		/// Indicates window is protected.
		/// </summary>
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x00060054 File Offset: 0x0005F054
		public bool IsWindowProtection
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.IsWindowProtection;
			}
		}

		/// <summary>
		/// Indicates whether worksheet is displayed right to left.
		/// </summary>
		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0006009C File Offset: 0x0005F09C
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x000600E4 File Offset: 0x0005F0E4
		public bool IsRightToLeft
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.IsRightToLeft;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.IsRightToLeft = value;
			}
		}

		/// <summary>
		/// Indicates whether cells are protected.
		/// </summary>
		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0006012C File Offset: 0x0005F12C
		public bool IsCellProtection
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.IsCellProtection;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x00060174 File Offset: 0x0005F174
		internal bool InLoading
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.Loading;
			}
		}

		/// <summary>
		/// Indicates whether the workbook has been opened as Read-only.
		/// </summary>
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x000601BC File Offset: 0x0005F1BC
		public bool ReadOnly
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.ReadOnly;
			}
		}

		/// <summary>
		/// Indicates whether workbook changes have been saved. 
		/// </summary>
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x00060204 File Offset: 0x0005F204
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x0006024C File Offset: 0x0005F24C
		public bool IsSaved
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.Saved;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.Saved = value;
			}
		}

		/// <summary>
		/// Returns or sets the name of the default font.
		/// </summary>
		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00060294 File Offset: 0x0005F294
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x000602DC File Offset: 0x0005F2DC
		public string DefaultFontName
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.StandardFont;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.excelWorkbook.StandardFont = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00060324 File Offset: 0x0005F324
		internal XlsFont DefaultFont
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.DefaultFont;
			}
		}

		/// <summary>
		/// Returns or sets password to encrypt document.
		/// </summary>
		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0006036C File Offset: 0x0005F36C
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x000603B0 File Offset: 0x0005F3B0
		public string OpenPassword
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜆ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Returns or sets the default font size.
		/// </summary>
		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x000603F4 File Offset: 0x0005F3F4
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x0006043C File Offset: 0x0005F43C
		public double DefaultFontSize
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.StandardFontSize;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.excelWorkbook.StandardFontSize = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00060484 File Offset: 0x0005F484
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x000604C8 File Offset: 0x0005F4C8
		internal InternalLicense InternalLicense
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜅ;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// onverts column width in characters into column width in pixels.
		/// </summary>
		/// <param name="columnWidth">Column width in characters.</param>
		/// <returns>Column width in pixels.</returns>
		// Token: 0x060009C8 RID: 2504 RVA: 0x0006050C File Offset: 0x0005F50C
		public double ColumnWidthToPixels(double columnWidth)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.excelWorkbook.FileWidthToPixels(columnWidth);
		}

		/// <summary>
		/// Converts column width in pixels into column width in characters.
		/// </summary>
		/// <param name="pixels">Column width in pixels.</param>
		/// <returns>Column width in characters.</returns>
		// Token: 0x060009C9 RID: 2505 RVA: 0x00060554 File Offset: 0x0005F554
		public double PixelsToColumnWidth(double pixels)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.excelWorkbook.PixelsToWidth(pixels);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0006059C File Offset: 0x0005F59C
		public void Protect(string password)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.PasswordToOpen = password;
			this.excelWorkbook.Protect(true, true);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000605F0 File Offset: 0x0005F5F0
		public void UnProtect()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.excelWorkbook.PasswordToOpen = string.Empty;
			this.excelWorkbook.Unprotect();
		}

		/// <summary>
		/// Gets excel color from workbook palette.
		/// </summary>
		/// <param name="color">Index from palette array.</param>
		/// <returns>RGB Color.</returns>
		// Token: 0x060009CC RID: 2508 RVA: 0x00060648 File Offset: 0x0005F648
		public Color GetPaletteColor(ExcelColors color)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.excelWorkbook.GetPaletteColor(color);
		}

		/// <summary>
		/// Replaces cell's value by specified value.
		/// </summary>
		/// <param name="oldValue">Value to replace.</param>
		/// <param name="newValue">New value</param>
		// Token: 0x060009CD RID: 2509 RVA: 0x00060690 File Offset: 0x0005F690
		public void Replace(string oldValue, string newValue)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.excelWorkbook.Replace(oldValue, newValue);
		}

		/// <summary>
		/// Replaces cell's value by specified value.
		/// </summary>
		/// <param name="oldValue">Value to replace.</param>
		/// <param name="newValue">New value</param>
		// Token: 0x060009CE RID: 2510 RVA: 0x000606D8 File Offset: 0x0005F6D8
		public void Replace(string oldValue, DateTime newValue)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.Replace(oldValue, newValue);
		}

		/// <summary>
		/// Replaces cell's value by specified value..
		/// </summary>
		/// <param name="oldValue">Value to replace.</param>
		/// <param name="newValue">New value.</param>
		// Token: 0x060009CF RID: 2511 RVA: 0x00060720 File Offset: 0x0005F720
		public void Replace(string oldValue, double newValue)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.Replace(oldValue, newValue);
		}

		/// <summary>
		/// Replaces cell's value from array.
		/// </summary>
		/// <param name="oldValue">Value to replace.</param>
		/// <param name="newValues">New values.</param>
		/// <param name="isVertical">
		/// Indicates whether new values should be inserted vertically.
		/// </param>
		// Token: 0x060009D0 RID: 2512 RVA: 0x00060768 File Offset: 0x0005F768
		public void Replace(string oldValue, string[] newValues, bool isVertical)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.Replace(oldValue, newValues, isVertical);
		}

		/// <summary>
		/// Replaces cell's value from array.
		/// </summary>
		/// <param name="oldValue">Value to replace.</param>
		/// <param name="newValues">New values.</param>
		/// <param name="isVertical">
		/// Indicates whether new values should be inserted vertically.
		/// </param>
		// Token: 0x060009D1 RID: 2513 RVA: 0x000607B4 File Offset: 0x0005F7B4
		public void Replace(string oldValue, int[] newValues, bool isVertical)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.Replace(oldValue, newValues, isVertical);
		}

		/// <summary>
		/// Replaces cell's value from array.
		/// </summary>
		/// <param name="oldValue">Value to replace.</param>
		/// <param name="newValues">New values.</param>
		/// <param name="isVertical">
		/// Indicates whether new values should be inserted vertically.
		/// </param>
		// Token: 0x060009D2 RID: 2514 RVA: 0x00060800 File Offset: 0x0005F800
		public void Replace(string oldValue, double[] newValues, bool isVertical)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.Replace(oldValue, newValues, isVertical);
		}

		/// <summary>
		/// Replaces cell's value from data table values.
		/// </summary>
		/// <param name="oldValue">Value to replace.</param>
		/// <param name="newValues">New data.</param>
		/// <param name="includeColumnName">Indicates whether includes column name.</param>
		// Token: 0x060009D3 RID: 2515 RVA: 0x0006084C File Offset: 0x0005F84C
		public void Replace(string oldValue, DataTable newValues, bool includeColumnName)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.Replace(oldValue, newValues, includeColumnName);
		}

		/// <summary>
		/// Replaces cell's value from data column values.
		/// </summary>
		/// <param name="oldValue">Value to replace.</param>
		/// <param name="newValues">New data.</param>
		/// <param name="includeColumnName">Indicates whether includes column name.</param>
		// Token: 0x060009D4 RID: 2516 RVA: 0x00060898 File Offset: 0x0005F898
		public void Replace(string oldValue, DataColumn newValues, bool includeColumnName)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.Replace(oldValue, newValues, includeColumnName);
		}

		/// <summary>
		/// Updates formulas.
		/// </summary>
		/// <param name="sourceRange">Source range.</param>
		/// <param name="destRange">Destination range.</param>
		// Token: 0x060009D5 RID: 2517 RVA: 0x000608E4 File Offset: 0x0005F8E4
		public void UpdateFormula(CellRange sourceRange, CellRange destRange)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.excelWorkbook.UpdateFormula(sourceRange, destRange);
		}

		/// <summary>
		/// Indicates whether the workbook contains specified font.
		/// </summary>
		/// <param name="font"></param>
		/// <returns></returns>
		// Token: 0x060009D6 RID: 2518 RVA: 0x0006092C File Offset: 0x0005F92C
		public bool ContainsFont(ExcelFont font)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.excelWorkbook.ContainsFont(font.Font);
		}

		/// <summary>
		/// Resets the color palette to the default colors. 
		/// </summary>
		// Token: 0x060009D7 RID: 2519 RVA: 0x00060978 File Offset: 0x0005F978
		public void ResetPalette()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.excelWorkbook.ResetPalette();
		}

		/// <summary>
		/// Find best matching Color in workbook palette. 
		/// </summary>
		/// <param name="color">Color to search for.</param>
		/// <returns>Workbook palette color.</returns>
		// Token: 0x060009D8 RID: 2520 RVA: 0x000609C0 File Offset: 0x0005F9C0
		public ExcelColors GetMatchingColor(Color color)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.excelWorkbook.GetNearestColor(color);
		}

		/// <summary>
		/// Find best matching Color in workbook palette.
		/// </summary>
		/// <param name="r">Red color.</param>
		/// <param name="g">Green color.</param>
		/// <param name="b">Blue color.</param>
		/// <returns>Workbook palette color.</returns>
		// Token: 0x060009D9 RID: 2521 RVA: 0x00060A08 File Offset: 0x0005FA08
		public ExcelColors GetMatchingColor(int r, int g, int b)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.excelWorkbook.GetNearestColor(r, g, b);
		}

		/// <summary>
		/// Finds the cell with the input bool.
		/// </summary>
		/// <param name="boolValue">Bool value to search for</param>
		/// <returns>Found ranges</returns>
		// Token: 0x060009DA RID: 2522 RVA: 0x00060A54 File Offset: 0x0005FA54
		public CellRange[] FindAllBool(bool boolValue)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.excelWorkbook.FindAll(boolValue);
		}

		/// <summary>
		/// Finds the cell with the input datetime.
		/// </summary>
		/// <param name="dateTimeValue">Datetime value to search for.</param>
		/// <returns>Found ranges.</returns>
		// Token: 0x060009DB RID: 2523 RVA: 0x00060A9C File Offset: 0x0005FA9C
		public CellRange[] FindAllDateTime(DateTime dateTimeValue)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.excelWorkbook.FindAll(dateTimeValue);
		}

		/// <summary>
		/// Finds the cell with the input double.
		/// </summary>
		/// <param name="doubleValue">Double value to search for.</param>
		/// <param name="formulaValue">Indicates whether includes formula value to search for.</param>
		/// <returns>Found ranges.</returns>
		// Token: 0x060009DC RID: 2524 RVA: 0x00060AE4 File Offset: 0x0005FAE4
		public CellRange[] FindAllNumber(double doubleValue, bool formulaValue)
		{
			if (formulaValue)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.excelWorkbook.FindAll(doubleValue, FindType.Number | FindType.FormulaValue);
			}
			IL_0042:
			return this.excelWorkbook.FindAll(doubleValue, FindType.Number);
		}

		/// <summary>
		/// Finds the cell with the input string.
		/// </summary>
		/// <param name="stringValue">String value to search for</param>
		/// <param name="formula">Indicates whether includes formula to search for.</param>
		/// <param name="formulaValue">Indicates whether includes formula value to search for.</param>
		/// <returns>Found ranges.</returns>
		// Token: 0x060009DD RID: 2525 RVA: 0x00060B44 File Offset: 0x0005FB44
		public CellRange[] FindAllString(string stringValue, bool formula, bool formulaValue)
		{
			FindType findType;
			for (;;)
			{
				findType = FindType.Text;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_004E;
					case 1:
						if (formula)
						{
							num = 2;
							continue;
						}
						goto IL_004E;
					case 2:
						if (true)
						{
						}
						findType |= FindType.Formula | FindType.FormulaStringValue;
						goto IL_0071;
					case 3:
						findType |= FindType.FormulaValue;
						num = 5;
						continue;
					case 4:
						if (formulaValue)
						{
							num = 3;
							continue;
						}
						goto IL_007B;
					case 5:
						goto IL_007B;
					}
					break;
					IL_004E:
					num = 4;
					continue;
					IL_0071:
					num = 0;
					continue;
					IL_007B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						goto IL_0091;
					}
				}
			}
			IL_0091:
			if (false)
			{
			}
			return this.excelWorkbook.FindAll(stringValue, findType);
		}

		/// <summary>
		/// Finds the cell with the input time span.
		/// </summary>
		/// <param name="timeSpanValue"></param>
		/// <returns>Found ranges.</returns>
		// Token: 0x060009DE RID: 2526 RVA: 0x00060BF8 File Offset: 0x0005FBF8
		public CellRange[] FindAllTimeSpan(TimeSpan timeSpanValue)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.excelWorkbook.FindAll(timeSpanValue);
		}

		/// <summary>
		/// Finds the cell with the input bool.
		/// </summary>
		/// <param name="boolValue">Bool value to search for.</param>
		/// <returns>Found range.</returns>
		// Token: 0x060009DF RID: 2527 RVA: 0x00060C40 File Offset: 0x0005FC40
		public CellRange FindBool(bool boolValue)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return (CellRange)this.excelWorkbook.FindOne(boolValue);
		}

		/// <summary>
		/// Finds the cell with the input datetime.
		/// </summary>
		/// <param name="dateTimeValue">Datetime value to search for.</param>
		/// <returns>Found range.</returns>
		// Token: 0x060009E0 RID: 2528 RVA: 0x00060C8C File Offset: 0x0005FC8C
		public CellRange FindDateTime(DateTime dateTimeValue)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return (CellRange)this.excelWorkbook.FindOne(dateTimeValue);
		}

		/// <summary>
		/// Finds the cell with the input number.
		/// </summary>
		/// <param name="doubleValue">Double value to search for.</param>
		/// <param name="formulaValue">Indicates whether includes formula value to search for.</param>
		/// <returns>Found range.</returns>
		// Token: 0x060009E1 RID: 2529 RVA: 0x00060CD8 File Offset: 0x0005FCD8
		public CellRange FindNumber(double doubleValue, bool formulaValue)
		{
			if (formulaValue)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0047;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.excelWorkbook.FindOne(doubleValue, FindType.Number | FindType.FormulaValue) as CellRange;
			}
			IL_0047:
			return this.excelWorkbook.FindOne(doubleValue, FindType.Number) as CellRange;
		}

		/// <summary>
		/// Finds the cell with the input string.
		/// </summary>
		/// <param name="stringValue">String value to search for.</param>
		/// <param name="formula">Indicates whether includes formula to search for.</param>
		/// <param name="formulaValue">Indicates whether includes formula value to search for.</param>
		/// <returns>Found range.</returns>
		// Token: 0x060009E2 RID: 2530 RVA: 0x00060D40 File Offset: 0x0005FD40
		public CellRange FindString(string stringValue, bool formula, bool formulaValue)
		{
			FindType findType;
			for (;;)
			{
				findType = FindType.Text;
				if (true)
				{
				}
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (formulaValue)
						{
							num = 2;
							continue;
						}
						goto IL_007B;
					case 1:
						goto IL_004E;
					case 2:
						findType |= FindType.FormulaValue;
						num = 3;
						continue;
					case 3:
						goto IL_007B;
					case 4:
						if (formula)
						{
							num = 5;
							continue;
						}
						goto IL_004E;
					case 5:
						findType |= FindType.Formula | FindType.FormulaStringValue;
						goto IL_0071;
					}
					break;
					IL_004E:
					num = 0;
					continue;
					IL_0071:
					num = 1;
					continue;
					IL_007B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						goto IL_0091;
					}
				}
			}
			IL_0091:
			if (false)
			{
			}
			return this.excelWorkbook.FindOne(stringValue, findType) as CellRange;
		}

		/// <summary>
		/// Finds the cell with the input time span.
		/// </summary>
		/// <param name="timeSpanValue">Time span value to search for.</param>
		/// <returns>Found range.</returns>
		// Token: 0x060009E3 RID: 2531 RVA: 0x00060DF8 File Offset: 0x0005FDF8
		public CellRange FindTimeSpan(TimeSpan timeSpanValue)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.excelWorkbook.FindOne(timeSpanValue) as CellRange;
		}

		// Token: 0x040001CD RID: 461
		private MarkerDesigner ᜀ;

		// Token: 0x040001CE RID: 462
		private spr\u2602 ᜁ;

		// Token: 0x040001CF RID: 463
		private float \u25D9\u0081\u009A\u007F;

		// Token: 0x040001D0 RID: 464
		private spr\u2158 ᜂ;

		// Token: 0x040001D1 RID: 465
		private bool[] \u25D8\u0081\u0081ª;

		// Token: 0x040001D2 RID: 466
		private float[] \u2609\u009E\u00B0\u009F;

		// Token: 0x040001D3 RID: 467
		internal XlsWorkbook ᜃ;

		// Token: 0x040001D4 RID: 468
		private spr\u1DA0 ᜄ;

		// Token: 0x040001D5 RID: 469
		private InternalLicense ᜅ;

		// Token: 0x040001D6 RID: 470
		private string ᜆ = string.Empty;
	}
}
