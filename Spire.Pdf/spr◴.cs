using System;
using System.Collections;
using System.Drawing;
using System.Runtime.CompilerServices;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player.MfObjects;

// Token: 0x020009DB RID: 2523
internal class spr\u25F4 : spr\u1D6A
{
	// Token: 0x06004D88 RID: 19848 RVA: 0x003ED924 File Offset: 0x003EC924
	internal RectangleF ᜃ()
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

	// Token: 0x06004D89 RID: 19849 RVA: 0x003ED968 File Offset: 0x003EC968
	internal void ᜀ(RectangleF A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004D8A RID: 19850 RVA: 0x003ED9AC File Offset: 0x003EC9AC
	internal ArrayList ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x06004D8B RID: 19851 RVA: 0x003ED9F0 File Offset: 0x003EC9F0
	public MfGdiObjectType ᜀ()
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
		return MfGdiObjectType.Region;
	}

	// Token: 0x06004D8C RID: 19852 RVA: 0x003EDA2C File Offset: 0x003ECA2C
	[CompilerGenerated]
	public int ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x06004D8D RID: 19853 RVA: 0x003EDA70 File Offset: 0x003ECA70
	[CompilerGenerated]
	public void ᜀ(int A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06004D8E RID: 19854 RVA: 0x003EDAB4 File Offset: 0x003ECAB4
	internal void ᜀ(spr\u1B34 A_0)
	{
		try
		{
			switch (0)
			{
			default:
				for (;;)
				{
					A_0.ReadInt16();
					A_0.ReadInt16();
					A_0.ReadInt32();
					A_0.ReadInt16();
					int num = (int)A_0.ReadInt16();
					A_0.ReadInt16();
					this.ᜁ = A_0.ᜇ();
					this.ᜀ.Clear();
					int num2 = 0;
					int num3 = 6;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_017C;
						case 1:
							goto IL_00C1;
						case 2:
						{
							if (num2 >= num)
							{
								num3 = 0;
								continue;
							}
							if (true)
							{
							}
							int num4 = (int)A_0.ReadUInt16();
							int num5 = (int)A_0.ReadUInt16();
							int num6 = (int)A_0.ReadUInt16();
							int num7 = 0;
							num3 = 1;
							continue;
						}
						case 3:
						{
							int num4;
							int num7;
							if (num7 >= num4 / 2)
							{
								num3 = 5;
								continue;
							}
							int num8 = (int)A_0.ReadUInt16();
							int num9 = (int)A_0.ReadUInt16();
							int num5;
							int num6;
							this.ᜀ.Add(new RectangleF((float)num8, (float)num5, (float)(num9 - num8), (float)(num6 - num5)));
							num7++;
							num3 = 4;
							continue;
						}
						case 4:
							goto IL_00C1;
						case 5:
							A_0.ReadUInt16();
							num2++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_017C;
							default:
								if (false)
								{
								}
								num3 = 8;
								continue;
							}
							break;
						case 6:
							goto IL_0111;
						case 7:
							goto IL_0188;
						case 8:
							goto IL_0111;
						}
						break;
						IL_00C1:
						num3 = 3;
						continue;
						IL_0111:
						num3 = 2;
						continue;
						IL_017C:
						num3 = 7;
					}
				}
				IL_0188:
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06004D8F RID: 19855 RVA: 0x003EDC74 File Offset: 0x003ECC74
	internal void ᜀ(sprὯ A_0)
	{
		for (;;)
		{
			A_0.ReadInt32();
			A_0.ReadInt32();
			int num = A_0.ReadInt32();
			A_0.ReadInt32();
			this.ᜁ = A_0.ᜌ();
			this.ᜀ.Clear();
			int num2 = 0;
			if (true)
			{
			}
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return;
				case 1:
					goto IL_005F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						if (num2 >= num)
						{
							num3 = 0;
							continue;
						}
						this.ᜀ.Add(A_0.ᜌ());
						num2++;
						num3 = 3;
						continue;
					}
					break;
				case 3:
					goto IL_005F;
				}
				break;
				IL_005F:
				num3 = 2;
			}
		}
	}

	// Token: 0x04003834 RID: 14388
	private readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x04003835 RID: 14389
	private RectangleF ᜁ = RectangleF.Empty;

	// Token: 0x04003836 RID: 14390
	[CompilerGenerated]
	private int ᜂ;
}
