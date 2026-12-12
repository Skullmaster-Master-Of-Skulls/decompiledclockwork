using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000B4B RID: 2891
internal class sprậ : spr\u1BA2
{
	// Token: 0x06005AA3 RID: 23203 RVA: 0x0048B07C File Offset: 0x0048A07C
	public sprậ(spr\u24A2 A_0)
		: base(A_0)
	{
		base.ᜅ();
		this.ᜂ();
	}

	// Token: 0x06005AA4 RID: 23204 RVA: 0x0048B09C File Offset: 0x0048A09C
	public override bool ᜁ()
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
		return true;
	}

	// Token: 0x06005AA5 RID: 23205 RVA: 0x0048B0D8 File Offset: 0x0048A0D8
	private void ᜂ()
	{
		IEnumerator enumerator = base.ᜄ().ᜋ().ᜂ()
			.GetEnumerator();
		try
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_00BC;
				case 2:
					goto IL_008C;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					spr\u2211 spr_u = (spr\u2211)enumerator.Current;
					base.ᜃ().ᜁ(spr_u.ᜁ(), spr_u.ᜃ());
					num = 2;
					continue;
				}
				}
				goto IL_003C;
				IL_008C:
				num = 4;
				continue;
				IL_003C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BC;
				default:
					if (false)
					{
					}
					goto IL_008C;
				}
			}
			IL_00BC:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00FC;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_00FE;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_00FC:
			IL_00FE:;
		}
	}

	// Token: 0x06005AA6 RID: 23206 RVA: 0x0048B200 File Offset: 0x0048A200
	protected override int ᜀ(int A_0)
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
		return A_0;
	}

	// Token: 0x06005AA7 RID: 23207 RVA: 0x0048B23C File Offset: 0x0048A23C
	public override void ᜀ(Stream A_0)
	{
		int num = 0;
		for (;;)
		{
			Stream stream;
			switch (num)
			{
			case 1:
				goto IL_0031;
			case 2:
				try
				{
					spr\u1CC6.ᜀ(stream, A_0);
					return;
				}
				finally
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_007B;
						case 2:
							goto IL_006B;
						}
						if (stream != null)
						{
							num = 2;
							continue;
						}
						goto IL_007B;
						IL_006B:
						((IDisposable)stream).Dispose();
						num = 1;
						continue;
						IL_007B:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006B;
						default:
							goto IL_0091;
						}
					}
					IL_0091:
					if (false)
					{
					}
				}
				goto IL_0098;
			}
			if (base.ᜄ().ᜄ())
			{
				num = 1;
				continue;
			}
			IL_0098:
			if (true)
			{
			}
			stream = base.ᜄ().\u171C().ᜁ();
			num = 2;
		}
		IL_0031:
		spr\u22D0 spr_u22D = new spr\u22D0();
		spr_u22D.ᜀ(base.ᜄ(), A_0);
	}

	// Token: 0x06005AA8 RID: 23208 RVA: 0x0048B338 File Offset: 0x0048A338
	public override Hashtable ᜀ()
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("햄\ue686ﮈ\uf88a\ue48c\ue18e\uf690뎒\uf294ﮖ\ue098\ueb9a\uf59c뾞얠슢톤욦覨쒪쮬辮ﺰ쎲킴\ud9b6\uedb8슺춼\udabe\ue9c0胂菄臆\ue0c8\uebcaꯌꃎ뿐\ua7d2\uf5d4뻖\uaad8ﯚ돜냞闠쏢雤鋦駨鯪苬鷮藰雲釴\ud9f6", num));
	}
}
