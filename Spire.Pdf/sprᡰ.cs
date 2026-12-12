using System;
using System.Collections;
using System.IO;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000B00 RID: 2816
internal class sprᡰ : spr\u22B8
{
	// Token: 0x06005833 RID: 22579 RVA: 0x0046A494 File Offset: 0x00469494
	static sprᡰ()
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			sprᡰ.ᜀ = new Hashtable();
			sprᡰ.ᜁ = new Hashtable();
			string text = PdfNamedAction.b("\u2d7d\uf07f\ueb81\uf683\ue385ꚇ\uda89\ue88b\ue88d뺏삑\uf193\ue595\uf797\uef99\uee9bﶝ얟톡誣ﲥ즧\udaa9쪫\ueaad\ud9af\udcb1펳풵\ud9b7캹쾻ﶽ꾿ꛁꇃ뗅", num);
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(text);
			try
			{
				StreamReader streamReader = new StreamReader(manifestResourceStream);
				try
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0119;
						case 1:
							num2 = 0;
							continue;
						case 4:
						{
							if (streamReader.EndOfStream)
							{
								num2 = 1;
								continue;
							}
							streamReader.ReadLine();
							string text2 = streamReader.ReadLine();
							spr\u1734 spr_u = new spr\u1734(text2);
							int num3 = spr\u22B8.ᜁ(spr_u.ᜀ().ToString());
							string text3 = spr_u.ᜃ();
							sprᡰ.ᜀ.Add(num3, text3);
							sprᡰ.ᜁ.Add(num3, text3);
							num2 = 3;
							continue;
						}
						}
						IL_00EB:
						num2 = 4;
						continue;
						goto IL_00EB;
					}
					IL_0119:;
				}
				finally
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_0156;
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
					IL_0156:;
				}
			}
			finally
			{
				for (;;)
				{
					IL_015B:
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_015B;
							default:
								if (false)
								{
								}
								((IDisposable)manifestResourceStream).Dispose();
								num2 = 1;
								continue;
							}
							break;
						case 1:
							goto IL_01B2;
						}
						if (manifestResourceStream == null)
						{
							goto IL_01B4;
						}
						num2 = 0;
					}
				}
				IL_01B2:
				IL_01B4:;
			}
			return;
		}
		}
	}

	// Token: 0x06005834 RID: 22580 RVA: 0x0046A694 File Offset: 0x00469694
	public override string ᜀ(int A_0)
	{
		if (!sprᡰ.ᜀ.ContainsKey(A_0))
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
				return string.Empty;
			}
		}
		if (true)
		{
		}
		return (string)sprᡰ.ᜀ[A_0];
	}

	// Token: 0x06005835 RID: 22581 RVA: 0x0046A700 File Offset: 0x00469700
	public override int ᜀ(string A_0)
	{
		if (!sprᡰ.ᜁ.ContainsKey(A_0))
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
				return 0;
			}
		}
		return (int)sprᡰ.ᜁ[A_0];
	}

	// Token: 0x04003E31 RID: 15921
	private new static readonly Hashtable ᜀ;

	// Token: 0x04003E32 RID: 15922
	private new static readonly Hashtable ᜁ;
}
