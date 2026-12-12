using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x0200079E RID: 1950
internal class spr\u2163
{
	// Token: 0x06003B39 RID: 15161 RVA: 0x00300F58 File Offset: 0x002FFF58
	public static byte[] ᜀ(byte[] A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream(A_0);
			byte[] array4;
			try
			{
				for (;;)
				{
					spr\u25CD spr_u25CD = new spr\u25CD(memoryStream);
					short num2 = spr_u25CD.ᜃ();
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							int num4;
							if (num4 >= A_0.Length)
							{
								num3 = 2;
								continue;
							}
							int num5;
							byte[] array = sprᮼ.ᜀ(spr_u25CD.ᜁ(num5 - (int)memoryStream.Position));
							byte[] array2 = sprᮼ.ᜀ(spr_u25CD.ᜁ(num4 - (int)memoryStream.Position));
							byte[] array3 = sprᮼ.ᜀ(spr_u25CD.ᜁ(A_0.Length - (int)memoryStream.Position));
							array4 = sprᜥ.ᜀ(array, array2, array3);
							num3 = 1;
							continue;
						}
						case 1:
							goto IL_0178;
						case 2:
							goto IL_0115;
						case 3:
						{
							if (num2 != 3)
							{
								num3 = 6;
								continue;
							}
							spr_u25CD.ᜇ();
							int num5 = spr_u25CD.ᜇ();
							int num4 = spr_u25CD.ᜇ();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007D;
							default:
								if (false)
								{
								}
								num3 = 4;
								continue;
							}
							break;
						}
						case 4:
						{
							int num4;
							int num5;
							if (num5 <= num4)
							{
								num3 = 5;
								continue;
							}
							goto IL_0091;
						}
						case 5:
							num3 = 0;
							continue;
						case 6:
							goto IL_007B;
						}
						break;
					}
				}
				IL_007B:
				IL_007D:
				throw new InvalidOperationException(PdfNamedAction.b("⭽\uee7f\uf181\uf183\uf685\uf887\ue589ﺋ揄\uf58f\uf691뒓\udb95첗슙벛\ue89d얟킡힣쾥잧쒩芫", num));
				IL_0091:
				throw new InvalidOperationException(PdfNamedAction.b("⩽\ue87f\ue781ꒃ쮅\udc87튉겋\uea8d\uf18f\ue691\uf593뚕\uf197\ue999벛\uf09d쾟횡蒣킥즧용얫쪭麯", num));
				IL_0115:
				goto IL_0091;
				IL_0178:;
			}
			finally
			{
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 1:
						((IDisposable)memoryStream).Dispose();
						num3 = 2;
						continue;
					case 2:
						goto IL_01B5;
					}
					if (memoryStream == null)
					{
						break;
					}
					num3 = 1;
				}
				IL_01B5:;
			}
			return array4;
		}
		}
	}
}
