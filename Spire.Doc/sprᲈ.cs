using System;
using System.Collections.Generic;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x02000349 RID: 841
[CLSCompliant(false)]
internal class sprᲈ
{
	// Token: 0x06002CF2 RID: 11506 RVA: 0x002B1BEC File Offset: 0x002B0BEC
	internal int ᜁ()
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
		return this.ᜂ.Count;
	}

	// Token: 0x06002CF3 RID: 11507 RVA: 0x002B1C34 File Offset: 0x002B0C34
	private spr\u24A1[] ᜀ()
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
		return this.ᜂ.ToArray();
	}

	// Token: 0x06002CF4 RID: 11508 RVA: 0x002B1C7C File Offset: 0x002B0C7C
	internal sprᲈ(Stream A_0, int A_1, int A_2, int A_3, int A_4, int A_5)
	{
		this.ᜁ = A_1;
		this.ᜂ = new List<spr\u24A1>(this.ᜁ);
		this.ᜃ = new List<int>(this.ᜁ);
		this.ᜀ(A_2, A_0, A_3);
		this.ᜁ(A_4, A_0, A_5);
	}

	// Token: 0x06002CF5 RID: 11509 RVA: 0x002B1CD4 File Offset: 0x002B0CD4
	internal sprᲈ()
	{
		this.ᜁ = 0;
		this.ᜂ = new List<spr\u24A1>(this.ᜁ);
		for (int i = 0; i < this.ᜀ().Length; i++)
		{
			this.ᜂ.Add(new spr\u24A1());
		}
		this.ᜃ = new List<int>(this.ᜁ);
	}

	// Token: 0x06002CF6 RID: 11510 RVA: 0x002B1D40 File Offset: 0x002B0D40
	internal int ᜂ(int A_0)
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
		return this.ᜀ()[A_0].ᜂ();
	}

	// Token: 0x06002CF7 RID: 11511 RVA: 0x002B1D88 File Offset: 0x002B0D88
	internal void ᜀ(int A_0, int A_1)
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
		this.ᜀ()[A_0].ᜀ(A_1);
	}

	// Token: 0x06002CF8 RID: 11512 RVA: 0x002B1DD4 File Offset: 0x002B0DD4
	internal int ᜀ(int A_0)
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
		short num = this.ᜀ()[A_0].ᜀ();
		return this.ᜃ[(int)num];
	}

	// Token: 0x06002CF9 RID: 11513 RVA: 0x002B1E2C File Offset: 0x002B0E2C
	internal void ᜃ(int A_0, int A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0047;
			case 1:
				num = 2;
				continue;
			case 2:
				if (this.ᜃ.Count <= this.ᜄ)
				{
					num = 0;
					continue;
				}
				goto IL_0089;
			}
			goto IL_0020;
			IL_002B:
			if (true)
			{
			}
			num = 1;
			continue;
			IL_0020:
			if (this.ᜀ().Length > A_0)
			{
				goto IL_002B;
			}
			IL_0047:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002B;
			default:
				goto IL_005D;
			}
		}
		IL_005D:
		if (false)
		{
		}
		return;
		IL_0089:
		this.ᜀ()[A_0].ᜀ((short)this.ᜄ);
		this.ᜃ[this.ᜄ] = A_1;
		this.ᜄ++;
	}

	// Token: 0x06002CFA RID: 11514 RVA: 0x002B1EF8 File Offset: 0x002B0EF8
	internal void ᜂ(Stream A_0, sprᾱ A_1, int A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					this.ᜁ(A_0, A_1, A_2);
					this.ᜀ(A_0, A_1, A_2);
					num = 0;
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (this.ᜁ() <= 0)
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x06002CFB RID: 11515 RVA: 0x002B1F80 File Offset: 0x002B0F80
	internal void ᜁ(int A_0)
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
		int count = this.ᜂ.Count;
		this.ᜂ.Add(new spr\u24A1());
		this.ᜃ.Add(A_0);
		this.ᜀ()[count].ᜀ(A_0);
	}

	// Token: 0x06002CFC RID: 11516 RVA: 0x002B1FF4 File Offset: 0x002B0FF4
	internal bool ᜃ(int A_0)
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
		return (this.ᜀ()[A_0].ᜃ() & 32768) >> 15 == 1;
	}

	// Token: 0x06002CFD RID: 11517 RVA: 0x002B2048 File Offset: 0x002B1048
	internal void ᜀ(int A_0, bool A_1)
	{
		if (true)
		{
		}
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0068;
			case 2:
				return;
			}
			if (this.ᜀ().Length <= A_0)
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
				num = 2;
			}
			else
			{
				num = 0;
			}
		}
		return;
		IL_0068:
		this.ᜀ()[A_0].ᜁ((int)(A_1 ? ((short)spr\u23F8.ᜀ(this.ᜀ()[A_0].ᜃ(), 32768, 15, 1)) : ((short)spr\u23F8.ᜀ(this.ᜀ()[A_0].ᜃ(), 32768, 15, 0))));
	}

	// Token: 0x06002CFE RID: 11518 RVA: 0x002B210C File Offset: 0x002B110C
	internal int ᜅ(int A_0)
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
		return this.ᜀ()[A_0].ᜃ() & 127;
	}

	// Token: 0x06002CFF RID: 11519 RVA: 0x002B2158 File Offset: 0x002B1158
	internal void ᜂ(int A_0, int A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜀ().Length <= A_0)
		{
			return;
		}
		IL_003C:
		this.ᜀ()[A_0].ᜁ((int)((short)spr\u23F8.ᜀ(this.ᜀ()[A_0].ᜃ(), 127, A_1)));
	}

	// Token: 0x06002D00 RID: 11520 RVA: 0x002B21C4 File Offset: 0x002B11C4
	internal int ᜄ(int A_0)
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
		return (this.ᜀ()[A_0].ᜃ() & 32512) >> 8;
	}

	// Token: 0x06002D01 RID: 11521 RVA: 0x002B2214 File Offset: 0x002B1214
	internal void ᜁ(int A_0, int A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜀ().Length <= A_0)
		{
			return;
		}
		IL_003C:
		this.ᜀ()[A_0].ᜁ((int)((short)spr\u23F8.ᜀ(this.ᜀ()[A_0].ᜃ(), 32512, 8, A_1)));
	}

	// Token: 0x06002D02 RID: 11522 RVA: 0x002B2284 File Offset: 0x002B1284
	private void ᜁ(int A_0, Stream A_1, int A_2)
	{
		int num = 11;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_1.Position = (long)A_0;
		byte[] array = new byte[this.ᜁ * 4];
		A_1.Read(array, 0, array.Length);
		int[] array2 = new int[this.ᜁ];
		Buffer.BlockCopy(array, 0, array2, 0, array.Length);
		this.ᜃ.AddRange(array2);
		if (A_1.Position > (long)(A_0 + A_2))
		{
			throw new spr\u246D(ClipboardData.b("╰ᱲ\u1a74坶ᑸ\u1a7a፼پꆀ\ue182ﲄ\uf386\uec88\uf88a권ﶎ\uf490\uf292\uf194랖ﾘ\uf49a\uef9c뾞\ue3a0첢쪤첦쒨쪪\udfac쒮ﶰ\udab2\ud8b4\uf3b6\udcb8좺\udebc춾\ua8c0돂뇄\ua8c6믈", num));
		}
	}

	// Token: 0x06002D03 RID: 11523 RVA: 0x002B2330 File Offset: 0x002B1330
	private void ᜀ(int A_0, Stream A_1, int A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				byte[] array = new byte[this.ᜁ * this.ᜀ];
				ushort[] array2 = new ushort[this.ᜁ * 2];
				int[] array3 = new int[this.ᜁ];
				A_1.Position = (long)A_0;
				A_1.Read(array, 0, this.ᜁ * this.ᜀ);
				Buffer.BlockCopy(array, 0, array3, 0, array.Length);
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 >= this.ᜁ)
						{
							num3 = 8;
							continue;
						}
						this.ᜀ()[num4].ᜀ((short)array2[2 * num4]);
						this.ᜀ()[num4].ᜁ((int)array2[2 * num4 + 1]);
						num4++;
						num3 = 6;
						continue;
					}
					case 1:
						if (A_1.Position > (long)(A_0 + A_2))
						{
							num3 = 5;
							continue;
						}
						return;
					case 2:
						goto IL_0149;
					case 3:
						goto IL_0149;
					case 4:
						if (num2 >= this.ᜁ)
						{
							num3 = 9;
							continue;
						}
						this.ᜂ.Add(new spr\u24A1());
						this.ᜀ()[num2].ᜀ(array3[num2]);
						num2++;
						goto IL_01A4;
					case 5:
						goto IL_01D6;
					case 6:
						goto IL_00BA;
					case 7:
						goto IL_00BA;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A4;
						default:
							if (false)
							{
							}
							num3 = 1;
							continue;
						}
						break;
					case 9:
					{
						A_1.Position += 4L;
						array = new byte[this.ᜁ * 4];
						array2 = new ushort[this.ᜁ * 2];
						A_1.Read(array, 0, array.Length);
						Buffer.BlockCopy(array, 0, array2, 0, array.Length);
						int num4 = 0;
						num3 = 7;
						continue;
					}
					}
					break;
					IL_00BA:
					num3 = 0;
					continue;
					IL_0149:
					num3 = 4;
					continue;
					IL_01A4:
					num3 = 2;
				}
			}
			IL_01D6:
			throw new spr\u246D(ClipboardData.b("╰ᱲ啴\u1a76ᡸᕺѼ彾\ue380廒\uf184\ue286愈ꮊﾌ\uea8e\uf090\uf792떔\uf196\uf698\ue99a붜\udd9e캠첢캤쪦좨\ud9aa욬\ue9ae\ud8b0솲운쎶ﶸ\udeba캼\udcbe돀ꫂ뗄돆ꛈ맊", num));
		}
	}

	// Token: 0x06002D04 RID: 11524 RVA: 0x002B256C File Offset: 0x002B156C
	private void ᜁ(Stream A_0, sprᾱ A_1, int A_2)
	{
		for (;;)
		{
			this.ᜁ();
			A_1.ᜍ((int)A_0.Position);
			int num = 0;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= this.ᜀ().Length)
					{
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0109;
					default:
					{
						if (false)
						{
						}
						byte[] array = this.ᜀ()[num].ᜄ();
						A_0.Write(array, 0, array.Length);
						num++;
						num2 = 2;
						continue;
					}
					}
					break;
				case 1:
					goto IL_00E5;
				case 2:
					goto IL_0109;
				case 3:
				{
					byte[] array = BitConverter.GetBytes(A_2);
					A_0.Write(array, 0, array.Length);
					int num3 = 0;
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_00E5;
				case 5:
					goto IL_0109;
				case 6:
				{
					int num3;
					if (num3 >= this.ᜁ())
					{
						num2 = 7;
						continue;
					}
					byte[] array = this.ᜀ()[num3].ᜁ();
					A_0.Write(array, 0, array.Length);
					num3++;
					num2 = 4;
					continue;
				}
				case 7:
					return;
				}
				break;
				IL_00E5:
				num2 = 6;
				continue;
				IL_0109:
				if (true)
				{
				}
				num2 = 0;
			}
		}
	}

	// Token: 0x06002D05 RID: 11525 RVA: 0x002B26B4 File Offset: 0x002B16B4
	private void ᜀ(Stream A_0, sprᾱ A_1, int A_2)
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
		byte[] array = new byte[this.ᜁ() * this.ᜀ];
		A_1.\u173D((int)(A_0.Position - (long)A_1.\u17CB()));
		A_1.ᜋ((int)A_0.Position);
		int[] array2 = this.ᜃ.ToArray();
		Buffer.BlockCopy(array2, 0, array, 0, array.Length);
		A_0.Write(array, 0, array.Length);
		byte[] bytes = BitConverter.GetBytes(A_2);
		A_0.Write(bytes, 0, bytes.Length);
		A_1.ᜀ((int)(A_0.Position - (long)A_1.\u17C8()));
	}

	// Token: 0x04002664 RID: 9828
	private int ᜀ = 4;

	// Token: 0x04002665 RID: 9829
	private int ᜁ;

	// Token: 0x04002666 RID: 9830
	private List<spr\u24A1> ᜂ;

	// Token: 0x04002667 RID: 9831
	private List<int> ᜃ;

	// Token: 0x04002668 RID: 9832
	private int ᜄ;
}
