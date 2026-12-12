using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x02000184 RID: 388
internal class sprᢴ
{
	// Token: 0x06000DA4 RID: 3492 RVA: 0x000E3274 File Offset: 0x000E2274
	private sprᢴ()
	{
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x000E3288 File Offset: 0x000E2288
	internal static string ᜁ(ShapeType A_0)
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
		return (string)sprᢴ.ᜀ()[A_0];
	}

	// Token: 0x06000DA6 RID: 3494 RVA: 0x000E32D8 File Offset: 0x000E22D8
	internal static spr\u2588 ᜀ(ShapeType A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u2588 spr_u;
			for (;;)
			{
				IL_000E:
				for (;;)
				{
					IL_0043:
					if (true)
					{
					}
					object obj;
					Monitor.Enter(obj = sprᢴ.ᜃ);
					int num = 2;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
						{
							if (false)
							{
							}
							object obj2;
							switch (num)
							{
							case 0:
								if (spr_u == null)
								{
									num = 1;
									continue;
								}
								return spr_u;
							case 1:
								goto IL_0191;
							case 2:
								try
								{
									spr_u = (spr\u2588)sprᢴ.ᜂ[A_0];
									goto IL_014B;
								}
								finally
								{
									Monitor.Exit(obj);
								}
								goto IL_0191;
							case 3:
								try
								{
									num = 3;
									for (;;)
									{
										string text;
										switch (num)
										{
										case 0:
											goto IL_0136;
										case 1:
											goto IL_0142;
										case 2:
											goto IL_0136;
										case 4:
											spr_u = spr\u1DE1.ᜃ(new sprᨉ(text));
											sprᢴ.ᜂ[A_0] = spr_u;
											num = 0;
											continue;
										case 5:
											spr_u = (spr\u2588)sprᢴ.ᜂ[A_0];
											num = 2;
											continue;
										case 6:
											if (spr\u1CC6.ᜋ(text))
											{
												num = 4;
												continue;
											}
											goto IL_0136;
										}
										if (sprᢴ.ᜂ.ContainsKey(A_0))
										{
											num = 5;
											continue;
										}
										sprᢴ.ᜂ[A_0] = null;
										text = sprᢴ.ᜁ(A_0);
										num = 6;
										continue;
										IL_0136:
										num = 1;
									}
									IL_0142:
									return spr_u;
								}
								finally
								{
									Monitor.Exit(obj2);
								}
								goto IL_014B;
							}
							goto IL_0043;
							IL_014B:
							num = 0;
							break;
							IL_0191:
							Monitor.Enter(obj2 = sprᢴ.ᜃ);
							num = 3;
							break;
						}
						}
					}
				}
			}
			return spr_u;
		}
		}
	}

	// Token: 0x06000DA7 RID: 3495 RVA: 0x000E34B0 File Offset: 0x000E24B0
	public static string ᜀ(string A_0)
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
		return Encoding.ASCII.GetString(array);
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x000E3500 File Offset: 0x000E2500
	private static Hashtable ᜁ()
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			Stream stream = spr\u1DA1.ᜂ(ClipboardData.b("㑦ᥨɪὬ੮彰㝲\u1a74ᑶ坸⥺\u187c౾\uee80\uf682\uf784\ue486\uec88\uf88aꎌﲎ戀\uf292\ue594\uf296\ue998\ue99a\uf89c\uec9e쒠힢횤", num));
			Hashtable hashtable2;
			try
			{
				string text;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0185;
				default:
				{
					if (false)
					{
					}
					text = string.Empty;
					StreamReader streamReader = new StreamReader(stream);
					try
					{
						text = sprᢴ.ᜀ(ClipboardData.b("㝦Ⅸ㉪", num) + streamReader.ReadToEnd());
						goto IL_0185;
					}
					finally
					{
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)streamReader).Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_00B7;
							}
							if (streamReader == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_00B7:;
					}
					break;
				}
				}
				TextReader textReader;
				try
				{
					IL_00BA:
					for (;;)
					{
						Hashtable hashtable = new Hashtable(220);
						int num3 = -2;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								hashtable2 = hashtable;
								num2 = 4;
								continue;
							case 1:
							{
								string text2;
								if ((text2 = textReader.ReadLine()) == null)
								{
									num2 = 0;
									continue;
								}
								hashtable.Add((ShapeType)num3, text2);
								num3++;
								num2 = 3;
								continue;
							}
							case 2:
								goto IL_00F2;
							case 3:
								goto IL_00F2;
							case 4:
								goto IL_0142;
							}
							break;
							IL_00F2:
							num2 = 1;
						}
					}
					IL_0142:
					goto IL_01CF;
				}
				finally
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							((IDisposable)textReader).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_0182;
						}
						if (textReader == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_0182:;
				}
				IL_0185:
				textReader = new StringReader(text);
				goto IL_00BA;
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)stream).Dispose();
						num2 = 1;
						continue;
					case 1:
						goto IL_01CC;
					}
					if (stream == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_01CC:;
			}
			IL_01CF:
			if (true)
			{
			}
			return hashtable2;
		}
		}
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x000E373C File Offset: 0x000E273C
	private static Hashtable ᜀ()
	{
		for (;;)
		{
			IL_0000:
			int num = 2;
			for (;;)
			{
				object obj;
				switch (num)
				{
				case 0:
					goto IL_00B0;
				case 1:
					try
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0097;
							case 1:
								goto IL_009F;
							case 3:
								sprᢴ.ᜀ = sprᢴ.ᜁ();
								num = 0;
								continue;
							}
							if (sprᢴ.ᜀ == null)
							{
								num = 3;
								continue;
							}
							IL_0097:
							num = 1;
						}
						IL_009F:
						goto IL_00D6;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(obj);
					}
					goto IL_00B0;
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
						break;
					}
					break;
				}
				if (sprᢴ.ᜀ == null)
				{
					num = 0;
					continue;
				}
				goto IL_00D6;
				IL_00B0:
				Monitor.Enter(obj = sprᢴ.ᜁ);
				num = 1;
			}
		}
		IL_00D6:
		return sprᢴ.ᜀ;
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x000E3838 File Offset: 0x000E2838
	// Note: this type is marked as 'beforefieldinit'.
	static sprᢴ()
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
		sprᢴ.ᜁ = new object();
		sprᢴ.ᜂ = new Hashtable();
		sprᢴ.ᜃ = new object();
	}

	// Token: 0x0400171A RID: 5914
	private static volatile Hashtable ᜀ;

	// Token: 0x0400171B RID: 5915
	private static readonly object ᜁ;

	// Token: 0x0400171C RID: 5916
	private static readonly Hashtable ᜂ;

	// Token: 0x0400171D RID: 5917
	private static readonly object ᜃ;
}
