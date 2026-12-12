using System;
using System.Collections.Generic;
using System.Reflection;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;

// Token: 0x02000312 RID: 786
[DefaultMember("Item")]
internal class sprᾷ : CollectionExtended<XlsPivotCacheField>
{
	// Token: 0x06003041 RID: 12353 RVA: 0x001B71E4 File Offset: 0x001B61E4
	internal sprᾷ()
	{
	}

	// Token: 0x06003042 RID: 12354 RVA: 0x001B71F8 File Offset: 0x001B61F8
	internal sprᾷ(spr\u1DF5 A_0, object A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003043 RID: 12355 RVA: 0x001B7210 File Offset: 0x001B6210
	public new XlsPivotCacheField ᜀ(int A_0)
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
		return base.InnerList[A_0];
	}

	// Token: 0x06003044 RID: 12356 RVA: 0x001B7258 File Offset: 0x001B6258
	public new XlsPivotCacheField ᜀ(string A_0)
	{
		XlsPivotCacheField xlsPivotCacheField2;
		using (List<XlsPivotCacheField>.Enumerator enumerator = base.InnerList.GetEnumerator())
		{
			int num = 1;
			for (;;)
			{
				XlsPivotCacheField xlsPivotCacheField;
				switch (num)
				{
				case 0:
					num = 6;
					continue;
				case 2:
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					xlsPivotCacheField = enumerator.Current;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0097;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 3:
					goto IL_00BF;
				case 4:
					xlsPivotCacheField2 = xlsPivotCacheField;
					num = 3;
					continue;
				case 5:
					goto IL_0097;
				case 6:
					goto IL_00CC;
				}
				IL_0050:
				num = 2;
				continue;
				goto IL_0050;
				IL_0097:
				if (!(xlsPivotCacheField.Name == A_0))
				{
					goto IL_0050;
				}
				num = 4;
			}
			IL_00BF:
			return xlsPivotCacheField2;
			IL_00CC:
			goto IL_000E;
		}
		return xlsPivotCacheField2;
		IL_000E:
		if (true)
		{
		}
		return null;
	}

