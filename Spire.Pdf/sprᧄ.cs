using System;
using System.IO;
using System.Reflection;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.PdfElement;

// Token: 0x02000634 RID: 1588
internal class sprᧄ : spr\u22B8
{
	// Token: 0x06002D99 RID: 11673 RVA: 0x00232344 File Offset: 0x00231344
	static sprᧄ()
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			string text = PdfNamedAction.b("힃\uf685\ue187\uf889\ue98bꂍ삏\uf691\uf293뢕쪗ﾙ\uef9b\uf19d햟킡잣쎥\udba7蒩\ue3ab춭쒯펱\ud8b3\uf5b5킷\udbb9캻ﶽ꾿ꛁꇃ뗅", num);
			sprᧄ.ᜀ = new spr\u23A1();
			sprᧄ.ᜁ = new spr\u2081();
			sprᧄ.ᜂ = new spr\u2087();
			sprᧄ.ᜃ = new sprῢ();
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(text);
			try
			{
				StreamReader streamReader = new StreamReader(manifestResourceStream);
				try
				{
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_015E;
							default:
							{
								if (false)
								{
								}
								sprἠ sprἠ;
								int num3 = spr\u22B8.ᜁ(sprἠ.ᜇ().ToString());
								string text2;
								sprᧄ.ᜀ.ᜀ(num3, text2);
								num2 = 9;
								continue;
							}
							}
							break;
						case 1:
						{
							sprἠ sprἠ;
							if (sprἠ.ᜇ() != 0)
							{
								goto IL_015E;
							}
							goto IL_00FE;
						}
						case 2:
						{
							sprἠ sprἠ;
							int num4 = spr\u22B8.ᜁ(sprἠ.ᜀ().ToString());
							string text2;
							sprᧄ.ᜃ.ᜀ(num4, text2);
							num2 = 7;
							continue;
						}
						case 3:
							goto IL_0149;
						case 4:
						{
							sprἠ sprἠ;
							if (sprἠ.ᜀ() != 0)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						case 5:
							goto IL_02A4;
						case 8:
							num2 = 5;
							continue;
						case 9:
							goto IL_00FE;
						case 10:
						{
							sprἠ sprἠ;
							int num5 = spr\u22B8.ᜁ(sprἠ.ᜆ().ToString());
							string text2;
							sprᧄ.ᜂ.ᜀ(num5, text2);
							num2 = 3;
							continue;
						}
						case 11:
						{
							sprἠ sprἠ;
							if (sprἠ.ᜄ() != 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_016C;
						}
						case 12:
							goto IL_016C;
						case 13:
						{
							sprἠ sprἠ;
							if (sprἠ.ᜆ() != 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_0149;
						}
						case 14:
						{
							if (streamReader.EndOfStream)
							{
								num2 = 8;
								continue;
							}
							streamReader.ReadLine();
							string text3 = streamReader.ReadLine();
							sprἠ sprἠ = new sprἠ(text3);
							string text2 = sprἠ.ᜂ();
							num2 = 11;
							continue;
						}
						case 15:
						{
							sprἠ sprἠ;
							int num6 = spr\u22B8.ᜁ(sprἠ.ᜄ().ToString());
							string text2;
							sprᧄ.ᜁ.ᜀ(num6, text2);
							num2 = 12;
							continue;
						}
						}
						goto IL_00C9;
						IL_00FE:
						num2 = 4;
						continue;
						IL_0121:
						num2 = 14;
						continue;
						IL_00C9:
						goto IL_0121;
						IL_0149:
						num2 = 1;
						continue;
						IL_015E:
						num2 = 0;
						continue;
						IL_016C:
						num2 = 13;
					}
					IL_02A4:;
				}
				finally
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_02E1;
						case 2:
							((IDisposable)streamReader).Dispose();
							num2 = 1;
							continue;
						}
						if (streamReader == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_02E1:;
				}
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0321;
					case 2:
						((IDisposable)manifestResourceStream).Dispose();
						num2 = 1;
						continue;
					}
					if (manifestResourceStream == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_0321:;
			}
			return;
		}
		}
	}

	// Token: 0x06002D9A RID: 11674 RVA: 0x002326AC File Offset: 0x002316AC
	public new static spr\u22B8 ᜀ(EncodingType A_0)
	{
		for (;;)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0080;
				case 1:
					goto IL_0028;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0028;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				break;
				IL_0028:
				if (true)
				{
				}
				switch (A_0)
				{
				case EncodingType.StandardEncoding:
					goto IL_0072;
				case EncodingType.MacRomanEncoding:
					goto IL_0088;
				case EncodingType.WinAnsiEncoding:
					goto IL_006C;
				case EncodingType.PDFDocEncoding:
					goto IL_0082;
				default:
					num = 2;
					break;
				}
			}
		}
		IL_006C:
		return sprᧄ.ᜂ;
		IL_0072:
		return sprᧄ.ᜁ;
		IL_0080:
		throw new NotSupportedException();
		IL_0082:
		return sprᧄ.ᜃ;
		IL_0088:
		return sprᧄ.ᜀ;
	}

	// Token: 0x04002433 RID: 9267
	private new static readonly spr\u23A1 ᜀ;

	// Token: 0x04002434 RID: 9268
	private new static readonly spr\u2081 ᜁ;

	// Token: 0x04002435 RID: 9269
	private new static readonly spr\u2087 ᜂ;

	// Token: 0x04002436 RID: 9270
	private new static readonly sprῢ ᜃ;
}
