using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;

// Token: 0x020002F4 RID: 756
[CLSCompliant(false)]
internal abstract class spr\u2453 : spr\u251F
{
	// Token: 0x06002EC2 RID: 11970 RVA: 0x001A21F8 File Offset: 0x001A11F8
	protected spr\u1A58 ᜎ()
	{
		int num = 17;
		if (this.ᜁ == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("Ն㱈≊⅌⭎㑐⅒", num), RecordTableEnumerator.b("ц╈⩊㹌㱎煐㝒㩔㉖⩘筚㍜ぞᕠ䍢٤٦ըݪ䵬ὮၰŲ\u1074\u1976൸孺ၼ\u1a7e\uf580\ueb82\uea84\ue386ꦈ슊\ue38c\ue98e\uf890ﾒ璉\ude96\uf798\uef9a\uf89c\ued9e쾠슢즤\ue3a6좨\udfaa첬膮", num));
			}
		}
		return this.ᜁ;
	}

	// Token: 0x06002EC3 RID: 11971 RVA: 0x001A2270 File Offset: 0x001A1270
	protected spr\u2453()
	{
	}

	// Token: 0x06002EC4 RID: 11972 RVA: 0x001A2298 File Offset: 0x001A1298
	protected spr\u2453(Stream A_0, out int A_1)
		: base(A_0, out A_1)
	{
	}

	// Token: 0x06002EC5 RID: 11973 RVA: 0x001A22C0 File Offset: 0x001A12C0
	protected spr\u2453(int A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002EC6 RID: 11974 RVA: 0x001A22E8 File Offset: 0x001A12E8
	public override void ᜂ()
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
		this.ᜏ();
	}

	// Token: 0x06002EC7 RID: 11975 RVA: 0x001A232C File Offset: 0x001A132C
	public override void ᜀ(ExcelVersion A_0)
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
		this.AutoGrowData = true;
		this.ᜁ = this.ᜆ();
	}

	// Token: 0x06002EC8 RID: 11976 RVA: 0x001A237C File Offset: 0x001A137C
	protected virtual spr\u1A58 ᜆ()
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
		spr\u1A58 spr_u1A = new spr\u1A58(this);
		spr_u1A.ᜁ(new EventHandler(this.ᜀ));
		return spr_u1A;
	}

	// Token: 0x06002EC9 RID: 11977 RVA: 0x001A23D4 File Offset: 0x001A13D4
	public override int ᜀ(BinaryReader A_0, DataProvider A_1, IDecryptor A_2, byte[] A_3)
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
		this.ᜂ = new List<int>();
		this.ᜀ = new sprᡑ(A_0, A_2, A_1);
		return base.FillRecord(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002ECA RID: 11978 RVA: 0x001A2434 File Offset: 0x001A1434
	public override int ᜀ(BinaryWriter A_0, IEncryptor A_1, int A_2)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01D3;
				case 1:
				{
					this.ᜂ.Add(this.m_iLength);
					int num3;
					num3++;
					int num4 = this.StartDecodingOffset;
					int num5 = 0;
					num2 = 7;
					continue;
				}
				case 2:
					goto IL_0146;
				case 3:
					if (this.ᜀ.Length < this.m_iLength)
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				case 4:
					goto IL_0203;
				case 5:
					if (A_1 != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0305;
				case 6:
					if (this.m_iLength < 0)
					{
						num2 = 2;
						continue;
					}
					A_0.Write((ushort)this.m_iCode);
					num2 = 9;
					continue;
				case 7:
					goto IL_00EE;
				case 8:
					goto IL_01CE;
				case 9:
					if (this.ᜃ < 0)
					{
						num2 = 15;
						continue;
					}
					A_0.Write((ushort)this.ᜃ);
					num2 = 10;
					continue;
				case 10:
					goto IL_01D3;
				case 11:
					goto IL_0247;
				case 12:
				{
					int num3;
					int num5;
					if (num5 >= num3)
					{
						num2 = 17;
						continue;
					}
					int num6 = this.ᜂ[num5];
					int num4;
					int num7 = num6 - num4;
					spr\u24E5 spr_u24E;
					A_1.Encrypt(spr_u24E, num4, num7, (long)A_2);
					A_2 += num7 + 4;
					num4 = num6 + 4;
					num5++;
					num2 = 13;
					continue;
				}
				case 13:
					goto IL_00EE;
				case 14:
					goto IL_0088;
				case 15:
					A_0.Write((ushort)this.m_iLength);
					num2 = 0;
					continue;
				case 17:
					if (true)
					{
					}
					num2 = 11;
					continue;
				case 18:
				{
					int num3;
					if (num3 > 0)
					{
						num2 = 1;
						continue;
					}
					spr\u24E5 spr_u24E;
					int startDecodingOffset;
					A_1.Encrypt(spr_u24E, startDecodingOffset, this.m_iLength - startDecodingOffset, (long)(A_2 + startDecodingOffset));
					num2 = 8;
					continue;
				}
				case 19:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011B;
					default:
					{
						if (false)
						{
						}
						int startDecodingOffset = this.StartDecodingOffset;
						int num3 = this.ᜂ.Count;
						spr\u24E5 spr_u24E = new spr\u24E5(this.ᜀ);
						num2 = 18;
						continue;
					}
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				goto IL_011B;
				IL_00EE:
				num2 = 12;
				continue;
				IL_011B:
				this.ᜀ(ExcelVersion.Version97to2003);
				num2 = 6;
				continue;
				IL_01D3:
				A_2 += 4;
				num2 = 3;
			}
			IL_0088:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
			IL_0146:
			throw new ApplicationException(RecordTableEnumerator.b("ቄ㕆♈╊⩌潎\u0350㙒㙔㡖⭘㽚絜㭞`ᝢѤ䝦hժ୬ٮᵰὲ孴", num));
			IL_01CE:
			goto IL_0305;
			IL_0203:
			throw new ApplicationException(RecordTableEnumerator.b("\u0944≆❈ⱊ㥌❎煐㱒㍔睖㵘㩚⥜㹞䅠\u0a62ᙤ䝦\u0e68ᥪ\u086c\u0e6eհᙲݴ坶൸፺ᱼᅾꆀ\uea82\ueb84\uf386\uec88力\ue38c\uee8e\ufd90뎒\ue694\ue396\uf698\ue99aﲜ\uf89e쒠莢즤슦잨첪\ud9ac잮龰ﲲힴ\uddb6\udcb8\ud8ba즼龾闀뫂뗄ꋆ\ue9c8ꋊ뻌\uefce", num) + base.GetType().Name);
			IL_0247:
			IL_0305:
			A_0.Write(this.ᜀ, 0, this.m_iLength);
			return this.m_iLength + 4;
		}
		}
	}

	// Token: 0x06002ECB RID: 11979 RVA: 0x001A2764 File Offset: 0x001A1764
	protected virtual bool ᜏ()
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			int count;
			for (;;)
			{
				List<byte[]> list;
				int num6;
				switch (num2)
				{
				case 0:
					goto IL_00F4;
				case 1:
					goto IL_0063;
				case 2:
				{
					if (true)
					{
					}
					int num3;
					if (num3 >= count)
					{
						num2 = 3;
						continue;
					}
					byte[] array = list[num3];
					int num4 = array.Length;
					byte[] array2;
					int num5;
					Buffer.BlockCopy(array, 0, array2, num5, num4);
					num5 += num4;
					num3++;
					num2 = 5;
					continue;
				}
				case 3:
				{
					byte[] array2;
					this.ᜀ = array2;
					num2 = 0;
					continue;
				}
				case 4:
					if (count > 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_01BC;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BF;
					default:
						if (false)
						{
						}
						goto IL_0063;
					}
					break;
				case 6:
					goto IL_0061;
				case 7:
				{
					byte[] array2 = new byte[num6 + this.m_iLength];
					Buffer.BlockCopy(this.ᜀ, 0, array2, 0, this.m_iLength);
					int num5 = this.m_iLength;
					int num3 = 0;
					goto IL_00BF;
				}
				}
				if (this.ᜀ == null)
				{
					num2 = 6;
					continue;
				}
				this.ᜀ.ᜂ();
				int num7 = this.ᜀ.Length;
				this.ᜂ.Clear();
				this.ᜂ.Add(num7);
				((IEnumerator)this.ᜀ).Reset();
				list = this.ᜀ(out num6, ref num7);
				count = list.Count;
				num2 = 4;
				continue;
				IL_0063:
				num2 = 2;
				continue;
				IL_00BF:
				num2 = 1;
			}
			IL_0061:
			throw new ArgumentNullException(RecordTableEnumerator.b("⥃᥅ⵇ㉉㡋㱍ㅏㅑ⁓㥕⩗", num));
			IL_00F4:
			IL_01BC:
			return count > 0;
		}
		}
	}

	// Token: 0x06002ECC RID: 11980 RVA: 0x001A2934 File Offset: 0x001A1934
	protected new List<byte[]> ᜀ(out int A_0, ref int A_1)
	{
		List<byte[]> list;
		for (;;)
		{
			((IEnumerator)this.ᜀ).Reset();
			list = new List<byte[]>();
			A_0 = 0;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0040;
				case 1:
					goto IL_0040;
				case 2:
					return list;
				case 3:
				{
					if (!((IEnumerator)this.ᜀ).MoveNext())
					{
						num = 2;
						continue;
					}
					if (true)
					{
					}
					int num2 = this.ᜀ(list, this.ᜀ.ᜀ());
					A_1 += num2;
					A_0 += num2;
					this.ᜂ.Add(A_1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return list;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				}
				break;
				IL_0040:
				num = 3;
			}
		}
		return list;
	}

	// Token: 0x06002ECD RID: 11981 RVA: 0x001A2A00 File Offset: 0x001A1A00
	protected new virtual int ᜀ(List<byte[]> A_0, BiffRecordRaw A_1)
	{
		int num = 4;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0046;
			case 1:
				goto IL_006F;
			case 3:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽ሿ❁❃⥅㩇⹉㽋", num));
		IL_006F:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_00A1:
			byte[] data = A_1.Data;
			A_0.Add(data);
			return data.Length;
		}
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻崽⼿ぁ⁃", num));
		}
	}

	// Token: 0x06002ECE RID: 11982 RVA: 0x001A2AC0 File Offset: 0x001A1AC0
	protected new virtual void ᜀ(object A_0, EventArgs A_1)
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
		spr\u1A58 spr_u1A = (spr\u1A58)A_0;
		spr_u1A.ᜀ(new EventHandler(this.ᜀ));
		this.ᜃ = spr_u1A.ᜃ();
	}

	// Token: 0x06002ECF RID: 11983 RVA: 0x001A2B24 File Offset: 0x001A1B24
	protected new void ᜀ(TBIFFRecord A_0)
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
		this.ᜀ.ᜀ(A_0);
	}

	// Token: 0x06002ED0 RID: 11984 RVA: 0x001A2B6C File Offset: 0x001A1B6C
	public virtual object ᜇ()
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
		spr\u2453 spr_u = (spr\u2453)base.Clone();
		spr_u.ᜂ = spr\u1CD3.ᜀ<int>(this.ᜂ);
		return spr_u;
	}

	// Token: 0x04001502 RID: 5378
	protected new sprᡑ ᜀ;

	// Token: 0x04001503 RID: 5379
	private new spr\u1A58 ᜁ;

	// Token: 0x04001504 RID: 5380
	protected internal new List<int> ᜂ = new List<int>();

	// Token: 0x04001505 RID: 5381
	private new int ᜃ = -1;
}