	// Token: 0x06003045 RID: 12357 RVA: 0x001B7358 File Offset: 0x001B6358
	internal new void ᜀ(sprἛ A_0, int A_1)
	{
		int num = 14;
		int num2 = 5;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_0044;
			case 2:
			{
				TBIFFRecord tbiffrecord;
				if (tbiffrecord != TBIFFRecord.PivotField)
				{
					num2 = 4;
					continue;
				}
				XlsPivotCacheField xlsPivotCacheField = new XlsPivotCacheField(A_0);
				this.ᜀ(xlsPivotCacheField);
				int num3;
				num3++;
				num2 = 6;
				continue;
			}
			case 3:
				goto IL_0098;
			case 4:
				goto IL_0082;
			case 6:
				goto IL_0098;
			case 7:
			{
				int num3;
				if (num3 >= A_1)
				{
					num2 = 0;
					continue;
				}
				TBIFFRecord tbiffrecord = A_0.ᜉ();
				num2 = 2;
				continue;
			}
			}
			while (A_0 != null)
			{
				int num3 = 0;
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
					num2 = 3;
					goto IL_0013;
				}
			}
			num2 = 1;
			continue;
			IL_0098:
			num2 = 7;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_0082:
		throw new spr\u1AC0();
	}

	// Token: 0x06003046 RID: 12358 RVA: 0x001B745C File Offset: 0x001B645C
	public new void ᜀ(RecordArrayList A_0)
	{
		int num = 6;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_00A8;
			case 2:
				goto IL_0046;
			case 4:
			{
				if (true)
				{
				}
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 0;
					continue;
				}
				XlsPivotCacheField xlsPivotCacheField = this.ᜀ(num3);
				xlsPivotCacheField.SerializeDataToList(A_0);
				num3++;
				num2 = 5;
				continue;
			}
			case 5:
				goto IL_00A8;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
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
				int num3 = 0;
				int count = base.Count;
				break;
			}
			}
			num2 = 1;
			continue;
			IL_00A8:
			num2 = 4;
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽⌿ⵁ㙃≅㭇", num));
	}

	// Token: 0x06003047 RID: 12359 RVA: 0x001B7538 File Offset: 0x001B6538
	public new int ᜀ(XlsPivotCacheField A_0)
	{
		int num = 17;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0024;
				}
			}
			IL_0024:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ⅆ⁈⹊⅌⭎", num));
		}
		base.Add(A_0);
		int num2 = base.Count - 1;
		A_0.Index = num2;
		return num2;
	}

	// Token: 0x06003048 RID: 12360 RVA: 0x001B75B0 File Offset: 0x001B65B0
	public new XlsPivotCacheField ᜁ(string A_0)
	{
		int num = 14;
		for (;;)
		{
			IL_0009:
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A1;
				case 1:
					if (A_0.Length == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B7;
				case 2:
					goto IL_0058;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
				else
				{
					num2 = 1;
				}
			}
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("⩃❅╇⽉", num));
		IL_00A1:
		throw new ArgumentException(RecordTableEnumerator.b("ᝃ㉅㩇⍉≋⥍灏ㅑ㕓㡕㙗㕙⡛繝ɟݡ䑣\u0365է\u1a69ᡫ\u176d幯", num), RecordTableEnumerator.b("⩃❅╇⽉", num));
		IL_00B7:
		XlsPivotCacheField xlsPivotCacheField = new XlsPivotCacheField();
		xlsPivotCacheField.Name = A_0;
		this.ᜀ(xlsPivotCacheField);
		return xlsPivotCacheField;
	}

	// Token: 0x06003049 RID: 12361 RVA: 0x001B768C File Offset: 0x001B668C
	public new XlsPivotCacheField ᜀ(string A_0, string A_1)
	{
		int num = 9;
		for (;;)
		{
			IL_0009:
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (A_0.Length == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A6;
				case 2:
					goto IL_0090;
				case 3:
					goto IL_0058;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 3;
						break;
					}
				}
				else
				{
					num2 = 1;
				}
			}
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰾㕀ㅂ\u0b44♆⑈⹊", num));
		IL_0090:
		throw new ArgumentException(RecordTableEnumerator.b("䰾㕀ㅂ\u0b44♆⑈⹊浌扎煐⁒⅔╖じ㕚㩜罞ɠɢ\u0b64०٨Ὢ䵬൮ᑰ卲\u1074\u1a76ॸ\u0f7aѼ", num));
		IL_00A6:
		XlsPivotCacheField xlsPivotCacheField = new XlsPivotCacheField();
		xlsPivotCacheField.Name = A_0;
		xlsPivotCacheField.Formula = A_1;
		this.ᜀ(xlsPivotCacheField);
		return xlsPivotCacheField;
	}

	// Token: 0x0600304A RID: 12362 RVA: 0x001B775C File Offset: 0x001B675C
	internal new int ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			List<XlsPivotCacheField>.Enumerator enumerator = base.InnerList.GetEnumerator();
			try
			{
				int num2 = 8;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num2)
					{
					case 0:
						num++;
						num2 = 7;
						continue;
					case 1:
						num2 = 14;
						continue;
					case 2:
					{
						XlsPivotCacheField xlsPivotCacheField;
						if (!xlsPivotCacheField.FieldGroup.ᜊ())
						{
							num2 = 4;
							continue;
						}
						num2 = 6;
						continue;
					}
					case 3:
					{
						XlsPivotCacheField xlsPivotCacheField;
						if (!xlsPivotCacheField.IsFormulaField)
						{
							num2 = 15;
							continue;
						}
						break;
					}
					case 4:
						goto IL_00A1;
					case 5:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 1;
							continue;
						}
						XlsPivotCacheField xlsPivotCacheField = enumerator.Current;
						flag = true;
						num2 = 9;
						continue;
					}
					case 6:
						flag2 = false;
						goto IL_00F5;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A1;
						default:
						{
							if (false)
							{
							}
							XlsPivotCacheField xlsPivotCacheField;
							if (xlsPivotCacheField.IsFieldGroup)
							{
								num2 = 10;
								continue;
							}
							goto IL_007F;
						}
						}
						break;
					case 10:
						num2 = 2;
						continue;
					case 11:
						if (flag)
						{
							num2 = 0;
							continue;
						}
						break;
					case 12:
						flag2 = true;
						goto IL_00F5;
					case 13:
						goto IL_007F;
					case 14:
						goto IL_01A4;
					case 15:
						num2 = 11;
						continue;
					}
					goto IL_007A;
					IL_007F:
					num2 = 3;
					continue;
					IL_00A1:
					num2 = 12;
					continue;
					IL_00F5:
					flag = flag2;
					num2 = 13;
					continue;
					IL_0155:
					num2 = 5;
					continue;
					IL_007A:
					goto IL_0155;
				}
				IL_01A4:;
			}
			finally
			{
				if (true)
				{
				}
				((IDisposable)enumerator).Dispose();
			}
			return num;
		}
		}
	}
}
