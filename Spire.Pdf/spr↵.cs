using System;
using System.IO;
using System.Runtime.CompilerServices;
using Spire.Pdf.Actions;

// Token: 0x02000BC8 RID: 3016
internal class spr\u21B5
{
	// Token: 0x06005E86 RID: 24198 RVA: 0x004B2A8C File Offset: 0x004B1A8C
	public spr\u21B5(string A_0, string A_1)
	{
		int num = 10;
		base..ctor();
		spr\u1CC6.ᜁ(A_0, PdfNamedAction.b("\uf887\ueb89ﺋ揄\ude8f\uf391煉\uf395", num));
		this.ᜀ = A_0;
		this.ᜁ(A_1);
		this.ᜂ = new MemoryStream();
		this.ᜁ = new spr\u17C3(A_0);
	}

	// Token: 0x06005E87 RID: 24199 RVA: 0x004B2AE4 File Offset: 0x004B1AE4
	public string ᜁ()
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

	// Token: 0x06005E88 RID: 24200 RVA: 0x004B2B28 File Offset: 0x004B1B28
	public string ᜃ()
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
		return Path.GetExtension(this.ᜀ).TrimStart(new char[] { '.' });
	}

	// Token: 0x06005E89 RID: 24201 RVA: 0x004B2B80 File Offset: 0x004B1B80
	[CompilerGenerated]
	public string ᜄ()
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
		return this.ᜃ;
	}

	// Token: 0x06005E8A RID: 24202 RVA: 0x004B2BC4 File Offset: 0x004B1BC4
	[CompilerGenerated]
	public void ᜁ(string A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06005E8B RID: 24203 RVA: 0x004B2C08 File Offset: 0x004B1C08
	public Stream ᜅ()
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

	// Token: 0x06005E8C RID: 24204 RVA: 0x004B2C4C File Offset: 0x004B1C4C
	public void ᜀ(Stream A_0)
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

	// Token: 0x06005E8D RID: 24205 RVA: 0x004B2C90 File Offset: 0x004B1C90
	public spr\u17C3 ᜂ()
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

	// Token: 0x06005E8E RID: 24206 RVA: 0x004B2CD4 File Offset: 0x004B1CD4
	public void ᜂ(string A_0)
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
			Stream stream = File.Create(A_0);
			try
			{
				if (true)
				{
				}
				this.ᜂ.Position = 0L;
				spr\u1CC6.ᜀ(this.ᜂ, stream);
				this.ᜂ.Position = 0L;
			}
			finally
			{
				this.ᜂ.Close();
			}
			break;
		}
		}
	}

	// Token: 0x06005E8F RID: 24207 RVA: 0x004B2D5C File Offset: 0x004B1D5C
	public string ᜀ(string A_0)
	{
		int num = 4;
		int num2 = 6;
		string text;
		sprἌ sprἌ;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (text.StartsWith(PdfNamedAction.b("\ue481\ued83\uea85\ued87낉ꎋꆍ", num)))
				{
					num2 = 10;
					continue;
				}
				return text;
			case 1:
				if (spr\u1A74.ᜇ(sprἌ.ᜂ()))
				{
					num2 = 3;
					continue;
				}
				goto IL_0179;
			case 2:
				goto IL_00D0;
			case 3:
				goto IL_00FB;
			case 4:
				goto IL_0055;
			case 5:
				if (sprἌ == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 8;
				continue;
			case 7:
				text = sprἌ.ᜂ();
				num2 = 0;
				continue;
			case 8:
				if (sprἌ.ᜀ())
				{
					num2 = 7;
					continue;
				}
				num2 = 1;
				continue;
			case 9:
				goto IL_012F;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FD;
				default:
					if (false)
					{
					}
					text = text.Replace(PdfNamedAction.b("\ue481\ued83\uea85\ued87낉ꎋꆍ", num), "");
					text = spr\u1A74.ᜄ(text);
					num2 = 9;
					continue;
				}
				break;
			}
			if (!spr\u1CC6.ᜋ(A_0))
			{
				num2 = 4;
			}
			else
			{
				sprἌ = this.ᜁ.ᜀ(A_0);
				num2 = 5;
			}
		}
		IL_0055:
		goto IL_00FD;
		IL_00D0:
		return "";
		IL_00FB:
		if (true)
		{
		}
		return sprἌ.ᜂ();
		IL_00FD:
		return "";
		IL_012F:
		return text;
		IL_0179:
		return this.ᜀ(sprἌ);
	}

	// Token: 0x06005E90 RID: 24208 RVA: 0x004B2EEC File Offset: 0x004B1EEC
	public string ᜀ(sprἌ A_0)
	{
		int num = 15;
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
			if (!A_0.ᜀ())
			{
				return spr\u2303.ᜀ(this.ᜀ, A_0.ᜂ());
			}
			break;
		}
		throw new InvalidOperationException(PdfNamedAction.b("첌\ue18e놐朗ﮔ\ue396ﲘ\ue99a\uf39cﺞ춠莢삤쮦첨욪좬솮얰鎲\udcb4쒶馸\udeba얼쾾꓀ꃂ뇄ꋆ귈\ue5ca", num));
	}

	// Token: 0x06005E91 RID: 24209 RVA: 0x004B2F60 File Offset: 0x004B1F60
	public MemoryStream ᜀ()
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
		return spr\u1CC6.ᜁ(this.ᜂ);
	}

	// Token: 0x04004098 RID: 16536
	private readonly string ᜀ;

	// Token: 0x04004099 RID: 16537
	private readonly spr\u17C3 ᜁ;

	// Token: 0x0400409A RID: 16538
	private Stream ᜂ;

	// Token: 0x0400409B RID: 16539
	[CompilerGenerated]
	private string ᜃ;
}
