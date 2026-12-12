using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x0200044F RID: 1103
internal class spr\u1A72 : Stream
{
	// Token: 0x06003D1A RID: 15642 RVA: 0x0038DC20 File Offset: 0x0038CC20
	public virtual bool ᜂ()
	{
		int num = 5;
		while (this.ᜁ != null)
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
				return this.ᜁ.CanRead;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("ᡪᥬᵮᑰቲᡴ", num));
	}

	// Token: 0x06003D1B RID: 15643 RVA: 0x0038DC90 File Offset: 0x0038CC90
	public virtual bool ᜅ()
	{
		int num = 19;
		while (this.ᜁ != null)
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
				return this.ᜁ.CanWrite;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("\u0a78\u0f7a\u0f7c\u1a7e\ue080\uee82", num));
	}

	// Token: 0x06003D1C RID: 15644 RVA: 0x0038DD00 File Offset: 0x0038CD00
	public virtual bool ᜄ()
	{
		int num = 12;
		while (this.ᜁ != null)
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
				return this.ᜁ.CanSeek;
			}
		}
		throw new ArgumentNullException(ClipboardData.b("űsѵᵷ᭹ᅻ", num));
	}

	// Token: 0x06003D1D RID: 15645 RVA: 0x0038DD70 File Offset: 0x0038CD70
	public virtual long ᜉ()
	{
		int num = 5;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜅ > 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_0088;
			case 1:
				goto IL_003D;
			case 3:
				goto IL_0088;
			case 4:
				this.ᜀ();
				goto IL_004F;
			}
			if (this.ᜁ == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 0;
			continue;
			IL_004F:
			num2 = 3;
			continue;
			IL_0088:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004F;
			default:
				goto IL_009E;
			}
		}
		IL_003D:
		throw new ArgumentNullException(ClipboardData.b("ᡪᥬᵮᑰቲᡴ", num));
		IL_009E:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜁ.Length;
	}

	// Token: 0x06003D1E RID: 15646 RVA: 0x0038DE34 File Offset: 0x0038CE34
	public virtual long ᜇ()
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
		return this.ᜇ + (long)this.ᜃ + (long)this.ᜅ;
	}

	// Token: 0x06003D1F RID: 15647 RVA: 0x0038DE88 File Offset: 0x0038CE88
	public virtual void ᜀ(long A_0)
	{
		int num = 17;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜁ == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 8;
				continue;
			case 1:
				num2 = 11;
				continue;
			case 2:
				goto IL_008D;
			case 3:
				goto IL_005A;
			case 4:
				goto IL_017B;
			case 5:
				if (this.ᜇ + (long)this.ᜄ > A_0)
				{
					num2 = 1;
					continue;
				}
				goto IL_01A5;
			case 6:
				goto IL_00CC;
			case 7:
				goto IL_00FD;
			case 8:
				if (!this.ᜁ.CanSeek)
				{
					num2 = 4;
					continue;
				}
				num2 = 2;
				continue;
			case 9:
				goto IL_005F;
			case 11:
				if (A_0 >= this.ᜇ)
				{
					num2 = 7;
					continue;
				}
				goto IL_01A5;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008D;
				default:
					if (false)
					{
					}
					this.ᜀ();
					num2 = 9;
					continue;
				}
				break;
			}
			if (A_0 < 0L)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			IL_005F:
			num2 = 5;
			continue;
			IL_008D:
			if (true)
			{
			}
			if (this.ᜅ <= 0)
			{
				goto IL_005F;
			}
			num2 = 12;
		}
		IL_005A:
		throw new ArgumentOutOfRangeException(ClipboardData.b("Ŷᡸ\u177aࡼ\u1a7e", num));
		IL_00CC:
		throw new ArgumentNullException(ClipboardData.b("Ѷ൸ॺ\u187cṾ\uec80", num));
		IL_00FD:
		this.ᜃ = (int)(A_0 - this.ᜇ);
		return;
		IL_017B:
		throw new ArgumentException(ClipboardData.b("⑶൸ॺ\u187cṾ\uec80ꎂ\ue184\ue886\uec88\uf88a권\ue18eﺐ\ue792떔\ue496\uec98\ueb9a\ued9c\uf09e펠힢薤풦첨캪욬辮\udeb0쎲킴얶\ud8b8쾺풼킾꿀\uedc2", num));
		IL_01A5:
		this.ᜃ = 0;
		this.ᜄ = 0;
		this.ᜇ = this.ᜁ.Seek(A_0, SeekOrigin.Begin);
	}

	// Token: 0x06003D20 RID: 15648 RVA: 0x0038E05C File Offset: 0x0038D05C
	public Stream ᜊ()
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

	// Token: 0x06003D21 RID: 15649 RVA: 0x0038E0A0 File Offset: 0x0038D0A0
	private spr\u1A72()
	{
	}

	// Token: 0x06003D22 RID: 15650 RVA: 0x0038E0B4 File Offset: 0x0038D0B4
	public spr\u1A72(Stream A_0)
		: this(A_0, 4096)
	{
	}

	// Token: 0x06003D23 RID: 15651 RVA: 0x0038E0D0 File Offset: 0x0038D0D0
	public spr\u1A72(Stream A_0, int A_1)
	{
		int num = 19;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(ClipboardData.b("\u0a78\u0f7a\u0f7c\u1a7e\ue080\uee82", num));
		}
		if (A_1 <= 0)
		{
			throw new ArgumentOutOfRangeException(ClipboardData.b("᭸\u0e7a᭼\u197e\ue480\uf182횄\uee86\uf388\uee8a", num));
		}
		this.ᜁ = A_0;
		this.ᜆ = A_1;
		if (!this.ᜁ.CanRead && !this.ᜁ.CanWrite)
		{
			throw new ArgumentException(ClipboardData.b("⩸\u0f7a\u0f7c\u1a7e\ue080\uee82ꖄ\uf586\uec88\uea8a\ue98c꾎뺐뎒\ue294\ue596\uf098\uef9a\uf89c뾞캠펢삤햦좨\udfaa쒬삮\udfb0삲閴\udeb6쪸鮺\udebc펾껀냂ꃄꏆ\ue7c8", num), ClipboardData.b("\u0a78\u0f7a\u0f7c\u1a7e\ue080\uee82", num));
		}
	}

	// Token: 0x06003D24 RID: 15652 RVA: 0x0038E170 File Offset: 0x0038D170
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 15;
		int num2;
		long num5;
		for (;;)
		{
			num2 = this.ᜄ - this.ᜃ;
			int num3 = 16;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 == 0)
					{
						num3 = 11;
						continue;
					}
					this.ᜃ = 0;
					this.ᜄ = num2;
					num3 = 8;
					continue;
				case 1:
				{
					int num4 = this.ᜁ.Read(A_0, A_1 + num2, A_2 - num2);
					num2 += num4;
					this.ᜇ = this.ᜁ.Position;
					this.ᜃ = 0;
					this.ᜄ = 0;
					num3 = 10;
					continue;
				}
				case 2:
					num2 = A_2;
					num3 = 9;
					continue;
				case 3:
					this.ᜂ = new byte[this.ᜆ];
					num3 = 17;
					continue;
				case 4:
					if (A_2 >= this.ᜆ)
					{
						num3 = 14;
						continue;
					}
					num3 = 19;
					continue;
				case 5:
					goto IL_0238;
				case 6:
					goto IL_0103;
				case 7:
					goto IL_0282;
				case 8:
					goto IL_0219;
				case 9:
					goto IL_01CD;
				case 10:
					goto IL_018F;
				case 11:
					goto IL_00F6;
				case 12:
					this.ᜀ();
					num3 = 5;
					continue;
				case 13:
					num3 = 15;
					continue;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0103;
					}
					goto Block_9;
				case 15:
					if (!this.ᜁ.CanRead)
					{
						num3 = 7;
						continue;
					}
					num3 = 6;
					continue;
				case 16:
					if (num2 == 0)
					{
						num3 = 13;
						continue;
					}
					goto IL_0219;
				case 17:
					goto IL_00AC;
				case 18:
					if (true)
					{
					}
					if (num2 < A_2)
					{
						num3 = 1;
						continue;
					}
					return num2;
				case 19:
					if (this.ᜂ == null)
					{
						num3 = 3;
						continue;
					}
					goto IL_00AC;
				case 20:
					if (num2 > A_2)
					{
						num3 = 2;
						continue;
					}
					goto IL_01CD;
				}
				break;
				IL_00AC:
				num5 = this.ᜇ;
				this.ᜇ = this.ᜁ.Position;
				num2 = this.ᜁ.Read(this.ᜂ, 0, this.ᜆ);
				num3 = 0;
				continue;
				IL_0103:
				if (this.ᜅ > 0)
				{
					num3 = 12;
					continue;
				}
				goto IL_0238;
				IL_01CD:
				Buffer.BlockCopy(this.ᜂ, this.ᜃ, A_0, A_1, num2);
				this.ᜃ += num2;
				num3 = 18;
				continue;
				IL_0219:
				num3 = 20;
				continue;
				IL_0238:
				num3 = 4;
			}
		}
		IL_00F6:
		this.ᜇ = num5;
		return 0;
		IL_018F:
		return num2;
		IL_0282:
		throw new ArgumentException(ClipboardData.b("♴Ͷ\u0b78Ṻᱼቾꆀ\ue782\uea84\ue286愈ꮊ\ue38c\ue08e\ue590뎒\ue694\ue296\ue998\ueb9a\uf29c\ued9e햠莢\ud7a4슦좨쾪趬삮솰횲잴횶춸튺튼톾\uefc0", num));
		Block_9:
		if (false)
		{
		}
		num2 = this.ᜁ.Read(A_0, A_1, A_2);
		this.ᜇ = this.ᜁ.Position;
		this.ᜃ = 0;
		this.ᜄ = 0;
		return num2;
	}

	// Token: 0x06003D25 RID: 15653 RVA: 0x0038E47C File Offset: 0x0038D47C
	public virtual int ᜆ()
	{
		int num = 18;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜃ == this.ᜄ)
				{
					num2 = 16;
					continue;
				}
				goto IL_022B;
			case 2:
				this.ᜂ = new byte[this.ᜆ];
				num2 = 13;
				continue;
			case 3:
				if (this.ᜃ == this.ᜄ)
				{
					num2 = 9;
					continue;
				}
				goto IL_00D9;
			case 4:
				goto IL_0070;
			case 5:
				if (this.ᜅ > 0)
				{
					num2 = 10;
					continue;
				}
				goto IL_0122;
			case 6:
				if (this.ᜄ == 0)
				{
					num2 = 11;
					continue;
				}
				goto IL_0147;
			case 7:
				if (this.ᜂ == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_018E;
			case 8:
				if (true)
				{
				}
				goto IL_0122;
			case 9:
				num2 = 5;
				continue;
			case 10:
				IL_0212:
				this.ᜀ();
				num2 = 8;
				continue;
			case 11:
				num2 = 14;
				continue;
			case 12:
				goto IL_00D9;
			case 13:
				goto IL_018E;
			case 14:
				if (!this.ᜁ.CanRead)
				{
					num2 = 15;
					continue;
				}
				goto IL_0147;
			case 15:
				goto IL_00D4;
			case 16:
				return -1;
			}
			if (this.ᜁ == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 6;
			continue;
			IL_00D9:
			num2 = 0;
			continue;
			IL_0122:
			num2 = 7;
			continue;
			IL_0147:
			num2 = 3;
			continue;
			IL_018E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0212;
			default:
				if (false)
				{
				}
				this.ᜇ = this.ᜁ.Position;
				this.ᜄ = this.ᜁ.Read(this.ᜂ, 0, this.ᜆ);
				this.ᜃ = 0;
				num2 = 12;
				break;
			}
		}
		IL_0070:
		throw new ArgumentNullException(ClipboardData.b("୷\u0e79\u0e7b᭽\ue17f\uef81", num));
		IL_00D4:
		throw new ArgumentException(ClipboardData.b("⭷\u0e79\u0e7b᭽\ue17f\uef81ꒃ\ue285\ue787\uef89ﾋ꺍ﺏ\ufd91\ue093뚕\ueb97\uef99\uec9b\uee9d쾟킡킣蚥盛쾩춫쪭邯\uddb1쒳펵쪷\udbb9좻ힽ꾿곁\ueac3", num));
		IL_022B:
		return (int)this.ᜂ[this.ᜃ++];
	}

	// Token: 0x06003D26 RID: 15654 RVA: 0x0038E6CC File Offset: 0x0038D6CC
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 18;
		int num2 = 34;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (A_2 < 0)
				{
					num2 = 9;
					continue;
				}
				num2 = 15;
				continue;
			case 1:
				goto IL_020A;
			case 2:
				if (A_2 >= this.ᜆ)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				if (A_2 == 0)
				{
					num2 = 22;
					continue;
				}
				num2 = 8;
				continue;
			case 4:
				goto IL_02BB;
			case 5:
				goto IL_00B9;
			case 6:
				this.ᜂ = new byte[this.ᜆ];
				num2 = 1;
				continue;
			case 7:
				goto IL_0235;
			case 8:
				if (this.ᜂ == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0444;
			case 9:
				goto IL_014F;
			case 10:
				if (A_1 < 0)
				{
					num2 = 11;
					continue;
				}
				num2 = 0;
				continue;
			case 11:
				goto IL_03C4;
			case 12:
				return;
			case 13:
				goto IL_0283;
			case 14:
				if (this.ᜅ == 0)
				{
					num2 = 17;
					continue;
				}
				goto IL_0199;
			case 15:
				if (A_0.Length - A_1 < A_2)
				{
					num2 = 23;
					continue;
				}
				num2 = 29;
				continue;
			case 16:
				if (this.ᜃ < this.ᜄ)
				{
					num2 = 26;
					continue;
				}
				goto IL_0199;
			case 17:
				num2 = 28;
				continue;
			case 18:
				if (num3 > 0)
				{
					num2 = 27;
					continue;
				}
				goto IL_0404;
			case 19:
				goto IL_0199;
			case 20:
				if (num3 <= A_2)
				{
					goto IL_0154;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0329;
				default:
					if (false)
					{
					}
					num2 = 31;
					continue;
				}
				break;
			case 21:
				num3 = this.ᜆ - this.ᜅ;
				num2 = 18;
				continue;
			case 22:
				return;
			case 23:
				goto IL_0110;
			case 24:
				if (this.ᜅ > 0)
				{
					num2 = 21;
					continue;
				}
				goto IL_0299;
			case 25:
				goto IL_0154;
			case 26:
				if (true)
				{
				}
				this.ᜁ();
				num2 = 19;
				continue;
			case 27:
				num2 = 20;
				continue;
			case 28:
				if (!this.ᜁ.CanWrite)
				{
					num2 = 7;
					continue;
				}
				num2 = 16;
				continue;
			case 29:
				if (this.ᜁ == null)
				{
					num2 = 13;
					continue;
				}
				goto IL_0329;
			case 30:
				if (A_2 == num3)
				{
					num2 = 12;
					continue;
				}
				A_1 += num3;
				A_2 -= num3;
				num2 = 33;
				continue;
			case 31:
				num3 = A_2;
				num2 = 25;
				continue;
			case 32:
				goto IL_0299;
			case 33:
				goto IL_0404;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 10;
			continue;
			IL_0154:
			Buffer.BlockCopy(A_0, A_1, this.ᜂ, this.ᜅ, num3);
			this.ᜅ += num3;
			num2 = 30;
			continue;
			IL_0199:
			num2 = 24;
			continue;
			IL_0299:
			num2 = 2;
			continue;
			IL_0329:
			num2 = 14;
			continue;
			IL_0404:
			this.ᜁ.Write(this.ᜂ, 0, this.ᜅ);
			this.ᜇ = this.ᜁ.Position;
			this.ᜅ = 0;
			num2 = 32;
		}
		IL_00B9:
		throw new ArgumentNullException(ClipboardData.b("\u1977ࡹ\u0e7bώ勵", num));
		IL_0110:
		throw new ArgumentException();
		IL_014F:
		throw new ArgumentOutOfRangeException(ClipboardData.b("᭷ᕹॻၽ\uf47f", num));
		IL_020A:
		goto IL_0444;
		IL_0235:
		throw new ArgumentException(ClipboardData.b("⭷\u0e79\u0e7b᭽\ue17f\uef81ꒃ\ue285\ue787\uef89ﾋ꺍ﺏ\ufd91\ue093뚕\ueb97\uef99\uec9b\uee9d쾟킡킣蚥\udfa7\ud8a9얫\udaad햯銱\udbb3욵\uddb7좹\uddbb쪽\ua9bf귁\uaac3\ue8c5", num));
		IL_0283:
		throw new ArgumentNullException(ClipboardData.b("୷\u0e79\u0e7b᭽\ue17f\uef81", num));
		IL_02BB:
		this.ᜁ.Write(A_0, A_1, A_2);
		this.ᜇ = this.ᜁ.Position;
		return;
		IL_03C4:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u1777ᱹ\u1a7bൽ\ue57f\uf681", num));
		IL_0444:
		Buffer.BlockCopy(A_0, A_1, this.ᜂ, 0, A_2);
		this.ᜅ += A_2;
	}

	// Token: 0x06003D27 RID: 15655 RVA: 0x0038EB3C File Offset: 0x0038DB3C
	public virtual void ᜀ(byte A_0)
	{
		int num = 12;
		int num2 = 12;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (this.ᜅ == 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_00DF;
			case 1:
				this.ᜂ = new byte[this.ᜆ];
				num2 = 4;
				continue;
			case 2:
				this.ᜀ();
				num2 = 10;
				continue;
			case 3:
				this.ᜁ();
				num2 = 6;
				continue;
			case 4:
				goto IL_00DF;
			case 5:
				num2 = 14;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BC;
				default:
					if (false)
					{
					}
					goto IL_011C;
				}
				break;
			case 7:
				if (this.ᜂ == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00DF;
			case 8:
				if (this.ᜅ == this.ᜆ)
				{
					num2 = 2;
					continue;
				}
				goto IL_01C1;
			case 9:
				goto IL_006D;
			case 10:
				goto IL_0150;
			case 11:
				goto IL_0193;
			case 13:
				if (this.ᜃ < this.ᜄ)
				{
					num2 = 3;
					continue;
				}
				goto IL_011C;
			case 14:
				if (!this.ᜁ.CanWrite)
				{
					num2 = 11;
					continue;
				}
				num2 = 13;
				continue;
			}
			if (this.ᜁ == null)
			{
				num2 = 9;
				continue;
			}
			IL_00BC:
			num2 = 0;
			continue;
			IL_00DF:
			num2 = 8;
			continue;
			IL_011C:
			num2 = 7;
		}
		IL_006D:
		throw new ArgumentNullException(ClipboardData.b("űsѵᵷ᭹ᅻ", num));
		IL_0150:
		goto IL_01C1;
		IL_0193:
		throw new ArgumentException(ClipboardData.b("ⅱsѵᵷ᭹ᅻ幽\ue47f\ued81\ue183\uf585ꢇ\ue489\ue38b揄낏\ue191\ue193\ue695\ue897\uf599\uee9b\uea9d肟햡횣쾥\udca7쾩貫솭삯ힱ욳ힵ첷펹펻킽\ueebf", num));
		IL_01C1:
		this.ᜂ[this.ᜅ++] = A_0;
	}

	// Token: 0x06003D28 RID: 15656 RVA: 0x0038ED24 File Offset: 0x0038DD24
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
	{
		int num = 1;
		int num2 = 8;
		long num3;
		for (;;)
		{
			long num4;
			switch (num2)
			{
			case 0:
				goto IL_0310;
			case 1:
				if (this.ᜄ > 0)
				{
					num2 = 17;
					continue;
				}
				goto IL_03D9;
			case 2:
				if (num3 < num4 + (long)this.ᜄ - (long)this.ᜃ)
				{
					num2 = 27;
					continue;
				}
				goto IL_028F;
			case 3:
				goto IL_00C3;
			case 4:
				if (this.ᜄ > 0)
				{
					if (true)
					{
					}
					num2 = 12;
					continue;
				}
				goto IL_03D9;
			case 5:
				if (A_1 == SeekOrigin.Current)
				{
					goto IL_0303;
				}
				goto IL_0310;
			case 6:
				goto IL_01D3;
			case 7:
				goto IL_009F;
			case 9:
				goto IL_01CE;
			case 10:
				num2 = 26;
				continue;
			case 11:
				if (this.ᜅ <= 0)
				{
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0303;
				default:
					if (false)
					{
					}
					num2 = 18;
					continue;
				}
				break;
			case 12:
				this.ᜁ.Seek((long)this.ᜄ, SeekOrigin.Current);
				num2 = 13;
				continue;
			case 13:
				goto IL_0219;
			case 14:
				if (num4 - (long)this.ᜃ < num3)
				{
					num2 = 23;
					continue;
				}
				goto IL_028F;
			case 15:
				Buffer.BlockCopy(this.ᜂ, this.ᜃ, this.ᜂ, 0, this.ᜄ - this.ᜃ);
				this.ᜄ -= this.ᜃ;
				this.ᜃ = 0;
				num2 = 6;
				continue;
			case 16:
				if (!this.ᜁ.CanSeek)
				{
					num2 = 9;
					continue;
				}
				num2 = 11;
				continue;
			case 17:
				this.ᜁ.Seek((long)this.ᜄ, SeekOrigin.Current);
				num2 = 3;
				continue;
			case 18:
				this.ᜀ();
				num2 = 0;
				continue;
			case 19:
				A_0 -= (long)(this.ᜄ - this.ᜃ);
				num2 = 24;
				continue;
			case 20:
				goto IL_02A8;
			case 21:
				if (this.ᜃ > 0)
				{
					num2 = 15;
					continue;
				}
				goto IL_01D3;
			case 22:
				num2 = 21;
				continue;
			case 23:
				num2 = 2;
				continue;
			case 24:
				goto IL_0310;
			case 25:
				if (this.ᜄ > 0)
				{
					num2 = 10;
					continue;
				}
				goto IL_03D9;
			case 26:
				if (num4 == num3)
				{
					num2 = 22;
					continue;
				}
				num2 = 14;
				continue;
			case 27:
			{
				int num5 = (int)(num3 - num4);
				Buffer.BlockCopy(this.ᜂ, this.ᜃ + num5, this.ᜂ, 0, this.ᜄ - (this.ᜃ + num5));
				this.ᜄ -= this.ᜃ + num5;
				this.ᜃ = 0;
				num2 = 4;
				continue;
			}
			}
			if (this.ᜁ == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 16;
			continue;
			IL_01D3:
			num2 = 1;
			continue;
			IL_028F:
			this.ᜃ = 0;
			this.ᜄ = 0;
			num2 = 20;
			continue;
			IL_0303:
			num2 = 19;
			continue;
			IL_0310:
			num4 = this.ᜁ.Position + (long)(this.ᜃ - this.ᜄ);
			num3 = this.ᜁ.Seek(A_0, A_1);
			num2 = 25;
		}
		IL_009F:
		throw new ArgumentNullException(ClipboardData.b("ᑦᵨᥪ\u086c\u0e6eᱰ", num));
		IL_00C3:
		goto IL_03D9;
		IL_01CE:
		throw new ArgumentException(ClipboardData.b("㑦ᵨᥪ\u086c\u0e6eᱰ卲ᅴᡶᱸࡺ嵼ᅾ\uee80\uf782ꖄ\uf486ﲈﮊﶌ\ue08e\ue390\ue792떔쒖ﲘﺚ\uf69c뾞캠펢삤햦좨\udfaa쒬삮\udfb0鶲", num));
		IL_0219:
		IL_02A8:
		IL_03D9:
		this.ᜇ = num3;
		return num3;
	}

	// Token: 0x06003D29 RID: 15657 RVA: 0x0038F114 File Offset: 0x0038E114
	public virtual void ᜃ()
	{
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
					break;
				default:
					if (false)
					{
					}
					break;
				}
				this.Flush();
				this.ᜁ.Close();
				num = 2;
				continue;
			case 2:
				goto IL_0075;
			}
			if (true)
			{
			}
			if (this.ᜁ == null)
			{
				break;
			}
			num = 1;
		}
		IL_0075:
		this.ᜁ = null;
		this.ᜂ = null;
	}

	// Token: 0x06003D2A RID: 15658 RVA: 0x0038F1A8 File Offset: 0x0038E1A8
	public virtual void ᜈ()
	{
		int num = 0;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜁ.CanSeek)
				{
					num2 = 2;
					continue;
				}
				return;
			case 2:
				goto IL_00B6;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B6;
				default:
					goto IL_0066;
				}
				break;
			case 4:
				if (this.ᜅ > 0)
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
			case 5:
				num2 = 0;
				continue;
			case 6:
				goto IL_00C7;
			case 7:
				goto IL_00F2;
			case 8:
				if (this.ᜃ < this.ᜄ)
				{
					num2 = 5;
					continue;
				}
				return;
			}
			if (this.ᜁ == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 4;
			continue;
			IL_00B6:
			this.ᜁ();
			num2 = 6;
		}
		IL_0066:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("ᕥᱧᡩ५\u0f6dᵯ", num));
		IL_00C7:
		return;
		IL_00F2:
		this.ᜀ();
	}

	// Token: 0x06003D2B RID: 15659 RVA: 0x0038F2D4 File Offset: 0x0038E2D4
	private void ᜁ()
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
				this.ᜁ.Seek((long)(this.ᜃ - this.ᜄ), SeekOrigin.Current);
				num = 2;
				continue;
			case 2:
				goto IL_0086;
			}
			if (this.ᜃ - this.ᜄ == 0)
			{
				break;
			}
			num = 1;
		}
		IL_0086:
		this.ᜃ = 0;
		this.ᜄ = 0;
	}

	// Token: 0x06003D2C RID: 15660 RVA: 0x0038F378 File Offset: 0x0038E378
	private void ᜀ()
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
		this.ᜁ.Write(this.ᜂ, 0, this.ᜅ);
		this.ᜅ = 0;
		this.ᜇ = this.ᜁ.Position;
		this.ᜁ.Flush();
	}

	// Token: 0x06003D2D RID: 15661 RVA: 0x0038F3F0 File Offset: 0x0038E3F0
	public virtual void ᜁ(long A_0)
	{
		int num = 19;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_014C;
			case 1:
				goto IL_005E;
			case 3:
				this.ᜀ();
				num2 = 6;
				continue;
			case 4:
				if (this.ᜅ > 0)
				{
					num2 = 3;
					continue;
				}
				num2 = 8;
				continue;
			case 5:
				if (this.ᜁ == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 13;
				continue;
			case 6:
				goto IL_0136;
			case 7:
				goto IL_01C2;
			case 8:
				if (this.ᜃ >= this.ᜄ)
				{
					goto IL_01C4;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013B;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 9:
				goto IL_00C7;
			case 10:
				goto IL_013B;
			case 11:
				goto IL_00A1;
			case 12:
				if (!this.ᜁ.CanWrite)
				{
					num2 = 11;
					continue;
				}
				num2 = 4;
				continue;
			case 13:
				if (!this.ᜁ.CanSeek)
				{
					num2 = 7;
					continue;
				}
				num2 = 12;
				continue;
			}
			if (A_0 < 0L)
			{
				num2 = 1;
				continue;
			}
			num2 = 5;
			continue;
			IL_013B:
			this.ᜁ();
			num2 = 0;
		}
		IL_005E:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u0f78\u1a7aᅼ\u0a7e\ue480", num));
		IL_00A1:
		throw new ArgumentException(ClipboardData.b("⩸\u0f7a\u0f7c\u1a7e\ue080\uee82ꖄ\ue386\ue688\uee8aﺌ꾎ﾐﲒ\ue194랖\uea98\uee9a\ued9c\uef9e캠톢톤螦ﺨ\ud9aa쒬\udbae풰鎲\udab4잶\udcb8즺\udcbc쮾\ua8c0곂ꯄ\ue9c6", num));
		IL_00C7:
		throw new ArgumentNullException(ClipboardData.b("\u0a78\u0f7a\u0f7c\u1a7e\ue080\uee82", num));
		IL_0136:
		IL_014C:
		goto IL_01C4;
		IL_01C2:
		if (true)
		{
		}
		throw new ArgumentException(ClipboardData.b("⩸\u0f7a\u0f7c\u1a7e\ue080\uee82ꖄ\ue386\ue688\uee8aﺌ꾎ﾐﲒ\ue194랖\uea98\uee9a\ued9c\uef9e캠톢톤螦直캪좬쒮醰\udcb2어튶쮸\udaba즼횾껀귂\uebc4", num));
		IL_01C4:
		this.ᜁ.SetLength(A_0);
	}

	// Token: 0x04002C21 RID: 11297
	private const int ᜀ = 4096;

	// Token: 0x04002C22 RID: 11298
	private Stream ᜁ;

	// Token: 0x04002C23 RID: 11299
	private byte[] ᜂ;

	// Token: 0x04002C24 RID: 11300
	private int ᜃ;

	// Token: 0x04002C25 RID: 11301
	private int ᜄ;

	// Token: 0x04002C26 RID: 11302
	private int ᜅ;

	// Token: 0x04002C27 RID: 11303
	private int ᜆ;

	// Token: 0x04002C28 RID: 11304
	private long ᜇ;
}
