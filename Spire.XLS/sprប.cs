using System;
using System.Collections.Generic;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200040F RID: 1039
internal class sprប
{
	// Token: 0x06003E74 RID: 15988 RVA: 0x0022A1D4 File Offset: 0x002291D4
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

	// Token: 0x06003E75 RID: 15989 RVA: 0x0022A21C File Offset: 0x0022921C
	public sprប(Stream A_0, ushort A_1, int A_2)
	{
		this.ᜀ = new List<int>();
		this.ᜁ = new List<int>();
		base..ctor();
		this.ᜃ = A_0;
		this.ᜂ = A_1;
		this.ᜄ = A_2;
	}

	// Token: 0x06003E76 RID: 15990 RVA: 0x0022A25C File Offset: 0x0022925C
	public sprប(Stream A_0, ushort A_1, Stream A_2, int A_3)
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

	// Token: 0x06003E77 RID: 15991 RVA: 0x0022A2D0 File Offset: 0x002292D0
	public sprប(spr\u2604 A_0, Stream A_1, spr\u23D5 A_2, spr\u19E8 A_3)
	{
		int num = 13;
		this.ᜀ = new List<int>();
		this.ᜁ = new List<int>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("╂ⱄ⭆ⱈ", num));
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("あㅄ㕆ⱈ⩊⁌", num));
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

	// Token: 0x06003E78 RID: 15992 RVA: 0x0022A3CC File Offset: 0x002293CC
	public byte[] ᜀ(Stream A_0, int A_1, spr\u2604 A_2)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				byte[] array;
				List<int> list;
				int num4;
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 >= 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_0228;
				}
				case 1:
					return array;
				case 2:
					goto IL_00CD;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E6;
					default:
						if (false)
						{
						}
						goto IL_0185;
					}
					break;
				case 5:
					if (A_2 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 14;
					continue;
				case 6:
				{
					if (true)
					{
					}
					int count = list.Count;
					array = new byte[count << (int)this.ᜂ];
					num4 = 1 << (int)this.ᜂ;
					num5 = 0;
					num6 = 0;
					num2 = 3;
					continue;
				}
				case 7:
					goto IL_01E4;
				case 8:
					num2 = 15;
					continue;
				case 9:
					goto IL_015E;
				case 10:
					goto IL_0185;
				case 11:
					goto IL_0080;
				case 12:
				{
					int count;
					if (num5 >= count)
					{
						num2 = 1;
						continue;
					}
					goto IL_01E6;
				}
				case 13:
				{
					int num3;
					if (num3 == -2)
					{
						num2 = 6;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 14:
				{
					if (A_1 < 0)
					{
						num2 = 7;
						continue;
					}
					list = new List<int>();
					A_2.ᜅ();
					int num3 = A_1;
					num2 = 16;
					continue;
				}
				case 15:
				{
					int num3;
					if (num3 >= this.ᜀ.Count)
					{
						num2 = 2;
						continue;
					}
					list.Add(num3);
					num3 = this.ᜀ[num3];
					num2 = 17;
					continue;
				}
				case 16:
					goto IL_0163;
				case 17:
					goto IL_0163;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 5;
				continue;
				IL_0163:
				num2 = 13;
				continue;
				IL_0185:
				num2 = 12;
				continue;
				IL_01E6:
				long num7 = this.ᜆ(list[num5]);
				A_0.Position = num7;
				A_0.Read(array, num6, num4);
				num5++;
				num6 += num4;
				num2 = 10;
			}
			IL_0080:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇㹉㹋⭍ㅏ㽑", num));
			IL_00CD:
			goto IL_0228;
			IL_015E:
			throw new ArgumentNullException(RecordTableEnumerator.b("⹇⍉⁋⭍", num));
			IL_01E4:
			return null;
			IL_0228:
			throw new ApplicationException();
		}
		}
	}

	// Token: 0x06003E79 RID: 15993 RVA: 0x0022A648 File Offset: 0x00229648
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

	// Token: 0x06003E7A RID: 15994 RVA: 0x0022A690 File Offset: 0x00229690
	internal void ᜅ(int A_0)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			int num = this.ᜀ[A_0];
			this.ᜀ[A_0] = -2;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0063;
				case 1:
					goto IL_0063;
				case 2:
					if (num == -2)
					{
						num2 = 3;
						continue;
					}
					A_0 = num;
					num = this.ᜀ[A_0];
					this.ᜀ[A_0] = -1;
					this.ᜁ.Add(A_0);
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 3:
					return;
				}
				break;
				IL_0063:
				num2 = 2;
			}
		}
	}

	// Token: 0x06003E7B RID: 15995 RVA: 0x0022A758 File Offset: 0x00229758
	internal int ᜀ(int A_0, int A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0036;
		}
		if (false)
		{
		}
		if (A_1 <= 0)
		{
			if (true)
			{
			}
			return A_0;
		}
		IL_0036:
		int count = this.ᜁ.Count;
		int num = Math.Min(A_1, count);
		int num2 = A_1 - num;
		int num3 = this.ᜀ(ref A_0, num);
		num3 = this.ᜁ(ref A_0, num2);
		this.ᜀ[A_0] = -2;
		return num3;
	}

	// Token: 0x06003E7C RID: 15996 RVA: 0x0022A7D8 File Offset: 0x002297D8
	internal void ᜄ(int A_0)
	{
		int num = 8;
		for (;;)
		{
			int count = this.ᜀ.Count;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0 != count - 1)
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003D;
					default:
						goto IL_00D2;
					}
					break;
				case 1:
					goto IL_003D;
				case 2:
					goto IL_0069;
				case 3:
					if (A_0 >= count)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				case 4:
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 5:
					goto IL_00A0;
				}
				break;
				IL_003D:
				if (A_0 < 0)
				{
					goto IL_006B;
				}
				num2 = 4;
			}
		}
		IL_0069:
		this.ᜀ[A_0] = -1;
		this.ᜁ.Add(A_0);
		return;
		IL_006B:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䴽┿⅁ぃ⥅㩇", num));
		IL_00A0:
		goto IL_006B;
		IL_00D2:
		if (false)
		{
		}
		this.ᜀ.RemoveAt(A_0);
		this.ᜀ();
	}

	// Token: 0x06003E7D RID: 15997 RVA: 0x0022A8D0 File Offset: 0x002298D0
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

	// Token: 0x06003E7E RID: 15998 RVA: 0x0022A934 File Offset: 0x00229934
	private int ᜁ(ref int A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0095:
			this.ᜀ.Add(A_0 + 1);
			num = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0056;
		}
		int num2;
		int num4;
		for (;;)
		{
			IL_0028:
			int num3;
			switch (num)
			{
			case 0:
				this.ᜀ[num2] = A_0;
				num = 6;
				continue;
			case 1:
				if (num2 >= 0)
				{
					num = 0;
					continue;
				}
				goto IL_007E;
			case 2:
				if (num3 >= A_1)
				{
					num = 7;
					continue;
				}
				goto IL_0095;
			case 3:
				goto IL_00D8;
			case 4:
				if (num4 < 0)
				{
					num = 5;
					continue;
				}
				goto IL_00F4;
			case 5:
				num4 = A_0;
				if (true)
				{
				}
				num = 9;
				continue;
			case 6:
				goto IL_007E;
			case 7:
				goto IL_00F2;
			case 8:
				goto IL_00D8;
			case 9:
				goto IL_00F4;
			}
			goto IL_0056;
			IL_007E:
			num2 = A_0;
			num3++;
			A_0++;
			num = 3;
			continue;
			IL_00D8:
			num = 2;
			continue;
			IL_00F4:
			num3 = 0;
			num = 8;
		}
		IL_00F2:
		A_0--;
		this.ᜀ[A_0] = -2;
		return num4;
		IL_0056:
		num4 = A_0;
		num2 = A_0;
		A_0 = this.ᜀ(A_1);
		num = 4;
		goto IL_0028;
	}

	// Token: 0x06003E7F RID: 15999 RVA: 0x0022AA78 File Offset: 0x00229A78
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

	// Token: 0x06003E80 RID: 16000 RVA: 0x0022AAEC File Offset: 0x00229AEC
	private int ᜀ(ref int A_0, int A_1)
	{
		int num;
		for (;;)
		{
			for (;;)
			{
				num = A_0;
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						goto IL_0037;
					case 1:
						if (num2 >= A_1)
						{
							if (true)
							{
							}
							num3 = 6;
							continue;
						}
						num4 = this.ᜁ[num2];
						num3 = 7;
						continue;
					case 2:
						goto IL_0094;
					case 3:
						goto IL_0094;
					case 4:
						goto IL_0037;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							this.ᜀ[A_0] = num4;
							num3 = 4;
							continue;
						}
						break;
					case 6:
						goto IL_00C0;
					case 7:
						if (A_0 >= 0)
						{
							num3 = 5;
							continue;
						}
						num = num4;
						num3 = 0;
						continue;
					}
					break;
					IL_0037:
					A_0 = num4;
					num2++;
					num3 = 2;
					continue;
					IL_0094:
					num3 = 1;
				}
			}
		}
		IL_00C0:
		this.ᜁ.RemoveRange(0, A_1);
		return num;
	}

	// Token: 0x06003E81 RID: 16001 RVA: 0x0022ABE8 File Offset: 0x00229BE8
	public void ᜀ(Stream A_0, spr\u23D5 A_1, spr\u19E8 A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				if (true)
				{
				}
				for (;;)
				{
					int count = this.ᜀ.Count;
					int num = A_2.ᜁ();
					ushort num2 = A_2.ᜍ();
					int num3 = this.ᜁ() / 4;
					int num4 = num3 - 1;
					double num5 = (double)num4 * (double)count - 109.0;
					double num6 = (double)num4 * (double)num4 - 1.0;
					int num7 = (int)Math.Ceiling(num5 / num6);
					A_2.ᜁ(num7);
					byte[] array = new byte[num];
					A_1.ᜃ(num7, this);
					this.ᜀ(num7, A_1);
					List<int> list = A_1.ᜀ();
					int num8 = 0;
					int num9 = 0;
					int num10 = 0;
					for (;;)
					{
						switch (num10)
						{
						case 0:
							goto IL_00C7;
						case 1:
							goto IL_00C7;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_000E;
							default:
							{
								if (false)
								{
								}
								if (num8 >= num7)
								{
									num10 = 3;
									continue;
								}
								num9 = this.ᜀ(num9, array);
								int num11 = list[num8];
								long num12 = spr\u2604.ᜀ(num11, num2);
								A_0.Seek(num12, SeekOrigin.Begin);
								A_0.Write(array, 0, num);
								num8++;
								num10 = 1;
								continue;
							}
							}
							break;
						case 3:
							return;
						}
						break;
						IL_00C7:
						num10 = 2;
					}
				}
			}
			return;
		}
	}

	// Token: 0x06003E82 RID: 16002 RVA: 0x0022AD50 File Offset: 0x00229D50
	private void ᜀ(int A_0, spr\u23D5 A_1)
	{
		int num = 15;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					int count;
					List<int> list;
					switch (num2)
					{
					case 0:
					{
						int num3 = count;
						num2 = 5;
						continue;
					}
					case 1:
						return;
					case 2:
						goto IL_00A2;
					case 3:
						if (count < A_0)
						{
							num2 = 0;
							continue;
						}
						return;
					case 5:
						goto IL_00A2;
					case 6:
						goto IL_0058;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
						{
							if (false)
							{
							}
							int num3;
							if (num3 >= A_0)
							{
								num2 = 1;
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
						}
						break;
					}
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					list = A_1.ᜀ();
					count = list.Count;
					num2 = 3;
					continue;
					IL_00A2:
					num2 = 7;
				}
				break;
			}
			}
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("⅄⹆⽈", num));
	}

	// Token: 0x06003E83 RID: 16003 RVA: 0x0022AE74 File Offset: 0x00229E74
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
				int num3 = 7;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num2 >= num)
						{
							num3 = 3;
							continue;
						}
						byte[] bytes;
						Buffer.BlockCopy(bytes, 0, A_1, num2, 4);
						num2 += 4;
						num3 = 6;
						continue;
					}
					case 1:
						goto IL_009C;
					case 2:
						if (num2 < num)
						{
							num3 = 8;
							continue;
						}
						goto IL_0076;
					case 3:
						goto IL_0150;
					case 4:
						goto IL_00BA;
					case 5:
						goto IL_0076;
					case 6:
						IL_0123:
						goto IL_00BA;
					case 7:
						goto IL_009C;
					case 8:
						num3 = 11;
						continue;
					case 9:
						if (num2 < num)
						{
							num3 = 10;
							continue;
						}
						goto IL_0150;
					case 10:
					{
						byte[] bytes = BitConverter.GetBytes(-1);
						num3 = 4;
						continue;
					}
					case 11:
						if (A_0 >= count)
						{
							num3 = 5;
							continue;
						}
						Buffer.BlockCopy(BitConverter.GetBytes(this.ᜀ[A_0]), 0, A_1, num2, 4);
						num2 += 4;
						A_0++;
						num3 = 1;
						continue;
					}
					break;
					IL_0076:
					if (true)
					{
					}
					num3 = 9;
					continue;
					IL_009C:
					num3 = 2;
					continue;
					IL_00BA:
					num3 = 0;
					continue;
					IL_0150:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0123;
					default:
						goto IL_0166;
					}
				}
			}
			IL_0166:
			if (false)
			{
			}
			return A_0;
		}
	}

	// Token: 0x06003E84 RID: 16004 RVA: 0x0022AFF0 File Offset: 0x00229FF0
	internal int ᜁ(int A_0)
	{
		int num2;
		for (;;)
		{
			int count = this.ᜁ.Count;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return num2;
				case 1:
					return num2;
				case 2:
				{
					int num3 = count - 1;
					num2 = this.ᜁ[num3];
					this.ᜁ.RemoveAt(num3);
					this.ᜀ[num2] = A_0;
					num = 0;
					continue;
				}
				case 3:
					if (true)
					{
					}
					if (count > 0)
					{
						num = 2;
						continue;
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
						num2 = this.ᜂ();
						this.ᜀ.Add(A_0);
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		return num2;
	}

	// Token: 0x06003E85 RID: 16005 RVA: 0x0022B0C0 File Offset: 0x0022A0C0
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

	// Token: 0x06003E86 RID: 16006 RVA: 0x0022B134 File Offset: 0x0022A134
	internal void ᜀ(MemoryStream A_0, int A_1)
	{
		int num = 10;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0115;
					case 1:
						goto IL_00D1;
					case 2:
						goto IL_0060;
					case 4:
						goto IL_00B4;
					case 5:
						goto IL_00B4;
					case 6:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 1;
							continue;
						}
						int num6;
						int num5 = num3 * num6;
						byte[] array;
						this.ᜀ(num5, array);
						A_0.Write(array, 0, A_1);
						num3++;
						num2 = 5;
						continue;
					}
					case 7:
					{
						if (A_1 <= 0)
						{
							num2 = 0;
							continue;
						}
						int count = this.ᜀ.Count;
						int num4 = (int)Math.Ceiling((double)(count * 4) / (double)A_1);
						byte[] array = new byte[A_1];
						int num6 = A_1 / 4;
						int num3 = 0;
						num2 = 4;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 7;
					continue;
					IL_00B4:
					num2 = 6;
				}
				IL_00D1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00E7;
				}
				break;
			}
			}
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("㌿㙁㙃⍅⥇❉", num));
		IL_00E7:
		if (false)
		{
		}
		return;
		IL_0115:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㌿❁❃㉅❇㡉Ὃ❍⩏㝑", num));
	}

	// Token: 0x06003E87 RID: 16007 RVA: 0x0022B294 File Offset: 0x0022A294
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
		return spr\u2604.ᜀ(A_0, this.ᜂ, this.ᜄ);
	}

	// Token: 0x06003E88 RID: 16008 RVA: 0x0022B2E4 File Offset: 0x0022A2E4
	internal int ᜃ(int A_0)
	{
		int num;
		for (;;)
		{
			IL_0034:
			if (true)
			{
			}
			num = 1;
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return num;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						goto IL_0052;
					case 2:
						if ((A_0 = this.ᜂ(A_0)) < 0)
						{
							num2 = 0;
							continue;
						}
						num++;
						num2 = 3;
						continue;
					case 3:
						goto IL_0052;
					}
					goto IL_0034;
					IL_0052:
					num2 = 2;
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x04001AC0 RID: 6848
	private List<int> ᜀ;

	// Token: 0x04001AC1 RID: 6849
	private List<int> ᜁ;

	// Token: 0x04001AC2 RID: 6850
	private ushort ᜂ;

	// Token: 0x04001AC3 RID: 6851
	private Stream ᜃ;

	// Token: 0x04001AC4 RID: 6852
	private int ᜄ;
}
