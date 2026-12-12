using System;
using System.Collections.Specialized;
using System.Drawing;
using System.Text;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x0200087D RID: 2173
internal class spr\u24DD : sprᡢ
{
	// Token: 0x060042F8 RID: 17144 RVA: 0x0035E8A0 File Offset: 0x0035D8A0
	private spr\u24DD(byte[] A_0)
		: base(new spr\u2002(A_0))
	{
	}

	// Token: 0x060042F9 RID: 17145 RVA: 0x0035E8BC File Offset: 0x0035D8BC
	internal static StringCollection ᜀ(byte[] A_0)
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
		spr\u24DD spr_u24DD = new spr\u24DD(A_0);
		return spr_u24DD.ᜀ();
	}

	// Token: 0x060042FA RID: 17146 RVA: 0x0035E904 File Offset: 0x0035D904
	private StringCollection ᜀ()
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
		this.ᜁ = new StringCollection();
		base.ᜀ(default(SizeF), false);
		return this.ᜁ;
	}

	// Token: 0x060042FB RID: 17147 RVA: 0x0035E964 File Offset: 0x0035D964
	protected override bool ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					base.ᜣ().ᜆ();
					num = 9;
					continue;
				case 2:
					return true;
				case 3:
				{
					int num2;
					if (num2 != 0)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					return true;
				}
				case 4:
				{
					int num3;
					string @string = Encoding.ASCII.GetString(base.ᜣ().ReadBytes(num3));
					this.ᜁ.Add(@string.Substring(0, @string.Length - 1));
					num = 2;
					continue;
				}
				case 5:
				{
					int num2;
					this.ᜁ.Add(Encoding.ASCII.GetString(base.ᜣ().ReadBytes(num2)));
					num = 11;
					continue;
				}
				case 6:
				{
					int num4 = (int)base.ᜣ().ReadInt16();
					int num3 = (int)base.ᜣ().ReadUInt16();
					num = 10;
					continue;
				}
				case 7:
				{
					base.ᜣ().ᜊ();
					int num2 = (int)base.ᜣ().ReadUInt16();
					int num5 = (int)base.ᜣ().ReadInt16();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E4;
					default:
						if (false)
						{
						}
						num = 8;
						continue;
					}
					break;
				}
				case 8:
				{
					int num5;
					if (num5 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01B0;
				}
				case 9:
					goto IL_01B0;
				case 10:
				{
					int num4;
					if (num4 == 15)
					{
						num = 4;
						continue;
					}
					return true;
				}
				case 11:
					return true;
				case 12:
					goto IL_01E4;
				}
				if (base.ᜡ().ᜅ() == GdiWmfRecordType.WmfEscape)
				{
					num = 6;
					continue;
				}
				num = 12;
				continue;
				IL_01B0:
				num = 3;
				continue;
				IL_01E4:
				if (base.ᜡ().ᜅ() != GdiWmfRecordType.WmfExtTextOut)
				{
					break;
				}
				num = 7;
			}
			return true;
		}
		}
	}

	// Token: 0x0400308C RID: 12428
	private new const int ᜀ = 15;

	// Token: 0x0400308D RID: 12429
	private new StringCollection ᜁ;
}
