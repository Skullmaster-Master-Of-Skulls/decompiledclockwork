using System;
using System.Collections;
using System.IO;

// Token: 0x02000A9C RID: 2716
internal class sprᤏ : spr\u2035
{
	// Token: 0x0600550F RID: 21775 RVA: 0x00449094 File Offset: 0x00448094
	public sprᤏ(spr\u2220 A_0)
	{
		this.ᜀ = new ArrayList();
		this.ᜁ = new ArrayList();
		this.ᜂ = new ArrayList();
		this.ᜃ = A_0;
		A_0.ᜄ().Add(this);
	}

	// Token: 0x06005510 RID: 21776 RVA: 0x004490FC File Offset: 0x004480FC
	internal ArrayList ᜄ()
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

	// Token: 0x06005511 RID: 21777 RVA: 0x00449140 File Offset: 0x00448140
	internal ArrayList ᜂ()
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

	// Token: 0x06005512 RID: 21778 RVA: 0x00449184 File Offset: 0x00448184
	internal ArrayList ᜃ()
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
		return this.ᜂ;
	}

	// Token: 0x06005513 RID: 21779 RVA: 0x004491C8 File Offset: 0x004481C8
	internal sprᱫ ᜀ(int A_0)
	{
		int num;
		for (;;)
		{
			num = this.ᜄ().BinarySearch(A_0);
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0077;
					default:
						if (false)
						{
						}
						if (num < 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0079;
					}
					break;
				case 1:
					num = ~num - 1;
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 2:
					goto IL_0077;
				}
				break;
			}
		}
		IL_0077:
		IL_0079:
		return (sprᱫ)this.ᜂ[(int)this.ᜁ[num]];
	}

	// Token: 0x06005514 RID: 21780 RVA: 0x00449270 File Offset: 0x00448270
	internal sprᱫ[] ᜀ(long A_0, long A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				long num = (long)this.ᜄ().BinarySearch(A_0);
				int num2 = 2;
				for (;;)
				{
					long num3;
					long num4;
					switch (num2)
					{
					case 0:
						if (num3 < 0L)
						{
							num2 = 1;
							continue;
						}
						goto IL_0148;
					case 1:
						num3 = ~num3;
						num2 = 3;
						continue;
					case 2:
						goto IL_005B;
					case 3:
						goto IL_0148;
					case 4:
						goto IL_00F0;
					case 5:
						goto IL_00F0;
					case 6:
						if (num4 >= num3)
						{
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						arrayList.Add(this.ᜂ[(int)this.ᜁ[(int)num4]]);
						num4 += 1L;
						num2 = 5;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005B;
						default:
							if (false)
							{
							}
							num = ~num - 1L;
							num2 = 8;
							continue;
						}
						break;
					case 8:
						goto IL_0116;
					case 9:
						goto IL_0114;
					}
					break;
					IL_005B:
					if (num < 0L)
					{
						num2 = 7;
						continue;
					}
					goto IL_0116;
					IL_00F0:
					num2 = 6;
					continue;
					IL_0116:
					num3 = (long)this.ᜄ().BinarySearch(A_1);
					num2 = 0;
					continue;
					IL_0148:
					arrayList = new ArrayList();
					num4 = num;
					num2 = 4;
				}
			}
			IL_0114:
			return (sprᱫ[])arrayList.ToArray(typeof(sprᱫ));
		}
		}
	}

	// Token: 0x06005515 RID: 21781 RVA: 0x004493F0 File Offset: 0x004483F0
	internal long[] ᜁ(long A_0, long A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				long num = (long)this.ᜄ().BinarySearch(A_0);
				int num2 = 9;
				for (;;)
				{
					long num3;
					long num4;
					switch (num2)
					{
					case 0:
						num3 = ~num3;
						num2 = 6;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005B;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = ~num - 1L;
							num2 = 4;
							continue;
						}
						break;
					case 2:
						goto IL_00E8;
					case 3:
						goto IL_0104;
					case 4:
						goto IL_0106;
					case 5:
						if (num3 < 0L)
						{
							num2 = 0;
							continue;
						}
						goto IL_0138;
					case 6:
						goto IL_0138;
					case 7:
						goto IL_00E8;
					case 8:
						if (num4 > num3)
						{
							num2 = 3;
							continue;
						}
						arrayList.Add(this.ᜄ()[(int)num4]);
						num4 += 1L;
						num2 = 7;
						continue;
					case 9:
						goto IL_005B;
					}
					break;
					IL_005B:
					if (num < 0L)
					{
						num2 = 1;
						continue;
					}
					goto IL_0106;
					IL_00E8:
					num2 = 8;
					continue;
					IL_0106:
					num3 = (long)this.ᜄ().BinarySearch(A_1);
					num2 = 5;
					continue;
					IL_0138:
					arrayList = new ArrayList();
					num4 = num;
					num2 = 2;
				}
			}
			IL_0104:
			return (long[])arrayList.ToArray(typeof(long));
		}
		}
	}

	// Token: 0x06005516 RID: 21782 RVA: 0x00449560 File Offset: 0x00448560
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
		this.ᜄ().Clear();
		this.ᜂ().Clear();
		this.ᜃ().Clear();
	}

	// Token: 0x06005517 RID: 21783 RVA: 0x004495BC File Offset: 0x004485BC
	public ArrayList ᜁ()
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
		return this.ᜄ();
	}

	// Token: 0x06005518 RID: 21784 RVA: 0x00449600 File Offset: 0x00448600
	public virtual bool ᜀ(object A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprᤏ sprᤏ = A_0 as sprᤏ;
				int num = 5;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_020C;
					case 1:
						if (!this.ᜃ()[num2].Equals(sprᤏ.ᜃ()[num2]))
						{
							num = 10;
							continue;
						}
						goto IL_0268;
					case 2:
						num2 = 0;
						num = 17;
						continue;
					case 3:
						return false;
					case 4:
						if (num2 >= this.ᜃ().Count)
						{
							num = 11;
							continue;
						}
						num = 1;
						continue;
					case 5:
					{
						if (sprᤏ == null)
						{
							num = 3;
							continue;
						}
						int num3 = 0;
						num = 12;
						continue;
					}
					case 6:
						goto IL_00FD;
					case 7:
					{
						int num3;
						if (num3 >= this.ᜄ().Count)
						{
							num = 2;
							continue;
						}
						long num4 = (long)this.ᜄ()[num3];
						num = 18;
						continue;
					}
					case 8:
						return true;
					case 9:
						goto IL_00FD;
					case 10:
						return false;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0268;
						default:
						{
							if (false)
							{
							}
							int num5 = 0;
							num = 9;
							continue;
						}
						}
						break;
					case 12:
						goto IL_020C;
					case 13:
						goto IL_00D5;
					case 14:
					{
						int num5;
						int num6;
						if (!num6.Equals(sprᤏ.ᜂ()[num5]))
						{
							num = 15;
							continue;
						}
						num5++;
						num = 6;
						continue;
					}
					case 15:
						return false;
					case 16:
						goto IL_01AD;
					case 17:
						goto IL_00D5;
					case 18:
					{
						int num3;
						long num4;
						if (!num4.Equals(sprᤏ.ᜄ()[num3]))
						{
							num = 16;
							continue;
						}
						num3++;
						num = 0;
						continue;
					}
					case 19:
					{
						int num5;
						if (num5 >= this.ᜂ().Count)
						{
							num = 8;
							continue;
						}
						int num6 = (int)this.ᜂ()[num5];
						num = 14;
						continue;
					}
					}
					break;
					IL_00D5:
					num = 4;
					continue;
					IL_00FD:
					num = 19;
					continue;
					IL_020C:
					num = 7;
					continue;
					IL_0268:
					num2++;
					num = 13;
				}
			}
			return false;
			IL_01AD:
			if (true)
			{
			}
			return false;
		}
	}

	// Token: 0x06005519 RID: 21785 RVA: 0x0044988C File Offset: 0x0044888C
	public static short ᜁ(spr\u2279 A_0)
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
		return (short)(A_0.ᜃ().Length + 2);
	}

	// Token: 0x0600551A RID: 21786 RVA: 0x004498D4 File Offset: 0x004488D4
	public static short ᜂ(sprᱫ A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			short num = 1;
			IEnumerator enumerator = A_0.ᜁ().GetEnumerator();
			try
			{
				int num2 = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BA;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 1:
							goto IL_00BA;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 3;
								continue;
							}
							spr\u2279 spr_u = (spr\u2279)enumerator.Current;
							num += sprᤏ.ᜁ(spr_u);
							num2 = 4;
							continue;
						}
						case 3:
							num2 = 1;
							continue;
						}
						IL_0095:
						num2 = 2;
						break;
						goto IL_0095;
					}
				}
				IL_00BA:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00FE;
						case 1:
							disposable.Dispose();
							num2 = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0100;
						}
						break;
					}
				}
				IL_00FE:
				IL_0100:;
			}
			return num;
		}
		}
	}

	// Token: 0x0600551B RID: 21787 RVA: 0x004499F4 File Offset: 0x004489F4
	internal sprᱫ ᜅ()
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
		return (sprᱫ)this.ᜃ()[this.ᜃ().Count - 1];
	}

	// Token: 0x0600551C RID: 21788 RVA: 0x00449A4C File Offset: 0x00448A4C
	private int ᜁ(sprᱫ A_0)
	{
		int num;
		for (;;)
		{
			IL_0030:
			num = -1;
			int num2 = 0;
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num3 = 2;
					continue;
				case 1:
					goto IL_0062;
				case 2:
					if (num == -1)
					{
						if (true)
						{
						}
						num3 = 7;
						continue;
					}
					return num;
				case 3:
					num = num2;
					num3 = 1;
					continue;
				case 4:
					goto IL_00C2;
				case 5:
					if (num2 >= this.ᜃ().Count)
					{
						num3 = 0;
						continue;
					}
					num3 = 9;
					continue;
				case 6:
					goto IL_00C2;
				case 7:
					num = this.ᜃ().Add(A_0);
					num3 = 8;
					continue;
				case 8:
					return num;
				case 9:
					if (A_0.Equals(this.ᜃ()[num2]))
					{
						num3 = 3;
						continue;
					}
					goto IL_0062;
				}
				break;
				IL_0062:
				num2++;
				num3 = 6;
				continue;
				IL_00C2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				default:
					if (false)
					{
					}
					num3 = 5;
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x0600551D RID: 21789 RVA: 0x00449B70 File Offset: 0x00448B70
	public void ᜀ(long A_0, sprᱫ A_1)
	{
		int num;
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
			num = this.ᜄ().BinarySearch(A_0);
			if (num >= 0)
			{
				this.ᜂ()[num] = this.ᜁ(A_1);
				return;
			}
			break;
		}
		num = ~num - 1;
		this.ᜄ().Insert(num, A_0);
		this.ᜂ().Insert(num, this.ᜁ(A_1));
	}

	// Token: 0x0600551E RID: 21790 RVA: 0x00449C0C File Offset: 0x00448C0C
	internal void ᜀ(long A_0)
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
		this.ᜄ()[this.ᜄ().Count - 1] = A_0;
	}

	// Token: 0x0600551F RID: 21791 RVA: 0x00449C68 File Offset: 0x00448C68
	public short ᜀ(string A_0, string A_1)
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
		return (short)this.ᜄ.ᜀ(A_0, A_1);
	}

	// Token: 0x06005520 RID: 21792 RVA: 0x00449CB4 File Offset: 0x00448CB4
	public short ᜀ(sprᝊ A_0)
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
		return (short)this.ᜄ.ᜀ(A_0);
	}

	// Token: 0x06005521 RID: 21793 RVA: 0x00449CFC File Offset: 0x00448CFC
	public void ᜀ(sprᱫ A_0, long A_1)
	{
		int num = 0;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0034;
			case 2:
				if (true)
				{
				}
				num2 = this.ᜃ().Add(A_0);
				goto IL_0055;
			case 3:
				if (num2 == -1)
				{
					num = 2;
					continue;
				}
				goto IL_00A4;
			case 4:
				goto IL_00A4;
			}
			if (this.ᜆ)
			{
				num = 1;
				continue;
			}
			num2 = this.ᜀ(A_0);
			num = 3;
			continue;
			IL_0055:
			num = 4;
			continue;
			IL_00A4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0055;
			default:
				goto IL_00BA;
			}
		}
		IL_0034:
		this.ᜃ()[0] = A_0;
		this.ᜄ()[1] = A_1;
		this.ᜆ = false;
		return;
		IL_00BA:
		if (false)
		{
		}
		this.ᜂ().Add(num2);
		this.ᜄ().Add(A_1);
	}

	// Token: 0x06005522 RID: 21794 RVA: 0x00449DF0 File Offset: 0x00448DF0
	public void ᜁ(spr\u220D A_0)
	{
		switch (0)
		{
		default:
		{
			sprᜮ sprᜮ;
			for (;;)
			{
				IL_0092:
				A_0.ᜀ(this.ᜅ);
				sprᜮ = new sprᜮ(0L);
				Hashtable hashtable = new Hashtable();
				ArrayList arrayList = new ArrayList();
				short num = 0;
				MemoryStream memoryStream = new MemoryStream();
				spr\u25EA spr_u25EA = new spr\u25EA();
				int num2 = 0;
				int num3 = 9;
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
						short num4;
						BinaryWriter binaryWriter;
						switch (num3)
						{
						case 0:
							if (!hashtable.Contains(this.ᜂ()[num2]))
							{
								num3 = 11;
								continue;
							}
							goto IL_015A;
						case 1:
						{
							short num5;
							num4 += num5;
							num3 = 17;
							continue;
						}
						case 2:
							goto IL_0311;
						case 3:
							goto IL_0182;
						case 4:
							spr_u25EA.ᜀ().Add(this.ᜃ.ᜀ((long)this.ᜄ()[this.ᜄ().Count - 1]));
							sprᤏ.ᜀ(A_0.ᜅ(), sprᜮ, hashtable, arrayList, memoryStream, spr_u25EA);
							num3 = 14;
							continue;
						case 5:
						{
							if (num2 >= this.ᜂ().Count)
							{
								num3 = 22;
								continue;
							}
							short num5 = 0;
							num3 = 0;
							continue;
						}
						case 6:
							if (true)
							{
							}
							sprῖ.ᜀ(binaryWriter, 0);
							num3 = 8;
							continue;
						case 7:
							if (memoryStream.Position % 2L != 0L)
							{
								num3 = 6;
								continue;
							}
							goto IL_01EB;
						case 8:
							goto IL_01EB;
						case 9:
							goto IL_00D1;
						case 10:
							spr_u25EA.ᜀ().Add(this.ᜃ.ᜀ((long)this.ᜄ()[num2]));
							sprᤏ.ᜀ(A_0.ᜅ(), sprᜮ, hashtable, arrayList, memoryStream, spr_u25EA);
							arrayList.Clear();
							hashtable.Clear();
							num = 0;
							memoryStream = new MemoryStream();
							spr_u25EA = new spr\u25EA();
							num2--;
							num3 = 12;
							continue;
						case 11:
						{
							short num5 = sprᤏ.ᜂ((sprᱫ)this.ᜃ()[(int)this.ᜂ()[num2]]);
							num3 = 18;
							continue;
						}
						case 12:
							goto IL_0311;
						case 13:
							goto IL_00D6;
						case 14:
							goto IL_02A0;
						case 15:
							binaryWriter = new BinaryWriter(memoryStream);
							num3 = 7;
							continue;
						case 16:
						{
							short num5;
							if (num5 != 0)
							{
								num3 = 15;
								continue;
							}
							goto IL_00D6;
						}
						case 17:
							goto IL_0328;
						case 18:
							goto IL_015A;
						case 19:
							if (num < 511)
							{
								num3 = 4;
								continue;
							}
							goto IL_043D;
						case 20:
							if (num + num4 + 5 > 511)
							{
								num3 = 10;
								continue;
							}
							num3 = 16;
							continue;
						case 21:
						{
							short num5;
							if (num5 != 0)
							{
								num3 = 1;
								continue;
							}
							goto IL_0328;
						}
						case 22:
							num3 = 19;
							continue;
						}
						goto IL_0092;
						IL_00D6:
						spr_u25EA.ᜀ().Add(this.ᜃ.ᜀ((long)this.ᜄ()[num2]));
						arrayList.Add(this.ᜂ()[num2]);
						num = (short)((long)(arrayList.Count * 17) + memoryStream.Length + 1L);
						num3 = 2;
						continue;
						IL_015A:
						num4 = 17;
						num3 = 21;
						continue;
						IL_01EB:
						long position = memoryStream.Position;
						((sprᱫ)this.ᜃ()[(int)this.ᜂ()[num2]]).ᜉ(binaryWriter);
						hashtable[this.ᜂ()[num2]] = position;
						num3 = 13;
						continue;
						IL_0311:
						num2++;
						num3 = 3;
						continue;
						IL_0328:
						num3 = 20;
						continue;
					}
					}
					IL_0182:
					num3 = 5;
					continue;
					IL_00D1:
					goto IL_0182;
				}
			}
			IL_02A0:
			IL_043D:
			A_0.ᜀ(sprᜮ);
			return;
		}
		}
	}

	// Token: 0x06005523 RID: 21795 RVA: 0x0044A244 File Offset: 0x00449244
	private static void ᜀ(BinaryWriter A_0, sprᜮ A_1, Hashtable A_2, ArrayList A_3, MemoryStream A_4, spr\u25EA A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				long position = A_0.BaseStream.Position;
				A_5.ᜀ((short)A_3.Count);
				int num = A_3.Count * 17 + 4;
				if (true)
				{
				}
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						A_1.ᜀ().Add(A_5.ᜀ()[0]);
						num2 = 1;
						continue;
					case 1:
						goto IL_01A5;
					case 2:
					{
						A_5.ᜉ(A_0);
						A_0.BaseStream.Position = position + (long)num;
						A_0.Write(A_4.ToArray());
						A_0.BaseStream.Position = position + 512L;
						spr\u17F3 spr_u17F = new spr\u17F3();
						spr_u17F.ᜀ((int)(position >> 9));
						A_1.ᜁ().Add(spr_u17F);
						num2 = 7;
						continue;
					}
					case 3:
						goto IL_01B7;
					case 4:
						if (num % 2 != 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_01A7;
					case 5:
						goto IL_01C3;
					case 6:
						goto IL_01A7;
					case 7:
						if (A_1.ᜀ().Count == 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_01E0;
					case 8:
						goto IL_01B7;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C3;
						default:
							if (false)
							{
							}
							num++;
							num2 = 6;
							continue;
						}
						break;
					}
					break;
					IL_01C3:
					int num3;
					if (num3 >= A_3.Count)
					{
						num2 = 2;
						continue;
					}
					A_5.ᜂ().Add((short)(((long)A_2[A_3[num3]] + (long)num) / 2L));
					num3++;
					num2 = 3;
					continue;
					IL_01A7:
					num3 = 0;
					num2 = 8;
					continue;
					IL_01B7:
					num2 = 5;
				}
			}
			IL_01A5:
			IL_01E0:
			A_1.ᜀ().Add(A_5.ᜀ()[A_5.ᜀ().Count - 1]);
			return;
		}
	}

	// Token: 0x06005524 RID: 21796 RVA: 0x0044A458 File Offset: 0x00449458
	internal static void ᜀ(spr\u2279 A_0)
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
	}

	// Token: 0x06005525 RID: 21797 RVA: 0x0044A494 File Offset: 0x00449494
	private int ᜀ(sprᱫ A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜃ()[num].Equals(A_0))
					{
						num2 = 4;
						continue;
					}
					num++;
					goto IL_0030;
				case 1:
					return -1;
				case 2:
					if (true)
					{
					}
					if (num >= this.ᜃ().Count)
					{
						num2 = 1;
						continue;
					}
					num2 = 0;
					continue;
				case 3:
					goto IL_006C;
				case 4:
					return num;
				case 5:
					goto IL_006C;
				}
				break;
				IL_0030:
				num2 = 3;
				continue;
				IL_006C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x06005526 RID: 21798 RVA: 0x0044A558 File Offset: 0x00449558
	internal void ᜀ(spr\u220D A_0)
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
		A_0.ᜀ().BaseStream.Seek(A_0.ᜈ().\u1739, SeekOrigin.Begin);
		spr\u262D spr_u262D = new spr\u262D();
		spr_u262D.ᜉ(A_0.ᜀ());
	}

	// Token: 0x06005527 RID: 21799 RVA: 0x0044A5C4 File Offset: 0x004495C4
	public void ᜂ(spr\u220D A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0034;
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			IL_0034:
			A_0.ᜀ().BaseStream.Position = A_0.ᜈ().\u175B;
			this.ᜅ.ᜉ(A_0.ᜀ());
			this.ᜄ.ᜀ(A_0);
			this.ᜀ();
			A_0.ᜀ().BaseStream.Seek(A_0.ᜈ().\u1733, SeekOrigin.Begin);
			sprᜮ sprᜮ = new sprᜮ(A_0.ᜈ().\u1734);
			sprᜮ.ᜉ(A_0.ᜀ());
			long num = 0L;
			IEnumerator enumerator = sprᜮ.ᜁ().GetEnumerator();
			try
			{
				int num2 = 3;
				for (;;)
				{
					long num3;
					int num4;
					int num5;
					Hashtable hashtable;
					switch (num2)
					{
					case 0:
					{
						A_0.ᜇ().BaseStream.Position = num3;
						sprᱫ sprᱫ = new sprᱫ();
						sprᱫ.ᜉ(A_0.ᜇ());
						num4 = this.ᜀ(sprᱫ);
						num2 = 7;
						continue;
					}
					case 1:
					{
						spr\u25EA spr_u25EA;
						if (num5 >= spr_u25EA.ᜀ().Count - 1)
						{
							num2 = 4;
							continue;
						}
						try
						{
							this.ᜄ().Add(this.ᜃ.ᜁ((long)spr_u25EA.ᜀ()[num5]));
							goto IL_01EB;
						}
						catch (ArgumentException)
						{
						}
						goto IL_0178;
						IL_01EB:
						long num6;
						num3 = num6 + (long)((short)spr_u25EA.ᜂ()[num5] * 2);
						num2 = 6;
						continue;
					}
					case 2:
					{
						sprᱫ sprᱫ;
						num4 = this.ᜃ().Add(sprᱫ);
						num2 = 13;
						continue;
					}
					case 4:
					{
						spr\u25EA spr_u25EA;
						num = (long)spr_u25EA.ᜀ()[spr_u25EA.ᜀ().Count - 1];
						num2 = 9;
						continue;
					}
					case 5:
						goto IL_0115;
					case 6:
						if (!hashtable.ContainsKey(num3))
						{
							num2 = 0;
							continue;
						}
						this.ᜂ().Add(hashtable[num3]);
						num2 = 8;
						continue;
					case 7:
						if (num4 == -1)
						{
							num2 = 2;
							continue;
						}
						goto IL_01B5;
					case 8:
						goto IL_0178;
					case 10:
						num2 = 14;
						continue;
					case 11:
						goto IL_0178;
					case 12:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 10;
							continue;
						}
						spr\u17F3 spr_u17F = (spr\u17F3)enumerator.Current;
						long num6 = (A_0.ᜇ().BaseStream.Position = (long)(spr_u17F.ᜀ() * 512));
						spr\u25EA spr_u25EA = new spr\u25EA();
						spr_u25EA.ᜉ(A_0.ᜇ());
						hashtable = new Hashtable();
						num5 = 0;
						num2 = 5;
						continue;
					}
					case 13:
						goto IL_01B5;
					case 14:
						goto IL_0368;
					case 15:
						goto IL_0115;
					}
					goto IL_0110;
					IL_0115:
					num2 = 1;
					continue;
					IL_0178:
					num5++;
					num2 = 15;
					continue;
					IL_018C:
					num2 = 12;
					continue;
					IL_0110:
					goto IL_018C;
					IL_01B5:
					hashtable.Add(num3, num4);
					this.ᜂ().Add(num4);
					num2 = 11;
				}
				IL_0368:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_03B0;
						case 1:
							if (disposable != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_03B2;
						case 2:
							disposable.Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				IL_03B0:
				IL_03B2:
				if (true)
				{
				}
			}
			this.ᜄ().Add(this.ᜃ.ᜁ(num));
			return;
		}
		}
	}

	// Token: 0x04003CED RID: 15597
	private readonly ArrayList ᜀ;

	// Token: 0x04003CEE RID: 15598
	private readonly ArrayList ᜁ;

	// Token: 0x04003CEF RID: 15599
	private readonly ArrayList ᜂ;

	// Token: 0x04003CF0 RID: 15600
	private readonly spr\u2220 ᜃ;

	// Token: 0x04003CF1 RID: 15601
	internal spr\u2348 ᜄ = new spr\u2348();

	// Token: 0x04003CF2 RID: 15602
	private spr\u21B8 ᜅ = new spr\u21B8();

	// Token: 0x04003CF3 RID: 15603
	internal bool ᜆ = true;
}
