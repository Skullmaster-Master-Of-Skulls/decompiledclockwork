using System;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020005B8 RID: 1464
internal class sprᜣ : Stream
{
	// Token: 0x0600586C RID: 22636 RVA: 0x00382968 File Offset: 0x00381968
	public virtual bool ᜂ()
	{
		int num = 19;
		while (this.ᜁ != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			return this.ᜁ.CanRead;
		}
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈㽊㽌⩎ぐ㹒", num));
	}

	// Token: 0x0600586D RID: 22637 RVA: 0x003829D8 File Offset: 0x003819D8
	public virtual bool ᜅ()
	{
		int num = 12;
		while (this.ᜁ != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			return this.ᜁ.CanWrite;
		}
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁぃ㑅ⵇ⭉⅋", num));
	}

	// Token: 0x0600586E RID: 22638 RVA: 0x00382A48 File Offset: 0x00381A48
	public virtual bool ᜄ()
	{
		int num = 18;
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
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇㹉㹋⭍ㅏ㽑", num));
	}

	// Token: 0x0600586F RID: 22639 RVA: 0x00382AB8 File Offset: 0x00381AB8
	public virtual long ᜉ()
	{
		int num = 3;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_004D;
			case 1:
				this.ᜀ();
				num2 = 0;
				continue;
			case 3:
				goto IL_003D;
			case 4:
				if (this.ᜅ > 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_00AC;
			}
			if (this.ᜁ == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_003D:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_004D:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸伺似娾\u2040⹂", num));
		}
		IL_00AC:
		return this.ᜁ.Length;
	}

	// Token: 0x06005870 RID: 22640 RVA: 0x00382B7C File Offset: 0x00381B7C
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

	// Token: 0x06005871 RID: 22641 RVA: 0x00382BD0 File Offset: 0x00381BD0
	public virtual void ᜀ(long A_0)
	{
		int num = 6;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜅ > 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_007B;
			case 1:
				if (this.ᜇ + (long)this.ᜄ > A_0)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				goto IL_01A8;
			case 2:
				if (this.ᜁ == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 12;
				continue;
			case 3:
				goto IL_017E;
			case 4:
				goto IL_007B;
			case 5:
				num2 = 9;
				continue;
			case 6:
				this.ᜀ();
				goto IL_0138;
			case 7:
				goto IL_0076;
			case 8:
				goto IL_00EB;
			case 9:
				if (A_0 >= this.ᜇ)
				{
					num2 = 10;
					continue;
				}
				goto IL_01A8;
			case 10:
				goto IL_0112;
			case 12:
				if (!this.ᜁ.CanSeek)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (A_0 >= 0L)
			{
				num2 = 2;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0138;
			default:
				if (false)
				{
				}
				num2 = 7;
				continue;
			}
			IL_007B:
			num2 = 1;
			continue;
			IL_0138:
			num2 = 4;
		}
		IL_0076:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䨻弽ⰿ㝁⅃", num));
		IL_00EB:
		throw new ArgumentNullException(RecordTableEnumerator.b("伻䨽㈿❁╃⭅", num));
		IL_0112:
		this.ᜃ = (int)(A_0 - this.ᜇ);
		return;
		IL_017E:
		throw new ArgumentException(RecordTableEnumerator.b("漻䨽㈿❁╃⭅桇⹉⍋⭍⍏牑㩓㥕ⱗ穙⽛⭝\u105fቡ\u0b63ᑥᱧ䩩Ὣ୭ᕯᥱ味\u1975ࡷό\u0e7bώ\uf47f\ueb81\ueb83\ue885ꚇ", num));
		IL_01A8:
		this.ᜃ = 0;
		this.ᜄ = 0;
		this.ᜇ = this.ᜁ.Seek(A_0, SeekOrigin.Begin);
	}

	// Token: 0x06005872 RID: 22642 RVA: 0x00382DA8 File Offset: 0x00381DA8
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

	// Token: 0x06005873 RID: 22643 RVA: 0x00382DEC File Offset: 0x00381DEC
	private sprᜣ()
	{
	}

