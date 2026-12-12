using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;
using Spire.Pdf.Actions;

// Token: 0x020004E8 RID: 1256
internal class spr\u2172 : sprὢ
{
	// Token: 0x06002183 RID: 8579 RVA: 0x0019E314 File Offset: 0x0019D314
	private static Hashtable ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_009E;
			case 1:
				try
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_008D;
						case 2:
							goto IL_0095;
						case 3:
							spr\u2172.ᜁ = spr\u2172.ᜀ();
							num = 1;
							continue;
						}
						if (spr\u2172.ᜁ == null)
						{
							num = 3;
							continue;
						}
						IL_008D:
						num = 2;
					}
					IL_0095:
					goto IL_00D6;
				}
				finally
				{
					object obj;
					Monitor.Exit(obj);
				}
				goto IL_009E;
			}
			if (true)
			{
			}
			if (spr\u2172.ᜁ == null)
			{
				num = 0;
				continue;
			}
			break;
			IL_009E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00D6;
			default:
			{
				if (false)
				{
				}
				object obj;
				Monitor.Enter(obj = spr\u2172.ᜀ);
				num = 1;
				break;
			}
			}
		}
		IL_00D6:
		return spr\u2172.ᜁ;
	}

	// Token: 0x06002184 RID: 8580 RVA: 0x0019E410 File Offset: 0x0019D410
	public string ᜂ(string A_0)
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
		return (string)spr\u2172.ᜁ()[A_0];
	}

	// Token: 0x06002185 RID: 8581 RVA: 0x0019E45C File Offset: 0x0019D45C
	private static Hashtable ᜀ()
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			Stream stream = spr\u1DA1.ᜂ(PdfNamedAction.b("Ȿ\uf180\uea82\uf784\ue286ꞈ\udb8a\ue98c\ue98e뾐솒\uf094\ue496\uf698\uee9a\uef9cﲞ쒠킢认\uf7a6\udba8캪\udeac쪮얰\ue0b2\uddb4횶즸\udeba캼", num));
			Hashtable hashtable2;
			try
			{
				string text = string.Empty;
				StreamReader streamReader = new StreamReader(stream);
				try
				{
					text = spr\u2172.ᜁ(streamReader.ReadToEnd());
					goto IL_01AB;
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A4;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A6;
							default:
								if (false)
								{
								}
								((IDisposable)streamReader).Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
						if (streamReader == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_00A4:
					IL_00A6:;
				}
				TextReader textReader;
				try
				{
					IL_00A7:
					for (;;)
					{
						Hashtable hashtable = new Hashtable(190);
						spr\u2172.ᜀ(textReader);
						int num2 = 6;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0158;
							case 1:
							{
								string text3;
								string text2 = spr\u2172.ᜀ(text3);
								hashtable.Add(text2, text3);
								num2 = 4;
								continue;
							}
							case 2:
							{
								string text3;
								if (!text3.StartsWith(PdfNamedAction.b("䍾꺀\uf382\uf784\ue286愈\uee8a歷\udc8e戀\uf292\ue594\uf296\udd98ﺚﮜ\uf69e쾠쪢톤좦잨\ud8aa鎬", num)))
								{
									num2 = 1;
									continue;
								}
								goto IL_0158;
							}
							case 3:
								goto IL_0168;
							case 4:
								goto IL_00E9;
							case 5:
							{
								string text3;
								if ((text3 = textReader.ReadLine()) == null)
								{
									num2 = 0;
									continue;
								}
								num2 = 2;
								continue;
							}
							case 6:
								goto IL_00E9;
							}
							break;
							IL_00E9:
							num2 = 5;
							continue;
							IL_0158:
							hashtable2 = hashtable;
							num2 = 3;
						}
					}
					IL_0168:
					goto IL_01F5;
				}
				finally
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_01A8;
						case 2:
							((IDisposable)textReader).Dispose();
							num2 = 0;
							continue;
						}
						if (textReader == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_01A8:;
				}
				IL_01AB:
				textReader = new StringReader(text);
				goto IL_00A7;
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01F2;
					case 2:
						((IDisposable)stream).Dispose();
						num2 = 0;
						continue;
					}
					if (stream == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_01F2:;
			}
			IL_01F5:
			if (true)
			{
			}
			return hashtable2;
		}
		}
	}

	// Token: 0x06002186 RID: 8582 RVA: 0x0019E6C0 File Offset: 0x0019D6C0
	public static string ᜁ(string A_0)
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
		byte[] array = Convert.FromBase64String(A_0);
		return Encoding.Unicode.GetString(array);
	}

	// Token: 0x06002187 RID: 8583 RVA: 0x0019E710 File Offset: 0x0019D710
	private static string ᜀ(string A_0)
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int num2 = A_0.IndexOf(PdfNamedAction.b("떈", num));
		int num3 = A_0.IndexOf(PdfNamedAction.b("랈", num));
		return A_0.Substring(num2 + 1, num3 - num2 - 1);
	}

	// Token: 0x06002188 RID: 8584 RVA: 0x0019E78C File Offset: 0x0019D78C
	private static void ᜀ(TextReader A_0)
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
		A_0.ReadLine();
		A_0.ReadLine();
	}

	// Token: 0x0600218A RID: 8586 RVA: 0x0019E7EC File Offset: 0x0019D7EC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2172()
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
		spr\u2172.ᜀ = new object();
	}

	// Token: 0x04001CE6 RID: 7398
	private static readonly object ᜀ;

	// Token: 0x04001CE7 RID: 7399
	private static volatile Hashtable ᜁ;
}
