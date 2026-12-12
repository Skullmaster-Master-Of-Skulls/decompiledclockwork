using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Functions;

// Token: 0x02000A7E RID: 2686
internal class sprᥱ : PdfFunction
{
	// Token: 0x06005449 RID: 21577 RVA: 0x0043AC7C File Offset: 0x00439C7C
	internal sprᥱ(float[] A_0, float[] A_1, int[] A_2, byte[] A_3)
		: this()
	{
		this.ᜀ(A_0, A_1, A_2, A_3);
		this.ᜀ(A_0, A_1);
		this.ᜀ(A_2, A_3);
	}

	// Token: 0x0600544A RID: 21578 RVA: 0x0043ACAC File Offset: 0x00439CAC
	internal sprᥱ(float[] A_0, float[] A_1, int[] A_2, int[] A_3)
		: this()
	{
		this.ᜀ(A_0, A_1, A_2, A_3);
		this.ᜀ(A_0, A_1);
		this.ᜀ(A_2, A_3);
	}

	// Token: 0x0600544B RID: 21579 RVA: 0x0043ACDC File Offset: 0x00439CDC
	internal sprᥱ(float[] A_0, float[] A_1, int[] A_2, float[] A_3, int A_4)
		: this()
	{
		this.ᜀ(A_0, A_1, A_2, A_3);
		base.Dictionary;
	}

	// Token: 0x0600544C RID: 21580 RVA: 0x0043AD04 File Offset: 0x00439D04
	private sprᥱ()
	{
		int num = 4;
		base..ctor(new sprᩏ());
		base.Dictionary.ᜁ(PdfNamedAction.b("쒁\uf183\ue885\ueb87ﺉ\ue58b\ue18dﺏ욑\ued93\ue695ﶗ", num), new spr\u22BC(0));
	}

	// Token: 0x0600544D RID: 21581 RVA: 0x0043AD44 File Offset: 0x00439D44
	private void ᜀ(float[] A_0, float[] A_1, int[] A_2, Array A_3)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_00B9;
				case 1:
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 4;
					continue;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A9;
					default:
						goto IL_0134;
					}
					break;
				case 3:
					goto IL_0108;
				case 4:
				{
					if (A_3 == null)
					{
						num2 = 6;
						continue;
					}
					int num3 = A_1.Length;
					num4 = A_0.Length;
					int length = A_3.Length;
					num2 = 10;
					continue;
				}
				case 6:
					goto IL_01F1;
				case 7:
				{
					int num3;
					if (num3 <= 0)
					{
						num2 = 2;
						continue;
					}
					double num5 = (double)(num3 * num4 / 4);
					num2 = 8;
					continue;
				}
				case 8:
				{
					int length;
					double num5;
					if ((double)length < num5)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				case 9:
					goto IL_0065;
				case 10:
					goto IL_00A9;
				case 11:
					goto IL_00DC;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 1;
				continue;
				IL_00A9:
				if (num4 <= 0)
				{
					num2 = 0;
				}
				else
				{
					num2 = 7;
				}
			}
			IL_0065:
			throw new ArgumentNullException(PdfNamedAction.b("\ue88b\ue18dﶏ\uf391ﶓ\uf895", num));
			IL_00B9:
			throw new ArgumentException(PdfNamedAction.b("\ud88b\ue68d\uf58f늑\uf593\ue495\uea97ﮙ\ue59b뺝좟쎡힣蚥욧얩貫쮭\udeaf\uddb1솳통킷骹\ud9bb튽ꖿ꿁ꇃ\ua8c5볇막", num), PdfNamedAction.b("\ue88b\ue18dﶏ\uf391ﶓ\uf895", num));
			IL_00DC:
			throw new ArgumentNullException(PdfNamedAction.b("ﺋ\uef8dﺏ\uf591\uf193", num));
			IL_0108:
			throw new ArgumentException(PdfNamedAction.b("\ud88b\ue68d\uf58f\ue091\uf193뚕\uf197\ue999벛\uf09d쾟芡솣좥잧\udfa9쮫욭邯솱햳\udbb5좷횹\ud9bb춽", num), PdfNamedAction.b("ﾋ\uef8dﶏ\ue291\uf893\uf395\ueb97", num));
			IL_0134:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\ud88b\ue68d\uf58f늑\uf593\ue495\uea97ﮙ\ue59b뺝좟쎡힣蚥욧얩貫쮭\udeaf\uddb1솳통킷骹\ud9bb튽ꖿ꿁ꇃ\ua8c5볇막", num), PdfNamedAction.b("ﺋ\uef8dﺏ\uf591\uf193", num));
			IL_01F1:
			throw new ArgumentNullException(PdfNamedAction.b("ﾋ\uef8dﶏ\ue291\uf893\uf395\ueb97", num));
		}
		}
	}

	// Token: 0x0600544E RID: 21582 RVA: 0x0043AF44 File Offset: 0x00439F44
	private void ᜀ(float[] A_0, float[] A_1)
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
		base.Domain = new spr\u2077(A_0);
		base.Range = new spr\u2077(A_1);
	}

	// Token: 0x0600544F RID: 21583 RVA: 0x0043AF98 File Offset: 0x00439F98
	private void ᜀ(int[] A_0, byte[] A_1)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		sprᩏ sprᩏ = base.Dictionary as sprᩏ;
		base.Dictionary.ᜁ(PdfNamedAction.b("\ud88a\ue48c\uf58e\uf490", num), new spr\u2077(A_0));
		base.Dictionary.ᜁ(PdfNamedAction.b("즊\ue48cﮎ\ue290쎒\uf094\ue596쪘漢\uf09c\uef9e춠욢", num), new spr\u22BC(8));
		sprᩏ.ᜀ(A_1);
	}

	// Token: 0x06005450 RID: 21584 RVA: 0x0043B030 File Offset: 0x0043A030
	private void ᜀ(int[] A_0, int[] A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			sprᩏ sprᩏ;
			byte[] array;
			for (;;)
			{
				sprᩏ = base.Dictionary as sprᩏ;
				base.Dictionary.ᜁ(PdfNamedAction.b("\udc8e\uf890\ue992\uf094", num), new spr\u2077(A_0));
				base.Dictionary.ᜁ(PdfNamedAction.b("춎\uf890\ue792\ue694잖ﲘ\ue99a캜ﺞ철펢즤슦", num), new spr\u22BC(32));
				array = new byte[A_1.Length * 4];
				int num2 = 0;
				int num3 = 0;
				int num4 = 1;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						if (num3 >= A_1.Length)
						{
							num4 = 3;
							continue;
						}
						int num5 = A_1[num3];
						BitConverter.GetBytes(num5).CopyTo(array, num2);
						num2 += 4;
						num3++;
						if (true)
						{
						}
						num4 = 2;
						continue;
					}
					case 1:
						goto IL_0099;
					case 2:
						goto IL_0112;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0112;
						default:
							goto IL_00D9;
						}
						break;
					}
					break;
					IL_0099:
					num4 = 0;
					continue;
					IL_0112:
					goto IL_0099;
				}
			}
			IL_00D9:
			if (false)
			{
			}
			sprᩏ.ᜀ(array);
			return;
		}
		}
	}
}