	// Token: 0x06005874 RID: 22644 RVA: 0x00382E00 File Offset: 0x00381E00
	public sprᜣ(Stream A_0)
		: this(A_0, 4096)
	{
	}

	// Token: 0x06005875 RID: 22645 RVA: 0x00382E1C File Offset: 0x00381E1C
	public sprᜣ(Stream A_0, int A_1)
	{
		int num = 13;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("あㅄ㕆ⱈ⩊⁌", num));
		}
		if (A_1 <= 0)
		{
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⅂いⅆ⽈⹊㽌ᱎ㡐⥒ご", num));
		}
		this.ᜁ = A_0;
		this.ᜆ = A_1;
		if (!this.ᜁ.CanRead && !this.ᜁ.CanWrite)
		{
			throw new ArgumentException(RecordTableEnumerator.b("၂ㅄ㕆ⱈ⩊⁌潎⍐㙒㑔㍖祘瑚絜⡞፠\u0a62ᅤɦ䥨Ѫᵬ੮ͰቲŴṶᙸᕺ\u0e7c彾\ue880\uf082ꖄ\ue486\ue588\ue48aﺌ\uea8e\uf590붒", num), RecordTableEnumerator.b("あㅄ㕆ⱈ⩊⁌", num));
		}
	}

	// Token: 0x06005876 RID: 22646 RVA: 0x00382EBC File Offset: 0x00381EBC
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 4;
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
					goto IL_0242;
				case 1:
					if (num2 == 0)
					{
						num3 = 9;
						continue;
					}
					goto IL_008E;
				case 2:
					num2 = A_2;
					num3 = 18;
					continue;
				case 3:
					goto IL_00AC;
				case 4:
					if (A_2 >= this.ᜆ)
					{
						num3 = 20;
						continue;
					}
					num3 = 11;
					continue;
				case 5:
					goto IL_0223;
				case 6:
					if (true)
					{
					}
					if (num2 < A_2)
					{
						num3 = 13;
						continue;
					}
					return num2;
				case 7:
					num3 = 10;
					continue;
				case 8:
					goto IL_02A8;
				case 9:
					goto IL_00F6;
				case 10:
					if (!this.ᜁ.CanRead)
					{
						num3 = 8;
						continue;
					}
					num3 = 15;
					continue;
				case 11:
					if (this.ᜂ == null)
					{
						num3 = 19;
						continue;
					}
					goto IL_00AC;
				case 12:
					this.ᜀ();
					num3 = 0;
					continue;
				case 13:
				{
					int num4 = this.ᜁ.Read(A_0, A_1 + num2, A_2 - num2);
					num2 += num4;
					this.ᜇ = this.ᜁ.Position;
					this.ᜃ = 0;
					this.ᜄ = 0;
					num3 = 17;
					continue;
				}
				case 14:
					if (num2 > A_2)
					{
						num3 = 2;
						continue;
					}
					goto IL_01D7;
				case 15:
					if (this.ᜅ > 0)
					{
						num3 = 12;
						continue;
					}
					goto IL_0242;
				case 16:
					if (num2 == 0)
					{
						num3 = 7;
						continue;
					}
					goto IL_0223;
				case 17:
					goto IL_0199;
				case 18:
					goto IL_01D7;
				case 19:
					this.ᜂ = new byte[this.ᜆ];
					num3 = 3;
					continue;
				case 20:
					goto IL_0280;
				}
				break;
				IL_008E:
				this.ᜃ = 0;
				this.ᜄ = num2;
				num3 = 5;
				continue;
				IL_0242:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008E;
				default:
					if (false)
					{
					}
					num3 = 4;
					continue;
				}
				IL_00AC:
				num5 = this.ᜇ;
				this.ᜇ = this.ᜁ.Position;
				num2 = this.ᜁ.Read(this.ᜂ, 0, this.ᜆ);
				num3 = 1;
				continue;
				IL_01D7:
				Buffer.BlockCopy(this.ᜂ, this.ᜃ, A_0, A_1, num2);
				this.ᜃ += num2;
				num3 = 6;
				continue;
				IL_0223:
				num3 = 14;
			}
		}
		IL_00F6:
		this.ᜇ = num5;
		return 0;
		IL_0199:
		return num2;
		IL_0280:
		num2 = this.ᜁ.Read(A_0, A_1, A_2);
		this.ᜇ = this.ᜁ.Position;
		this.ᜃ = 0;
		this.ᜄ = 0;
		return num2;
		IL_02A8:
		throw new ArgumentException(RecordTableEnumerator.b("椹䠻䰽┿⍁⥃晅ⱇ╉⥋㵍灏㱑㭓≕硗⥙⥛⹝\u105fൡᙣብ䡧ᡩ५\u0f6dᑯ剱\u1b73ٵᵷࡹᵻ\u0a7d\ue97f\ued81\uea83ꢅ", num));
	}

	// Token: 0x06005877 RID: 22647 RVA: 0x003831C8 File Offset: 0x003821C8
	public virtual int ᜆ()
	{
		int num = 11;
		int num2 = 16;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
				if (true)
				{
				}
				goto IL_012F;
			case 2:
				goto IL_00D7;
			case 3:
				if (!this.ᜁ.CanRead)
				{
					num2 = 2;
					continue;
				}
				goto IL_0170;
			case 4:
				goto IL_00DC;
			case 5:
				if (this.ᜅ > 0)
				{
					num2 = 8;
					continue;
				}
				goto IL_012F;
			case 6:
				goto IL_0070;
			case 7:
				this.ᜂ = new byte[this.ᜆ];
				num2 = 11;
				continue;
			case 8:
				goto IL_0093;
			case 9:
				num2 = 3;
				continue;
			case 10:
				if (this.ᜂ == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_01AD;
			case 11:
				goto IL_01AD;
			case 12:
				if (this.ᜄ == 0)
				{
					num2 = 9;
					continue;
				}
				goto IL_0170;
			case 13:
				if (this.ᜃ == this.ᜄ)
				{
					num2 = 14;
					continue;
				}
				goto IL_022E;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					goto IL_0168;
				}
				break;
			case 15:
				if (this.ᜃ == this.ᜄ)
				{
					num2 = 0;
					continue;
				}
				goto IL_00DC;
			}
			if (this.ᜁ == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 12;
			continue;
			IL_0093:
			this.ᜀ();
			num2 = 1;
			continue;
			IL_00DC:
			num2 = 13;
			continue;
			IL_012F:
			num2 = 10;
			continue;
			IL_0170:
			num2 = 15;
			continue;
			IL_01AD:
			this.ᜇ = this.ᜁ.Position;
			this.ᜄ = this.ᜁ.Read(this.ᜂ, 0, this.ᜆ);
			this.ᜃ = 0;
			num2 = 4;
		}
		IL_0070:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀㝂㝄≆⡈♊", num));
		IL_00D7:
		throw new ArgumentException(RecordTableEnumerator.b("ቀ㝂㝄≆⡈♊浌⭎㹐㙒♔睖㝘㑚⥜罞በᙢᕤᝦ٨ᥪᥬ佮⍰ᙲᑴ፶奸ᑺർ\u1a7e\uf380\ue282\uf184\uee86\ue688\ue58aꎌ", num));
		IL_0168:
		if (false)
		{
		}
		return -1;
		IL_022E:
		return (int)this.ᜂ[this.ᜃ++];
	}

	// Token: 0x06005878 RID: 22648 RVA: 0x0038341C File Offset: 0x0038241C
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 15;
		int num2 = 22;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_0404;
			case 1:
				this.ᜁ();
				num2 = 2;
				continue;
			case 2:
				goto IL_0199;
			case 3:
				goto IL_0110;
			case 4:
				num2 = 26;
				continue;
			case 5:
				if (A_2 == num3)
				{
					num2 = 30;
					continue;
				}
				A_1 += num3;
				A_2 -= num3;
				num2 = 0;
				continue;
			case 6:
				goto IL_03E0;
			case 7:
				if (this.ᜅ > 0)
				{
					num2 = 14;
					continue;
				}
				goto IL_02B5;
			case 8:
				if (A_0.Length - A_1 < A_2)
				{
					num2 = 3;
					continue;
				}
				num2 = 29;
				continue;
			case 9:
				if (A_2 == 0)
				{
					num2 = 16;
					continue;
				}
				num2 = 25;
				continue;
			case 10:
				this.ᜂ = new byte[this.ᜆ];
				num2 = 17;
				continue;
			case 11:
				goto IL_00B9;
			case 12:
				num3 = A_2;
				num2 = 13;
				continue;
			case 13:
				goto IL_0154;
			case 14:
				num3 = this.ᜆ - this.ᜅ;
				num2 = 20;
				continue;
			case 15:
				goto IL_02D7;
			case 16:
				return;
			case 17:
				goto IL_0200;
			case 18:
				if (this.ᜃ < this.ᜄ)
				{
					num2 = 1;
					continue;
				}
				goto IL_0199;
			case 19:
				goto IL_022B;
			case 20:
				if (num3 > 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_0404;
			case 21:
				if (!this.ᜁ.CanWrite)
				{
					num2 = 19;
					continue;
				}
				num2 = 18;
				continue;
			case 23:
				if (A_2 < 0)
				{
					num2 = 34;
					continue;
				}
				num2 = 8;
				continue;
			case 24:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02C0;
				default:
					goto IL_028F;
				}
				break;
			case 25:
				if (true)
				{
				}
				if (this.ᜂ == null)
				{
					num2 = 10;
					continue;
				}
				goto IL_0444;
			case 26:
				if (num3 > A_2)
				{
					num2 = 12;
					continue;
				}
				goto IL_0154;
			case 27:
				if (this.ᜅ == 0)
				{
					num2 = 31;
					continue;
				}
				goto IL_0199;
			case 28:
				goto IL_02C0;
			case 29:
				if (this.ᜁ == null)
				{
					num2 = 24;
					continue;
				}
				num2 = 27;
				continue;
			case 30:
				return;
			case 31:
				num2 = 21;
				continue;
			case 32:
				if (A_1 < 0)
				{
					num2 = 6;
					continue;
				}
				num2 = 23;
				continue;
			case 33:
				goto IL_02B5;
			case 34:
				goto IL_014F;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 32;
			continue;
			IL_0154:
			Buffer.BlockCopy(A_0, A_1, this.ᜂ, this.ᜅ, num3);
			this.ᜅ += num3;
			num2 = 5;
			continue;
			IL_0199:
			num2 = 7;
			continue;
			IL_02C0:
			if (A_2 >= this.ᜆ)
			{
				num2 = 15;
				continue;
			}
			num2 = 9;
			continue;
			IL_02B5:
			num2 = 28;
			continue;
			IL_0404:
			this.ᜁ.Write(this.ᜂ, 0, this.ᜅ);
			this.ᜇ = this.ᜁ.Position;
			this.ᜅ = 0;
			num2 = 33;
		}
		IL_00B9:
		throw new ArgumentNullException(RecordTableEnumerator.b("⑄㕆㭈⩊㑌", num));
		IL_0110:
		throw new ArgumentException();
		IL_014F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("♄⡆㱈╊㥌", num));
		IL_0200:
		goto IL_0444;
		IL_022B:
		throw new ArgumentException(RecordTableEnumerator.b("ᙄ㍆㭈⹊ⱌ≎煐㝒㩔㉖⩘筚㍜ぞᕠ䍢ᙤቦᥨ᭪ɬᵮհ卲ɴնၸ\u0f7a\u187c彾\uee80\uf382\ue084\uf586\ue888ﾊ\ue48c\ue08eﾐ붒", num));
		IL_028F:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㙄㍆㭈⹊ⱌ≎", num));
		IL_02D7:
		this.ᜁ.Write(A_0, A_1, A_2);
		this.ᜇ = this.ᜁ.Position;
		return;
		IL_03E0:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩄ⅆ⽈㡊⡌㭎", num));
		IL_0444:
		Buffer.BlockCopy(A_0, A_1, this.ᜂ, 0, A_2);
		this.ᜅ += A_2;
	}

	// Token: 0x06005879 RID: 22649 RVA: 0x0038388C File Offset: 0x0038288C
	public virtual void ᜀ(byte A_0)
	{
		int num = 17;
		int num2 = 5;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (!this.ᜁ.CanWrite)
				{
					num2 = 3;
					continue;
				}
				num2 = 9;
				continue;
			case 1:
				goto IL_010A;
			case 2:
				goto IL_013E;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AB;
				default:
					goto IL_0190;
				}
				break;
			case 4:
				this.ᜀ();
				num2 = 2;
				continue;
			case 6:
				goto IL_006D;
			case 7:
				num2 = 0;
				continue;
			case 8:
				if (this.ᜂ == null)
				{
					num2 = 10;
					continue;
				}
				goto IL_00C3;
			case 9:
				if (this.ᜃ < this.ᜄ)
				{
					num2 = 14;
					continue;
				}
				goto IL_010A;
			case 10:
				this.ᜂ = new byte[this.ᜆ];
				num2 = 11;
				continue;
			case 11:
				goto IL_00C3;
			case 12:
				if (this.ᜅ == this.ᜆ)
				{
					num2 = 4;
					continue;
				}
				goto IL_01C4;
			case 13:
				goto IL_00AB;
			case 14:
				this.ᜁ();
				num2 = 1;
				continue;
			}
			if (this.ᜁ == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 13;
			continue;
			IL_00AB:
			if (this.ᜅ == 0)
			{
				num2 = 7;
				continue;
			}
			IL_00C3:
			num2 = 12;
			continue;
			IL_010A:
			num2 = 8;
		}
		IL_006D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆㵈㥊⡌⹎㱐", num));
		IL_013E:
		goto IL_01C4;
		IL_0190:
		if (false)
		{
		}
		throw new ArgumentException(RecordTableEnumerator.b("ᑆ㵈㥊⡌⹎㱐獒ㅔ㡖㱘⡚絜ㅞ\u0e60ᝢ䕤ᑦᱨ᭪ᵬnͰݲ啴v\u0b78ቺॼ\u1a7eꆀ\uec82\uf584\ue286ﮈ\uea8a歷\ue68eﺐﶒ뮔", num));
		IL_01C4:
		this.ᜂ[this.ᜅ++] = A_0;
	}

	// Token: 0x0600587A RID: 22650 RVA: 0x00383A78 File Offset: 0x00382A78
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
	{
		int num = 9;
		int num2 = 19;
		long num4;
		for (;;)
		{
			long num3;
			switch (num2)
			{
			case 0:
				num2 = 13;
				continue;
			case 1:
				goto IL_0219;
			case 2:
				goto IL_00DF;
			case 3:
				this.ᜀ();
				num2 = 17;
				continue;
			case 4:
				goto IL_0306;
			case 5:
				this.ᜁ.Seek((long)this.ᜄ, SeekOrigin.Current);
				num2 = 2;
				continue;
			case 6:
				if (this.ᜄ > 0)
				{
					if (true)
					{
					}
					num2 = 23;
					continue;
				}
				goto IL_03D9;
			case 7:
				Buffer.BlockCopy(this.ᜂ, this.ᜃ, this.ᜂ, 0, this.ᜄ - this.ᜃ);
				this.ᜄ -= this.ᜃ;
				this.ᜃ = 0;
				num2 = 18;
				continue;
			case 8:
				if (this.ᜃ > 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_01D3;
			case 9:
				if (this.ᜅ > 0)
				{
					num2 = 3;
					continue;
				}
				num2 = 14;
				continue;
			case 10:
				if (!this.ᜁ.CanSeek)
				{
					num2 = 27;
					continue;
				}
				num2 = 9;
				continue;
			case 11:
				A_0 -= (long)(this.ᜄ - this.ᜃ);
				num2 = 4;
				continue;
			case 12:
				num2 = 26;
				continue;
			case 13:
				if (num3 == num4)
				{
					num2 = 21;
					continue;
				}
				num2 = 25;
				continue;
			case 14:
				if (A_1 == SeekOrigin.Current)
				{
					num2 = 11;
					continue;
				}
				goto IL_0306;
			case 15:
				goto IL_009F;
			case 16:
				goto IL_029E;
			case 17:
				goto IL_0306;
			case 18:
				goto IL_01D3;
			case 20:
				if (this.ᜄ > 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_03D9;
			case 21:
				num2 = 8;
				continue;
			case 22:
			{
				int num5 = (int)(num4 - num3);
				Buffer.BlockCopy(this.ᜂ, this.ᜃ + num5, this.ᜂ, 0, this.ᜄ - (this.ᜃ + num5));
				this.ᜄ -= this.ᜃ + num5;
				this.ᜃ = 0;
				num2 = 6;
				continue;
			}
			case 23:
				this.ᜁ.Seek((long)this.ᜄ, SeekOrigin.Current);
				num2 = 1;
				continue;
			case 24:
				if (this.ᜄ > 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_03D9;
			case 25:
				if (num3 - (long)this.ᜃ < num4)
				{
					num2 = 12;
					continue;
				}
				goto IL_0285;
			case 26:
				if (num4 < num3 + (long)this.ᜄ - (long)this.ᜃ)
				{
					num2 = 22;
					continue;
				}
				goto IL_0285;
			case 27:
				goto IL_01CE;
			}
			if (this.ᜁ == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 10;
			continue;
			IL_01D3:
			num2 = 20;
			continue;
			IL_0285:
			this.ᜃ = 0;
			this.ᜄ = 0;
			num2 = 16;
			continue;
			IL_0306:
			num3 = this.ᜁ.Position + (long)(this.ᜃ - this.ᜄ);
			num4 = this.ᜁ.Seek(A_0, A_1);
			num2 = 24;
		}
		IL_009F:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00DF:
			goto IL_03D9;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾㕀ㅂ⁄♆⑈", num));
		}
		IL_01CE:
		throw new ArgumentException(RecordTableEnumerator.b("氾㕀ㅂ⁄♆⑈歊⥌⁎㑐⁒畔㥖㙘⽚絜ⱞᑠ።ᕤࡦ᭨Ὢ䵬㱮ᑰᙲṴ坶ᙸ\u0b7a\u187cൾ\ue080\uf782\uec84\ue886\ue788ꖊ", num));
		IL_0219:
		IL_029E:
		IL_03D9:
		this.ᜇ = num4;
		return num4;
	}

	// Token: 0x0600587B RID: 22651 RVA: 0x00383E68 File Offset: 0x00382E68
	public virtual void ᜃ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.Flush();
				this.ᜁ.Close();
				num = 2;
				continue;
			case 2:
				goto IL_006B;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006D;
			default:
				if (false)
				{
				}
				if (this.ᜁ == null)
				{
					goto IL_006D;
				}
				num = 0;
				break;
			}
		}
		IL_006B:
		IL_006D:
		this.ᜁ = null;
		this.ᜂ = null;
	}

	// Token: 0x0600587C RID: 22652 RVA: 0x00383EFC File Offset: 0x00382EFC
	public virtual void ᜈ()
	{
		int num = 7;
		for (;;)
		{
			IL_0009:
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004D;
				case 1:
					if (this.ᜃ < this.ᜄ)
					{
						num2 = 4;
						continue;
					}
					return;
				case 2:
					if (this.ᜁ.CanSeek)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					return;
				case 3:
					this.ᜁ();
					num2 = 6;
					continue;
				case 4:
					num2 = 2;
					continue;
				case 5:
					goto IL_00EC;
				case 6:
					goto IL_00A5;
				case 8:
					if (this.ᜅ > 0)
					{
						num2 = 5;
						continue;
					}
					num2 = 1;
					continue;
				}
				if (this.ᜁ == null)
				{
					num2 = 0;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					}
					if (false)
					{
					}
					num2 = 8;
				}
			}
		}
		IL_004D:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼䬾㍀♂⑄⩆", num));
		IL_00A5:
		return;
		IL_00EC:
		this.ᜀ();
	}

	// Token: 0x0600587D RID: 22653 RVA: 0x00384020 File Offset: 0x00383020
	private void ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007C;
			case 1:
				this.ᜁ.Seek((long)(this.ᜃ - this.ᜄ), SeekOrigin.Current);
				num = 0;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007E;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (this.ᜃ - this.ᜄ == 0)
				{
					goto IL_007E;
				}
				num = 1;
				break;
			}
		}
		IL_007C:
		IL_007E:
		this.ᜃ = 0;
		this.ᜄ = 0;
	}

	// Token: 0x0600587E RID: 22654 RVA: 0x003840C4 File Offset: 0x003830C4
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

	// Token: 0x0600587F RID: 22655 RVA: 0x0038413C File Offset: 0x0038313C
	public virtual void ᜁ(long A_0)
	{
		int num = 11;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜅ > 0)
				{
					num2 = 7;
					continue;
				}
				num2 = 3;
				continue;
			case 1:
				goto IL_0137;
			case 2:
				if (!this.ᜁ.CanWrite)
				{
					num2 = 11;
					continue;
				}
				num2 = 0;
				continue;
			case 3:
				if (this.ᜃ < this.ᜄ)
				{
					num2 = 10;
					continue;
				}
				goto IL_01C7;
			case 4:
				if (this.ᜁ == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 12;
				continue;
			case 6:
				goto IL_0121;
			case 7:
				this.ᜀ();
				num2 = 6;
				continue;
			case 8:
				goto IL_00D1;
			case 9:
				goto IL_01C2;
			case 10:
				this.ᜁ();
				num2 = 1;
				continue;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B0;
				default:
					goto IL_017A;
				}
				break;
			case 12:
				if (!this.ᜁ.CanSeek)
				{
					num2 = 9;
					continue;
				}
				num2 = 2;
				continue;
			case 13:
				goto IL_0068;
			}
			if (A_0 < 0L)
			{
				num2 = 13;
				continue;
			}
			IL_00B0:
			num2 = 4;
		}
		IL_0068:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㝀≂⥄㉆ⱈ", num));
		IL_00D1:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀㝂㝄≆⡈♊", num));
		IL_0121:
		IL_0137:
		goto IL_01C7;
		IL_017A:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentException(RecordTableEnumerator.b("ቀ㝂㝄≆⡈♊浌⭎㹐㙒♔睖㝘㑚⥜罞በᙢᕤᝦ٨ᥪᥬ佮♰ŲᱴͶᱸ孺ቼ\u0f7e\ue480\uf182\ue484\uf386\ue088\ue48a\ue38cꆎ", num));
		IL_01C2:
		throw new ArgumentException(RecordTableEnumerator.b("ቀ㝂㝄≆⡈♊浌⭎㹐㙒♔睖㝘㑚⥜罞በᙢᕤᝦ٨ᥪᥬ佮≰ᙲ\u1074ᱶ奸ᑺർ\u1a7e\uf380\ue282\uf184\uee86\ue688\ue58aꎌ", num));
		IL_01C7:
		this.ᜁ.SetLength(A_0);
	}

	// Token: 0x04002A0B RID: 10763
	private const int ᜀ = 4096;

	// Token: 0x04002A0C RID: 10764
	private Stream ᜁ;

	// Token: 0x04002A0D RID: 10765
	private byte[] ᜂ;

	// Token: 0x04002A0E RID: 10766
	private int ᜃ;

	// Token: 0x04002A0F RID: 10767
	private int ᜄ;

	// Token: 0x04002A10 RID: 10768
	private int ᜅ;

	// Token: 0x04002A11 RID: 10769
	private int ᜆ;

	// Token: 0x04002A12 RID: 10770
	private long ᜇ;
}
