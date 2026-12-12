using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x020002BE RID: 702
[CLSCompliant(false)]
internal class spr\u2039 : spr\u23F8
{
	// Token: 0x0600263D RID: 9789 RVA: 0x0025E05C File Offset: 0x0025D05C
	internal spr\u2039()
	{
	}

	// Token: 0x0600263E RID: 9790 RVA: 0x0025E070 File Offset: 0x0025D070
	internal spr\u2039(byte[] A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600263F RID: 9791 RVA: 0x0025E084 File Offset: 0x0025D084
	internal spr\u2039(Stream A_0, int A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06002640 RID: 9792 RVA: 0x0025E09C File Offset: 0x0025D09C
	internal override void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 5;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				goto IL_00F0;
			case 2:
				goto IL_018D;
			case 3:
			{
				if (A_2 != A_0.Length)
				{
					num2 = 2;
					continue;
				}
				int num3 = (A_2 - 4) / 8;
				this.ᜀ = new uint[num3 + 1];
				this.ᜁ = new spr\u2490[num3];
				int num4 = (num3 + 1) * 4;
				Buffer.BlockCopy(A_0, 0, this.ᜀ, 0, num4);
				A_1 = num4;
				int num5 = 0;
				num2 = 0;
				continue;
			}
			case 4:
				return;
			case 5:
				goto IL_00F0;
			case 6:
				goto IL_0059;
			case 7:
				if (A_1 != 0)
				{
					num2 = 9;
					continue;
				}
				num2 = 3;
				continue;
			case 8:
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
					int num3;
					int num5;
					if (num5 >= num3)
					{
						num2 = 4;
						continue;
					}
					this.ᜁ[num5] = new spr\u2490();
					A_1 = this.ᜁ[num5].ᜁ(A_0, A_1);
					num5++;
					num2 = 5;
					continue;
				}
				}
				break;
			case 9:
				goto IL_00EB;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 7;
			continue;
			IL_00F0:
			num2 = 8;
		}
		IL_0059:
		throw new ArgumentNullException(ClipboardData.b("੪Ὤᵮ㕰ቲŴᙶ", num));
		IL_00EB:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ɪ≬८ᝰr\u1074Ͷ", num), ClipboardData.b("㵪౬\u036eѰᙲ啴ᑶᡸᕺ፼ၾ\uf580ꎂ\ue784\ue286ꦈ\ue78a\ue88cﲎ\ue290뎒떔\uf696\uf798ﾚ붜\uf89e펠욢쒤펦첨\ud9aa趬", num));
		IL_018D:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ɪⅬ੮ὰᑲŴὶ", num), ClipboardData.b("㵪౬\u036eѰᙲ啴ᑶᡸᕺ፼ၾ\uf580ꎂ\ue784\ue286ꦈ\ue78a\ue88cﲎ\ue290뎒떔\uf696\uf798ﾚ붜\uf89e펠욢쒤펦첨\ud9aa趬", num));
	}

	// Token: 0x06002641 RID: 9793 RVA: 0x0025E260 File Offset: 0x0025D260
	internal override int ᜀ(byte[] A_0, int A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			int num3;
			for (;;)
			{
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
					goto IL_0151;
				case 1:
					goto IL_0151;
				case 2:
				{
					if (A_1 + num3 > A_0.Length)
					{
						num2 = 4;
						continue;
					}
					int num4;
					Buffer.BlockCopy(this.ᜀ, 0, A_0, A_1, num4);
					A_1 += num4;
					num5 = 0;
					num6 = this.ᜁ.Length;
					num2 = 0;
					continue;
				}
				case 3:
				{
					if (A_1 > A_0.Length)
					{
						num2 = 11;
						continue;
					}
					int num4 = 4 * this.ᜀ.Length;
					int num7 = this.ᜁ.Length * 4;
					num3 = num4 + num7;
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				case 4:
					goto IL_00DD;
				case 5:
					goto IL_0068;
				case 7:
					goto IL_015D;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015D;
					}
					goto Block_5;
				case 9:
					num2 = 3;
					continue;
				case 10:
					if (A_1 >= 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_0196;
				case 11:
					goto IL_01CB;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 10;
				continue;
				IL_015D:
				if (num5 >= num6)
				{
					num2 = 8;
					continue;
				}
				this.ᜁ[num5].ᜀ(A_0, A_1);
				A_1 += 4;
				num5++;
				num2 = 1;
				continue;
				IL_0151:
				num2 = 7;
			}
			IL_0068:
			throw new ArgumentNullException(ClipboardData.b("ࡨᥪὬ⭮ၰݲᑴ", num));
			IL_00DD:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ࡨᥪὬ⭮ၰݲᑴ奶㕸Ṻ፼\u187e\uf580\ueb82", num));
			Block_5:
			if (false)
			{
			}
			return num3;
			IL_0196:
			throw new ArgumentOutOfRangeException(ClipboardData.b("h⑪୬८ɰᙲŴ", num));
			IL_01CB:
			goto IL_0196;
		}
		}
	}

	// Token: 0x06002642 RID: 9794 RVA: 0x0025E43C File Offset: 0x0025D43C
	internal uint[] ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x06002643 RID: 9795 RVA: 0x0025E480 File Offset: 0x0025D480
	internal spr\u2490[] ᜀ()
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

	// Token: 0x06002644 RID: 9796 RVA: 0x0025E4C4 File Offset: 0x0025D4C4
	internal int ᜂ()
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
		return this.ᜁ.Length;
	}

	// Token: 0x06002645 RID: 9797 RVA: 0x0025E508 File Offset: 0x0025D508
	internal void ᜀ(int A_0)
	{
		int num = 14;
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
			if (A_0 < 0)
			{
				throw new ArgumentOutOfRangeException(ClipboardData.b("㡳፵ᙷᵹࡻᙽ", num));
			}
			break;
		}
		this.ᜀ = new uint[A_0 + 1];
		this.ᜁ = new spr\u2490[A_0];
	}

	// Token: 0x06002646 RID: 9798 RVA: 0x0025E580 File Offset: 0x0025D580
	internal override int ᜇ()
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
		int num = 4 * this.ᜀ.Length;
		int num2 = this.ᜁ.Length * 4;
		return num + num2;
	}

	// Token: 0x0400222B RID: 8747
	private new uint[] ᜀ;

	// Token: 0x0400222C RID: 8748
	private new spr\u2490[] ᜁ;
}
