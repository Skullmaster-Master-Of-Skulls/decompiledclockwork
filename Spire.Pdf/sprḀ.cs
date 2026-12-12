using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000521 RID: 1313
internal class sprḀ : spr\u2048
{
	// Token: 0x060023B4 RID: 9140 RVA: 0x001BAE80 File Offset: 0x001B9E80
	internal sprᡁ ᜄ()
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

	// Token: 0x060023B5 RID: 9141 RVA: 0x001BAEC4 File Offset: 0x001B9EC4
	internal sprḀ()
	{
		base.ᜀ(new spr\u221C());
		this.ᜀ = new sprᡁ();
	}

	// Token: 0x060023B6 RID: 9142 RVA: 0x001BAEF0 File Offset: 0x001B9EF0
	public static spr\u1A8A ᜁ()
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
		spr_u1A8A.ᜃ(0);
		spr_u1A8A.ᜀ(980);
		spr_u1A8A.ᜀ(981);
		spr_u1A8A.ᜁ(61466);
		return spr_u1A8A;
	}

	// Token: 0x060023B7 RID: 9143 RVA: 0x001BAF5C File Offset: 0x001B9F5C
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_0030:
			this.ᜁ(A_0);
			base.ᜈ().ᜉ(A_0);
			base.ᜀ(A_0.ReadBytes(16));
			for (;;)
			{
				IL_0051:
				int num = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0051;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							if (this.ᜀ())
							{
								num = 1;
								continue;
							}
							goto IL_0098;
						case 1:
							base.ᜂ(A_0.ReadBytes(16));
							if (true)
							{
							}
							num = 2;
							continue;
						case 2:
							goto IL_008C;
						}
						goto IL_0030;
					}
				}
			}
		}
		IL_008C:
		IL_0098:
		this.ᜄ().ᜉ(A_0);
		base.ᜁ(A_0.ReadBytes((int)base.ᜈ().ᜁ()));
	}

	// Token: 0x060023B8 RID: 9144 RVA: 0x001BB028 File Offset: 0x001BA028
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
		{
			long position;
			for (;;)
			{
				spr\u1A8A spr_u1A8A = sprḀ.ᜁ();
				spr_u1A8A.ᜁ(this.ᜃ());
				base.ᜀ(spr_u1A8A.ᜁ());
				position = A_0.BaseStream.Position;
				base.ᜈ().ᜉ(A_0);
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A3;
					case 1:
						goto IL_0103;
					case 2:
						if (base.ᜆ() == null)
						{
							goto IL_0105;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0103;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 3:
						if (true)
						{
						}
						A_0.Write(base.ᜇ());
						num = 1;
						continue;
					case 4:
						if (base.ᜇ() != null)
						{
							num = 3;
							continue;
						}
						goto IL_00A5;
					case 5:
						A_0.Write(base.ᜆ());
						num = 0;
						continue;
					}
					break;
					IL_00A5:
					num = 2;
					continue;
					IL_0103:
					goto IL_00A5;
				}
			}
			IL_00A3:
			IL_0105:
			this.ᜄ().ᜉ(A_0);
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

	// Token: 0x060023B9 RID: 9145 RVA: 0x001BB1A4 File Offset: 0x001BA1A4
	protected virtual short ᜃ()
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (base.ᜆ() != null)
				{
					num = 1;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 1:
				goto IL_0042;
			case 2:
				goto IL_0051;
			case 3:
				goto IL_0049;
			case 4:
				num = 0;
				continue;
			}
			if (base.ᜇ() != null)
			{
				num = 4;
				continue;
			}
			IL_0049:
			num = 2;
		}
		IL_0042:
		short num2 = 981;
		goto IL_00A3;
		IL_0051:
		num2 = 980;
		IL_00A3:
		return num2;
	}

	// Token: 0x060023BA RID: 9146 RVA: 0x001BB258 File Offset: 0x001BA258
	protected virtual int ᜂ()
	{
		if (base.ᜈ().ᜃ() != 980)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return 66;
			}
		}
		return 50;
	}

	// Token: 0x060023BB RID: 9147 RVA: 0x001BB2AC File Offset: 0x001BA2AC
	protected override bool ᜀ()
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
		return base.ᜈ().ᜃ() == 981;
	}

	// Token: 0x060023BC RID: 9148 RVA: 0x001BB2FC File Offset: 0x001BA2FC
	protected override void ᜁ(BinaryReader A_0)
	{
		int num = 4;
		if (!spr\u1A8A.ᜀ(sprḀ.ᜁ(), A_0))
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
				throw new Exception(PdfNamedAction.b("ꖁ쮃\ue085\uee87\ue389\uef8b\ueb8d톏\ue091\ue093풕\uf497\uf399\uec9b\udb9d춟쒡莣蚥\udba7\udea9\udeab\udbad펯욱솳쒵\uddb7骹햻춽\ue0bf곁ꯃ닅\ue8c7볉귋ꋍ맏뛑", num));
			}
		}
	}

	// Token: 0x04001DFB RID: 7675
	private new sprᡁ ᜀ;
}
