using System;
using System.Collections.Generic;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x02000388 RID: 904
internal class spr\u222F
{
	// Token: 0x06003270 RID: 12912 RVA: 0x002E6F28 File Offset: 0x002E5F28
	public List<spr\u2486> ᜁ()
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

	// Token: 0x06003271 RID: 12913 RVA: 0x002E6F6C File Offset: 0x002E5F6C
	public spr\u222F()
	{
		this.ᜀ = new List<spr\u2486>();
		base..ctor();
	}

	// Token: 0x06003272 RID: 12914 RVA: 0x002E6F8C File Offset: 0x002E5F8C
	public spr\u222F(byte[] A_0)
	{
		int num = 11;
		this.ᜀ = new List<spr\u2486>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(ClipboardData.b("ᕰቲŴᙶ", num));
		}
		int i = 0;
		int num2 = A_0.Length;
		this.ᜀ = new List<spr\u2486>();
		int num3 = 0;
		while (i < num2)
		{
			this.ᜀ.Add(new spr\u2486(A_0, i, num3));
			i += 128;
			num3++;
		}
	}

	// Token: 0x06003273 RID: 12915 RVA: 0x002E7008 File Offset: 0x002E6008
	public int ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				IL_0033:
				num = -1;
				int num2 = 0;
				int count = this.ᜀ.Count;
				for (;;)
				{
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_00AB;
						case 1:
							goto IL_00C7;
						case 2:
							num = num2;
							num3 = 4;
							continue;
						case 3:
						{
							spr\u2486 spr_u;
							if (spr_u.ᜄ() == spr\u2486.EntryType.Invalid)
							{
								num3 = 2;
								continue;
							}
							num2++;
							if (true)
							{
							}
							num3 = 6;
							continue;
						}
						case 4:
							goto IL_007A;
						case 5:
						{
							if (num2 >= count)
							{
								num3 = 1;
								continue;
							}
							spr\u2486 spr_u = this.ᜀ[num2];
							num3 = 3;
							continue;
						}
						case 6:
							goto IL_00AB;
						}
						goto IL_0033;
						IL_00AB:
						num3 = 5;
					}
					IL_00C7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00DD;
					}
				}
			}
			IL_007A:
			return num;
			IL_00DD:
			if (false)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x06003274 RID: 12916 RVA: 0x002E70FC File Offset: 0x002E60FC
	internal void ᜀ(spr\u2486 A_0)
	{
		int num;
		for (;;)
		{
			num = this.ᜀ();
			if (num >= 0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0038;
			}
		}
		this.ᜀ[num] = A_0;
		A_0.ᜃ(num);
		return;
		IL_0038:
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ.Add(A_0);
	}

	// Token: 0x06003275 RID: 12917 RVA: 0x002E7168 File Offset: 0x002E6168
	public void ᜀ(Stream A_0)
	{
		int num = 1;
		for (;;)
		{
			IL_0009:
			int num2 = 3;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						goto IL_00B2;
					}
					break;
				case 1:
					goto IL_00B2;
				case 2:
					goto IL_003C;
				case 4:
				{
					if (true)
					{
					}
					if (num3 >= count)
					{
						num2 = 5;
						continue;
					}
					spr\u2486 spr_u = this.ᜀ[num3];
					spr_u.ᜀ(A_0);
					num3++;
					num2 = 1;
					continue;
				}
				case 5:
					return;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num3 = 0;
				count = this.ᜀ.Count;
				num2 = 0;
				continue;
				IL_00B2:
				num2 = 4;
			}
		}
		IL_003C:
		throw new ArgumentNullException(ClipboardData.b("ᑦᵨᥪ\u086c\u0e6eᱰ", num));
	}

	// Token: 0x040027E6 RID: 10214
	private List<spr\u2486> ᜀ;
}
