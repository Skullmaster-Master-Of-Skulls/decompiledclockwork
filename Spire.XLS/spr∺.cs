using System;
using System.Collections.Generic;
using System.Text;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020002A6 RID: 678
internal class spr\u223A : IComparable, ICloneable
{
	// Token: 0x060028E6 RID: 10470 RVA: 0x00172664 File Offset: 0x00171664
	public spr\u223A()
	{
	}

	// Token: 0x060028E7 RID: 10471 RVA: 0x00172690 File Offset: 0x00171690
	public spr\u223A(int A_0)
		: this()
	{
		this.ᜇ = A_0;
	}

	// Token: 0x060028E8 RID: 10472 RVA: 0x001726AC File Offset: 0x001716AC
	public static string ᜀ(spr\u223A A_0)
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
		return A_0.ᜏ();
	}

	// Token: 0x060028E9 RID: 10473 RVA: 0x001726F0 File Offset: 0x001716F0
	public static spr\u223A ᜀ(string A_0)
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
		spr\u223A spr_u223A = new spr\u223A();
		spr_u223A.ᜁ(A_0);
		return spr_u223A;
	}

	// Token: 0x060028EA RID: 10474 RVA: 0x0017273C File Offset: 0x0017173C
	internal string ᜂ()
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
		return this.ᜋ;
	}

	// Token: 0x060028EB RID: 10475 RVA: 0x00172780 File Offset: 0x00171780
	internal void ᜂ(string A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x060028EC RID: 10476 RVA: 0x001727C4 File Offset: 0x001717C4
	public string ᜏ()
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
		return this.ᜆ;
	}

	// Token: 0x060028ED RID: 10477 RVA: 0x00172808 File Offset: 0x00171808
	public void ᜁ(string A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x060028EE RID: 10478 RVA: 0x0017284C File Offset: 0x0017184C
	public SortedList<int, int> ᜇ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0050:
			this.ᜅ = new SortedList<int, int>();
			num = 2;
			break;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0050;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				goto IL_006F;
			}
			if (this.ᜅ != null)
			{
				break;
			}
			num = 0;
		}
		IL_006F:
		return this.ᜅ;
	}

	// Token: 0x060028EF RID: 10479 RVA: 0x001728D0 File Offset: 0x001718D0
	internal SortedList<int, int> ᜊ()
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
		return this.ᜅ;
	}

	// Token: 0x060028F0 RID: 10480 RVA: 0x00172914 File Offset: 0x00171914
	public int ᜄ()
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
		return this.ᜇ;
	}

	// Token: 0x060028F1 RID: 10481 RVA: 0x00172958 File Offset: 0x00171958
	public void ᜁ(int A_0)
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
		this.ᜇ = A_0;
	}

	// Token: 0x060028F2 RID: 10482 RVA: 0x0017299C File Offset: 0x0017199C
	public int ᜆ()
	{
		if (true)
		{
		}
		if (this.ᜅ == null)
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
				return 0;
			}
		}
		return this.ᜅ.Count;
	}

	// Token: 0x060028F3 RID: 10483 RVA: 0x001729F0 File Offset: 0x001719F0
	public void ᜀ(int A_0, int A_1, int A_2)
	{
		int num = 17;
		for (;;)
		{
			this.ᜉ = true;
			this.ᜁ();
			int num2 = 20;
			for (;;)
			{
				int num4;
				int num5;
				int num6;
				int num7;
				switch (num2)
				{
				case 0:
					if (A_0 >= this.ᜆ.Length)
					{
						num2 = 10;
						continue;
					}
					num2 = 8;
					continue;
				case 1:
				{
					int num3 = this.ᜅ[num4];
					num2 = 13;
					continue;
				}
				case 2:
					num2 = 18;
					continue;
				case 3:
					num5 = this.ᜇ;
					goto IL_00F1;
				case 4:
					if (A_0 > A_1)
					{
						num2 = 7;
						continue;
					}
					goto IL_0294;
				case 5:
					num2 = 0;
					continue;
				case 6:
					num2 = 3;
					continue;
				case 7:
					goto IL_028F;
				case 8:
					if (A_1 >= 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_0235;
				case 9:
					if (A_1 < this.ᜆ.Length - 1)
					{
						num2 = 2;
						continue;
					}
					return;
				case 10:
					goto IL_0270;
				case 11:
					goto IL_01A9;
				case 12:
					num5 = this.ᜅ[num6];
					goto IL_00F1;
				case 13:
					goto IL_016D;
				case 14:
					if (num6 < 0)
					{
						num2 = 6;
						continue;
					}
					num2 = 12;
					continue;
				case 15:
					goto IL_01E9;
				case 16:
					if (num4 >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_016D;
				case 17:
					this.ᜅ[A_1 + 1] = num7;
					num2 = 11;
					continue;
				case 18:
					if (!this.ᜅ.ContainsKey(A_1 + 1))
					{
						num2 = 17;
						continue;
					}
					return;
				case 19:
					if (A_1 >= this.ᜆ.Length)
					{
						num2 = 15;
						continue;
					}
					num2 = 4;
					continue;
				case 20:
					if (A_0 >= 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_0159;
				case 21:
					num2 = 19;
					continue;
				}
				break;
				IL_00F1:
				num7 = num5;
				this.ᜃ(num4, num6);
				this.ᜅ[A_0] = A_2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0294:
					num4 = this.ᜀ(A_0);
					num6 = this.ᜀ(A_1);
					num2 = 16;
					continue;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 9;
					continue;
				}
				IL_016D:
				num2 = 14;
			}
		}
		IL_0159:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⹆ᩈ㽊ⱌ㵎═\u0352㩔\u2456", num));
		IL_01A9:
		return;
		IL_01E9:
		IL_0235:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⹆\u0c48╊⥌\u1f4e㹐⁒", num));
		IL_0270:
		goto IL_0159;
		IL_028F:
		throw new ArgumentException(RecordTableEnumerator.b("⹆ᩈ㽊ⱌ㵎═\u0352㩔\u2456祘㡚㱜ㅞའ\u0c62ᅤ䝦୨\u0e6a䵬\u036eၰŲቴቶ\u0b78孺ॼ\u177e\ue080\ued82ꖄ\uee86첈\ue58a\ue98c\udf8eﺐ\ue092뮔", num));
	}

	// Token: 0x060028F4 RID: 10484 RVA: 0x00172CC4 File Offset: 0x00171CC4
	public int ᜆ(int A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				int num2;
				return num2;
			}
			case 1:
			{
				int num3;
				if (num3 >= 0)
				{
					num = 2;
					continue;
				}
				int num2;
				return num2;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					int num2;
					return num2;
				}
				default:
				{
					if (false)
					{
					}
					int num3;
					int num2 = this.ᜅ[num3];
					num = 0;
					continue;
				}
				}
				break;
			case 3:
				goto IL_0046;
			}
			if (this.ᜅ == null)
			{
				if (true)
				{
				}
				num = 3;
			}
			else
			{
				int num2 = this.ᜇ;
				int num3 = this.ᜀ(A_0);
				num = 1;
			}
		}
		IL_0046:
		return this.ᜇ;
	}

	// Token: 0x060028F5 RID: 10485 RVA: 0x00172D7C File Offset: 0x00171D7C
	public int ᜃ(int A_0)
	{
		int num = 2;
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
			if (this.ᜅ == null)
			{
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷猹刻娽┿㩁", num));
			}
			break;
		}
		spr\u223A.ᜀ(this.ᜅ.Count, A_0);
		return this.ᜅ.Values[A_0];
	}

	// Token: 0x060028F6 RID: 10486 RVA: 0x00172E00 File Offset: 0x00171E00
	public int ᜄ(int A_0)
	{
		int num = 12;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_009A;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008B:
				if (A_0 >= 0)
				{
					goto IL_009C;
				}
				num2 = 3;
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				if (this.ᜅ.Count <= A_0)
				{
					goto IL_006F;
				}
				num2 = 0;
				break;
			}
		}
		IL_006F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁\u0d43⡅ⱇ⽉㑋", num));
		IL_009A:
		goto IL_006F;
		IL_009C:
		return this.ᜅ.Keys[A_0];
	}

	// Token: 0x060028F7 RID: 10487 RVA: 0x00172EBC File Offset: 0x00171EBC
	public void ᜂ(int A_0, int A_1)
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
		this.ᜁ();
		int num = this.ᜅ.Keys[A_0];
		this.ᜅ[num] = A_1;
	}

	// Token: 0x060028F8 RID: 10488 RVA: 0x00172F1C File Offset: 0x00171F1C
	public void ᜉ()
	{
		for (;;)
		{
			IL_0000:
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						this.ᜅ.Clear();
						if (true)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					return;
				}
				if (this.ᜅ == null)
				{
					return;
				}
				num = 0;
			}
		}
	}

	// Token: 0x060028F9 RID: 10489 RVA: 0x00172F9C File Offset: 0x00171F9C
	public int ᜁ(object A_0)
	{
		spr\u223A spr_u223A;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			for (;;)
			{
				int num = 0;
				spr_u223A = A_0 as spr\u223A;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = string.CompareOrdinal(spr_u223A.ᜆ, this.ᜆ);
						num2 = 7;
						continue;
					case 1:
						if (this.ᜆ() == 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_00C0;
					case 2:
						if (spr_u223A != null)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						return num;
					case 3:
						return 0;
					case 4:
						num2 = 1;
						continue;
					case 5:
						if (spr_u223A.ᜆ() == 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_00C0;
					case 6:
						num2 = 5;
						continue;
					case 7:
						if (num == 0)
						{
							num2 = 4;
							continue;
						}
						return num;
					}
					break;
				}
			}
			return 0;
		}
		IL_00C0:
		this.ᜈ();
		spr_u223A.ᜈ();
		return spr\u223A.ᜀ(this.ᜅ, spr_u223A.ᜅ);
	}

	// Token: 0x060028FA RID: 10490 RVA: 0x001730AC File Offset: 0x001720AC
	public static int ᜀ(SortedList<int, int> A_0, SortedList<int, int> A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			int num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0145;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return 1;
					default:
					{
						if (false)
						{
						}
						if (num2 != 0)
						{
							num = 5;
							continue;
						}
						int num3;
						num3++;
						num = 4;
						continue;
					}
					}
					break;
				case 2:
					num = 13;
					continue;
				case 3:
					return -1;
				case 4:
					goto IL_0145;
				case 5:
					return num2;
				case 7:
					return 0;
				case 8:
				{
					if (num2 != 0)
					{
						num = 12;
						continue;
					}
					int num3;
					IList<int> values;
					IList<int> values2;
					num2 = values[num3] - values2[num3];
					num = 1;
					continue;
				}
				case 9:
				{
					if (A_1 == null)
					{
						num = 14;
						continue;
					}
					int num4 = Math.Min(A_0.Count, A_1.Count);
					IList<int> keys = A_0.Keys;
					IList<int> keys2 = A_1.Keys;
					IList<int> values = A_0.Values;
					IList<int> values2 = A_1.Values;
					int num3 = 0;
					num = 0;
					continue;
				}
				case 10:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num = 11;
						continue;
					}
					IList<int> keys;
					IList<int> keys2;
					num2 = keys[num3] - keys2[num3];
					num = 8;
					continue;
				}
				case 11:
					goto IL_0162;
				case 12:
					return num2;
				case 13:
					if (A_1 == null)
					{
						num = 7;
						continue;
					}
					goto IL_0102;
				case 14:
					return 1;
				case 15:
					if (A_0 == null)
					{
						num = 3;
						continue;
					}
					num = 9;
					continue;
				}
				if (A_0 == null)
				{
					num = 2;
					continue;
				}
				IL_0102:
				num = 15;
				continue;
				IL_0145:
				num = 10;
			}
			return num2;
			IL_0162:
			if (true)
			{
			}
			return A_0.Count - A_1.Count;
		}
		}
	}

	// Token: 0x060028FB RID: 10491 RVA: 0x001732B0 File Offset: 0x001722B0
	private void ᜁ()
	{
		for (;;)
		{
			IL_0000:
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						this.ᜅ = new SortedList<int, int>();
						num = 0;
						continue;
					}
					break;
				}
				if (this.ᜅ != null)
				{
					return;
				}
				num = 1;
			}
		}
	}

	// Token: 0x060028FC RID: 10492 RVA: 0x00173330 File Offset: 0x00172330
	private int ᜀ(int A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = this.ᜆ() - 1;
				int num3 = 6;
				for (;;)
				{
					int num5;
					IList<int> keys;
					int num6;
					switch (num3)
					{
					case 0:
					{
						int num4;
						return num4;
					}
					case 1:
						return num5;
					case 2:
						goto IL_00BE;
					case 3:
						if (num5 == A_0)
						{
							num3 = 4;
							continue;
						}
						num3 = 8;
						continue;
					case 4:
						return num5;
					case 5:
						goto IL_00BE;
					case 6:
						if (num2 >= 0)
						{
							keys = this.ᜅ.Keys;
							num3 = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009B;
						default:
							if (false)
							{
							}
							num3 = 7;
							continue;
						}
						break;
					case 7:
						return -1;
					case 8:
						if (num5 < A_0)
						{
							num3 = 9;
							continue;
						}
						num2 = Math.Max(num, num6);
						num3 = 2;
						continue;
					case 9:
						if (true)
						{
						}
						num = Math.Min(num2, num6);
						num3 = 12;
						continue;
					case 10:
						if (num >= num2 - 1)
						{
							num3 = 13;
							continue;
						}
						goto IL_009B;
					case 11:
					{
						int num4;
						if (num4 <= A_0)
						{
							num3 = 0;
							continue;
						}
						num3 = 14;
						continue;
					}
					case 12:
						goto IL_00BE;
					case 13:
					{
						int num4 = keys[num2];
						num3 = 11;
						continue;
					}
					case 14:
						if (num5 <= A_0)
						{
							num3 = 1;
							continue;
						}
						return -1;
					}
					break;
					IL_009B:
					num3 = 3;
					continue;
					IL_00BE:
					num6 = (num + num2) / 2;
					num5 = keys[num6];
					num3 = 10;
				}
			}
			return -1;
		}
	}

	// Token: 0x060028FD RID: 10493 RVA: 0x00173500 File Offset: 0x00172500
	internal void ᜃ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int count = this.ᜅ.Count;
				int num = 7;
				for (;;)
				{
					int num2;
					IList<int> keys;
					int num3;
					int num4;
					int num5;
					int num6;
					int num7;
					switch (num)
					{
					case 0:
						goto IL_016C;
					case 1:
						goto IL_016C;
					case 2:
						goto IL_01BA;
					case 3:
						if (A_1 != -1)
						{
							num = 13;
							continue;
						}
						num = 16;
						continue;
					case 4:
						num = 12;
						continue;
					case 5:
					{
						int[] array;
						num2 = Array.BinarySearch<int>(array, A_1);
						goto IL_013F;
					}
					case 6:
						goto IL_009E;
					case 7:
						if (count != 0)
						{
							keys = this.ᜅ.Keys;
							int[] array = new int[count];
							keys.CopyTo(array, 0);
							num = 10;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A3;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						break;
					case 8:
						return;
					case 9:
						if (num3 == A_0)
						{
							num = 15;
							continue;
						}
						goto IL_01BA;
					case 10:
						if (A_0 != -1)
						{
							num = 4;
							continue;
						}
						num = 14;
						continue;
					case 11:
						if (num4 > num5)
						{
							num = 8;
							continue;
						}
						this.ᜅ.RemoveAt(num6);
						num4++;
						num = 1;
						continue;
					case 12:
					{
						int[] array;
						num7 = Array.BinarySearch<int>(array, A_0);
						goto IL_018F;
					}
					case 13:
						num = 5;
						continue;
					case 14:
						num7 = 0;
						goto IL_018F;
					case 15:
						goto IL_00A3;
					case 16:
					{
						int[] array;
						num2 = array.Length - 1;
						goto IL_013F;
					}
					}
					break;
					IL_00A3:
					num6++;
					num = 2;
					continue;
					IL_013F:
					num5 = num2;
					num3 = keys[num6];
					num = 9;
					continue;
					IL_016C:
					num = 11;
					continue;
					IL_018F:
					num6 = num7;
					num = 3;
					continue;
					IL_01BA:
					num4 = num6;
					num = 0;
				}
			}
			IL_009E:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x060028FE RID: 10494 RVA: 0x0017370C File Offset: 0x0017270C
	public void ᜈ()
	{
		int num = 6;
		for (;;)
		{
			if (true)
			{
			}
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				goto IL_005D;
			case 1:
				goto IL_00A0;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005D;
				default:
					goto IL_00D4;
				}
				break;
			case 3:
				goto IL_00DC;
			case 4:
				goto IL_00DC;
			case 5:
			{
				if (!this.ᜉ)
				{
					num = 2;
					continue;
				}
				num2 = this.ᜅ.Count;
				IList<int> values = this.ᜅ.Values;
				num3 = 0;
				num = 9;
				continue;
			}
			case 7:
				if (num3 >= num2 - 1)
				{
					num = 11;
					continue;
				}
				num = 10;
				continue;
			case 8:
				this.ᜉ = false;
				num = 1;
				continue;
			case 9:
				goto IL_00DC;
			case 10:
			{
				IList<int> values;
				if (values[num3] == values[num3 + 1])
				{
					num = 0;
					continue;
				}
				num3++;
				num = 3;
				continue;
			}
			case 11:
				goto IL_00F8;
			}
			if (this.ᜅ == null)
			{
				num = 8;
				continue;
			}
			goto IL_00A0;
			IL_005D:
			this.ᜅ.RemoveAt(num3 + 1);
			num2--;
			num = 4;
			continue;
			IL_00A0:
			num = 5;
			continue;
			IL_00DC:
			num = 7;
		}
		IL_00D4:
		if (false)
		{
		}
		return;
		IL_00F8:
		this.ᜉ = false;
	}

	// Token: 0x060028FF RID: 10495 RVA: 0x00173874 File Offset: 0x00172874
	public static void ᜀ(int A_0, int A_1)
	{
		int num = 14;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008D;
			case 1:
				goto IL_0079;
			case 2:
				num2 = 1;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0079:
				if (true)
				{
				}
				if (A_1 <= A_0)
				{
					return;
				}
				num2 = 0;
				break;
			default:
				if (false)
				{
				}
				if (A_1 < 0)
				{
					goto IL_005D;
				}
				num2 = 2;
				break;
			}
		}
		IL_005D:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⵃ\u0945⹇ⱉ㽋⭍\u244f", num));
		IL_008D:
		goto IL_005D;
	}

	// Token: 0x06002900 RID: 10496 RVA: 0x00173910 File Offset: 0x00172910
	public void ᜁ(spr\u223A A_0)
	{
		int num = 12;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0176;
					case 1:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 5;
							continue;
						}
						IList<int> keys;
						IList<int> values;
						A_0.ᜅ.Add(keys[num3], values[num3]);
						num3++;
						num2 = 3;
						continue;
					}
					case 2:
						goto IL_00F1;
					case 3:
						goto IL_00F1;
					case 4:
						if (this.ᜅ != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_00BD;
					case 5:
						return;
					case 6:
						goto IL_0079;
					case 8:
						num2 = 9;
						continue;
					case 9:
					{
						if (this.ᜅ.Count == 0)
						{
							num2 = 0;
							continue;
						}
						A_0.ᜅ = new SortedList<int, int>();
						IList<int> keys = this.ᜅ.Keys;
						IList<int> values = this.ᜅ.Values;
						int num3 = 0;
						int count = this.ᜅ.Count;
						num2 = 2;
						continue;
					}
					}
					if (A_0 != null)
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					IL_00F1:
					num2 = 1;
				}
				break;
			}
			}
		}
		IL_0079:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙁㍃⽅♇", num));
		IL_00BD:
		A_0.ᜅ = null;
		return;
		IL_0176:
		if (true)
		{
		}
		goto IL_00BD;
	}

	// Token: 0x06002901 RID: 10497 RVA: 0x00173AA0 File Offset: 0x00172AA0
	public virtual string ᜎ()
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(this.ᜆ + Environment.NewLine);
				stringBuilder.Append(RecordTableEnumerator.b("あㅄ㕆ቈ歊経潎\u0c50獒答祖睘筚灜罞", num) + this.ᜇ);
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015B;
						default:
						{
							if (false)
							{
							}
							int num3;
							int count;
							if (num3 >= count)
							{
								num2 = 4;
								continue;
							}
							IList<int> keys;
							int num4 = keys[num3];
							stringBuilder.AppendFormat(RecordTableEnumerator.b("䥂㙄㍆㭈၊浌㑎慐⹒畔\u0a56祘畚獜煞䅠乢䕤ᱦ塨ᙪ", num), num4, this.ᜅ[num4]);
							num3++;
							num2 = 5;
							continue;
						}
						}
						break;
					case 2:
					{
						IList<int> keys = this.ᜅ.Keys;
						int num3 = 0;
						int count = this.ᜅ.Count;
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					case 3:
						if (this.ᜅ != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_015B;
					case 4:
						goto IL_00D7;
					case 5:
						goto IL_009F;
					}
					break;
					IL_009F:
					num2 = 1;
				}
			}
			IL_00D7:
			IL_015B:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06002902 RID: 10498 RVA: 0x00173C10 File Offset: 0x00172C10
	public virtual bool ᜀ(object A_0)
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
			if (!(A_0 is spr\u223A))
			{
				return false;
			}
			break;
		}
		return this.ᜁ(A_0) == 0;
	}

	// Token: 0x06002903 RID: 10499 RVA: 0x00173C64 File Offset: 0x00172C64
	public virtual int ᜅ()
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
		return this.ᜆ.GetHashCode();
	}

	// Token: 0x06002904 RID: 10500 RVA: 0x00173CAC File Offset: 0x00172CAC
	public virtual int ᜀ(byte[] A_0, int A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			int num3;
			for (;;)
			{
				int num4;
				ushort num5;
				bool flag;
				switch (num2)
				{
				case 0:
				{
					if (A_1 > A_0.Length)
					{
						num2 = 9;
						continue;
					}
					num3 = A_1;
					spr\u223A.ᜀ(num4, num3 + 2);
					num5 = BitConverter.ToUInt16(A_0, num3);
					num3 += 2;
					spr\u223A.ᜀ(num4, num3 + 1);
					this.ᜈ = (spr\u223A.StringType)A_0[num3];
					num3++;
					flag = (byte)(this.ᜈ & spr\u223A.StringType.Unicode) != 0;
					bool flag2 = (byte)(this.ᜈ & spr\u223A.StringType.FarEast) != 0;
					bool flag3 = (byte)(this.ᜈ & spr\u223A.StringType.RichText) != 0;
					int num6 = 0;
					int num7 = 0;
					num2 = 3;
					continue;
				}
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_0106;
				case 3:
				{
					bool flag3;
					if (flag3)
					{
						num2 = 16;
						continue;
					}
					goto IL_00BF;
				}
				case 4:
					goto IL_01B0;
				case 5:
					goto IL_0080;
				case 7:
				{
					int num6;
					if (num6 > 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0106;
				}
				case 8:
					goto IL_00BF;
				case 9:
					goto IL_0101;
				case 10:
				{
					spr\u223A.ᜀ(num4, num3 + 4);
					int num7 = BitConverter.ToInt32(A_0, num3);
					num3 += 4;
					num2 = 12;
					continue;
				}
				case 11:
				{
					int num7;
					if (num7 > 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_02AD;
				}
				case 12:
					goto IL_0085;
				case 13:
				{
					int num6;
					this.ᜁ(A_0, num3, num6);
					num2 = 2;
					continue;
				}
				case 14:
					if (A_1 >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0299;
				case 15:
				{
					int num7;
					this.ᜀ(A_0, num3, num7);
					num2 = 4;
					continue;
				}
				case 16:
				{
					if (true)
					{
					}
					spr\u223A.ᜀ(num4, num3 + 2);
					int num6 = (int)BitConverter.ToUInt16(A_0, num3);
					num3 += 2;
					num2 = 8;
					continue;
				}
				case 17:
				{
					bool flag2;
					if (flag2)
					{
						num2 = 10;
						continue;
					}
					goto IL_0085;
				}
				}
				goto IL_0071;
				IL_0077:
				num2 = 5;
				continue;
				IL_0071:
				if (A_0 == null)
				{
					goto IL_0077;
				}
				num4 = A_0.Length;
				spr\u223A.ᜀ(num4, A_1);
				num2 = 14;
				continue;
				IL_0085:
				this.ᜁ(this.ᜀ(A_0, num5, flag, ref num3));
				num2 = 7;
				continue;
				IL_00BF:
				num2 = 17;
				continue;
				IL_0106:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0077;
				default:
					if (false)
					{
					}
					num2 = 11;
					break;
				}
			}
			IL_0080:
			throw new ArgumentNullException(RecordTableEnumerator.b("\u243f⍁ぃ❅", num));
			IL_0101:
			goto IL_0299;
			IL_01B0:
			goto IL_02AD;
			IL_0299:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⤿\u0d41≃⁅㭇⽉㡋", num));
			IL_02AD:
			return num3 - A_1;
		}
		}
	}

	// Token: 0x06002905 RID: 10501 RVA: 0x00173F6C File Offset: 0x00172F6C
	public int ᜋ()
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
		int byteCount = Encoding.Unicode.GetByteCount(this.ᜆ);
		return byteCount + 3;
	}

	// Token: 0x06002906 RID: 10502 RVA: 0x00173FBC File Offset: 0x00172FBC
	public int ᜌ()
	{
		int num;
		for (;;)
		{
			IL_0000:
			if (true)
			{
			}
			for (;;)
			{
				this.ᜈ();
				num = this.ᜆ();
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num > 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_007E;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							this.ᜈ |= spr\u223A.StringType.RichText;
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_007C;
					}
					break;
				}
			}
		}
		IL_007C:
		IL_007E:
		return num * 4;
	}

	// Token: 0x06002907 RID: 10503 RVA: 0x0017404C File Offset: 0x0017304C
	public byte[] ᜃ()
	{
		byte[] array;
		for (;;)
		{
			array = this.ᜀ();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (array != null)
					{
						num = 3;
						continue;
					}
					return array;
				case 1:
					this.ᜈ |= spr\u223A.StringType.RichText;
					num = 2;
					continue;
				case 2:
					return array;
				case 3:
					num = 4;
					continue;
				case 4:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						if (false)
						{
						}
						if (array.Length > 0)
						{
							num = 1;
							continue;
						}
						return array;
					}
					break;
				}
				break;
			}
		}
		return array;
	}

	// Token: 0x06002908 RID: 10504 RVA: 0x001740F4 File Offset: 0x001730F4
	public int ᜁ(byte[] A_0, int A_1, bool A_2)
	{
		int num;
		for (;;)
		{
			IL_0038:
			num = this.ᜀ(A_0, A_1, A_2);
			int num2 = 2;
			for (;;)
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
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						goto IL_0058;
					case 2:
						if (num > 0)
						{
							num2 = 1;
							continue;
						}
						return num;
					}
					goto IL_0038;
				}
				IL_0058:
				this.ᜈ |= spr\u223A.StringType.RichText;
				num2 = 0;
			}
		}
		return num;
	}

	// Token: 0x06002909 RID: 10505 RVA: 0x00174180 File Offset: 0x00173180
	public spr\u223A.StringType ᜑ()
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
		return this.ᜈ;
	}

	// Token: 0x0600290A RID: 10506 RVA: 0x001741C4 File Offset: 0x001731C4
	private string ᜀ(byte[] A_0, ushort A_1, bool A_2, ref int A_3)
	{
		int num = 2;
		int num2 = 3;
		int num3;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0067;
			case 1:
				if (A_2)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				num3 = (int)A_1;
				spr\u223A.ᜀ(A_0.Length, A_3 + num3);
				text = BiffRecordRaw.LatinEncoding.GetString(A_0, A_3, num3);
				num2 = 2;
				continue;
			case 2:
				goto IL_00ED;
			case 4:
				goto IL_003C;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EF;
				default:
					if (false)
					{
					}
					num3 = (int)(A_1 * 2);
					spr\u223A.ᜀ(A_0.Length, A_3 + num3);
					text = Encoding.Unicode.GetString(A_0, A_3, num3);
					num2 = 0;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("尷嬹䠻弽", num));
		IL_0067:
		IL_00ED:
		IL_00EF:
		A_3 += num3;
		return text;
	}

	// Token: 0x0600290B RID: 10507 RVA: 0x001742C8 File Offset: 0x001732C8
	private void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00BF;
				case 1:
					goto IL_00CB;
				case 2:
					goto IL_006F;
				case 3:
					if (A_2 > 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0071;
				case 5:
					return;
				case 6:
					if (A_1 >= A_0.Length)
					{
						num2 = 9;
						continue;
					}
					goto IL_0071;
				case 7:
					goto IL_0171;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CB;
					default:
						if (false)
						{
						}
						goto IL_00BF;
					}
					break;
				case 9:
					num2 = 3;
					continue;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				num2 = 6;
				continue;
				IL_0071:
				this.ᜁ();
				int num3 = A_0.Length;
				int num4 = 0;
				num2 = 0;
				continue;
				IL_00BF:
				num2 = 1;
				continue;
				IL_00CB:
				if (num4 >= A_2)
				{
					num2 = 5;
				}
				else
				{
					spr\u223A.ᜀ(num3, A_1 + 4);
					int num5 = (int)BitConverter.ToUInt16(A_0, A_1);
					int num6 = (int)BitConverter.ToUInt16(A_0, A_1 + 2);
					this.ᜅ[num5] = num6;
					num4++;
					A_1 += 4;
					num2 = 8;
				}
			}
			IL_006F:
			throw new ArgumentNullException(RecordTableEnumerator.b("╀≂ㅄ♆", num));
			IL_0171:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡀\u0c42⍄ⅆ㩈⹊㥌", num));
		}
		}
	}

	// Token: 0x0600290C RID: 10508 RVA: 0x0017444C File Offset: 0x0017344C
	internal void ᜀ(byte[] A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_005E;
				default:
					goto IL_005E;
				}
				IL_0069:
				num = 1;
				continue;
				IL_005E:
				if (false)
				{
				}
				if (A_0.Length == 0)
				{
					goto IL_0069;
				}
				goto IL_0073;
			case 1:
				goto IL_0071;
			case 3:
				num = 0;
				continue;
			}
			if (A_0 == null)
			{
				break;
			}
			num = 3;
		}
		IL_002D:
		if (true)
		{
		}
		return;
		IL_0071:
		goto IL_002D;
		IL_0073:
		this.ᜁ(A_0, 0, A_0.Length / 4);
	}

	// Token: 0x0600290D RID: 10509 RVA: 0x001744DC File Offset: 0x001734DC
	private void ᜀ(byte[] A_0, int A_1, int A_2)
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
	}

	// Token: 0x0600290E RID: 10510 RVA: 0x00174518 File Offset: 0x00173518
	private byte[] ᜀ()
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
			this.ᜈ();
			int num = this.ᜆ();
			if (num != 0)
			{
				byte[] array = new byte[num * 4];
				this.ᜀ(array, 0, true);
				return array;
			}
			break;
		}
		}
		return null;
	}

	// Token: 0x0600290F RID: 10511 RVA: 0x0017457C File Offset: 0x0017357C
	private int ᜀ(byte[] A_0, int A_1, bool A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				int num5;
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (A_1 + num3 > A_0.Length)
					{
						num2 = 14;
						continue;
					}
					IList<int> keys = this.ᜅ.Keys;
					IList<int> values = this.ᜅ.Values;
					int num4 = 0;
					num2 = 11;
					continue;
				}
				case 1:
					this.ᜈ();
					num2 = 6;
					continue;
				case 2:
					if (num5 == 0)
					{
						num2 = 12;
						continue;
					}
					if (true)
					{
					}
					num2 = 13;
					continue;
				case 3:
				{
					int num4;
					if (num4 >= num5)
					{
						num2 = 7;
						continue;
					}
					IList<int> keys;
					byte[] array = BitConverter.GetBytes((ushort)keys[num4]);
					A_0[A_1] = array[0];
					A_0[A_1 + 1] = array[1];
					IList<int> values;
					int num6 = values[num4];
					array = BitConverter.GetBytes((ushort)num6);
					A_0[A_1 + 2] = array[0];
					A_0[A_1 + 3] = array[1];
					num4++;
					A_1 += 4;
					num2 = 4;
					continue;
				}
				case 4:
					goto IL_0171;
				case 6:
					goto IL_00AC;
				case 7:
				{
					int num3;
					return num3;
				}
				case 8:
					if (A_1 >= 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_0076;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F5;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 10:
					goto IL_0220;
				case 11:
					goto IL_0171;
				case 12:
					return 0;
				case 13:
				{
					if (A_0 == null)
					{
						num2 = 10;
						continue;
					}
					int num3 = num5 * 4;
					num2 = 8;
					continue;
				}
				case 14:
					goto IL_01F5;
				}
				if (A_2)
				{
					num2 = 1;
					continue;
				}
				IL_00AC:
				num5 = this.ᜆ();
				num2 = 2;
				continue;
				IL_0171:
				num2 = 3;
			}
			IL_0076:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⤿\u0d41≃⁅㭇⽉㡋", num));
			IL_01F5:
			goto IL_0076;
			IL_0220:
			throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ㙃Ʌⵇ㥉㡋❍㹏㍑⁓㽕㝗㑙", num));
		}
		}
	}

	// Token: 0x06002910 RID: 10512 RVA: 0x001747B0 File Offset: 0x001737B0
	public object ᜐ()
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
		return this.ᜍ();
	}

	// Token: 0x06002911 RID: 10513 RVA: 0x001747F4 File Offset: 0x001737F4
	public spr\u223A ᜍ()
	{
		spr\u223A spr_u223A;
		for (;;)
		{
			IL_0030:
			spr_u223A = base.MemberwiseClone() as spr\u223A;
			int num = 1;
			for (;;)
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
					switch (num)
					{
					case 0:
						goto IL_005E;
					case 1:
						if (true)
						{
						}
						if (this.ᜅ != null)
						{
							num = 0;
							continue;
						}
						return spr_u223A;
					case 2:
						return spr_u223A;
					}
					goto IL_0030;
				}
				IL_005E:
				this.ᜁ(spr_u223A);
				num = 2;
			}
		}
		return spr_u223A;
	}

	// Token: 0x06002912 RID: 10514 RVA: 0x0017487C File Offset: 0x0017387C
	public spr\u223A ᜁ(Dictionary<int, int> A_0)
	{
		spr\u223A spr_u223A;
		for (;;)
		{
			IL_0030:
			spr_u223A = this.ᜍ();
			int num = 2;
			for (;;)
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
					switch (num)
					{
					case 0:
						goto IL_0054;
					case 1:
						return spr_u223A;
					case 2:
						if (true)
						{
						}
						if (A_0 != null)
						{
							num = 0;
							continue;
						}
						return spr_u223A;
					}
					goto IL_0030;
				}
				IL_0054:
				spr_u223A.ᜀ(A_0);
				num = 1;
			}
		}
		return spr_u223A;
	}

	// Token: 0x06002913 RID: 10515 RVA: 0x001748FC File Offset: 0x001738FC
	private void ᜀ(Dictionary<int, int> A_0)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				int num5;
				switch (num2)
				{
				case 0:
				{
					IList<int> values = this.ᜅ.Values;
					IList<int> keys = this.ᜅ.Keys;
					int num3 = 0;
					int num4 = this.ᜆ();
					num2 = 1;
					continue;
				}
				case 1:
					goto IL_00FD;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00DB;
					}
					break;
				case 3:
					goto IL_00FD;
				case 4:
					if (num5 > 0)
					{
						num2 = 0;
						continue;
					}
					return;
				case 5:
					return;
				case 7:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 5;
						continue;
					}
					IList<int> keys;
					int num6 = keys[num3];
					IList<int> values;
					int num7 = values[num3];
					num7 = XlsFont.ᜀ(num7, A_0, ExcelParseOptions.Default);
					this.ᜅ[num6] = num7;
					num3++;
					num2 = 3;
					continue;
				}
				}
				IL_0049:
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num5 = this.ᜆ();
				num2 = 4;
				continue;
				goto IL_0049;
				IL_00FD:
				num2 = 7;
			}
			IL_00DB:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽ؿⵁ⩃㉅Ň⑉⡋⭍⡏㝑❓", num));
		}
		}
	}

	// Token: 0x06002914 RID: 10516 RVA: 0x00174A5C File Offset: 0x00173A5C
	internal void ᜁ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			SortedList<int, int> sortedList = new SortedList<int, int>();
			IEnumerator<KeyValuePair<int, int>> enumerator = this.ᜅ.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					int num2;
					KeyValuePair<int, int> keyValuePair;
					switch (num)
					{
					case 0:
						goto IL_00D6;
					case 3:
						if (num2 == A_0)
						{
							if (true)
							{
							}
							num = 7;
							continue;
						}
						goto IL_00AE;
					case 4:
						num = 0;
						continue;
					case 5:
						goto IL_00AE;
					case 6:
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						keyValuePair = enumerator.Current;
						num2 = keyValuePair.Value;
						num = 3;
						continue;
					case 7:
						num2 = A_1;
						num = 5;
						continue;
					}
					IL_0085:
					num = 6;
					continue;
					goto IL_0085;
					IL_00AE:
					sortedList.Add(keyValuePair.Key, num2);
					num = 2;
				}
				IL_00D6:;
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						enumerator.Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_012F;
					case 2:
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
						break;
					}
					if (enumerator == null)
					{
						break;
					}
					num = 0;
				}
				IL_012F:;
			}
			this.ᜅ = sortedList;
			return;
		}
		}
	}

	// Token: 0x06002915 RID: 10517 RVA: 0x00174BBC File Offset: 0x00173BBC
	internal void ᜅ(int A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜀ(A_0);
				int num2 = 7;
				for (;;)
				{
					int num3;
					IEnumerator<KeyValuePair<int, int>> enumerator;
					SortedList<int, int> sortedList;
					switch (num2)
					{
					case 0:
					{
						num3 = this.ᜅ[num];
						int num4 = this.ᜅ.IndexOfKey(num);
						int num5 = num4;
						num2 = 6;
						continue;
					}
					case 1:
						goto IL_0137;
					case 2:
						goto IL_01A3;
					case 3:
						goto IL_01D9;
					case 4:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 2:
									num2 = 3;
									continue;
								case 3:
									goto IL_00D6;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 2;
										continue;
									}
									KeyValuePair<int, int> keyValuePair = enumerator.Current;
									sortedList[keyValuePair.Key - A_0] = keyValuePair.Value;
									num2 = 0;
									continue;
								}
								}
								IL_0085:
								num2 = 4;
								continue;
								goto IL_0085;
							}
							IL_00D6:
							goto IL_018F;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									enumerator.Dispose();
									num2 = 2;
									continue;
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
									break;
								case 2:
									goto IL_0134;
								}
								if (enumerator == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_0134:;
						}
						goto IL_0137;
						IL_018F:
						this.ᜅ = sortedList;
						num2 = 2;
						continue;
					case 5:
					{
						int num5;
						if (num5 < 0)
						{
							num2 = 1;
							continue;
						}
						this.ᜅ.RemoveAt(num5);
						num5--;
						num2 = 3;
						continue;
					}
					case 6:
						goto IL_01D9;
					case 7:
						if (num >= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_01FA;
					}
					break;
					IL_0137:
					if (true)
					{
					}
					this.ᜅ[A_0] = num3;
					sortedList = new SortedList<int, int>();
					enumerator = this.ᜅ.GetEnumerator();
					num2 = 4;
					continue;
					IL_01D9:
					num2 = 5;
				}
			}
			IL_01A3:
			IL_01FA:
			this.ᜁ(this.ᜏ().Substring(A_0));
			return;
		}
	}

	// Token: 0x06002916 RID: 10518 RVA: 0x00174DE8 File Offset: 0x00173DE8
	internal void ᜂ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = this.ᜏ().Length - A_0;
				int num2 = num - 1;
				int num3 = this.ᜀ(num2);
				if (true)
				{
				}
				int num4 = 7;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_0082;
					case 1:
					{
						int num5;
						int num6;
						if (num5 < num6)
						{
							num4 = 6;
							continue;
						}
						this.ᜅ.RemoveAt(num5);
						num5--;
						num4 = 0;
						continue;
					}
					case 2:
						goto IL_0112;
					case 3:
						goto IL_007D;
					case 4:
						goto IL_0082;
					case 5:
					{
						int num7 = this.ᜅ[num3];
						int num6 = this.ᜅ.IndexOfKey(num3) + 1;
						int num5 = this.ᜅ.Count - 1;
						num4 = 4;
						continue;
					}
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num4 = 3;
							continue;
						}
						break;
					case 7:
						if (num3 >= 0)
						{
							num4 = 5;
							continue;
						}
						this.ᜉ();
						num4 = 2;
						continue;
					}
					break;
					IL_0082:
					num4 = 1;
				}
			}
			IL_007D:
			IL_0112:
			this.ᜁ(this.ᜏ().Substring(0, num));
			return;
		}
		}
	}

	// Token: 0x0400138A RID: 5002
	private const byte ᜀ = 1;

	// Token: 0x0400138B RID: 5003
	private const byte ᜁ = 8;

	// Token: 0x0400138C RID: 5004
	internal const int ᜂ = 4;

	// Token: 0x0400138D RID: 5005
	private const byte ᜃ = 1;

	// Token: 0x0400138E RID: 5006
	private const byte ᜄ = 9;

	// Token: 0x0400138F RID: 5007
	private SortedList<int, int> ᜅ;

	// Token: 0x04001390 RID: 5008
	private string ᜆ = string.Empty;

	// Token: 0x04001391 RID: 5009
	private int ᜇ;

	// Token: 0x04001392 RID: 5010
	private spr\u223A.StringType ᜈ = spr\u223A.StringType.Unicode;

	// Token: 0x04001393 RID: 5011
	private bool ᜉ = true;

	// Token: 0x04001394 RID: 5012
	public int ᜊ;

	// Token: 0x04001395 RID: 5013
	private string ᜋ;

	// Token: 0x020002A7 RID: 679
	[Flags]
	public enum StringType : byte
	{
		// Token: 0x04001397 RID: 5015
		NonUnicode = 0,
		// Token: 0x04001398 RID: 5016
		Unicode = 1,
		// Token: 0x04001399 RID: 5017
		FarEast = 4,
		// Token: 0x0400139A RID: 5018
		RichText = 8
	}
}
