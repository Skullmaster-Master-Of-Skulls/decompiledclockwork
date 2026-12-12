using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x02000A03 RID: 2563
internal class spr\u1DA8 : spr\u1ABD
{
	// Token: 0x06004EE0 RID: 20192 RVA: 0x003FAB94 File Offset: 0x003F9B94
	internal override sprᣒ[] ᜀ()
	{
		sprᣒ[] array2;
		try
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IDictionary dictionary = sprᡕ.ᜀ();
					string[] array = spr\u1DA8.ᜁ();
					int num = 0;
					int num2 = 3;
					for (;;)
					{
						IEnumerator enumerator2;
						ArrayList arrayList;
						switch (num2)
						{
						case 0:
							if (spr\u1DA1.ᜊ() == Platform.Windows)
							{
								num2 = 13;
								continue;
							}
							goto IL_0201;
						case 1:
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										goto IL_02A5;
									case 2:
									{
										StringEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
										string text = enumerator.Current;
										dictionary[text] = text;
										num2 = 0;
										continue;
									}
									case 4:
										num2 = 1;
										continue;
									}
									IL_027F:
									num2 = 2;
									continue;
									goto IL_027F;
								}
								IL_02A5:
								goto IL_0225;
							}
							finally
							{
								for (;;)
								{
									IL_02DB:
									StringEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num2 = 0;
									for (;;)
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
											switch (num2)
											{
											case 0:
												goto IL_02ED;
											case 1:
												goto IL_030C;
											case 2:
												disposable.Dispose();
												num2 = 1;
												continue;
											}
											goto IL_02DB;
										}
										IL_02ED:
										if (disposable == null)
										{
											goto IL_030E;
										}
										num2 = 2;
									}
								}
								IL_030C:
								IL_030E:;
							}
							goto IL_030F;
						case 2:
						{
							string text2;
							StringEnumerator enumerator = spr\u1CC6.ᜀ(text2, true).GetEnumerator();
							num2 = 1;
							continue;
						}
						case 3:
							goto IL_007E;
						case 4:
						{
							if (num >= array.Length)
							{
								num2 = 12;
								continue;
							}
							string text2 = array[num];
							num2 = 5;
							continue;
						}
						case 5:
						{
							string text2;
							if (spr\u1CC6.ᜋ(text2))
							{
								num2 = 7;
								continue;
							}
							goto IL_0225;
						}
						case 6:
							try
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										if (!enumerator2.MoveNext())
										{
											num2 = 2;
											continue;
										}
										string text3 = (string)enumerator2.Current;
										arrayList.Add(new spr\u1A6C(text3));
										num2 = 4;
										continue;
									}
									case 2:
										num2 = 3;
										continue;
									case 3:
										goto IL_013F;
									}
									IL_0119:
									num2 = 0;
									continue;
									goto IL_0119;
								}
								IL_013F:
								goto IL_030F;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable2 = enumerator2 as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable2.Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_018A;
										case 2:
											if (disposable2 != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_018C;
										}
										break;
									}
								}
								IL_018A:
								IL_018C:;
							}
							goto IL_018D;
						case 7:
							goto IL_018D;
						case 8:
							goto IL_0332;
						case 9:
						{
							string text2;
							if (Directory.Exists(text2))
							{
								num2 = 2;
								continue;
							}
							goto IL_0225;
						}
						case 10:
							goto IL_0201;
						case 11:
							goto IL_007E;
						case 12:
							if (true)
							{
							}
							num2 = 0;
							continue;
						case 13:
							spr\u1DA1.ᜀ(dictionary);
							num2 = 10;
							continue;
						}
						break;
						IL_007E:
						num2 = 4;
						continue;
						IL_018D:
						num2 = 9;
						continue;
						IL_0201:
						arrayList = new ArrayList();
						enumerator2 = dictionary.Keys.GetEnumerator();
						num2 = 6;
						continue;
						IL_0225:
						num++;
						num2 = 11;
						continue;
						IL_030F:
						array2 = (sprᣒ[])arrayList.ToArray(typeof(sprᣒ));
						num2 = 8;
					}
				}
				IL_0332:
				break;
			}
		}
		catch (Exception)
		{
			array2 = new sprᣒ[0];
		}
		return array2;
	}

	// Token: 0x06004EE1 RID: 20193 RVA: 0x003FAF38 File Offset: 0x003F9F38
	internal static string[] ᜁ()
	{
		int num = 13;
		for (;;)
		{
			Platform platform = spr\u1DA1.ᜊ();
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00AB;
				case 1:
					switch (platform)
					{
					case Platform.Windows:
						goto IL_007D;
					case Platform.Unix:
						goto IL_00AD;
					case Platform.MacOS:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008E;
						default:
							goto IL_005D;
						}
						break;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_008E;
				}
				break;
				IL_008E:
				if (true)
				{
				}
				num2 = 0;
			}
		}
		IL_005D:
		if (false)
		{
		}
		return new string[] { PdfNamedAction.b("ꒊ소\ue68e\uf390\ue192\uf494\ue596\ue098뒚\udb9c\uf09e쾠힢횤", num) };
		IL_007D:
		return new string[] { spr\u1DA1.ᜇ() };
		IL_00AB:
		return new string[0];
		IL_00AD:
		return spr\u1DA1.ᜆ();
	}
}
