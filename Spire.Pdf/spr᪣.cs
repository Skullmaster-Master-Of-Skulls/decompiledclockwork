using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000B1D RID: 2845
internal class spr\u1AA3
{
	// Token: 0x06005921 RID: 22817 RVA: 0x0047C1C8 File Offset: 0x0047B1C8
	public spr\u221C ᜁ()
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

	// Token: 0x06005922 RID: 22818 RVA: 0x0047C20C File Offset: 0x0047B20C
	public void ᜀ(spr\u221C A_0)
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

	// Token: 0x06005923 RID: 22819 RVA: 0x0047C250 File Offset: 0x0047B250
	public ArrayList ᜂ()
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
		return this.ᜁ;
	}

	// Token: 0x06005924 RID: 22820 RVA: 0x0047C294 File Offset: 0x0047B294
	public static spr\u1A8A ᜀ()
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
		spr_u1A8A.ᜃ(15);
		spr_u1A8A.ᜁ(61445);
		return spr_u1A8A;
	}

	// Token: 0x06005925 RID: 22821 RVA: 0x0047C2EC File Offset: 0x0047B2EC
	public void ᜀ(BinaryReader A_0)
	{
		int num = 15;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00E3:
			num2 = 0;
			break;
		default:
			if (false)
			{
			}
			num2 = 5;
			break;
		}
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (true)
				{
				}
				goto IL_00CA;
			case 2:
			{
				if (num3 >= (int)this.ᜁ().ᜃ())
				{
					goto IL_00E3;
				}
				sprᲆ sprᲆ = new sprᲆ();
				sprᲆ.ᜉ(A_0);
				this.ᜂ().Add(sprᲆ);
				num3++;
				num2 = 3;
				continue;
			}
			case 3:
				goto IL_00CA;
			case 4:
				goto IL_006C;
			}
			if (!spr\u1A8A.ᜀ(spr\u1AA3.ᜀ(), A_0))
			{
				num2 = 4;
				continue;
			}
			this.ᜁ().ᜉ(A_0);
			num3 = 0;
			num2 = 1;
			continue;
			IL_00CA:
			num2 = 2;
		}
		IL_006C:
		throw new Exception(PdfNamedAction.b("ꪌ삎\uf790\uf592ﲔ\uf496ﲘ\uda9a\uef9c\ueb9e\uf2a0첢즤톦첨\ud9aa\ueeac삮\udfb0잲풴\udeb6ힸ\udeba쾼颾\ue1c0냂뇄뗆볈\ua8ca만뫎ꏐ뛒\uf5d4뻖\uaad8ﯚ돜냞闠쏢鏤蛦藨苪觬", num));
	}

	// Token: 0x06005926 RID: 22822 RVA: 0x0047C3EC File Offset: 0x0047B3EC
	public void ᜀ(BinaryWriter A_0)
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
			switch (0)
			{
			}
			break;
		}
		this.ᜀ(spr\u1AA3.ᜀ().ᜁ());
		this.ᜁ().ᜀ((short)this.ᜂ().Count);
		long position = A_0.BaseStream.Position;
		this.ᜁ().ᜉ(A_0);
		IEnumerator enumerator = this.ᜂ().GetEnumerator();
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_00EA;
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					sprᲆ sprᲆ = (sprᲆ)enumerator.Current;
					sprᲆ.ᜉ(A_0);
					num = 2;
					continue;
				}
				case 4:
					num = 1;
					continue;
				}
				IL_00C5:
				num = 3;
				continue;
				goto IL_00C5;
			}
			IL_00EA:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (disposable != null)
						{
							num = 1;
							continue;
						}
						goto IL_0133;
					case 1:
						disposable.Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0131;
					}
					break;
				}
			}
			IL_0131:
			IL_0133:;
		}
		long position2 = A_0.BaseStream.Position;
		A_0.BaseStream.Position = position;
		this.ᜁ().ᜀ(position2 - position - 8L);
		this.ᜁ().ᜉ(A_0);
		A_0.BaseStream.Position = position2;
	}

	// Token: 0x04003EA3 RID: 16035
	private spr\u221C ᜀ = new spr\u221C();

	// Token: 0x04003EA4 RID: 16036
	private ArrayList ᜁ = new ArrayList();
}
