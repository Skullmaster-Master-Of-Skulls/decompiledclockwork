using System;
using System.Collections.Generic;
using System.Reflection;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;

// Token: 0x020004C8 RID: 1224
[DefaultMember("Item")]
internal class spr\u219B : CollectionBase<XlsPivotCacheField>
{
	// Token: 0x06004B50 RID: 19280 RVA: 0x002DD74C File Offset: 0x002DC74C
	public XlsPivotCacheField ᜀ(string A_0)
	{
		XlsPivotCacheField xlsPivotCacheField2;
		for (;;)
		{
			using (List<XlsPivotCacheField>.Enumerator enumerator = base.InnerList.GetEnumerator())
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (true)
						{
						}
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						XlsPivotCacheField xlsPivotCacheField = enumerator.Current;
						num = 6;
						continue;
					}
					case 1:
					{
						XlsPivotCacheField xlsPivotCacheField;
						xlsPivotCacheField2 = xlsPivotCacheField;
						num = 4;
						continue;
					}
					case 2:
						goto IL_00AA;
					case 3:
						num = 2;
						continue;
					case 4:
						goto IL_009D;
					case 6:
					{
						XlsPivotCacheField xlsPivotCacheField;
						if (xlsPivotCacheField.Name == A_0)
						{
							num = 1;
							continue;
						}
						break;
					}
					}
					IL_0048:
					num = 0;
					continue;
					goto IL_0048;
				}
				IL_009D:
				goto IL_00BD;
				IL_00AA:
				break;
			}
			IL_00BD:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00D3;
			}
		}
		return null;
		IL_00D3:
		if (false)
		{
		}
		return xlsPivotCacheField2;
	}

	// Token: 0x06004B52 RID: 19282 RVA: 0x002DD858 File Offset: 0x002DC858
	[CLSCompliant(false)]
	public void ᜀ(sprἛ A_0, int A_1)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
			{
				TBIFFRecord tbiffrecord;
				if (tbiffrecord != TBIFFRecord.PivotField)
				{
					num2 = 6;
					continue;
				}
				XlsPivotCacheField xlsPivotCacheField = new XlsPivotCacheField(A_0);
				this.ᜀ(xlsPivotCacheField);
				num3++;
				num2 = 5;
				continue;
			}
			case 1:
			{
				if (num3 >= A_1)
				{
					num2 = 7;
					continue;
				}
				TBIFFRecord tbiffrecord = A_0.ᜉ();
				num2 = 0;
				continue;
			}
			case 3:
				goto IL_0044;
			case 4:
				goto IL_0098;
			case 5:
				goto IL_0098;
			case 6:
				goto IL_0082;
			case 7:
				goto IL_00B2;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num3 = 0;
			num2 = 4;
			continue;
			IL_0098:
			num2 = 1;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0082:
		if (true)
		{
		}
		throw new spr\u1AC0();
		IL_00B2:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0044;
		default:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004B53 RID: 19283 RVA: 0x002DD95C File Offset: 0x002DC95C
	[CLSCompliant(false)]
	public void ᜀ(RecordArrayList A_0)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			int num3;
			int count;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (num3 < count)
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
						XlsPivotCacheField xlsPivotCacheField = base[num3];
						xlsPivotCacheField.SerializeDataToList(A_0);
						num3++;
						num2 = 4;
						continue;
					}
					}
				}
				num2 = 5;
				continue;
			case 1:
				goto IL_009E;
			case 2:
				goto IL_003C;
			case 4:
				goto IL_009E;
			case 5:
				return;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num3 = 0;
			count = base.Count;
			num2 = 1;
			continue;
			IL_009E:
			num2 = 0;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏⅑", num));
	}

	// Token: 0x06004B54 RID: 19284 RVA: 0x002DDA38 File Offset: 0x002DCA38
	public int ᜀ(XlsPivotCacheField A_0)
	{
		int num = 19;
		while (A_0 != null)
		{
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
				base.Add(A_0);
				int num2 = base.Count - 1;
				A_0.Index = num2;
				return num2;
			}
			}
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⽈≊⡌⍎㕐", num));
	}

	// Token: 0x06004B55 RID: 19285 RVA: 0x002DDAB0 File Offset: 0x002DCAB0
	public XlsPivotCacheField ᜁ(string A_0)
	{
		int num = 7;
		int num2 = 1;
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
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0058;
				case 2:
					goto IL_0086;
				case 3:
					goto IL_0076;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 3;
				continue;
			}
			IL_0076:
			if (A_0.Length != 0)
			{
				goto IL_009C;
			}
			num2 = 2;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼䬾㍀\u0d42⑄⩆ⱈ", num));
		IL_0086:
		throw new ArgumentException(RecordTableEnumerator.b("丼䬾㍀\u0d42⑄⩆ⱈ歊恌潎≐❒❔㹖㝘㱚絜㱞`\u0d62\u0b64ࡦᵨ䭪ཬ੮兰ᙲᡴݶ൸ɺ", num));
		IL_009C:
		XlsPivotCacheField xlsPivotCacheField = new XlsPivotCacheField();
		xlsPivotCacheField.Name = A_0;
		this.ᜀ(xlsPivotCacheField);
		return xlsPivotCacheField;
	}

	// Token: 0x06004B56 RID: 19286 RVA: 0x002DDB7C File Offset: 0x002DCB7C
	public XlsPivotCacheField ᜀ(string A_0, string A_1)
	{
		int num = 6;
		int num2 = 3;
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
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0058;
				case 1:
					goto IL_0076;
				case 2:
					goto IL_0086;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
			}
			IL_0076:
			if (A_0.Length != 0)
			{
				goto IL_009C;
			}
			num2 = 2;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("伻䨽㈿\u0c41╃⭅ⵇ", num));
		IL_0086:
		throw new ArgumentException(RecordTableEnumerator.b("伻䨽㈿\u0c41╃⭅ⵇ橉態湍⍏♑♓㽕㙗㵙籛㵝şౡ\u0a63॥ᱧ䩩\u0e6b୭偯\u1771ᥳٵ౷\u0379", num));
		IL_009C:
		XlsPivotCacheField xlsPivotCacheField = new XlsPivotCacheField();
		xlsPivotCacheField.Name = A_0;
		xlsPivotCacheField.Formula = A_1;
		this.ᜀ(xlsPivotCacheField);
		return xlsPivotCacheField;
	}

	// Token: 0x06004B57 RID: 19287 RVA: 0x002DDC4C File Offset: 0x002DCC4C
	public int ᜀ()
	{
		int num;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				num = 0;
				using (List<XlsPivotCacheField>.Enumerator enumerator = base.InnerList.GetEnumerator())
				{
					int num2 = 14;
					for (;;)
					{
						bool flag;
						bool flag2;
						switch (num2)
						{
						case 0:
							num2 = 4;
							continue;
						case 2:
							flag = true;
							goto IL_00F5;
						case 3:
							flag = false;
							goto IL_00F5;
						case 4:
							goto IL_0188;
						case 5:
							num++;
							num2 = 1;
							continue;
						case 6:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							XlsPivotCacheField xlsPivotCacheField = enumerator.Current;
							flag2 = true;
							num2 = 8;
							continue;
						}
						case 7:
						{
							XlsPivotCacheField xlsPivotCacheField;
							if (!xlsPivotCacheField.FieldGroup.ᜊ())
							{
								num2 = 13;
								continue;
							}
							num2 = 3;
							continue;
						}
						case 8:
						{
							XlsPivotCacheField xlsPivotCacheField;
							if (xlsPivotCacheField.IsFieldGroup)
							{
								num2 = 12;
								continue;
							}
							goto IL_007F;
						}
						case 9:
							goto IL_007F;
						case 10:
						{
							XlsPivotCacheField xlsPivotCacheField;
							if (!xlsPivotCacheField.IsFormulaField)
							{
								num2 = 11;
								continue;
							}
							break;
						}
						case 11:
							num2 = 15;
							continue;
						case 12:
							num2 = 7;
							continue;
						case 13:
							num2 = 2;
							continue;
						case 15:
							if (flag2)
							{
								num2 = 5;
								continue;
							}
							break;
						}
						goto IL_007A;
						IL_007F:
						num2 = 10;
						continue;
						IL_00F5:
						flag2 = flag;
						num2 = 9;
						continue;
						IL_0139:
						num2 = 6;
						continue;
						IL_007A:
						goto IL_0139;
					}
					IL_0188:;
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
					goto IL_01B6;
				}
				break;
			}
			}
		}
		IL_01B6:
		if (false)
		{
		}
		return num;
	}
}
