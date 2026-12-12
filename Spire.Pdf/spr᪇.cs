using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x0200064E RID: 1614
internal class spr᪇ : spr\u2048
{
	// Token: 0x06002E86 RID: 11910 RVA: 0x0024BDA0 File Offset: 0x0024ADA0
	public short ᜅ()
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

	// Token: 0x06002E87 RID: 11911 RVA: 0x0024BDE4 File Offset: 0x0024ADE4
	public void ᜀ(short A_0)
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

	// Token: 0x06002E88 RID: 11912 RVA: 0x0024BE28 File Offset: 0x0024AE28
	public spr᪇()
	{
		base.ᜀ(new spr\u221C());
	}

	// Token: 0x06002E89 RID: 11913 RVA: 0x0024BE48 File Offset: 0x0024AE48
	public static spr\u1A8A ᜁ()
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
		spr\u1A8A spr_u1A8A = new spr\u1A8A();
		spr_u1A8A.ᜃ(0);
		spr_u1A8A.ᜀ(1130);
		spr_u1A8A.ᜀ(1131);
		spr_u1A8A.ᜀ(1762);
		spr_u1A8A.ᜀ(1763);
		spr_u1A8A.ᜁ(61469);
		return spr_u1A8A;
	}

	// Token: 0x06002E8A RID: 11914 RVA: 0x0024BEC8 File Offset: 0x0024AEC8
	public virtual spr\u1A8A ᜃ()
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
		return spr᪇.ᜁ();
	}

	// Token: 0x06002E8B RID: 11915 RVA: 0x0024BF08 File Offset: 0x0024AF08
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜁ(A_0);
			base.ᜈ().ᜉ(A_0);
			base.ᜀ(A_0.ReadBytes(16));
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0096;
				case 1:
					if (true)
					{
					}
					base.ᜂ(A_0.ReadBytes(16));
					num = 0;
					continue;
				case 2:
					if (!this.ᜀ())
					{
						goto IL_0098;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0096;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0096:
		IL_0098:
		this.ᜀ(sprῖ.ᜀ(A_0));
		base.ᜁ(A_0.ReadBytes((int)base.ᜈ().ᜁ()));
	}

	// Token: 0x06002E8C RID: 11916 RVA: 0x0024BFD4 File Offset: 0x0024AFD4
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
		{
			long position;
			for (;;)
			{
				spr\u1A8A spr_u1A8A = this.ᜃ();
				spr_u1A8A.ᜁ(this.ᜄ());
				base.ᜀ(spr_u1A8A.ᜁ());
				position = A_0.BaseStream.Position;
				base.ᜈ().ᜉ(A_0);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (base.ᜇ() != null)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						goto IL_00A4;
					case 1:
						A_0.Write(base.ᜇ());
						num = 5;
						continue;
					case 2:
						A_0.Write(base.ᜆ());
						num = 3;
						continue;
					case 3:
						goto IL_00A2;
					case 4:
						if (base.ᜆ() != null)
						{
							num = 2;
							continue;
						}
						goto IL_0106;
					case 5:
						goto IL_00A4;
					}
					break;
					IL_00A4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 4;
						break;
					}
				}
			}
			IL_00A2:
			IL_0106:
			sprῖ.ᜀ(A_0, this.ᜅ());
			long position2 = A_0.BaseStream.Position;
			A_0.Write(base.ᜉ());
			long position3 = A_0.BaseStream.Position;
			A_0.BaseStream.Position = position;
			base.ᜈ().ᜀ(position3 - position2 + (long)this.ᜂ());
			base.ᜈ().ᜉ(A_0);
			A_0.BaseStream.Position = position3;
			return;
		}
		}
	}

	// Token: 0x06002E8D RID: 11917 RVA: 0x0024C154 File Offset: 0x0024B154
	protected override bool ᜀ()
	{
		while (base.ᜈ().ᜃ() == 1131)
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
				return true;
			}
		}
		if (true)
		{
		}
		return base.ᜈ().ᜃ() == 1763;
	}

	// Token: 0x06002E8E RID: 11918 RVA: 0x0024C1B8 File Offset: 0x0024B1B8
	protected virtual int ᜂ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				if (base.ᜈ().ᜃ() != 1762)
				{
					num = 1;
					continue;
				}
				return 17;
			case 1:
				goto IL_0073;
			case 3:
				num = 0;
				continue;
			}
			if (base.ᜈ().ᜃ() == 1130)
			{
				return 17;
			}
			num = 3;
		}
		IL_0073:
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
		return 33;
	}

	// Token: 0x06002E8F RID: 11919 RVA: 0x0024C258 File Offset: 0x0024B258
	protected virtual short ᜄ()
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
		return base.ᜈ().ᜃ();
	}

	// Token: 0x06002E90 RID: 11920 RVA: 0x0024C2A0 File Offset: 0x0024B2A0
	protected override void ᜁ(BinaryReader A_0)
	{
		int num = 13;
		while (spr\u1A8A.ᜀ(spr᪇.ᜁ(), A_0))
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
				return;
			}
		}
		throw new Exception(PdfNamedAction.b("겊슌\ue98e\uf790朗\uf694\uf296\ud898\ue99a\ue99c\udd9e춠쪢햤\ueda6令\ueeaa\ueaac袮醰삲솴얶첸\ud8ba즼쪾돀ꛂ\ue5c4껆뫈\uebcaꏌꃎꗐ\uf3d2ꏔ뛖뗘닚맜", num));
	}

	// Token: 0x040026A3 RID: 9891
	private new short ᜀ;
}
