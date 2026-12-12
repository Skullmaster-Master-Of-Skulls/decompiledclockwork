using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x020009D8 RID: 2520
internal class spr\u18F8 : spr\u1AAE
{
	// Token: 0x06004D6C RID: 19820 RVA: 0x003ECDA8 File Offset: 0x003EBDA8
	internal spr\u18F8(sprῑ A_0, sprά A_1)
	{
		int num = 11;
		base..ctor(PdfNamedAction.b("Ꚉ\ud98a\ue88cﲎﺐ\ue692\ue794\uf496ﲘ\ue89a", num), A_1);
		this.ᜀ = A_0;
	}

	// Token: 0x06004D6D RID: 19821 RVA: 0x003ECDDC File Offset: 0x003EBDDC
	internal sprῑ ᜂ()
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

	// Token: 0x06004D6E RID: 19822 RVA: 0x003ECE20 File Offset: 0x003EBE20
	internal spr\u21B5 ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06004D6F RID: 19823 RVA: 0x003ECE64 File Offset: 0x003EBE64
	[CompilerGenerated]
	internal spr᱖ ᜀ()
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

	// Token: 0x06004D70 RID: 19824 RVA: 0x003ECEA8 File Offset: 0x003EBEA8
	[CompilerGenerated]
	internal void ᜀ(spr᱖ A_0)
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

