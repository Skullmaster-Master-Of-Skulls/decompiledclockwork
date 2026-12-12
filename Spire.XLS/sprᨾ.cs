using System;
using System.Collections.Generic;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003FC RID: 1020
[spr\u2593(TBIFFRecord.MulRK)]
[CLSCompliant(false)]
internal class sprᨾ : spr\u22C6, sprᤞ
{
	// Token: 0x06003D5D RID: 15709 RVA: 0x00222E24 File Offset: 0x00221E24
	public int ᜅ()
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

	// Token: 0x06003D5E RID: 15710 RVA: 0x00222E68 File Offset: 0x00221E68
	public new void ᜂ(int A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06003D5F RID: 15711 RVA: 0x00222EAC File Offset: 0x00221EAC
	public new int ᜁ()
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

	// Token: 0x06003D60 RID: 15712 RVA: 0x00222EF0 File Offset: 0x00221EF0
	public new void ᜁ(int A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06003D61 RID: 15713 RVA: 0x00222F34 File Offset: 0x00221F34
	public new List<sprᨾ.ᜀ> ᜀ()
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

	// Token: 0x06003D62 RID: 15714 RVA: 0x00222F78 File Offset: 0x00221F78
	public new void ᜀ(List<sprᨾ.ᜀ> A_0)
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

	// Token: 0x06003D63 RID: 15715 RVA: 0x00222FBC File Offset: 0x00221FBC
	public virtual int ᜂ()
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
		return 6;
	}

	// Token: 0x06003D65 RID: 15717 RVA: 0x0022300C File Offset: 0x0022200C
	protected override void ᜀ(DataProvider A_0, int A_1, ExcelVersion A_2)
	{
		switch (0)
		{
		default:
		{
			int num3;
			for (;;)
			{
				A_1 -= 2;
				int num = base.Length - 6;
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0075;
					case 1:
						goto IL_00C8;
					case 2:
						goto IL_00FA;
					case 3:
						if (A_2 == ExcelVersion.Version97to2003)
						{
							num2 = 7;
							continue;
						}
						goto IL_0178;
					case 4:
					{
						if (base.Length % 6 != 0)
						{
							num2 = 2;
							continue;
						}
						num3 = A_1;
						int num4 = 0;
						num2 = 6;
						continue;
					}
					case 5:
						if (true)
						{
						}
						num -= 6;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 6:
						goto IL_0075;
					case 7:
						goto IL_015B;
					case 8:
						num2 = 3;
						continue;
					case 9:
					{
						int num4;
						if (num4 >= num)
						{
							num2 = 8;
							continue;
						}
						sprᨾ.ᜀ ᜀ = new sprᨾ.ᜀ(A_0.ReadUInt16(num3), A_0.ReadInt32(num3 + 2));
						this.ᜂ.Add(ᜀ);
						num4++;
						num3 += 6;
						num2 = 0;
						continue;
					}
					case 10:
						if (A_2 != ExcelVersion.Version97to2003)
						{
							num2 = 5;
							continue;
						}
						goto IL_00C8;
					}
					break;
					IL_0075:
					num2 = 9;
					continue;
					IL_00C8:
					num /= 6;
					this.ᜂ = new List<sprᨾ.ᜀ>(num);
					num2 = 4;
				}
			}
			IL_00FA:
			throw new sprῩ();
			IL_015B:
			this.ᜃ = (int)A_0.ReadUInt16(num3);
			return;
			IL_0178:
			this.ᜃ = A_0.ReadInt32(num3);
			return;
		}
		}
	}

	// Token: 0x06003D66 RID: 15718 RVA: 0x002231A0 File Offset: 0x002221A0
	protected override void ᜁ(DataProvider A_0, int A_1, ExcelVersion A_2)
	{
		for (;;)
		{
			this.m_iLength = this.GetStoreSize(A_2);
			A_1 -= 2;
			int num = 0;
			int count = this.ᜂ.Count;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0072;
				case 1:
					if (true)
					{
					}
					goto IL_0074;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008B;
					default:
						if (false)
						{
						}
						goto IL_0074;
					}
					break;
				case 3:
				{
					if (num >= count)
					{
						num2 = 4;
						continue;
					}
					sprᨾ.ᜀ ᜀ = this.ᜂ[num];
					A_0.WriteUInt16(A_1, ᜀ.ᜀ());
					A_0.WriteInt32(A_1 + 2, ᜀ.ᜁ());
					num++;
					A_1 += 6;
					num2 = 2;
					continue;
				}
				case 4:
					goto IL_008B;
				case 5:
					if (A_2 == ExcelVersion.Version97to2003)
					{
						num2 = 0;
						continue;
					}
					goto IL_00F7;
				}
				break;
				IL_0074:
				num2 = 3;
				continue;
				IL_008B:
				num2 = 5;
			}
		}
		IL_0072:
		A_0.WriteUInt16(A_1, (ushort)this.ᜃ);
		return;
		IL_00F7:
		A_0.WriteInt32(A_1, this.ᜃ);
	}

	// Token: 0x06003D67 RID: 15719 RVA: 0x002232B4 File Offset: 0x002222B4
	public override int ᜀ(ExcelVersion A_0)
	{
		int num;
		for (;;)
		{
			IL_0014:
			num = this.ᜂ.Count * 6 + 6;
			for (;;)
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num += 6;
						num2 = 2;
						continue;
					case 1:
						if (A_0 != ExcelVersion.Version97to2003)
						{
							num2 = 0;
							continue;
						}
						goto IL_0051;
					case 2:
						goto IL_0045;
					}
					goto IL_0014;
				}
				IL_0051:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0067;
				}
				IL_0045:
				goto IL_0051;
			}
		}
		IL_0067:
		if (true)
		{
		}
		if (false)
		{
		}
		return num;
	}

	// Token: 0x06003D68 RID: 15720 RVA: 0x00223338 File Offset: 0x00222338
	public new int ᜁ(ExcelVersion A_0)
	{
		int num;
		for (;;)
		{
			IL_001C:
			num = 14;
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
						if (A_0 != ExcelVersion.Version97to2003)
						{
							num2 = 2;
							continue;
						}
						goto IL_004C;
					case 1:
						goto IL_004A;
					case 2:
						num += 4;
						num2 = 1;
						continue;
					}
					goto IL_001C;
				}
				IL_004C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0062;
				}
				IL_004A:
				goto IL_004C;
			}
		}
		IL_0062:
		if (false)
		{
		}
		return num;
	}

	// Token: 0x06003D69 RID: 15721 RVA: 0x002233B0 File Offset: 0x002223B0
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
		return 6;
	}

	// Token: 0x06003D6A RID: 15722 RVA: 0x002233EC File Offset: 0x002223EC
	public new TBIFFRecord ᜃ()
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
		return TBIFFRecord.RK;
	}

	// Token: 0x06003D6B RID: 15723 RVA: 0x0022342C File Offset: 0x0022242C
	public new void ᜁ(spr\u23A5 A_0)
	{
		if (A_0.get_TypeCode() != base.TypeCode)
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
				this.ᜀ(A_0);
				return;
			}
		}
		if (true)
		{
		}
		this.ᜀ((sprᨾ)A_0);
	}

	// Token: 0x06003D6C RID: 15724 RVA: 0x0022348C File Offset: 0x0022248C
	private new void ᜀ(sprᨾ A_0)
	{
		int num = 18;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0121;
			case 1:
				goto IL_00E1;
			case 2:
				if (A_0.ᜅ() == this.ᜁ() + 1)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0121;
				default:
					goto IL_00A3;
				}
				break;
			case 5:
				goto IL_013C;
			case 6:
				goto IL_0047;
			case 7:
				if (A_0.\u1714() != this.ᜀ)
				{
					num2 = 1;
					continue;
				}
				num2 = 2;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 7;
			continue;
			IL_0121:
			if (A_0.ᜁ() + 1 != this.ᜅ())
			{
				goto IL_0160;
			}
			num2 = 5;
		}
		IL_0047:
		throw new ArgumentNullException(RecordTableEnumerator.b("╇㽉⁋ᱍ᭏", num));
		IL_00A3:
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜃ = A_0.ᜁ();
		this.ᜂ.AddRange(A_0.ᜂ);
		return;
		IL_00E1:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ᩇ╉㭋", num), RecordTableEnumerator.b("ᩇ╉㭋㵍灏⅑㱓㥕ⵗ㙙㡛繝ɟݡ䑣\u0365ᥧὩ൫ɭ偯ᑱ\u1b73ѵ塷\u1879፻\u0a7d\ue87fꊁ즃\uf385\ue487\ud889잋꺍\ue28f\uf791\uf793秊\uea97ﺙ\uef9b낝", num));
		IL_013C:
		this.ᜁ = A_0.ᜁ;
		this.ᜂ.InsertRange(0, A_0.ᜂ);
		return;
		IL_0160:
		throw new ArgumentException(RecordTableEnumerator.b("᱇㵉⍋湍ᵏ❑㡓ѕፗ穙⹛㭝\u035fൡᙣɥ᭧䩩\u086bŭᕯű\u1a73兵౷婹ύᅽ\uf27f\uf081\ue183\uf585\uf887\ue589\ue28b\uea8d낏\uf791\uf593\uf595\uf097몙\uf39b\uea9d좟잡횣袥", num));
	}

	// Token: 0x06003D6D RID: 15725 RVA: 0x0022360C File Offset: 0x0022260C
	public new void ᜀ(spr\u23A5 A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			int num3;
			ushort num5;
			for (;;)
			{
				if (true)
				{
				}
				bool flag;
				int num4;
				switch (num2)
				{
				case 0:
					if (num3 == this.ᜃ + 1)
					{
						num2 = 10;
						continue;
					}
					goto IL_032B;
				case 1:
					if (this.ᜃ >= num3)
					{
						num2 = 17;
						continue;
					}
					goto IL_0283;
				case 2:
					if (!flag)
					{
						num2 = 3;
						continue;
					}
					goto IL_0212;
				case 3:
					num2 = 16;
					continue;
				case 4:
					goto IL_0212;
				case 5:
					goto IL_020D;
				case 6:
					num2 = 1;
					continue;
				case 7:
					if (flag)
					{
						num2 = 13;
						continue;
					}
					goto IL_02D8;
				case 8:
					if (num3 == this.ᜁ - 1)
					{
						num2 = 14;
						continue;
					}
					num2 = 0;
					continue;
				case 10:
					goto IL_027E;
				case 11:
					if (base.\u1714() != num4)
					{
						num2 = 5;
						continue;
					}
					num2 = 15;
					continue;
				case 12:
					goto IL_02C2;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EB;
					default:
						if (false)
						{
						}
						this.ᜂ = new List<sprᨾ.ᜀ>();
						num2 = 12;
						continue;
					}
					break;
				case 14:
					goto IL_02A6;
				case 15:
					if (this.ᜁ <= num3)
					{
						goto IL_00EB;
					}
					goto IL_0283;
				case 16:
					if (this.ᜂ.Count == 0)
					{
						num2 = 4;
						continue;
					}
					num2 = 11;
					continue;
				case 17:
					goto IL_01BA;
				case 18:
					goto IL_0096;
				}
				if (A_0.get_TypeCode() != TBIFFRecord.RK)
				{
					num2 = 18;
					continue;
				}
				num3 = A_0.ᜅ();
				num4 = A_0.ᜄ();
				num5 = A_0.ᜆ();
				flag = this.ᜂ == null;
				num2 = 2;
				continue;
				IL_00EB:
				num2 = 6;
				continue;
				IL_0212:
				num2 = 7;
				continue;
				IL_0283:
				num2 = 8;
			}
			IL_0096:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("崽┿⹁⡃桅᱇㍉㱋⭍ፏ㵑こ㍕", num));
			IL_01BA:
			sprỔ sprỔ = (sprỔ)A_0;
			int num6 = num3 - this.ᜁ;
			sprᨾ.ᜀ ᜀ = this.ᜂ[num6];
			ᜀ.ᜀ(num5);
			ᜀ.ᜀ(sprỔ.ᜄ());
			return;
			IL_020D:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("氽⼿㕁", num));
			IL_027E:
			sprᨾ.ᜀ ᜀ2 = this.ᜀ((sprỔ)A_0);
			this.ᜂ.Add(ᜀ2);
			this.ᜃ++;
			return;
			IL_02A6:
			sprᨾ.ᜀ ᜀ3 = this.ᜀ((sprỔ)A_0);
			this.ᜂ.Insert(0, ᜀ3);
			this.ᜁ--;
			return;
			IL_02C2:
			IL_02D8:
			sprᨾ.ᜀ ᜀ4 = this.ᜀ((sprỔ)A_0);
			this.ᜂ.Add(ᜀ4);
			this.ᜀ = A_0.ᜄ();
			this.ᜁ = (this.ᜃ = A_0.ᜅ());
			return;
			IL_032B:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("崽┿⹁⡃桅\u0b47╉⁋㭍㵏㱑", num));
		}
		}
	}

	// Token: 0x06003D6E RID: 15726 RVA: 0x00223958 File Offset: 0x00222958
	private new sprᨾ.ᜀ ᜀ(sprỔ A_0)
	{
		int num = 4;
		if (A_0 != null)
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
				return new sprᨾ.ᜀ(A_0.\u1712(), A_0.ᜄ());
			}
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹圻", num));
	}

	// Token: 0x06003D6F RID: 15727 RVA: 0x002239C8 File Offset: 0x002229C8
	public new spr\u23A5[] ᜃ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (A_0 > this.ᜃ)
					{
						num = 1;
						continue;
					}
					goto IL_009C;
				case 1:
					goto IL_009A;
				case 2:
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
					break;
				case 3:
					num = 0;
					continue;
				}
				if (A_0 < this.ᜁ)
				{
					break;
				}
				num = 3;
			}
			IL_0072:
			return new spr\u23A5[] { this };
			IL_009A:
			goto IL_0072;
			IL_009C:
			int num2 = this.ᜁ;
			spr\u23A5 spr_u23A = this.ᜀ(this.ᜁ, A_0 - 1);
			spr\u23A5 spr_u23A2 = this.ᜀ(A_0 + 1, this.ᜃ);
			return new spr\u23A5[] { spr_u23A, spr_u23A2 };
		}
		}
	}

	// Token: 0x06003D70 RID: 15728 RVA: 0x00223AB4 File Offset: 0x00222AB4
	private new spr\u23A5 ᜀ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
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
				int num = 5;
				sprᨾ sprᨾ;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A8;
					case 1:
					{
						int num2;
						int num3;
						if (num2 >= num3)
						{
							num = 2;
							continue;
						}
						List<sprᨾ.ᜀ> list;
						int num4;
						list[num2] = this.ᜂ[num4];
						num2++;
						num4++;
						num = 6;
						continue;
					}
					case 2:
						goto IL_00BE;
					case 3:
						goto IL_0073;
					case 4:
					{
						if (A_0 == A_1)
						{
							num = 7;
							continue;
						}
						sprᨾ = (sprᨾ)spr\u175E.ᜀ(TBIFFRecord.MulRK);
						sprᨾ.ᜁ = A_0;
						sprᨾ.ᜃ = A_1;
						sprᨾ.ᜀ = this.ᜀ;
						int num3 = A_1 - A_0 + 1;
						List<sprᨾ.ᜀ> list = new List<sprᨾ.ᜀ>(num3);
						sprᨾ.ᜂ = list;
						int num2 = 0;
						int num4 = A_0 - this.ᜁ;
						num = 0;
						continue;
					}
					case 6:
						goto IL_00A8;
					case 7:
						goto IL_00DC;
					}
					if (A_0 > A_1)
					{
						num = 3;
						continue;
					}
					num = 4;
					continue;
					IL_00A8:
					num = 1;
				}
				IL_0073:
				break;
				IL_00BE:
				if (true)
				{
				}
				return sprᨾ;
				IL_00DC:
				return this.ᜀ(A_0);
			}
			}
			return null;
		}
	}

	// Token: 0x06003D71 RID: 15729 RVA: 0x00223C04 File Offset: 0x00222C04
	private new spr\u23A5 ᜀ(int A_0)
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
		sprỔ sprỔ = (sprỔ)spr\u175E.ᜀ(TBIFFRecord.RK);
		sprᨾ.ᜀ ᜀ = this.ᜂ[A_0 - this.ᜁ];
		sprỔ.ᜁ(ᜀ.ᜀ());
		sprỔ.ᜄ(ᜀ.ᜁ());
		sprỔ.ᜇ(base.\u1714());
		sprỔ.ᜆ(A_0);
		return sprỔ;
	}

	// Token: 0x06003D72 RID: 15730 RVA: 0x00223C90 File Offset: 0x00222C90
	public new BiffRecordRaw[] ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			BiffRecordRaw[] array;
			for (;;)
			{
				IL_0027:
				int num;
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006A:
					goto IL_006C;
				default:
					if (false)
					{
					}
					array = new BiffRecordRaw[this.ᜃ - this.ᜁ + 1];
					num = this.ᜁ;
					num2 = 0;
					num3 = 0;
					break;
				}
				for (;;)
				{
					IL_0010:
					switch (num3)
					{
					case 0:
						goto IL_006A;
					case 1:
						goto IL_00C0;
					case 2:
						return array;
					case 3:
					{
						if (true)
						{
						}
						if (num > this.ᜃ)
						{
							num3 = 2;
							continue;
						}
						spr\u23A5 spr_u23A = this.ᜀ(num);
						array[num2] = (BiffRecordRaw)spr_u23A;
						num++;
						num2++;
						num3 = 1;
						continue;
					}
					}
					goto IL_0027;
				}
				IL_00C0:
				IL_006C:
				num3 = 3;
				goto IL_0010;
			}
			return array;
		}
		}
	}

	// Token: 0x04001A79 RID: 6777
	public new const int ᜀ = 6;

	// Token: 0x04001A7A RID: 6778
	public new const int ᜁ = 6;

	// Token: 0x04001A7B RID: 6779
	private new List<sprᨾ.ᜀ> ᜂ;

	// Token: 0x04001A7C RID: 6780
	private new int ᜃ;

	// Token: 0x020003FD RID: 1021
	[CLSCompliant(false)]
	internal new class ᜀ
	{
		// Token: 0x06003D73 RID: 15731 RVA: 0x00223D60 File Offset: 0x00222D60
		private ᜀ()
		{
		}

		// Token: 0x06003D74 RID: 15732 RVA: 0x00223D74 File Offset: 0x00222D74
		public ᜀ(ushort A_0, int A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x06003D75 RID: 15733 RVA: 0x00223D98 File Offset: 0x00222D98
		public ushort ᜀ()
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

		// Token: 0x06003D76 RID: 15734 RVA: 0x00223DDC File Offset: 0x00222DDC
		public void ᜀ(ushort A_0)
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

		// Token: 0x06003D77 RID: 15735 RVA: 0x00223E20 File Offset: 0x00222E20
		public int ᜁ()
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
			return this.ᜁ;
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x00223E64 File Offset: 0x00222E64
		public void ᜀ(int A_0)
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

		// Token: 0x06003D79 RID: 15737 RVA: 0x00223EA8 File Offset: 0x00222EA8
		public double ᜂ()
		{
			switch (0)
			{
			default:
			{
				double num3;
				double num4;
				for (;;)
				{
					bool flag = (this.ᜁ & 2) == 2;
					bool flag2 = (this.ᜁ & 1) == 1;
					long num = (long)(this.ᜁ >> 2);
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num3 = (double)num;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 1:
							if (!flag2)
							{
								num2 = 5;
								continue;
							}
							goto IL_008B;
						case 2:
							if (!flag2)
							{
								num2 = 3;
								continue;
							}
							goto IL_00EA;
						case 3:
							return num4;
						case 4:
							if (flag)
							{
								num2 = 0;
								continue;
							}
							num4 = spr\u2620.ᜀ(num << 34);
							num2 = 2;
							continue;
						case 5:
							return num3;
						}
						break;
					}
				}
				return num4;
				IL_008B:
				return num3 / 100.0;
				IL_00EA:
				return num4 / 100.0;
			}
			}
		}

		// Token: 0x04001A7D RID: 6781
		private ushort ᜀ;

		// Token: 0x04001A7E RID: 6782
		private int ᜁ;
	}
}
