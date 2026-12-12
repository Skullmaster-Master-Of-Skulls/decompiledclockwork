using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000728 RID: 1832
internal class spr\u20B4 : spr\u2343
{
	// Token: 0x060035E2 RID: 13794 RVA: 0x002B8A94 File Offset: 0x002B7A94
	internal spr\u20B4(spr\u25CD A_0)
	{
		int num = 2;
		base..ctor();
		this.ᜐ = A_0.ᜁ();
		this.ᜇ = A_0.ᜁ();
		this.ᜎ = A_0.ᜅ();
		this.ᜏ = A_0.ᜅ();
		this.ᜆ = A_0.ᜁ();
		this.ᜋ = A_0.ᜁ();
		this.ᜉ = A_0.ᜁ();
		this.ᜊ = A_0.ᜁ();
		this.ᜈ = A_0.ᜁ();
		int num2 = this.ᜐ;
		if (num2 != 65536)
		{
			if (num2 == 131072)
			{
				this.ᜍ = (int)A_0.ᜆ();
				this.ᜅ = new int[this.ᜍ];
				int num3 = 0;
				for (int i = 0; i < this.ᜅ.Length; i++)
				{
					ushort num4 = A_0.ᜆ();
					this.ᜅ[i] = (int)num4;
					if (num4 <= 32767)
					{
						num3 = Math.Max((int)num4, num3);
					}
				}
				int num5 = num3 - 258 + 1;
				num5 = ((num5 < 0) ? 0 : num5);
				this.ᜌ = new ArrayList(num5);
				for (int j = 0; j < num5; j++)
				{
					this.ᜌ.Add(spr\u20B4.ᜀ(A_0));
				}
				return;
			}
			if (num2 != 196608)
			{
				throw new InvalidOperationException(PdfNamedAction.b("핿\uec81\ue183ﺅ\uf887\uef89\uef8b揄\uf58f\uf691뒓욕\uf797\ue999\ue89b춝쎟킡춣횥\udca7誩\ud8ab쾭튯\udeb1톳隵캷\udfb9캻춽\ua9bf귁\uaac3\ue8c5", num));
			}
		}
	}

