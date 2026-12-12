using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x020001AD RID: 429
[CLSCompliant(false)]
internal class sprᡆ : spr\u23F8
{
	// Token: 0x060010DB RID: 4315 RVA: 0x000FD44C File Offset: 0x000FC44C
	internal sprᡆ()
	{
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x000FD460 File Offset: 0x000FC460
	internal sprᡆ(byte[] A_0)
		: base(A_0)
	{
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x000FD474 File Offset: 0x000FC474
	internal sprᡆ(byte[] A_0, int A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x000FD48C File Offset: 0x000FC48C
	internal sprᡆ(byte[] A_0, int A_1, int A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x000FD4A4 File Offset: 0x000FC4A4
	internal sprᡆ(Stream A_0, int A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x000FD4BC File Offset: 0x000FC4BC
	internal int[] ᜀ()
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

	// Token: 0x060010E1 RID: 4321 RVA: 0x000FD500 File Offset: 0x000FC500
	internal void ᜀ(int[] A_0)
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

	// Token: 0x060010E2 RID: 4322 RVA: 0x000FD544 File Offset: 0x000FC544
	internal override int ᜇ()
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
		return this.ᜀ.Length * 4;
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x000FD58C File Offset: 0x000FC58C
	internal string ᜀ(string A_0, int A_1)
	{
		int num = 10;
		int num2 = 5;
		int num3;
		int num5;
		int num4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00BF;
			case 1:
				if (A_0.Length == 0)
				{
					num2 = 8;
					continue;
				}
				num3 = this.ᜀ().Length - 1;
				if (true)
				{
				}
				num2 = 2;
				continue;
			case 2:
				if (A_1 >= 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_0118;
			case 3:
				goto IL_0054;
			case 4:
				num2 = 9;
				continue;
			case 6:
				num4 = this.ᜀ()[A_1 + 1] - num5;
				num2 = 7;
				continue;
			case 7:
				goto IL_00FF;
			case 8:
				goto IL_00E2;
			case 9:
				if (A_1 > num3)
				{
					num2 = 0;
					continue;
				}
				num5 = this.ᜀ()[A_1];
				num4 = 0;
				num2 = 11;
				continue;
			case 10:
				goto IL_0164;
			case 11:
				if (A_1 + 1 >= this.ᜀ().Length)
				{
					num4 = A_0.Length - num5;
					num2 = 10;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0198;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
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
		IL_0054:
		throw new ArgumentNullException(ClipboardData.b("ѯ\u1771\u0c73ɵ", num));
		IL_00BF:
		goto IL_0118;
		IL_00E2:
		goto IL_0198;
		IL_00FF:
		goto IL_01AC;
		IL_0118:
		throw new ArgumentOutOfRangeException(ClipboardData.b("oᵱݳή౷፹፻ၽ", num), ClipboardData.b("♯፱ᡳ\u0375ᵷ婹ύώ\uee7fꊁ\uea83\ue985ﲇꪉ\uee8b\ueb8d낏ﺑ\uf193\ue595\ueb97몙겛뺝솟첡삣蚥쾧\ud8a9즫쾭쒯ힱ욳隵", num) + num3.ToString());
		IL_0164:
		goto IL_01AC;
		IL_0198:
		throw new ArgumentException(ClipboardData.b("ѯ\u1771\u0c73ɵ塷坹屻ൽ\uf47f\uf081\ued83\ue885\uef87ꪉ\uef8b\uef8dﺏ늑望秊\uec97몙ﺛﮝ肟잡즣횥\udca7펩", num));
		IL_01AC:
		return A_0.Substring(num5, num4);
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x000FD750 File Offset: 0x000FC750
	internal override void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 13;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 + A_2 > A_0.Length)
				{
					num2 = 5;
					continue;
				}
				goto IL_013E;
			case 1:
				goto IL_0139;
			case 2:
				if (A_1 >= 0)
				{
					num2 = 9;
					continue;
				}
				goto IL_0067;
			case 3:
				goto IL_0062;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0062;
				default:
					goto IL_00D6;
				}
				break;
			case 5:
				goto IL_0116;
			case 6:
				if (A_1 > A_0.Length - 1)
				{
					num2 = 1;
					continue;
				}
				num2 = 7;
				continue;
			case 7:
				if (A_2 >= 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A2;
			case 9:
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 2;
			continue;
			IL_0062:
			num2 = 0;
		}
		IL_0067:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u1a72㩴ᅶὸࡺ\u187c\u0b7e", num), ClipboardData.b("╲ᑴ᭶౸Ṻ嵼᱾\ue080\ued82ꖄ\ue986\ue688ﾊ권\ued8e\uf490뎒璉\uf296\uea98\ue89a붜꾞膠슢쮤쎦覨첪\udfac쪮킰잲킴얶馸\udaba쾼춾藀ꋂ뇄ꛆ\ue7c8蟊\ua8ccꇎ뛐\ua7d2뷔\uf7d6\uf4d8ﯚ\uecdc", num));
		IL_00A2:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u1a72㙴ᡶ౸ᕺॼ", num));
		IL_00D6:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("ቲݴն㵸\u1a7aॼṾ", num));
		IL_0116:
		goto IL_00A2;
		IL_0139:
		goto IL_0067;
		IL_013E:
		int num3 = A_2 / 4;
		this.ᜀ = new int[num3];
		Buffer.BlockCopy(A_0, 0, this.ᜀ, 0, num3 * 4);
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x000FD8BC File Offset: 0x000FC8BC
	internal override int ᜀ(byte[] A_0, int A_1)
	{
		int num = 10;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 < 0)
				{
					goto IL_00B3;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 1:
				goto IL_0068;
			case 2:
				goto IL_003C;
			case 4:
				if (A_1 > A_0.Length - 1)
				{
					num2 = 1;
					continue;
				}
				goto IL_00D5;
			case 5:
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_003C:
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("ᅯqٳ㉵\u1977\u0e79ᵻ", num));
		IL_0068:
		IL_00B3:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u196f㵱ታၵ୷όࡻ", num), ClipboardData.b("♯፱ᡳ\u0375ᵷ婹ύώ\uee7fꊁ\uea83\ue985ﲇꪉ\uee8b\ueb8d낏ﺑ\uf193\ue595\ueb97몙겛뺝솟첡삣蚥쾧\ud8a9즫쾭쒯ힱ욳隵\ud9b7좹캻諾ꆿ뛁ꗃ\ue8c5蓇꿉ꋋ꧍\ua4cf뫑\uf4d3ﯕ\uf8d7\uebd9", num));
		IL_00D5:
		Buffer.BlockCopy(this.ᜀ, 0, A_0, 0, this.ᜇ());
		return A_0.Length;
	}

	// Token: 0x040017D5 RID: 6101
	private new int[] ᜀ;
}
