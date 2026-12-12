using System;
using System.IO;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020005E4 RID: 1508
internal abstract class spr\u2548 : spr\u1BAB
{
	// Token: 0x06002B77 RID: 11127 RVA: 0x002192B8 File Offset: 0x002182B8
	protected spr\u2548(spr\u2002 A_0, sprᤔ A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06002B78 RID: 11128 RVA: 0x002192D0 File Offset: 0x002182D0
	protected override spr\u24A6 ᜃ()
	{
		for (;;)
		{
			Stream stream = base.ᜨ().\u1712();
			stream.Position = (long)base.ᜨ().ᜐ();
			this.ᜀ = new sprὯ(stream);
			this.ᜁ = new spr\u25CF(this.ᜀ);
			this.ᜀ();
			int num = 11;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 8;
					continue;
				case 1:
					num = 2;
					continue;
				case 2:
					if (!base.ᜦ())
					{
						num = 10;
						continue;
					}
					goto IL_020F;
				case 3:
					goto IL_0169;
				case 4:
					if (this.ᜁ.ᜂ() >= 8L)
					{
						goto IL_01D6;
					}
					goto IL_020F;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D6;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						this.ᜁ();
						this.ᜁ.ᜀ();
						num = 15;
						continue;
					}
					break;
				case 6:
					if (stream.Position >= stream.Length)
					{
						num = 3;
						continue;
					}
					num = 7;
					continue;
				case 7:
					if (base.ᜤ().ᜃ())
					{
						num = 1;
						continue;
					}
					goto IL_01E6;
				case 8:
					if (this.ᜁ.ᜃ() != GdiEmfRecordType.EmfEOF)
					{
						num = 5;
						continue;
					}
					goto IL_020F;
				case 9:
					this.ᜁ.ᜁ();
					num = 4;
					continue;
				case 10:
					goto IL_01E6;
				case 11:
					goto IL_0145;
				case 12:
					if (this.ᜁ.ᜃ() != GdiEmfRecordType.None)
					{
						num = 0;
						continue;
					}
					goto IL_020F;
				case 13:
					if (stream.Position + 8L <= stream.Length)
					{
						num = 9;
						continue;
					}
					goto IL_020F;
				case 14:
					num = 12;
					continue;
				case 15:
					goto IL_0145;
				}
				break;
				IL_0145:
				num = 6;
				continue;
				IL_01D6:
				num = 14;
				continue;
				IL_01E6:
				num = 13;
			}
		}
		IL_0169:
		IL_020F:
		return this.ᜂ();
	}

	// Token: 0x06002B79 RID: 11129
	protected abstract void ᜀ();

	// Token: 0x06002B7A RID: 11130
	protected abstract void ᜁ();

	// Token: 0x06002B7B RID: 11131
	protected abstract spr\u24A6 ᜂ();

	// Token: 0x040022BD RID: 8893
	protected new sprὯ ᜀ;

	// Token: 0x040022BE RID: 8894
	protected spr\u25CF ᜁ;
}
