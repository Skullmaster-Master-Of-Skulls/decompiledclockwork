using System;
using System.Collections;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x02000A66 RID: 2662
internal class spr\u216F
{
	// Token: 0x06005300 RID: 21248 RVA: 0x00429FFC File Offset: 0x00428FFC
	private spr\u216F()
	{
	}

	// Token: 0x06005301 RID: 21249 RVA: 0x0042A010 File Offset: 0x00429010
	internal static byte[] ᜂ(spr᮷ A_0)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				IL_0043:
				if (true)
				{
				}
				string text = spr\u216F.ᜀ(A_0);
				object obj;
				Monitor.Enter(obj = spr\u216F.ᜃ);
				int num = 2;
				for (;;)
				{
					object obj2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							try
							{
								for (;;)
								{
									array = (byte[])spr\u216F.ᜂ[text];
									num = 3;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_00CB;
										case 1:
											array = spr\u216F.ᜁ(A_0);
											spr\u216F.ᜂ[text] = array;
											num = 0;
											continue;
										case 2:
											goto IL_00D4;
										case 3:
											if (array == null)
											{
												num = 1;
												continue;
											}
											goto IL_00CB;
										}
										break;
										IL_00CB:
										num = 2;
									}
								}
								IL_00D4:
								return array;
							}
							finally
							{
								Monitor.Exit(obj2);
							}
							goto IL_00DD;
						case 1:
							if (array == null)
							{
								num = 3;
								continue;
							}
							return array;
						case 2:
							try
							{
								array = (byte[])spr\u216F.ᜂ[text];
								goto IL_00DD;
							}
							finally
							{
								Monitor.Exit(obj);
							}
							goto IL_0114;
						case 3:
							goto IL_00F8;
						}
						goto IL_0043;
						IL_00DD:
						num = 1;
						continue;
					}
					IL_0114:
					Monitor.Enter(obj2 = spr\u216F.ᜃ);
					num = 0;
					continue;
					IL_00F8:
					goto IL_0114;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06005302 RID: 21250 RVA: 0x0042A178 File Offset: 0x00429178
	private static byte[] ᜁ(spr᮷ A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			byte[] array = new byte[8];
			Array.Copy(spr\u216F.ᜁ, (int)(A_0.ᜀ() * HatchStyle.Percent20), array, 0, 8);
			spr\u2091 spr_u = new spr\u2091(8, 8);
			byte[] array2;
			try
			{
				for (;;)
				{
					int num = 0;
					int num2 = 1;
					for (;;)
					{
						spr\u2262 spr_u2;
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_00D7;
						case 1:
							goto IL_0117;
						case 2:
							spr_u2 = A_0.ᜁ();
							goto IL_015D;
						case 3:
							goto IL_00F9;
						case 4:
							goto IL_00F9;
						case 5:
							spr_u2 = A_0.ᜂ();
							goto IL_015D;
						case 6:
							if (num3 >= 8)
							{
								num2 = 0;
								continue;
							}
							num2 = 9;
							continue;
						case 7:
							goto IL_01A5;
						case 8:
							if (num >= 8)
							{
								num2 = 12;
								continue;
							}
							num3 = 0;
							num2 = 3;
							continue;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D7;
							default:
								if (false)
								{
								}
								if (((int)array[num] & (128 >> num3)) <= 0)
								{
									num2 = 10;
									continue;
								}
								num2 = 5;
								continue;
							}
							break;
						case 10:
							num2 = 2;
							continue;
						case 11:
							goto IL_0117;
						case 12:
						{
							MemoryStream memoryStream = new MemoryStream();
							spr_u.ᜀ(memoryStream, FileFormat.Png);
							array2 = spr\u1CC6.ᜀ(memoryStream);
							num2 = 7;
							continue;
						}
						}
						break;
						IL_00D7:
						num++;
						num2 = 11;
						continue;
						IL_00F9:
						num2 = 6;
						continue;
						IL_0117:
						num2 = 8;
						continue;
						IL_015D:
						spr\u2262 spr_u3 = spr_u2;
						spr_u.ᜀ(num3, 7 - num, spr_u3);
						num3++;
						num2 = 4;
					}
				}
				IL_01A5:;
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_01E2;
					case 2:
						((IDisposable)spr_u).Dispose();
						num2 = 1;
						continue;
					}
					if (spr_u == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_01E2:;
			}
			return array2;
		}
		}
	}

	// Token: 0x06005303 RID: 21251 RVA: 0x0042A388 File Offset: 0x00429388
	private static string ᜀ(spr᮷ A_0)
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return string.Format(PdfNamedAction.b("\ueb8fꊑ\ue993\ued95ꦗꂙ쒛\ue39d\udb9f邡麣ﺥ햧", num), A_0.ᜀ(), A_0.ᜁ().ᜉ(), A_0.ᜂ().ᜉ());
	}

	// Token: 0x06005304 RID: 21252 RVA: 0x0042A40C File Offset: 0x0042940C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u216F()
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
		spr\u216F.ᜂ = new Hashtable();
		spr\u216F.ᜃ = new object();
	}

	// Token: 0x04003B42 RID: 15170
	internal const int ᜀ = 8;

	// Token: 0x04003B43 RID: 15171
	private static readonly byte[] ᜁ;

	// Token: 0x04003B44 RID: 15172
	private static readonly Hashtable ᜂ;

	// Token: 0x04003B45 RID: 15173
	private static readonly object ᜃ;
}
