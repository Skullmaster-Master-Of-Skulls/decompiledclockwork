using System;
using System.Collections.Generic;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x0200035B RID: 859
internal class sprᬩ
{
	// Token: 0x06002E14 RID: 11796 RVA: 0x002BE8B8 File Offset: 0x002BD8B8
	public int ᜁ()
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
		return 1 << (int)this.ᜂ;
	}

	// Token: 0x06002E15 RID: 11797 RVA: 0x002BE900 File Offset: 0x002BD900
	public sprᬩ(Stream A_0, ushort A_1, int A_2)
	{
		this.ᜀ = new List<int>();
		this.ᜁ = new List<int>();
		base..ctor();
		this.ᜃ = A_0;
		this.ᜂ = A_1;
		this.ᜄ = A_2;
	}

	// Token: 0x06002E16 RID: 11798 RVA: 0x002BE940 File Offset: 0x002BD940
	public sprᬩ(Stream A_0, ushort A_1, Stream A_2, int A_3)
	{
		this.ᜀ = new List<int>();
		this.ᜁ = new List<int>();
		base..ctor();
		this.ᜂ = A_1;
		this.ᜄ = A_3;
		this.ᜃ = A_0;
		A_2.Position = 0L;
		byte[] array = new byte[4];
		while (A_2.Read(array, 0, 4) > 0)
		{
			this.ᜀ.Add(BitConverter.ToInt32(array, 0));
		}
	}

	// Token: 0x06002E17 RID: 11799 RVA: 0x002BE9B4 File Offset: 0x002BD9B4
	public sprᬩ(spr\u20BF A_0, Stream A_1, spr\u1CC8 A_2, spr\u250C A_3)
	{
		int num = 6;
		this.ᜀ = new List<int>();
		this.ᜁ = new List<int>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(ClipboardData.b("੫ݭᱯ\u1771", num));
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException(ClipboardData.b("Ὣ\u1a6dɯ\u1771ᕳ᭵", num));
		}
		this.ᜃ = A_0.ᜉ();
		List<int> list = A_2.ᜀ();
		int num2 = A_3.ᜁ();
		this.ᜂ = A_3.ᜍ();
		byte[] array = new byte[num2];
		int[] array2 = new int[num2 >> 2];
		this.ᜄ = 512;
		int i = 0;
		int count = list.Count;
		while (i < count)
		{
			int num3 = list[i];
			if (num3 >= 0)
			{
				A_0.ᜀ(array, 0, num3, A_3);
				Buffer.BlockCopy(array, 0, array2, 0, num2);
				this.ᜀ.AddRange(array2);
			}
			i++;
		}
	}

	// Token: 0x06002E18 RID: 11800 RVA: 0x002BEAB0 File Offset: 0x002BDAB0
	public byte[] ᜀ(Stream A_0, int A_1, spr\u20BF A_2)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				List<int> list;
				byte[] array;
				int num4;
				int num5;
				int num6;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_022F;
					}
					case 1:
					{
						int num3;
						if (num3 == -2)
						{
							num2 = 7;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 2:
						num2 = 5;
						continue;
					case 3:
						goto IL_00FE;
					case 4:
						goto IL_016D;
					case 5:
					{
						int num3;
						if (num3 >= this.ᜀ.Count)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						list.Add(num3);
						num3 = this.ᜀ[num3];
						num2 = 17;
						continue;
					}
					case 6:
						goto IL_018C;
					case 7:
					{
						int count = list.Count;
						array = new byte[count << (int)this.ᜂ];
						num4 = 1 << (int)this.ᜂ;
						num5 = 0;
						num6 = 0;
						num2 = 6;
						continue;
					}
					case 8:
					{
						int count;
						if (num5 >= count)
						{
							num2 = 16;
							continue;
						}
						goto IL_01ED;
					}
					case 10:
					{
						if (A_1 < 0)
						{
							num2 = 15;
							continue;
						}
						list = new List<int>();
						A_2.ᜅ();
						int num3 = A_1;
						num2 = 4;
						continue;
					}
					case 11:
						goto IL_016B;
					case 12:
						goto IL_009C;
					case 13:
						if (A_2 == null)
						{
							num2 = 11;
							continue;
						}
						num2 = 10;
						continue;
					case 14:
						goto IL_018C;
					case 15:
						goto IL_01EB;
					case 16:
						return array;
					case 17:
						goto IL_016D;
					}
					if (A_0 == null)
					{
						num2 = 12;
						continue;
					}
					num2 = 13;
					continue;
					IL_016D:
					num2 = 1;
					continue;
					IL_018C:
					num2 = 8;
					continue;
				}
				IL_01ED:
				long num7 = this.ᜆ(list[num5]);
				A_0.Position = num7;
				A_0.Read(array, num6, num4);
				num5++;
				num6 += num4;
				num2 = 14;
			}
			IL_009C:
			throw new ArgumentNullException(ClipboardData.b("\u1a68ὪὬ੮ၰṲ", num));
			IL_00FE:
			goto IL_022F;
			IL_016B:
			throw new ArgumentNullException(ClipboardData.b("ཨɪŬ੮", num));
			IL_01EB:
			return null;
			IL_022F:
			throw new ApplicationException();
		}
		}
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x002BED2C File Offset: 0x002BDD2C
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
		return this.ᜀ[A_0];
	}

	// Token: 0x06002E1A RID: 11802 RVA: 0x002BED74 File Offset: 0x002BDD74
	internal void ᜅ(int A_0)
	{
		for (;;)
		{
			int num = this.ᜀ[A_0];
			this.ᜀ[A_0] = -2;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B6;
				case 1:
					if (num == -2)
					{
						num2 = 3;
						continue;
					}
					A_0 = num;
					num = this.ᜀ[A_0];
					this.ᜀ[A_0] = -1;
					this.ᜁ.Add(A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B6;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_003D;
				case 3:
					return;
				}
				break;
				IL_003D:
				num2 = 1;
				continue;
				IL_00B6:
				goto IL_003D;
			}
		}
	}

	// Token: 0x06002E1B RID: 11803 RVA: 0x002BEE3C File Offset: 0x002BDE3C
	internal int ᜀ(int A_0, int A_1)
	{
		if (A_1 > 0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int count = this.ᜁ.Count;
				int num = Math.Min(A_1, count);
				int num2 = A_1 - num;
				int num3 = this.ᜀ(ref A_0, num);
				num3 = this.ᜁ(ref A_0, num2);
				this.ᜀ[A_0] = -2;
				return num3;
			}
			}
		}
		return A_0;
	}

	// Token: 0x06002E1C RID: 11804 RVA: 0x002BEEBC File Offset: 0x002BDEBC
	internal void ᜄ(int A_0)
	{
		int num = 12;
		for (;;)
		{
			int count = this.ᜀ.Count;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0073;
				case 1:
					if (A_0 != count - 1)
					{
						num2 = 0;
						continue;
					}
					goto IL_00DB;
				case 2:
					if (A_0 >= 0)
					{
						goto IL_0041;
					}
					goto IL_0075;
				case 3:
					goto IL_00BF;
				case 4:
					if (A_0 >= count)
					{
						num2 = 3;
						continue;
					}
					num2 = 1;
					continue;
				case 5:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0041;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				break;
				IL_0041:
				num2 = 5;
			}
		}
		IL_0073:
		this.ᜀ[A_0] = -1;
		this.ᜁ.Add(A_0);
		return;
		IL_0075:
		throw new ArgumentOutOfRangeException(ClipboardData.b("űᅳᕵ౷ᕹ\u0e7b", num));
		IL_00BF:
		goto IL_0075;
		IL_00DB:
		this.ᜀ.RemoveAt(A_0);
		this.ᜀ();
	}

	// Token: 0x06002E1D RID: 11805 RVA: 0x002BEFB8 File Offset: 0x002BDFB8
	private void ᜀ()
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
		long num = Math.Max(0L, this.ᜃ.Length - (long)this.ᜁ());
		this.ᜃ.SetLength(num);
	}

	// Token: 0x06002E1E RID: 11806 RVA: 0x002BF01C File Offset: 0x002BE01C
	private int ᜁ(ref int A_0, int A_1)
	{
		int num2;
		for (;;)
		{
			IL_0030:
			int num;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008B:
				num = 9;
				break;
			default:
				if (false)
				{
				}
				num2 = A_0;
				num3 = A_0;
				A_0 = this.ᜀ(A_1);
				num = 1;
				break;
			}
			int num4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_011F;
				case 1:
					if (num2 < 0)
					{
						num = 4;
						continue;
					}
					goto IL_00F7;
				case 2:
					goto IL_00F5;
				case 3:
					if (num3 >= 0)
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 4:
					num2 = A_0;
					if (true)
					{
					}
					num = 8;
					continue;
				case 5:
					this.ᜀ[num3] = A_0;
					num = 0;
					continue;
				case 6:
					goto IL_00DB;
				case 7:
					if (num4 >= A_1)
					{
						num = 2;
						continue;
					}
					this.ᜀ.Add(A_0 + 1);
					num = 3;
					continue;
				case 8:
					goto IL_00F7;
				case 9:
					goto IL_00DB;
				}
				goto IL_0030;
				IL_00DB:
				num = 7;
				continue;
				IL_00F7:
				num4 = 0;
				num = 6;
			}
			IL_0074:
			num3 = A_0;
			num4++;
			A_0++;
			goto IL_008B;
			IL_011F:
			goto IL_0074;
		}
		IL_00F5:
		A_0--;
		this.ᜀ[A_0] = -2;
		return num2;
	}

	// Token: 0x06002E1F RID: 11807 RVA: 0x002BF164 File Offset: 0x002BE164
	private int ᜀ(int A_0)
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
		long length = this.ᜃ.Length;
		this.ᜃ.SetLength(length + (long)((long)A_0 << (int)this.ᜂ));
		return (int)(length - (long)this.ᜄ >> (int)this.ᜂ);
	}

	// Token: 0x06002E20 RID: 11808 RVA: 0x002BF1D8 File Offset: 0x002BE1D8
	private int ᜀ(ref int A_0, int A_1)
	{
		int num;
		for (;;)
		{
			num = A_0;
			int num2 = 0;
			int num3 = 1;
			for (;;)
			{
				int num4;
				switch (num3)
				{
				case 0:
					goto IL_00A4;
				case 1:
					goto IL_00A4;
				case 2:
					if (num2 >= A_1)
					{
						if (true)
						{
						}
						num3 = 3;
						continue;
					}
					num4 = this.ᜁ[num2];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E6;
					default:
						if (false)
						{
						}
						num3 = 6;
						continue;
					}
					break;
				case 3:
					goto IL_00C6;
				case 4:
					goto IL_0041;
				case 5:
					this.ᜀ[A_0] = num4;
					num3 = 4;
					continue;
				case 6:
					if (A_0 >= 0)
					{
						num3 = 5;
						continue;
					}
					num = num4;
					num3 = 7;
					continue;
				case 7:
					goto IL_0041;
				}
				break;
				IL_0041:
				A_0 = num4;
				num2++;
				num3 = 0;
				continue;
				IL_00A4:
				num3 = 2;
			}
		}
		IL_00C6:
		IL_00E6:
		this.ᜁ.RemoveRange(0, A_1);
		return num;
	}

	// Token: 0x06002E21 RID: 11809 RVA: 0x002BF2DC File Offset: 0x002BE2DC
	public void ᜀ(Stream A_0, spr\u1CC8 A_1, spr\u250C A_2)
	{
		int num = 0;
		switch (num)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				IL_002F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_004F;
				default:
					goto IL_004F;
				}
				int num2;
				int num3;
				int num4;
				byte[] array;
				List<int> list;
				ushort num7;
				int num8;
				for (;;)
				{
					IL_0018:
					switch (num)
					{
					case 0:
						return;
					case 1:
					{
						if (num2 >= num3)
						{
							num = 0;
							continue;
						}
						num4 = this.ᜀ(num4, array);
						int num5 = list[num2];
						long num6 = spr\u20BF.ᜀ(num5, num7);
						A_0.Seek(num6, SeekOrigin.Begin);
						A_0.Write(array, 0, num8);
						num2++;
						num = 3;
						continue;
					}
					case 2:
						goto IL_00ED;
					case 3:
						goto IL_00ED;
					}
					goto IL_002F;
					IL_00ED:
					num = 1;
				}
				IL_004F:
				if (false)
				{
				}
				int count = this.ᜀ.Count;
				num8 = A_2.ᜁ();
				num7 = A_2.ᜍ();
				int num9 = this.ᜁ() / 4;
				int num10 = num9 - 1;
				double num11 = (double)num10 * (double)count - 109.0;
				double num12 = (double)num10 * (double)num10 - 1.0;
				num3 = (int)Math.Ceiling(num11 / num12);
				A_2.ᜁ(num3);
				array = new byte[num8];
				A_1.ᜃ(num3, this);
				this.ᜀ(num3, A_1);
				list = A_1.ᜀ();
				num2 = 0;
				num4 = 0;
				num = 2;
				goto IL_0018;
			}
			return;
		}
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x002BF440 File Offset: 0x002BE440
	private void ᜀ(int A_0, spr\u1CC8 A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				int count;
				List<int> list;
				switch (num2)
				{
				case 1:
					if (count < A_0)
					{
						num2 = 5;
						continue;
					}
					return;
				case 2:
					goto IL_00C8;
				case 3:
				{
					int num3;
					if (num3 >= A_0)
					{
						num2 = 6;
						continue;
					}
					int num4 = this.ᜁ(-3);
					list.Add(num4);
					num3++;
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						goto IL_00C8;
					}
					break;
				case 5:
				{
					int num3 = count;
					num2 = 4;
					continue;
				}
				case 6:
					return;
				case 7:
					goto IL_0062;
				}
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				list = A_1.ᜀ();
				count = list.Count;
				num2 = 1;
				continue;
				IL_00C8:
				num2 = 3;
			}
			IL_0062:
			throw new ArgumentNullException(ClipboardData.b("੭\u196fᑱ", num));
		}
		}
	}

	// Token: 0x06002E23 RID: 11811 RVA: 0x002BF564 File Offset: 0x002BE564
	private int ᜀ(int A_0, byte[] A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int count = this.ᜀ.Count;
				int num = A_1.Length;
				int num2 = 0;
				int num3 = 9;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 8;
						continue;
					case 1:
						goto IL_00E3;
					case 2:
						goto IL_00C5;
					case 3:
					{
						byte[] bytes = BitConverter.GetBytes(-1);
						num3 = 4;
						continue;
					}
					case 4:
						goto IL_00E3;
					case 5:
						goto IL_0076;
					case 6:
					{
						if (num2 >= num)
						{
							num3 = 10;
							continue;
						}
						byte[] bytes;
						Buffer.BlockCopy(bytes, 0, A_1, num2, 4);
						num2 += 4;
						num3 = 1;
						continue;
					}
					case 7:
						if (num2 < num)
						{
							num3 = 0;
							continue;
						}
						goto IL_0076;
					case 8:
						if (A_0 >= count)
						{
							num3 = 5;
							continue;
						}
						Buffer.BlockCopy(BitConverter.GetBytes(this.ᜀ[A_0]), 0, A_1, num2, 4);
						num2 += 4;
						A_0++;
						num3 = 2;
						continue;
					case 9:
						goto IL_00C5;
					case 10:
						return A_0;
					case 11:
						if (num2 < num)
						{
							num3 = 3;
							continue;
						}
						return A_0;
					}
					break;
					IL_0076:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return A_0;
					default:
						if (false)
						{
						}
						num3 = 11;
						continue;
					}
					IL_00C5:
					num3 = 7;
					continue;
					IL_00E3:
					num3 = 6;
				}
			}
			return A_0;
		}
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x002BF6E4 File Offset: 0x002BE6E4
	internal int ᜁ(int A_0)
	{
		int num3;
		for (;;)
		{
			int count = this.ᜁ.Count;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2 = count - 1;
						num3 = this.ᜁ[num2];
						this.ᜁ.RemoveAt(num2);
						this.ᜀ[num3] = A_0;
						num = 2;
						continue;
					}
					case 1:
						return num3;
					case 2:
						return num3;
					case 3:
						if (count > 0)
						{
							num = 0;
							continue;
						}
						num3 = this.ᜂ();
						this.ᜀ.Add(A_0);
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		return num3;
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x002BF7B4 File Offset: 0x002BE7B4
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
		long length = this.ᜃ.Length;
		int num = this.ᜁ();
		this.ᜃ.SetLength(length + (long)num);
		return (int)(length - (long)this.ᜄ >> (int)this.ᜂ);
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x002BF828 File Offset: 0x002BE828
	internal void ᜀ(MemoryStream A_0, int A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00F7;
				case 1:
				{
					if (A_1 <= 0)
					{
						num2 = 6;
						continue;
					}
					int count = this.ᜀ.Count;
					int num3 = (int)Math.Ceiling((double)(count * 4) / (double)A_1);
					byte[] array = new byte[A_1];
					int num4 = A_1 / 4;
					int num5 = 0;
					num2 = 4;
					continue;
				}
				case 3:
					goto IL_006A;
				case 4:
					goto IL_00BE;
				case 5:
				{
					int num3;
					int num5;
					if (num5 >= num3)
					{
						num2 = 0;
						continue;
					}
					int num4;
					int num6 = num5 * num4;
					byte[] array;
					this.ᜀ(num6, array);
					A_0.Write(array, 0, A_1);
					num5++;
					num2 = 7;
					continue;
				}
				case 6:
					goto IL_0115;
				case 7:
					goto IL_00BE;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
				IL_00BE:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num2 = 5;
					break;
				}
			}
			IL_006A:
			throw new ArgumentNullException(ClipboardData.b("᭧ṩṫ୭ᅯά", num));
			IL_00F7:
			return;
			IL_0115:
			throw new ArgumentOutOfRangeException(ClipboardData.b("᭧ཀྵཫ\u1a6dὯq❳ήɷό", num));
		}
		}
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x002BF988 File Offset: 0x002BE988
	internal long ᜆ(int A_0)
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
		return spr\u20BF.ᜀ(A_0, this.ᜂ, this.ᜄ);
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x002BF9D8 File Offset: 0x002BE9D8
	internal int ᜃ(int A_0)
	{
		int num;
		for (;;)
		{
			num = 1;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0052;
				case 1:
					if ((A_0 = this.ᜂ(A_0)) < 0)
					{
						num2 = 2;
						continue;
					}
					num++;
					num2 = 0;
					continue;
				case 2:
					return num;
				case 3:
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
						goto IL_0052;
					}
					break;
				}
				break;
				IL_0052:
				num2 = 1;
			}
		}
		return num;
	}

	// Token: 0x040026A8 RID: 9896
	private List<int> ᜀ;

	// Token: 0x040026A9 RID: 9897
	private List<int> ᜁ;

	// Token: 0x040026AA RID: 9898
	private ushort ᜂ;

	// Token: 0x040026AB RID: 9899
	private Stream ᜃ;

	// Token: 0x040026AC RID: 9900
	private int ᜄ;
}
