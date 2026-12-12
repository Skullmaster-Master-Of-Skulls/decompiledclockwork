using System;
using System.Collections;
using System.IO;
using System.Threading;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x020001C4 RID: 452
internal class spr\u2193
{
	// Token: 0x06001327 RID: 4903 RVA: 0x0013A0B8 File Offset: 0x001390B8
	internal static spr\u213A ᜀ(PageBorderArt A_0)
	{
		int num = 7;
		if (!spr\u2193.ᜀ().Contains((int)A_0))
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
				throw new InvalidOperationException(ClipboardData.b("㡬Ů\u1a70ᵲ\u1a74v\u1778孺ὼၾ\uf380\ue782\ue084\uf586ꦈ\uea8aﾌﮎ뾐", num));
			}
		}
		if (true)
		{
		}
		return (spr\u213A)spr\u2193.ᜀ()[(int)A_0];
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x0013A13C File Offset: 0x0013913C
	private static Hashtable ᜁ()
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			Hashtable hashtable = new Hashtable();
			Stream stream = spr\u1DA1.ᜂ(ClipboardData.b("㑦ᥨɪὬ੮彰㝲\u1a74ᑶ坸⥺\u187c౾\uee80\uf682\uf784\ue486\uec88\uf88aꎌ\udf8e\uf090\uf492\uf094햖\uf698\ue99a列爵펠\ue2a2\ud7a4펦螨\uefaa좬즮\ud8b0\uddb2\udcb4쎶킸풺펼첾\uefc0믂\ua8c4ꯆ", num));
			try
			{
				for (;;)
				{
					spr\u20C4 spr_u20C = new spr\u20C4(stream);
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_02AE;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02AE;
							default:
							{
								if (false)
								{
								}
								if (!spr_u20C.ᜃ(ClipboardData.b("╦٨ᥪ६੮Ͱ㉲ݴͶ㵸Ṻ᭼ᙾ\uef80\uea82\uf184\uee86\ue688\ue58aﺌ", num)))
								{
									num2 = 0;
									continue;
								}
								spr\u213A spr_u213A = new spr\u213A(Convert.ToInt32(spr_u20C.ᜀ(ClipboardData.b("\u0e66൨", num), ClipboardData.b("䩦塨", num))), Convert.ToInt32(spr_u20C.ᜀ(ClipboardData.b("Ѧ٨ժᥬᵮၰ\u1072ŴṶᙸᕺ", num), ClipboardData.b("坦", num))), Convert.ToInt32(spr_u20C.ᜀ(ClipboardData.b("ས౨፪ᵬ\u0e6eὰrᱴᡶ\u1778", num), ClipboardData.b("坦", num))), Convert.ToInt32(spr_u20C.ᜀ(ClipboardData.b("ᅦ౨፪ᵬ\u0e6eὰrᱴᡶ\u1778", num), ClipboardData.b("坦", num))));
								spr_u213A.ᜀ(BorderType.Top, PageBorderArtElementPosition.First, spr\u2193.ᜀ(spr_u20C.ᜀ(ClipboardData.b("፦ը", num), "")));
								spr_u213A.ᜀ(BorderType.Top, PageBorderArtElementPosition.Middle, spr\u2193.ᜀ(spr_u20C.ᜀ(ClipboardData.b("፦", num), "")));
								spr_u213A.ᜀ(BorderType.Top, PageBorderArtElementPosition.Last, spr\u2193.ᜀ(spr_u20C.ᜀ(ClipboardData.b("፦᭨", num), "")));
								spr_u213A.ᜀ(BorderType.Left, PageBorderArtElementPosition.Middle, spr\u2193.ᜀ(spr_u20C.ᜀ(ClipboardData.b("୦", num), "")));
								spr_u213A.ᜀ(BorderType.Right, PageBorderArtElementPosition.Middle, spr\u2193.ᜀ(spr_u20C.ᜀ(ClipboardData.b("ᕦ", num), "")));
								spr_u213A.ᜀ(BorderType.Bottom, PageBorderArtElementPosition.First, spr\u2193.ᜀ(spr_u20C.ᜀ(ClipboardData.b("զը", num), "")));
								spr_u213A.ᜀ(BorderType.Bottom, PageBorderArtElementPosition.Middle, spr\u2193.ᜀ(spr_u20C.ᜀ(ClipboardData.b("զ", num), "")));
								spr_u213A.ᜀ(BorderType.Bottom, PageBorderArtElementPosition.Last, spr\u2193.ᜀ(spr_u20C.ᜀ(ClipboardData.b("զ᭨", num), "")));
								hashtable.Add(spr_u213A.ᜁ(), spr_u213A);
								num2 = 2;
								continue;
							}
							}
							break;
						case 2:
							goto IL_025F;
						case 3:
							goto IL_02BA;
						case 4:
							goto IL_025F;
						}
						break;
						IL_025F:
						num2 = 1;
						continue;
						IL_02AE:
						num2 = 3;
					}
				}
				IL_02BA:;
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_02F7;
					case 1:
						((IDisposable)stream).Dispose();
						num2 = 0;
						continue;
					}
					if (stream == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_02F7:;
			}
			return hashtable;
		}
		}
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x0013A46C File Offset: 0x0013946C
	private static Hashtable ᜀ()
	{
		int num = 1;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				try
				{
					num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_007B;
						case 1:
							spr\u2193.ᜁ = spr\u2193.ᜁ();
							num = 0;
							continue;
						case 2:
							goto IL_0083;
						}
						if (spr\u2193.ᜁ == null)
						{
							num = 1;
							continue;
						}
						IL_007B:
						num = 2;
					}
					IL_0083:
					goto IL_00D6;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_008C;
			case 2:
				goto IL_008C;
			}
			if (spr\u2193.ᜁ == null)
			{
				num = 2;
				continue;
			}
			break;
			IL_008C:
			Monitor.Enter(obj = spr\u2193.ᜀ);
			num = 0;
		}
		IL_00D6:
		return spr\u2193.ᜁ;
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x0013A568 File Offset: 0x00139568
	internal static byte[] ᜀ(string A_0)
	{
		int num = 3;
		byte[] array;
		try
		{
			Stream stream = spr\u1DA1.ᜂ(string.Format(ClipboardData.b("㩨᭪Ѭᵮᑰ嵲ㅴᡶ\u1a78啺⽼\u1a7e\uf280\uec82\uf084\uf586\uea88\uee8aﺌꆎ손\uf292\uf294\uf296\udb98\uf49a\uef9cﮞ쒠톢\ue4a4햦\udda8薪횬龮첰", num), A_0));
			try
			{
				spr\u2481 spr_u = spr\u2481.ᜀ(1, 1, 96.0, 96.0);
				array = spr\u2075.ᜀ(spr\u1CC6.ᜀ(stream), spr_u);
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
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_009B;
						}
						break;
					}
					if (stream == null)
					{
						goto IL_00A3;
					}
					num2 = 0;
				}
				IL_009B:
				if (false)
				{
				}
				IL_00A3:;
			}
		}
		catch
		{
			array = new byte[0];
		}
		if (true)
		{
		}
		return array;
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x0013A668 File Offset: 0x00139668
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2193()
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
		spr\u2193.ᜀ = new object();
	}

	// Token: 0x040018B2 RID: 6322
	private static readonly object ᜀ;

	// Token: 0x040018B3 RID: 6323
	private static volatile Hashtable ᜁ;
}
