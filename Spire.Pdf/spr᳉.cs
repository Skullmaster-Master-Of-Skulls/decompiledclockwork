using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Text;
using Spire.Pdf.Actions;

// Token: 0x02000BB5 RID: 2997
internal class spr\u1CC9
{
	// Token: 0x06005DFD RID: 24061 RVA: 0x004AD5EC File Offset: 0x004AC5EC
	static spr\u1CC9()
	{
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u1CC9.ᜀ = new Hashtable();
					FontFamily[] families = new InstalledFontCollection().Families;
					FontFamily[] array = families;
					int num = 0;
					if (true)
					{
					}
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							goto IL_0079;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								goto IL_0079;
							}
							break;
						case 3:
						{
							if (num >= array.Length)
							{
								num2 = 0;
								continue;
							}
							FontFamily fontFamily = array[num];
							spr\u1CC9.ᜀ[fontFamily.Name] = fontFamily;
							num++;
							num2 = 1;
							continue;
						}
						}
						break;
						IL_0079:
						num2 = 3;
					}
				}
				break;
			}
		}
	}

	// Token: 0x06005DFE RID: 24062 RVA: 0x004AD6B8 File Offset: 0x004AC6B8
	private spr\u1CC9()
	{
	}

	// Token: 0x06005DFF RID: 24063 RVA: 0x004AD6CC File Offset: 0x004AC6CC
	public static Font ᜀ(sprᝊ A_0, spr\u2058 A_1)
	{
		FontStyle fontStyle;
		for (;;)
		{
			fontStyle = A_0.ᜂ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!spr\u1CC9.ᜀ(A_0))
					{
						num = 2;
						continue;
					}
					goto IL_00E0;
				case 1:
					if (A_0.ᜍ())
					{
						num = 3;
						continue;
					}
					goto IL_00F3;
				case 2:
					IL_0111:
					try
					{
						Font font;
						for (;;)
						{
							FontFamily fontFamily = A_1.ᜀ(A_0);
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (fontFamily != null)
									{
										num = 1;
										continue;
									}
									num = 2;
									continue;
								case 1:
									font = new Font(fontFamily, A_0.ᜐ(), spr\u1CC9.ᜀ(fontFamily, fontStyle), GraphicsUnit.Point);
									num = 3;
									continue;
								case 2:
									goto IL_00A4;
								case 3:
									goto IL_009A;
								}
								break;
							}
						}
						IL_009A:
						return font;
						IL_00A4:
						goto IL_00E0;
					}
					catch (Exception)
					{
						goto IL_00E0;
					}
					goto IL_00A9;
				case 3:
					if (true)
					{
					}
					goto IL_00A9;
				case 4:
					goto IL_00F3;
				}
				break;
				IL_00A9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0111;
				default:
					if (false)
					{
					}
					fontStyle ^= FontStyle.Italic;
					num = 4;
					continue;
				}
				IL_00F3:
				num = 0;
			}
		}
		IL_00E0:
		return spr\u1CC9.ᜀ(A_0.ᜀ(), A_0.ᜐ(), fontStyle);
	}

	// Token: 0x06005E00 RID: 24064 RVA: 0x004AD800 File Offset: 0x004AC800
	public static Font ᜀ(string A_0, float A_1, FontStyle A_2)
	{
		Font font;
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			font = new Font(A_0, A_1, A_2, GraphicsUnit.Point);
		}
		catch (Exception)
		{
			FontFamily fontFamily = spr\u1CC9.ᜁ(A_0);
			FontStyle fontStyle = spr\u1CC9.ᜀ(fontFamily, A_2);
			font = new Font(fontFamily.Name, A_1, fontStyle, GraphicsUnit.Point);
		}
		if (true)
		{
		}
		return font;
	}

	// Token: 0x06005E01 RID: 24065 RVA: 0x004AD87C File Offset: 0x004AC87C
	private static FontFamily ᜁ(string A_0)
	{
		int num = 13;
		for (;;)
		{
			FontFamily fontFamily = spr\u1CC9.ᜀ(A_0);
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0077;
					default:
						if (false)
						{
						}
						if (fontFamily == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00D3;
					}
					break;
				case 1:
					fontFamily = spr\u1CC9.ᜀ(PdfNamedAction.b("\udf8a\ue48c\ue28e\uf490\ue092떔\ud996ﲘ\uec9a붜춞캠캢쒤즦", num));
					num2 = 6;
					continue;
				case 2:
					goto IL_007F;
				case 3:
					if (fontFamily == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0069;
				case 4:
					goto IL_0069;
				case 5:
					fontFamily = spr\u1CC9.ᜀ();
					num2 = 4;
					continue;
				case 6:
					goto IL_00D3;
				case 7:
					if (fontFamily == null)
					{
						goto IL_0077;
					}
					return fontFamily;
				}
				break;
				IL_0069:
				num2 = 7;
				continue;
				IL_0077:
				num2 = 2;
				continue;
				IL_00D3:
				if (true)
				{
				}
				num2 = 3;
			}
		}
		IL_007F:
		throw new InvalidOperationException(PdfNamedAction.b("얊\ue28c꾎\uf790ﲒﮔ\ue396\uea98뮚ﲜ\ued9e쒠莢첤즦\udaa8\udfaa첬쎮\uddb0횲톴鞶횸햺鶼쮾\ua9c0ꛂ\ue5c4듆냈룊만\uaace볐\ufdd2", num));
	}

	// Token: 0x06005E02 RID: 24066 RVA: 0x004AD980 File Offset: 0x004AC980
	private static FontStyle ᜀ(FontFamily A_0, FontStyle A_1)
	{
		int num = 11;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01B1;
				default:
					if (false)
					{
					}
					if (A_0.IsStyleAvailable(FontStyle.Bold | FontStyle.Italic))
					{
						num2 = 11;
						continue;
					}
					goto IL_01FF;
				}
				break;
			case 1:
				switch (A_1)
				{
				case FontStyle.Bold:
				case FontStyle.Italic:
					num2 = 10;
					continue;
				case FontStyle.Bold | FontStyle.Italic:
					num2 = 2;
					continue;
				default:
					num2 = 3;
					continue;
				}
				break;
			case 2:
				if (A_0.IsStyleAvailable(FontStyle.Italic))
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
			case 3:
				num2 = 13;
				continue;
			case 4:
				if (A_0.IsStyleAvailable(FontStyle.Bold))
				{
					num2 = 15;
					continue;
				}
				goto IL_00A2;
			case 5:
				if (A_0.IsStyleAvailable(FontStyle.Regular))
				{
					num2 = 14;
					continue;
				}
				num2 = 16;
				continue;
			case 6:
				goto IL_00F2;
			case 7:
				return FontStyle.Bold;
			case 8:
				return FontStyle.Italic;
			case 10:
				if (A_0.IsStyleAvailable(FontStyle.Bold | FontStyle.Italic))
				{
					num2 = 12;
					continue;
				}
				goto IL_00A2;
			case 11:
				return FontStyle.Bold | FontStyle.Italic;
			case 12:
				return FontStyle.Bold | FontStyle.Italic;
			case 13:
				goto IL_00A2;
			case 14:
				return FontStyle.Regular;
			case 15:
				return FontStyle.Bold;
			case 16:
				if (A_0.IsStyleAvailable(FontStyle.Bold))
				{
					num2 = 7;
					continue;
				}
				num2 = 17;
				continue;
			case 17:
				if (A_0.IsStyleAvailable(FontStyle.Italic))
				{
					goto IL_01B1;
				}
				num2 = 0;
				continue;
			case 18:
				return A_1;
			}
			if (A_0.IsStyleAvailable(A_1))
			{
				num2 = 18;
				continue;
			}
			num2 = 1;
			continue;
			IL_00A2:
			num2 = 5;
			continue;
			IL_01B1:
			num2 = 8;
		}
		return A_1;
		IL_00F2:
		if (true)
		{
		}
		return FontStyle.Italic;
		IL_01FF:
		throw new InvalidOperationException(PdfNamedAction.b("있\ue48a권\ue98eﺐﶒ\ue194\ue496릘\uf49aﮜ뾞햠쮢첤풦覨춪첬슮\ud8b0\udfb2체鞶\ud8b8즺\ud8bc龾ꃀ뗂꓄껆ꗈ\uaaca꿌ꏎ듐\ufdd2", num));
	}

	// Token: 0x06005E03 RID: 24067 RVA: 0x004ADBA0 File Offset: 0x004ACBA0
	private static FontFamily ᜀ(string A_0)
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
		return (FontFamily)spr\u1CC9.ᜀ[A_0];
	}

	// Token: 0x06005E04 RID: 24068 RVA: 0x004ADBEC File Offset: 0x004ACBEC
	private static FontFamily ᜀ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = spr\u1CC9.ᜀ.Values.GetEnumerator();
			FontFamily fontFamily2;
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
						goto IL_008F;
					case 3:
						goto IL_009A;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						FontFamily fontFamily = (FontFamily)enumerator.Current;
						fontFamily2 = fontFamily;
						num = 1;
						continue;
					}
					}
					num = 4;
				}
				IL_008F:
				return fontFamily2;
				IL_009A:
				goto IL_0032;
			}
			finally
			{
				for (;;)
				{
					IL_00B1:
					int num;
					IDisposable disposable;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00EB:
						disposable.Dispose();
						num = 0;
						break;
					default:
						if (false)
						{
						}
						disposable = enumerator as IDisposable;
						num = 1;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00FA;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_00FC;
						case 2:
							goto IL_00E9;
						}
						goto IL_00B1;
					}
					IL_00E9:
					goto IL_00EB;
				}
				IL_00FA:
				IL_00FC:;
			}
			return fontFamily2;
			IL_0032:
			return null;
		}
		}
	}

	// Token: 0x06005E05 RID: 24069 RVA: 0x004ADD08 File Offset: 0x004ACD08
	private static bool ᜀ(sprᝊ A_0)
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
		return spr\u1CC9.ᜀ.ContainsKey(A_0.ᜊ().\u1719());
	}

	// Token: 0x04004061 RID: 16481
	private static readonly Hashtable ᜀ;
}
