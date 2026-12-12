using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x0200093E RID: 2366
internal class spr\u1AFD
{
	// Token: 0x06004894 RID: 18580 RVA: 0x003A45A8 File Offset: 0x003A35A8
	internal static void ᜁ(ArrayList A_0)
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
		spr\u1AFD.ᜀ(A_0, 0, A_0.Count);
	}

	// Token: 0x06004895 RID: 18581 RVA: 0x003A45F0 File Offset: 0x003A35F0
	internal static void ᜀ(ArrayList A_0, int A_1, int A_2)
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
		IComparer comparer = new spr\u1AFD.ᜀ();
		A_0.Sort(A_1, A_2, comparer);
	}

	// Token: 0x06004896 RID: 18582 RVA: 0x003A463C File Offset: 0x003A363C
	internal static void ᜀ(ArrayList A_0)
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
		IComparer comparer = new spr\u1AFD.ᜁ();
		A_0.Sort(comparer);
	}

	// Token: 0x0200093F RID: 2367
	private class ᜁ : IComparer
	{
		// Token: 0x06004898 RID: 18584 RVA: 0x003A4698 File Offset: 0x003A3698
		public int ᜀ(object A_0, object A_1)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					IL_0068:
					sprἂ sprἂ = A_0 as sprἂ;
					sprἂ sprἂ2 = A_1 as sprἂ;
					int num2 = 10;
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
								return num3;
							case 1:
								goto IL_0113;
							case 2:
							{
								float num4;
								if (num4 > 0f)
								{
									num2 = 6;
									continue;
								}
								num3 = 0;
								num2 = 5;
								continue;
							}
							case 3:
							{
								if (sprἂ2 == null)
								{
									num2 = 1;
									continue;
								}
								float num4 = sprἂ.ᜂ().Y - sprἂ2.ᜂ().Y;
								num2 = 4;
								continue;
							}
							case 4:
							{
								float num4;
								if (num4 < 0f)
								{
									num2 = 8;
									continue;
								}
								num2 = 2;
								continue;
							}
							case 5:
								goto IL_00F6;
							case 6:
								goto IL_00BF;
							case 7:
								goto IL_00CF;
							case 8:
								num3 = -1;
								num2 = 7;
								continue;
							case 9:
								num2 = 3;
								continue;
							case 10:
								if (sprἂ != null)
								{
									if (true)
									{
									}
									num2 = 9;
									continue;
								}
								goto IL_00D4;
							}
							goto IL_0068;
						}
						IL_00BF:
						num3 = 1;
						num2 = 0;
					}
				}
				IL_00CF:
				return num3;
				IL_00D4:
				throw new ArgumentException(PdfNamedAction.b("ꁿ잁\uf683\uf485\ue787\uf889겋\ue78dﺏ늑\ue793秊\uea97\uee99\uf59b\uf09d잟芡쮣삥袧\udaa9춫즭햯銱삳펵삷캹銻", num));
				IL_00F6:
				return num3;
				IL_0113:
				goto IL_00D4;
			}
			}
		}
	}

	// Token: 0x02000940 RID: 2368
	private class ᜀ : IComparer
	{
		// Token: 0x0600489A RID: 18586 RVA: 0x003A4828 File Offset: 0x003A3828
		public int ᜀ(object A_0, object A_1)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num4;
				for (;;)
				{
					sprἂ sprἂ = A_0 as sprἂ;
					sprἂ sprἂ2 = A_1 as sprἂ;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00D7;
						case 1:
							goto IL_00B0;
						case 2:
							if (sprἂ2 == null)
							{
								num2 = 6;
								continue;
							}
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
								float num3 = sprἂ.ᜂ().X - sprἂ2.ᜂ().X;
								num2 = 5;
								continue;
							}
							}
							break;
						case 3:
							if (sprἂ != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_00B5;
						case 4:
							num4 = 1;
							num2 = 8;
							continue;
						case 5:
						{
							float num3;
							if (num3 < 0f)
							{
								num2 = 10;
								continue;
							}
							num2 = 7;
							continue;
						}
						case 6:
							goto IL_00F7;
						case 7:
						{
							if (true)
							{
							}
							float num3;
							if (num3 > 0f)
							{
								num2 = 4;
								continue;
							}
							num4 = 0;
							num2 = 0;
							continue;
						}
						case 8:
							return num4;
						case 9:
							num2 = 2;
							continue;
						case 10:
							num4 = -1;
							num2 = 1;
							continue;
						}
						break;
					}
				}
				IL_00B0:
				return num4;
				IL_00B5:
				throw new ArgumentException(PdfNamedAction.b("겋쮍\ue28f\ue091ﮓ\ue495뢗\uf399\uf29b뺝펟춡횣튥솧쒩쮫躭\udfaf풱钳욵\ud9b7\uddb9\ud9bb麽뒿ꟁ볃닅\ue6c7", num));
				IL_00D7:
				return num4;
				IL_00F7:
				goto IL_00B5;
			}
			}
		}
	}
}
