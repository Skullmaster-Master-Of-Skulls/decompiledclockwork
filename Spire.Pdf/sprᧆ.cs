using System;
using System.Collections;
using System.IO;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations;
using Spire.Pdf.Exceptions;

// Token: 0x020008A8 RID: 2216
internal class sprᧆ : spr\u1C3E, sprᵭ
{
	// Token: 0x0600448A RID: 17546 RVA: 0x0036E6B8 File Offset: 0x0036D6B8
	public Pdf3DAnimation ᜊ()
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
		return this.ᜃ;
	}

	// Token: 0x0600448B RID: 17547 RVA: 0x0036E6FC File Offset: 0x0036D6FC
	public void ᜀ(Pdf3DAnimation A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x0600448C RID: 17548 RVA: 0x0036E740 File Offset: 0x0036D740
	public byte[] ᜌ()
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
		return this.ᜂ;
	}

	// Token: 0x0600448D RID: 17549 RVA: 0x0036E784 File Offset: 0x0036D784
	public void ᜀ(byte[] A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x0600448E RID: 17550 RVA: 0x0036E7C8 File Offset: 0x0036D7C8
	public int ᜁ()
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
		return this.ᜄ;
	}

	// Token: 0x0600448F RID: 17551 RVA: 0x0036E80C File Offset: 0x0036D80C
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
		this.ᜄ = A_0;
	}

	// Token: 0x06004490 RID: 17552 RVA: 0x0036E850 File Offset: 0x0036D850
	public string ᜅ()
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

	// Token: 0x06004491 RID: 17553 RVA: 0x0036E894 File Offset: 0x0036D894
	public void ᜂ(string A_0)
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
	}

	// Token: 0x06004492 RID: 17554 RVA: 0x0036E8D8 File Offset: 0x0036D8D8
	public Pdf3DViewCollection ᜇ()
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

	// Token: 0x06004493 RID: 17555 RVA: 0x0036E91C File Offset: 0x0036D91C
	internal MemoryStream ᜂ()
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
		return this.ᜇ;
	}

	// Token: 0x06004494 RID: 17556 RVA: 0x0036E960 File Offset: 0x0036D960
	internal byte[] ᜃ()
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
		return this.ᜇ.ToArray();
	}

	// Token: 0x06004495 RID: 17557 RVA: 0x0036E9A8 File Offset: 0x0036D9A8
	internal void ᜂ(byte[] A_0)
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
		this.ᜇ.SetLength(0L);
		this.ᜇ.Write(A_0, 0, A_0.Length);
		base.\u1718();
	}

	// Token: 0x06004496 RID: 17558 RVA: 0x0036EA08 File Offset: 0x0036DA08
	internal bool ᜉ()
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
		return this.ᜊ;
	}

	// Token: 0x06004497 RID: 17559 RVA: 0x0036EA4C File Offset: 0x0036DA4C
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
		this.ᜊ = A_0;
		base.\u1718();
	}

	// Token: 0x06004498 RID: 17560 RVA: 0x0036EA94 File Offset: 0x0036DA94
	internal sprᧆ()
	{
		this.ᜇ = new MemoryStream(100);
		this.ᜊ = true;
		this.ᜆ = new Pdf3DViewCollection();
	}

	// Token: 0x06004499 RID: 17561 RVA: 0x0036EAC8 File Offset: 0x0036DAC8
	internal sprᧆ(spr\u1C3E A_0, byte[] A_1)
		: base(A_0)
	{
		this.ᜇ = new MemoryStream(A_1.Length);
		this.ᜂ(A_1);
		this.ᜊ = false;
	}

	// Token: 0x0600449A RID: 17562 RVA: 0x0036EAF8 File Offset: 0x0036DAF8
	public static byte[] ᜁ(Stream A_0)
	{
		int num = 1;
		while (A_0 != null)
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
				return sprᧆ.ᜀ(A_0, false);
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("౾\uf580\uf182\ue084\ue686\ue488", num));
	}

	// Token: 0x0600449B RID: 17563 RVA: 0x0036EB5C File Offset: 0x0036DB5C
	public static byte[] ᜀ(Stream A_0, bool A_1)
	{
		int num = 17;
		long position;
		long num4;
		for (;;)
		{
			IL_0009:
			int num2 = 8;
			for (;;)
			{
				long num3;
				switch (num2)
				{
				case 0:
					num3 = A_0.Length;
					goto IL_00D8;
				case 1:
					goto IL_00AE;
				case 2:
					num2 = 0;
					continue;
				case 3:
					if (A_0.Position == 0L)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					num3 = A_0.Position;
					goto IL_00D8;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						if (!A_1)
						{
							num2 = 9;
							continue;
						}
						num2 = 7;
						continue;
					}
					break;
				case 6:
					goto IL_005E;
				case 7:
					goto IL_009B;
				case 8:
					if (true)
					{
					}
					break;
				case 9:
					num2 = 1;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				position = A_0.Position;
				num2 = 3;
				continue;
				IL_00D8:
				num4 = num3;
				num2 = 5;
			}
		}
		IL_005E:
		throw new ArgumentNullException(PdfNamedAction.b("ﲎ\ue590\ue192\uf094\uf696\uf498", num));
		IL_009B:
		long num5 = A_0.Length;
		goto IL_0110;
		IL_00AE:
		num5 = num4;
		IL_0110:
		num4 = num5;
		byte[] array = new byte[num4];
		A_0.Position = 0L;
		A_0.Read(array, 0, (int)num4);
		A_0.Position = position;
		return array;
	}

	// Token: 0x0600449C RID: 17564 RVA: 0x0036ECA0 File Offset: 0x0036DCA0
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
		byte[] array = sprᧆ.ᜁ(A_0);
		return Encoding.Convert(Encoding.Unicode, Encoding.BigEndianUnicode, array);
	}

	// Token: 0x0600449D RID: 17565 RVA: 0x0036ECF4 File Offset: 0x0036DCF4
	internal void ᜀ(char A_0)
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
		this.ᜃ(A_0.ToString());
	}

	// Token: 0x0600449E RID: 17566 RVA: 0x0036ED3C File Offset: 0x0036DD3C
	internal void ᜃ(string A_0)
	{
		int num = 9;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0071;
			case 1:
				if (A_0.Length <= 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A3;
			case 3:
				goto IL_0034;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0034:
		goto IL_008F;
		IL_0071:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008F:
			throw new ArgumentNullException(PdfNamedAction.b("\uf386\uec88\uf38a歷", num));
		default:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\ue486\ue888\ue58a권\ue18eﺐ\ue792떔\ue096\ueb98\uf29a\ue99c爵膠슢쮤螦첨욪\uddac\udbae좰鎲운쎶쮸튺펼\ud8be\uefc0", num), PdfNamedAction.b("\uf386\uec88\uf38a歷", num));
		}
		IL_00A3:
		if (true)
		{
		}
		byte[] bytes = Encoding.UTF8.GetBytes(A_0);
		this.ᜁ(bytes);
	}

	// Token: 0x0600449F RID: 17567 RVA: 0x0036EE14 File Offset: 0x0036DE14
	internal void ᜁ(byte[] A_0)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_003C;
			case 2:
				goto IL_0076;
			case 3:
				if (A_0.Length <= 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_00B2;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_003C:
		goto IL_0094;
		IL_0076:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0094:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb8e\uf090\ue792\uf494", num));
		default:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\uec8e\uf090ﶒ떔練\uf698\uef9a붜\ue89e펠쪢톤슦覨쪪쎬辮풰\udeb2어쎶삸鮺\udcbc춾돀ꋂ별\ue9c6", num), PdfNamedAction.b("\ueb8e\uf090\ue792\uf494", num));
		}
		IL_00B2:
		this.ᜇ.Write(A_0, 0, A_0.Length);
		base.\u1718();
	}

	// Token: 0x060044A0 RID: 17568 RVA: 0x0036EEEC File Offset: 0x0036DEEC
	internal void ᜈ()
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
		this.ᜈ = true;
	}

	// Token: 0x060044A1 RID: 17569 RVA: 0x0036EF30 File Offset: 0x0036DF30
	internal void ᜍ()
	{
		int num = 4;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u23E2 spr_u23E = base.ᜈ(PdfNamedAction.b("쒁\ued83\uea85ﲇ\uef89ﺋ", num));
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u23E is spr\u2017)
						{
							num2 = 3;
							continue;
						}
						goto IL_01B6;
					case 1:
					{
						spr\u1736 spr_u = spr_u23E as spr\u1736;
						spr_u23E = spr_u.ᜅ();
						num2 = 5;
						continue;
					}
					case 2:
						if (spr_u23E != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_02B2;
					case 3:
					{
						spr\u2017 spr_u2 = spr_u23E as spr\u2017;
						this.ᜂ(this.ᜁ(this.ᜃ(), spr_u2.ᜅ()));
						num2 = 6;
						continue;
					}
					case 4:
						if (spr_u23E is spr\u1736)
						{
							num2 = 1;
							continue;
						}
						goto IL_01D8;
					case 5:
						goto IL_01D8;
					case 6:
						goto IL_0276;
					case 7:
						try
						{
							num2 = 5;
							for (;;)
							{
								string text;
								switch (num2)
								{
								case 0:
									goto IL_0146;
								case 1:
									num2 = 2;
									continue;
								case 2:
									goto IL_0168;
								case 3:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 1;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0136;
									default:
									{
										if (false)
										{
										}
										spr\u23E2 spr_u23E2 = (spr\u23E2)enumerator.Current;
										text = (spr_u23E2 as spr\u2017).ᜅ();
										num2 = 6;
										continue;
									}
									}
									break;
								}
								case 6:
									goto IL_0136;
								}
								IL_00B3:
								num2 = 3;
								continue;
								goto IL_00B3;
								IL_0136:
								if (text == null)
								{
									num2 = 0;
								}
								else
								{
									this.ᜂ(this.ᜁ(this.ᜃ(), text));
									num2 = 4;
								}
							}
							IL_0146:
							throw new PdfDocumentException(PdfNamedAction.b("쮁\uea83\uf085\ue987\ue689\ue58b\uea8d뾏작望ﶕ\uf697\uf599\ueb9b\uf09d辟\uf7a1쪣향\udda7\udaa9\udcab솭슯욱톳튵颷\udcb9펻첽궿ꏁ냃", num));
							IL_0168:
							goto IL_02B2;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01B3;
									case 1:
										disposable.Dispose();
										num2 = 0;
										continue;
									case 2:
										if (disposable != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_01B5;
									}
									break;
								}
							}
							IL_01B3:
							IL_01B5:;
						}
						goto IL_01B6;
					case 8:
						num2 = 0;
						continue;
					case 9:
						if (spr_u23E is spr\u2077)
						{
							num2 = 10;
							continue;
						}
						goto IL_0237;
					case 10:
					{
						spr\u2077 spr_u3 = spr_u23E as spr\u2077;
						IEnumerator enumerator = spr_u3.ᜀ();
						num2 = 7;
						continue;
					}
					}
					break;
					IL_01B6:
					num2 = 9;
					continue;
					IL_01D8:
					num2 = 2;
				}
			}
			IL_0237:
			throw new PdfDocumentException(PdfNamedAction.b("쮁\uea83\uf085\ue987\ue689\ue58b\uea8d뾏작望ﶕ\uf697\uf599\ueb9b\uf09d辟\uf7a1쪣향\udda7\udaa9\udcab솭슯욱톳튵颷\udcb9펻첽궿ꏁ냃鏅ꛇ꿉듋뻍뗏뇑ꃓ돕볗龎돛볝諟蟡蟣鋥죧賩菫鳭탯铱鷳髵賷鿹軻탽", num));
			IL_0276:
			if (true)
			{
			}
			IL_02B2:
			base.ᜇ(PdfNamedAction.b("쒁\ued83\uea85ﲇ\uef89ﺋ", num));
			this.ᜊ = true;
			return;
		}
	}

	// Token: 0x060044A2 RID: 17570 RVA: 0x0036F21C File Offset: 0x0036E21C
	internal new void ᜋ()
	{
		int num = 2;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜂ().SetLength(0L);
		this.ᜂ().Position = 0L;
		base.ᜇ(PdfNamedAction.b("왿\ueb81\ue883\uf285\ued87\uf889", num));
		this.ᜊ = true;
		base.\u1718();
	}

	// Token: 0x060044A3 RID: 17571 RVA: 0x0036F29C File Offset: 0x0036E29C
	public override void ᜀ(spr\u24E7 A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2353 spr_u = new spr\u2353(A_0);
				this.ᜀ(spr_u);
				byte[] array = this.ᜁ(A_0);
				base.ᜀ(PdfNamedAction.b("푿ﮁ\uf483\ue385", num), new spr\u2017(PdfNamedAction.b("덿욁", num)));
				base.ᜀ(PdfNamedAction.b("퍿\uf781\ue683\uf285\uf187憎\ue98b", num), new spr\u2017(PdfNamedAction.b("핿놁삃", num)));
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= this.ᜆ.Count)
						{
							num2 = 19;
							continue;
						}
						spr\u2077 spr_u2;
						spr_u2.ᜀ(num3, new spr\u1736(this.ᜆ[num3]));
						num3++;
						num2 = 11;
						continue;
					}
					case 1:
						base.ᜀ(PdfNamedAction.b("콿\uec81춃\ue885ﮇﺉ\ued8b\ue08d\ue48fﮑ\uf593\ue295ﶗ", num), new spr\u1736(new sprᡧ(this.ᜅ)));
						num2 = 9;
						continue;
					case 2:
						if (array.Length > 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_01C8;
					case 3:
						if (this.ᜊ)
						{
							num2 = 13;
							continue;
						}
						return;
					case 4:
						goto IL_02E5;
					case 5:
						if (this.ᜅ != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0100;
					case 6:
						if (this.ᜃ != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_0228;
					case 7:
						goto IL_0228;
					case 8:
						return;
					case 9:
						goto IL_0100;
					case 10:
					{
						spr\u2077 spr_u2 = new spr\u2077();
						int num3 = 0;
						num2 = 4;
						continue;
					}
					case 11:
						goto IL_02E5;
					case 12:
						goto IL_01C8;
					case 13:
						base.ᜇ(PdfNamedAction.b("왿\ueb81\ue883\uf285\ued87\uf889", num));
						num2 = 8;
						continue;
					case 14:
						num2 = 16;
						continue;
					case 15:
						base.ᜀ(PdfNamedAction.b("셿첁", num), new spr\u1736(this.ᜃ));
						num2 = 7;
						continue;
					case 16:
						if (this.ᜆ.Count > 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_035D;
					case 17:
						goto IL_035D;
					case 18:
						if (true)
						{
						}
						A_0.ᜀ(array);
						A_0.ᜀ(PdfNamedAction.b("赿袁", num));
						num2 = 12;
						continue;
					case 19:
					{
						spr\u2077 spr_u2;
						base.ᜀ(PdfNamedAction.b("홿쎁", num), new spr\u2077(spr_u2));
						num2 = 17;
						continue;
					}
					case 20:
						if (this.ᜆ == null)
						{
							goto IL_035D;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0228;
						default:
							if (false)
							{
							}
							num2 = 14;
							continue;
						}
						break;
					}
					break;
					IL_0100:
					base.ᜀ(PdfNamedAction.b("챿\ue781\uea83\ue185ﲇ\ue289", num), new spr\u22BC(array.Length));
					base.ᜀ(A_0, false);
					A_0.ᜀ(PdfNamedAction.b("\uf37f\uf681\uf683\ue385\ue987\ue789", num));
					A_0.ᜀ(PdfNamedAction.b("赿袁", num));
					num2 = 2;
					continue;
					IL_01C8:
					A_0.ᜀ(PdfNamedAction.b("\ue57f\uec81\ue083\uf585ﲇ\uf889\ue98b\uef8dﶏ", num));
					A_0.ᜀ(PdfNamedAction.b("赿袁", num));
					spr\u2353 spr_u3 = new spr\u2353(A_0);
					this.ᜁ(spr_u3);
					num2 = 3;
					continue;
					IL_0228:
					base.ᜀ(PdfNamedAction.b("쑿풁", num), new spr\u22BC(this.ᜄ));
					num2 = 20;
					continue;
					IL_02E5:
					num2 = 0;
					continue;
					IL_035D:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x060044A4 RID: 17572 RVA: 0x0036F698 File Offset: 0x0036E698
	public bool ᜆ()
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		throw new Exception(PdfNamedAction.b("킃\uee85\ued87ꪉ\ue18b\ueb8d\ue48f晴ﮓ\uf295뢗\uf599\uee9b뺝쾟튡솣풥즧\udea9얫솭\udeaf銱\uddb3억颷풹펻쪽\ue0bfꯁ꧃뛅\ua4c7꿉ꇋꯍ뻏ꛑ뇓닕\uf6d7", num));
	}

	// Token: 0x060044A5 RID: 17573 RVA: 0x0036F6F0 File Offset: 0x0036E6F0
	public bool ᜄ()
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
		return this.ᜉ;
	}

	// Token: 0x060044A6 RID: 17574 RVA: 0x0036F734 File Offset: 0x0036E734
	public void ᜀ(spr\u23B8 A_0, long A_1)
	{
		int num = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				if (!this.ᜉ)
				{
					num = 4;
					continue;
				}
				return;
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0053;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_0053;
			case 4:
				this.ᜉ = true;
				this.ᜂ(A_0.ᜀ(A_1, this.ᜃ(), false));
				num = 1;
				continue;
			}
			if (A_0 != null)
			{
				num = 3;
				continue;
			}
			break;
			IL_0053:
			num = 0;
		}
	}

	// Token: 0x060044A7 RID: 17575 RVA: 0x0036F7E0 File Offset: 0x0036E7E0
	private byte[] ᜁ(byte[] A_0, string A_1)
	{
		int num = 7;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.Length == 0)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008A;
				default:
					goto IL_00B5;
				}
				break;
			case 1:
				return A_0;
			case 3:
				if (A_1 == null)
				{
					goto IL_008A;
				}
				num2 = 0;
				continue;
			case 4:
				goto IL_009D;
			case 5:
				goto IL_003C;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 3;
			continue;
			IL_008A:
			if (true)
			{
			}
			num2 = 4;
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\ue184\ue686ﶈ\uea8a", num));
		IL_009D:
		throw new ArgumentNullException(PdfNamedAction.b("\ue384\uee86\ue588ﾊ\ue88cﶎ", num));
		IL_00B5:
		if (false)
		{
		}
		spr\u1718 spr_u = this.ᜁ(A_1);
		return this.ᜀ(spr_u.ᜁ(A_0), A_1);
	}

	// Token: 0x060044A8 RID: 17576 RVA: 0x0036F8C8 File Offset: 0x0036E8C8
	private spr\u1718 ᜁ(string A_0)
	{
		int num = 1;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == PdfNamedAction.b("㭾슀힂솄\ue286\uea88\ue48a\ue98c\uea8e", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_0154;
			case 1:
				if (!(A_0 == PdfNamedAction.b("㍾\udb80풂솄\ue286\uea88\ue48a\ue98c\uea8e", num)))
				{
					goto IL_0104;
				}
				goto IL_00C3;
			case 2:
				if (!(A_0 == PdfNamedAction.b("㥾\ued80\ue282\uf184\ue286춈\uee8a\uee8c\ue08e\uf590\uf692", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_00DD;
			case 4:
				if (true)
				{
				}
				num2 = 0;
				continue;
			case 5:
				if (A_0 == null)
				{
					goto IL_0154;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0104;
				default:
					if (false)
					{
					}
					num2 = 9;
					continue;
				}
				break;
			case 6:
				num2 = 8;
				continue;
			case 7:
				num2 = 1;
				continue;
			case 8:
				goto IL_005A;
			case 9:
				num2 = 2;
				continue;
			case 10:
				goto IL_0050;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 5;
			continue;
			IL_0104:
			num2 = 4;
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("\u197e\ue880\uef82\uf184\ue286ﮈ", num));
		IL_005A:
		goto IL_0154;
		IL_00C3:
		return new spr\u1779();
		IL_00DD:
		return new sprᧇ();
		IL_0154:
		throw new PdfDocumentException(PdfNamedAction.b("㙾\uef80\uf582\ue484\ueb86\ue088\uef8aꊌ\uda8eﾐ\uf892ﮔ\uf896\uee98\uf59a늜쪞쾠킢키\ud7a6\ud9a8쒪\udfac\udbae풰ힲ閴톶횸즺킼\udebe뗀\ue3c2郄꧆뫈뻊뷌뿎뻐ꇒꇔ닖뷘ﯚ뻜냞賠鏢韤苦髨飪苬鷮퇰\udbf2", num) + A_0 + PdfNamedAction.b("噾꾀", num));
	}

	// Token: 0x060044A9 RID: 17577 RVA: 0x0036FA50 File Offset: 0x0036EA50
	private byte[] ᜀ(byte[] A_0, string A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			int num3;
			int num4;
			int num5;
			int num6;
			for (;;)
			{
				spr\u23E2 spr_u23E;
				spr\u1C3E spr_u1C3E;
				switch (num2)
				{
				case 0:
					if (spr_u23E != null)
					{
						if (true)
						{
						}
						num2 = 20;
						continue;
					}
					goto IL_01DE;
				case 1:
					if (num3 < 16)
					{
						num2 = 3;
						continue;
					}
					goto IL_0216;
				case 2:
					if (num3 == 2)
					{
						num2 = 7;
						continue;
					}
					num2 = 1;
					continue;
				case 3:
					num2 = 17;
					continue;
				case 4:
					if (spr_u23E != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0161;
				case 5:
					return A_0;
				case 6:
					goto IL_00AF;
				case 7:
					goto IL_0255;
				case 8:
					if (spr_u23E == null)
					{
						num2 = 13;
						continue;
					}
					spr_u1C3E = spr_u23E as spr\u1C3E;
					num2 = 18;
					continue;
				case 9:
					if (num3 == 1)
					{
						num2 = 5;
						continue;
					}
					num2 = 2;
					continue;
				case 10:
					num4 = (spr_u23E as spr\u22BC).ᜀ();
					num2 = 19;
					continue;
				case 11:
					spr_u23E = base.ᜈ(PdfNamedAction.b("첇\uef89\uef8b\ue18d\uf48f\uf791쒓\uf795\uea97\uf799\uef9b", num));
					num2 = 8;
					continue;
				case 12:
					goto IL_02B1;
				case 13:
					return A_0;
				case 15:
					num5 = 1;
					num6 = 1;
					num4 = 8;
					spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("쮇\ue589\ue08b\ue18d\ue28f\ue191", num));
					num2 = 21;
					continue;
				case 16:
					num5 = (spr_u23E as spr\u22BC).ᜀ();
					num2 = 6;
					continue;
				case 17:
					if (num3 > 2)
					{
						num2 = 15;
						continue;
					}
					goto IL_0216;
				case 18:
					if (spr_u1C3E == null)
					{
						num2 = 12;
						continue;
					}
					num3 = 1;
					num3 = (spr_u1C3E.ᜈ(PdfNamedAction.b("\ud887\uf889\ue98b\uea8d憐\uf191\ue093秊\uea97", num)) as spr\u22BC).ᜀ();
					num2 = 9;
					continue;
				case 19:
					goto IL_0140;
				case 20:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_02E2;
						}
					}
					IL_02E2:
					if (false)
					{
					}
					num6 = (spr_u23E as spr\u22BC).ᜀ();
					num2 = 22;
					continue;
				case 21:
					if (spr_u23E != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_00AF;
				case 22:
					goto IL_01DE;
				}
				if (A_1 == PdfNamedAction.b("캇\ue689\ued8b揄\uf58f횑\uf193\uf595\uf797ﺙ鍊", num))
				{
					num2 = 11;
					continue;
				}
				return A_0;
				IL_00AF:
				spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("쮇\ue589\ue08bﮍﶏﲑ\ue793", num));
				num2 = 0;
				continue;
				IL_01DE:
				spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("쪇\ue389\uf88bﶍ삏\uf791\ue693햕\uf797\uf799\uec9b\uf19d캟잡쪣튥", num));
				num2 = 4;
			}
			IL_0140:
			IL_0161:
			return spr᥇.ᜀ(A_0, num5, num6, num4);
			IL_0216:
			throw new PdfDocumentException(PdfNamedAction.b("솇\ue489懲\uef8dﲏﮑ\uf093릕춗\uf499\uf79b\uf09d쾟햡쪣覥ﶧ쒩\udfab\udbad삯슱\udbb3쒵첷\udfb9\ud8bb麽ꚿ귁뛃ꯅ꧇뻉\ueccb鯍뻏맑뫓맕꿗듙ﳛ껝鋟蟡胣迥诧黩菫鳭탯釱鯳鋵鷷샹\udcfb", num) + num3.ToString());
			IL_0255:
			throw new PdfDocumentException(PdfNamedAction.b("\udd87\ue489ﾋﮍ\ue08f\ue291ﮓ\ue495\uec97ﾙ\uf89b뺝킟킡솣슥솧즩\ud8ab솭슯袱钳\ue2b5\uf1b7ﲹ請麽\uf2bf\uecc1", num));
			IL_02B1:
			throw new PdfDocumentException(PdfNamedAction.b("솇\ue489懲\uef8dﲏﮑ\uf093릕춗\uf499\uf79b\uf09d쾟햡쪣覥ﶧ쒩\udfab\udbad삯슱\udbb3쒵첷\udfb9\ud8bb麽ꚿ귁뛃ꯅ꧇뻉", num));
		}
		}
	}

	// Token: 0x060044AA RID: 17578 RVA: 0x0036FDA4 File Offset: 0x0036EDA4
	private void ᜀ()
	{
		int num = 11;
		for (;;)
		{
			spr\u2077 spr_u = base.ᜈ(PdfNamedAction.b("쾈\ue28a\ue18cﮎ\uf490\ue192", num)) as spr\u2077;
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 1:
					if (spr_u.ᜈ() == 1)
					{
						num2 = 4;
						continue;
					}
					return;
				case 2:
					return;
				case 3:
					if (spr_u != null)
					{
						num2 = 0;
						continue;
					}
					return;
				case 4:
					base.ᜀ(PdfNamedAction.b("쾈\ue28a\ue18cﮎ\uf490\ue192", num), spr_u.ᜂ(0));
					num2 = 2;
					continue;
				}
				break;
			}
		}
	}

	// Token: 0x060044AB RID: 17579 RVA: 0x0036FE7C File Offset: 0x0036EE7C
	private byte[] ᜁ(spr\u24E7 A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				IL_005A:
				A_0.ᜂ().CompressionLevel = PdfCompressionLevel.AboveNormal;
				PdfCompressionLevel compressionLevel = A_0.ᜂ().CompressionLevel;
				bool flag = compressionLevel != PdfCompressionLevel.BestSpeed;
				array = this.ᜃ();
				int num2 = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if (flag)
							{
								num2 = 3;
								continue;
							}
							return array;
						case 1:
							return array;
						case 2:
						{
							if (true)
							{
							}
							sprᧇ sprᧇ = new sprᧇ(compressionLevel);
							array = sprᧇ.ᜀ(array);
							this.ᜀ(PdfNamedAction.b("잀\uef82\ue484\uf386\uec88쾊\ue88c\uec8eﺐ\uf792\uf094", num));
							num2 = 1;
							continue;
						}
						case 3:
							num2 = 4;
							continue;
						case 4:
							if (this.ᜊ)
							{
								num2 = 2;
								continue;
							}
							return array;
						}
						goto IL_005A;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060044AC RID: 17580 RVA: 0x0036FF80 File Offset: 0x0036EF80
	private void ᜀ(string A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			spr\u2077 spr_u;
			spr\u2017 spr_u3;
			for (;;)
			{
				spr\u23E2 spr_u23E = base.ᜈ(PdfNamedAction.b("쎄\uee86\ue588ﾊ\ue88cﶎ", num));
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u == null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0160;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
							if (false)
							{
							}
							goto IL_007C;
						}
						break;
					case 2:
					{
						if (true)
						{
						}
						spr\u1736 spr_u2 = spr_u23E as spr\u1736;
						spr_u23E = spr_u2.ᜅ();
						num2 = 7;
						continue;
					}
					case 3:
						spr_u = new spr\u2077();
						spr_u.ᜀ(0, spr_u3);
						base.ᜀ(PdfNamedAction.b("쎄\uee86\ue588ﾊ\ue88cﶎ", num), spr_u);
						num2 = 1;
						continue;
					case 4:
						goto IL_009E;
					case 5:
						if (spr\u2017.ᜀ(spr_u3, null))
						{
							num2 = 3;
							continue;
						}
						goto IL_007C;
					case 6:
						if (spr_u23E is spr\u1736)
						{
							num2 = 2;
							continue;
						}
						goto IL_0129;
					case 7:
						goto IL_0129;
					}
					break;
					IL_007C:
					spr_u3 = new spr\u2017(A_0);
					num2 = 0;
					continue;
					IL_0129:
					spr_u = spr_u23E as spr\u2077;
					spr_u3 = spr_u23E as spr\u2017;
					num2 = 5;
				}
			}
			IL_009E:
			base.ᜀ(PdfNamedAction.b("쎄\uee86\ue588ﾊ\ue88cﶎ", num), spr_u3);
			return;
			IL_0160:
			spr_u.ᜀ(0, spr_u3);
			return;
		}
		}
	}

	// Token: 0x060044AD RID: 17581 RVA: 0x003700F8 File Offset: 0x0036F0F8
	private byte[] ᜀ(byte[] A_0, spr\u24E7 A_1)
	{
		for (;;)
		{
			PdfDocumentBase pdfDocumentBase = A_1.ᜂ();
			spr\u23B8 spr_u23B = pdfDocumentBase.Security.Encryptor;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0 = spr_u23B.ᜀ(pdfDocumentBase.CurrentSavingObj.ᜀ, A_0, true);
					num = 2;
					continue;
				case 1:
					if (spr_u23B.\u171C())
					{
						num = 3;
						continue;
					}
					return A_0;
				case 2:
					return A_0;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return A_0;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 4:
					if (!this.ᜈ)
					{
						num = 0;
						continue;
					}
					return A_0;
				}
				break;
			}
		}
		return A_0;
	}

	// Token: 0x0400316A RID: 12650
	private new const string ᜀ = "stream";

	// Token: 0x0400316B RID: 12651
	private new const string ᜁ = "endstream";

	// Token: 0x0400316C RID: 12652
	private new byte[] ᜂ;

	// Token: 0x0400316D RID: 12653
	private Pdf3DAnimation ᜃ;

	// Token: 0x0400316E RID: 12654
	private new int ᜄ;

	// Token: 0x0400316F RID: 12655
	private new string ᜅ;

	// Token: 0x04003170 RID: 12656
	private new Pdf3DViewCollection ᜆ;

	// Token: 0x04003171 RID: 12657
	private new MemoryStream ᜇ;

	// Token: 0x04003172 RID: 12658
	private bool ᜈ;

	// Token: 0x04003173 RID: 12659
	private new bool ᜉ;

	// Token: 0x04003174 RID: 12660
	private bool ᜊ;
}
