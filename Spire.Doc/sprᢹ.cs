using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x020003BA RID: 954
internal class sprᢹ
{
	// Token: 0x060035EB RID: 13803 RVA: 0x003298AC File Offset: 0x003288AC
	public sprᢹ(Stream A_0)
		: this(A_0, false)
	{
	}

	// Token: 0x060035EC RID: 13804 RVA: 0x003298C4 File Offset: 0x003288C4
	public sprᢹ(Stream A_0, bool A_1)
	{
		int num = 4;
		this.\u1712 = 1L;
		this.\u1715 = new byte[4];
		this.\u1716 = new byte[65535];
		this.\u171D = true;
		this.\u171E = true;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(ClipboardData.b("ᥩᡫᱭᕯ፱ᥳ", num));
		}
		if (A_0.Length == 0L)
		{
			throw new ArgumentException(ClipboardData.b("ᥩᡫᱭᕯ፱ᥳ噵啷婹\u0f7b\u0a7d\uf27f\ueb81\uea83\ue185ꢇ\ue989\ued8b\ue08d낏ﲑﮓ\ue295뢗\uf899鍊뺝얟쾡풣튥톧", num));
		}
		this.ᜑ = A_0;
		this.\u1717 = A_1;
		if (!this.\u1717)
		{
			this.ᜊ();
		}
		this.ᜉ();
	}

	// Token: 0x060035ED RID: 13805 RVA: 0x00329974 File Offset: 0x00328974
	protected internal int ᜁ()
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
		return this.\u1714;
	}

	// Token: 0x060035EE RID: 13806 RVA: 0x003299B8 File Offset: 0x003289B8
	protected internal long ᜃ()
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
		return this.ᜑ.Length - this.ᜑ.Position + (long)this.\u1714 >> 3;
	}

	// Token: 0x060035EF RID: 13807 RVA: 0x00329A14 File Offset: 0x00328A14
	protected void ᜈ()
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
		this.\u1712 = 1L;
	}

	// Token: 0x060035F0 RID: 13808 RVA: 0x00329A58 File Offset: 0x00328A58
	protected void ᜁ(byte[] A_0, int A_1, int A_2)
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
		spr\u2580.ᜀ(ref this.\u1712, A_0, A_1, A_2);
	}

	// Token: 0x060035F1 RID: 13809 RVA: 0x00329AA4 File Offset: 0x00328AA4
	protected internal void ᜄ()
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
		this.\u1713 >>= this.\u1714 & 7;
		this.\u1714 &= -8;
	}

	// Token: 0x060035F2 RID: 13810 RVA: 0x00329B08 File Offset: 0x00328B08
	protected internal int ᜂ(byte[] A_0, int A_1, int A_2)
	{
		int num = 4;
		int num2 = 16;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 >= 0)
				{
					num2 = 19;
					continue;
				}
				goto IL_00A8;
			case 1:
				if (this.\u1714 > 0)
				{
					num2 = 20;
					continue;
				}
				goto IL_0112;
			case 2:
				if (A_2 > 0)
				{
					num2 = 9;
					continue;
				}
				return num3;
			case 3:
				if (A_2 >= 0)
				{
					num2 = 21;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0157;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 4:
				goto IL_0112;
			case 5:
				if ((this.\u1714 & 7) != 0)
				{
					num2 = 7;
					continue;
				}
				num2 = 17;
				continue;
			case 6:
				if (A_2 <= 0)
				{
					num2 = 4;
					continue;
				}
				A_0[A_1++] = (byte)this.\u1713;
				this.\u1714 -= 8;
				this.\u1713 >>= 8;
				A_2--;
				num3++;
				num2 = 12;
				continue;
			case 7:
				goto IL_0157;
			case 8:
				goto IL_0244;
			case 9:
				num3 += this.ᜑ.Read(A_0, A_1, A_2);
				num2 = 22;
				continue;
			case 10:
				goto IL_019F;
			case 11:
				goto IL_020D;
			case 12:
				goto IL_01A4;
			case 13:
				goto IL_01A4;
			case 14:
				goto IL_02ED;
			case 15:
				if (A_1 > A_0.Length - 1)
				{
					num2 = 8;
					continue;
				}
				num2 = 3;
				continue;
			case 17:
				if (A_2 == 0)
				{
					num2 = 14;
					continue;
				}
				num3 = 0;
				num2 = 13;
				continue;
			case 18:
				goto IL_0080;
			case 19:
				num2 = 15;
				continue;
			case 20:
				num2 = 6;
				continue;
			case 21:
				if (A_2 > A_0.Length - A_1)
				{
					num2 = 11;
					continue;
				}
				num2 = 5;
				continue;
			case 22:
				goto IL_01E7;
			}
			if (A_0 == null)
			{
				num2 = 18;
				continue;
			}
			num2 = 0;
			continue;
			IL_0112:
			num2 = 2;
			continue;
			IL_01A4:
			num2 = 1;
		}
		IL_0080:
		throw new ArgumentNullException(ClipboardData.b("ࡩᥫ\u086dᙯ\u1771ٳ", num));
		IL_00A8:
		throw new ArgumentOutOfRangeException(ClipboardData.b("թ੫\u086d\u036f\u1771s", num), ClipboardData.b("╩੫\u086d\u036f\u1771s噵᭷᭹ቻ幽\uee7f\ued81\uf083ꚅ\uea87\uef89겋\ue28d\uf58f\ue191\ue793뚕\uec97\uf299ﶛ\uf09d肟\ud8a1솣풥잧誩쎫\udcad邯햱욳펵\ud9b7캹\ud9bb첽\ue0bf뛁곃Ʂꛇ\ueac9껋믍뛏듑뇓ꓕ\uf8d7뛙맛냝蟟雡賣웥엧쫩\uddeb샭", num));
		IL_0157:
		throw new NotSupportedException(ClipboardData.b("㡩५\u0f6dᑯ\u1b71\u1a73ᅵ塷ᕹ\u1a7b幽\uf57f\uec81\ue583\uea85\ue487\ue389\ueb8b\ue08d\uf58f\uf691뒓\uf295聯\uee99ﶛ뺝즟톡蒣좥잧\udea9貫\uddad얯슱쒳\ud9b5쪷캹\ud9bb\udabd\ueebf", num));
		IL_019F:
		throw new ArgumentOutOfRangeException(ClipboardData.b("٩५mᝯٱᱳ", num), ClipboardData.b("♩५mᝯٱᱳ噵᭷᭹ቻ幽\uee7f\ued81\uf083ꚅ\uea87\uef89겋\ue28d\uf58f\ue191\ue793뚕\uec97\uf299ﶛ\uf09d肟\ud8a1솣풥잧蒩", num));
		IL_01E7:
		return num3;
		IL_020D:
		throw new ArgumentOutOfRangeException(ClipboardData.b("٩५mᝯٱᱳ", num), ClipboardData.b("♩५mᝯٱᱳ噵ᅷॹ屻\u0a7d\uef7f\ued81ꒃ\uea85\ue987\uf889\ueb8b\ueb8d뺏", num));
		IL_0244:
		goto IL_00A8;
		IL_02ED:
		if (true)
		{
		}
		return 0;
	}

	// Token: 0x060035F3 RID: 13811 RVA: 0x00329E08 File Offset: 0x00328E08
	protected void ᜂ()
	{
		int num = 2;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_007A;
			case 3:
				if (num2 != 0)
				{
					int num3 = this.ᜑ.Read(this.\u1715, 0, num2);
					int num4 = 0;
					num = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0111;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 4:
				goto IL_0111;
			case 5:
				if (true)
				{
				}
				goto IL_007A;
			case 6:
			{
				int num3;
				int num4;
				if (num4 >= num3)
				{
					num = 7;
					continue;
				}
				this.\u1713 |= (uint)((uint)this.\u1715[num4] << this.\u1714);
				this.\u1714 += 8;
				num4++;
				num = 1;
				continue;
			}
			case 7:
				return;
			}
			num2 = 4 - (this.\u1714 >> 3) - (((this.\u1714 & 7) != 0) ? 1 : 0);
			num = 3;
			continue;
			IL_007A:
			num = 6;
			continue;
			IL_0111:
			num = 0;
		}
	}

	// Token: 0x060035F4 RID: 13812 RVA: 0x00329F38 File Offset: 0x00328F38
	protected internal int ᜀ(int A_0)
	{
		int num = 0;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.\u1714 < A_0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0125;
			case 1:
				return -1;
			case 2:
				if (A_0 > 32)
				{
					num2 = 3;
					continue;
				}
				num2 = 4;
				continue;
			case 3:
				goto IL_0098;
			case 4:
				if (this.\u1714 < A_0)
				{
					num2 = 8;
					continue;
				}
				goto IL_00C6;
			case 5:
				goto IL_00C6;
			case 6:
				goto IL_0049;
			case 8:
				this.ᜂ();
				num2 = 5;
				continue;
			}
			if (A_0 < 0)
			{
				num2 = 6;
				continue;
			}
			num2 = 2;
			continue;
			IL_00C6:
			num2 = 0;
		}
		IL_0049:
		throw new ArgumentOutOfRangeException(ClipboardData.b("եݧὩɫ\u1a6d", num), ClipboardData.b("⑥ŧṩὫ乭፯ᵱųᡵ౷婹ύώ\uee7fꊁ\uea83\ue985ﲇꪉ\uee8b\ueb8d낏ﺑ\uf193\ue595\ueb97몙\ue89b\uf69d솟첡蒣\udca5춧\ud8a9쎫肭", num));
		IL_0098:
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0049;
		default:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(ClipboardData.b("եݧὩɫ\u1a6d", num), ClipboardData.b("╥ݧὩɫ\u1a6d偯ᵱታ噵\u1a77፹ࡻൽꁿ\ueb81\uf783ꚅﲇ\ue589\ue38b꺍ﲏ\uf391\ue693\uf195ﶗ뒙", num));
		}
		return -1;
		IL_0125:
		uint num3 = ~(uint.MaxValue << A_0);
		return (int)(this.\u1713 & num3);
	}

	// Token: 0x060035F5 RID: 13813 RVA: 0x0032A07C File Offset: 0x0032907C
	protected internal void ᜁ(int A_0)
	{
		int num = 18;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜑ.Position += (long)(A_0 >> 3);
				A_0 &= 7;
				goto IL_0074;
			case 2:
				A_0 -= this.\u1714;
				this.\u1714 = 0;
				this.\u1713 = 0U;
				num2 = 3;
				continue;
			case 3:
				if (A_0 > 0)
				{
					num2 = 0;
					continue;
				}
				return;
			case 4:
				if (A_0 == 0)
				{
					num2 = 6;
					continue;
				}
				num2 = 8;
				continue;
			case 5:
				goto IL_0054;
			case 6:
				return;
			case 7:
				return;
			case 8:
				if (A_0 >= this.\u1714)
				{
					num2 = 2;
					continue;
				}
				this.\u1714 -= A_0;
				this.\u1713 >>= A_0;
				num2 = 7;
				continue;
			case 9:
				if (true)
				{
				}
				if (A_0 <= 0)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0074;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 10:
				goto IL_00BC;
			}
			if (A_0 < 0)
			{
				num2 = 5;
				continue;
			}
			num2 = 4;
			continue;
			IL_0074:
			num2 = 9;
		}
		IL_0054:
		throw new ArgumentOutOfRangeException(ClipboardData.b("᭷ᕹॻၽ\uf47f", num), ClipboardData.b("㩷፹ࡻൽꁿ\ue181\ueb83\uf385\ue687ﺉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛ﲝ얟芡좣쎥\udba7\ud9a9貫\udaad\ud8af펱\udab3隵슷\udfb9캻톽\ueebf", num));
		IL_00BC:
		this.ᜂ();
		this.\u1714 -= A_0;
		this.\u1713 >>= A_0;
	}

	// Token: 0x060035F6 RID: 13814 RVA: 0x0032A244 File Offset: 0x00329244
	protected internal int ᜂ(int A_0)
	{
		int num = this.ᜀ(A_0);
		if (num == -1)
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
				return -1;
			}
		}
		this.\u1714 -= A_0;
		this.\u1713 >>= A_0;
		return num;
	}

	// Token: 0x060035F7 RID: 13815 RVA: 0x0032A2B0 File Offset: 0x003292B0
	protected internal int ᜇ()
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
		int num = this.ᜂ(8) << 8;
		return num | this.ᜂ(8);
	}

	// Token: 0x060035F8 RID: 13816 RVA: 0x0032A300 File Offset: 0x00329300
	protected internal int ᜅ()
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
		int num = this.ᜂ(8);
		return num | (this.ᜂ(8) << 8);
	}

	// Token: 0x060035F9 RID: 13817 RVA: 0x0032A350 File Offset: 0x00329350
	protected internal long ᜆ()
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
		long num = (long)((ulong)((ulong)this.ᜂ(8) << 24));
		num |= (long)((ulong)((ulong)this.ᜂ(8) << 16));
		num |= (long)((ulong)((ulong)this.ᜂ(8) << 8));
		return num | (long)((ulong)this.ᜂ(8));
	}

	// Token: 0x060035FA RID: 13818 RVA: 0x0032A3C0 File Offset: 0x003293C0
	protected void ᜊ()
	{
		int num = 8;
		for (;;)
		{
			int num2 = this.ᜇ();
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 == -1)
					{
						num3 = 2;
						continue;
					}
					num3 = 1;
					continue;
				case 1:
					if (num2 % 31 != 0)
					{
						num3 = 6;
						continue;
					}
					num3 = 9;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DD;
					default:
						goto IL_006A;
					}
					break;
				case 3:
					goto IL_0143;
				case 4:
					goto IL_00E8;
				case 5:
					if ((num2 & 32) >> 5 == 1)
					{
						goto IL_00DD;
					}
					return;
				case 6:
					goto IL_00C1;
				case 7:
					goto IL_018D;
				case 8:
					if (this.\u1718 > 65535)
					{
						num3 = 3;
						continue;
					}
					num3 = 5;
					continue;
				case 9:
					if ((num2 & 3840) != 2048)
					{
						num3 = 7;
						continue;
					}
					this.\u1718 = (int)Math.Pow(2.0, (double)(((num2 & 61440) >> 12) + 8));
					num3 = 8;
					continue;
				}
				break;
				IL_00DD:
				num3 = 4;
			}
		}
		IL_006A:
		if (false)
		{
		}
		throw new Exception(ClipboardData.b("♭ᕯ፱\u1073፵\u0a77婹፻\u187dꁿ\uf681\uec83\ue385ꢇ黎\uf88bﲍ\uf58f\uf391煉뚕ﮗﮙ\uf29b뺝캟춡킣蚥쪧쾩貫\udcad햯펱킳颵", num));
		IL_00C1:
		throw new FormatException(ClipboardData.b("♭ᕯ፱\u1073፵\u0a77婹ύᙽ\ue57f\ue181\uef83\uf585ﶇ\ue789겋\ue78dﲏﺑ\uf193\uf195聯\uf699", num));
		IL_00E8:
		throw new NotImplementedException(ClipboardData.b("\u2d6dկűs\u1975ᕷ婹\u187b\u177d\ue37f\uf681\ued83\ue985\ue687\ueb89ﺋ\uf78d낏ﮑ\ue793뚕\uf697\uf599\ue89b뺝펟힡풣횥잧\ud8a9\ud8ab쮭풯銱햳습颷캹풻\udbbd\ue0bf꿁ꯃꯅ귇\ua4c9룋\ue0cd", num));
		IL_0143:
		if (true)
		{
		}
		throw new FormatException(ClipboardData.b("㭭ṯűųٵࡷᕹ\u0e7b\u0a7d\ue57f\ue681ꒃ\uf185\ue187\ue489\ue88b\ue18d\ue78f늑\ue793ﾕ\ue297ﾙ벛\uf89d쾟킡蒣슥춧첩삫쾭쒯ힱ钳햵ힷힹ첻첽ꖿ뇁럃꿅Ꟈ\ua4c9\ueccbꏍ뗏ꛑ볓맕볗\uf4d9", num));
		IL_018D:
		throw new FormatException(ClipboardData.b("㭭ṯűųٵࡷᕹ\u0e7b\u0a7d\ue57f\ue681ꒃ\ue585\ue787\ue789ﲋﲍ\uf58f\ue191\ue793ﾕ\uf797\uf499벛\uf39d얟횡첣즥첧蒩", num));
	}

	// Token: 0x060035FB RID: 13819 RVA: 0x0032A574 File Offset: 0x00329574
	protected string ᜀ(int A_0, int A_1)
	{
		int num = 5;
		string text;
		for (;;)
		{
			text = "";
			int num2 = 0;
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return text;
				case 1:
					goto IL_00B2;
				case 2:
					if (num2 >= A_1)
					{
						num3 = 0;
						continue;
					}
					num3 = 6;
					continue;
				case 3:
					text = ClipboardData.b("䭪", num) + text;
					num3 = 5;
					continue;
				case 4:
					goto IL_00B2;
				case 5:
					if (true)
					{
					}
					goto IL_003F;
				case 6:
					if ((num2 & 7) == 0)
					{
						num3 = 3;
						continue;
					}
					goto IL_003F;
				}
				break;
				IL_005A:
				num3 = 1;
				continue;
				IL_003F:
				text = (A_0 & 1).ToString() + text;
				A_0 >>= 1;
				num2++;
				goto IL_005A;
				IL_00B2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005A;
				default:
					if (false)
					{
					}
					num3 = 2;
					break;
				}
			}
		}
		return text;
	}

	// Token: 0x060035FC RID: 13820 RVA: 0x0032A66C File Offset: 0x0032966C
	protected void ᜀ(out sprẒ A_0, out sprẒ A_1)
	{
		int num = 8;
		int num3;
		byte[] array;
		int num4;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0314:
			int num2;
			if (num2 < 0)
			{
				num3 = 8;
			}
			else
			{
				array[sprᣬ.ᜁ[num4++]] = (byte)num2;
				num3 = 13;
			}
			break;
		}
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_00DB;
			}
			break;
		}
		byte[] array2;
		byte b;
		int num8;
		int num9;
		int num10;
		for (;;)
		{
			IL_0038:
			if (true)
			{
			}
			int num5;
			int num6;
			bool flag;
			int num11;
			switch (num3)
			{
			case 0:
				goto IL_021B;
			case 1:
				goto IL_0438;
			case 2:
				goto IL_03B8;
			case 3:
				if (num5 >= 17)
				{
					num3 = 29;
					continue;
				}
				num3 = 36;
				continue;
			case 4:
				goto IL_0449;
			case 5:
				goto IL_01A9;
			case 6:
				goto IL_032D;
			case 7:
				goto IL_037D;
			case 8:
				goto IL_0328;
			case 9:
				if (num6-- <= 0)
				{
					num3 = 25;
					continue;
				}
				array2[num4++] = b;
				num3 = 4;
				continue;
			case 10:
				goto IL_03CE;
			case 11:
			{
				int num7;
				if (num4 == num7)
				{
					num3 = 30;
					continue;
				}
				goto IL_0438;
			}
			case 12:
				goto IL_021B;
			case 13:
				goto IL_032D;
			case 14:
				if (num8 >= 0)
				{
					num3 = 22;
					continue;
				}
				goto IL_0424;
			case 15:
				num3 = 31;
				continue;
			case 16:
			{
				int num7;
				if (num4 == num7)
				{
					num3 = 18;
					continue;
				}
				goto IL_03CE;
			}
			case 17:
				goto IL_013A;
			case 18:
				flag = true;
				num3 = 12;
				continue;
			case 19:
			{
				if (num4 >= num9)
				{
					num3 = 26;
					continue;
				}
				int num2 = this.ᜂ(3);
				num3 = 32;
				continue;
			}
			case 20:
				if (num10 >= 0)
				{
					num3 = 24;
					continue;
				}
				goto IL_0424;
			case 21:
				goto IL_015F;
			case 22:
				num3 = 20;
				continue;
			case 23:
			{
				sprẒ sprẒ;
				if (((num5 = sprẒ.ᜀ(this)) & -16) != 0)
				{
					num3 = 0;
					continue;
				}
				b = (array2[num4++] = (byte)num5);
				num3 = 16;
				continue;
			}
			case 24:
				num3 = 27;
				continue;
			case 25:
				num3 = 11;
				continue;
			case 26:
			{
				sprẒ sprẒ = new sprẒ(array);
				num4 = 0;
				num3 = 1;
				continue;
			}
			case 27:
			{
				if (num9 < 0)
				{
					num3 = 34;
					continue;
				}
				num8 += 257;
				num10++;
				int num7 = num8 + num10;
				array2 = new byte[num7];
				array = new byte[19];
				num9 += 4;
				num4 = 0;
				num3 = 6;
				continue;
			}
			case 28:
				if (num6 < 0)
				{
					num3 = 2;
					continue;
				}
				num6 += sprᢹ.ᜋ[num11];
				num3 = 35;
				continue;
			case 29:
				b = 0;
				num3 = 7;
				continue;
			case 30:
				goto IL_02A1;
			case 31:
				if (num5 < 0)
				{
					num3 = 21;
					continue;
				}
				num3 = 3;
				continue;
			case 32:
				goto IL_0314;
			case 33:
				if (!flag)
				{
					num3 = 15;
					continue;
				}
				goto IL_04BC;
			case 34:
				goto IL_0493;
			case 35:
			{
				int num7;
				if (num4 + num6 > num7)
				{
					num3 = 5;
					continue;
				}
				goto IL_0449;
			}
			case 36:
				if (num4 == 0)
				{
					num3 = 17;
					continue;
				}
				goto IL_037D;
			}
			goto IL_00DB;
			IL_021B:
			num3 = 33;
			continue;
			IL_032D:
			num3 = 19;
			continue;
			IL_037D:
			num11 = num5 - 16;
			int num12 = sprᢹ.ᜌ[num11];
			num6 = this.ᜂ(num12);
			num3 = 28;
			continue;
			IL_03CE:
			num3 = 23;
			continue;
			IL_0438:
			flag = false;
			num3 = 10;
			continue;
			IL_0449:
			num3 = 9;
		}
		IL_013A:
		throw new FormatException(ClipboardData.b("㥭ɯᵱ\u1a73ᅵ塷ṹջၽ\ue17f\uef81\ued83\ue585ꢇ\ue289曆\ue88d\uf68fﾑ\uf593\uf895뢗蓮\uf39b瞧얟톡誣", num));
		IL_015F:
		throw new FormatException(ClipboardData.b("㥭ɯᵱ\u1a73ᅵ塷ṹջၽ\ue17f\uef81\ued83\ue585ꢇ\ue289曆\ue88d\uf68fﾑ\uf593\uf895뢗蓮\uf39b瞧얟톡誣", num));
		IL_01A9:
		throw new FormatException(ClipboardData.b("㥭ɯᵱ\u1a73ᅵ塷ṹջၽ\ue17f\uef81\ued83\ue585ꢇ\ue289曆\ue88d\uf68fﾑ\uf593\uf895뢗蓮\uf39b瞧얟톡誣", num));
		IL_02A1:
		goto IL_04BC;
		IL_0328:
		throw new FormatException(ClipboardData.b("㥭ɯᵱ\u1a73ᅵ塷ṹջၽ\ue17f\uef81\ued83\ue585ꢇ\ue289曆\ue88d\uf68fﾑ\uf593\uf895뢗蓮\uf39b瞧얟톡誣", num));
		IL_03B8:
		throw new FormatException(ClipboardData.b("㥭ɯᵱ\u1a73ᅵ塷ṹջၽ\ue17f\uef81\ued83\ue585ꢇ\ue289曆\ue88d\uf68fﾑ\uf593\uf895뢗蓮\uf39b瞧얟톡誣", num));
		IL_0424:
		throw new FormatException(ClipboardData.b("㥭ɯᵱ\u1a73ᅵ塷ṹջၽ\ue17f\uef81\ued83\ue585ꢇ\ue289曆\ue88d\uf68fﾑ\uf593\uf895뢗蓮\uf39b瞧얟톡誣", num));
		IL_0493:
		goto IL_0424;
		IL_04BC:
		byte[] array3 = new byte[num8];
		Array.Copy(array2, 0, array3, 0, num8);
		A_0 = new sprẒ(array3);
		array3 = new byte[num10];
		Array.Copy(array2, num8, array3, 0, num10);
		A_1 = new sprẒ(array3);
		return;
		IL_00DB:
		b = 0;
		num8 = this.ᜂ(5);
		num10 = this.ᜂ(5);
		num9 = this.ᜂ(4);
		num3 = 14;
		goto IL_0038;
	}

	// Token: 0x060035FD RID: 13821 RVA: 0x0032AB70 File Offset: 0x00329B70
	protected bool ᜉ()
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				int num6;
				switch (num2)
				{
				case 0:
					return false;
				case 1:
				{
					int num3;
					int num4;
					if (num3 != (num4 ^ 65535))
					{
						num2 = 11;
						continue;
					}
					num2 = 13;
					continue;
				}
				case 2:
					return false;
				case 3:
					goto IL_00D9;
				case 4:
					goto IL_01A6;
				case 5:
				{
					int num5;
					if (num5 == -1)
					{
						num2 = 0;
						continue;
					}
					this.\u171D = num6 == 0;
					int num7 = num5;
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				case 6:
				{
					if (num6 == -1)
					{
						num2 = 10;
						continue;
					}
					int num5 = this.ᜂ(2);
					num2 = 5;
					continue;
				}
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0225;
					default:
						goto IL_01E2;
					}
					break;
				case 8:
					goto IL_014C;
				case 9:
				{
					int num7;
					switch (num7)
					{
					case 0:
					{
						this.\u171B = true;
						this.ᜄ();
						int num3 = this.ᜅ();
						int num4 = this.ᜅ();
						num2 = 1;
						continue;
					}
					case 1:
						this.\u171B = false;
						this.\u171C = -1;
						this.ᜟ = sprẒ.ᜁ();
						this.ᜠ = sprẒ.ᜀ();
						num2 = 3;
						continue;
					case 2:
						this.\u171B = false;
						this.\u171C = -1;
						this.ᜀ(out this.ᜟ, out this.ᜠ);
						num2 = 4;
						continue;
					}
					goto IL_0225;
				}
				case 10:
					return false;
				case 11:
					goto IL_0280;
				case 12:
					goto IL_0127;
				case 13:
				{
					int num3;
					if (num3 > 65535)
					{
						num2 = 12;
						continue;
					}
					this.\u171C = num3;
					this.ᜟ = null;
					this.ᜠ = null;
					num2 = 7;
					continue;
				}
				case 14:
					num2 = 8;
					continue;
				}
				if (!this.\u171D)
				{
					num2 = 2;
					continue;
				}
				num6 = this.ᜂ(1);
				num2 = 6;
				continue;
				IL_0225:
				num2 = 14;
			}
			return false;
			IL_00D9:
			return true;
			IL_0127:
			throw new FormatException(ClipboardData.b("ⱸᕺṼၾ\uec80\uf382\uf784\ue286愈\uf88a\ue88c\ueb8e놐\uf192璉\uf896滛\uf09a붜\uf39e쒠춢스펦솨讪캬캮\udfb0鎲\udbb4\ud8b6춸鮺\udfbc\udabe\ue1c0껂\uaac4뗆곈\uebca만\ua7ce냐뷒\uf5d4\ue1d6\uecd8\ueeda\ueedc\ueade쿠", num));
			IL_014C:
			throw new FormatException(ClipboardData.b("\u2e78ॺቼᅾ\ue680ꎂ\ue784\ueb86\ue688\ue88a\ue68c꾎\ue590\uea92\ue594\uf296래", num));
			IL_01A6:
			return true;
			IL_01E2:
			if (false)
			{
			}
			return true;
			IL_0280:
			throw new FormatException(ClipboardData.b("\u2e78ॺቼᅾ\ue680ꎂ\ue784\ueb86\ue688\ue88a\ue68c꾎\ufd90\uf692ﮔ\uf096\ued98\uf39a뎜", num));
		}
		}
	}

	// Token: 0x060035FE RID: 13822 RVA: 0x0032AE04 File Offset: 0x00329E04
	private bool ᜀ()
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num2 = 65535 - (int)(this.\u171A - this.\u1719);
				flag = false;
				int num3 = 25;
				for (;;)
				{
					int num7;
					int num10;
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 < 0)
						{
							num3 = 6;
							continue;
						}
						int num5;
						num5 += num4;
						num3 = 15;
						continue;
					}
					case 1:
					{
						if (true)
						{
						}
						int num6;
						int num4 = this.ᜂ(num6);
						num3 = 0;
						continue;
					}
					case 2:
						goto IL_03A1;
					case 3:
						goto IL_0495;
					case 4:
					{
						if (((num7 = this.ᜟ.ᜀ(this)) & -256) != 0)
						{
							num3 = 8;
							continue;
						}
						byte[] u = this.\u1716;
						long u171A;
						this.\u171A = (u171A = this.\u171A) + 1L;
						u[(int)(checked((IntPtr)(u171A % 65535L)))] = (byte)num7;
						flag = true;
						num3 = 7;
						continue;
					}
					case 5:
						if (num2 < 258)
						{
							num3 = 26;
							continue;
						}
						goto IL_0171;
					case 6:
						goto IL_00FF;
					case 7:
						if (--num2 < 258)
						{
							num3 = 27;
							continue;
						}
						goto IL_0171;
					case 8:
						num3 = 14;
						continue;
					case 9:
						if (num7 < 256)
						{
							num3 = 24;
							continue;
						}
						goto IL_020C;
					case 10:
						goto IL_0404;
					case 11:
					{
						int num8;
						if (num8 < 0)
						{
							num3 = 10;
							continue;
						}
						int num9;
						num9 += num8;
						num3 = 20;
						continue;
					}
					case 12:
					{
						int num6;
						int num8 = this.ᜂ(num6);
						num3 = 11;
						continue;
					}
					case 13:
						goto IL_0451;
					case 14:
						if (num7 < 257)
						{
							num3 = 29;
							continue;
						}
						num3 = 19;
						continue;
					case 15:
						goto IL_015D;
					case 16:
						if (num7 >= 0)
						{
							num3 = 22;
							continue;
						}
						goto IL_041A;
					case 17:
						flag = true;
						num3 = 30;
						continue;
					case 18:
					{
						int num6;
						if (num6 <= 0)
						{
							goto IL_0104;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0451;
						default:
							if (false)
							{
							}
							num3 = 12;
							continue;
						}
						break;
					}
					case 19:
					{
						if (num7 > 285)
						{
							num3 = 13;
							continue;
						}
						int num9 = sprᢹ.ᜍ[num7 - 257];
						int num6 = sprᢹ.ᜎ[num7 - 257];
						num3 = 18;
						continue;
					}
					case 20:
						goto IL_0104;
					case 21:
					{
						int num9;
						if (num10 >= num9)
						{
							num3 = 17;
							continue;
						}
						checked
						{
							int num5;
							this.\u1716[(int)((IntPtr)(this.\u171A % 65535L))] = this.\u1716[(int)((IntPtr)(unchecked(this.\u171A - (long)num5) % 65535L))];
						}
						this.\u171A += 1L;
						num2--;
						num10++;
						num3 = 23;
						continue;
					}
					case 22:
						num3 = 28;
						continue;
					case 23:
						goto IL_03A1;
					case 24:
						goto IL_0158;
					case 25:
						goto IL_0278;
					case 26:
						return flag;
					case 27:
						return true;
					case 28:
					{
						if (num7 > sprᢹ.ᜏ.Length)
						{
							num3 = 3;
							continue;
						}
						int num5 = sprᢹ.ᜏ[num7];
						int num6 = sprᢹ.ᜐ[num7];
						num3 = 31;
						continue;
					}
					case 29:
						num3 = 9;
						continue;
					case 30:
						goto IL_0278;
					case 31:
					{
						int num6;
						if (num6 > 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_015D;
					}
					}
					break;
					IL_0104:
					num7 = this.ᜠ.ᜀ(this);
					num3 = 16;
					continue;
					IL_015D:
					num10 = 0;
					num3 = 2;
					continue;
					IL_0171:
					num3 = 4;
					continue;
					IL_0278:
					num3 = 5;
					continue;
					IL_03A1:
					num3 = 21;
				}
			}
			IL_00FF:
			throw new FormatException(ClipboardData.b("⽷ࡹ፻ၽ\ue77fꊁ\ue083\ue785ﲇ\ueb89ꊋ", num));
			IL_0158:
			throw new FormatException(ClipboardData.b("ㅷᙹၻ᭽\ue77f\ue381\ue883ꚅ\ueb87\ue589\ue88b\ueb8d뺏", num));
			IL_020C:
			return flag | (this.\u171E = this.ᜉ());
			IL_0404:
			throw new FormatException(ClipboardData.b("⽷ࡹ፻ၽ\ue77fꊁ\ue083\ue785ﲇ\ueb89ꊋ", num));
			IL_041A:
			throw new FormatException(ClipboardData.b("⽷ࡹ፻ၽ\ue77fꊁ\ue083\uef85ﮇﺉ\ued8b\ue08d\uf38f\uf791뒓\uf595\uf797ﺙ鍊낝", num));
			IL_0451:
			throw new FormatException(ClipboardData.b("ㅷᙹၻ᭽\ue77f\ue381\ue883ꚅ慎\uef89ﲋ\ueb8d\uf18f\ue691뒓\uf595\uf797ﺙ鍊뺝첟잡쪣솥\udca7슩芫", num));
			IL_0495:
			goto IL_041A;
		}
		}
	}

	// Token: 0x060035FF RID: 13823 RVA: 0x0032B2AC File Offset: 0x0032A2AC
	public int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 30;
			int num10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					this.ᜁ(this.\u1716, 0, num3);
					num2 = 42;
					continue;
				}
				case 1:
					num2 = 39;
					continue;
				case 2:
					goto IL_0261;
				case 3:
				{
					long u171A;
					int num4 = (int)(u171A % 65535L);
					int num3 = (int)(this.\u171A % 65535L);
					num2 = 37;
					continue;
				}
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0294;
					default:
						if (false)
						{
						}
						if (this.\u1719 < this.\u171A)
						{
							num2 = 10;
							continue;
						}
						num2 = 36;
						continue;
					}
					break;
				case 5:
					if (A_2 <= 0)
					{
						num2 = 18;
						continue;
					}
					num2 = 4;
					continue;
				case 6:
					num2 = 7;
					continue;
				case 7:
					goto IL_01A6;
				case 8:
				{
					int num3;
					int num4;
					this.ᜁ(this.\u1716, num4, num3 - num4);
					num2 = 19;
					continue;
				}
				case 9:
					goto IL_058C;
				case 10:
				{
					int num5 = (int)(this.\u1719 % 65535L);
					int num6 = Math.Min(65535 - num5, (int)(this.\u171A - this.\u1719));
					num6 = Math.Min(num6, A_2);
					Array.Copy(this.\u1716, num5, A_0, A_1, num6);
					this.\u1719 += (long)num6;
					A_1 += num6;
					A_2 -= num6;
					num2 = 43;
					continue;
				}
				case 11:
				{
					long u171A;
					if (u171A < this.\u171A)
					{
						num2 = 3;
						continue;
					}
					goto IL_04E1;
				}
				case 12:
				{
					bool flag;
					if (!flag)
					{
						num2 = 24;
						continue;
					}
					goto IL_058C;
				}
				case 13:
					if (!this.ᜀ())
					{
						num2 = 6;
						continue;
					}
					goto IL_058C;
				case 14:
					if (A_1 >= 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_01CE;
				case 15:
					goto IL_04E1;
				case 16:
					goto IL_0557;
				case 17:
					if (!this.\u1717)
					{
						num2 = 45;
						continue;
					}
					goto IL_0644;
				case 18:
					goto IL_01A6;
				case 19:
					goto IL_04E1;
				case 20:
					goto IL_0333;
				case 21:
					num2 = 33;
					continue;
				case 22:
					if (!this.\u171E)
					{
						num2 = 38;
						continue;
					}
					goto IL_0644;
				case 23:
					if (!this.ᜡ)
					{
						num2 = 26;
						continue;
					}
					goto IL_0644;
				case 24:
					num2 = 47;
					continue;
				case 25:
				{
					int num3;
					if (num3 > 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_04E1;
				}
				case 26:
					goto IL_0294;
				case 27:
					num2 = 13;
					continue;
				case 28:
					if (!this.\u171B)
					{
						num2 = 27;
						continue;
					}
					num2 = 31;
					continue;
				case 29:
					goto IL_017F;
				case 31:
				{
					if (this.\u171C == 0)
					{
						num2 = 44;
						continue;
					}
					int num7 = (int)(this.\u171A % 65535L);
					int num8 = Math.Min(this.\u171C, 65535 - num7);
					int num9 = this.ᜂ(this.\u1716, num7, num8);
					num2 = 46;
					continue;
				}
				case 32:
					if (A_2 >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0184;
				case 33:
					if (A_1 > A_0.Length - 1)
					{
						num2 = 16;
						continue;
					}
					num2 = 32;
					continue;
				case 34:
					goto IL_02CF;
				case 35:
					goto IL_00FE;
				case 36:
					if (this.\u171E)
					{
						num2 = 41;
						continue;
					}
					goto IL_01A6;
				case 37:
				{
					int num3;
					int num4;
					if (num4 < num3)
					{
						num2 = 8;
						continue;
					}
					this.ᜁ(this.\u1716, num4, 65535 - num4);
					num2 = 25;
					continue;
				}
				case 38:
					num2 = 23;
					continue;
				case 39:
					if (A_2 > A_0.Length - A_1)
					{
						num2 = 20;
						continue;
					}
					num10 = A_2;
					num2 = 15;
					continue;
				case 40:
				{
					long num11;
					if (num11 != this.\u1712)
					{
						num2 = 2;
						continue;
					}
					this.ᜡ = true;
					num2 = 34;
					continue;
				}
				case 41:
				{
					long u171A = this.\u171A;
					num2 = 28;
					continue;
				}
				case 42:
					goto IL_04E1;
				case 43:
					goto IL_04E1;
				case 44:
				{
					bool flag = (this.\u171E = this.ᜉ());
					num2 = 12;
					continue;
				}
				case 45:
				{
					this.ᜄ();
					long num11 = this.ᜆ();
					num2 = 40;
					continue;
				}
				case 46:
				{
					int num8;
					int num9;
					if (num8 != num9)
					{
						num2 = 29;
						continue;
					}
					this.\u171C -= num9;
					this.\u171A += (long)num9;
					num2 = 9;
					continue;
				}
				case 47:
					goto IL_01A6;
				}
				if (A_0 == null)
				{
					num2 = 35;
					continue;
				}
				num2 = 14;
				continue;
				IL_01A6:
				num2 = 22;
				continue;
				IL_0294:
				num2 = 17;
				continue;
				IL_04E1:
				num2 = 5;
				continue;
				IL_058C:
				num2 = 11;
			}
			IL_00FE:
			throw new ArgumentNullException(ClipboardData.b("൮Ѱᕲ፴ቶ\u0b78", num));
			IL_017F:
			throw new FormatException(ClipboardData.b("ⅮṰݲ啴ቶ\u1778ᑺࡼ\u187e\ue980ꎂ\ue184\ue686ﶈ\uea8a권\ue68eﾐ뎒\ue694\ue396\ueb98ﺚﲜ\uf29e辠", num));
			IL_0184:
			throw new ArgumentOutOfRangeException(ClipboardData.b("\u036eᑰᵲቴͶᅸ", num), ClipboardData.b("⍮ᑰᵲቴͶᅸ孺ᑼ౾ꆀ\uea82\ue984\ueb86\uec88\uec8a\uec8c\ue38e뾐", num));
			IL_01CE:
			throw new ArgumentOutOfRangeException(ClipboardData.b("nᝰᕲٴቶ൸", num), ClipboardData.b("\u206eᝰᕲٴቶ൸孺\u197cၾ\ue480\uf082ꖄ\ue986\ue688ﾊ권\ued8e\uf490ﾒ杖練ﺘ뮚\ue99c\uf09e膠킢햤슦쪨슪쮬욮풰ힲ閴햶첸\uddba\udbbc\udabe돀\uedc2", num));
			IL_0261:
			if (true)
			{
			}
			throw new Exception(ClipboardData.b("Ɱᥰᙲᙴᱶ\u0a78\u0e7aၼ彾\ue280\ueb82\ue084\ue486\ue288ꮊ\ueb8c\uee8e\uf890ﾒ\uf094\uf396래", num));
			IL_02CF:
			goto IL_0644;
			IL_0333:
			goto IL_0184;
			IL_0557:
			goto IL_01CE;
			IL_0644:
			return num10 - A_2;
		}
		}
	}

	// Token: 0x06003600 RID: 13824 RVA: 0x0032B900 File Offset: 0x0032A900
	// Note: this type is marked as 'beforefieldinit'.
	static sprᢹ()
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
		sprᢹ.ᜋ = new int[] { 3, 3, 11 };
		sprᢹ.ᜌ = new int[] { 2, 3, 7 };
		sprᢹ.ᜍ = new int[]
		{
			3, 4, 5, 6, 7, 8, 9, 10, 11, 13,
			15, 17, 19, 23, 27, 31, 35, 43, 51, 59,
			67, 83, 99, 115, 131, 163, 195, 227, 258
		};
		sprᢹ.ᜎ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
			4, 4, 4, 4, 5, 5, 5, 5, 0
		};
		sprᢹ.ᜏ = new int[]
		{
			1, 2, 3, 4, 5, 7, 9, 13, 17, 25,
			33, 49, 65, 97, 129, 193, 257, 385, 513, 769,
			1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577
		};
		sprᢹ.ᜐ = new int[]
		{
			0, 0, 0, 0, 1, 1, 2, 2, 3, 3,
			4, 4, 5, 5, 6, 6, 7, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 13, 13
		};
	}

	// Token: 0x04002943 RID: 10563
	private const int ᜀ = 3840;

	// Token: 0x04002944 RID: 10564
	private const int ᜁ = 61440;

	// Token: 0x04002945 RID: 10565
	private const int ᜂ = 31;

	// Token: 0x04002946 RID: 10566
	private const int ᜃ = 32;

	// Token: 0x04002947 RID: 10567
	private const int ᜄ = 192;

	// Token: 0x04002948 RID: 10568
	private const int ᜅ = 65535;

	// Token: 0x04002949 RID: 10569
	private const int ᜆ = 258;

	// Token: 0x0400294A RID: 10570
	private const int ᜇ = 256;

	// Token: 0x0400294B RID: 10571
	private const int ᜈ = 257;

	// Token: 0x0400294C RID: 10572
	private const int ᜉ = 285;

	// Token: 0x0400294D RID: 10573
	private const int ᜊ = 29;

	// Token: 0x0400294E RID: 10574
	private static readonly int[] ᜋ;

	// Token: 0x0400294F RID: 10575
	private static readonly int[] ᜌ;

	// Token: 0x04002950 RID: 10576
	private static readonly int[] ᜍ;

	// Token: 0x04002951 RID: 10577
	private static readonly int[] ᜎ;

	// Token: 0x04002952 RID: 10578
	private static readonly int[] ᜏ;

	// Token: 0x04002953 RID: 10579
	private static readonly int[] ᜐ;

	// Token: 0x04002954 RID: 10580
	private Stream ᜑ;

	// Token: 0x04002955 RID: 10581
	private long \u1712;

	// Token: 0x04002956 RID: 10582
	private uint \u1713;

	// Token: 0x04002957 RID: 10583
	private int \u1714;

	// Token: 0x04002958 RID: 10584
	private byte[] \u1715;

	// Token: 0x04002959 RID: 10585
	private byte[] \u1716;

	// Token: 0x0400295A RID: 10586
	private bool \u1717;

	// Token: 0x0400295B RID: 10587
	private int \u1718;

	// Token: 0x0400295C RID: 10588
	private long \u1719;

	// Token: 0x0400295D RID: 10589
	private long \u171A;

	// Token: 0x0400295E RID: 10590
	private bool \u171B;

	// Token: 0x0400295F RID: 10591
	private int \u171C;

	// Token: 0x04002960 RID: 10592
	private bool \u171D;

	// Token: 0x04002961 RID: 10593
	private bool \u171E;

	// Token: 0x04002962 RID: 10594
	private sprẒ ᜟ;

	// Token: 0x04002963 RID: 10595
	private sprẒ ᜠ;

	// Token: 0x04002964 RID: 10596
	private bool ᜡ;
}
