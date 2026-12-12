using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

// Token: 0x02000622 RID: 1570
internal class sprᩏ : spr\u1C3E, sprᵭ, IDisposable
{
	// Token: 0x06002CFF RID: 11519 RVA: 0x00229CE4 File Offset: 0x00228CE4
	internal MemoryStream ᜆ()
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

	// Token: 0x06002D00 RID: 11520 RVA: 0x00229D28 File Offset: 0x00228D28
	internal void ᜀ(MemoryStream A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002D01 RID: 11521 RVA: 0x00229D6C File Offset: 0x00228D6C
	internal byte[] ᜃ()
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
		return this.ᜂ.ToArray();
	}

	// Token: 0x06002D02 RID: 11522 RVA: 0x00229DB4 File Offset: 0x00228DB4
	internal void ᜁ(byte[] A_0)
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
		this.ᜂ.SetLength(0L);
		this.ᜂ.Write(A_0, 0, A_0.Length);
		base.\u1718();
	}

	// Token: 0x06002D03 RID: 11523 RVA: 0x00229E14 File Offset: 0x00228E14
	internal bool ᜈ()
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
		return this.ᜅ;
	}

	// Token: 0x06002D04 RID: 11524 RVA: 0x00229E58 File Offset: 0x00228E58
	internal void ᜀ(bool A_0)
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
		this.ᜅ = A_0;
		base.\u1718();
	}

	// Token: 0x06002D05 RID: 11525 RVA: 0x00229EA0 File Offset: 0x00228EA0
	internal sprᩏ()
	{
		this.ᜂ = new MemoryStream(100);
		this.ᜅ = true;
	}

	// Token: 0x06002D06 RID: 11526 RVA: 0x00229EC8 File Offset: 0x00228EC8
	internal sprᩏ(spr\u1C3E A_0, byte[] A_1)
		: base(A_0)
	{
		this.ᜂ = new MemoryStream(A_1.Length);
		this.ᜁ(A_1);
		this.ᜅ = false;
	}

	// Token: 0x06002D07 RID: 11527 RVA: 0x00229EF8 File Offset: 0x00228EF8
	public void ᜇ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006E:
			num = 0;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_0038:
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_005A;
			case 2:
				if (true)
				{
				}
				break;
			}
			if (this.ᜂ == null)
			{
				return;
			}
			num = 1;
		}
		IL_005A:
		this.ᜂ.Dispose();
		this.ᜂ = null;
		goto IL_006E;
		IL_0020:
		if (false)
		{
		}
		num = 2;
		goto IL_0038;
	}

	// Token: 0x06002D08 RID: 11528 RVA: 0x00229F80 File Offset: 0x00228F80
	public static byte[] ᜁ(Stream A_0)
	{
		int num = 0;
		while (A_0 != null)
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
				return sprᩏ.ᜀ(A_0, false);
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("ൽ\uf47f\uf081\ue183\ue785\ue587", num));
	}

	// Token: 0x06002D09 RID: 11529 RVA: 0x00229FE4 File Offset: 0x00228FE4
	public static byte[] ᜀ(Stream A_0, bool A_1)
	{
		int num = 2;
		int num2 = 9;
		long position;
		long num4;
		for (;;)
		{
			long num3;
			switch (num2)
			{
			case 0:
				goto IL_00B3;
			case 1:
				if (!A_1)
				{
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 2:
				if (A_0.Position == 0L)
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
			case 3:
				num3 = A_0.Length;
				goto IL_00F0;
			case 4:
				goto IL_004C;
			case 5:
				num2 = 6;
				continue;
			case 6:
				goto IL_00C6;
			case 7:
				num2 = 3;
				continue;
			case 8:
				num3 = A_0.Position;
				goto IL_00F0;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			if (true)
			{
			}
			position = A_0.Position;
			num2 = 2;
			continue;
			IL_00F0:
			num4 = num3;
			num2 = 1;
		}
		IL_004C:
		throw new ArgumentNullException(PdfNamedAction.b("\uf37f\uf681\uf683\ue385\ue987\ue789", num));
		IL_00B3:
		long num5 = A_0.Length;
		goto IL_0116;
		IL_00C6:
		num5 = num4;
		IL_0116:
		num4 = num5;
		byte[] array = new byte[num4];
		A_0.Position = 0L;
		A_0.Read(array, 0, (int)num4);
		A_0.Position = position;
		return array;
	}

	// Token: 0x06002D0A RID: 11530 RVA: 0x0022A12C File Offset: 0x0022912C
	public static byte[] ᜀ(Stream A_0)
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
		byte[] array = sprᩏ.ᜁ(A_0);
		return Encoding.Convert(Encoding.Unicode, Encoding.BigEndianUnicode, array);
	}

	// Token: 0x06002D0B RID: 11531 RVA: 0x0022A180 File Offset: 0x00229180
	internal void ᜀ(char A_0)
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
		this.ᜂ(A_0.ToString());
	}

	// Token: 0x06002D0C RID: 11532 RVA: 0x0022A1C8 File Offset: 0x002291C8
	internal void ᜂ(string A_0)
	{
		int num = 19;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0046;
			case 2:
				goto IL_00A2;
			case 3:
				if (A_0.Length > 0)
				{
					goto IL_00B8;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A2;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0046:
		throw new ArgumentNullException(PdfNamedAction.b("\ue590\uf692\ued94\ue396", num));
		IL_00A2:
		throw new ArgumentException(PdfNamedAction.b("\uf290\uf292ﮔ랖\uf798\uf49a\ue99c뾞횠톢첤펦첨讪첬솮醰횲\ud8b4잶춸슺鶼첾뗀뇂계꧆껈\ue5ca", num), PdfNamedAction.b("\ue590\uf692\ued94\ue396", num));
		IL_00B8:
		byte[] bytes = Encoding.UTF8.GetBytes(A_0);
		this.ᜀ(bytes);
	}

	// Token: 0x06002D0D RID: 11533 RVA: 0x0022A2A0 File Offset: 0x002292A0
	internal void ᜀ(byte[] A_0)
	{
		int num = 19;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_009C;
			case 2:
				goto IL_0046;
			case 3:
				if (A_0.Length > 0)
				{
					goto IL_00B2;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009C;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0046:
		throw new ArgumentNullException(PdfNamedAction.b("\uf590\uf292\ue194\uf696", num));
		IL_009C:
		throw new ArgumentException(PdfNamedAction.b("\uf290\uf292ﮔ랖\uf798\uf49a\ue99c뾞횠톢첤펦첨讪첬솮醰횲\ud8b4잶춸슺鶼\udebe돀뇂꓄뻆\ue7c8", num), PdfNamedAction.b("\uf590\uf292\ue194\uf696", num));
		IL_00B2:
		this.ᜂ.Write(A_0, 0, A_0.Length);
		base.\u1718();
	}

	// Token: 0x06002D0E RID: 11534 RVA: 0x0022A378 File Offset: 0x00229378
	internal void ᜄ()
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
		this.ᜃ = true;
	}

	// Token: 0x06002D0F RID: 11535 RVA: 0x0022A3BC File Offset: 0x002293BC
	internal void ᜅ()
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u23E2 spr_u23E = base.ᜈ(PdfNamedAction.b("첉\ue58b\ue28d\ue48f\uf791\ue693", num));
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u23E is spr\u2077)
						{
							num2 = 10;
							continue;
						}
						goto IL_0246;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E7;
						default:
						{
							if (false)
							{
							}
							spr\u1736 spr_u = spr_u23E as spr\u1736;
							spr_u23E = spr_u.ᜅ();
							num2 = 8;
							continue;
						}
						}
						break;
					case 2:
						goto IL_0285;
					case 3:
						if (spr_u23E is spr\u1736)
						{
							num2 = 1;
							continue;
						}
						goto IL_01E7;
					case 4:
						if (spr_u23E is spr\u2017)
						{
							num2 = 7;
							continue;
						}
						goto IL_01BD;
					case 5:
						num2 = 4;
						continue;
					case 6:
						if (spr_u23E != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_02AF;
					case 7:
					{
						spr\u2017 spr_u2 = spr_u23E as spr\u2017;
						this.ᜁ(this.ᜁ(this.ᜃ(), spr_u2.ᜅ()));
						num2 = 2;
						continue;
					}
					case 8:
						goto IL_01E7;
					case 9:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 6;
									continue;
								case 2:
								{
									string text;
									if (text == null)
									{
										num2 = 5;
										continue;
									}
									this.ᜁ(this.ᜁ(this.ᜃ(), text));
									num2 = 3;
									continue;
								}
								case 4:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 0;
										continue;
									}
									spr\u23E2 spr_u23E2 = (spr\u23E2)enumerator.Current;
									string text = (spr_u23E2 as spr\u2017).ᜅ();
									num2 = 2;
									continue;
								}
								case 5:
									goto IL_014D;
								case 6:
									goto IL_016F;
								}
								IL_00D9:
								num2 = 4;
								continue;
								goto IL_00D9;
							}
							IL_014D:
							throw new PdfDocumentException(PdfNamedAction.b("쎉\ue28b\uf88d\uf18fﺑﶓ\uf295랗쾙\uf29b\uf59d캟춡펣좥螧ﾩ슫\uddad얯슱쒳\ud9b5쪷캹\ud9bb\udabd\ue0bf꓁ꯃ듅ꗇꯉ룋", num));
							IL_016F:
							goto IL_02AF;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_01BC;
									case 1:
										goto IL_01BA;
									case 2:
										disposable.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_01BA:
							IL_01BC:;
						}
						goto IL_01BD;
					case 10:
					{
						if (true)
						{
						}
						spr\u2077 spr_u3 = spr_u23E as spr\u2077;
						IEnumerator enumerator = spr_u3.ᜀ();
						num2 = 9;
						continue;
					}
					}
					break;
					IL_01BD:
					num2 = 0;
					continue;
					IL_01E7:
					num2 = 6;
				}
			}
			IL_0246:
			throw new PdfDocumentException(PdfNamedAction.b("쎉\ue28b\uf88d\uf18fﺑﶓ\uf295랗쾙\uf29b\uf59d캟춡펣좥螧ﾩ슫\uddad얯슱쒳\ud9b5쪷캹\ud9bb\udabd\ue0bf꓁ꯃ듅ꗇꯉ룋鯍뻏럑곓ꛕ뷗맙\ua8db믝蓟싡诣蓥苧迩迫髭탯铱鯳蓵\ud8f7鳹闻鋽瓿朁瘃⠅", num));
			IL_0285:
			IL_02AF:
			base.ᜇ(PdfNamedAction.b("첉\ue58b\ue28d\ue48f\uf791\ue693", num));
			this.ᜅ = true;
			return;
		}
	}

	// Token: 0x06002D10 RID: 11536 RVA: 0x0022A6A4 File Offset: 0x002296A4
	internal new void ᜋ()
	{
		int num = 6;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜆ().SetLength(0L);
		this.ᜆ().Position = 0L;
		base.ᜇ(PdfNamedAction.b("슃\uef85\ue487ﺉ\ue98bﲍ", num));
		this.ᜅ = true;
		base.\u1718();
	}

	// Token: 0x06002D11 RID: 11537 RVA: 0x0022A724 File Offset: 0x00229724
	public override void ᜀ(spr\u24E7 A_0)
	{
		int num = 13;
		for (;;)
		{
			spr\u2353 spr_u = new spr\u2353(A_0);
			this.ᜀ(spr_u);
			byte[] array = this.ᜁ(A_0);
			array = this.ᜀ(array, A_0);
			base.ᜀ(PdfNamedAction.b("잊\ue88c\ue18e\uf690\ue792ﶔ", num), new spr\u22BC(array.Length));
			base.ᜀ(A_0, false);
			A_0.ᜀ(PdfNamedAction.b("\uf88a歷ﶎ\uf490\uf292\uf894", num));
			A_0.ᜀ(PdfNamedAction.b("蚊螌", num));
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (array.Length > 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_00F5;
				case 1:
					if (this.ᜅ)
					{
						num2 = 2;
						continue;
					}
					return;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0156;
					default:
						if (false)
						{
						}
						base.ᜇ(PdfNamedAction.b("춊\ue48c\ue38e\ue590\uf692\ue794", num));
						num2 = 4;
						continue;
					}
					break;
				case 3:
					goto IL_00F5;
				case 4:
					return;
				case 5:
					goto IL_0156;
				}
				break;
				IL_00F5:
				A_0.ᜀ(PdfNamedAction.b("\uee8a\ue38c\ueb8e\ue290\ue792\ue794\uf296\uf898\uf69a", num));
				A_0.ᜀ(PdfNamedAction.b("蚊螌", num));
				spr\u2353 spr_u2 = new spr\u2353(A_0);
				this.ᜁ(spr_u2);
				num2 = 1;
				continue;
				IL_0156:
				A_0.ᜀ(array);
				A_0.ᜀ(PdfNamedAction.b("蚊螌", num));
				num2 = 3;
			}
		}
	}

	// Token: 0x06002D12 RID: 11538 RVA: 0x0022A8BC File Offset: 0x002298BC
	public bool ᜉ()
	{
		int num = 17;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new Exception(PdfNamedAction.b("\udb8e戀\uf692떔殺ﲘ\uef9a\uf59c\uf09e얠莢쪤햦覨쒪\uddac쪮쎰튲솴\udeb6횸햺鶼횾닀\ue3c2ꯄ\ua8c6뷈\uebca\ua4ccꋎꇐ뿒냔뫖볘뗚\ua9dc뫞藠췢", num));
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x0022A914 File Offset: 0x00229914
	public bool ᜊ()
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

	// Token: 0x06002D14 RID: 11540 RVA: 0x0022A958 File Offset: 0x00229958
	public void ᜀ(spr\u23B8 A_0, long A_1)
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.ᜄ)
					{
						return;
					}
					break;
				}
				num = 4;
				continue;
			case 2:
				return;
			case 3:
				num = 1;
				continue;
			case 4:
				this.ᜄ = true;
				this.ᜁ(A_0.ᜀ(A_1, this.ᜃ(), false));
				num = 2;
				continue;
			}
			if (A_0 == null)
			{
				break;
			}
			num = 3;
		}
	}

	// Token: 0x06002D15 RID: 11541 RVA: 0x0022AA08 File Offset: 0x00229A08
	internal byte[] ᜁ(byte[] A_0, string A_1)
	{
		int num = 9;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0064;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				goto IL_00C3;
			case 2:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0064;
			case 3:
				return A_0;
			case 4:
				if (A_0.Length == 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_00C5;
			case 5:
				goto IL_0062;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 2;
			continue;
			IL_0064:
			num2 = 4;
		}
		IL_0062:
		throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue888ﾊ\uec8c", num));
		IL_00C3:
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue186\ue088\ue78a歷\uea8e\ue390", num));
		IL_00C5:
		spr\u1718 spr_u = this.ᜁ(A_1);
		return this.ᜀ(spr_u.ᜁ(A_0), A_1);
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x0022AAF0 File Offset: 0x00229AF0
	private spr\u1718 ᜁ(string A_0)
	{
		int num = 18;
		int num2 = 3;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 1:
				if (A_0 != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_022A;
			case 2:
				goto IL_0105;
			case 4:
				goto IL_006E;
			case 5:
				goto IL_0054;
			case 6:
				if (spr᱅.\u180F == null)
				{
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				goto IL_01FE;
			case 7:
				num2 = 4;
				continue;
			case 8:
				num2 = 6;
				continue;
			case 9:
				spr᱅.\u180F = new Dictionary<string, int>(8)
				{
					{
						PdfNamedAction.b("횏ﺑ\uf593\ue295ﶗ\ude99鍊ﶝ쾟욡솣", num),
						0
					},
					{
						PdfNamedAction.b("횏ﺑ", num),
						1
					},
					{
						PdfNamedAction.b("\udc8f좑쎓튕ﶗ蓮\uf39b瞧얟", num),
						2
					},
					{
						PdfNamedAction.b("\udc8f좑쎓", num),
						3
					},
					{
						PdfNamedAction.b("톏솑힓\udf95톗ꊙꦛ\uda9d얟송쮣슥춧", num),
						4
					},
					{
						PdfNamedAction.b("톏ꪑꆓ", num),
						5
					},
					{
						PdfNamedAction.b("풏톑삓튕ﶗ蓮\uf39b瞧얟", num),
						6
					},
					{
						PdfNamedAction.b("풏톑삓", num),
						7
					}
				};
				num2 = 11;
				continue;
			case 10:
				if (spr᱅.\u180F.TryGetValue(A_0, out num3))
				{
					num2 = 7;
					continue;
				}
				goto IL_022A;
			case 11:
				goto IL_01FE;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 1;
			continue;
			IL_006E:
			switch (num3)
			{
			case 0:
			case 1:
				goto IL_0060;
			case 2:
			case 3:
				goto IL_00C4;
			case 4:
			case 5:
				goto IL_010A;
			case 6:
			case 7:
				goto IL_022A;
			default:
				num2 = 0;
				continue;
			}
			IL_01FE:
			num2 = 10;
		}
		IL_0054:
		throw new ArgumentNullException(PdfNamedAction.b("\uf68fﮑ\uf893\ue295ﶗ\ue899", num));
		IL_0060:
		return new sprᧇ();
		IL_00C4:
		return new spr\u1779();
		IL_0105:
		goto IL_022A;
		IL_010A:
		return new sprᩓ();
		IL_022A:
		throw new PdfDocumentException(PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b놝\uf59f첡쾣좥잧\udda9슫膭\ue5af\udcb1잳쎵좷쪹펻첽뒿ꟁꃃ\ue6c5껇ꗉ뻋ꏍ뇏ꛑ\uf4d3菕뛗꧙\ua9db껝郟跡難鋥跧軩쳫跭鿯鿱蓳蓵鷷觹迻釽狿∁Ⰳ", num) + A_0 + PdfNamedAction.b("릏벑", num));
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x0022AD50 File Offset: 0x00229D50
	private byte[] ᜀ(byte[] A_0, string A_1)
	{
		int num = 16;
		int num3;
		int num4;
		int num5;
		int num6;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 33;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					spr\u23E2 spr_u23E;
					switch (num2)
					{
					case 0:
						num3 = (spr_u1C3E.ᜈ(PdfNamedAction.b("\ude8d\ue28f\uf791\uf093ﾕﮗ\uee99\uf39b\uec9d", num)) as spr\u22BC).ᜀ();
						num2 = 17;
						continue;
					case 1:
						goto IL_03C8;
					case 2:
						num4 = (spr_u23E as spr\u22BC).ᜀ();
						num2 = 4;
						continue;
					case 3:
						return A_0;
					case 4:
						goto IL_0237;
					case 5:
						goto IL_032F;
					case 6:
						if (spr_u23E != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_01F2;
					case 7:
						if (num3 < 16)
						{
							num2 = 30;
							continue;
						}
						goto IL_026C;
					case 8:
						num5 = (spr_u23E as spr\u22BC).ᜀ();
						num2 = 19;
						continue;
					case 9:
					{
						spr\u2077 spr_u;
						if (!(spr_u.ᜂ(0) is spr\u23C6))
						{
							num2 = 13;
							continue;
						}
						goto IL_03C8;
					}
					case 10:
						if (num3 == 1)
						{
							num2 = 3;
							continue;
						}
						num2 = 15;
						continue;
					case 11:
						num6 = (spr_u23E as spr\u22BC).ᜀ();
						num2 = 16;
						continue;
					case 12:
					{
						if (spr_u23E == null)
						{
							num2 = 32;
							continue;
						}
						spr_u1C3E = spr_u23E as spr\u1C3E;
						spr\u2077 spr_u = spr_u23E as spr\u2077;
						num2 = 22;
						continue;
					}
					case 13:
					{
						spr\u2077 spr_u;
						num3 = (spr_u.ᜂ(0) as spr\u1C3E).ᜄ(PdfNamedAction.b("\ude8d\ue28f\uf791\uf093ﾕﮗ\uee99\uf39b\uec9d", num));
						num2 = 1;
						continue;
					}
					case 14:
						num2 = 9;
						continue;
					case 15:
						if (num3 == 2)
						{
							num2 = 25;
							continue;
						}
						num2 = 7;
						continue;
					case 16:
						goto IL_0440;
					case 17:
						goto IL_03C8;
					case 18:
						if (spr_u23E != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_0440;
					case 19:
						goto IL_0377;
					case 20:
						if (num3 > 2)
						{
							num2 = 26;
							continue;
						}
						goto IL_026C;
					case 21:
					{
						spr\u2077 spr_u;
						if (spr_u == null)
						{
							num2 = 5;
							continue;
						}
						goto IL_02F2;
					}
					case 22:
						if (spr_u1C3E == null)
						{
							num2 = 23;
							continue;
						}
						goto IL_02F2;
					case 23:
						num2 = 21;
						continue;
					case 24:
						num2 = 31;
						continue;
					case 25:
						goto IL_014A;
					case 26:
						num6 = 1;
						num4 = 1;
						num5 = 8;
						spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("춍ﾏﺑﮓ\ue495\ueb97", num));
						num2 = 18;
						continue;
					case 27:
						spr_u23E = base.ᜈ(PdfNamedAction.b("쪍\uf58f\uf191ﮓ\uf295ﶗ쪙ﶛ\uec9d춟톡", num));
						num2 = 12;
						continue;
					case 28:
						if (spr_u23E != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0237;
					case 29:
						if (spr_u1C3E != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_0334;
					case 30:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							num2 = 20;
							continue;
						}
						break;
					case 31:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("\ude8d\ue28f\uf791\uf093ﾕﮗ\uee99\uf39b\uec9d", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_0334;
					case 32:
						return A_0;
					case 34:
					{
						spr\u2077 spr_u;
						if (spr_u != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_03C8;
					}
					}
					if (A_1 == PdfNamedAction.b("좍ﲏ\uf391\ue093\uf395\udc97ﾙﾛ\uf19d쒟잡", num))
					{
						if (true)
						{
						}
						num2 = 27;
						continue;
					}
					return A_0;
					IL_0237:
					spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("첍憐\ue691\ue793욕ﶗ\ue899\udf9b\uf19d춟튡쮣좥춧쒩\ud8ab", num));
					num2 = 6;
					continue;
					IL_02F2:
					num3 = 1;
					num2 = 29;
					continue;
					IL_0334:
					num2 = 34;
					continue;
					IL_03C8:
					num2 = 10;
					continue;
					IL_0440:
					spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("춍ﾏﺑ\ue193ﮕ\uf697\ue999", num));
					num2 = 28;
				}
				break;
			}
			}
		}
		IL_014A:
		throw new PdfDocumentException(PdfNamedAction.b("\udb8dﺏ\ue191\ue193\ue695\ue897\uf599\uee9b\uea9d얟욡蒣횥\udaa7쾩좫잭펯욱\udbb3쒵芷骹\ue8bb\uf7bd蚿蓁\ue4c3\uf4c5\ue6c7", num));
		IL_01F2:
		return spr᥇.ᜀ(A_0, num6, num4, num5);
		IL_026C:
		throw new PdfDocumentException(PdfNamedAction.b("잍ﺏ\ue491\uf593歹\uf197ﺙ뎛쮝캟즡쪣즥\udfa7쒩莫ﮭ\udeaf솱솳욵좷햹캻쪽ꖿꛁ\ue4c3ꃅꟇ룉ꇋ꿍\ua4cf\uf2d1臓룕돗듙돛\ua9dd軟싡铣铥跧軩藫跭蓯鷱蛳훵鯷闹飻鯽㫿∁", num) + num3.ToString());
		IL_032F:
		throw new PdfDocumentException(PdfNamedAction.b("잍ﺏ\ue491\uf593歹\uf197ﺙ뎛쮝캟즡쪣즥\udfa7쒩莫ﮭ\udeaf솱솳욵좷햹캻쪽ꖿꛁ\ue4c3ꃅꟇ룉ꇋ꿍\ua4cf", num));
		IL_0377:
		goto IL_01F2;
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x0022B1EC File Offset: 0x0022A1EC
	private void ᜀ()
	{
		int num = 3;
		for (;;)
		{
			IL_0025:
			spr\u2077 spr_u = base.ᜈ(PdfNamedAction.b("잀\uea82\ue984\uf386\uec88力", num)) as spr\u2077;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00BE:
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				num2 = 1;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B5;
				case 1:
					if (spr_u != null)
					{
						num2 = 4;
						continue;
					}
					return;
				case 2:
					base.ᜀ(PdfNamedAction.b("잀\uea82\ue984\uf386\uec88力", num), spr_u.ᜂ(0));
					num2 = 3;
					continue;
				case 3:
					return;
				case 4:
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				goto IL_0025;
			}
			IL_00B5:
			if (spr_u.ᜈ() == 1)
			{
				goto IL_00BE;
			}
			break;
		}
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x0022B2C4 File Offset: 0x0022A2C4
	private byte[] ᜁ(spr\u24E7 A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				PdfCompressionLevel pdfCompressionLevel = PdfCompressionLevel.None;
				int num2 = 1;
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
						num2 = 7;
						continue;
					case 1:
						IL_004B:
						if (A_0.ᜂ() != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_007D;
					case 2:
						goto IL_010E;
					case 3:
						pdfCompressionLevel = A_0.ᜂ().CompressionLevel;
						num2 = 6;
						continue;
					case 4:
						if (flag)
						{
							num2 = 0;
							continue;
						}
						goto IL_011A;
					case 5:
					{
						sprᧇ sprᧇ = new sprᧇ(pdfCompressionLevel);
						array = sprᧇ.ᜀ(array);
						this.ᜀ(PdfNamedAction.b("쎄\ueb86\ue888ﾊ\ue88c쮎\uf490\uf092杖\uf396ﲘ", num));
						num2 = 2;
						continue;
					}
					case 6:
						goto IL_007D;
					case 7:
						if (this.ᜅ)
						{
							num2 = 5;
							continue;
						}
						goto IL_011A;
					}
					break;
					IL_007D:
					flag = pdfCompressionLevel != PdfCompressionLevel.None;
					array = this.ᜃ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004B;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
			}
			IL_010E:
			IL_011A:
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x0022B3F4 File Offset: 0x0022A3F4
	private void ᜀ(string A_0)
	{
		int num = 9;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00DE:
			num2 = 7;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0066;
			}
			break;
		}
		spr\u23E2 spr_u23E;
		spr\u2077 spr_u2;
		spr\u2017 spr_u3;
		for (;;)
		{
			IL_003F:
			switch (num2)
			{
			case 0:
				goto IL_011E;
			case 1:
			{
				spr\u1736 spr_u = spr_u23E as spr\u1736;
				spr_u23E = spr_u.ᜅ();
				num2 = 0;
				continue;
			}
			case 2:
				goto IL_0158;
			case 3:
				if (spr_u2 == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_015D;
			case 4:
				goto IL_00B9;
			case 5:
				if (true)
				{
				}
				if (spr\u2017.ᜀ(spr_u3, null))
				{
					num2 = 2;
					continue;
				}
				goto IL_009A;
			case 6:
				if (spr_u23E is spr\u1736)
				{
					num2 = 1;
					continue;
				}
				goto IL_011E;
			case 7:
				goto IL_009A;
			}
			goto IL_0066;
			IL_009A:
			spr_u3 = new spr\u2017(A_0);
			num2 = 3;
			continue;
			IL_011E:
			spr_u2 = spr_u23E as spr\u2077;
			spr_u3 = spr_u23E as spr\u2017;
			num2 = 5;
		}
		IL_00B9:
		base.ᜀ(PdfNamedAction.b("솆\ue088\ue78a歷\uea8e\ue390", num), spr_u3);
		return;
		IL_0158:
		spr_u2 = new spr\u2077();
		spr_u2.ᜀ(0, spr_u3);
		base.ᜀ(PdfNamedAction.b("솆\ue088\ue78a歷\uea8e\ue390", num), spr_u2);
		goto IL_00DE;
		IL_015D:
		spr_u2.ᜀ(0, spr_u3);
		return;
		IL_0066:
		spr_u23E = base.ᜈ(PdfNamedAction.b("솆\ue088\ue78a歷\uea8e\ue390", num));
		num2 = 6;
		goto IL_003F;
	}

	// Token: 0x06002D1B RID: 11547 RVA: 0x0022B568 File Offset: 0x0022A568
	private byte[] ᜀ(byte[] A_0, spr\u24E7 A_1)
	{
		for (;;)
		{
			for (;;)
			{
				PdfDocumentBase pdfDocumentBase = A_1.ᜂ();
				spr\u23B8 spr_u23B = pdfDocumentBase.Security.Encryptor;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006E;
					case 1:
						if (!this.ᜃ)
						{
							num = 2;
							continue;
						}
						return A_0;
					case 2:
						A_0 = spr_u23B.ᜀ(pdfDocumentBase.CurrentSavingObj.ᜀ, A_0, true);
						num = 0;
						continue;
					case 3:
						num = 1;
						continue;
					case 4:
						if (true)
						{
						}
						if (spr_u23B.\u171C())
						{
							num = 3;
							continue;
						}
						return A_0;
					}
					break;
				}
			}
			IL_006E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0084;
			}
		}
		IL_0084:
		if (false)
		{
		}
		return A_0;
	}

	// Token: 0x0400238E RID: 9102
	private new const string ᜀ = "stream";

	// Token: 0x0400238F RID: 9103
	private new const string ᜁ = "endstream";

	// Token: 0x04002390 RID: 9104
	private new MemoryStream ᜂ;

	// Token: 0x04002391 RID: 9105
	private bool ᜃ;

	// Token: 0x04002392 RID: 9106
	private new bool ᜄ;

	// Token: 0x04002393 RID: 9107
	private new bool ᜅ;
}
