using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000423 RID: 1059
[DefaultMember("Item")]
internal class sprᬭ : CollectionExtended<object>, IWorkbooks
{
	// Token: 0x06003FE3 RID: 16355 RVA: 0x0023E828 File Offset: 0x0023D828
	public new IWorkbook ᜀ(int A_0)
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
		return (IWorkbook)base.InnerList[A_0];
	}

	// Token: 0x06003FE4 RID: 16356 RVA: 0x0023E874 File Offset: 0x0023D874
	public new IWorkbook ᜀ(string[] A_0)
	{
		int num = 2;
		int num2 = 6;
		XlsWorkbook xlsWorkbook;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006B;
			case 1:
				goto IL_00C1;
			case 2:
			{
				if (A_0.Length == 0)
				{
					num2 = 5;
					continue;
				}
				xlsWorkbook = base.AppImplementation.ᜀ(this, A_0.Length, base.AppImplementation.ᜋ());
				int num3 = 0;
				num2 = 1;
				continue;
			}
			case 3:
				goto IL_00C1;
			case 4:
			{
				int num3;
				if (num3 >= A_0.Length)
				{
					num2 = 7;
					continue;
				}
				xlsWorkbook.Worksheets[num3].Name = A_0[num3];
				num3++;
				num2 = 3;
				continue;
			}
			case 5:
				goto IL_00FA;
			case 7:
				goto IL_00DD;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C1:
				num2 = 4;
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 0;
				}
				else
				{
					num2 = 2;
				}
				break;
			}
		}
		IL_006B:
		throw new ArgumentNullException(RecordTableEnumerator.b("嘷嬹儻嬽㌿", num));
		IL_00DD:
		base.Add(xlsWorkbook);
		xlsWorkbook.Activate();
		return xlsWorkbook;
		IL_00FA:
		throw new ArgumentException(RecordTableEnumerator.b("琷弹崻䴽㐿扁⭃⡅ⵇ橉≋⽍㵏㝑瑓㭕ⵗ⥙⡛繝՟\u1a61\u0d63ᕥᱧᥩ䉫", num));
	}

	// Token: 0x06003FE5 RID: 16357 RVA: 0x0023E9B8 File Offset: 0x0023D9B8
	public new IWorkbook ᜁ(int A_0)
	{
		int num = 14;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 >= 0)
			{
				XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, base.AppImplementation.ᜋ());
				base.Add(xlsWorkbook);
				xlsWorkbook.Activate();
				return xlsWorkbook;
			}
			break;
		}
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋\u0d4d㽏❑㩓≕", num), RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋\u0d4d㽏❑㩓≕硗㝙⥛ⵝᑟ䉡٣\u0365䡧൩ṫ୭ᅯٱᅳѵ塷\u0e79ᑻώ\uee7fꊁﺃ\ue385慎\ue589ꊋ", num));
	}

	// Token: 0x06003FE6 RID: 16358 RVA: 0x0023EA4C File Offset: 0x0023DA4C
	public new IWorkbook ᜀ()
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
		XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, base.AppImplementation.ᜋ());
		base.Add(xlsWorkbook);
		xlsWorkbook.Activate();
		return xlsWorkbook;
	}

	// Token: 0x06003FE7 RID: 16359 RVA: 0x0023EAB0 File Offset: 0x0023DAB0
	public IWorkbook ᜃ()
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
		return this.ᜀ(null, base.AppImplementation.ᜋ());
	}

	// Token: 0x06003FE8 RID: 16360 RVA: 0x0023EB00 File Offset: 0x0023DB00
	public new IWorkbook ᜀ(ExcelVersion A_0)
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
		return this.ᜀ(null, A_0);
	}

	// Token: 0x06003FE9 RID: 16361 RVA: 0x0023EB44 File Offset: 0x0023DB44
	public new IWorkbook ᜂ(string A_0)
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
		return this.ᜀ(A_0, ExcelParseOptions.Default, base.AppImplementation.ᜋ());
	}

	// Token: 0x06003FEA RID: 16362 RVA: 0x0023EB94 File Offset: 0x0023DB94
	public new IWorkbook ᜀ(string A_0, ExcelVersion A_1)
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
		return this.ᜀ(A_0, ExcelParseOptions.Default, A_1);
	}

	// Token: 0x06003FEB RID: 16363 RVA: 0x0023EBD8 File Offset: 0x0023DBD8
	public new IWorkbook ᜂ(string A_0, ExcelParseOptions A_1)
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
		return this.ᜀ(A_0, A_1, base.AppImplementation.ᜋ());
	}

	// Token: 0x06003FEC RID: 16364 RVA: 0x0023EC28 File Offset: 0x0023DC28
	public new IWorkbook ᜀ(string A_0, ExcelParseOptions A_1, ExcelVersion A_2)
	{
		XlsWorkbook xlsWorkbook;
		for (;;)
		{
			xlsWorkbook = null;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 == null)
					{
						num = 1;
						continue;
					}
					xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, A_1, A_2);
					num = 2;
					continue;
				case 1:
					goto IL_0037;
				case 2:
					goto IL_0051;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0037;
					default:
						goto IL_007F;
					}
					break;
				}
				break;
				IL_0037:
				xlsWorkbook = base.AppImplementation.ᜀ(this, A_2);
				num = 3;
			}
		}
		IL_0051:
		goto IL_008F;
		IL_007F:
		if (true)
		{
		}
		if (false)
		{
		}
		IL_008F:
		base.Add(xlsWorkbook);
		xlsWorkbook.Activate();
		xlsWorkbook.Worksheets[0].Activate();
		return xlsWorkbook;
	}

	// Token: 0x06003FED RID: 16365 RVA: 0x0023ECE4 File Offset: 0x0023DCE4
	public new IWorkbook ᜀ(string A_0)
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
		return this.ᜁ(A_0, base.AppImplementation.ᜋ());
	}

	// Token: 0x06003FEE RID: 16366 RVA: 0x0023ED34 File Offset: 0x0023DD34
	public new IWorkbook ᜁ(string A_0, ExcelVersion A_1)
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
		XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, A_1);
		xlsWorkbook.InternalSaved = true;
		base.Add(xlsWorkbook);
		return xlsWorkbook;
	}

	// Token: 0x06003FEF RID: 16367 RVA: 0x0023ED90 File Offset: 0x0023DD90
	public new IWorkbook ᜀ(Stream A_0, string A_1, int A_2, int A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, null, null, base.AppImplementation.ᜋ());
	}

	// Token: 0x06003FF0 RID: 16368 RVA: 0x0023EDE4 File Offset: 0x0023DDE4
	public new IWorkbook ᜀ(string A_0, string A_1, int A_2, int A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, null);
	}

	// Token: 0x06003FF1 RID: 16369 RVA: 0x0023EE2C File Offset: 0x0023DE2C
	public new IWorkbook ᜀ(string A_0, string A_1, int A_2, int A_3, Encoding A_4)
	{
		int num = 10;
		int num2 = 2;
		IWorkbook workbook;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_010B;
			case 1:
			{
				if (A_0.Length == 0)
				{
					num2 = 0;
					continue;
				}
				FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.Read);
				num2 = 4;
				continue;
			}
			case 3:
				goto IL_0045;
			case 4:
				try
				{
					FileStream fileStream;
					XlsWorkbook xlsWorkbook = (XlsWorkbook)this.ᜀ(fileStream, A_1, A_2, A_3, A_0, A_4, base.AppImplementation.ᜋ());
					xlsWorkbook.FullFileName = Path.GetFullPath(A_0);
					xlsWorkbook.InternalSaved = true;
					workbook = xlsWorkbook;
					goto IL_0127;
				}
				finally
				{
					num2 = 1;
					for (;;)
					{
						FileStream fileStream;
						switch (num2)
						{
						case 0:
							((IDisposable)fileStream).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_00BA;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_00BA:;
				}
				goto IL_00BD;
				IL_0127:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_013D;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0045:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("☿⭁⡃⍅ه⭉⅋⭍", num));
		IL_00BD:
		throw new ArgumentException(RecordTableEnumerator.b("☿⭁⡃⍅ه⭉⅋⭍", num));
		IL_010B:
		goto IL_00BD;
		IL_013D:
		if (false)
		{
		}
		return workbook;
	}

	// Token: 0x06003FF2 RID: 16370 RVA: 0x0023EF90 File Offset: 0x0023DF90
	private new IWorkbook ᜀ(Stream A_0, string A_1, int A_2, int A_3, string A_4, Encoding A_5, ExcelVersion A_6)
	{
		int num = 13;
		int num2 = 5;
		for (;;)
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
				switch (num2)
				{
				case 0:
					if (A_1.Length == 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00DD;
				case 1:
					goto IL_0084;
				case 2:
					goto IL_00DB;
				case 3:
					goto IL_006A;
				case 4:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 0;
					continue;
				case 5:
					if (true)
					{
					}
					break;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("あㅄ㕆ⱈ⩊⁌", num));
		IL_0084:
		throw new ArgumentException(RecordTableEnumerator.b("あ⁄㝆⡈㥊ⱌ㭎㹐⅒", num));
		IL_00DB:
		throw new ArgumentNullException(RecordTableEnumerator.b("あ⁄㝆⡈㥊ⱌ㭎㹐⅒", num));
		IL_00DD:
		XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, A_1, A_2, A_3, A_6, A_4, A_5);
		base.Add(xlsWorkbook);
		return xlsWorkbook;
	}

	// Token: 0x06003FF3 RID: 16371 RVA: 0x0023F09C File Offset: 0x0023E09C
	public new IWorkbook ᜀ(Stream A_0, string A_1)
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
		return this.ᜀ(A_0, A_1, 1, 1);
	}

	// Token: 0x06003FF4 RID: 16372 RVA: 0x0023F0E4 File Offset: 0x0023E0E4
	public new IWorkbook ᜁ(string A_0, string A_1)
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
		return this.ᜀ(A_0, A_1, 1, 1);
	}

	// Token: 0x06003FF5 RID: 16373 RVA: 0x0023F12C File Offset: 0x0023E12C
	public new IWorkbook ᜀ(string A_0, ExcelParseOptions A_1)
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
		XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, A_1, false, null, base.AppImplementation.ᜋ());
		base.Add(xlsWorkbook);
		return xlsWorkbook;
	}

	// Token: 0x06003FF6 RID: 16374 RVA: 0x0023F18C File Offset: 0x0023E18C
	public new IWorkbook ᜀ(string A_0, ExcelParseOptions A_1, bool A_2, string A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, base.AppImplementation.ᜋ());
	}

	// Token: 0x06003FF7 RID: 16375 RVA: 0x0023F1E0 File Offset: 0x0023E1E0
	public new IWorkbook ᜀ(string A_0, ExcelParseOptions A_1, bool A_2, string A_3, ExcelVersion A_4)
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
		XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, A_1, A_2, A_3, A_4);
		base.Add(xlsWorkbook);
		return xlsWorkbook;
	}

	// Token: 0x06003FF8 RID: 16376 RVA: 0x0023F238 File Offset: 0x0023E238
	public new IWorkbook ᜀ(Stream A_0, ExcelParseOptions A_1, bool A_2, string A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, base.AppImplementation.ᜋ());
	}

	// Token: 0x06003FF9 RID: 16377 RVA: 0x0023F28C File Offset: 0x0023E28C
	public new IWorkbook ᜀ(Stream A_0, ExcelParseOptions A_1, bool A_2, string A_3, ExcelVersion A_4)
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
		XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, A_1, A_2, A_3, A_4);
		base.Add(xlsWorkbook);
		return xlsWorkbook;
	}

	// Token: 0x06003FFA RID: 16378 RVA: 0x0023F2E4 File Offset: 0x0023E2E4
	public new IWorkbook ᜀ(Stream A_0, ExcelParseOptions A_1, bool A_2, string A_3, ExcelOpenType A_4)
	{
		int num = 10;
		for (;;)
		{
			A_4 = this.ᜀ(A_0, A_4);
			ExcelOpenType excelOpenType = A_4;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0077;
				case 1:
					switch (excelOpenType)
					{
					case ExcelOpenType.CSV:
						goto IL_00BF;
					case ExcelOpenType.SpreadsheetML:
						goto IL_006E;
					case ExcelOpenType.BIFF:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0077;
						default:
							goto IL_00A4;
						}
						break;
					case ExcelOpenType.SpreadsheetML2007:
						goto IL_0061;
					case ExcelOpenType.SpreadsheetML2010:
						goto IL_0081;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_007F;
				}
				break;
				IL_0077:
				num2 = 2;
			}
		}
		IL_0061:
		return this.ᜀ(A_0, A_1, A_2, A_3, ExcelVersion.Version2007);
		IL_006E:
		return this.ᜀ(A_0, XmlOpenType.MSExcel);
		IL_007F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⼿㉁⅃⡅᱇㍉㱋⭍", num));
		IL_0081:
		return this.ᜀ(A_0, A_1, A_2, A_3, ExcelVersion.Version2010);
		IL_00A4:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ(A_0, A_1, A_2, A_3, ExcelVersion.Version97to2003);
		IL_00BF:
		return this.ᜀ(A_0, base.AppImplementation.\u1714());
	}

	// Token: 0x06003FFB RID: 16379 RVA: 0x0023F3D8 File Offset: 0x0023E3D8
	public new IWorkbook ᜀ(Stream A_0)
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
		return this.ᜀ(A_0, base.AppImplementation.ᜋ());
	}

	// Token: 0x06003FFC RID: 16380 RVA: 0x0023F428 File Offset: 0x0023E428
	public new IWorkbook ᜀ(Stream A_0, ExcelVersion A_1)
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
		return this.ᜀ(A_0, A_1, ExcelParseOptions.Default);
	}

	// Token: 0x06003FFD RID: 16381 RVA: 0x0023F46C File Offset: 0x0023E46C
	public new IWorkbook ᜀ(Stream A_0, ExcelVersion A_1, ExcelParseOptions A_2)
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
		XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, A_1, A_2);
		base.Add(xlsWorkbook);
		return xlsWorkbook;
	}

	// Token: 0x06003FFE RID: 16382 RVA: 0x0023F4C0 File Offset: 0x0023E4C0
	public new IWorkbook ᜀ(Stream A_0, ExcelParseOptions A_1)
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
		XlsWorkbook xlsWorkbook = base.AppImplementation.ᜀ(this, A_0, A_1, base.AppImplementation.ᜋ());
		base.Add(xlsWorkbook);
		return xlsWorkbook;
	}

	// Token: 0x06003FFF RID: 16383 RVA: 0x0023F520 File Offset: 0x0023E520
	public new IWorkbook ᜀ(string A_0, ExcelOpenType A_1)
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
		return this.ᜁ(A_0, A_1, ExcelParseOptions.Default);
	}

	// Token: 0x06004000 RID: 16384 RVA: 0x0023F564 File Offset: 0x0023E564
	public new IWorkbook ᜁ(string A_0, ExcelOpenType A_1, ExcelParseOptions A_2)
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
		return this.ᜀ(A_0, A_1, base.AppImplementation.ᜋ(), A_2);
	}

	// Token: 0x06004001 RID: 16385 RVA: 0x0023F5B4 File Offset: 0x0023E5B4
	public new IWorkbook ᜀ(string A_0, ExcelOpenType A_1, ExcelVersion A_2)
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
		return this.ᜀ(A_0, A_1, A_2, ExcelParseOptions.Default);
	}

	// Token: 0x06004002 RID: 16386 RVA: 0x0023F5FC File Offset: 0x0023E5FC
	public new IWorkbook ᜀ(string A_0, ExcelOpenType A_1, ExcelVersion A_2, ExcelParseOptions A_3)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				FileStream fileStream;
				switch (num2)
				{
				case 0:
					goto IL_00F1;
				case 2:
					try
					{
						if (true)
						{
						}
						string currentDirectory = Environment.CurrentDirectory;
						A_0 = Path.GetFullPath(A_0);
						Environment.CurrentDirectory = Path.GetDirectoryName(A_0);
						XlsWorkbook xlsWorkbook = (XlsWorkbook)this.ᜀ(fileStream, A_1, A_0, A_2, A_3);
						xlsWorkbook.FullFileName = Path.GetFullPath(A_0);
						Environment.CurrentDirectory = currentDirectory;
						return xlsWorkbook;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00EE;
							case 2:
								((IDisposable)fileStream).Dispose();
								num2 = 0;
								continue;
							}
							if (fileStream == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_00EE:;
					}
					goto IL_00F1;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (!File.Exists(A_0))
					{
						goto IL_0116;
					}
					break;
				}
				num2 = 0;
				continue;
				IL_00F1:
				fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.Read);
				num2 = 2;
			}
			IL_0116:
			throw new FileNotFoundException(RecordTableEnumerator.b("社⡀⽂⁄杆⩈⑊㡌⍎㕐獒㭔㡖ⵘ筚㽜㩞䅠բ\u0a64ቦݨཪ䍬佮ⅰὲ\u1074ᙶ\u0a78Ṻ嵼ॾ\ue480\uf182\uec84\ue186\uf088ꮊ歷\ue78e\uf490뎒\uf394ﺖ\uf598ﺚ붜\uef9e삠힢춤覦", num));
		}
		}
	}

	// Token: 0x06004003 RID: 16387 RVA: 0x0023F744 File Offset: 0x0023E744
	public new IWorkbook ᜀ(string A_0, ExcelParseOptions A_1, bool A_2, string A_3, ExcelOpenType A_4)
	{
		int num = 7;
		for (;;)
		{
			FileStream fileStream;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.Read);
				break;
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					ExcelOpenType excelOpenType;
					switch (excelOpenType)
					{
					case ExcelOpenType.CSV:
						goto IL_0051;
					case ExcelOpenType.SpreadsheetML:
						goto IL_00CD;
					case ExcelOpenType.BIFF:
						goto IL_0064;
					case ExcelOpenType.SpreadsheetML2007:
						goto IL_0071;
					case ExcelOpenType.SpreadsheetML2010:
						goto IL_00D6;
					default:
						num2 = 2;
						continue;
					}
					break;
				}
				case 1:
					goto IL_00EE;
				case 2:
					num2 = 1;
					continue;
				case 3:
				{
					try
					{
						if (true)
						{
						}
						A_4 = this.ᜀ(fileStream, A_4);
						goto IL_00F0;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)fileStream).Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_00CA;
							}
							if (fileStream == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_00CA:;
					}
					goto IL_00CD;
					IL_00F0:
					ExcelOpenType excelOpenType = A_4;
					num2 = 0;
					continue;
				}
				}
				break;
			}
		}
		IL_0051:
		return this.ᜁ(A_0, base.AppImplementation.\u1714());
		IL_0064:
		return this.ᜀ(A_0, A_1, A_2, A_3, ExcelVersion.Version97to2003);
		IL_0071:
		return this.ᜀ(A_0, A_1, A_2, A_3, ExcelVersion.Version2007);
		IL_00CD:
		return this.ᜀ(A_0, XmlOpenType.MSExcel);
		IL_00D6:
		return this.ᜀ(A_0, A_1, A_2, A_3, ExcelVersion.Version2010);
		IL_00EE:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("刼伾⑀ⵂᅄ㹆㥈⹊", num));
	}

	// Token: 0x06004004 RID: 16388 RVA: 0x0023F8A4 File Offset: 0x0023E8A4
	public new IWorkbook ᜁ(Stream A_0, ExcelOpenType A_1)
	{
		int num = 4;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				ExcelOpenType excelOpenType;
				switch (excelOpenType)
				{
				case ExcelOpenType.CSV:
					goto IL_0068;
				case ExcelOpenType.SpreadsheetML:
					goto IL_007B;
				case ExcelOpenType.BIFF:
					goto IL_00E8;
				case ExcelOpenType.SpreadsheetML2007:
					goto IL_00DF;
				case ExcelOpenType.SpreadsheetML2010:
					goto IL_00C2;
				default:
					num2 = 3;
					continue;
				}
				break;
			}
			case 2:
				goto IL_0066;
			case 3:
				num2 = 4;
				continue;
			case 4:
				goto IL_00FC;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					A_1 = this.ᜀ(A_0, A_1);
					ExcelOpenType excelOpenType = A_1;
					num2 = 0;
				}
				break;
			}
		}
		IL_0066:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹䠻䰽┿⍁⥃", num));
		IL_0068:
		return this.ᜀ(A_0, base.ReservedHandle.\u1718());
		IL_007B:
		return this.ᜀ(A_0, XmlOpenType.MSExcel);
		IL_00C2:
		return this.ᜀ(A_0, ExcelVersion.Version2010);
		IL_00DF:
		return this.ᜀ(A_0, ExcelVersion.Version2007);
		IL_00E8:
		return this.ᜀ(A_0, ExcelVersion.Version97to2003);
		IL_00FC:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唹䰻嬽⸿ᙁ㵃㙅ⵇ", num));
	}

	// Token: 0x06004005 RID: 16389 RVA: 0x0023F9C4 File Offset: 0x0023E9C4
	public new IWorkbook ᜀ(Stream A_0, ExcelOpenType A_1, ExcelParseOptions A_2)
	{
		int num = 19;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				ExcelOpenType excelOpenType;
				switch (excelOpenType)
				{
				case ExcelOpenType.CSV:
					goto IL_0060;
				case ExcelOpenType.SpreadsheetML:
					goto IL_0073;
				case ExcelOpenType.BIFF:
					goto IL_00E8;
				case ExcelOpenType.SpreadsheetML2007:
					goto IL_00DF;
				case ExcelOpenType.SpreadsheetML2010:
					goto IL_00C2;
				default:
					num2 = 3;
					continue;
				}
				break;
			}
			case 1:
				goto IL_005E;
			case 3:
				num2 = 4;
				continue;
			case 4:
				goto IL_00FD;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				A_1 = this.ᜀ(A_0, A_1);
				ExcelOpenType excelOpenType = A_1;
				num2 = 0;
			}
		}
		IL_005E:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈㽊㽌⩎ぐ㹒", num));
		IL_0060:
		return this.ᜀ(A_0, base.ReservedHandle.\u1718());
		IL_0073:
		if (true)
		{
		}
		return this.ᜀ(A_0, XmlOpenType.MSExcel);
		IL_00C2:
		return this.ᜀ(A_0, ExcelVersion.Version2010);
		IL_00DF:
		return this.ᜀ(A_0, ExcelVersion.Version2007);
		IL_00E8:
		return this.ᜀ(A_0, ExcelVersion.Version97to2003, A_2);
		IL_00FD:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("♈㭊⡌ⅎՐ⩒╔㉖", num));
	}

	// Token: 0x06004006 RID: 16390 RVA: 0x0023FAE4 File Offset: 0x0023EAE4
	private new IWorkbook ᜀ(Stream A_0, ExcelOpenType A_1, string A_2, ExcelVersion A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, ExcelParseOptions.Default);
	}

	// Token: 0x06004007 RID: 16391 RVA: 0x0023FB2C File Offset: 0x0023EB2C
	private new IWorkbook ᜀ(Stream A_0, ExcelOpenType A_1, string A_2, ExcelVersion A_3, ExcelParseOptions A_4)
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
			{
				ExcelOpenType excelOpenType;
				switch (excelOpenType)
				{
				case ExcelOpenType.CSV:
					goto IL_003D;
				case ExcelOpenType.SpreadsheetML:
					goto IL_0056;
				case ExcelOpenType.BIFF:
					goto IL_00E8;
				case ExcelOpenType.SpreadsheetML2007:
					goto IL_00DD;
				case ExcelOpenType.SpreadsheetML2010:
					goto IL_00A2;
				default:
					num2 = 0;
					continue;
				}
				break;
			}
			case 2:
				goto IL_0106;
			case 3:
				goto IL_0038;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				A_1 = this.ᜀ(A_0, A_1);
				ExcelOpenType excelOpenType = A_1;
				num2 = 1;
			}
		}
		IL_0038:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝃㉅㩇⽉ⵋ⍍", num));
		IL_003D:
		return this.ᜀ(A_0, base.AppImplementation.\u1714(), 1, 1, A_2, null, A_3);
		IL_0056:
		if (true)
		{
		}
		return this.ᜀ(A_0, XmlOpenType.MSExcel);
		IL_00A2:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0038;
		default:
			if (false)
			{
			}
			return this.ᜀ(A_0, ExcelVersion.Version2010, A_4);
		}
		IL_00DD:
		return this.ᜀ(A_0, ExcelVersion.Version2007, A_4);
		IL_00E8:
		return this.ᜀ(A_0, ExcelVersion.Version97to2003);
		IL_0106:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭃㙅ⵇ⑉ᡋ㝍⁏㝑", num));
	}

	// Token: 0x06004008 RID: 16392 RVA: 0x0023FC54 File Offset: 0x0023EC54
	public new IWorkbook ᜀ(string A_0, XmlOpenType A_1)
	{
		int num = 14;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				try
				{
					FileStream fileStream;
					return this.ᜀ(fileStream, A_1);
				}
				finally
				{
					num2 = 0;
					for (;;)
					{
						FileStream fileStream;
						switch (num2)
						{
						case 1:
							goto IL_0089;
						case 2:
							((IDisposable)fileStream).Dispose();
							num2 = 1;
							continue;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_0089:;
				}
				goto IL_008C;
			case 2:
				IL_0038:
				goto IL_008C;
			}
			if (File.Exists(A_0))
			{
				num2 = 2;
				continue;
			}
			break;
			IL_008C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0038;
			default:
			{
				if (false)
				{
				}
				FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.Read);
				num2 = 1;
				break;
			}
			}
		}
		if (true)
		{
		}
		throw new FileNotFoundException(RecordTableEnumerator.b("Ƀ⽅⑇⽉汋❍⍏牑㩓㥕ⱗ穙㥛♝य़ᅡ\u1063䡥", num));
	}

	// Token: 0x06004009 RID: 16393 RVA: 0x0023FD50 File Offset: 0x0023ED50
	public new IWorkbook ᜀ(Stream A_0, XmlOpenType A_1)
	{
		int num = 5;
		if (A_0 == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䠺䤼䴾⑀≂⡄", num));
			}
		}
		XmlReader xmlReader = UtilityMethods.ᜀ(A_0, false);
		return this.ᜀ(xmlReader, A_1);
	}

	// Token: 0x0600400A RID: 16394 RVA: 0x0023FDC0 File Offset: 0x0023EDC0
	public new IWorkbook ᜀ(XmlReader A_0, XmlOpenType A_1)
	{
		int num = 8;
		int num2 = 3;
		XlsWorkbook xlsWorkbook;
		for (;;)
		{
			XmlTextReader xmlTextReader;
			switch (num2)
			{
			case 0:
				if (xmlTextReader != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0042;
			case 1:
				goto IL_0040;
			case 2:
				goto IL_0064;
			case 4:
				if (true)
				{
				}
				goto IL_0042;
			case 5:
				if (xlsWorkbook != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00BE;
			case 6:
				xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			xmlTextReader = A_0 as XmlTextReader;
			num2 = 0;
			continue;
			IL_0042:
			xlsWorkbook = new XlsWorkbook(base.AppImplementation, this, A_0, A_1);
			num2 = 5;
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0064:
		base.Add(xlsWorkbook);
		return xlsWorkbook;
		IL_00BE:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0040;
		default:
			if (false)
			{
			}
			throw new ApplicationException(RecordTableEnumerator.b("爽⼿⍁⁃晅ぇ❉⁋湍㙏㍑㵓㩕㵗㹙牛", num));
		}
	}

	// Token: 0x0600400B RID: 16395 RVA: 0x0023FEC4 File Offset: 0x0023EEC4
	public new IWorkbook ᜁ(string A_0)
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
		return this.ᜁ(A_0, ExcelParseOptions.Default);
	}

	// Token: 0x0600400C RID: 16396 RVA: 0x0023FF08 File Offset: 0x0023EF08
	public new IWorkbook ᜀ(string A_0, string A_1)
	{
		IWorkbook workbook;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return workbook;
		}
		if (false)
		{
		}
		FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		try
		{
			if (true)
			{
			}
			IWorkbook workbook2 = this.ᜀ(fileStream, A_1);
			(workbook2 as XlsWorkbook).ReadOnly = true;
			workbook = workbook2;
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008A;
				case 1:
					((IDisposable)fileStream).Dispose();
					num = 0;
					continue;
				}
				if (fileStream == null)
				{
					break;
				}
				num = 1;
			}
			IL_008A:;
		}
		return workbook;
	}

	// Token: 0x0600400D RID: 16397 RVA: 0x0023FFB4 File Offset: 0x0023EFB4
	public new IWorkbook ᜁ(string A_0, ExcelParseOptions A_1)
	{
		IWorkbook workbook2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			try
			{
				IWorkbook workbook = this.ᜀ(fileStream, A_1);
				(workbook as XlsWorkbook).ReadOnly = true;
				workbook2 = workbook;
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)fileStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_008A;
					}
					if (fileStream == null)
					{
						break;
					}
					num = 0;
				}
				IL_008A:;
			}
			break;
		}
		}
		return workbook2;
	}

	// Token: 0x0600400E RID: 16398 RVA: 0x00240060 File Offset: 0x0023F060
	public new IWorkbook ᜀ(string A_0, ExcelOpenType A_1, ExcelParseOptions A_2)
	{
		IWorkbook workbook;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			try
			{
				workbook = this.ᜀ(fileStream, A_1, A_2);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)fileStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_007D;
					}
					if (fileStream == null)
					{
						break;
					}
					num = 1;
				}
				IL_007D:;
			}
			break;
		}
		}
		return workbook;
	}

	// Token: 0x0600400F RID: 16399 RVA: 0x00240100 File Offset: 0x0023F100
	public new void ᜁ()
	{
		for (;;)
		{
			IWorkbook workbook = base.ReservedHandle.ᜂ();
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (workbook != null)
					{
						goto IL_0046;
					}
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						if (false)
						{
						}
						workbook.Close(true, null);
						num = 0;
						continue;
					}
					break;
				case 3:
				{
					int num2;
					if (num2 >= 0)
					{
						num = 6;
						continue;
					}
					return;
				}
				case 4:
					if (base.InnerList.Count > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
				{
					int num2 = base.InnerList.IndexOf(workbook);
					num = 3;
					continue;
				}
				case 6:
					num = 4;
					continue;
				}
				break;
				IL_0046:
				num = 5;
			}
		}
	}

	// Token: 0x06004010 RID: 16400 RVA: 0x002401E0 File Offset: 0x0023F1E0
	internal sprᬭ(spr\u1DF5 A_0, object A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06004011 RID: 16401 RVA: 0x002401F8 File Offset: 0x0023F1F8
	public new IWorkbook ᜂ()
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
		spr\u214D spr_u214D = base.AppImplementation.ᜪ();
		return spr_u214D.ᜀ(this);
	}

	// Token: 0x06004012 RID: 16402 RVA: 0x00240248 File Offset: 0x0023F248
	private new ExcelOpenType ᜀ(Stream A_0, ExcelOpenType A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 20;
			long position;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					bool flag = false;
					num2 = 7;
					continue;
				}
				case 1:
					try
					{
						MemoryStream memoryStream;
						A_1 = this.ᜀ(A_0, memoryStream, position);
						goto IL_0203;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							MemoryStream memoryStream;
							switch (num2)
							{
							case 0:
								goto IL_01EC;
							case 1:
								((IDisposable)memoryStream).Dispose();
								num2 = 0;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_01EC:;
					}
					goto IL_01EF;
				case 2:
					A_0.Position = position;
					A_1 = ExcelOpenType.SpreadsheetML2007;
					num2 = 5;
					continue;
				case 3:
				{
					int num3;
					if (num3 >= 8)
					{
						num2 = 9;
						continue;
					}
					goto IL_03A6;
				}
				case 4:
				{
					spr\u2496 spr_u = base.AppImplementation.ᜁ(A_0);
					if (true)
					{
					}
					num2 = 10;
					continue;
				}
				case 5:
					goto IL_0203;
				case 6:
					goto IL_0161;
				case 7:
					goto IL_03A6;
				case 8:
					goto IL_03A6;
				case 9:
				{
					int num4 = 0;
					num2 = 21;
					continue;
				}
				case 10:
					try
					{
						num2 = 1;
						for (;;)
						{
							ExcelOpenType excelOpenType;
							switch (num2)
							{
							case 0:
								num2 = 4;
								continue;
							case 2:
								goto IL_011C;
							case 3:
								excelOpenType = ExcelOpenType.SpreadsheetML2007;
								goto IL_0111;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_011C;
								default:
									if (false)
									{
									}
									excelOpenType = ExcelOpenType.BIFF;
									goto IL_0111;
								}
								break;
							}
							spr\u2496 spr_u;
							if (!spr\u2389.ᜃ(spr_u.ᜀ()))
							{
								num2 = 0;
								continue;
							}
							num2 = 3;
							continue;
							IL_0111:
							A_1 = excelOpenType;
							num2 = 2;
						}
						IL_011C:
						goto IL_0203;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							spr\u2496 spr_u;
							switch (num2)
							{
							case 0:
								goto IL_015E;
							case 1:
								spr_u.Dispose();
								num2 = 0;
								continue;
							}
							if (spr_u == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_015E:;
					}
					goto IL_0161;
				case 11:
					goto IL_0222;
				case 12:
				{
					bool flag;
					if (flag)
					{
						num2 = 4;
						continue;
					}
					int num3;
					byte[] array;
					MemoryStream memoryStream = new MemoryStream(array, 0, num3);
					num2 = 1;
					continue;
				}
				case 13:
					return A_1;
				case 14:
				{
					int num4;
					if (num4 >= 8)
					{
						num2 = 8;
						continue;
					}
					num2 = 16;
					continue;
				}
				case 15:
				{
					if (spr\u249E.ᜅ(A_0) == 67324752)
					{
						num2 = 2;
						continue;
					}
					A_0.Position = position;
					byte[] array = new byte[512];
					int num3 = A_0.Read(array, 0, 512);
					bool flag = true;
					num2 = 18;
					continue;
				}
				case 16:
				{
					int num4;
					byte[] array;
					if (sprᬭ.ᜄ[num4] != array[num4])
					{
						num2 = 0;
						continue;
					}
					num4++;
					num2 = 6;
					continue;
				}
				case 17:
					goto IL_0397;
				case 18:
				{
					int num3;
					if (num3 != 0)
					{
						num2 = 22;
						continue;
					}
					goto IL_0203;
				}
				case 19:
					if (A_0 == null)
					{
						num2 = 17;
						continue;
					}
					position = A_0.Position;
					num2 = 15;
					continue;
				case 21:
					goto IL_0161;
				case 22:
					num2 = 3;
					continue;
				case 23:
					if (A_1 == ExcelOpenType.Automatic)
					{
						num2 = 11;
						continue;
					}
					goto IL_03D0;
				}
				if (A_1 != ExcelOpenType.Automatic)
				{
					num2 = 13;
					continue;
				}
				num2 = 19;
				continue;
				IL_0161:
				num2 = 14;
				continue;
				IL_0203:
				num2 = 23;
				continue;
				IL_03A6:
				A_0.Position = position;
				num2 = 12;
			}
			return A_1;
			IL_01EF:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺䤼䴾⑀≂⡄", num));
			IL_0222:
			throw new ArgumentException(RecordTableEnumerator.b("紺吼匾⑀捂ㅄ㹆㥈⹊浌ⱎぐ㵒牔⍖祘㥚㡜罞፠٢٤ࡦ\u0e68ժѬᕮᑰ\u1772孴", num));
			IL_0397:
			goto IL_01EF;
			IL_03D0:
			A_0.Position = position;
			return A_1;
		}
		}
	}

	// Token: 0x06004013 RID: 16403 RVA: 0x0024064C File Offset: 0x0023F64C
	private new ExcelOpenType ᜀ(Stream A_0, MemoryStream A_1, long A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					string text;
					StreamReader streamReader;
					Encoding currentEncoding;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 != -1)
						{
							num2 = 9;
							continue;
						}
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 1:
					{
						if (text == null)
						{
							num2 = 12;
							continue;
						}
						text = text.ToLower();
						int num3 = text.IndexOf(RecordTableEnumerator.b("ਵ\u0737䈹儻刽", num));
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_01CD;
					case 3:
						if (text.IndexOf(RecordTableEnumerator.b("ਵ倷丹儻刽", num)) == -1)
						{
							num2 = 6;
							continue;
						}
						goto IL_00BB;
					case 4:
						goto IL_01F7;
					case 6:
						num2 = 8;
						continue;
					case 7:
						goto IL_02C9;
					case 8:
					{
						bool flag;
						if (!flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_02C9;
					}
					case 9:
					{
						int num3;
						A_0.Position = A_2 + (long)num3;
						ExcelOpenType excelOpenType = ExcelOpenType.SpreadsheetML;
						num2 = 19;
						continue;
					}
					case 10:
					{
						ExcelOpenType excelOpenType = ExcelOpenType.CSV;
						num2 = 2;
						continue;
					}
					case 11:
					{
						ExcelOpenType excelOpenType;
						return excelOpenType;
					}
					case 12:
						goto IL_00BB;
					case 13:
					{
						string text2;
						bool flag2;
						bool flag = this.ᜀ(text, text2, flag2);
						num2 = 7;
						continue;
					}
					case 14:
						goto IL_00B6;
					case 15:
					{
						bool flag;
						if (!flag)
						{
							num2 = 10;
							continue;
						}
						goto IL_01CD;
					}
					case 16:
						goto IL_016F;
					case 17:
					{
						bool flag;
						if (!flag)
						{
							num2 = 11;
							continue;
						}
						return ExcelOpenType.Automatic;
					}
					case 18:
						goto IL_016F;
					case 19:
						goto IL_00BB;
					case 20:
					{
						ExcelOpenType excelOpenType;
						if (excelOpenType == ExcelOpenType.Automatic)
						{
							num2 = 4;
							continue;
						}
						goto IL_01CD;
					}
					case 21:
						goto IL_016D;
					case 22:
					{
						if (A_1 == null)
						{
							num2 = 21;
							continue;
						}
						string text2 = base.ReservedHandle.\u1718();
						bool flag2 = this.ᜀ(text2, "", false);
						bool flag = false;
						streamReader = new StreamReader(A_1, true);
						text = streamReader.ReadLine();
						currentEncoding = streamReader.CurrentEncoding;
						ExcelOpenType excelOpenType = ExcelOpenType.Automatic;
						num2 = 16;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 14;
						continue;
					}
					num2 = 22;
					continue;
					IL_00BB:
					num2 = 20;
					continue;
					IL_016F:
					num2 = 1;
					continue;
					IL_01CD:
					num2 = 17;
					continue;
					IL_02C9:
					A_2 += (long)currentEncoding.GetByteCount(text);
					A_2 += (long)(currentEncoding.GetByteCount(RecordTableEnumerator.b("㰵", num)) * 2);
					text = streamReader.ReadLine();
					num2 = 18;
					continue;
				}
				}
				IL_01F7:
				num2 = 15;
			}
			IL_00B6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵䰷䠹夻弽ⴿ", num));
			IL_016D:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬵崷圹医䰽㤿ᅁぃ㑅ⵇ⭉⅋", num));
		}
		}
	}

	// Token: 0x06004014 RID: 16404 RVA: 0x00240968 File Offset: 0x0023F968
	private new bool ᜀ(string A_0, string A_1, bool A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				bool flag;
				bool flag2;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0118;
				case 1:
					num2 = 21;
					continue;
				case 2:
					num2 = 14;
					continue;
				case 3:
					if (flag)
					{
						num2 = 9;
						continue;
					}
					goto IL_01A2;
				case 4:
				{
					if (true)
					{
					}
					char c;
					if (char.IsSeparator(c))
					{
						goto IL_00AF;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0215;
					default:
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				}
				case 5:
				{
					char c;
					flag2 = !char.IsSymbol(c);
					goto IL_00F4;
				}
				case 6:
					goto IL_00F2;
				case 7:
					goto IL_0118;
				case 8:
					goto IL_008D;
				case 9:
					num2 = 17;
					continue;
				case 10:
				{
					char c;
					if (!char.IsLetterOrDigit(c))
					{
						num2 = 2;
						continue;
					}
					goto IL_00AF;
				}
				case 11:
					goto IL_01E3;
				case 13:
					flag2 = false;
					goto IL_00F4;
				case 14:
				{
					char c;
					if (!char.IsPunctuation(c))
					{
						num2 = 18;
						continue;
					}
					goto IL_00AF;
				}
				case 15:
					num2 = 5;
					continue;
				case 16:
					return false;
				case 17:
					if (A_2)
					{
						num2 = 1;
						continue;
					}
					return true;
				case 18:
					num2 = 4;
					continue;
				case 19:
				{
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num3 = 0;
					int length = A_0.Length;
					num2 = 7;
					continue;
				}
				case 20:
				{
					int length;
					if (num3 >= length)
					{
						num2 = 16;
						continue;
					}
					char c = A_0[num3];
					num2 = 10;
					continue;
				}
				case 21:
				{
					char c;
					if (A_1.IndexOf(c) == -1)
					{
						num2 = 11;
						continue;
					}
					goto IL_01A2;
				}
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 19;
				continue;
				IL_00AF:
				num2 = 13;
				continue;
				IL_00F4:
				flag = flag2;
				num2 = 3;
				continue;
				IL_0118:
				num2 = 20;
				continue;
				IL_01A2:
				num3++;
				num2 = 0;
			}
			IL_008D:
			goto IL_0215;
			IL_00F2:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩈㽊㽌ᱎ㑐⍒㑔╖㡘⽚㉜ⵞ", num));
			IL_01E3:
			return true;
			IL_0215:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩈㽊㽌᥎ぐ㽒\u2054㉖", num));
		}
		}
	}

	// Token: 0x06004015 RID: 16405 RVA: 0x00240BE4 File Offset: 0x0023FBE4
	// Note: this type is marked as 'beforefieldinit'.
	static sprᬭ()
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
		sprᬭ.ᜄ = new byte[] { 208, 207, 17, 224, 161, 177, 26, 225 };
	}

	// Token: 0x04001CC3 RID: 7363
	private new const byte ᜀ = 8;

	// Token: 0x04001CC4 RID: 7364
	private new const string ᜁ = "<?xml";

	// Token: 0x04001CC5 RID: 7365
	private new const string ᜂ = "<html";

	// Token: 0x04001CC6 RID: 7366
	private const int ᜃ = 512;

	// Token: 0x04001CC7 RID: 7367
	private static readonly byte[] ᜄ;
}
