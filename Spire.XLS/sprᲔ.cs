using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000483 RID: 1155
[spr\u2400(FormulaToken.tArea1)]
[CLSCompliant(false)]
[spr\u2400(FormulaToken.tArea3)]
[spr\u2400(FormulaToken.tArea2)]
internal class sprᲔ : Ptg, spr\u2590, spr\u1CD5
{
	// Token: 0x060046D6 RID: 18134 RVA: 0x002AEC10 File Offset: 0x002ADC10
	public sprᲔ()
	{
	}

	// Token: 0x060046D7 RID: 18135 RVA: 0x002AEC24 File Offset: 0x002ADC24
	public sprᲔ(string A_0, IWorkbook A_1)
	{
		int num = 16;
		base..ctor();
		Match match = FormulaUtil.CellRangeRegex.Match(A_0);
		string value = match.Groups[RecordTableEnumerator.b("Յ❇♉㥋⍍㹏捑", num)].Value;
		string value2 = match.Groups[RecordTableEnumerator.b("ᑅ❇㵉絋", num)].Value;
		string value3 = match.Groups[RecordTableEnumerator.b("Յ❇♉㥋⍍㹏恑", num)].Value;
		string value4 = match.Groups[RecordTableEnumerator.b("ᑅ❇㵉繋", num)].Value;
		if (!match.Success)
		{
			throw new ArgumentException();
		}
		this.ᜀ(0, 0, value2, value, value4, value3, false, A_1);
	}

	// Token: 0x060046D8 RID: 18136 RVA: 0x002AECE8 File Offset: 0x002ADCE8
	public sprᲔ(DataProvider A_0, int A_1, ExcelVersion A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x060046D9 RID: 18137 RVA: 0x002AED00 File Offset: 0x002ADD00
	public sprᲔ(sprᲔ A_0)
	{
		this.ᜀ = A_0.ᜀ;
		this.ᜁ = A_0.ᜁ;
		this.ᜂ = A_0.ᜂ;
		this.ᜃ = A_0.ᜃ;
		this.ᜄ = A_0.ᜄ;
		this.ᜅ = A_0.ᜅ;
	}

	// Token: 0x060046DA RID: 18138 RVA: 0x002AED5C File Offset: 0x002ADD5C
	public sprᲔ(int A_0, int A_1, int A_2, int A_3, byte A_4, byte A_5)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_2;
		this.ᜂ = A_1;
		this.ᜄ = A_3;
		this.ᜃ = A_4;
		this.ᜅ = A_5;
	}