	// Token: 0x060035E3 RID: 13795 RVA: 0x002B8C10 File Offset: 0x002B7C10
	internal override void ᜀ(spr\u24E2 A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.ᜂ(this.ᜐ);
				A_0.ᜂ(this.ᜇ);
				A_0.ᜃ((int)this.ᜎ);
				A_0.ᜃ((int)this.ᜏ);
				A_0.ᜂ(this.ᜆ);
				A_0.ᜂ(this.ᜋ);
				A_0.ᜂ(this.ᜉ);
				A_0.ᜂ(this.ᜊ);
				A_0.ᜂ(this.ᜈ);
				int num2 = this.ᜐ;
				int num3 = 11;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 >= this.ᜌ.Count)
						{
							num3 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B9;
						default:
							if (false)
							{
							}
							spr\u20B4.ᜀ((string)this.ᜌ[num4], A_0);
							num4++;
							if (true)
							{
							}
							num3 = 5;
							continue;
						}
						break;
					}
					case 1:
						return;
					case 2:
						num3 = 10;
						continue;
					case 3:
						goto IL_0144;
					case 4:
						goto IL_0144;
					case 5:
						goto IL_01B9;
					case 6:
						if (num2 != 196608)
						{
							num3 = 2;
							continue;
						}
						return;
					case 7:
						goto IL_01B9;
					case 8:
					{
						int num5;
						int[] array;
						if (num5 >= array.Length)
						{
							num3 = 13;
							continue;
						}
						int num6 = array[num5];
						A_0.ᜃ(num6);
						num5++;
						num3 = 4;
						continue;
					}
					case 9:
					{
						if (num2 != 131072)
						{
							num3 = 14;
							continue;
						}
						A_0.ᜃ(this.ᜍ);
						int[] array = this.ᜅ;
						int num5 = 0;
						num3 = 3;
						continue;
					}
					case 10:
						goto IL_0231;
					case 11:
						if (num2 != 65536)
						{
							num3 = 12;
							continue;
						}
						return;
					case 12:
						num3 = 9;
						continue;
					case 13:
					{
						int num4 = 0;
						num3 = 7;
						continue;
					}
					case 14:
						num3 = 6;
						continue;
					}
					break;
					IL_0144:
					num3 = 8;
					continue;
					IL_01B9:
					num3 = 0;
				}
			}
			return;
			IL_0231:
			throw new InvalidOperationException(PdfNamedAction.b("⩾\uef80\ue682ﶄ\uf786\uec88\ue88a歷\uea8e\uf590뎒얔\uf896\uea98\uef9a캜ﲞ펠쪢햤펦覨\udfaa첬춮\uddb0횲閴솶\udcb8즺캼횾껀귂\uebc4", num));
		}
	}

	// Token: 0x060035E4 RID: 13796 RVA: 0x002B8E8C File Offset: 0x002B7E8C
	internal void ᜁ(sprᢚ A_0)
	{
		int num = 9;
		for (;;)
		{
			this.ᜋ = 0;
			this.ᜉ = 0;
			this.ᜊ = 0;
			this.ᜈ = 0;
			int num2 = this.ᜐ;
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 != 65536)
					{
						num3 = 2;
						continue;
					}
					return;
				case 1:
					goto IL_00A4;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A4;
					default:
						if (false)
						{
						}
						num3 = 5;
						continue;
					}
					break;
				case 3:
					num3 = 4;
					continue;
				case 4:
					if (num2 != 196608)
					{
						num3 = 6;
						continue;
					}
					return;
				case 5:
					if (num2 != 131072)
					{
						num3 = 3;
						continue;
					}
					goto IL_0091;
				case 6:
					num3 = 1;
					continue;
				}
				break;
			}
		}
		IL_0091:
		this.ᜀ(A_0);
		return;
		IL_00A4:
		throw new InvalidOperationException(PdfNamedAction.b("튆\ue788\uee8a\uf58cﾎ\uf490\uf092\ue194\uf296ﶘ뮚출\uf09e튠힢\uf6a4쒦\udba8슪\uddac\udbae醰잲풴햶햸\udeba鶼즾꓀뇂뛄껆ꛈꗊ\ue3cc", num));
	}

	// Token: 0x060035E5 RID: 13797 RVA: 0x002B8FA0 File Offset: 0x002B7FA0
	private void ᜀ(sprᢚ A_0)
	{
		switch (0)
		{
		default:
		{
			int[] array;
			ArrayList arrayList;
			for (;;)
			{
				array = new int[A_0.ᜁ()];
				arrayList = new ArrayList();
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_0061;
					case 1:
						if (num >= A_0.ᜁ())
						{
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0104;
						default:
						{
							if (false)
							{
							}
							int num3 = A_0.ᜅ(num);
							num4 = (int)A_0.ᜁ(num);
							num5 = this.ᜅ[num3];
							num2 = 9;
							continue;
						}
						}
						break;
					case 2:
					{
						if (num5 > 32767)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						string text = (string)this.ᜌ[num5 - 258];
						int num6 = arrayList.Add(text);
						array[num4] = (int)((ushort)(num6 + 258));
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_0104;
					case 4:
						goto IL_00E1;
					case 5:
						goto IL_0061;
					case 6:
						goto IL_0070;
					case 7:
						goto IL_00E1;
					case 8:
						goto IL_0102;
					case 9:
						if (num5 >= 258)
						{
							num2 = 3;
							continue;
						}
						goto IL_0070;
					}
					break;
					IL_0061:
					num++;
					num2 = 7;
					continue;
					IL_0070:
					array[num4] = (int)((ushort)num5);
					num2 = 5;
					continue;
					IL_00E1:
					num2 = 1;
					continue;
					IL_0104:
					num2 = 2;
				}
			}
			IL_0102:
			this.ᜍ = (int)((ushort)A_0.ᜁ());
			this.ᜅ = array;
			this.ᜌ = arrayList;
			return;
		}
		}
	}

	// Token: 0x060035E6 RID: 13798 RVA: 0x002B9148 File Offset: 0x002B8148
	private static string ᜀ(spr\u25CD A_0)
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
		int num = (int)A_0.ᜃ();
		byte[] array = A_0.ᜁ(num);
		Encoding ascii = Encoding.ASCII;
		return ascii.GetString(array);
	}

	// Token: 0x060035E7 RID: 13799 RVA: 0x002B91A0 File Offset: 0x002B81A0
	private static void ᜀ(string A_0, spr\u24E2 A_1)
	{
		int num = 15;
		if (A_0.Length <= 255)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				Encoding ascii = Encoding.ASCII;
				byte[] bytes = ascii.GetBytes(A_0);
				A_1.ᜀ((byte)bytes.Length);
				A_1.ᜀ(bytes, 0, bytes.Length);
				return;
			}
			}
		}
		throw new InvalidOperationException(PdfNamedAction.b("\ud98c\ue78e\uf490뎒얔\uf896\uea98\uef9a캜ﲞ펠쪢햤펦覨첪솬횮솰\udbb2閴\ud9b6\ud8b8횺\ud8bc龾\ua8c0냂\ue5c4돆ꛈ\ua4ca\uedccꏎ뻐뷒닔淪", num));
	}

	// Token: 0x04002928 RID: 10536
	internal new const int ᜀ = 65536;

	// Token: 0x04002929 RID: 10537
	internal const int ᜁ = 131072;

	// Token: 0x0400292A RID: 10538
	internal const int ᜂ = 151552;

	// Token: 0x0400292B RID: 10539
	internal new const int ᜃ = 196608;

	// Token: 0x0400292C RID: 10540
	private new const int ᜄ = 258;

	// Token: 0x0400292D RID: 10541
	internal int[] ᜅ;

	// Token: 0x0400292E RID: 10542
	internal int ᜆ;

	// Token: 0x0400292F RID: 10543
	internal int ᜇ;

	// Token: 0x04002930 RID: 10544
	internal int ᜈ;

	// Token: 0x04002931 RID: 10545
	internal int ᜉ;

	// Token: 0x04002932 RID: 10546
	internal int ᜊ;

	// Token: 0x04002933 RID: 10547
	internal int ᜋ;

	// Token: 0x04002934 RID: 10548
	internal ArrayList ᜌ;

	// Token: 0x04002935 RID: 10549
	internal int ᜍ;

	// Token: 0x04002936 RID: 10550
	internal short ᜎ;

	// Token: 0x04002937 RID: 10551
	internal short ᜏ;

	// Token: 0x04002938 RID: 10552
	internal int ᜐ;
}
