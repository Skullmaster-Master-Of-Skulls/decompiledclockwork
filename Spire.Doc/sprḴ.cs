using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Spire.CompoundFile.Doc;
using Spire.CompoundFile.Doc.Native;
using Spire.Doc.Documents;
using Spire.Doc.Fields;

// Token: 0x02000231 RID: 561
internal class sprḴ
{
	// Token: 0x06001ACB RID: 6859 RVA: 0x001BFC20 File Offset: 0x001BEC20
	internal byte[] ᜃ()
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
		return this.\u1715;
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x001BFC64 File Offset: 0x001BEC64
	internal OleObjectType ᜂ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0089;
				}
				break;
			case 2:
				goto IL_0049;
			case 3:
				this.\u1719 = spr\u20F5.ᜀ(this.\u1718.ᜂ());
				num = 1;
				continue;
			}
			IL_0020:
			if (this.\u1718 != null)
			{
				if (true)
				{
				}
				num = 3;
				continue;
			}
			this.\u1719 = OleObjectType.Undefined;
			num = 2;
			continue;
			goto IL_0020;
		}
		IL_0049:
		goto IL_0091;
		IL_0089:
		if (false)
		{
		}
		IL_0091:
		return this.\u1719;
	}

	// Token: 0x06001ACD RID: 6861 RVA: 0x001BFD08 File Offset: 0x001BED08
	internal string ᜀ()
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
		return this.\u171A;
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x001BFD4C File Offset: 0x001BED4C
	internal string ᜁ()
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
		return this.\u171B;
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x001BFD90 File Offset: 0x001BED90
	internal sprḴ(byte[] A_0, string A_1)
	{
		int num = 3;
		this.\u171A = string.Empty;
		this.\u171B = string.Empty;
		base..ctor();
		if (A_0 != null)
		{
			if (A_0.Length != 0)
			{
				MemoryStream memoryStream = new MemoryStream(A_0);
				spr\u20BF spr_u20BF = new spr\u20BF(memoryStream);
				spr\u2547 spr_u = spr_u20BF.ᜇ().ᜅ(ClipboardData.b("♨४ݬ੮ተݲ╴ᡶᙸ\u177a", num));
				spr_u = spr_u.ᜅ(A_1);
				this.ᜂ(spr_u);
				return;
			}
		}
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x001BFE08 File Offset: 0x001BEE08
	internal sprḴ()
	{
		this.\u171A = string.Empty;
		this.\u171B = string.Empty;
		base..ctor();
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x001BFE34 File Offset: 0x001BEE34
	internal void ᜂ(spr\u2547 A_0)
	{
		int num = 14;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_008D;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 5;
				break;
			}
			break;
		}
		spr\u2578 spr_u5;
		for (;;)
		{
			IL_003E:
			switch (num2)
			{
			case 0:
			{
				byte[] array;
				this.\u1715 = this.ᜀ(array);
				num2 = 16;
				continue;
			}
			case 1:
			{
				if (this.ᜂ() == OleObjectType.Package)
				{
					num2 = 0;
					continue;
				}
				int num3 = 0;
				byte[] array;
				int num4 = spr\u2562.ᜃ(array, ref num3);
				this.\u1715 = spr\u2562.ᜀ(array, num4, ref num3);
				num2 = 7;
				continue;
			}
			case 2:
			{
				spr\u2578 spr_u = A_0.ᜁ(ClipboardData.b("睳㥵\u1a77ၹ㕻ၽ\ue67f\ued81", num));
				this.\u1716 = new spr\u257F(spr_u);
				spr_u.Flush();
				spr_u.Close();
				num2 = 17;
				continue;
			}
			case 3:
			{
				spr\u2578 spr_u2 = A_0.ᜁ(ClipboardData.b("畳㥵ᑷό", num));
				this.\u1714 = new sprᣕ(spr_u2);
				spr_u2.Flush();
				spr_u2.Close();
				num2 = 10;
				continue;
			}
			case 4:
				if (A_0.ᜃ(ClipboardData.b("畳㥵ᑷό䵻乽칿\ue381\uf083\uef85ﺇ\uef89", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_0349;
			case 6:
			{
				spr\u2578 spr_u3 = A_0.ᜁ(ClipboardData.b("畳㕵\u1777\u1779౻ㅽ\ue27f\ue881", num));
				this.\u1718 = new sprᬟ(spr_u3);
				spr_u3.Flush();
				spr_u3.Close();
				num2 = 12;
				continue;
			}
			case 7:
				goto IL_01C3;
			case 8:
				if (A_0.ᜃ(ClipboardData.b("睳㩵ᅷᑹ\u177b㝽\uee7f\ue481\ueb83", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_01FB;
			case 9:
				if (A_0.ᜃ(ClipboardData.b("睳㥵\u1a77ၹ㕻ၽ\ue67f\ued81", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0316;
			case 10:
				goto IL_02BC;
			case 11:
				goto IL_01FB;
			case 12:
				if (true)
				{
				}
				goto IL_02E0;
			case 13:
			{
				spr\u2578 spr_u4 = A_0.ᜁ(ClipboardData.b("睳㩵ᅷᑹ\u177b㝽\uee7f\ue481\ueb83", num));
				this.\u1717 = new spr\u17FD(spr_u4);
				spr_u4.Flush();
				spr_u4.Close();
				num2 = 11;
				continue;
			}
			case 14:
				if (A_0.ᜃ(ClipboardData.b("畳㕵\u1777\u1779౻ㅽ\ue27f\ue881", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_02E0;
			case 15:
			{
				spr_u5 = A_0.ᜁ(ClipboardData.b("畳㥵ᑷό䵻乽칿\ue381\uf083\uef85ﺇ\uef89", num));
				byte[] array = new byte[spr_u5.Length];
				spr_u5.Read(array, 0, array.Length);
				num2 = 1;
				continue;
			}
			case 16:
				goto IL_02DB;
			case 17:
				goto IL_0316;
			}
			goto IL_008D;
			IL_01FB:
			num2 = 4;
			continue;
			IL_02E0:
			num2 = 8;
			continue;
			IL_0316:
			num2 = 14;
		}
		IL_01C3:
		IL_0231:
		spr_u5.Flush();
		spr_u5.Close();
		return;
		IL_02BC:
		goto IL_01C5;
		IL_02DB:
		goto IL_0231;
		IL_0349:
		this.\u1715 = this.ᜁ(A_0);
		return;
		IL_008D:
		if (A_0.ᜃ(ClipboardData.b("畳㥵ᑷό", num)))
		{
			num2 = 3;
			goto IL_003E;
		}
		IL_01C5:
		num2 = 9;
		goto IL_003E;
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x001C0198 File Offset: 0x001BF198
	private byte[] ᜁ(spr\u2547 A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			sprᤘ sprᤘ;
			spr\u2578 spr_u;
			for (;;)
			{
				memoryStream = new MemoryStream();
				sprᤘ = sprᤘ.ᜆ();
				int num2 = this.ᜀ(A_0);
				int num3 = 0;
				int num4 = A_0.ᜁ().Length;
				int num5 = 9;
				for (;;)
				{
					switch (num5)
					{
					case 0:
					{
						string text;
						spr_u = A_0.ᜁ(text);
						num5 = 14;
						continue;
					}
					case 1:
						num5 = 3;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0136;
						default:
							if (false)
							{
							}
							num5 = 4;
							continue;
						}
						break;
					case 3:
					{
						string text;
						if (text != ClipboardData.b("獱㭳\u1a75ᵷ䭹䱻ぽ\ue17f\uf681\ued83\uf085\ued87", num))
						{
							num5 = 11;
							continue;
						}
						goto IL_0288;
					}
					case 4:
					{
						string text;
						if (text != ClipboardData.b("灱㭳\u1a75ᵷ⩹\u0e7b᭽\uf37f늁뒃뚅", num))
						{
							num5 = 0;
							continue;
						}
						goto IL_0288;
					}
					case 5:
						num5 = 20;
						continue;
					case 6:
						goto IL_037B;
					case 7:
						goto IL_01DC;
					case 8:
					{
						string text;
						if (text != ClipboardData.b("煱ㅳ♵⩷㍹㉻⩽", num))
						{
							num5 = 2;
							continue;
						}
						goto IL_0288;
					}
					case 9:
						goto IL_01DC;
					case 10:
						goto IL_0288;
					case 11:
						num5 = 8;
						continue;
					case 12:
					{
						string text;
						if (text != ClipboardData.b("煱㡳ήᙷᅹ㕻ၽ\ue67f\ued81", num))
						{
							num5 = 1;
							continue;
						}
						goto IL_0288;
					}
					case 13:
					{
						if (num3 >= num4)
						{
							num5 = 19;
							continue;
						}
						string text = A_0.ᜁ().GetValue(num3).ToString();
						num5 = 16;
						continue;
					}
					case 14:
					{
						if (num2 == 1)
						{
							num5 = 6;
							continue;
						}
						sprᤘ.ᜁ(spr_u.ᜋ());
						byte[] array = new byte[spr_u.Length];
						spr_u.Read(array, 0, array.Length);
						sprᤘ.Write(array, 0, array.Length);
						num5 = 18;
						continue;
					}
					case 15:
						num5 = 12;
						continue;
					case 16:
					{
						string text;
						if (text != ClipboardData.b("獱㭳\u1a75ᵷ", num))
						{
							num5 = 5;
							continue;
						}
						goto IL_0288;
					}
					case 17:
						if (true)
						{
						}
						num5 = 21;
						continue;
					case 18:
						try
						{
							sprᤘ.Flush();
							goto IL_0136;
						}
						catch
						{
							goto IL_0136;
						}
						goto IL_00BE;
					case 19:
						goto IL_01FC;
					case 20:
					{
						string text;
						if (text != ClipboardData.b("煱㭳ᑵቷ㍹ቻ\u187d\uef7f", num))
						{
							num5 = 17;
							continue;
						}
						goto IL_0288;
					}
					case 21:
					{
						string text;
						if (text != ClipboardData.b("獱㝳\u1975ᕷ\u0a79㍻ᱽ\uea7f", num))
						{
							num5 = 15;
							continue;
						}
						goto IL_0288;
					}
					}
					break;
					IL_0136:
					sprᤘ.Close();
					spr_u.Close();
					num5 = 10;
					continue;
					IL_01DC:
					num5 = 13;
					continue;
					IL_0288:
					num3++;
					num5 = 7;
				}
			}
			IL_00BE:
			byte[] array2 = new byte[spr_u.Length];
			spr_u.Read(array2, 0, array2.Length);
			spr_u.Flush();
			spr_u.Close();
			A_0.Dispose();
			sprᤘ.Close();
			sprᤘ.Dispose();
			return array2;
			IL_01FC:
			sprᤘ.Flush();
			long length = sprᤘ.Length;
			sprᤘ.ᜀ(memoryStream);
			sprᤘ.Close();
			sprᤘ.Dispose();
			return memoryStream.GetBuffer();
			IL_037B:
			goto IL_00BE;
		}
		}
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x001C055C File Offset: 0x001BF55C
	private int ᜀ(spr\u2547 A_0)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num3;
			for (;;)
			{
				int num2;
				int num4;
				int num5;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0215:
					num2 = 4;
					break;
				default:
					if (false)
					{
					}
					num3 = 0;
					num4 = 0;
					num5 = A_0.ᜁ().Length;
					num2 = 14;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 11;
						continue;
					case 1:
						num2 = 17;
						continue;
					case 2:
					{
						string text;
						if (text != ClipboardData.b("楩⍫౭\u1a6f㭱\u1a73ၵ\u1777", num))
						{
							num2 = 0;
							continue;
						}
						goto IL_0126;
					}
					case 3:
					{
						if (true)
						{
						}
						string text;
						if (text != ClipboardData.b("楩⥫㹭≯㭱㩳≵", num))
						{
							num2 = 1;
							continue;
						}
						goto IL_0126;
					}
					case 4:
					{
						string text;
						if (text != ClipboardData.b("歩⍫ɭᕯ䍱䑳㡵\u1977\u0e79ᕻࡽ\ue57f", num))
						{
							num2 = 13;
							continue;
						}
						goto IL_0126;
					}
					case 5:
						goto IL_0215;
					case 6:
						num3++;
						num2 = 15;
						continue;
					case 7:
					{
						string text;
						if (text != ClipboardData.b("楩\u206bݭṯᥱ㵳ᡵṷᕹ", num))
						{
							num2 = 5;
							continue;
						}
						goto IL_0126;
					}
					case 8:
						num2 = 7;
						continue;
					case 9:
						num2 = 2;
						continue;
					case 10:
						goto IL_01C0;
					case 11:
					{
						string text;
						if (text != ClipboardData.b("歩⽫ŭᵯɱ㭳ᑵቷ", num))
						{
							num2 = 8;
							continue;
						}
						goto IL_0126;
					}
					case 12:
					{
						if (num4 >= num5)
						{
							num2 = 16;
							continue;
						}
						string text = A_0.ᜁ().GetValue(num4).ToString();
						num2 = 18;
						continue;
					}
					case 13:
						num2 = 3;
						continue;
					case 14:
						goto IL_01C0;
					case 15:
						goto IL_0126;
					case 16:
						return num3;
					case 17:
					{
						string text;
						if (text != ClipboardData.b("桩⍫ɭᕯ≱ٳ፵୷䩹䱻乽", num))
						{
							num2 = 6;
							continue;
						}
						goto IL_0126;
					}
					case 18:
					{
						string text;
						if (text != ClipboardData.b("歩⍫ɭᕯ", num))
						{
							num2 = 9;
							continue;
						}
						goto IL_0126;
					}
					}
					break;
					IL_0126:
					num4++;
					num2 = 10;
					continue;
					IL_01C0:
					num2 = 12;
				}
			}
			return num3;
		}
		}
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x001C07EC File Offset: 0x001BF7EC
	private byte[] ᜀ(byte[] A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				string @string = asciiencoding.GetString(A_0);
				int num2 = 0;
				int num3 = 0;
				int num4 = 4;
				int num5 = 12;
				int num6 = 16;
				for (;;)
				{
					switch (num6)
					{
					case 0:
						if (this.\u171B.Length == 0)
						{
							num6 = 26;
							continue;
						}
						goto IL_03E0;
					case 1:
					{
						int num7 = A_0.Length;
						num6 = 9;
						continue;
					}
					case 2:
						if (A_0[num4] == 0)
						{
							if (true)
							{
							}
							num6 = 31;
							continue;
						}
						goto IL_0178;
					case 3:
					{
						int num7;
						num7 -= 2;
						num6 = 12;
						continue;
					}
					case 4:
						if (num2 == 1)
						{
							num6 = 28;
							continue;
						}
						goto IL_0207;
					case 5:
						if (A_0[num4] != 0)
						{
							num6 = 6;
							continue;
						}
						num4++;
						num6 = 10;
						continue;
					case 6:
					{
						int num7;
						array = new byte[num7 - num4];
						int num8 = 0;
						int num9 = array.Length;
						num6 = 18;
						continue;
					}
					case 7:
						goto IL_03E0;
					case 8:
						goto IL_03E0;
					case 9:
						if (@string.Substring(@string.Length - 2) == ClipboardData.b("牱瑳", num))
						{
							num6 = 3;
							continue;
						}
						goto IL_0152;
					case 10:
						goto IL_0152;
					case 11:
						num3 = num4 + 1;
						num6 = 13;
						continue;
					case 12:
						goto IL_0152;
					case 13:
						goto IL_03E0;
					case 14:
						return array;
					case 15:
						num5 = 11;
						num6 = 7;
						continue;
					case 16:
						goto IL_0369;
					case 17:
						if (num3 == 0)
						{
							num6 = 11;
							continue;
						}
						goto IL_0207;
					case 18:
						goto IL_024E;
					case 19:
						goto IL_024E;
					case 20:
						this.\u171A = @string.Substring(num3, num4 - num3);
						num3 = num4 + 1;
						num6 = 27;
						continue;
					case 21:
						goto IL_0369;
					case 22:
						if (num2 == 3)
						{
							num6 = 23;
							continue;
						}
						goto IL_03E0;
					case 23:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0226;
						default:
							if (false)
							{
							}
							num6 = 0;
							continue;
						}
						break;
					case 24:
						if (this.\u171A.Length == 0)
						{
							num6 = 20;
							continue;
						}
						goto IL_038E;
					case 25:
					{
						int num8;
						int num9;
						if (num8 >= num9)
						{
							num6 = 14;
							continue;
						}
						array[num8] = A_0[num4];
						num4++;
						num8++;
						num6 = 19;
						continue;
					}
					case 26:
						this.\u171B = @string.Substring(num3, num4 - num3);
						num6 = 8;
						continue;
					case 27:
						if (this.\u171A.EndsWith(ClipboardData.b("山ͳ᭵\u0e77", num)))
						{
							num6 = 15;
							continue;
						}
						goto IL_03E0;
					case 28:
						num6 = 17;
						continue;
					case 29:
						goto IL_0226;
					case 30:
						goto IL_0178;
					case 31:
						num2++;
						num6 = 30;
						continue;
					case 32:
						if (num2 >= num5)
						{
							num6 = 1;
							continue;
						}
						num6 = 2;
						continue;
					case 33:
						if (num2 == 2)
						{
							num6 = 29;
							continue;
						}
						goto IL_038E;
					}
					break;
					IL_0152:
					num6 = 5;
					continue;
					IL_0178:
					num6 = 4;
					continue;
					IL_0207:
					num6 = 33;
					continue;
					IL_0226:
					num6 = 24;
					continue;
					IL_024E:
					num6 = 25;
					continue;
					IL_0369:
					num6 = 32;
					continue;
					IL_038E:
					num6 = 22;
					continue;
					IL_03E0:
					num4++;
					num6 = 21;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x001C0BF4 File Offset: 0x001BFBF4
	internal byte[] ᜀ(byte[] A_0, string A_1, string A_2, OleLinkType A_3, OleObjectType A_4)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			sprᤘ sprᤘ;
			sprᤘ sprᤘ2;
			for (;;)
			{
				MemoryStream memoryStream = new MemoryStream(A_0);
				sprᤘ = new sprᤘ(memoryStream, STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE);
				sprᤘ2 = sprᤘ.ᜀ(ClipboardData.b("⑪ཬծᑰ\u1072Ŵ❶ᙸᑺᅼ", num), STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE);
				sprᤘ sprᤘ3 = sprᤘ2.ᜀ(A_2, STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE);
				this.ᜀ(sprᤘ3, A_3, A_4, A_1);
				this.ᜀ(sprᤘ3, A_3, A_4);
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00BD;
					case 1:
						goto IL_0106;
					case 2:
						if (A_3 == OleLinkType.Embed)
						{
							num2 = 3;
							continue;
						}
						this.ᜀ(sprᤘ3, A_4, A_1);
						num2 = 0;
						continue;
					case 3:
						this.\u1715 = File.ReadAllBytes(A_1);
						this.ᜀ(sprᤘ3, A_4);
						this.ᜀ(sprᤘ3, A_1, A_4);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_00BD:
			IL_0106:
			sprᤘ2.Flush();
			sprᤘ.Flush();
			MemoryStream memoryStream2 = new MemoryStream();
			sprᤘ.ᜀ(memoryStream2);
			memoryStream2.Flush();
			byte[] array = memoryStream2.ToArray();
			memoryStream2.Close();
			sprᤘ.Close();
			sprᤘ.Dispose();
			sprᤘ2.Close();
			sprᤘ2.Dispose();
			return array;
		}
		}
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x001C0D58 File Offset: 0x001BFD58
	internal byte[] ᜀ(byte[] A_0, byte[] A_1, string A_2, DocOleObject A_3)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				MemoryStream memoryStream = new MemoryStream(A_0);
				string text = ClipboardData.b("Ⱳ", num) + A_3.OleStorageName;
				int num2 = 1;
				for (;;)
				{
					sprᤘ sprᤘ;
					switch (num2)
					{
					case 0:
						goto IL_0176;
					case 1:
						if (A_3.ᜑ == null)
						{
							goto IL_00CA;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_014B;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 2:
						if (true)
						{
						}
						array = this.ᜀ(memoryStream, A_3, text);
						num2 = 7;
						continue;
					case 3:
						num2 = 9;
						continue;
					case 4:
						if (A_3.LinkType == OleLinkType.Embed)
						{
							num2 = 5;
							continue;
						}
						this.ᜀ(sprᤘ, A_3.OleObjectType, A_2);
						num2 = 0;
						continue;
					case 5:
						goto IL_014B;
					case 6:
						return array;
					case 7:
						return array;
					case 8:
						goto IL_0176;
					case 9:
						if (A_3.OleObjectType == OleObjectType.Undefined)
						{
							num2 = 2;
							continue;
						}
						goto IL_00CA;
					}
					break;
					IL_00CA:
					sprᤘ sprᤘ2 = new sprᤘ(memoryStream, STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE);
					sprᤘ sprᤘ3 = null;
					sprᤘ3 = sprᤘ2.ᜀ(ClipboardData.b("㱲\u1774ᵶᱸ\u187aॼ⽾\uee80\uec82\ue984", num), STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE);
					sprᤘ = sprᤘ3.ᜀ(text, STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE);
					this.ᜀ(sprᤘ, A_3.LinkType, A_3.OleObjectType, A_2);
					this.ᜀ(sprᤘ, A_3.LinkType, A_3.OleObjectType);
					num2 = 4;
					continue;
					IL_014B:
					this.\u1715 = A_1;
					this.ᜀ(sprᤘ, A_3.OleObjectType);
					this.ᜀ(sprᤘ, A_2, A_3.OleObjectType);
					num2 = 8;
					continue;
					IL_0176:
					sprᤘ3.Flush();
					sprᤘ2.Flush();
					MemoryStream memoryStream2 = new MemoryStream();
					sprᤘ2.ᜀ(memoryStream2);
					memoryStream2.Flush();
					array = memoryStream2.ToArray();
					memoryStream2.Close();
					sprᤘ2.Close();
					sprᤘ2.Dispose();
					sprᤘ3.Close();
					sprᤘ3.Dispose();
					num2 = 6;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06001AD7 RID: 6871 RVA: 0x001C0F9C File Offset: 0x001BFF9C
	private byte[] ᜀ(MemoryStream A_0, DocOleObject A_1, string A_2)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			spr\u20BF spr_u20BF2;
			spr\u20BF spr_u20BF3;
			for (;;)
			{
				spr\u20BF spr_u20BF = new spr\u20BF(A_0);
				spr\u2547 spr_u = spr_u20BF.ᜇ().ᜅ(ClipboardData.b("♨४ݬ੮ተݲ╴ᡶᙸ\u177a", num));
				spr_u20BF2 = new spr\u20BF();
				spr_u20BF2.ᜇ().ᜀ(spr_u);
				spr\u2547 spr_u2 = spr_u20BF2.ᜇ().ᜅ(ClipboardData.b("♨४ݬ੮ተݲ╴ᡶᙸ\u177a", num));
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					List<spr\u2486>.Enumerator enumerator;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0131;
						default:
							if (false)
							{
							}
							if (spr_u.ᜇ(A_2))
							{
								num2 = 7;
								continue;
							}
							spr_u2 = spr_u2.ᜄ(A_2);
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0136;
					case 2:
						goto IL_0131;
					case 3:
						goto IL_015F;
					case 4:
					{
						int num3;
						if (num3 >= spr_u20BF3.ᜇ().ᜁ().Length)
						{
							num2 = 3;
							continue;
						}
						spr\u2578 spr_u3 = spr_u20BF3.ᜇ().ᜁ(spr_u20BF3.ᜇ().ᜁ()[num3]);
						spr\u2578 spr_u4 = spr_u2.ᜀ(spr_u20BF3.ᜇ().ᜁ()[num3]);
						spr_u3.ᜀ(spr_u4);
						spr_u4.Flush();
						spr_u4.Close();
						spr_u3.Close();
						num3++;
						num2 = 1;
						continue;
					}
					case 5:
						goto IL_0136;
					case 6:
					{
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 1;
									continue;
								case 1:
									goto IL_0297;
								case 3:
								{
									spr\u2486 spr_u5;
									if (A_1.\u1712.ContainsKey(spr_u5.ᜀ()))
									{
										num2 = 5;
										continue;
									}
									break;
								}
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 0;
										continue;
									}
									spr\u2486 spr_u5 = enumerator.Current;
									num2 = 3;
									continue;
								}
								case 5:
								{
									spr\u2486 spr_u5;
									spr_u5.ᜀ(A_1.\u1712[spr_u5.ᜀ()]);
									num2 = 6;
									continue;
								}
								}
								IL_0247:
								num2 = 4;
								continue;
								goto IL_0247;
							}
							IL_0297:
							goto IL_00E6;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_02AA;
						IL_00E6:
						A_1.\u1712.Clear();
						spr_u20BF3 = new spr\u20BF(A_1.ᜑ);
						A_1.ᜑ.Position = 0L;
						int num3 = 0;
						num2 = 5;
						continue;
					}
					case 7:
						spr_u2 = spr_u2.ᜅ(A_2);
						num2 = 8;
						continue;
					case 8:
						goto IL_02AA;
					}
					break;
					IL_0136:
					num2 = 4;
					continue;
					IL_02AA:
					spr_u20BF.ᜊ();
					enumerator = spr_u20BF2.ᜍ().ᜁ().GetEnumerator();
					num2 = 6;
					continue;
					IL_0131:
					goto IL_02AA;
				}
			}
			IL_015F:
			spr_u20BF3.ᜊ();
			spr_u20BF2.ᜆ();
			byte[] array = (spr_u20BF2.ᜉ() as MemoryStream).ToArray();
			spr_u20BF2.ᜊ();
			return array;
		}
		}
	}

	// Token: 0x06001AD8 RID: 6872 RVA: 0x001C12B4 File Offset: 0x001C02B4
	private void ᜀ(sprᤘ A_0, string A_1, OleObjectType A_2)
	{
		int num = 12;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_015E;
				case 1:
					switch (A_2)
					{
					case OleObjectType.AdobeAcrobatDocument:
						goto IL_0160;
					case OleObjectType.BitmapImage:
						goto IL_012C;
					case OleObjectType.MediaClip:
					case OleObjectType.MIDISequence:
					case OleObjectType.OpenDocumentText:
					case OleObjectType.VideoClip:
					case OleObjectType.WaveSound:
						return;
					case OleObjectType.Equation:
						goto IL_00F6;
					case OleObjectType.GraphChart:
						goto IL_0135;
					case OleObjectType.Excel_97_2003_Worksheet:
					case OleObjectType.ExcelChart:
					case OleObjectType.PowerPoint_97_2003_Presentation:
					case OleObjectType.PowerPoint_97_2003_Slide:
					case OleObjectType.Word_97_2003_Document:
					case OleObjectType.VisioDrawing:
					case OleObjectType.OpenOfficeSpreadsheet1_1:
					case OleObjectType.OpenOfficeText_1_1:
					case OleObjectType.OpenOfficeSpreadsheet:
					case OleObjectType.OpenOfficeText:
						goto IL_018C;
					case OleObjectType.ExcelBinaryWorksheet:
					case OleObjectType.ExcelMacroWorksheet:
					case OleObjectType.ExcelWorksheet:
					case OleObjectType.PowerPointMacroPresentation:
					case OleObjectType.PowerPointMacroSlide:
					case OleObjectType.PowerPointPresentation:
					case OleObjectType.PowerPointSlide:
					case OleObjectType.WordDocument:
					case OleObjectType.WordMacroDocument:
						goto IL_0116;
					case OleObjectType.OpenDocumentPresentation:
					case OleObjectType.OpenDocumentSpreadsheet:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_00DA;
						}
						break;
					case OleObjectType.Package:
						this.ᜀ(A_0, A_1);
						num2 = 0;
						continue;
					case OleObjectType.WordPadDocument:
						goto IL_0176;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 2:
					return;
				}
				break;
			}
		}
		return;
		IL_00DA:
		if (false)
		{
		}
		this.ᜁ(A_0, ClipboardData.b("㝱ᥳᑵᵷṹ\u187b᭽\ue47f춁\ue083\ue085", num));
		return;
		IL_00F6:
		this.ᜁ(A_0, ClipboardData.b("㝱ճ\u0375\u1977\u0e79ᕻᅽ\uee7fꊁ쪃\ue785ﲇ\ue389懲\ueb8d", num));
		return;
		IL_0116:
		this.ᜁ(A_0, ClipboardData.b("≱ᕳᕵ፷᭹᭻᭽", num));
		return;
		IL_012C:
		this.ᜀ(A_0);
		return;
		IL_0135:
		this.ᜁ(A_0, ClipboardData.b("╱\u1b73ѵ፷\u1879፻ᅽ\ueb7f", num));
		return;
		IL_015E:
		return;
		IL_0160:
		this.ᜁ(A_0, ClipboardData.b("ㅱ㭳㡵ⱷ㽹㉻⩽퍿", num));
		return;
		IL_0176:
		this.ᜁ(A_0, ClipboardData.b("ㅱ\u1b73ᡵ౷όቻ\u0a7d\uf37f", num));
		return;
		IL_018C:
		MemoryStream memoryStream = new MemoryStream(this.\u1715);
		this.ᜀ(A_0, memoryStream);
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x001C1464 File Offset: 0x001C0464
	private void ᜁ(sprᤘ A_0, string A_1)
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
		A_0.ᜁ(A_1);
		A_0.Write(this.\u1715, 0, this.\u1715.Length);
		A_0.Close();
	}

	// Token: 0x06001ADA RID: 6874 RVA: 0x001C14C4 File Offset: 0x001C04C4
	private void ᜀ(sprᤘ A_0)
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int num2 = 0;
		byte[] array = new byte[this.\u1715.Length + 4];
		spr\u2562.ᜀ(array, ref num2, this.\u1715.Length);
		spr\u2562.ᜀ(array, ref num2, this.\u1715);
		A_0.ᜁ(ClipboardData.b("獱㭳\u1a75ᵷ䭹䱻ぽ\ue17f\uf681\ued83\uf085\ued87", num));
		A_0.Write(array, 0, array.Length);
		A_0.Close();
	}

	// Token: 0x06001ADB RID: 6875 RVA: 0x001C1560 File Offset: 0x001C0560
	private void ᜀ(sprᤘ A_0, Stream A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u20BF spr_u20BF;
			for (;;)
			{
				IL_002B:
				spr_u20BF = new spr\u20BF(A_1);
				string[] array = spr_u20BF.ᜇ().ᜁ();
				int num = 0;
				int num2 = array.Length;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0084:
					num3 = 3;
					break;
				default:
					if (false)
					{
					}
					num3 = 2;
					break;
				}
				spr\u2578 spr_u;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00DF;
					case 1:
					{
						if (num >= num2)
						{
							num3 = 4;
							continue;
						}
						spr_u = spr_u20BF.ᜇ().ᜁ(array[num]);
						A_0.ᜁ(array[num]);
						byte[] array2 = new byte[spr_u.Length];
						spr_u.Read(array2, 0, array2.Length);
						A_0.Write(array2, 0, array2.Length);
						num3 = 0;
						continue;
					}
					case 2:
						goto IL_00E1;
					case 3:
						goto IL_00E1;
					case 4:
						goto IL_0107;
					}
					goto IL_002B;
					IL_00E1:
					num3 = 1;
				}
				IL_00DF:
				try
				{
					A_0.Flush();
					goto IL_006B;
				}
				catch
				{
					goto IL_006B;
				}
				break;
				IL_006B:
				if (true)
				{
				}
				A_0.Close();
				spr_u.Close();
				num++;
				goto IL_0084;
			}
			IL_0107:
			spr_u20BF.ᜊ();
			return;
		}
		}
	}

	// Token: 0x06001ADC RID: 6876 RVA: 0x001C16A0 File Offset: 0x001C06A0
	private void ᜀ(sprᤘ A_0, OleObjectType A_1)
	{
		int num = 10;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (false)
				{
				}
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						return;
					case 1:
						switch (A_1)
						{
						case OleObjectType.AdobeAcrobatDocument:
						case OleObjectType.BitmapImage:
						case OleObjectType.Equation:
						case OleObjectType.GraphChart:
						case OleObjectType.Excel_97_2003_Worksheet:
						case OleObjectType.ExcelBinaryWorksheet:
						case OleObjectType.ExcelChart:
						case OleObjectType.ExcelMacroWorksheet:
						case OleObjectType.ExcelWorksheet:
						case OleObjectType.PowerPoint_97_2003_Presentation:
						case OleObjectType.PowerPoint_97_2003_Slide:
						case OleObjectType.PowerPointMacroPresentation:
						case OleObjectType.PowerPointMacroSlide:
						case OleObjectType.PowerPointPresentation:
						case OleObjectType.PowerPointSlide:
						case OleObjectType.Word_97_2003_Document:
						case OleObjectType.WordDocument:
						case OleObjectType.WordMacroDocument:
						case OleObjectType.VisioDrawing:
						case OleObjectType.OpenDocumentPresentation:
						case OleObjectType.OpenDocumentSpreadsheet:
						case OleObjectType.OpenOfficeSpreadsheet1_1:
						case OleObjectType.OpenOfficeText_1_1:
						case OleObjectType.Package:
						case OleObjectType.OpenOfficeSpreadsheet:
						case OleObjectType.OpenOfficeText:
							num2 = 3;
							continue;
						case OleObjectType.MediaClip:
						case OleObjectType.MIDISequence:
						case OleObjectType.OpenDocumentText:
						case OleObjectType.VideoClip:
						case OleObjectType.WaveSound:
						case OleObjectType.WordPadDocument:
							return;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 2:
						return;
					case 3:
						if (!this.ᜀ(A_0.ᜎ(), ClipboardData.b("煯ㅱ\u1b73᭵ࡷ㕹ṻᑽ", num)))
						{
							num2 = 4;
							continue;
						}
						return;
					case 4:
						A_0.ᜁ(ClipboardData.b("煯ㅱ\u1b73᭵ࡷ㕹ṻᑽ", num));
						this.\u1718 = new sprᬟ(A_1);
						this.\u1718.ᜀ(A_0);
						A_0.Close();
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06001ADD RID: 6877 RVA: 0x001C1814 File Offset: 0x001C0814
	private bool ᜀ(string[] A_0, string A_1)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 0;
			int num2 = A_0.Length;
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return flag;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_0096;
					}
					break;
				case 2:
					if (A_0[num] == A_1)
					{
						num3 = 5;
						continue;
					}
					num++;
					num3 = 1;
					continue;
				case 3:
					return flag;
				case 4:
					if (num >= num2)
					{
						num3 = 3;
						continue;
					}
					num3 = 2;
					continue;
				case 5:
					flag = true;
					num3 = 0;
					continue;
				case 6:
					goto IL_0096;
				}
				break;
				IL_0096:
				if (true)
				{
				}
				num3 = 4;
			}
		}
		return flag;
	}

	// Token: 0x06001ADE RID: 6878 RVA: 0x001C18DC File Offset: 0x001C08DC
	private void ᜀ(sprᤘ A_0, OleObjectType A_1, string A_2)
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.ᜁ(ClipboardData.b("畵㑷፹ቻᕽ쥿\uec81\ue283\ue985", num));
		this.\u1717 = new spr\u17FD(A_2);
		this.\u1717.ᜀ(A_0);
		A_0.Close();
	}

	// Token: 0x06001ADF RID: 6879 RVA: 0x001C1954 File Offset: 0x001C0954
	private void ᜀ(sprᤘ A_0, OleLinkType A_1, OleObjectType A_2, string A_3)
	{
		int num = 5;
		for (;;)
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_0121;
				case 2:
					for (;;)
					{
						switch (A_2)
						{
						case OleObjectType.AdobeAcrobatDocument:
						case OleObjectType.BitmapImage:
						case OleObjectType.Equation:
						case OleObjectType.GraphChart:
						case OleObjectType.Excel_97_2003_Worksheet:
						case OleObjectType.ExcelBinaryWorksheet:
						case OleObjectType.ExcelChart:
						case OleObjectType.ExcelMacroWorksheet:
						case OleObjectType.ExcelWorksheet:
						case OleObjectType.PowerPoint_97_2003_Presentation:
						case OleObjectType.PowerPoint_97_2003_Slide:
						case OleObjectType.PowerPointMacroPresentation:
						case OleObjectType.PowerPointMacroSlide:
						case OleObjectType.PowerPointSlide:
						case OleObjectType.VisioDrawing:
						case OleObjectType.OpenDocumentPresentation:
						case OleObjectType.OpenDocumentSpreadsheet:
						case OleObjectType.OpenOfficeSpreadsheet1_1:
						case OleObjectType.OpenOfficeText_1_1:
						case OleObjectType.Package:
						case OleObjectType.WordPadDocument:
						case OleObjectType.OpenOfficeText:
							goto IL_00E2;
						case OleObjectType.MediaClip:
						case OleObjectType.PowerPointPresentation:
						case OleObjectType.Word_97_2003_Document:
						case OleObjectType.WordDocument:
						case OleObjectType.WordMacroDocument:
						case OleObjectType.MIDISequence:
						case OleObjectType.OpenDocumentText:
						case OleObjectType.VideoClip:
						case OleObjectType.WaveSound:
						case OleObjectType.OpenOfficeSpreadsheet:
							goto IL_0124;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_00CF;
							}
							break;
						}
					}
					IL_00CF:
					if (false)
					{
					}
					num2 = 0;
					continue;
					IL_00E2:
					A_0.ᜁ(ClipboardData.b("橪≬\u036eᑰ", num));
					this.\u1714 = new sprᣕ(A_1, A_3);
					this.\u1714.ᜀ(A_0);
					A_0.Close();
					num2 = 1;
					continue;
				}
				break;
			}
		}
		return;
		IL_0121:
		IL_0124:
		if (true)
		{
		}
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x001C1A90 File Offset: 0x001C0A90
	private void ᜀ(sprᤘ A_0, OleLinkType A_1, OleObjectType A_2)
	{
		int num = 4;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.ᜁ(ClipboardData.b("楩⍫౭\u1a6f㭱\u1a73ၵ\u1777", num));
		this.\u1716 = new spr\u257F();
		this.\u1716.ᜀ(A_0, A_1, A_2);
		A_0.Close();
	}

	// Token: 0x06001AE1 RID: 6881 RVA: 0x001C1B08 File Offset: 0x001C0B08
	private void ᜀ(sprᤘ A_0, string A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_007D;
				case 2:
					A_1 = this.\u171B;
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003D;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				goto IL_0035;
				IL_003D:
				num2 = 2;
				continue;
				IL_0035:
				if (string.IsNullOrEmpty(A_1))
				{
					goto IL_003D;
				}
				break;
			}
			IL_007D:
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			string fileName = Path.GetFileName(A_1);
			byte[] bytes = asciiencoding.GetBytes(fileName);
			byte[] bytes2 = asciiencoding.GetBytes(A_1);
			byte[] array = new byte[2];
			array[0] = 2;
			byte[] array2 = array;
			byte[] array3 = new byte[4];
			array3[2] = 3;
			byte[] array4 = array3;
			int num3 = 4;
			num3 += array2.Length;
			num3 += bytes.Length + 1;
			num3 += bytes2.Length + 1;
			num3 += array4.Length;
			num3 += 4;
			num3 += bytes2.Length + 1;
			num3 += 4;
			num3 += this.\u1715.Length;
			num3 += 2;
			int num4 = 0;
			byte[] array5 = new byte[num3];
			spr\u2562.ᜀ(array5, ref num4, num3 - 4);
			spr\u2562.ᜀ(array5, ref num4, array2);
			spr\u2562.ᜀ(array5, ref num4, bytes);
			num4++;
			spr\u2562.ᜀ(array5, ref num4, bytes2);
			num4++;
			spr\u2562.ᜀ(array5, ref num4, array4);
			spr\u2562.ᜀ(array5, ref num4, bytes2.Length + 1);
			spr\u2562.ᜀ(array5, ref num4, bytes2);
			num4++;
			spr\u2562.ᜀ(array5, ref num4, this.\u1715.Length);
			spr\u2562.ᜀ(array5, ref num4, this.\u1715);
			A_0.ᜁ(ClipboardData.b("畳㥵ᑷό䵻乽칿\ue381\uf083\uef85ﺇ\uef89", num));
			A_0.Write(array5, 0, array5.Length);
			A_0.Close();
			return;
		}
		}
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x001C1CE4 File Offset: 0x001C0CE4
	internal void ᜀ(string A_0, string A_1)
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
		this.\u171A = A_0;
		this.\u171B = A_1;
	}

	// Token: 0x04001E6B RID: 7787
	private const string ᜀ = "\u0001Ole";

	// Token: 0x04001E6C RID: 7788
	private const string ᜁ = "CONTENTS";

	// Token: 0x04001E6D RID: 7789
	private const string ᜂ = "Contents";

	// Token: 0x04001E6E RID: 7790
	private const string ᜃ = "\u0003ObjInfo";

	// Token: 0x04001E6F RID: 7791
	private const string ᜄ = "\u0001CompObj";

	// Token: 0x04001E70 RID: 7792
	private const string ᜅ = "\u0003LinkInfo";

	// Token: 0x04001E71 RID: 7793
	private const string ᜆ = "\u0001Ole10Native";

	// Token: 0x04001E72 RID: 7794
	private const string ᜇ = "\u0003EPRINT";

	// Token: 0x04001E73 RID: 7795
	private const string ᜈ = "\u0002OlePres000";

	// Token: 0x04001E74 RID: 7796
	private const string ᜉ = "???";

	// Token: 0x04001E75 RID: 7797
	private const string ᜊ = "Equation Native";

	// Token: 0x04001E76 RID: 7798
	private const string ᜋ = "Workbook";

	// Token: 0x04001E77 RID: 7799
	private const string ᜌ = "Package";

	// Token: 0x04001E78 RID: 7800
	private const string ᜍ = "PowerPoint Document";

	// Token: 0x04001E79 RID: 7801
	private const string ᜎ = "WordDocument";

	// Token: 0x04001E7A RID: 7802
	private const string ᜏ = "VisioDocument";

	// Token: 0x04001E7B RID: 7803
	private const string ᜐ = "EmbeddedOdf";

	// Token: 0x04001E7C RID: 7804
	private const string ᜑ = "package_stream";

	// Token: 0x04001E7D RID: 7805
	private const string \u1712 = "\u0005SummaryInformation";

	// Token: 0x04001E7E RID: 7806
	private const string \u1713 = "\u0005DocumentSummaryInformation";

	// Token: 0x04001E7F RID: 7807
	private sprᣕ \u1714;

	// Token: 0x04001E80 RID: 7808
	private byte[] \u1715;

	// Token: 0x04001E81 RID: 7809
	private spr\u257F \u1716;

	// Token: 0x04001E82 RID: 7810
	private spr\u17FD \u1717;

	// Token: 0x04001E83 RID: 7811
	private sprᬟ \u1718;

	// Token: 0x04001E84 RID: 7812
	private OleObjectType \u1719;

	// Token: 0x04001E85 RID: 7813
	private string \u171A;

	// Token: 0x04001E86 RID: 7814
	private string \u171B;
}
