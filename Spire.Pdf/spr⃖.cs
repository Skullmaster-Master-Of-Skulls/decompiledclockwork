using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x020006DA RID: 1754
internal class spr\u20D6 : spr\u1DFF
{
	// Token: 0x060033D0 RID: 13264 RVA: 0x002A8C90 File Offset: 0x002A7C90
	public sprᢻ ᜀ(spr\u2512 A_0)
	{
		int num = 13;
		sprᢻ sprᢻ;
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ = A_0;
			this.ᜁ();
			this.ᜀ();
			sprᢻ = this.ᜁ;
		}
		catch (spr\u222D)
		{
			throw;
		}
		catch (Exception ex)
		{
			throw new sprḒ(PdfNamedAction.b("춊\ue28c\ue18e\ue590뎒\ue594\uf696\ueb98\ue89a\uf49c\uf19e욠莢삤\udfa6쪨캪\uddac\udbae\ud8b0\udcb2\udbb4", num), ex);
		}
		if (true)
		{
		}
		return sprᢻ;
	}

	// Token: 0x060033D1 RID: 13265 RVA: 0x002A8D28 File Offset: 0x002A7D28
	private void ᜁ()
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
	}

	// Token: 0x060033D2 RID: 13266 RVA: 0x002A8D64 File Offset: 0x002A7D64
	private void ᜀ()
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			string text = string.Empty;
			Stream stream = this.ᜀ.ᜀ();
			try
			{
				for (;;)
				{
					stream.Position = 0L;
					byte[] array = new byte[stream.Length];
					stream.Read(array, 0, (int)stream.Length);
					string @string = Encoding.ASCII.GetString(array);
					MatchCollection matchCollection = spr\u20D6.ᜂ.Matches(@string);
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (matchCollection.Count > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_00FA;
						case 1:
							goto IL_00FA;
						case 2:
							text = matchCollection[0].Groups[PdfNamedAction.b("\ueb84\ue686\ue488\uee8a", num)].Value;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 3:
							goto IL_0123;
						}
						break;
						IL_00FA:
						this.ᜁ = new sprᢻ(text, text, spr\u25A2.ᜂ(), new spr᥍(this.ᜀ));
						num2 = 3;
					}
				}
				IL_0123:;
			}
			finally
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						stream.Close();
						num2 = 4;
						continue;
					case 1:
						if (this.ᜀ.ᜃ())
						{
							num2 = 0;
							continue;
						}
						goto IL_0198;
					case 2:
						num2 = 1;
						continue;
					case 4:
						goto IL_0196;
					}
					if (true)
					{
					}
					if (this.ᜀ == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_0196:
				IL_0198:;
			}
			return;
		}
		}
	}

	// Token: 0x060033D3 RID: 13267 RVA: 0x002A8F1C File Offset: 0x002A7F1C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u20D6()
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u20D6.ᜂ = new Regex(PdfNamedAction.b("\uda85ꞇ첉\ue38b\ue08d\ue48f\udc91\uf593ﮕﶗ솙슛슝辟ﾡ躣馥\uf4a7薩蒫醭貯\udcb1햳\udbb5\uddb7蒹钻邽\ue9bf\ue8c1\ufbc3\uefc5\ue0c7\ue2c9郋駍듏럑닓ￕꓗ\uf2d9胛觝鋟蟡藣若蟧蓩胫韭탯雱釳郵퇷폹", num), RegexOptions.Compiled);
	}

	// Token: 0x04002868 RID: 10344
	private spr\u2512 ᜀ;

	// Token: 0x04002869 RID: 10345
	private sprᢻ ᜁ;

	// Token: 0x0400286A RID: 10346
	private static Regex ᜂ;
}
