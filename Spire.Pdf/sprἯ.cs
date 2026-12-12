using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x0200051F RID: 1311
internal class sprἯ : spr\u21FC
{
	// Token: 0x060023A3 RID: 9123 RVA: 0x001BA90C File Offset: 0x001B990C
	public static spr\u1A8A ᜂ()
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
		spr_u1A8A.ᜁ(61441);
		return spr_u1A8A;
	}

	// Token: 0x060023A4 RID: 9124 RVA: 0x001BA964 File Offset: 0x001B9964
	protected override void ᜁ(BinaryReader A_0)
	{
		int num = 17;
		if (!spr\u1A8A.ᜀ(sprἯ.ᜂ(), A_0))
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
				throw new Exception(PdfNamedAction.b("ꢎ\ude90\uf592\uf394ﺖ滛ﺚ\udc9c\ued9e햠\ue1a2\uf6a4펦욨\ud9aa좬\uecae\udeb0\uddb2솴횶킸햺\ud8bc춾\ue6c0\ue3c2뛄돆믈뻊껌믎ꓐꇒ냔\uf7d6냘\ua8da\ufddc뇞軠韢엤釦裨蟪蓬诮", num));
			}
		}
	}

	// Token: 0x060023A5 RID: 9125 RVA: 0x001BA9CC File Offset: 0x001B99CC
	private void ᜀ(ref short A_0, sprᨲ A_1)
	{
		int num = 0;
		spr\u25A4 spr_u25A;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (spr_u25A.ᜋ() == null)
				{
					return;
				}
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
					num = 3;
					continue;
				}
				break;
			case 2:
				A_0 += 1;
				spr_u25A = A_1.ᜀ() as spr\u25A4;
				num = 1;
				continue;
			case 3:
				goto IL_00B6;
			case 4:
				goto IL_0054;
			}
			if (A_1.ᜀ() is spr\u25A4)
			{
				num = 2;
			}
			else
			{
				A_0 += 1;
				num = 4;
			}
		}
		IL_0054:
		return;
		IL_00B6:
		this.ᜀ(ref A_0, spr_u25A.ᜋ());
	}

	// Token: 0x060023A6 RID: 9126 RVA: 0x001BAA94 File Offset: 0x001B9A94
	protected override spr\u221C ᜀ()
	{
		switch (0)
		{
		default:
		{
			spr\u221C spr_u221C = sprἯ.ᜂ().ᜁ();
			BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream());
			short num = 0;
			IEnumerator enumerator = base.ᜃ().GetEnumerator();
			try
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 1;
							continue;
						}
						sprᨲ sprᨲ = (sprᨲ)enumerator.Current;
						this.ᜀ(ref num, sprᨲ);
						sprᨲ.ᜉ(binaryWriter);
						num2 = 4;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CA;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_00CA;
					}
					IL_0085:
					num2 = 0;
					continue;
					goto IL_0085;
				}
				IL_00CA:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							disposable.Dispose();
							num2 = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0114;
						case 2:
							goto IL_0112;
						}
						break;
					}
				}
				IL_0112:
				IL_0114:;
			}
			if (true)
			{
			}
			spr_u221C.ᜀ(binaryWriter.BaseStream.Length);
			spr_u221C.ᜀ(num);
			binaryWriter.Close();
			return spr_u221C;
		}
		}
	}

	// Token: 0x060023A7 RID: 9127 RVA: 0x001BABF8 File Offset: 0x001B9BF8
	protected override sprᲾ ᜁ()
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
		return new sprᨲ();
	}
}
