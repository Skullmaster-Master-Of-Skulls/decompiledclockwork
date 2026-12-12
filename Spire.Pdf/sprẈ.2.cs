using System;
using System.Collections;
using System.IO;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000639 RID: 1593
internal class sprẈ
{
	// Token: 0x06002DE2 RID: 11746 RVA: 0x002404E8 File Offset: 0x0023F4E8
	static sprẈ()
	{
		int num = 18;
		switch (0)
		{
		default:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				sprẈ.ᜀ = new Hashtable();
				sprẈ.ᜁ = new Hashtable();
				sprẈ.ᜂ = new Hashtable();
				string text = PdfNamedAction.b("쎏\ue291ﶓ\ue495ﶗ뒙첛瞧욟財\uf6a3쎥\udba7얩\ud9ab\udcad펯ힱ잳颵醴\udeb9펻\udcbdꖿ藁\ua8c3뿅룇ꋉ胋ꟍꏏꛑ䀘ꋕꃗ껙", num);
				Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(text);
				try
				{
					StreamReader streamReader = new StreamReader(manifestResourceStream);
					try
					{
						int num2 = 1;
						for (;;)
						{
							sprᭉ sprᭉ;
							switch (num2)
							{
							case 0:
								goto IL_0204;
							case 3:
							{
								object obj;
								if (obj is sprᭉ)
								{
									num2 = 12;
									continue;
								}
								goto IL_0233;
							}
							case 4:
								goto IL_0179;
							case 5:
								goto IL_0233;
							case 6:
							{
								object obj = sprẈ.ᜁ[sprᭉ.ᜀ()];
								num2 = 3;
								continue;
							}
							case 8:
								if (sprẈ.ᜂ.ContainsKey(sprᭉ.ᜅ()))
								{
									num2 = 10;
									continue;
								}
								sprẈ.ᜂ.Add(sprᭉ.ᜅ(), sprᭉ);
								num2 = 7;
								continue;
							case 9:
								goto IL_032F;
							case 10:
							{
								object obj2 = sprẈ.ᜂ[sprᭉ.ᜅ()];
								num2 = 16;
								continue;
							}
							case 11:
							{
								if (streamReader.EndOfStream)
								{
									num2 = 13;
									continue;
								}
								string text2 = streamReader.ReadLine();
								sprᭉ = new sprᭉ(text2);
								sprẈ.ᜀ.Add(sprᭉ.ᜁ(), sprᭉ);
								num2 = 17;
								continue;
							}
							case 12:
							{
								ArrayList arrayList = new ArrayList();
								object obj;
								arrayList.Add(obj);
								sprẈ.ᜁ[sprᭉ.ᜀ()] = arrayList;
								num2 = 5;
								continue;
							}
							case 13:
								num2 = 9;
								continue;
							case 14:
							{
								ArrayList arrayList2 = new ArrayList();
								object obj2;
								arrayList2.Add(obj2);
								sprẈ.ᜂ[sprᭉ.ᜅ()] = arrayList2;
								num2 = 0;
								continue;
							}
							case 15:
								goto IL_0179;
							case 16:
							{
								object obj2;
								if (obj2 is sprᭉ)
								{
									num2 = 14;
									continue;
								}
								goto IL_0204;
							}
							case 17:
								if (sprẈ.ᜁ.ContainsKey(sprᭉ.ᜀ()))
								{
									num2 = 6;
									continue;
								}
								sprẈ.ᜁ.Add(sprᭉ.ᜀ(), sprᭉ);
								num2 = 15;
								continue;
							}
							IL_0151:
							num2 = 11;
							continue;
							goto IL_0151;
							IL_0179:
							num2 = 8;
							continue;
							IL_0204:
							((IList)sprẈ.ᜂ[sprᭉ.ᜅ()]).Add(sprᭉ);
							num2 = 2;
							continue;
							IL_0233:
							((IList)sprẈ.ᜁ[sprᭉ.ᜀ()]).Add(sprᭉ);
							num2 = 4;
						}
						IL_032F:;
					}
					finally
					{
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_036C;
							case 2:
								((IDisposable)streamReader).Dispose();
								num2 = 0;
								continue;
							}
							if (streamReader == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_036C:;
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
							((IDisposable)manifestResourceStream).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_03AC;
						}
						if (manifestResourceStream == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_03AC:;
				}
				break;
			}
			}
			return;
		}
	}

	// Token: 0x06002DE3 RID: 11747 RVA: 0x002408E4 File Offset: 0x0023F8E4
	public static int[] ᜁ(string A_0)
	{
		if (!sprẈ.ᜀ.ContainsKey(A_0))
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
				return new int[1];
			}
		}
		if (true)
		{
		}
		return ((sprᭉ)sprẈ.ᜀ[A_0]).ᜃ();
	}

	// Token: 0x06002DE4 RID: 11748 RVA: 0x0024094C File Offset: 0x0023F94C
	public static int ᜀ(int A_0, spr\u22B8 A_1)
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
		return sprẈ.ᜁ(A_1.ᜀ(A_0))[0];
	}

	// Token: 0x06002DE5 RID: 11749 RVA: 0x00240998 File Offset: 0x0023F998
	public static int ᜀ(char A_0, spr\u22B8 A_1)
	{
		for (;;)
		{
			IL_004A:
			string[] array = sprẈ.ᜀ((int)A_0);
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004A;
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
				{
					if (array.Length == 0)
					{
						num = 5;
						continue;
					}
					int num2 = 0;
					int num3 = 0;
					num = 6;
					continue;
				}
				case 1:
				{
					if (true)
					{
					}
					int num2;
					int num3;
					if ((num2 = A_1.ᜀ(array[num3++])) >= 0)
					{
						num = 3;
						continue;
					}
					goto IL_0068;
				}
				case 2:
					num = 1;
					continue;
				case 3:
				{
					int num2;
					return num2;
				}
				case 4:
				{
					int num3;
					if (num3 < array.Length)
					{
						num = 2;
						continue;
					}
					int num2;
					return num2;
				}
				case 5:
					return 0;
				case 6:
					goto IL_0068;
				}
				break;
				IL_0068:
				num = 4;
			}
		}
		return 0;
	}

	// Token: 0x06002DE6 RID: 11750 RVA: 0x00240A6C File Offset: 0x0023FA6C
	public static string[] ᜀ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			object obj;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (obj is IList)
					{
						num = 7;
						continue;
					}
					goto IL_00E1;
				case 1:
					goto IL_0126;
				case 2:
					obj = sprẈ.ᜁ[A_0];
					num = 0;
					continue;
				case 3:
				{
					int num2;
					IList list;
					if (num2 >= list.Count)
					{
						num = 5;
						continue;
					}
					string[] array;
					array[num2] = ((sprᭉ)list[num2]).ᜁ();
					num2++;
					num = 1;
					continue;
				}
				case 4:
					goto IL_0126;
				case 5:
				{
					string[] array;
					return array;
				}
				case 7:
				{
					IList list = (IList)obj;
					string[] array = new string[list.Count];
					int num2 = 0;
					num = 4;
					continue;
				}
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (sprẈ.ᜁ.ContainsKey(A_0))
					{
						num = 2;
						continue;
					}
					goto IL_014F;
				}
				IL_0126:
				num = 3;
			}
			IL_00E1:
			if (true)
			{
			}
			return new string[] { ((sprᭉ)obj).ᜁ() };
			IL_014F:
			return new string[0];
		}
		}
	}

	// Token: 0x06002DE7 RID: 11751 RVA: 0x00240BD0 File Offset: 0x0023FBD0
	public static string[] ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			object obj;
			for (;;)
			{
				switch (num)
				{
				case 1:
				{
					int num2;
					IList list;
					if (num2 >= list.Count)
					{
						num = 7;
						continue;
					}
					string[] array;
					array[num2] = ((sprᭉ)list[num2]).ᜁ();
					num2++;
					num = 2;
					continue;
				}
				case 2:
					goto IL_011C;
				case 3:
					obj = sprẈ.ᜂ[A_0];
					num = 6;
					continue;
				case 4:
					goto IL_011C;
				case 5:
				{
					IList list = (IList)obj;
					string[] array = new string[list.Count];
					int num2 = 0;
					num = 4;
					continue;
				}
				case 6:
					if (obj is IList)
					{
						num = 5;
						continue;
					}
					goto IL_00DF;
				case 7:
				{
					string[] array;
					return array;
				}
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (sprẈ.ᜂ.ContainsKey(A_0))
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					goto IL_0145;
				}
				IL_011C:
				num = 1;
			}
			IL_00DF:
			return new string[] { ((sprᭉ)obj).ᜁ() };
			IL_0145:
			return new string[0];
		}
		}
	}

	// Token: 0x04002456 RID: 9302
	private static readonly Hashtable ᜀ;

	// Token: 0x04002457 RID: 9303
	private static readonly Hashtable ᜁ;

	// Token: 0x04002458 RID: 9304
	private static readonly Hashtable ᜂ;
}
