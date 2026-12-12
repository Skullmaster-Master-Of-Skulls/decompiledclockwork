using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020004A5 RID: 1189
internal class spr\u24E1 : sprᲾ
{
	// Token: 0x0600202B RID: 8235 RVA: 0x0019369C File Offset: 0x0019269C
	public static spr\u1A8A ᜀ()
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
		spr\u1A8A spr_u1A8A = new spr\u1A8A();
		spr_u1A8A.ᜃ(15);
		spr_u1A8A.ᜁ(0);
		spr_u1A8A.ᜁ(61442);
		return spr_u1A8A;
	}

	// Token: 0x0600202C RID: 8236 RVA: 0x001936F8 File Offset: 0x001926F8
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 14;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (spr\u1A8A.ᜀ(spr\u1D5B.ᜁ(A_0), A_0))
				{
					num2 = 3;
					continue;
				}
				goto IL_00FA;
			case 1:
				this.ᜄ = new sprὐ();
				this.ᜄ.ᜉ(A_0);
				num2 = 2;
				continue;
			case 2:
				goto IL_0086;
			case 3:
				this.ᜅ = new spr\u1D5B();
				this.ᜅ.ᜉ(A_0);
				num2 = 6;
				continue;
			case 4:
				if (spr\u1A8A.ᜀ(spr\u1AA3.ᜀ(), A_0))
				{
					num2 = 17;
					continue;
				}
				return;
			case 5:
				goto IL_01AF;
			case 6:
				goto IL_00FA;
			case 7:
				goto IL_0081;
			case 8:
				goto IL_0223;
			case 10:
				this.ᜁ = new spr\u2161();
				this.ᜁ.ᜉ(A_0);
				num2 = 18;
				continue;
			case 11:
				if (spr\u1A8A.ᜀ(spr\u2161.ᜀ(), A_0))
				{
					goto IL_0151;
				}
				goto IL_01D7;
			case 12:
				this.ᜂ = new spr\u196E();
				this.ᜂ.ᜉ(A_0);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0151;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 13:
				this.ᜃ = new spr\u20CA();
				this.ᜃ.ᜉ(A_0);
				num2 = 8;
				continue;
			case 14:
				if (spr\u1A8A.ᜀ(spr\u20CA.ᜂ(), A_0))
				{
					num2 = 13;
					continue;
				}
				goto IL_0223;
			case 15:
				if (spr\u1A8A.ᜀ(sprὐ.ᜀ(), A_0))
				{
					num2 = 1;
					continue;
				}
				goto IL_0086;
			case 16:
				return;
			case 17:
				this.ᜆ = new spr\u1AA3();
				this.ᜆ.ᜀ(A_0);
				num2 = 16;
				continue;
			case 18:
				goto IL_01D7;
			case 19:
				if (spr\u1A8A.ᜀ(spr\u196E.ᜂ(), A_0))
				{
					num2 = 12;
					continue;
				}
				goto IL_01AF;
			}
			if (!spr\u1A8A.ᜀ(spr\u24E1.ᜀ(), A_0))
			{
				num2 = 7;
				continue;
			}
			this.ᜀ.ᜉ(A_0);
			num2 = 11;
			continue;
			IL_0086:
			num2 = 0;
			continue;
			IL_00FA:
			if (true)
			{
			}
			num2 = 4;
			continue;
			IL_0151:
			num2 = 10;
			continue;
			IL_01AF:
			num2 = 14;
			continue;
			IL_01D7:
			num2 = 19;
			continue;
			IL_0223:
			num2 = 15;
		}
		IL_0081:
		throw new Exception(PdfNamedAction.b("ꮋ속\uf68f\uf491ﶓ\uf595ﶗ\udb99\uee9b\uea9d\ue49f얡\ue7a3즥욧\udea9춫잭\udeafힱ욳醵颷즹좻첽떿ꇁ냃독뫇꿉\ueccbꟍꏏ\uf2d1뫓맕곗龎ꫛ뿝賟诡胣", num));
	}

	// Token: 0x0600202D RID: 8237 RVA: 0x001939B4 File Offset: 0x001929B4
	protected override void ᜀ(BinaryWriter A_0)
	{
		long position;
		for (;;)
		{
			this.ᜀ = spr\u24E1.ᜀ().ᜁ();
			position = A_0.BaseStream.Position;
			this.ᜀ.ᜉ(A_0);
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_012A;
				case 1:
					goto IL_00C5;
				case 2:
					this.ᜃ.ᜉ(A_0);
					num = 1;
					continue;
				case 3:
					this.ᜂ.ᜉ(A_0);
					num = 9;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014D;
					default:
						if (false)
						{
						}
						if (this.ᜄ != null)
						{
							num = 15;
							continue;
						}
						goto IL_0098;
					}
					break;
				case 5:
					this.ᜅ.ᜉ(A_0);
					num = 0;
					continue;
				case 6:
					if (this.ᜂ != null)
					{
						num = 3;
						continue;
					}
					goto IL_01F1;
				case 7:
					goto IL_0098;
				case 8:
					if (this.ᜆ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0214;
				case 9:
					if (true)
					{
					}
					goto IL_01F1;
				case 10:
					if (this.ᜁ != null)
					{
						num = 16;
						continue;
					}
					goto IL_0104;
				case 11:
					goto IL_0196;
				case 12:
					goto IL_0104;
				case 13:
					this.ᜆ.ᜀ(A_0);
					num = 11;
					continue;
				case 14:
					if (this.ᜃ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00C5;
				case 15:
					this.ᜄ.ᜉ(A_0);
					num = 7;
					continue;
				case 16:
					goto IL_014D;
				case 17:
					if (this.ᜅ != null)
					{
						num = 5;
						continue;
					}
					goto IL_012A;
				}
				break;
				IL_0098:
				num = 17;
				continue;
				IL_00C5:
				num = 4;
				continue;
				IL_0104:
				num = 6;
				continue;
				IL_012A:
				num = 8;
				continue;
				IL_014D:
				this.ᜁ.ᜉ(A_0);
				num = 12;
				continue;
				IL_01F1:
				num = 14;
			}
		}
		IL_0196:
		IL_0214:
		long position2 = A_0.BaseStream.Position;
		A_0.BaseStream.Position = position;
		this.ᜀ.ᜀ(position2 - position - 8L);
		this.ᜀ.ᜉ(A_0);
		A_0.BaseStream.Position = position2;
	}

	// Token: 0x04001B9D RID: 7069
	internal new spr\u221C ᜀ = new spr\u221C();

	// Token: 0x04001B9E RID: 7070
	internal spr\u2161 ᜁ;

	// Token: 0x04001B9F RID: 7071
	internal spr\u196E ᜂ;

	// Token: 0x04001BA0 RID: 7072
	internal spr\u20CA ᜃ;

	// Token: 0x04001BA1 RID: 7073
	internal sprὐ ᜄ;

	// Token: 0x04001BA2 RID: 7074
	internal spr\u1D5B ᜅ;

	// Token: 0x04001BA3 RID: 7075
	internal spr\u1AA3 ᜆ;
}
