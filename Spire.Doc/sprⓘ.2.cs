using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020003F9 RID: 1017
internal class spr\u24D8 : SortedList<int, spr\u25B1>
{
	// Token: 0x060038E5 RID: 14565 RVA: 0x00352920 File Offset: 0x00351920
	internal void ᜀ(spr\u25B1 A_0)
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
		base.Add(A_0.ᜂ(), A_0);
	}

	// Token: 0x060038E6 RID: 14566 RVA: 0x00352968 File Offset: 0x00351968
	internal int ᜀ(Stream A_0)
	{
		int num;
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
			switch (0)
			{
			default:
			{
				num = (int)A_0.Position;
				IEnumerator<spr\u25B1> enumerator = base.Values.GetEnumerator();
				try
				{
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 2;
							continue;
						case 2:
							goto IL_0207;
						case 3:
						{
							spr\u25B1 spr_u25B2;
							spr\u25B1 spr_u25B = spr_u25B2.ᜀ();
							spr\u25B1 spr_u25B3 = spr_u25B;
							spr_u25B3.ᜀ(spr_u25B3.ᜂ() - 10000);
							spr_u25B.ᜀ(A_0);
							num2 = 1;
							continue;
						}
						case 5:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							spr\u25B1 spr_u25B2 = enumerator.Current;
							num2 = 6;
							continue;
						}
						case 6:
						{
							spr\u25B1 spr_u25B2;
							if (spr_u25B2.ᜂ() > 10000)
							{
								num2 = 3;
								continue;
							}
							spr_u25B2.ᜀ(A_0);
							num2 = 7;
							continue;
						}
						}
						IL_019E:
						num2 = 5;
						continue;
						goto IL_019E;
					}
					IL_0207:
					goto IL_012F;
				}
				finally
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0249;
						case 2:
							enumerator.Dispose();
							num2 = 0;
							continue;
						}
						if (enumerator == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_0249:;
				}
				break;
				for (;;)
				{
					IL_012F:
					IEnumerator<spr\u25B1> enumerator2 = base.Values.GetEnumerator();
					try
					{
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
							{
								if (!enumerator2.MoveNext())
								{
									num2 = 5;
									continue;
								}
								spr\u25B1 spr_u25B4 = enumerator2.Current;
								sprἬ sprἬ = spr_u25B4 as sprἬ;
								num2 = 2;
								continue;
							}
							case 2:
							{
								sprἬ sprἬ;
								if (sprἬ != null)
								{
									num2 = 6;
									continue;
								}
								break;
							}
							case 4:
								goto IL_00EA;
							case 5:
								num2 = 4;
								continue;
							case 6:
							{
								sprἬ sprἬ;
								sprἬ.ᜂ(A_0);
								num2 = 3;
								continue;
							}
							}
							IL_0086:
							num2 = 1;
							continue;
							goto IL_0086;
						}
						IL_00EA:
						break;
					}
					finally
					{
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_012C;
							case 2:
								enumerator2.Dispose();
								num2 = 1;
								continue;
							}
							if (enumerator2 == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_012C:;
					}
				}
				break;
			}
			}
			break;
		}
		return (int)(A_0.Position - (long)num);
	}

	// Token: 0x060038E7 RID: 14567 RVA: 0x00352BE8 File Offset: 0x00351BE8
	internal void ᜀ(Stream A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				long num = A_0.Position + (long)A_2;
				int num2 = 1;
				for (;;)
				{
					int num3;
					bool flag;
					bool flag2;
					uint num4;
					switch (num2)
					{
					case 0:
						goto IL_0232;
					case 1:
						goto IL_0232;
					case 2:
						goto IL_0232;
					case 3:
						if (true)
						{
						}
						if (num3 < this.\u1712)
						{
							num2 = 9;
							continue;
						}
						this.\u1712 = num3;
						num2 = 4;
						continue;
					case 4:
						goto IL_0077;
					case 5:
						if (flag)
						{
							num2 = 10;
							continue;
						}
						num2 = 3;
						continue;
					case 6:
						goto IL_0077;
					case 7:
					{
						IEnumerator<spr\u25B1> enumerator = base.Values.GetEnumerator();
						num2 = 8;
						continue;
					}
					case 8:
						try
						{
							num2 = 5;
							for (;;)
							{
								switch (num2)
								{
								case 1:
								{
									sprἬ sprἬ;
									sprἬ.ᜁ(A_0);
									num2 = 0;
									continue;
								}
								case 2:
									goto IL_015E;
								case 3:
								{
									sprἬ sprἬ;
									if (sprἬ != null)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								case 4:
								{
									IEnumerator<spr\u25B1> enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 6;
										continue;
									}
									spr\u25B1 spr_u25B = enumerator.Current;
									sprἬ sprἬ = spr_u25B as sprἬ;
									num2 = 3;
									continue;
								}
								case 6:
									num2 = 2;
									continue;
								}
								IL_00F8:
								num2 = 4;
								continue;
								goto IL_00F8;
							}
							IL_015E:
							return;
						}
						finally
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_01A1:
								num2 = 2;
								break;
							default:
								if (false)
								{
								}
								num2 = 1;
								break;
							}
							IEnumerator<spr\u25B1> enumerator;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_01BC;
								case 2:
									enumerator.Dispose();
									num2 = 0;
									continue;
								}
								break;
							}
							if (enumerator != null)
							{
								goto IL_01A1;
							}
							IL_01BC:;
						}
						goto IL_01BF;
					case 9:
						this.\u1712 = num3;
						num3 += 10000;
						num2 = 6;
						continue;
					case 10:
						base.Add(num3, new sprἬ(num3, flag2, (int)num4));
						num -= (long)((ulong)num4);
						this.\u1712 = num3;
						num2 = 2;
						continue;
					case 11:
						if (A_0.Position >= num)
						{
							num2 = 7;
							continue;
						}
						goto IL_01BF;
					}
					break;
					IL_0077:
					base.Add(num3, new sprẖ(num3, flag2, num4));
					num2 = 0;
					continue;
					IL_01BF:
					byte[] array = new byte[4];
					A_0.Read(array, 0, 2);
					int num5 = (int)BitConverter.ToInt16(array, 0);
					num3 = num5 & 16383;
					flag2 = (num5 & 16384) != 0;
					flag = (num5 & 32768) != 0;
					A_0.Read(array, 0, 4);
					num4 = BitConverter.ToUInt32(array, 0);
					num2 = 5;
					continue;
					IL_0232:
					num2 = 11;
				}
			}
			return;
		}
	}

	// Token: 0x060038E8 RID: 14568 RVA: 0x00352ED0 File Offset: 0x00351ED0
	internal List<spr\u25B1> ᜀ()
	{
		List<spr\u25B1> list = new List<spr\u25B1>();
		IEnumerator<spr\u25B1> enumerator = base.Values.GetEnumerator();
		try
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					spr\u25B1 spr_u25B;
					if (spr_u25B.ᜂ() < 118)
					{
						num = 7;
						continue;
					}
					break;
				}
				case 1:
					num = 3;
					continue;
				case 2:
				{
					spr\u25B1 spr_u25B;
					if (spr_u25B.ᜂ() != 4)
					{
						num = 8;
						continue;
					}
					break;
				}
				case 3:
					goto IL_00C4;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 1;
						continue;
					}
					spr\u25B1 spr_u25B = enumerator.Current;
					num = 0;
					continue;
				}
				case 7:
					num = 2;
					continue;
				case 8:
				{
					spr\u25B1 spr_u25B;
					list.Add(spr_u25B);
					num = 6;
					continue;
				}
				}
				IL_006D:
				num = 4;
				continue;
				goto IL_006D;
			}
			IL_00C4:;
		}
		finally
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0101:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0119;
				case 2:
					enumerator.Dispose();
					num = 1;
					continue;
				}
				break;
			}
			if (enumerator != null)
			{
				goto IL_0101;
			}
			IL_0119:;
		}
		if (true)
		{
		}
		return list;
	}

	// Token: 0x04002A85 RID: 10885
	public const int ᜀ = 128;

	// Token: 0x04002A86 RID: 10886
	public const uint ᜁ = 12700U;

	// Token: 0x04002A87 RID: 10887
	public const float ᜂ = 0.75f;

	// Token: 0x04002A88 RID: 10888
	public const uint ᜃ = 4278190080U;

	// Token: 0x04002A89 RID: 10889
	public const uint ᜄ = 524288U;

	// Token: 0x04002A8A RID: 10890
	public const uint ᜅ = 1048592U;

	// Token: 0x04002A8B RID: 10891
	public const uint ᜆ = 1048576U;

	// Token: 0x04002A8C RID: 10892
	public const uint ᜇ = 2097184U;

	// Token: 0x04002A8D RID: 10893
	public const uint ᜈ = 2097152U;

	// Token: 0x04002A8E RID: 10894
	public const uint ᜉ = 131072U;

	// Token: 0x04002A8F RID: 10895
	public const uint ᜊ = 65537U;

	// Token: 0x04002A90 RID: 10896
	public const uint ᜋ = 4294934528U;

	// Token: 0x04002A91 RID: 10897
	public const uint ᜌ = 655U;

	// Token: 0x04002A92 RID: 10898
	public const uint ᜍ = 64226U;

	// Token: 0x04002A93 RID: 10899
	public const uint ᜎ = 1310U;

	// Token: 0x04002A94 RID: 10900
	public const uint ᜏ = 393220U;

	// Token: 0x04002A95 RID: 10901
	public const uint ᜐ = 393222U;

	// Token: 0x04002A96 RID: 10902
	public const uint ᜑ = 65536U;

	// Token: 0x04002A97 RID: 10903
	private int \u1712;
}
