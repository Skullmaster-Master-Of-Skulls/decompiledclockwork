using System;
using System.Drawing;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player.MfObjects;

// Token: 0x020009DC RID: 2524
internal class sprῂ : spr\u1D6A
{
	// Token: 0x06004D91 RID: 19857 RVA: 0x003EDD74 File Offset: 0x003ECD74
	internal sprῂ()
	{
		int num = 19;
		base..ctor();
		this.ᜇ = 0;
		this.ᜃ = 0;
		this.ᜋ = 0;
		this.ᜅ = FontStyle.Regular;
		this.ᜈ = false;
		this.ᜊ = false;
		this.ᜉ = false;
		this.ᜄ = PdfNamedAction.b("\udc90朗\uf694\ue596\uf698\ue89a\uf29c咽햠莢\uf6a4욦잨\ud8aa趬ﲮ풰솲\udcb4톶", num);
	}

	// Token: 0x06004D92 RID: 19858 RVA: 0x003EDDD8 File Offset: 0x003ECDD8
	internal Encoding ᜄ()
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
		int num = spr\u1934.ᜀ(this.ᜉ(), 1252);
		return Encoding.GetEncoding(num);
	}

	// Token: 0x06004D93 RID: 19859 RVA: 0x003EDE2C File Offset: 0x003ECE2C
	internal float ᜆ()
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
		return (float)this.ᜃ / 10f;
	}

	// Token: 0x06004D94 RID: 19860 RVA: 0x003EDE74 File Offset: 0x003ECE74
	internal string ᜅ()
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
		return this.ᜄ;
	}

	// Token: 0x06004D95 RID: 19861 RVA: 0x003EDEB8 File Offset: 0x003ECEB8
	internal void ᜁ(string A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06004D96 RID: 19862 RVA: 0x003EDEFC File Offset: 0x003ECEFC
	internal int ᜉ()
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

	// Token: 0x06004D97 RID: 19863 RVA: 0x003EDF40 File Offset: 0x003ECF40
	MfGdiObjectType spr\u1D6A.ᜇ()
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
		return MfGdiObjectType.Font;
	}

	// Token: 0x06004D98 RID: 19864 RVA: 0x003EDF7C File Offset: 0x003ECF7C
	public int ᜈ()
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

	// Token: 0x06004D99 RID: 19865 RVA: 0x003EDFC0 File Offset: 0x003ECFC0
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
		this.ᜆ = A_0;
	}

	// Token: 0x06004D9A RID: 19866 RVA: 0x003EE004 File Offset: 0x003ED004
	internal void ᜀ(spr\u1B34 A_0)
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
		this.ᜇ = (int)A_0.ReadInt16();
		A_0.ReadInt16();
		this.ᜃ = (int)A_0.ReadInt16();
		A_0.ReadInt16();
		this.ᜋ = (int)A_0.ReadInt16();
		this.ᜈ = A_0.ReadBoolean();
		this.ᜊ = A_0.ReadBoolean();
		this.ᜉ = A_0.ReadBoolean();
		this.ᜂ = (int)A_0.ReadByte();
		A_0.ReadByte();
		A_0.ReadByte();
		A_0.ReadByte();
		A_0.ReadByte();
		this.ᜀ(A_0.ᜀ(32, this.ᜄ()));
	}

	// Token: 0x06004D9B RID: 19867 RVA: 0x003EE0D4 File Offset: 0x003ED0D4
	internal void ᜀ(sprὯ A_0)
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
		this.ᜆ = A_0.ReadInt32();
		this.ᜇ = A_0.ReadInt32();
		A_0.ReadInt32();
		this.ᜃ = A_0.ReadInt32();
		A_0.ReadInt32();
		this.ᜋ = A_0.ReadInt32();
		this.ᜈ = A_0.ReadBoolean();
		this.ᜊ = A_0.ReadBoolean();
		this.ᜉ = A_0.ReadBoolean();
		this.ᜂ = (int)A_0.ReadByte();
		A_0.ReadByte();
		A_0.ReadByte();
		A_0.ReadByte();
		A_0.ReadByte();
		this.ᜀ(A_0.ᜀ(32));
	}

	// Token: 0x06004D9C RID: 19868 RVA: 0x003EE1A8 File Offset: 0x003ED1A8
	private void ᜀ(string A_0)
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
		A_0 = spr\u1CC6.ᜀ(A_0);
		A_0 = spr\u1DFD.ᜁ(A_0);
		this.ᜄ = A_0;
		this.ᜂ();
	}

	// Token: 0x06004D9D RID: 19869 RVA: 0x003EE200 File Offset: 0x003ED200
	private void ᜂ()
	{
		int num = 15;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				this.ᜇ = spr\u2109.ᜂ((double)this.ᜇ * 0.8);
				this.ᜄ = this.ᜄ.Substring(1, this.ᜄ.Length - 1);
				num2 = 2;
				continue;
			case 2:
				goto IL_0098;
			}
			if (true)
			{
			}
			if (!this.ᜄ.StartsWith(PdfNamedAction.b("춌", num)))
			{
				break;
			}
			num2 = 1;
		}
		IL_0098:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0098;
		default:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004D9E RID: 19870 RVA: 0x003EE2D0 File Offset: 0x003ED2D0
	internal sprᝊ ᜃ()
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return spr\u1ABE.ᜁ().ᜀ(this.ᜄ, this.ᜀ(), this.ᜁ(), PdfNamedAction.b("즃\uef85\ueb87\uf889\ue38bﶍﾏ\uf491\ue093뚕쮗ﮙ\uf29b\ued9d肟\uf1a1솣풥솧첩", num));
	}

	// Token: 0x06004D9F RID: 19871 RVA: 0x003EE340 File Offset: 0x003ED340
	private FontStyle ᜁ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00DC;
				case 1:
					if (true)
					{
					}
					this.ᜅ |= FontStyle.Italic;
					num = 4;
					continue;
				case 2:
					this.ᜅ |= FontStyle.Underline;
					num = 0;
					continue;
				case 4:
					goto IL_0106;
				case 5:
					this.ᜅ |= FontStyle.Strikeout;
					num = 11;
					continue;
				case 6:
					goto IL_0144;
				case 7:
					if (this.ᜊ)
					{
						num = 2;
						continue;
					}
					goto IL_00DC;
				case 8:
					goto IL_0074;
				case 9:
					if (this.ᜉ)
					{
						num = 5;
						continue;
					}
					goto IL_018C;
				case 10:
					if (this.ᜋ >= 700)
					{
						num = 12;
						continue;
					}
					goto IL_0144;
				case 11:
					goto IL_0142;
				case 12:
					this.ᜅ |= FontStyle.Bold;
					num = 6;
					continue;
				case 13:
					if (this.ᜈ)
					{
						num = 1;
						continue;
					}
					goto IL_0106;
				}
				if (this.ᜅ != FontStyle.Regular)
				{
					num = 8;
					continue;
				}
				num = 10;
				continue;
				IL_00DC:
				num = 9;
				continue;
				IL_0106:
				num = 7;
				continue;
				IL_0144:
				num = 13;
			}
			IL_0074:
			break;
			IL_0142:
			IL_018C:
			return this.ᜅ;
		}
		}
		return this.ᜅ;
	}

	// Token: 0x06004DA0 RID: 19872 RVA: 0x003EE4E0 File Offset: 0x003ED4E0
	private float ᜀ()
	{
		while (this.ᜇ != 0)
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
				return (float)Math.Abs(this.ᜇ);
			}
		}
		return 12f;
	}

	// Token: 0x04003837 RID: 14391
	public const string ᜀ = "Microsoft Sans Serif";

	// Token: 0x04003838 RID: 14392
	public const float ᜁ = 12f;

	// Token: 0x04003839 RID: 14393
	private int ᜂ;

	// Token: 0x0400383A RID: 14394
	private int ᜃ;

	// Token: 0x0400383B RID: 14395
	private string ᜄ;

	// Token: 0x0400383C RID: 14396
	private FontStyle ᜅ;

	// Token: 0x0400383D RID: 14397
	private int ᜆ;

	// Token: 0x0400383E RID: 14398
	private int ᜇ;

	// Token: 0x0400383F RID: 14399
	private bool ᜈ;

	// Token: 0x04003840 RID: 14400
	private bool ᜉ;

	// Token: 0x04003841 RID: 14401
	private bool ᜊ;

	// Token: 0x04003842 RID: 14402
	private int ᜋ;
}
