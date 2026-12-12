using System;
using System.Drawing;
using System.IO;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020004D2 RID: 1234
internal class spr\u20FF : sprᡢ
{
	// Token: 0x0600213D RID: 8509 RVA: 0x0019CEBC File Offset: 0x0019BEBC
	public spr\u20FF(spr\u2002 A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600213E RID: 8510 RVA: 0x0019CED0 File Offset: 0x0019BED0
	internal byte[] ᜀ()
	{
		byte[] array;
		for (;;)
		{
			this.ᜁ = new MemoryStream();
			base.ᜀ(default(SizeF), false);
			array = this.ᜁ.ToArray();
			spr\u1CC6.ᜀ(this.ᜁ);
			this.ᜁ = null;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					if (array.Length > 0)
					{
						num = 2;
						continue;
					}
					goto IL_00BA;
				case 2:
					goto IL_00B8;
				case 3:
					if (true)
					{
					}
					if (this.ᜂ)
					{
						num = 0;
						continue;
					}
					goto IL_00BA;
				}
				break;
			}
		}
		return array;
		IL_00B8:
		return array;
		IL_00BA:
		return null;
	}

	// Token: 0x0600213F RID: 8511 RVA: 0x0019CF98 File Offset: 0x0019BF98
	protected override bool ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			int num3;
			int num5;
			int num6;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 != 65536)
					{
						num = 8;
						continue;
					}
					base.ᜣ().ReadUInt16();
					base.ᜣ().ReadInt32();
					num3 = base.ᜣ().ReadInt32();
					int num4 = base.ᜣ().ReadInt32();
					num5 = base.ᜣ().ReadInt32();
					num6 = base.ᜣ().ReadInt32();
					byte[] array = base.ᜣ().ReadBytes(num4);
					this.ᜁ.Write(array, 0, array.Length);
					this.ᜀ++;
					num = 7;
					continue;
				}
				case 1:
					goto IL_015F;
				case 2:
				{
					if (true)
					{
					}
					GdiEscape gdiEscape = (GdiEscape)base.ᜣ().ReadInt16();
					num = 10;
					continue;
				}
				case 3:
					num = 0;
					continue;
				case 4:
				{
					int num7;
					if (num7 == 1)
					{
						num = 3;
						continue;
					}
					return false;
				}
				case 6:
					num = 4;
					continue;
				case 7:
					goto IL_0100;
				case 8:
					goto IL_0211;
				case 9:
				{
					int num8;
					if (num8 == 1128680791)
					{
						num = 6;
						continue;
					}
					return false;
				}
				case 10:
				{
					GdiEscape gdiEscape;
					if (gdiEscape != GdiEscape.MetaEscapeEnhancedMetafile)
					{
						num = 1;
						continue;
					}
					base.ᜣ().ReadUInt16();
					int num8 = base.ᜣ().ReadInt32();
					int num7 = base.ᜣ().ReadInt32();
					int num2 = base.ᜣ().ReadInt32();
					num = 9;
					continue;
				}
				}
				if (base.ᜡ().ᜅ() != GdiWmfRecordType.WmfEscape)
				{
					return false;
				}
				num = 2;
			}
			IL_0100:
			this.ᜂ = (long)num6 == this.ᜁ.Length && num5 == 0 && num3 == this.ᜀ;
			return this.ᜁ.Length < (long)num6;
			IL_015F:
			return false;
			IL_0211:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return false;
			default:
				if (false)
				{
				}
				return false;
			}
			return false;
		}
		}
	}

	// Token: 0x04001CD0 RID: 7376
	private new int ᜀ;

	// Token: 0x04001CD1 RID: 7377
	private new MemoryStream ᜁ;

	// Token: 0x04001CD2 RID: 7378
	private bool ᜂ;
}
