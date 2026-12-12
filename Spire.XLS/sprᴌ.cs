using System;
using System.Collections.Generic;
using Spire.Xls;
using Spire.Xls.Charts;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000425 RID: 1061
internal class sprᴌ : XlsObject, IChartTrendLine
{
	// Token: 0x06004032 RID: 16434 RVA: 0x00240C38 File Offset: 0x0023FC38
	static sprᴌ()
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᴌ.ᜁ = new Dictionary<TrendLineType, string>(6);
		sprᴌ.ᜁ.Add(TrendLineType.Exponential, RecordTableEnumerator.b("\u0345ぇ㩉⍋⁍繏牑", num));
		sprᴌ.ᜁ.Add(TrendLineType.Linear, RecordTableEnumerator.b("\u0a45ⅇ⑉⥋⽍≏牑", num));
		sprᴌ.ᜁ.Add(TrendLineType.Logarithmic, RecordTableEnumerator.b("\u0a45❇ⵉ手湍", num));
		sprᴌ.ᜁ.Add(TrendLineType.Moving_Average, RecordTableEnumerator.b("晅㡇⽉㹋恍灏ὑ㭓⁕癗穙ᵛ⡝ݟ䱡䑣", num));
		sprᴌ.ᜁ.Add(TrendLineType.Polynomial, RecordTableEnumerator.b("ᙅ❇♉㕋恍灏", num));
		sprᴌ.ᜁ.Add(TrendLineType.Power, RecordTableEnumerator.b("ᙅ❇㵉⥋㱍灏", num));
	}

	// Token: 0x06004033 RID: 16435 RVA: 0x00240D20 File Offset: 0x0023FD20
	internal sprᴌ(spr\u1DF5 A_0, object A_1)
	{
		this.ᜆ = TrendLineType.Linear;
		this.ᜇ = true;
		this.ᜈ = "";
		base..ctor(A_0, A_1);
		this.ᜃ();
		this.ᜄ = new ChartBorder((spr\u2158)base.ReservedHandle, this);
		this.ᜄ.HasLineProperties = true;
		this.ᜂ = (spr\u17F4)spr\u175E.ᜀ(TBIFFRecord.ChartSerAuxTrend);
	}

	// Token: 0x06004034 RID: 16436 RVA: 0x00240D8C File Offset: 0x0023FD8C
	private void ᜃ()
	{
		int num = 5;
		for (;;)
		{
			this.ᜅ = (XlsChartSerie)base.FindParent(typeof(XlsChartSerie));
			if (this.ᜅ != null)
			{
				return;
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
				goto IL_0056;
			}
		}
		IL_0056:
		if (false)
		{
		}
		throw new NotSupportedException(RecordTableEnumerator.b("砺尼儾⽀ⱂㅄ杆⽈≊⍌⭎煐⍒㑔╖㱘㕚⥜罞\u0e60Ţཤɦ੨ὪṬ", num));
	}

	// Token: 0x06004035 RID: 16437 RVA: 0x00240E0C File Offset: 0x0023FE0C
	internal sprᴌ(spr\u1DF5 A_0, object A_1, IList<BiffRecordRaw> A_2, ref int A_3, out XlsChartLegendEntry A_4)
	{
		int num = 8;
		this.ᜆ = TrendLineType.Linear;
		this.ᜇ = true;
		this.ᜈ = "";
		base..ctor(A_0, A_1);
		if (A_2 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("娽ℿ㙁╃", num));
		}
		this.ᜃ();
		A_4 = null;
		this.ᜀ(A_2, ref A_3, ref A_4);
	}

	// Token: 0x06004036 RID: 16438 RVA: 0x00240E74 File Offset: 0x0023FE74
	public IChartBorder ᜄ()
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
		return this.ᜄ;
	}

	// Token: 0x06004037 RID: 16439 RVA: 0x00240EB8 File Offset: 0x0023FEB8
	internal IShadow \u1713()
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						this.ᜃ = new ChartShadow(base.AppImplementation, this);
						if (true)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_0076;
				}
				if (this.ᜃ != null)
				{
					goto IL_0078;
				}
				num = 1;
			}
		}
		IL_0076:
		IL_0078:
		return this.ᜃ;
	}

	// Token: 0x06004038 RID: 16440 RVA: 0x00240F44 File Offset: 0x0023FF44
	public bool ᜍ()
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
		return this.ᜃ != null;
	}

	// Token: 0x06004039 RID: 16441 RVA: 0x00240F8C File Offset: 0x0023FF8C
	internal void ᜂ(bool A_0)
	{
		while (A_0)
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
				this.\u1713();
				return;
			}
		}
		this.ᜃ = null;
	}

	// Token: 0x0600403A RID: 16442 RVA: 0x00240FDC File Offset: 0x0023FFDC
	internal IFormat3D ᜋ()
	{
		for (;;)
		{
			IL_0000:
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						this.ᜋ = new Format3D(base.AppImplementation, this);
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0076;
				}
				if (true)
				{
				}
				if (this.ᜋ != null)
				{
					goto IL_0078;
				}
				num = 0;
			}
		}
		IL_0076:
		IL_0078:
		return this.ᜋ;
	}

	// Token: 0x0600403B RID: 16443 RVA: 0x00241068 File Offset: 0x00240068
	public bool \u1715()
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
		return this.ᜋ != null;
	}

	// Token: 0x0600403C RID: 16444 RVA: 0x002410B0 File Offset: 0x002400B0
	internal void ᜄ(bool A_0)
	{
		while (A_0)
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
				this.ᜋ();
				return;
			}
		}
		this.ᜋ = null;
	}

	// Token: 0x0600403D RID: 16445 RVA: 0x00241100 File Offset: 0x00240100
	public double ᜆ()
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
		return this.ᜂ.ᜈ();
	}

	// Token: 0x0600403E RID: 16446 RVA: 0x00241148 File Offset: 0x00240148
	public void ᜁ(double A_0)
	{
		for (;;)
		{
			IL_0000:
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
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						this.ᜂ();
						this.ᜀ(A_0);
						this.ᜂ.ᜂ(A_0);
						num = 0;
						continue;
					}
					break;
				}
				if (A_0 == this.ᜆ())
				{
					return;
				}
				num = 2;
			}
		}
	}

	// Token: 0x0600403F RID: 16447 RVA: 0x002411D8 File Offset: 0x002401D8
	public double ᜌ()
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
		return this.ᜂ.ᜃ();
	}

	// Token: 0x06004040 RID: 16448 RVA: 0x00241220 File Offset: 0x00240220
	public void ᜂ(double A_0)
	{
		int num = 14;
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
					this.ᜂ();
					num2 = 4;
					continue;
				case 2:
					goto IL_0082;
				case 3:
					goto IL_00C0;
				case 4:
					if (A_0 < 0.0)
					{
						num2 = 3;
						continue;
					}
					this.ᜂ.ᜁ(A_0);
					goto IL_007A;
				}
				if (this.ᜌ() != A_0)
				{
					num2 = 0;
					continue;
				}
				return;
			}
			IL_007A:
			num2 = 2;
		}
		IL_0082:
		return;
		IL_00C0:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("Ƀ⥅㩇㵉ⵋ㱍㑏", num));
	}

	// Token: 0x06004041 RID: 16449 RVA: 0x002412F0 File Offset: 0x002402F0
	public bool ᜐ()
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
		return this.ᜂ.ᜄ();
	}

	// Token: 0x06004042 RID: 16450 RVA: 0x00241338 File Offset: 0x00240338
	public void ᜅ(bool A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						this.ᜂ();
						this.ᜂ.ᜀ(A_0);
						this.ᜀ(A_0);
						num = 0;
						continue;
					}
					break;
				}
				if (A_0 == this.ᜐ())
				{
					return;
				}
				num = 1;
			}
		}
	}

	// Token: 0x06004043 RID: 16451 RVA: 0x002413C8 File Offset: 0x002403C8
	public bool \u1712()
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
		return this.ᜂ.ᜀ();
	}

	// Token: 0x06004044 RID: 16452 RVA: 0x00241410 File Offset: 0x00240410
	public void ᜁ(bool A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						this.ᜂ();
						this.ᜂ.ᜁ(A_0);
						this.ᜀ(A_0);
						if (true)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					return;
				}
				if (A_0 == this.\u1712())
				{
					return;
				}
				num = 0;
			}
		}
	}

	// Token: 0x06004045 RID: 16453 RVA: 0x002414A0 File Offset: 0x002404A0
	public double ᜎ()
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
		return this.ᜂ.ᜆ();
	}

	// Token: 0x06004046 RID: 16454 RVA: 0x002414E8 File Offset: 0x002404E8
	public void ᜃ(double A_0)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 <= 0.0)
				{
					num2 = 4;
					continue;
				}
				goto IL_00D0;
			case 1:
				goto IL_00A3;
			case 2:
				goto IL_00E7;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A3;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 4:
				goto IL_00A1;
			case 5:
				num2 = 0;
				continue;
			case 6:
				if (this.ᜇ() == TrendLineType.Exponential)
				{
					num2 = 5;
					continue;
				}
				goto IL_00D0;
			}
			if (this.ᜎ() != A_0)
			{
				num2 = 1;
				continue;
			}
			goto IL_00E9;
			IL_00A3:
			this.ᜂ();
			this.ᜁ();
			num2 = 6;
			continue;
			IL_00D0:
			this.ᜂ.ᜀ(A_0);
			num2 = 2;
		}
		IL_00A1:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ཅ♇㹉⥋㱍㍏㝑\u2453≕", num));
		IL_00E7:
		IL_00E9:
		if (true)
		{
		}
	}

	// Token: 0x06004047 RID: 16455 RVA: 0x002415E8 File Offset: 0x002405E8
	public bool ᜉ()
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
		return double.IsNaN(this.ᜎ());
	}

	// Token: 0x06004048 RID: 16456 RVA: 0x00241630 File Offset: 0x00240630
	public void ᜆ(bool A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0048;
			case 1:
				this.ᜃ((double)((this.ᜇ() == TrendLineType.Exponential) ? 1 : 0));
				num = 2;
				continue;
			case 2:
				return;
			case 3:
				goto IL_0083;
			case 5:
				if (!A_0)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			}
			if (this.ᜉ() != A_0)
			{
				num = 0;
				continue;
			}
			return;
			IL_0048:
			this.ᜂ();
			this.ᜁ();
			num = 5;
		}
		IL_0083:
		this.ᜃ(spr\u17F4.ᜂ);
	}

	// Token: 0x06004049 RID: 16457 RVA: 0x00241708 File Offset: 0x00240708
	public TrendLineType ᜇ()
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
		return this.ᜆ;
	}

	// Token: 0x0600404A RID: 16458 RVA: 0x0024174C File Offset: 0x0024074C
	public void ᜁ(TrendLineType A_0)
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
		this.ᜆ = A_0;
		this.ᜀ(A_0);
	}

	// Token: 0x0600404B RID: 16459 RVA: 0x00241798 File Offset: 0x00240798
	public int \u1714()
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
		return (int)this.ᜂ.ᜁ();
	}

	// Token: 0x0600404C RID: 16460 RVA: 0x002417E0 File Offset: 0x002407E0
	public void ᜂ(int A_0)
	{
		int num = 19;
		while (A_0 <= 0)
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
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("و㥊⥌⩎⍐", num));
			}
		}
		if (true)
		{
		}
		this.ᜂ.ᜀ((byte)A_0);
	}

	// Token: 0x0600404D RID: 16461 RVA: 0x0024184C File Offset: 0x0024084C
	public bool ᜈ()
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
		return this.ᜇ;
	}

	// Token: 0x0600404E RID: 16462 RVA: 0x00241890 File Offset: 0x00240890
	public void ᜃ(bool A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0)
				{
					num = 2;
					continue;
				}
				goto IL_004D;
			case 1:
				goto IL_004D;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004D;
				default:
					if (false)
					{
					}
					this.ᜈ = string.Empty;
					num = 1;
					continue;
				}
				break;
			case 3:
				return;
			case 5:
				num = 0;
				continue;
			}
			if (this.ᜈ() != A_0)
			{
				if (true)
				{
				}
				num = 5;
				continue;
			}
			break;
			IL_004D:
			this.ᜇ = A_0;
			num = 3;
		}
	}

	// Token: 0x0600404F RID: 16463 RVA: 0x0024194C File Offset: 0x0024094C
	public string ᜏ()
	{
		int num = 19;
		int num2 = 1;
		string text;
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
				TrendLineType trendLineType;
				switch (num2)
				{
				case 0:
					goto IL_0063;
				case 2:
					text = this.\u1714().ToString() + text;
					goto IL_007A;
				case 3:
					goto IL_0082;
				case 4:
					if (trendLineType == TrendLineType.Moving_Average)
					{
						num2 = 2;
						continue;
					}
					goto IL_00C2;
				}
				if (!this.ᜈ())
				{
					num2 = 0;
					continue;
				}
				trendLineType = this.ᜇ();
				text = sprᴌ.ᜁ[trendLineType];
				if (true)
				{
				}
				num2 = 4;
				continue;
			}
			}
			IL_007A:
			num2 = 3;
		}
		IL_0063:
		return this.ᜈ;
		IL_0082:
		IL_00C2:
		text = text + RecordTableEnumerator.b("慈", num) + this.ᜅ.Name + RecordTableEnumerator.b("恈", num);
		return text;
	}

	// Token: 0x06004050 RID: 16464 RVA: 0x00241A4C File Offset: 0x00240A4C
	public void ᜀ(string A_0)
	{
		int num = 8;
		while (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("瀽ℿ⽁⅃", num));
			}
		}
		this.ᜈ = A_0;
		this.ᜃ(false);
	}

	// Token: 0x06004051 RID: 16465 RVA: 0x00241AB8 File Offset: 0x00240AB8
	public IChartTextArea ᜅ()
	{
		int num = 8;
		while (this.ᜉ == null)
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
				throw new NotSupportedException(RecordTableEnumerator.b("紽ℿⱁ⩃⥅㱇橉㹋⭍\u244f❑♓㡕硗㹙㵛⩝ş䉡ࡣݥ੧ཀྵk䁭", num));
			}
		}
		return this.ᜉ;
	}

	// Token: 0x06004052 RID: 16466 RVA: 0x00241B20 File Offset: 0x00240B20
	public void ᜑ()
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
		this.ᜄ.UseDefaultFormat = true;
		this.ᜆ = TrendLineType.Linear;
		this.ᜇ = true;
		this.ᜈ = "";
		this.ᜂ.ᜀ(1);
		this.ᜂ.ᜁ(false);
		this.ᜂ.ᜀ(false);
		this.ᜉ = null;
		this.ᜂ.ᜁ(0.0);
		this.ᜂ.ᜂ(0.0);
		this.ᜂ.ᜀ(spr\u17F4.ᜂ);
	}

	// Token: 0x06004053 RID: 16467 RVA: 0x00241BE4 File Offset: 0x00240BE4
	public void ᜀ(bool[] A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_0048;
			}
			if (this.ᜉ == null)
			{
				break;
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
				num = 1;
				continue;
			}
			IL_0048:
			if (true)
			{
			}
			this.ᜉ.ᜀ(A_0);
			num = 0;
		}
	}

	// Token: 0x06004054 RID: 16468 RVA: 0x00241C64 File Offset: 0x00240C64
	public void ᜀ(int[] A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_005A;
			case 2:
				return;
			}
			if (true)
			{
			}
			if (this.ᜉ == null)
			{
				break;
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
				num = 1;
				continue;
			}
			IL_005A:
			this.ᜉ.ᜀ(A_0);
			num = 2;
		}
	}

	// Token: 0x06004055 RID: 16469 RVA: 0x00241CE4 File Offset: 0x00240CE4
	private void ᜀ(IList<BiffRecordRaw> A_0, ref int A_1, ref XlsChartLegendEntry A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 30;
			for (;;)
			{
				BiffRecordRaw biffRecordRaw;
				switch (num2)
				{
				case 0:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.ChartSeriesText)
					{
						num2 = 2;
						continue;
					}
					spr\u1D35 spr_u1D = (spr\u1D35)biffRecordRaw;
					this.ᜀ(spr_u1D.ᜁ());
					num2 = 32;
					continue;
				}
				case 1:
				{
					bool hasLegend;
					if (hasLegend)
					{
						num2 = 11;
						continue;
					}
					goto IL_0226;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_042D;
					default:
						if (false)
						{
						}
						num2 = 31;
						continue;
					}
					break;
				case 3:
					goto IL_03FF;
				case 4:
					goto IL_0245;
				case 5:
					goto IL_0226;
				case 6:
				{
					TBIFFRecord typeCode;
					if (typeCode <= TBIFFRecord.ChartSeriesText)
					{
						num2 = 21;
						continue;
					}
					num2 = 19;
					continue;
				}
				case 7:
					goto IL_0189;
				case 8:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.ChartSerAuxTrend)
					{
						num2 = 20;
						continue;
					}
					this.ᜂ = (spr\u17F4)biffRecordRaw;
					num2 = 13;
					continue;
				}
				case 9:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.ChartDataFormat:
						this.ᜊ = (int)((sprᲡ)biffRecordRaw).ᜀ();
						num2 = 17;
						continue;
					case TBIFFRecord.ChartLineFormat:
						this.ᜄ = new ChartBorder((spr\u2158)base.ReservedHandle, this, (spr\u22F3)biffRecordRaw);
						num2 = 27;
						continue;
					default:
						num2 = 12;
						continue;
					}
					break;
				}
				case 10:
					goto IL_0189;
				case 11:
				{
					XlsChart parentChart;
					ChartLegendEntriesColl chartLegendEntriesColl = (ChartLegendEntriesColl)parentChart.Legend.LegendEntries;
					num2 = 14;
					continue;
				}
				case 12:
					num2 = 0;
					continue;
				case 13:
					goto IL_0189;
				case 14:
					goto IL_0226;
				case 15:
				{
					if (biffRecordRaw.TypeCode != TBIFFRecord.ChartSeries)
					{
						num2 = 3;
						continue;
					}
					A_1 += 2;
					int num3 = 1;
					XlsChart parentChart = this.ᜅ.ParentChart;
					bool hasLegend = parentChart.HasLegend;
					ChartLegendEntriesColl chartLegendEntriesColl = null;
					num2 = 1;
					continue;
				}
				case 16:
				{
					bool hasLegend;
					if (hasLegend)
					{
						num2 = 23;
						continue;
					}
					goto IL_0189;
				}
				case 17:
					goto IL_0189;
				case 18:
					num2 = 22;
					continue;
				case 19:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.Begin:
					{
						int num3;
						num3++;
						num2 = 24;
						continue;
					}
					case TBIFFRecord.End:
					{
						int num3;
						num3--;
						num2 = 28;
						continue;
					}
					default:
						num2 = 18;
						continue;
					}
					break;
				}
				case 20:
					num2 = 7;
					continue;
				case 21:
					num2 = 9;
					continue;
				case 22:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.ChartLegendxn)
					{
						num2 = 25;
						continue;
					}
					num2 = 16;
					continue;
				}
				case 23:
				{
					int num4 = this.ᜅ.ParentSeries.TrendIndex;
					ChartLegendEntriesColl chartLegendEntriesColl;
					A_2 = new ChartLegendEntry((spr\u2158)base.ReservedHandle, chartLegendEntriesColl, num4, A_0, ref A_1);
					A_1--;
					num2 = 10;
					continue;
				}
				case 24:
					goto IL_0189;
				case 25:
					num2 = 8;
					continue;
				case 26:
					goto IL_00C2;
				case 27:
					goto IL_042D;
				case 28:
					goto IL_0189;
				case 29:
				{
					int num3;
					if (num3 <= 0)
					{
						num2 = 4;
						continue;
					}
					biffRecordRaw = A_0[A_1];
					TBIFFRecord typeCode = biffRecordRaw.TypeCode;
					num2 = 6;
					continue;
				}
				case 31:
					goto IL_0189;
				case 32:
					goto IL_0189;
				}
				if (A_0 == null)
				{
					num2 = 26;
					continue;
				}
				biffRecordRaw = A_0[A_1];
				num2 = 15;
				continue;
				IL_0189:
				A_1++;
				num2 = 5;
				continue;
				IL_0226:
				num2 = 29;
				continue;
				IL_042D:
				goto IL_0189;
			}
			IL_00C2:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("\u243f⍁ぃ❅", num));
			IL_0245:
			A_1--;
			this.ᜀ();
			return;
			IL_03FF:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⤿ቁ⭃㕅", num));
		}
		}
	}

	// Token: 0x06004056 RID: 16470 RVA: 0x0024213C File Offset: 0x0024113C
	[CLSCompliant(false)]
	public void ᜃ(IList<IRecordStorage> A_0)
	{
		int num = 6;
		if (A_0 != null)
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
			{
				if (false)
				{
				}
				int index = this.ᜅ.Index;
				XlsChartSeries parentSeries = this.ᜅ.ParentSeries;
				spr\u237B.ᜀ(A_0, 0);
				BiffRecordRaw biffRecordRaw = spr\u175E.ᜀ(TBIFFRecord.Begin);
				A_0.Add(biffRecordRaw);
				this.ᜂ(A_0);
				spr\u237B.ᜀ(A_0, this.ᜄ, index, parentSeries.TrendErrorBarIndex, null);
				sprᴀ sprᴀ = (sprᴀ)spr\u175E.ᜀ(TBIFFRecord.ChartSerParent);
				this.ᜀ(parentSeries.TrendLabels);
				sprᴀ.ᜀ((ushort)(index + 1));
				A_0.Add(sprᴀ);
				this.ᜂ.ᜀ(this.ᜆ);
				A_0.Add(this.ᜂ);
				this.ᜁ(A_0);
				parentSeries.TrendIndex++;
				parentSeries.TrendErrorBarIndex++;
				biffRecordRaw = spr\u175E.ᜀ(TBIFFRecord.End);
				A_0.Add(biffRecordRaw);
				return;
			}
			}
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽⌿ⵁ㙃≅㭇", num));
	}

	// Token: 0x06004057 RID: 16471 RVA: 0x00242264 File Offset: 0x00241264
	private void ᜂ(IList<IRecordStorage> A_0)
	{
		int num = 18;
		int num2 = 4;
		sprᢀ sprᢀ;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!this.ᜈ())
				{
					num2 = 3;
					continue;
				}
				goto IL_00F7;
			case 1:
				goto IL_0040;
			case 2:
				goto IL_0099;
			case 3:
				for (;;)
				{
					spr\u1D35 spr_u1D = (spr\u1D35)spr\u175E.ᜀ(TBIFFRecord.ChartSeriesText);
					spr_u1D.ᜀ(this.ᜈ);
					A_0.Add(spr_u1D);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0088;
					}
				}
				IL_0088:
				if (false)
				{
				}
				num2 = 2;
				continue;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				sprᢀ = (sprᢀ)spr\u175E.ᜀ(TBIFFRecord.ChartAI);
				sprᢀ.ᜀ(sprᢀ.LinkIndex.LinkToTitleOrText);
				sprᢀ.ᜀ(sprᢀ.ReferenceType.EnteredDirectly);
				A_0.Add(sprᢀ);
				num2 = 0;
			}
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉⽋⅍≏㙑❓", num));
		IL_0099:
		IL_00F7:
		sprᢀ = (sprᢀ)sprᢀ.Clone();
		sprᢀ.ᜀ(sprᢀ.LinkIndex.LinkToValues);
		A_0.Add(sprᢀ);
		sprᢀ = (sprᢀ)sprᢀ.Clone();
		sprᢀ.ᜀ(sprᢀ.LinkIndex.LinkToCategories);
		A_0.Add(sprᢀ);
		sprᢀ = (sprᢀ)sprᢀ.Clone();
		sprᢀ.ᜀ(sprᢀ.LinkIndex.LinkToBubbles);
		A_0.Add(sprᢀ);
	}

	// Token: 0x06004058 RID: 16472 RVA: 0x002423B8 File Offset: 0x002413B8
	private void ᜁ(IList<IRecordStorage> A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			XlsChart parentChart;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
					if (!parentChart.HasLegend)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_00A2;
					}
					break;
				case 3:
					goto IL_0045;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					if (true)
					{
					}
					parentChart = this.ᜅ.ParentChart;
					num2 = 2;
				}
			}
			IL_0045:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏⅑", num));
			IL_00A2:
			if (false)
			{
			}
			int num3 = this.ᜅ.ParentSeries.TrendIndex;
			IChartLegendEntries legendEntries = parentChart.Legend.LegendEntries;
			XlsChartLegendEntry xlsChartLegendEntry = (XlsChartLegendEntry)legendEntries[num3];
			xlsChartLegendEntry.ᜀ(A_0);
			return;
		}
		}
	}

	// Token: 0x06004059 RID: 16473 RVA: 0x002424A8 File Offset: 0x002414A8
	private void ᜀ(IList<IRecordStorage> A_0)
	{
		if (true)
		{
		}
		if (this.ᜉ != null)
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
				this.ᜉ.ObjectLink.ᜁ((ushort)this.ᜅ.ParentSeries.TrendErrorBarIndex);
				this.ᜉ.SerializeDataToList(A_0);
				return;
			}
		}
	}

	// Token: 0x0600405A RID: 16474 RVA: 0x0024251C File Offset: 0x0024151C
	private void ᜂ()
	{
		int num = 17;
		if (this.ᜇ() != TrendLineType.Moving_Average)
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
				return;
			}
		}
		if (true)
		{
		}
		throw new NotSupportedException(RecordTableEnumerator.b("ፆⅈ≊㹌潎⅐⅒㩔❖㱘⥚⥜♞䅠ݢ\u0a64ɦ\u1a68ժɬ\u1b6e兰rtݶॸᑺ\u0f7c\u0b7eꆀ\uec82\ueb84Ꞇ\uea88ﺊﾌﶎ\uf490ﶒ\ue194랖\ued98\ue99a\uf89c\uf19e얠莢즤캦잨캪趬\udbae좰쎲킴馶", num));
	}

	// Token: 0x0600405B RID: 16475 RVA: 0x00242580 File Offset: 0x00241580
	private void ᜁ()
	{
		int num = 7;
		for (;;)
		{
			int num2;
			TrendLineType trendLineType;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0058:
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				trendLineType = this.ᜇ();
				num2 = 0;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (trendLineType != TrendLineType.Logarithmic)
					{
						num2 = 2;
						continue;
					}
					goto IL_0064;
				case 1:
					if (trendLineType == TrendLineType.Power)
					{
						num2 = 3;
						continue;
					}
					return;
				case 2:
					goto IL_0058;
				case 3:
					goto IL_008F;
				}
				break;
			}
		}
		IL_0064:
		throw new NotSupportedException(RecordTableEnumerator.b("椼圾⡀あ敄㝆㭈⑊㵌⩎⍐❒ⱔ睖㵘㑚㡜ⱞའ\u0c62ᅤ䝦\u1a68ṪᵬὮṰŲŴ坶ၸᕺ嵼᱾\uf480\uf182\uf784\ue286\ue788ﾊ권ﮎ\ue390\uf692ﮔ\uf396릘\uf79a\uf49c\uf19e쒠莢톤\udea6\ud9a8캪莬", num));
		IL_008F:
		if (true)
		{
		}
		goto IL_0064;
	}

	// Token: 0x0600405C RID: 16476 RVA: 0x00242628 File Offset: 0x00241628
	private void ᜀ(double A_0)
	{
		int num = 13;
		int num2 = 3;
		for (;;)
		{
			string text;
			bool flag;
			bool flag2;
			switch (num2)
			{
			case 0:
				if (!(text == RecordTableEnumerator.b("ł⑄㕆", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_0083;
			case 1:
				goto IL_0186;
			case 2:
				num2 = 10;
				continue;
			case 4:
				goto IL_0065;
			case 5:
				num2 = 8;
				continue;
			case 6:
				flag = true;
				goto IL_0118;
			case 7:
				num2 = 9;
				continue;
			case 8:
				if (!(text == RecordTableEnumerator.b("B⩄⭆㱈♊⍌", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_0083;
			case 9:
				IL_01AA:
				flag = text == RecordTableEnumerator.b("གⱄ⥆ⱈ", num);
				goto IL_0118;
			case 10:
				if (A_0 > 0.5)
				{
					num2 = 12;
					continue;
				}
				goto IL_015A;
			case 11:
				if (text == RecordTableEnumerator.b("ɂ㝄≆⡈", num))
				{
					num2 = 1;
					continue;
				}
				return;
			case 12:
				goto IL_01E5;
			case 13:
				if (flag2)
				{
					num2 = 2;
					continue;
				}
				goto IL_015A;
			}
			if (A_0 < 0.0)
			{
				num2 = 4;
				continue;
			}
			text = XlsChartFormat.ᜉ(this.ᜅ.SerieType);
			num2 = 0;
			continue;
			IL_0083:
			num2 = 6;
			continue;
			IL_0118:
			flag2 = flag;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_01AA;
			default:
				if (false)
				{
				}
				num2 = 13;
				continue;
			}
			IL_015A:
			num2 = 11;
		}
		IL_0065:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ł⑄⑆≈㱊ⱌ㵎㕐", num));
		IL_0186:
		throw new NotSupportedException(RecordTableEnumerator.b("ᝂⵄ⹆㩈歊㵌㵎㹐⍒ご╖ⵘ≚絜㭞\u0e60٢ᙤ०٨Ὢ䵬ᱮѰͲմᡶ\u0b78\u0f7a\u187c᭾ꆀ\uec82\ueb84Ꞇ\uea88ﺊﾌﶎ\uf490ﶒ\ue194랖\ued98\ue99a\uf89c\uf19e얠쾢첤즦첨讪슬춮\udbb0횲횴쎶鞸", num));
		IL_01E5:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ᝂⵄ≆楈㵊ⱌ⍎\u2450㙒畔㩖ⱘ⡚⥜罞\u0360٢䕤զ౨Ὢ\u1a6c੮ᑰᵲ啴൶ᱸॺቼ彾\ue080\ued82\ue184Ꞇ릈\ua78a뢌", num));
	}

	// Token: 0x0600405D RID: 16477 RVA: 0x0024281C File Offset: 0x0024181C
	private void ᜀ(TrendLineType A_0)
	{
		int num = 7;
		bool flag;
		for (;;)
		{
			flag = A_0 == TrendLineType.Moving_Average;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜅ.PointNumber < 3)
					{
						num2 = 3;
						continue;
					}
					goto IL_00D6;
				case 1:
					if (!this.ᜅ.ParentBook.Loading)
					{
						num2 = 4;
						continue;
					}
					goto IL_00D6;
				case 2:
					goto IL_00E1;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						break;
					}
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 4:
					goto IL_00C0;
				case 5:
					if (flag)
					{
						num2 = 6;
						continue;
					}
					goto IL_00D6;
				case 6:
					num2 = 0;
					continue;
				}
				break;
				IL_00D6:
				num2 = 2;
			}
		}
		IL_00C0:
		throw new NotSupportedException(RecordTableEnumerator.b("椼圾⡀あ敄㍆㭈⹊⍌⭎㵐㩒㭔㉖祘⽚\u245c⽞Ѡ䍢ᙤቦᥨ᭪ɬᵮհᙲᅴ坶ၸᵺ嵼᱾\uee80\uf682\ueb84\uf386ꦈ\ue48a\ueb8c꾎\uf590\uf292\ue194\uf696릘\ueb9a\uf29c\uf69e쾠힢횤螦삨讪쪬\uddae풰튲솴鞶춸펺\ud8bc톾\ue1c0\uf1c2", num));
		IL_00E1:
		this.ᜂ.ᜀ((flag || A_0 == TrendLineType.Polynomial) ? 2 : 1);
		this.ᜂ.ᜀ(spr\u17F4.ᜂ);
	}

	// Token: 0x0600405E RID: 16478 RVA: 0x00242938 File Offset: 0x00241938
	private void ᜀ(int A_0)
	{
		int num = 2;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 10;
				continue;
			case 1:
				if (this.ᜆ != TrendLineType.Moving_Average)
				{
					num2 = 5;
					continue;
				}
				goto IL_0080;
			case 2:
				IL_0102:
				if (this.ᜆ == TrendLineType.Moving_Average)
				{
					num2 = 3;
					continue;
				}
				goto IL_00E3;
			case 3:
				goto IL_009C;
			case 4:
				goto IL_007B;
			case 5:
			{
				int num3 = this.ᜅ.PointNumber - 1;
				num2 = 7;
				continue;
			}
			case 7:
				goto IL_0080;
			case 8:
				if (A_0 >= 2)
				{
					num2 = 0;
					continue;
				}
				goto IL_0118;
			case 9:
				num2 = 2;
				continue;
			case 10:
			{
				int num3;
				if (A_0 > num3)
				{
					num2 = 4;
					continue;
				}
				return;
			}
			}
			if (this.ᜆ != TrendLineType.Polynomial)
			{
				num2 = 9;
				continue;
			}
			goto IL_009C;
			IL_0080:
			num2 = 8;
			continue;
			IL_009C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0102;
			default:
			{
				if (false)
				{
				}
				int num3 = 6;
				if (true)
				{
				}
				num2 = 1;
				break;
			}
			}
		}
		IL_007B:
		goto IL_0118;
		IL_00E3:
		throw new NotSupportedException(RecordTableEnumerator.b("氷刹唻䴽怿㉁㙃⥅㡇⽉㹋㩍⥏牑こ㥕㵗⥙㉛ㅝᑟ䉡ᝣ፥ᡧ\u1a69\u036bᱭѯ剱ᵳᡵ塷\u1979ॻ౽\uf27f\ue781\uea83\uf285ꢇﺉﺋ\ueb8dﺏ\uf691\uf893ﾕ\uf697ﾙ벛\uea9d\ud99f튡솣袥", num));
		IL_0118:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("眷䠹堻嬽㈿", num));
	}

	// Token: 0x0600405F RID: 16479 RVA: 0x00242A90 File Offset: 0x00241A90
	private void ᜀ(bool A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (!this.\u1712())
				{
					num = 2;
					continue;
				}
				return;
			case 2:
				this.ᜉ = null;
				num = 8;
				continue;
			case 3:
				goto IL_00BD;
			case 4:
				num = 5;
				continue;
			case 5:
				if (this.ᜉ == null)
				{
					num = 3;
					continue;
				}
				goto IL_005E;
			case 6:
				IL_0082:
				if (!this.ᜐ())
				{
					if (true)
					{
					}
					num = 7;
					continue;
				}
				return;
			case 7:
				num = 0;
				continue;
			case 8:
				return;
			}
			if (A_0)
			{
				num = 4;
				continue;
			}
			IL_005E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0082;
			default:
				if (false)
				{
				}
				num = 6;
				break;
			}
		}
		IL_00BD:
		this.ᜉ = new ChartTextArea((spr\u2158)base.ReservedHandle, this);
		this.ᜉ.IsTrend = true;
	}

	// Token: 0x06004060 RID: 16480 RVA: 0x00242BA0 File Offset: 0x00241BA0
	private void ᜀ()
	{
		XlsChartSeries parentSeries;
		for (;;)
		{
			bool flag = this.ᜂ.ᜅ() == spr\u17F4.TRegression.Polynomial;
			parentSeries = this.ᜅ.ParentSeries;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto IL_0050;
				case 1:
					num = 4;
					continue;
				case 2:
					goto IL_00AB;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.ᜆ = TrendLineType.Linear;
						break;
					}
					num = 2;
					continue;
				case 4:
					if (this.ᜂ.ᜁ() < 2)
					{
						num = 3;
						continue;
					}
					goto IL_0050;
				case 5:
					goto IL_0069;
				}
				break;
				IL_0050:
				this.ᜆ = (TrendLineType)this.ᜂ.ᜅ();
				num = 5;
			}
		}
		IL_0069:
		if (true)
		{
		}
		IL_00AB:
		parentSeries.TrendIndex++;
	}

	// Token: 0x06004061 RID: 16481 RVA: 0x00242C90 File Offset: 0x00241C90
	public void ᜀ(XlsChartTextArea A_0)
	{
		int num = 3;
		if (A_0 != null)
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
				this.ᜉ = A_0;
				this.ᜉ.IsTrend = true;
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺堼帾", num));
	}

	// Token: 0x06004062 RID: 16482 RVA: 0x00242D00 File Offset: 0x00241D00
	public int ᜊ()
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
		return this.ᜊ;
	}

	// Token: 0x06004063 RID: 16483 RVA: 0x00242D44 File Offset: 0x00241D44
	public void ᜁ(int A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x06004064 RID: 16484 RVA: 0x00242D88 File Offset: 0x00241D88
	public sprᴌ ᜀ(object A_0, Dictionary<int, int> A_1, Dictionary<string, string> A_2)
	{
		int num = 13;
		int num2 = 6;
		for (;;)
		{
			sprᴌ sprᴌ;
			switch (num2)
			{
			case 0:
				return sprᴌ;
			case 1:
				goto IL_0049;
			case 2:
				goto IL_0047;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					sprᴌ.ᜂ = (spr\u17F4)spr\u1CD3.ᜀ(this.ᜂ);
					break;
				}
				num2 = 1;
				continue;
			case 4:
				if (this.ᜂ != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0049;
			case 5:
				if (this.ᜉ != null)
				{
					num2 = 7;
					continue;
				}
				return sprᴌ;
			case 7:
				if (true)
				{
				}
				sprᴌ.ᜉ = (XlsChartTextArea)this.ᜉ.Clone(sprᴌ, A_1, A_2);
				num2 = 0;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			sprᴌ = (sprᴌ)base.MemberwiseClone();
			sprᴌ.SetParent(A_0);
			sprᴌ.ᜃ();
			sprᴌ.ᜄ = this.ᜄ.Clone(sprᴌ);
			num2 = 4;
			continue;
			IL_0049:
			num2 = 5;
		}
		IL_0047:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍂⑄㕆ⱈ╊㥌", num));
	}

	// Token: 0x04001CC8 RID: 7368
	private const int ᜀ = 6;

	// Token: 0x04001CC9 RID: 7369
	private static Dictionary<TrendLineType, string> ᜁ;

	// Token: 0x04001CCA RID: 7370
	private spr\u17F4 ᜂ;

	// Token: 0x04001CCB RID: 7371
	private ChartShadow ᜃ;

	// Token: 0x04001CCC RID: 7372
	private XlsChartBorder ᜄ;

	// Token: 0x04001CCD RID: 7373
	private XlsChartSerie ᜅ;

	// Token: 0x04001CCE RID: 7374
	private TrendLineType ᜆ;

	// Token: 0x04001CCF RID: 7375
	private bool ᜇ;

	// Token: 0x04001CD0 RID: 7376
	private string ᜈ;

	// Token: 0x04001CD1 RID: 7377
	private XlsChartTextArea ᜉ;

	// Token: 0x04001CD2 RID: 7378
	private int ᜊ;

	// Token: 0x04001CD3 RID: 7379
	private Format3D ᜋ;
}