	// Token: 0x06004D71 RID: 19825 RVA: 0x003ECEEC File Offset: 0x003EBEEC
	internal override string ᜀ(spr\u24A2 A_0)
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = base.ᜀ(A_0);
		this.ᜁ.ᜂ().ᜀ(PdfNamedAction.b("\ue087ﺉ\uf88bﺍꪏ붑뮓\ue595ﮗ\uf299鍊\uf39d솟톡誣쮥솧즩\udeab솭쎯\uddb1튳습隷\ud9b9펻펽\uefbf뫁듃뗅\ue7c7\uf8c9ﳋﻍ\ue5cf\ufdd1\ue4d3\ue0d5\uf7d7꣙맛꿝闟诡難菥賧쟩黫语華鷱至蓵鯷鿹", num), text, false);
		return text;
	}

	// Token: 0x06004D72 RID: 19826 RVA: 0x003ECF5C File Offset: 0x003EBF5C
	internal override spr\u235B ᜀ(byte[] A_0, sprᢕ A_1)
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
		spr\u235B spr_u235B = base.ᜀ(A_0, A_1);
		this.ᜁ.ᜂ().ᜀ(PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue191\uf793ﺕﶗ\uf799ﶛ\ued9d躟쾡춣얥\udaa7얩\udfab솭횯욱骳햵ힷힹ鎻욽낿뇁\uebc3\uf4c5\uf8c7韛溜\ue1cd\ue0cf\ue4d1ﯓꓕ뷗ꯙ\ua9db럝鋟蟡胣쯥髧迩鿫臭藯胱音鏵", num), spr_u235B.ᜁ(), false);
		return spr_u235B;
	}

	// Token: 0x06004D73 RID: 19827 RVA: 0x003ECFD0 File Offset: 0x003EBFD0
	internal override void ᜁ()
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
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				IDictionaryEnumerator enumerator = base.ᜆ().GetEnumerator();
				try
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							num = 4;
							continue;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							this.ᜀ.ᜁ().ᜀ(sprᴧ.ᜀ((spr\u1BA2)dictionaryEntry.Value, (string)dictionaryEntry.Key));
							num = 3;
							continue;
						}
						case 4:
							goto IL_01C4;
						}
						IL_0158:
						num = 2;
						continue;
						goto IL_0158;
					}
					IL_01C4:
					break;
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
									num = 2;
									continue;
								}
								goto IL_0210;
							case 1:
								goto IL_020E;
							case 2:
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_020E:
					IL_0210:;
				}
				return;
			}
			}
			break;
		}
		for (;;)
		{
			IEnumerator enumerator2 = base.ᜅ().Values.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 2:
						goto IL_00CB;
					case 4:
					{
						if (!enumerator2.MoveNext())
						{
							num = 0;
							continue;
						}
						spr\u235B spr_u235B = (spr\u235B)enumerator2.Current;
						spr\u21B5 spr_u21B = spr\u18F8.ᜀ(spr_u235B);
						this.ᜀ.ᜁ().ᜀ(spr_u21B);
						num = 1;
						continue;
					}
					}
					IL_0075:
					num = 4;
					continue;
					goto IL_0075;
				}
				IL_00CB:
				break;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator2 as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0116;
						case 1:
							disposable2.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable2 != null)
							{
								num = 1;
								continue;
							}
							goto IL_0118;
						}
						break;
					}
				}
				IL_0116:
				IL_0118:;
			}
		}
	}

	// Token: 0x06004D74 RID: 19828 RVA: 0x003ED20C File Offset: 0x003EC20C
	internal void ᜀ(int A_0)
	{
		int num = 5;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u21B5 spr_u21B = new spr\u21B5(string.Format(PdfNamedAction.b("겂솄\ue886\uea88ﺊ\ue08c\uea8eﾐ\ue792\ue694뢖ꢘ뒚출ﺞ욠욢횤袦튨鮪킬膮ힰ쎲풴킶\udcb8", num), A_0), PdfNamedAction.b("\ue282\uf584\uf786\ue588\ue28a\uee8c\uee8e\ue590朗杖練뚘\ued9a\uf39cﮞ辠캢횤誦\ud9a8쪪캬쒮킰풲킴馶솸쮺캼銾Ꟁꫂ뷄ꋆ귈믊곌꣎듐\uf8d2귔뫖뗘", num));
		this.ᜀ.ᜁ().ᜀ(spr_u21B);
		this.ᜁ = spr_u21B;
	}

	// Token: 0x06004D75 RID: 19829 RVA: 0x003ED298 File Offset: 0x003EC298
	private static spr\u21B5 ᜀ(spr\u235B A_0)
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
		FileFormat fileFormat = spr\u2075.\u171B(A_0.ᜀ());
		spr\u21B5 spr_u21B = new spr\u21B5(A_0.ᜁ(), spr\u18F8.ᜀ(fileFormat));
		spr_u21B.ᜅ().Write(A_0.ᜀ(), 0, A_0.ᜀ().Length);
		return spr_u21B;
	}

	// Token: 0x06004D76 RID: 19830 RVA: 0x003ED30C File Offset: 0x003EC30C
	private static string ᜀ(FileFormat A_0)
	{
		int num = 4;
		for (;;)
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
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A0;
					case 1:
						if (true)
						{
						}
						num2 = 0;
						continue;
					case 2:
						switch (A_0)
						{
						case FileFormat.Jpeg:
							goto IL_007E;
						case FileFormat.Png:
							goto IL_006F;
						case FileFormat.Bmp:
							goto IL_00B1;
						case FileFormat.Tiff:
							goto IL_00A2;
						default:
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
				break;
			}
			}
		}
		IL_006F:
		return PdfNamedAction.b("\ueb81\ue983\ue785\uef87\uef89ꎋﺍﺏ\uf591", num);
		IL_007E:
		return PdfNamedAction.b("\ueb81\ue983\ue785\uef87\uef89ꎋ\ue48d\ue08f\uf791\uf393", num);
		IL_00A0:
		goto IL_00B1;
		IL_00A2:
		return PdfNamedAction.b("\ueb81\ue983\ue785\uef87\uef89ꎋ揄憐\uf491\uf293", num);
		IL_00B1:
		throw new InvalidOperationException(PdfNamedAction.b("힁\uea83\ue385\uf087憎\ue98b\ued8d\ue48f\uf791\uf093뚕\uf197\uf799ﶛ劣얟芡킣\udfa5\ud8a7쾩芫", num));
	}

	// Token: 0x04003829 RID: 14377
	private new readonly sprῑ ᜀ;

	// Token: 0x0400382A RID: 14378
	private new spr\u21B5 ᜁ;

	// Token: 0x0400382B RID: 14379
	[CompilerGenerated]
	private spr᱖ ᜂ;
}
