using System;
using System.Collections;
using Spire.Pdf.General.Paper.Base;

// Token: 0x0200070F RID: 1807
internal class spr\u22AE : spr\u19F0
{
	// Token: 0x0600350D RID: 13581 RVA: 0x002B4070 File Offset: 0x002B3070
	public void ᜀ(spr\u1BE7 A_0, sprᶃ A_1, ArrayList A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				ICollection collection = sprἧ.ᜀ(A_2);
				int num = 2;
				for (;;)
				{
					spr\u2025 spr_u2;
					FileFormat fileFormat;
					sprᲥ sprᲥ;
					switch (num)
					{
					case 0:
						try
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
								IEnumerator enumerator = collection.GetEnumerator();
								try
								{
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 1:
										{
											if (!enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											spr\u1945 spr_u = (spr\u1945)enumerator.Current;
											spr_u.ᜀ(spr_u2, fileFormat, sprᲥ);
											num = 4;
											continue;
										}
										case 2:
											goto IL_00EB;
										case 3:
											num = 2;
											continue;
										}
										IL_00A2:
										num = 1;
										continue;
										goto IL_00A2;
									}
									IL_00EB:;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable = enumerator as IDisposable;
										num = 1;
										for (;;)
										{
											switch (num)
											{
											case 0:
												goto IL_0133;
											case 1:
												if (disposable != null)
												{
													num = 2;
													continue;
												}
												goto IL_0135;
											case 2:
												disposable.Dispose();
												num = 0;
												continue;
											}
											break;
										}
									}
									IL_0133:
									IL_0135:;
								}
								break;
							}
							}
							spr_u2.ᜃ();
							A_0.ᜀ(spr_u2.ᜄ());
							return;
						}
						finally
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_0185;
								case 2:
									((IDisposable)spr_u2).Dispose();
									num = 1;
									continue;
								}
								if (spr_u2 == null)
								{
									break;
								}
								num = 2;
							}
							IL_0185:;
						}
						goto IL_0188;
					case 1:
						return;
					case 2:
						if (collection.Count == 0)
						{
							num = 1;
							continue;
						}
						goto IL_0188;
					}
					break;
					IL_0188:
					fileFormat = spr\u2075.\u171B(A_0.ᜁ());
					sprᲥ = A_1.ᜇ();
					spr_u2 = new spr\u2025(A_0);
					num = 0;
				}
			}
			return;
		}
	}
}