	// Token: 0x060046DB RID: 18139 RVA: 0x002AED9C File Offset: 0x002ADD9C
	public sprᲔ(int A_0, int A_1, string A_2, string A_3, string A_4, string A_5, bool A_6, IWorkbook A_7)
	{
		this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7);
	}

	// Token: 0x060046DC RID: 18140 RVA: 0x002AEDC4 File Offset: 0x002ADDC4
	public int ᜋ()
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
		return this.ᜀ;
	}

	// Token: 0x060046DD RID: 18141 RVA: 0x002AEE08 File Offset: 0x002ADE08
	public void ᜄ(int A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x060046DE RID: 18142 RVA: 0x002AEE4C File Offset: 0x002ADE4C
	public bool ᜏ()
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
		return sprᦊ.ᜀ(this.ᜃ, 128);
	}

	// Token: 0x060046DF RID: 18143 RVA: 0x002AEE98 File Offset: 0x002ADE98
	public void ᜃ(bool A_0)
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
		this.ᜃ = sprᦊ.ᜀ(this.ᜃ, 128, A_0);
	}

	// Token: 0x060046E0 RID: 18144 RVA: 0x002AEEEC File Offset: 0x002ADEEC
	public bool ᜈ()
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
		return sprᦊ.ᜀ(this.ᜃ, 64);
	}

	// Token: 0x060046E1 RID: 18145 RVA: 0x002AEF34 File Offset: 0x002ADF34
	public void ᜀ(bool A_0)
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
		this.ᜃ = sprᦊ.ᜀ(this.ᜃ, 64, A_0);
	}

	// Token: 0x060046E2 RID: 18146 RVA: 0x002AEF84 File Offset: 0x002ADF84
	public int ᜄ()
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
		return this.ᜂ;
	}

	// Token: 0x060046E3 RID: 18147 RVA: 0x002AEFC8 File Offset: 0x002ADFC8
	public void ᜃ(int A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060046E4 RID: 18148 RVA: 0x002AF00C File Offset: 0x002AE00C
	public int ᜉ()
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
		return this.ᜁ;
	}

	// Token: 0x060046E5 RID: 18149 RVA: 0x002AF050 File Offset: 0x002AE050
	public void ᜁ(int A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x060046E6 RID: 18150 RVA: 0x002AF094 File Offset: 0x002AE094
	public bool ᜇ()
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
		return sprᦊ.ᜀ(this.ᜅ, 128);
	}

	// Token: 0x060046E7 RID: 18151 RVA: 0x002AF0E0 File Offset: 0x002AE0E0
	public void ᜁ(bool A_0)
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
		this.ᜅ = sprᦊ.ᜀ(this.ᜅ, 128, A_0);
	}

	// Token: 0x060046E8 RID: 18152 RVA: 0x002AF134 File Offset: 0x002AE134
	public bool ᜌ()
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
		return sprᦊ.ᜀ(this.ᜅ, 64);
	}

	// Token: 0x060046E9 RID: 18153 RVA: 0x002AF17C File Offset: 0x002AE17C
	public void ᜂ(bool A_0)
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
		this.ᜅ = sprᦊ.ᜀ(this.ᜅ, 64, A_0);
	}

	// Token: 0x060046EA RID: 18154 RVA: 0x002AF1CC File Offset: 0x002AE1CC
	public int ᜂ()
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
		return this.ᜄ;
	}

	// Token: 0x060046EB RID: 18155 RVA: 0x002AF210 File Offset: 0x002AE210
	public void ᜅ(int A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x060046EC RID: 18156 RVA: 0x002AF254 File Offset: 0x002AE254
	protected byte ᜍ()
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
		return this.ᜃ;
	}

	// Token: 0x060046ED RID: 18157 RVA: 0x002AF298 File Offset: 0x002AE298
	protected void ᜀ(byte A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x060046EE RID: 18158 RVA: 0x002AF2DC File Offset: 0x002AE2DC
	protected byte ᜐ()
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
		return this.ᜅ;
	}

	// Token: 0x060046EF RID: 18159 RVA: 0x002AF320 File Offset: 0x002AE320
	protected void ᜁ(byte A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x060046F0 RID: 18160 RVA: 0x002AF364 File Offset: 0x002AE364
	protected void ᜀ(int A_0, int A_1, string A_2, string A_3, string A_4, string A_5, bool A_6, IWorkbook A_7)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			int num3;
			int num4;
			for (;;)
			{
				for (;;)
				{
					bool flag;
					num = sprᦊ.ᜁ(A_1, A_3, A_6, out flag);
					this.ᜀ(flag);
					num2 = sprᦊ.ᜀ(A_0, A_2, A_6, out flag);
					this.ᜃ(flag);
					num3 = sprᦊ.ᜁ(A_1, A_5, A_6, out flag);
					this.ᜂ(flag);
					num4 = sprᦊ.ᜀ(A_0, A_4, A_6, out flag);
					this.ᜁ(flag);
					int num5 = 2;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							if (num == -1)
							{
								num5 = 4;
								continue;
							}
							goto IL_016E;
						case 1:
							if (num4 == -1)
							{
								num5 = 5;
								continue;
							}
							goto IL_00F4;
						case 2:
							if (num2 == -1)
							{
								num5 = 7;
								continue;
							}
							goto IL_00F4;
						case 3:
							goto IL_016C;
						case 4:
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
								num5 = 6;
								continue;
							}
							break;
						case 5:
							num2 = 0;
							num4 = A_7.MaxRowCount - 1;
							num5 = 3;
							continue;
						case 6:
							if (num3 == -1)
							{
								num5 = 8;
								continue;
							}
							goto IL_016E;
						case 7:
							num5 = 1;
							continue;
						case 8:
							num = 0;
							num3 = A_7.MaxColumnCount - 1;
							num5 = 9;
							continue;
						case 9:
							goto IL_0151;
						}
						break;
						IL_00F4:
						num5 = 0;
					}
				}
			}
			IL_0151:
			IL_016C:
			IL_016E:
			this.ᜀ = num2;
			this.ᜁ = num4;
			this.ᜂ = num;
			this.ᜄ = num3;
			return;
		}
		}
	}

	// Token: 0x060046F1 RID: 18161 RVA: 0x002AF4FC File Offset: 0x002AE4FC
	public virtual int ᜀ()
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
		return sprᲔ.ᜀ(this.TokenCode);
	}

	// Token: 0x060046F2 RID: 18162 RVA: 0x002AF544 File Offset: 0x002AE544
	public virtual FormulaToken ᜅ()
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
		int num = this.ᜀ();
		return spr\u255F.ᜀ(num);
	}

	// Token: 0x060046F3 RID: 18163 RVA: 0x002AF58C File Offset: 0x002AE58C
	protected bool ᜂ(IWorkbook A_0)
	{
		while (this.ᜋ() == this.ᜉ())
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
				return this.ᜀ(A_0);
			}
		}
		return false;
	}

	// Token: 0x060046F4 RID: 18164 RVA: 0x002AF5E0 File Offset: 0x002AE5E0
	protected bool ᜀ(IWorkbook A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				if (this.ᜄ() == 0)
				{
					num = 5;
					continue;
				}
				goto IL_00A8;
			case 3:
				return false;
			case 4:
				if (this.ᜏ() == this.ᜇ())
				{
					goto IL_008B;
				}
				goto IL_00A8;
			case 5:
				goto IL_0073;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008B:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num = 3;
				}
				else
				{
					num = 4;
				}
				break;
			}
		}
		return false;
		IL_0073:
		return this.ᜂ() == A_0.MaxColumnCount - 1;
		IL_00A8:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x060046F5 RID: 18165 RVA: 0x002AF6A0 File Offset: 0x002AE6A0
	protected bool ᜁ(IWorkbook A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0059;
			case 2:
				goto IL_0073;
			case 3:
				if (this.ᜋ() == 0)
				{
					num = 2;
					continue;
				}
				return false;
			case 4:
				num = 3;
				continue;
			case 5:
				if (this.ᜈ() == this.ᜌ())
				{
					goto IL_008B;
				}
				return false;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008B:
				num = 4;
				continue;
			}
			if (false)
			{
			}
			if (A_0 == null)
			{
				num = 1;
			}
			else
			{
				num = 5;
			}
		}
		IL_0059:
		if (true)
		{
		}
		return false;
		IL_0073:
		return this.ᜉ() == A_0.MaxRowCount - 1;
	}

	// Token: 0x060046F6 RID: 18166 RVA: 0x002AF764 File Offset: 0x002AE764
	protected bool ᜃ(IWorkbook A_0)
	{
		while (this.ᜄ() == this.ᜂ())
		{
			if (true)
			{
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
			return this.ᜁ(A_0);
		}
		return false;
	}

	// Token: 0x060046F7 RID: 18167 RVA: 0x002AF7B8 File Offset: 0x002AE7B8
	public virtual sprᲔ ᜃ()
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
		return new spr\u255F(this);
	}

	// Token: 0x060046F8 RID: 18168 RVA: 0x002AF7FC File Offset: 0x002AE7FC
	public virtual void ᜀ(DataProvider A_0, ref int A_1, ExcelVersion A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_2 != ExcelVersion.Version2007)
					{
						num = 5;
						continue;
					}
					goto IL_012A;
				case 1:
					goto IL_005F;
				case 3:
					goto IL_0044;
				case 4:
					if (A_2 == ExcelVersion.Version2010)
					{
						num = 1;
						continue;
					}
					goto IL_01A9;
				case 5:
					if (true)
					{
					}
					num = 4;
					continue;
				}
				if (A_2 == ExcelVersion.Version97to2003)
				{
					num = 3;
				}
				else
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
						num = 0;
						break;
					}
				}
			}
			IL_0044:
			this.ᜀ = (int)A_0.ReadUInt16(A_1);
			A_1 += 2;
			this.ᜁ = (int)A_0.ReadUInt16(A_1);
			A_1 += 2;
			this.ᜂ = (int)A_0.ReadByte(A_1++);
			this.ᜃ = A_0.ReadByte(A_1++);
			this.ᜄ = (int)A_0.ReadByte(A_1++);
			this.ᜅ = A_0.ReadByte(A_1++);
			return;
			IL_005F:
			IL_012A:
			this.ᜀ = A_0.ReadInt32(A_1);
			A_1 += 4;
			this.ᜁ = A_0.ReadInt32(A_1);
			A_1 += 4;
			this.ᜂ = A_0.ReadInt32(A_1);
			A_1 += 4;
			this.ᜃ = A_0.ReadByte(A_1++);
			this.ᜄ = A_0.ReadInt32(A_1);
			A_1 += 4;
			this.ᜅ = A_0.ReadByte(A_1++);
			return;
			IL_01A9:
			throw new NotImplementedException();
		}
		}
	}

	// Token: 0x060046F9 RID: 18169 RVA: 0x002AF9B8 File Offset: 0x002AE9B8
	public static FormulaToken ᜀ(int A_0)
	{
		int num = 14;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0081;
				case 1:
					switch (A_0)
					{
					case 1:
						return FormulaToken.tArea1;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0063;
						}
						break;
					case 3:
						return FormulaToken.tArea3;
					}
					num2 = 2;
					continue;
				case 2:
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_0063:
		if (false)
		{
		}
		return FormulaToken.tArea2;
		IL_0081:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⵃ⡅ⱇ⽉㑋", num));
	}

	// Token: 0x060046FA RID: 18170 RVA: 0x002AFA60 File Offset: 0x002AEA60
	public static int ᜀ(FormulaToken A_0)
	{
		int num = 1;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					default:
						if (false)
						{
						}
						if (A_0 != FormulaToken.tArea1)
						{
							num2 = 3;
							continue;
						}
						return 1;
					}
					break;
				case 1:
					num2 = 5;
					continue;
				case 2:
					num2 = 4;
					continue;
				case 3:
					num2 = 6;
					continue;
				case 4:
					goto IL_0074;
				case 5:
					if (A_0 != FormulaToken.tArea3)
					{
						num2 = 2;
						continue;
					}
					return 3;
				case 6:
					if (A_0 != FormulaToken.tArea2)
					{
						num2 = 1;
						continue;
					}
					return 2;
				}
				break;
			}
		}
		return 2;
		IL_0074:
		IL_00B8:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("帶圸强堼䜾", num));
	}

	// Token: 0x060046FB RID: 18171 RVA: 0x002AFB38 File Offset: 0x002AEB38
	public virtual int ᜁ(ExcelVersion A_0)
	{
		int num = 3;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007F;
				case 1:
					switch (A_0)
					{
					case ExcelVersion.Version97to2003:
						return 9;
					case ExcelVersion.Version2007:
					case ExcelVersion.Version2010:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0059;
						}
						break;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 2:
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_0059:
		if (true)
		{
		}
		if (false)
		{
		}
		return 19;
		IL_007F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("伸帺似䰾⡀ⱂ⭄", num));
	}

	// Token: 0x060046FC RID: 18172 RVA: 0x002AFBDC File Offset: 0x002AEBDC
	public virtual string ᜀ(FormulaUtil A_0, int A_1, int A_2, bool A_3, NumberFormatInfo A_4, bool A_5)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				bool flag;
				bool flag2;
				XlsWorkbook xlsWorkbook;
				switch (num2)
				{
				case 0:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					num2 = 2;
					continue;
				case 1:
					goto IL_0233;
				case 2:
					if (flag2)
					{
						num2 = 13;
						continue;
					}
					goto IL_02E4;
				case 4:
					num2 = 9;
					continue;
				case 5:
					if (A_3)
					{
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					goto IL_01F8;
				case 6:
					num2 = 5;
					continue;
				case 7:
					goto IL_01F6;
				case 8:
					if (flag2)
					{
						num2 = 4;
						continue;
					}
					goto IL_0215;
				case 9:
					if (A_3)
					{
						num2 = 7;
						continue;
					}
					goto IL_0215;
				case 10:
					goto IL_00AA;
				case 11:
					num2 = 12;
					continue;
				case 12:
					xlsWorkbook = null;
					goto IL_00AC;
				case 13:
					goto IL_02C3;
				case 14:
					xlsWorkbook = (XlsWorkbook)A_0.ParentWorkbook;
					goto IL_00AC;
				case 15:
					if (flag)
					{
						num2 = 6;
						continue;
					}
					goto IL_01F8;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 14;
				continue;
				IL_00AC:
				XlsWorkbook xlsWorkbook2 = xlsWorkbook;
				flag = this.ᜀ(xlsWorkbook2);
				flag2 = this.ᜁ(xlsWorkbook2);
				num2 = 15;
				continue;
				IL_01F8:
				num2 = 8;
				continue;
				IL_0215:
				num2 = 0;
			}
			IL_00AA:
			return sprᦊ.ᜀ(A_1, RecordTableEnumerator.b("欸", num), this.ᜋ(), this.ᜏ()) + RecordTableEnumerator.b("\u0338", num) + sprᦊ.ᜀ(A_1, RecordTableEnumerator.b("欸", num), this.ᜉ(), this.ᜏ());
			IL_01F6:
			goto IL_0254;
			IL_0233:
			(this.ᜋ() + 1).ToString();
			return RecordTableEnumerator.b("ᴸ", num) + (this.ᜋ() + 1).ToString() + RecordTableEnumerator.b("\u0338Ἲ", num) + (this.ᜉ() + 1).ToString();
			IL_0254:
			return sprᦊ.ᜀ(A_2, RecordTableEnumerator.b("稸", num), this.ᜄ(), this.ᜈ()) + RecordTableEnumerator.b("\u0338", num) + sprᦊ.ᜀ(A_2, RecordTableEnumerator.b("稸", num), this.ᜂ(), this.ᜈ());
			IL_02C3:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0254;
			default:
				if (false)
				{
				}
				sprṔ.ᜀ(this.ᜄ() + 1);
				return RecordTableEnumerator.b("ᴸ", num) + sprṔ.ᜀ(this.ᜄ() + 1) + RecordTableEnumerator.b("\u0338Ἲ", num) + sprṔ.ᜀ(this.ᜂ() + 1);
			}
			IL_02E4:
			return sprᦊ.ᜀ(A_1, A_2, this.ᜋ(), this.ᜄ(), this.ᜏ(), this.ᜈ(), A_3) + RecordTableEnumerator.b("\u0338", num) + sprᦊ.ᜀ(A_1, A_2, this.ᜉ(), this.ᜂ(), this.ᜇ(), this.ᜌ(), A_3);
		}
		}
	}

	// Token: 0x060046FD RID: 18173 RVA: 0x002AFF24 File Offset: 0x002AEF24
	public virtual byte[] ᜀ(ExcelVersion A_0)
	{
		byte[] array;
		int num;
		for (;;)
		{
			array = base.ToByteArray(A_0);
			num = 1;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0182;
				case 1:
					if (this.ᜁ <= 65535)
					{
						num2 = 14;
						continue;
					}
					goto IL_008D;
				case 2:
					if (A_0 == ExcelVersion.Version97to2003)
					{
						num2 = 13;
						continue;
					}
					num2 = 7;
					continue;
				case 3:
					goto IL_008D;
				case 4:
					if (true)
					{
					}
					goto IL_0187;
				case 5:
					goto IL_021D;
				case 6:
					if (this.ᜂ <= 255)
					{
						num2 = 15;
						continue;
					}
					goto IL_008D;
				case 7:
					if (A_0 != ExcelVersion.Version2007)
					{
						num2 = 10;
						continue;
					}
					goto IL_0187;
				case 8:
					num2 = 1;
					continue;
				case 9:
					if (this.ᜀ <= 65535)
					{
						num2 = 8;
						continue;
					}
					goto IL_008D;
				case 10:
					IL_008B:
					num2 = 11;
					continue;
				case 11:
					if (A_0 == ExcelVersion.Version2010)
					{
						num2 = 4;
						continue;
					}
					goto IL_0272;
				case 12:
					goto IL_0120;
				case 13:
					num2 = 9;
					continue;
				case 14:
					num2 = 6;
					continue;
				case 15:
					num2 = 16;
					continue;
				case 16:
					if (this.ᜄ > 255)
					{
						num2 = 3;
						continue;
					}
					goto IL_0120;
				}
				break;
				IL_0187:
				BitConverter.GetBytes(this.ᜀ).CopyTo(array, num);
				num += 4;
				BitConverter.GetBytes(this.ᜁ).CopyTo(array, num);
				num += 4;
				BitConverter.GetBytes(this.ᜂ).CopyTo(array, num);
				num += 4;
				array[num++] = this.ᜃ;
				BitConverter.GetBytes(this.ᜄ).CopyTo(array, num);
				num += 4;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008B;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				IL_008D:
				FormulaToken formulaToken = this.ᜅ();
				array[0] = (byte)formulaToken;
				num2 = 12;
				continue;
				IL_0120:
				BitConverter.GetBytes((ushort)this.ᜀ).CopyTo(array, num);
				num += 2;
				BitConverter.GetBytes((ushort)this.ᜁ).CopyTo(array, num);
				num += 2;
				array[num++] = (byte)this.ᜂ;
				array[num++] = this.ᜃ;
				array[num++] = (byte)this.ᜄ;
				num2 = 0;
			}
		}
		IL_0182:
		IL_021D:
		IL_0272:
		array[num] = this.ᜅ;
		return array;
	}

	// Token: 0x060046FE RID: 18174 RVA: 0x002B01B0 File Offset: 0x002AF1B0
	public virtual Ptg ᜀ(int A_0, int A_1, XlsWorkbook A_2)
	{
		switch (0)
		{
		default:
		{
			sprᲔ sprᲔ;
			int num2;
			int num4;
			int num5;
			int num6;
			for (;;)
			{
				sprᲔ = (sprᲔ)base.Offset(A_0, A_1, A_2);
				int num = 7;
				for (;;)
				{
					int num3;
					int num7;
					int num8;
					int num9;
					switch (num)
					{
					case 0:
						if (num2 > A_2.MaxColumnCount - 1)
						{
							num = 26;
							continue;
						}
						goto IL_0381;
					case 1:
						num = 16;
						continue;
					case 2:
						num3 = this.ᜄ();
						goto IL_0128;
					case 3:
						num = 10;
						continue;
					case 4:
						num = 2;
						continue;
					case 5:
						num = 31;
						continue;
					case 6:
						num = 13;
						continue;
					case 7:
						if (!this.ᜏ())
						{
							num = 5;
							continue;
						}
						num = 24;
						continue;
					case 8:
						num = 25;
						continue;
					case 9:
						if (num4 <= A_2.MaxRowCount - 1)
						{
							num = 3;
							continue;
						}
						goto IL_034B;
					case 10:
						if (num2 >= 0)
						{
							num = 19;
							continue;
						}
						goto IL_034B;
					case 11:
						if (num5 <= A_2.MaxRowCount - 1)
						{
							num = 8;
							continue;
						}
						goto IL_034B;
					case 12:
						num = 21;
						continue;
					case 13:
						if (num6 <= A_2.MaxColumnCount - 1)
						{
							num = 12;
							continue;
						}
						goto IL_034B;
					case 14:
						if (num5 >= 0)
						{
							num = 23;
							continue;
						}
						goto IL_034B;
					case 15:
						num7 = this.ᜉ() + A_0;
						goto IL_0301;
					case 16:
						num8 = this.ᜂ();
						goto IL_02CA;
					case 17:
						num7 = this.ᜉ();
						goto IL_0301;
					case 18:
						num3 = this.ᜄ() + A_1;
						goto IL_0128;
					case 19:
						num = 0;
						continue;
					case 20:
						num8 = this.ᜂ() + A_1;
						goto IL_02CA;
					case 21:
						if (num4 >= 0)
						{
							num = 22;
							continue;
						}
						goto IL_034B;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E7;
						default:
							if (false)
							{
							}
							num = 9;
							continue;
						}
						break;
					case 23:
						num = 11;
						continue;
					case 24:
						num9 = this.ᜋ() + A_0;
						goto IL_0276;
					case 25:
						if (num6 >= 0)
						{
							num = 6;
							continue;
						}
						goto IL_034B;
					case 26:
						goto IL_020C;
					case 27:
						if (!this.ᜈ())
						{
							num = 4;
							continue;
						}
						goto IL_00E7;
					case 28:
						num = 17;
						continue;
					case 29:
						if (!this.ᜌ())
						{
							num = 1;
							continue;
						}
						if (true)
						{
						}
						num = 20;
						continue;
					case 30:
						if (!this.ᜇ())
						{
							num = 28;
							continue;
						}
						num = 15;
						continue;
					case 31:
						num9 = this.ᜋ();
						goto IL_0276;
					}
					break;
					IL_00E7:
					num = 18;
					continue;
					IL_0128:
					num6 = num3;
					num = 30;
					continue;
					IL_0276:
					num5 = num9;
					num = 27;
					continue;
					IL_02CA:
					num2 = num8;
					num = 14;
					continue;
					IL_0301:
					num4 = num7;
					num = 29;
				}
			}
			IL_020C:
			IL_034B:
			FormulaToken formulaToken = this.ᜅ();
			return FormulaUtil.ᜀ(formulaToken, new object[] { this });
			IL_0381:
			sprᲔ.ᜄ(num5);
			sprᲔ.ᜃ(num6);
			sprᲔ.ᜁ(num4);
			sprᲔ.ᜅ(num2);
			return sprᲔ;
		}
		}
	}

	// Token: 0x060046FF RID: 18175 RVA: 0x002B055C File Offset: 0x002AF55C
	public virtual Ptg ᜀ(int A_0, int A_1, int A_2, int A_3, Rectangle A_4, int A_5, Rectangle A_6, out bool A_7, XlsWorkbook A_8)
	{
		sprᲔ sprᲔ;
		for (;;)
		{
			sprᲔ = (sprᲔ)base.Offset(A_0, A_1, A_2, A_3, A_4, A_5, A_6, out A_7, A_8);
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_3 != A_5)
					{
						num = 3;
						continue;
					}
					return sprᲔ;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return sprᲔ;
					default:
						if (false)
						{
						}
						if (A_0 == A_5)
						{
							num = 5;
							continue;
						}
						return sprᲔ;
					}
					break;
				case 2:
					if (A_0 == A_3)
					{
						num = 4;
						continue;
					}
					num = 1;
					continue;
				case 3:
					num = 6;
					continue;
				case 4:
					goto IL_006D;
				case 5:
					num = 0;
					continue;
				case 6:
					if (Ptg.RectangleContains(A_6, A_1, A_2))
					{
						num = 7;
						continue;
					}
					return sprᲔ;
				case 7:
					goto IL_0090;
				}
				break;
			}
		}
		IL_006D:
		return this.ᜂ(A_3, A_4, A_5, A_6, ref A_7, A_8);
		IL_0090:
		int num2 = A_6.Top - A_4.Top;
		int num3 = A_6.Left - A_4.Left;
		A_7 = true;
		return sprᲔ.ᜀ(sprᲔ, A_3, A_4, A_5, num2, num3);
	}

	// Token: 0x06004700 RID: 18176 RVA: 0x002B06A0 File Offset: 0x002AF6A0
	public virtual Ptg ᜁ(IWorkbook A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u2596 spr_u;
			int num5;
			int num6;
			short num7;
			for (;;)
			{
				FormulaToken formulaToken = spr\u2596.ᜀ(this.ᜀ());
				spr_u = (spr\u2596)FormulaUtil.ᜁ(formulaToken);
				bool flag = this.ᜀ(A_0);
				bool flag2 = this.ᜁ(A_0);
				int num = 19;
				for (;;)
				{
					int num2;
					short num3;
					int num4;
					switch (num)
					{
					case 0:
						goto IL_0170;
					case 1:
						num2 = this.ᜉ() - A_1;
						goto IL_01FF;
					case 2:
						num3 = (short)(this.ᜄ() - A_2);
						goto IL_027E;
					case 3:
						num3 = (short)this.ᜄ();
						goto IL_027E;
					case 4:
						if (this.ᜌ())
						{
							num = 8;
							continue;
						}
						goto IL_01E7;
					case 5:
						num = 6;
						continue;
					case 6:
						if (flag2)
						{
							num = 0;
							continue;
						}
						num = 1;
						continue;
					case 7:
						if (flag)
						{
							num = 16;
							continue;
						}
						num = 2;
						continue;
					case 8:
						num = 12;
						continue;
					case 9:
						goto IL_01F3;
					case 10:
						num2 = this.ᜉ();
						goto IL_01FF;
					case 11:
						num = 7;
						continue;
					case 12:
						if (flag)
						{
							num = 18;
							continue;
						}
						num = 14;
						continue;
					case 13:
						num4 = this.ᜋ();
						goto IL_01C0;
					case 14:
						goto IL_0190;
					case 15:
						num4 = this.ᜋ() - A_1;
						goto IL_01C0;
					case 16:
						goto IL_0269;
					case 17:
						goto IL_015C;
					case 18:
						goto IL_01E7;
					case 19:
						if (this.ᜏ())
						{
							num = 20;
							continue;
						}
						goto IL_015C;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0190;
						default:
							if (false)
							{
							}
							num = 22;
							continue;
						}
						break;
					case 21:
						if (this.ᜇ())
						{
							num = 5;
							continue;
						}
						goto IL_0170;
					case 22:
						if (flag2)
						{
							num = 17;
							continue;
						}
						num = 15;
						continue;
					case 23:
						if (this.ᜈ())
						{
							num = 11;
							continue;
						}
						goto IL_0269;
					}
					break;
					IL_015C:
					num = 13;
					continue;
					IL_0170:
					num = 10;
					continue;
					IL_01C0:
					num5 = num4;
					num = 23;
					continue;
					IL_01E7:
					num = 9;
					continue;
					IL_01FF:
					num6 = num2;
					num = 4;
					continue;
					IL_0269:
					num = 3;
					continue;
					IL_027E:
					num7 = num3;
					num = 21;
				}
			}
			IL_0190:
			if (true)
			{
			}
			short num8 = (short)(this.ᜂ() - A_2);
			goto IL_02A8;
			IL_01F3:
			num8 = (short)this.ᜂ();
			IL_02A8:
			short num9 = num8;
			spr_u.ᜄ(num5);
			spr_u.ᜁ(num7);
			spr_u.ᜁ(num6);
			spr_u.ᜀ(num9);
			spr_u.ᜀ(this.ᜍ());
			spr_u.ᜁ(this.ᜐ());
			return spr_u;
		}
		}
	}

	// Token: 0x06004701 RID: 18177 RVA: 0x002B0990 File Offset: 0x002AF990
	public sprᲔ ᜄ(bool A_0)
	{
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				int num;
				int num2;
				UtilityMethods.ᜀ(out num, out num2, ExcelVersion.Version2007);
				int num3;
				int num4;
				UtilityMethods.ᜀ(out num3, out num4, ExcelVersion.Version97to2003);
				int num5 = 21;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0334;
						default:
							if (false)
							{
							}
							this.ᜁ(num - 1);
							num5 = 23;
							continue;
						}
						break;
					case 1:
						num5 = 22;
						continue;
					case 2:
						if (this.ᜄ() == 0)
						{
							num5 = 25;
							continue;
						}
						goto IL_011C;
					case 3:
						if (this.ᜉ() == num3 - 1)
						{
							num5 = 0;
							continue;
						}
						return this;
					case 4:
						num5 = 24;
						continue;
					case 5:
						if (this.ᜋ() <= num3)
						{
							num5 = 8;
							continue;
						}
						goto IL_0334;
					case 6:
						num5 = 2;
						continue;
					case 7:
						goto IL_02D9;
					case 8:
						num5 = 17;
						continue;
					case 9:
						if (this.ᜋ() == 0)
						{
							num5 = 4;
							continue;
						}
						goto IL_02DE;
					case 10:
						this.ᜁ(num3 - 1);
						num5 = 12;
						continue;
					case 11:
						num5 = 5;
						continue;
					case 12:
						goto IL_0297;
					case 13:
						goto IL_0117;
					case 14:
						num5 = 3;
						continue;
					case 15:
						if (this.ᜂ() == num2 - 1)
						{
							num5 = 16;
							continue;
						}
						goto IL_011C;
					case 16:
						this.ᜅ(num4 - 1);
						num5 = 7;
						continue;
					case 17:
						if (this.ᜉ() > num3)
						{
							num5 = 13;
							continue;
						}
						return this;
					case 18:
						goto IL_0263;
					case 19:
						if (this.ᜋ() == 0)
						{
							num5 = 14;
							continue;
						}
						return this;
					case 20:
						if (this.ᜄ() <= num4)
						{
							num5 = 1;
							continue;
						}
						goto IL_0334;
					case 21:
						if (A_0)
						{
							num5 = 6;
							continue;
						}
						num5 = 27;
						continue;
					case 22:
						if (this.ᜂ() <= num4)
						{
							num5 = 11;
							continue;
						}
						goto IL_0334;
					case 23:
						goto IL_027D;
					case 24:
						if (this.ᜉ() == num - 1)
						{
							num5 = 10;
							continue;
						}
						goto IL_02DE;
					case 25:
						num5 = 15;
						continue;
					case 26:
						if (this.ᜂ() == num4 - 1)
						{
							num5 = 29;
							continue;
						}
						goto IL_0144;
					case 27:
						if (this.ᜄ() == 0)
						{
							num5 = 28;
							continue;
						}
						goto IL_0144;
					case 28:
						num5 = 26;
						continue;
					case 29:
						this.ᜅ(num2 - 1);
						num5 = 18;
						continue;
					}
					break;
					IL_011C:
					num5 = 9;
					continue;
					IL_0144:
					num5 = 19;
					continue;
					IL_02DE:
					num5 = 20;
				}
			}
			IL_0117:
			goto IL_0334;
			IL_0263:
			IL_027D:
			IL_0297:
			IL_02D9:
			return this;
			IL_0334:
			return this.ᜃ();
		}
	}

	// Token: 0x06004702 RID: 18178 RVA: 0x002B0CDC File Offset: 0x002AFCDC
	private Ptg ᜀ(sprᲔ A_0, int A_1, Rectangle A_2, int A_3, int A_4, int A_5)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			int num3;
			int num4;
			int num5;
			for (;;)
			{
				num = A_1;
				bool flag = this.ᜄ(A_2);
				num2 = A_0.ᜋ();
				num3 = A_0.ᜄ();
				num4 = A_0.ᜉ();
				num5 = A_0.ᜂ();
				if (true)
				{
				}
				int num6 = 0;
				for (;;)
				{
					switch (num6)
					{
					case 0:
						if (flag)
						{
							num6 = 2;
							continue;
						}
						goto IL_00B9;
					case 1:
						goto IL_00B7;
					case 2:
						num = A_3;
						num2 += A_4;
						num3 += A_5;
						num4 += A_4;
						num5 += A_5;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num6 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_00B7:
			IL_00B9:
			FormulaToken formulaToken = spr\u1BFD.ᜀ(this.ᜀ());
			return FormulaUtil.ᜀ(formulaToken, new object[] { num, num2, num3, num4, num5, this.ᜃ, this.ᜅ });
		}
		}
	}

	// Token: 0x06004703 RID: 18179 RVA: 0x002B0E14 File Offset: 0x002AFE14
	private bool ᜄ(Rectangle A_0)
	{
		if (Ptg.RectangleContains(A_0, this.ᜋ(), this.ᜄ()))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0036;
				}
			}
			IL_0036:
			if (false)
			{
			}
			return Ptg.RectangleContains(A_0, this.ᜉ(), this.ᜂ());
		}
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06004704 RID: 18180 RVA: 0x002B0E7C File Offset: 0x002AFE7C
	private Ptg ᜀ(int A_0, int A_1, int A_2, int A_3, ref bool A_4, XlsWorkbook A_5)
	{
		int num = 10;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜀ += A_2;
				this.ᜁ += A_2;
				this.ᜂ += A_3;
				this.ᜄ += A_3;
				A_4 = true;
				num = 8;
				continue;
			case 1:
				num = 4;
				continue;
			case 2:
				if (this.ᜁ + A_2 <= A_5.MaxRowCount - 1)
				{
					num = 7;
					continue;
				}
				goto IL_0094;
			case 3:
				goto IL_01F2;
			case 4:
				if (this.ᜂ + A_3 >= 0)
				{
					num = 9;
					continue;
				}
				goto IL_0094;
			case 5:
				if (A_0 == A_1)
				{
					num = 0;
					continue;
				}
				goto IL_00DF;
			case 6:
				goto IL_0214;
			case 7:
				num = 3;
				continue;
			case 8:
				return this;
			case 9:
				num = 2;
				continue;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_01F2:
				if (this.ᜄ + A_3 > A_5.MaxColumnCount - 1)
				{
					num = 6;
				}
				else
				{
					num = 5;
				}
				break;
			default:
				if (false)
				{
				}
				if (this.ᜁ + A_2 < 0)
				{
					goto IL_0094;
				}
				num = 1;
				break;
			}
		}
		IL_0094:
		FormulaToken formulaToken = this.ᜅ();
		return FormulaUtil.ᜀ(formulaToken, this.ToString(A_5.FormulaUtil), A_5);
		IL_00DF:
		A_4 = true;
		FormulaToken formulaToken2 = spr\u1BFD.ᜀ(this.ᜀ());
		return FormulaUtil.ᜀ(formulaToken2, new object[]
		{
			A_1,
			this.ᜀ + A_2,
			this.ᜂ + A_3,
			this.ᜁ + A_2,
			this.ᜄ + A_3,
			this.ᜃ,
			this.ᜅ
		});
		IL_0214:
		goto IL_0094;
	}

	// Token: 0x06004705 RID: 18181 RVA: 0x002B10A4 File Offset: 0x002B00A4
	private Ptg ᜁ(int A_0, int A_1, int A_2, int A_3, ref bool A_4, IWorkbook A_5)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			for (;;)
			{
				num = this.ᜀ + A_2;
				num2 = this.ᜂ + A_3;
				int num3 = 7;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_021B;
					case 1:
						if (num <= A_5.MaxRowCount - 1)
						{
							num3 = 14;
							continue;
						}
						goto IL_01E3;
					case 2:
						if (num2 > A_5.MaxColumnCount - 1)
						{
							num3 = 0;
							continue;
						}
						num3 = 5;
						continue;
					case 3:
						this.ᜀ = num;
						this.ᜂ = num2;
						A_4 = true;
						num3 = 8;
						continue;
					case 4:
						if (num2 >= 0)
						{
							num3 = 9;
							continue;
						}
						goto IL_01E3;
					case 5:
						if (num <= this.ᜁ)
						{
							num3 = 12;
							continue;
						}
						return this;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A1;
						default:
							if (false)
							{
							}
							if (num2 > this.ᜄ)
							{
								num3 = 13;
								continue;
							}
							num3 = 11;
							continue;
						}
						break;
					case 7:
						if (num >= 0)
						{
							num3 = 10;
							continue;
						}
						goto IL_01E3;
					case 8:
						return this;
					case 9:
						num3 = 1;
						continue;
					case 10:
						num3 = 4;
						continue;
					case 11:
						if (A_0 == A_1)
						{
							goto IL_00A1;
						}
						goto IL_0168;
					case 12:
						num3 = 6;
						continue;
					case 13:
						goto IL_00EC;
					case 14:
						if (true)
						{
						}
						num3 = 2;
						continue;
					}
					break;
					IL_00A1:
					num3 = 3;
				}
			}
			IL_00EC:
			return this;
			IL_0168:
			A_4 = true;
			FormulaToken formulaToken = spr\u1BFD.ᜀ(this.ᜀ());
			return FormulaUtil.ᜀ(formulaToken, new object[] { A_1, num, num2, this.ᜁ, this.ᜄ, this.ᜃ, this.ᜅ });
			IL_01E3:
			FormulaToken formulaToken2 = this.ᜅ();
			return FormulaUtil.ᜀ(formulaToken2, this.ToString());
			IL_021B:
			goto IL_01E3;
		}
		}
	}

	// Token: 0x06004706 RID: 18182 RVA: 0x002B12F8 File Offset: 0x002B02F8
	private Ptg ᜀ(int A_0, int A_1, int A_2, int A_3, ref bool A_4, IWorkbook A_5)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			for (;;)
			{
				num = this.ᜁ + A_2;
				num2 = this.ᜄ + A_3;
				int num3 = 8;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 1;
						continue;
					case 1:
						if (num2 >= 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_01E3;
					case 2:
						num3 = 7;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A1;
						default:
							if (false)
							{
							}
							if (num2 < this.ᜂ)
							{
								num3 = 14;
								continue;
							}
							num3 = 4;
							continue;
						}
						break;
					case 4:
						if (A_0 == A_1)
						{
							goto IL_00A1;
						}
						goto IL_0168;
					case 5:
						return this;
					case 6:
						num3 = 3;
						continue;
					case 7:
						if (num <= A_5.MaxRowCount - 1)
						{
							num3 = 11;
							continue;
						}
						goto IL_01E3;
					case 8:
						if (num >= 0)
						{
							num3 = 0;
							continue;
						}
						goto IL_01E3;
					case 9:
						goto IL_021B;
					case 10:
						if (num2 > A_5.MaxColumnCount - 1)
						{
							num3 = 9;
							continue;
						}
						num3 = 13;
						continue;
					case 11:
						num3 = 10;
						continue;
					case 12:
						this.ᜁ = num;
						this.ᜄ = num2;
						A_4 = true;
						if (true)
						{
						}
						num3 = 5;
						continue;
					case 13:
						if (num >= this.ᜀ)
						{
							num3 = 6;
							continue;
						}
						return this;
					case 14:
						goto IL_00EC;
					}
					break;
					IL_00A1:
					num3 = 12;
				}
			}
			IL_00EC:
			return this;
			IL_0168:
			A_4 = true;
			FormulaToken formulaToken = spr\u1BFD.ᜀ(this.ᜀ());
			return FormulaUtil.ᜀ(formulaToken, new object[] { A_1, this.ᜀ, this.ᜂ, num, num2, this.ᜃ, this.ᜅ });
			IL_01E3:
			FormulaToken formulaToken2 = this.ᜅ();
			return FormulaUtil.ᜀ(formulaToken2, this.ToString());
			IL_021B:
			goto IL_01E3;
		}
		}
	}

	// Token: 0x06004707 RID: 18183 RVA: 0x002B154C File Offset: 0x002B054C
	private bool ᜃ(Rectangle A_0)
	{
		if (Ptg.RectangleContains(A_0, this.ᜋ(), this.ᜄ()))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0036;
				}
			}
			IL_0036:
			if (true)
			{
			}
			if (false)
			{
			}
			return Ptg.RectangleContains(A_0, this.ᜋ(), this.ᜂ());
		}
		return false;
	}

	// Token: 0x06004708 RID: 18184 RVA: 0x002B15B4 File Offset: 0x002B05B4
	private bool ᜂ(Rectangle A_0)
	{
		if (Ptg.RectangleContains(A_0, this.ᜉ(), this.ᜄ()))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0036;
				}
			}
			IL_0036:
			if (true)
			{
			}
			if (false)
			{
			}
			return Ptg.RectangleContains(A_0, this.ᜉ(), this.ᜂ());
		}
		return false;
	}

	// Token: 0x06004709 RID: 18185 RVA: 0x002B161C File Offset: 0x002B061C
	private bool ᜁ(Rectangle A_0)
	{
		if (!Ptg.RectangleContains(A_0, this.ᜋ(), this.ᜄ()))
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
				return false;
			}
		}
		if (true)
		{
		}
		return Ptg.RectangleContains(A_0, this.ᜉ(), this.ᜄ());
	}

	// Token: 0x0600470A RID: 18186 RVA: 0x002B1684 File Offset: 0x002B0684
	private bool ᜀ(Rectangle A_0)
	{
		if (!Ptg.RectangleContains(A_0, this.ᜋ(), this.ᜂ()))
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
				return false;
			}
		}
		if (true)
		{
		}
		return Ptg.RectangleContains(A_0, this.ᜉ(), this.ᜂ());
	}

	// Token: 0x0600470B RID: 18187 RVA: 0x002B16EC File Offset: 0x002B06EC
	private Ptg ᜂ(int A_0, Rectangle A_1, int A_2, Rectangle A_3, ref bool A_4, XlsWorkbook A_5)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			for (;;)
			{
				num = A_3.Top - A_1.Top;
				num2 = A_3.Left - A_1.Left;
				int num3 = 15;
				for (;;)
				{
					bool flag;
					bool flag2;
					bool flag3;
					bool flag4;
					bool flag5;
					bool flag6;
					switch (num3)
					{
					case 0:
						goto IL_0136;
					case 1:
						return this;
					case 2:
						num3 = 14;
						continue;
					case 3:
						goto IL_0462;
					case 4:
						if (A_0 == A_2)
						{
							num3 = 28;
							continue;
						}
						goto IL_0269;
					case 5:
						if (num2 == 0)
						{
							num3 = 0;
							continue;
						}
						goto IL_03F9;
					case 6:
						if (num == 0)
						{
							num3 = 25;
							continue;
						}
						goto IL_0138;
					case 7:
						if (A_0 == A_2)
						{
							num3 = 37;
							continue;
						}
						goto IL_03F9;
					case 8:
						num3 = 36;
						continue;
					case 9:
						flag = Ptg.RectangleContains(A_3, this.ᜉ(), this.ᜂ());
						goto IL_01EE;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0136;
						default:
							if (false)
							{
							}
							num3 = 16;
							continue;
						}
						break;
					case 11:
						if (!flag2)
						{
							num3 = 3;
							continue;
						}
						goto IL_0118;
					case 12:
						num3 = 35;
						continue;
					case 13:
						if (!flag3)
						{
							num3 = 24;
							continue;
						}
						goto IL_0118;
					case 14:
						flag = Ptg.RectangleContains(A_1, this.ᜉ(), this.ᜂ());
						goto IL_01EE;
					case 15:
						if (num == 0)
						{
							num3 = 8;
							continue;
						}
						goto IL_0269;
					case 16:
						flag4 = Ptg.RectangleContains(A_3, this.ᜋ(), this.ᜄ());
						goto IL_041C;
					case 17:
						if (flag5)
						{
							num3 = 31;
							continue;
						}
						return this;
					case 18:
						if (A_0 == A_2)
						{
							num3 = 29;
							continue;
						}
						goto IL_0138;
					case 19:
						flag4 = Ptg.RectangleContains(A_1, this.ᜋ(), this.ᜄ());
						goto IL_041C;
					case 20:
						goto IL_03F4;
					case 21:
						if (num >= 0)
						{
							num3 = 2;
							continue;
						}
						num3 = 9;
						continue;
					case 22:
						if (this.ᜋ() == 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_0307;
					case 23:
						num3 = 4;
						continue;
					case 24:
						num3 = 26;
						continue;
					case 25:
						num3 = 18;
						continue;
					case 26:
						if (!flag6)
						{
							num3 = 33;
							continue;
						}
						goto IL_0118;
					case 27:
						if (num >= 0)
						{
							num3 = 10;
							continue;
						}
						num3 = 19;
						continue;
					case 28:
						return this;
					case 29:
						goto IL_0303;
					case 30:
						if (!flag3)
						{
							if (true)
							{
							}
							num3 = 12;
							continue;
						}
						goto IL_0212;
					case 31:
						num3 = 11;
						continue;
					case 32:
						num3 = 22;
						continue;
					case 33:
						num3 = 34;
						continue;
					case 34:
						if (A_5.MaxRowCount - 1 == this.ᜉ())
						{
							num3 = 32;
							continue;
						}
						goto IL_0307;
					case 35:
						if (flag6)
						{
							num3 = 20;
							continue;
						}
						return this;
					case 36:
						if (num2 == 0)
						{
							num3 = 23;
							continue;
						}
						goto IL_0269;
					case 37:
						goto IL_01C8;
					}
					break;
					IL_0118:
					num3 = 5;
					continue;
					IL_0136:
					num3 = 7;
					continue;
					IL_0138:
					num3 = 30;
					continue;
					IL_01EE:
					flag6 = flag;
					num3 = 13;
					continue;
					IL_0269:
					num3 = 27;
					continue;
					IL_0307:
					Rectangle rectangle = Rectangle.FromLTRB(this.ᜄ(), this.ᜋ(), this.ᜂ(), this.ᜉ());
					flag5 = Ptg.RectangleContains(rectangle, A_3.Top, rectangle.Left);
					flag2 = Ptg.RectangleContains(rectangle, A_3.Bottom, rectangle.Right);
					num3 = 17;
					continue;
					IL_03F9:
					num3 = 6;
					continue;
					IL_041C:
					flag3 = flag4;
					num3 = 21;
				}
			}
			return this;
			IL_01C8:
			return this.ᜁ(A_0, A_1, num, A_3, ref A_4, A_5);
			IL_0212:
			return this.ᜀ(A_0, A_2, num, num2, ref A_4, A_5);
			IL_0303:
			return this.ᜀ(A_0, A_1, num2, A_3, ref A_4, A_5);
			IL_03F4:
			goto IL_0212;
			IL_0462:
			return this;
		}
		}
	}

	// Token: 0x0600470C RID: 18188 RVA: 0x002B1B64 File Offset: 0x002B0B64
	private Ptg ᜁ(int A_0, Rectangle A_1, int A_2, Rectangle A_3, ref bool A_4, XlsWorkbook A_5)
	{
		switch (0)
		{
		default:
		{
			int num = 34;
			for (;;)
			{
				bool flag;
				bool flag2;
				bool flag3;
				bool flag4;
				Rectangle rectangle2;
				Rectangle rectangle;
				switch (num)
				{
				case 0:
					if (A_2 >= 0)
					{
						num = 12;
						continue;
					}
					num = 1;
					continue;
				case 1:
					flag = this.ᜂ(A_3);
					goto IL_0394;
				case 2:
					goto IL_0134;
				case 3:
					goto IL_0108;
				case 4:
					return this;
				case 5:
					goto IL_027E;
				case 6:
					num = 23;
					continue;
				case 7:
					num = 21;
					continue;
				case 8:
					if (flag2)
					{
						num = 10;
						continue;
					}
					num = 33;
					continue;
				case 9:
					if (flag2)
					{
						num = 11;
						continue;
					}
					goto IL_017B;
				case 10:
					goto IL_0196;
				case 11:
					num = 32;
					continue;
				case 12:
					num = 35;
					continue;
				case 13:
					flag2 = !this.ᜃ(A_3);
					num = 14;
					continue;
				case 14:
					goto IL_0306;
				case 15:
					num = 17;
					continue;
				case 16:
					flag3 = this.ᜃ(A_1);
					goto IL_02C2;
				case 17:
					flag3 = this.ᜃ(A_3);
					goto IL_02C2;
				case 18:
					num = 27;
					continue;
				case 19:
					this.ᜁ((int)((ushort)(A_3.Top - 1)));
					num = 29;
					continue;
				case 20:
					if (this.ᜀ >= A_1.Y)
					{
						num = 22;
						continue;
					}
					flag2 = false;
					num = 30;
					continue;
				case 21:
					if (A_2 > 0)
					{
						num = 18;
						continue;
					}
					goto IL_0306;
				case 22:
					if (true)
					{
					}
					flag2 = true;
					num = 2;
					continue;
				case 23:
					if (this.ᜉ() != A_3.Bottom)
					{
						num = 24;
						continue;
					}
					return this;
				case 24:
					num = 28;
					continue;
				case 25:
					goto IL_023F;
				case 26:
					if (A_1.X <= A_3.X)
					{
						num = 7;
						continue;
					}
					goto IL_0306;
				case 27:
					if (!flag2)
					{
						num = 13;
						continue;
					}
					goto IL_0306;
				case 28:
					if (this.ᜋ() == A_3.Top)
					{
						num = 25;
						continue;
					}
					num = 31;
					continue;
				case 29:
					return this;
				case 30:
					goto IL_0134;
				case 31:
					if (A_2 < 0)
					{
						num = 19;
						continue;
					}
					this.ᜄ((int)((ushort)(A_3.Bottom + 1)));
					num = 4;
					continue;
				case 32:
					if (!flag4)
					{
						goto IL_017B;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0108;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 33:
					if (flag4)
					{
						num = 36;
						continue;
					}
					rectangle = Rectangle.Intersect(rectangle2, A_3);
					num = 3;
					continue;
				case 35:
					flag = this.ᜂ(A_1);
					goto IL_0394;
				case 36:
					goto IL_0210;
				}
				if (A_2 >= 0)
				{
					num = 15;
					continue;
				}
				num = 16;
				continue;
				IL_0108:
				if (!rectangle.IsEmpty)
				{
					num = 6;
					continue;
				}
				return this;
				IL_0134:
				num = 0;
				continue;
				IL_017B:
				num = 8;
				continue;
				IL_02C2:
				flag2 = flag3;
				num = 26;
				continue;
				IL_0306:
				num = 20;
				continue;
				IL_0394:
				flag4 = flag;
				rectangle2 = Rectangle.FromLTRB(this.ᜄ(), this.ᜋ(), this.ᜂ(), this.ᜉ());
				num = 9;
			}
			IL_0196:
			return this.ᜃ(A_0, A_2, A_1, A_3, ref A_4, A_5);
			IL_0210:
			return this.ᜂ(A_0, A_2, A_1, A_3, ref A_4, A_5);
			IL_023F:
			return this;
			IL_027E:
			return this.ᜀ(A_0, A_0, A_2, 0, ref A_4, A_5);
		}
		}
	}

	// Token: 0x0600470D RID: 18189 RVA: 0x002B1F94 File Offset: 0x002B0F94
	private Ptg ᜃ(int A_0, int A_1, Rectangle A_2, Rectangle A_3, ref bool A_4, IWorkbook A_5)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_3.Top <= A_2.Bottom)
				{
					num = 3;
					continue;
				}
				this.ᜄ((int)((ushort)(this.ᜋ() + A_1)));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0073;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				break;
			case 2:
				goto IL_0073;
			case 3:
				this.ᜄ((int)((ushort)(A_2.Top + A_1)));
				num = 6;
				continue;
			case 4:
				goto IL_003C;
			case 5:
				return this;
			case 6:
				goto IL_00FE;
			case 7:
				if (this.ᜋ() + A_1 <= this.ᜉ())
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				return this;
			}
			if (A_1 < 0)
			{
				num = 4;
				continue;
			}
			num = 7;
			continue;
			IL_0073:
			num = 0;
		}
		IL_003C:
		return this.ᜁ(A_0, A_0, A_1, 0, ref A_4, A_5);
		IL_00FE:
		return this;
	}

	// Token: 0x0600470E RID: 18190 RVA: 0x002B20A4 File Offset: 0x002B10A4
	private Ptg ᜂ(int A_0, int A_1, Rectangle A_2, Rectangle A_3, ref bool A_4, IWorkbook A_5)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				goto IL_0032;
			case 2:
				goto IL_0030;
			case 3:
				return this;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0032;
				default:
					if (false)
					{
					}
					if (this.ᜉ() + A_1 >= this.ᜋ())
					{
						num = 1;
						continue;
					}
					return this;
				}
				break;
			}
			if (A_1 > 0)
			{
				num = 2;
				continue;
			}
			num = 4;
			continue;
			IL_0032:
			this.ᜁ((int)((ushort)(this.ᜉ() + A_1)));
			num = 3;
		}
		IL_0030:
		return this.ᜀ(A_0, A_0, A_1, 0, ref A_4, A_5);
	}

	// Token: 0x0600470F RID: 18191 RVA: 0x002B2160 File Offset: 0x002B1160
	private Ptg ᜀ(int A_0, Rectangle A_1, int A_2, Rectangle A_3, ref bool A_4, XlsWorkbook A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = this.ᜁ(A_1);
				bool flag2 = this.ᜀ(A_1);
				Rectangle rectangle = Rectangle.FromLTRB(this.ᜄ(), this.ᜋ(), this.ᜂ(), this.ᜉ());
				int num = 25;
				for (;;)
				{
					Rectangle rectangle2;
					switch (num)
					{
					case 0:
						if (A_2 < 0)
						{
							num = 15;
							continue;
						}
						this.ᜃ((int)((byte)(A_3.Right + 1)));
						num = 7;
						continue;
					case 1:
						if (flag2)
						{
							num = 20;
							continue;
						}
						goto IL_0133;
					case 2:
						goto IL_02E3;
					case 3:
						goto IL_030D;
					case 4:
						if (!flag2)
						{
							num = 24;
							continue;
						}
						goto IL_0182;
					case 5:
						num = 14;
						continue;
					case 6:
						if (!rectangle2.IsEmpty)
						{
							num = 5;
							continue;
						}
						return this;
					case 7:
						goto IL_0235;
					case 8:
						goto IL_014E;
					case 9:
						goto IL_017D;
					case 10:
						if (!flag)
						{
							num = 17;
							continue;
						}
						goto IL_0182;
					case 11:
						if (flag2)
						{
							num = 16;
							continue;
						}
						num = 10;
						continue;
					case 12:
						num = 1;
						continue;
					case 13:
						if (this.ᜂ() != A_3.Right)
						{
							num = 22;
							continue;
						}
						return this;
					case 14:
						if (this.ᜀ(A_3, rectangle))
						{
							num = 19;
							continue;
						}
						goto IL_00CD;
					case 15:
						this.ᜅ((int)((byte)(A_3.Left - 1)));
						num = 9;
						continue;
					case 16:
						goto IL_01F3;
					case 17:
						num = 4;
						continue;
					case 18:
						if (flag)
						{
							num = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017D;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 11;
							continue;
						}
						break;
					case 19:
						num = 23;
						continue;
					case 20:
						goto IL_0278;
					case 21:
						if (this.ᜄ() == A_3.Left)
						{
							num = 2;
							continue;
						}
						num = 0;
						continue;
					case 22:
						num = 21;
						continue;
					case 23:
						if (this.ᜁ(A_1, rectangle))
						{
							num = 3;
							continue;
						}
						goto IL_00CD;
					case 24:
						return this;
					case 25:
						if (flag)
						{
							num = 12;
							continue;
						}
						goto IL_0133;
					}
					break;
					IL_00CD:
					num = 13;
					continue;
					IL_0133:
					num = 18;
					continue;
					IL_0182:
					rectangle2 = Rectangle.Intersect(rectangle, A_3);
					num = 6;
				}
			}
			return this;
			IL_014E:
			return this.ᜁ(A_0, A_2, A_1, A_3, ref A_4, A_5);
			IL_017D:
			return this;
			IL_01F3:
			return this.ᜀ(A_0, A_2, A_1, A_3, ref A_4, A_5);
			IL_0235:
			return this;
			IL_0278:
			return this.ᜀ(A_0, A_0, 0, A_2, ref A_4, A_5);
			IL_02E3:
			return this;
			IL_030D:
			return this.ᜃ();
		}
	}

	// Token: 0x06004710 RID: 18192 RVA: 0x002B2484 File Offset: 0x002B1484
	private bool ᜁ(Rectangle A_0, Rectangle A_1)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0.Left <= A_1.Right)
				{
					num = 3;
					continue;
				}
				return true;
			case 1:
				num = 2;
				continue;
			case 2:
				goto IL_00B4;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B4;
				default:
					goto IL_0063;
				}
				break;
			case 5:
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (A_0.Top <= A_1.Bottom)
			{
				num = 1;
				continue;
			}
			return true;
			IL_00B4:
			if (A_0.Bottom < A_1.Top)
			{
				return true;
			}
			num = 5;
		}
		IL_0063:
		if (false)
		{
		}
		return A_0.Right < A_1.Left;
	}

	// Token: 0x06004711 RID: 18193 RVA: 0x002B2564 File Offset: 0x002B1564
	private bool ᜀ(Rectangle A_0, Rectangle A_1)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00AF;
			case 1:
				num = 2;
				continue;
			case 2:
				if (A_0.Top <= A_1.Top)
				{
					num = 5;
					continue;
				}
				goto IL_00CC;
			case 3:
				num = 0;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AF;
				default:
					goto IL_005B;
				}
				break;
			}
			if (A_0.Left <= A_1.Left)
			{
				num = 3;
				continue;
			}
			goto IL_00CC;
			IL_00AF:
			if (A_0.Right < A_1.Right)
			{
				goto IL_00CC;
			}
			num = 1;
		}
		IL_005B:
		if (false)
		{
		}
		return A_0.Bottom >= A_1.Bottom;
		IL_00CC:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06004712 RID: 18194 RVA: 0x002B2648 File Offset: 0x002B1648
	private Ptg ᜁ(int A_0, int A_1, Rectangle A_2, Rectangle A_3, ref bool A_4, IWorkbook A_5)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				goto IL_00DF;
			case 2:
				this.ᜃ((int)((byte)(A_2.Right + 1)));
				num = 1;
				continue;
			case 3:
				if (A_3.Left <= A_2.Right)
				{
					goto IL_0079;
				}
				this.ᜃ((int)((byte)(this.ᜄ() + A_1)));
				num = 4;
				continue;
			case 4:
				return this;
			case 6:
				goto IL_0046;
			case 7:
				if (true)
				{
				}
				if (this.ᜄ() + A_1 <= this.ᜂ())
				{
					num = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0079;
				default:
					goto IL_00F7;
				}
				break;
			}
			if (A_1 < 0)
			{
				num = 6;
				continue;
			}
			num = 7;
			continue;
			IL_0079:
			num = 2;
		}
		IL_0046:
		return this.ᜁ(A_0, A_0, 0, A_1, ref A_4, A_5);
		IL_00DF:
		return this;
		IL_00F7:
		if (false)
		{
		}
		return this;
	}

	// Token: 0x06004713 RID: 18195 RVA: 0x002B2754 File Offset: 0x002B1754
	private Ptg ᜀ(int A_0, int A_1, Rectangle A_2, Rectangle A_3, ref bool A_4, IWorkbook A_5)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (A_3.Right <= A_2.Left)
				{
					if (true)
					{
					}
					num = 7;
					continue;
				}
				this.ᜅ((int)((byte)(this.ᜂ() + A_1)));
				num = 6;
				continue;
			case 2:
				goto IL_0063;
			case 3:
				num = 1;
				continue;
			case 4:
				goto IL_0049;
			case 5:
				if (this.ᜂ() + A_1 >= this.ᜄ())
				{
					num = 3;
					continue;
				}
				return this;
			case 6:
				return this;
			case 7:
				this.ᜅ((int)((byte)(A_2.Left + 1)));
				num = 2;
				continue;
			}
			if (A_1 > 0)
			{
				num = 4;
			}
			else
			{
				num = 5;
			}
		}
		IL_0049:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0063:
			break;
		default:
			if (false)
			{
			}
			return this.ᜀ(A_0, A_0, 0, A_1, ref A_4, A_5);
		}
		return this;
	}

	// Token: 0x06004714 RID: 18196 RVA: 0x002B286C File Offset: 0x002B186C
	public IXLSRange ᜀ(IWorkbook A_0, IWorksheet A_1)
	{
		int num = 19;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜄ() > this.ᜂ())
				{
					num2 = 3;
					continue;
				}
				goto IL_00C6;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0084;
				}
				break;
			case 3:
			{
				int num3 = this.ᜂ();
				this.ᜅ(this.ᜄ());
				this.ᜃ(num3);
				num2 = 1;
				continue;
			}
			case 4:
				goto IL_004A;
			}
			if (true)
			{
			}
			if (A_1 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_004A:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊⡌⩎═", num));
		IL_0084:
		if (false)
		{
		}
		IL_00C6:
		return A_1[this.ᜋ() + 1, this.ᜄ() + 1, this.ᜉ() + 1, this.ᜂ() + 1];
	}

	// Token: 0x06004715 RID: 18197 RVA: 0x002B2968 File Offset: 0x002B1968
	public Rectangle ᜎ()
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
		return Rectangle.FromLTRB(this.ᜄ(), this.ᜋ(), this.ᜂ(), this.ᜉ());
	}

	// Token: 0x06004716 RID: 18198 RVA: 0x002B29C0 File Offset: 0x002B19C0
	public Ptg ᜅ(Rectangle A_0)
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
		sprᲔ sprᲔ = (sprᲔ)base.Clone();
		sprᲔ.ᜃ(A_0.Left);
		sprᲔ.ᜅ(A_0.Right);
		sprᲔ.ᜄ(A_0.Top);
		sprᲔ.ᜁ(A_0.Bottom);
		return sprᲔ;
	}

	// Token: 0x06004717 RID: 18199 RVA: 0x002B2A3C File Offset: 0x002B1A3C
	public virtual Ptg ᜊ()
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
		FormulaToken formulaToken = this.ᜅ();
		return FormulaUtil.ᜀ(formulaToken, new object[] { this });
	}

	// Token: 0x06004718 RID: 18200 RVA: 0x002B2A90 File Offset: 0x002B1A90
	public Ptg ᜂ(int A_0)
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
		int num = sprᲔ.ᜀ(this.TokenCode);
		FormulaToken formulaToken = spr\u1BFD.ᜀ(num);
		return new spr\u1BFD(A_0, this.ᜋ(), this.ᜄ(), this.ᜉ(), this.ᜂ(), this.ᜍ(), this.ᜐ())
		{
			TokenCode = formulaToken
		};
	}

	// Token: 0x0400204C RID: 8268
	private int ᜀ;

	// Token: 0x0400204D RID: 8269
	private int ᜁ;

	// Token: 0x0400204E RID: 8270
	private int ᜂ;

	// Token: 0x0400204F RID: 8271
	protected byte ᜃ;

	// Token: 0x04002050 RID: 8272
	private int ᜄ;

	// Token: 0x04002051 RID: 8273
	protected byte ᜅ;
}
