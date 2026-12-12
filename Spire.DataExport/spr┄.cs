using System;
using System.Reflection;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.ResourceMgr;

// Token: 0x02000115 RID: 277
[DefaultMember("Item")]
internal class spr\u2504 : spr\u2574
{
	// Token: 0x06000669 RID: 1641 RVA: 0x0003DD10 File Offset: 0x0003CD10
	public spr\u2504(spr\u219E A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x0003DD24 File Offset: 0x0003CD24
	private void ᜀ(int A_0, ref int A_1, ref ushort A_2)
	{
		int num = 14;
		for (;;)
		{
			int num2 = 0;
			A_1 = A_0;
			int num3 = 13;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num3 = 8;
					continue;
				case 1:
					goto IL_0103;
				case 2:
					goto IL_008B;
				case 3:
					num2 = this.ᜀ(A_1).ᜃ();
					num3 = 5;
					continue;
				case 4:
					goto IL_0071;
				case 5:
					goto IL_008B;
				case 6:
					if (A_1 < base.ᜌ())
					{
						num3 = 0;
						continue;
					}
					goto IL_0071;
				case 7:
					if (A_1 < base.ᜌ())
					{
						num3 = 1;
						continue;
					}
					return;
				case 8:
					if ((int)A_2 + num2 >= 8224)
					{
						num3 = 4;
						continue;
					}
					A_2 += (ushort)num2;
					A_1++;
					num3 = 14;
					continue;
				case 9:
					goto IL_008B;
				case 10:
					num2 = this.ᜀ(A_1).ᜃ();
					goto IL_017F;
				case 11:
					if (A_0 == A_1)
					{
						num3 = 12;
						continue;
					}
					return;
				case 12:
					num3 = 7;
					continue;
				case 13:
					if (A_1 < base.ᜌ())
					{
						num3 = 3;
						continue;
					}
					num2 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017F;
					default:
						if (false)
						{
						}
						num3 = 2;
						continue;
					}
					break;
				case 14:
					if (A_1 < base.ᜌ())
					{
						num3 = 10;
						continue;
					}
					goto IL_008B;
				}
				break;
				IL_0071:
				num3 = 11;
				continue;
				IL_008B:
				if (true)
				{
				}
				num3 = 6;
				continue;
				IL_017F:
				num3 = 9;
			}
		}
		IL_0103:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("挩䈫堭儯帱崳刵眷䨹夻䰽ℿ㙁ⵃ⥅♇ᕉὋ㩍≏㭑㩓ㅕᑗ㭙⹛㥝՟", num)));
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x0003DEF4 File Offset: 0x0003CEF4
	public int ᜀ(sprặ A_0)
	{
		int num;
		for (;;)
		{
			num = base.ᜁ(A_0);
			A_0.ᜀ(num);
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return num;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_0065;
					default:
						goto IL_0065;
					}
					IL_0078:
					num2 = 0;
					continue;
					IL_0065:
					if (false)
					{
					}
					this.ᜀ.ᜀ(A_0);
					goto IL_0078;
				case 2:
					if (this.ᜀ != null)
					{
						num2 = 1;
						continue;
					}
					return num;
				}
				break;
			}
		}
		return num;
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x0003DF84 File Offset: 0x0003CF84
	public void ᜁ(int A_0, sprặ A_1)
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
		base.ᜁ(A_0, A_1);
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x0003DFC8 File Offset: 0x0003CFC8
	public void ᜀ(spr\u2422 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0027:
				int num = 8;
				spr\u2320 spr_u = A_0;
				int num2 = 0;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A3:
					goto IL_0054;
				default:
					if (false)
					{
					}
					num3 = 3;
					break;
				}
				for (;;)
				{
					IL_0010:
					switch (num3)
					{
					case 0:
						return;
					case 1:
					{
						if ((long)num2 >= (long)((ulong)A_0.ᜀ()))
						{
							num3 = 0;
							continue;
						}
						sprᶀ sprᶀ = new sprᶀ(true, ref spr_u, ref num);
						this.ᜀ(new sprặ(sprᶀ));
						num2++;
						if (true)
						{
						}
						num3 = 2;
						continue;
					}
					case 2:
						goto IL_00A3;
					case 3:
						goto IL_0052;
					}
					goto IL_0027;
				}
				IL_0052:
				IL_0054:
				num3 = 1;
				goto IL_0010;
			}
			return;
		}
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x0003E084 File Offset: 0x0003D084
	public void ᜀ(sprḗ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_0.Position;
				spr\u1DCF spr_u1DCF;
				spr_u1DCF.ᜀ = 252;
				int num2 = 0;
				int num3 = 0;
				int num4 = 12;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_01BE;
					case 1:
						goto IL_0186;
					case 2:
						if (num3 < base.ᜌ())
						{
							this.ᜀ(num3).ᜁ(num3);
							num2 += this.ᜀ(num3).ᜀ();
							num3++;
							num4 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num4 = 5;
							continue;
						}
						break;
					case 3:
						goto IL_00C3;
					case 4:
					{
						int num5;
						if (num5 < base.ᜌ())
						{
							num4 = 7;
							continue;
						}
						goto IL_01BE;
					}
					case 5:
					{
						int num5 = 0;
						int num6 = 0;
						spr_u1DCF.ᜁ = 8;
						this.ᜀ(num5, ref num6, ref spr_u1DCF.ᜁ);
						byte[] array = spr\u1DCF.ᜀ(spr_u1DCF);
						A_0.ᜁ(array, array.Length);
						array = BitConverter.GetBytes(num2);
						A_0.ᜁ(array, array.Length);
						array = BitConverter.GetBytes(base.ᜌ());
						A_0.ᜁ(array, array.Length);
						num4 = 13;
						continue;
					}
					case 6:
					{
						int num5;
						if (num5 >= base.ᜌ())
						{
							num4 = 10;
							continue;
						}
						int num7 = num5;
						num4 = 11;
						continue;
					}
					case 7:
					{
						num = (int)A_0.Position;
						spr_u1DCF.ᜀ = 60;
						spr_u1DCF.ᜁ = 0;
						int num5;
						int num6;
						this.ᜀ(num5, ref num6, ref spr_u1DCF.ᜁ);
						byte[] array = spr\u1DCF.ᜀ(spr_u1DCF);
						A_0.ᜁ(array, array.Length);
						num4 = 0;
						continue;
					}
					case 8:
					{
						if (true)
						{
						}
						int num6;
						int num7;
						if (num7 >= num6)
						{
							num4 = 9;
							continue;
						}
						this.ᜀ(num7).ᜀ(A_0, num);
						num7++;
						num4 = 1;
						continue;
					}
					case 9:
					{
						int num6;
						int num5 = num6;
						num4 = 4;
						continue;
					}
					case 10:
						return;
					case 11:
						goto IL_0186;
					case 12:
						goto IL_00C3;
					case 13:
						goto IL_01BE;
					}
					break;
					IL_00C3:
					num4 = 2;
					continue;
					IL_0186:
					num4 = 8;
					continue;
					IL_01BE:
					num4 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x0003E2F0 File Offset: 0x0003D2F0
	public int ᜀ(string A_0)
	{
		int num;
		for (;;)
		{
			sprᶀ sprᶀ = new sprᶀ(true, A_0);
			num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					sprᶀ = null;
					num2 = 2;
					continue;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num;
					default:
					{
						if (false)
						{
						}
						if (this.ᜀ.ᜀ(sprᶀ, ref num))
						{
							num2 = 0;
							continue;
						}
						sprặ sprặ = new sprặ(sprᶀ);
						num = this.ᜀ(sprặ);
						num2 = 3;
						continue;
					}
					}
					break;
				case 2:
					return num;
				case 3:
					return num;
				}
				break;
			}
		}
		return num;
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x0003E398 File Offset: 0x0003D398
	public void ᜃ()
	{
		for (;;)
		{
			int num = base.ᜌ() - 1;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A8;
				case 1:
					goto IL_00A8;
				case 2:
					base.ᜂ(num);
					num2 = 3;
					continue;
				case 3:
					goto IL_0037;
				case 4:
					if (num < 0)
					{
						num2 = 6;
						continue;
					}
					num2 = 5;
					continue;
				case 5:
					if (this.ᜀ(num).ᜀ() <= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0037;
				case 6:
					return;
				}
				break;
				IL_0037:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num--;
					num2 = 1;
					continue;
				}
				IL_00A8:
				num2 = 4;
			}
		}
	}

	// Token: 0x06000671 RID: 1649 RVA: 0x0003E46C File Offset: 0x0003D46C
	public unsafe int ᜂ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 8;
				ushort num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 2;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0056;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (num4 < base.ᜌ())
							{
								num5 = 5;
								continue;
							}
							goto IL_0049;
						}
						break;
					case 1:
						goto IL_00C9;
					case 2:
						goto IL_00C9;
					case 3:
						goto IL_0049;
					case 4:
						goto IL_00EA;
					case 5:
						goto IL_0056;
					case 6:
						if (num3 >= base.ᜌ())
						{
							num5 = 4;
							continue;
						}
						this.ᜀ(num3, ref num4, ref num2);
						num3 = num4;
						num += (int)num2;
						num5 = 0;
						continue;
					}
					break;
					IL_0049:
					num2 = 0;
					num5 = 1;
					continue;
					IL_0056:
					num += sizeof(spr\u1DCF);
					num5 = 3;
					continue;
					IL_00C9:
					num5 = 6;
				}
			}
			IL_00EA:
			return num + sizeof(spr\u1DCF);
		}
		}
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x0003E570 File Offset: 0x0003D570
	public new sprặ ᜀ(int A_0)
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
		return base.ᜀ(A_0) as sprặ;
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x0003E5B8 File Offset: 0x0003D5B8
	public void ᜀ(int A_0, sprặ A_1)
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
		base.ᜀ(A_0, A_1);
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x0003E5FC File Offset: 0x0003D5FC
	public sprḉ ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0003E640 File Offset: 0x0003D640
	public void ᜀ(sprḉ A_0)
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

	// Token: 0x040005AD RID: 1453
	private new sprḉ ᜀ;
}
