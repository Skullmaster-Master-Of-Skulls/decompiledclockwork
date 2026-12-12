using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Spire.CompoundFile.Doc;

// Token: 0x02000139 RID: 313
[CLSCompliant(false)]
[StructLayout(LayoutKind.Sequential)]
internal abstract class spr\u23F8
{
	// Token: 0x060007C2 RID: 1986 RVA: 0x00058D68 File Offset: 0x00057D68
	internal spr\u23F8()
	{
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x00058D7C File Offset: 0x00057D7C
	internal spr\u23F8(byte[] A_0)
	{
		this.ᜂ(A_0);
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x00058D98 File Offset: 0x00057D98
	internal spr\u23F8(byte[] A_0, int A_1)
	{
		this.ᜁ(A_0, A_1);
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00058DB4 File Offset: 0x00057DB4
	internal spr\u23F8(byte[] A_0, int A_1, int A_2)
	{
		this.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x00058DD0 File Offset: 0x00057DD0
	internal spr\u23F8(Stream A_0, int A_1)
	{
		this.ᜀ(A_0, A_1);
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00058DEC File Offset: 0x00057DEC
	internal virtual int ᜇ()
	{
		spr\u2562 spr_u;
		for (;;)
		{
			spr_u = this.ᜑ();
			if (spr_u == null)
			{
				return 0;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0020;
			}
		}
		IL_0020:
		if (true)
		{
		}
		if (false)
		{
		}
		return spr_u.ᜀ();
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00058E3C File Offset: 0x00057E3C
	protected virtual spr\u2562 ᜑ()
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new Exception(ClipboardData.b("㭭ṯᙱᅳѵᑷ\u0379ᕻၽ\ue77f톁\uf083\uf485ﶇ\ue989\uf88bﮍ\ue28f\uf791뒓秊ﺗ몙\ude9b\uf79d욟쒡\uf6a3쎥쮧얩\udeab쪭", num));
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00058E94 File Offset: 0x00057E94
	internal static int ᜀ(Color A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 0;
			int num3 = spr\u23F8.ᜃ.Length;
			int num4 = 6;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					if (Color.FromArgb(spr\u23F8.ᜃ[num2]) == A_0)
					{
						num4 = 3;
						continue;
					}
					num2++;
					num4 = 1;
					continue;
				case 1:
					goto IL_00A3;
				case 2:
					if (num2 >= num3)
					{
						num4 = 5;
						continue;
					}
					num4 = 0;
					continue;
				case 3:
					num = num2;
					num4 = 4;
					continue;
				case 4:
					return num;
				case 5:
					return num;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						goto IL_00A3;
					}
					break;
				}
				break;
				IL_00A3:
				if (true)
				{
				}
				num4 = 2;
			}
		}
		return num;
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x00058F6C File Offset: 0x00057F6C
	internal static bool ᜀ(byte A_0, int A_1)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A4;
			case 2:
				num2 = 3;
				continue;
			case 3:
				goto IL_008D;
			}
			if (A_1 < 0)
			{
				break;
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
				num2 = 2;
				continue;
			}
			IL_008D:
			if (A_1 < 8)
			{
				goto IL_00A6;
			}
			if (true)
			{
			}
			num2 = 0;
		}
		IL_005D:
		throw new ArgumentOutOfRangeException(ClipboardData.b("୨ɪᥬ㽮Ṱr", num), A_1, ClipboardData.b("⭨ɪᥬ佮ⅰᱲٴṶ൸ቺቼᅾꆀ\ue082\ue484\ue986\ue788\ue48a歷꾎\uf390\uf692떔ﮖﲘ\ue89a\uee9c뾞햠쮢쒤즦覨鮪趬삮쎰鎲튴얶\udcb8\udaba즼\udabe돀\ue3c2뇄꿆\ua8c8ꗊ\uedcc\uf8ce\uffd0", num));
		IL_00A4:
		goto IL_005D;
		IL_00A6:
		return spr\u23F8.ᜀ((int)A_0, A_1);
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x00059028 File Offset: 0x00058028
	internal static bool ᜀ(short A_0, int A_1)
	{
		int num = 15;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_007A;
			case 2:
				if (A_1 != 15)
				{
					goto IL_00CE;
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
					num2 = 0;
					continue;
				}
				break;
			case 3:
				if (A_1 >= 16)
				{
					num2 = 5;
					continue;
				}
				num2 = 2;
				continue;
			case 4:
				num2 = 3;
				continue;
			case 5:
				goto IL_00C7;
			}
			if (A_1 < 0)
			{
				goto IL_007C;
			}
			num2 = 4;
		}
		IL_007A:
		return A_0 < 0;
		IL_007C:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u1774Ṷ൸⭺ቼ౾", num), A_1, ClipboardData.b("㝴Ṷ൸孺\u2d7cၾ\uf280\uea82\uf184\uee86\ue688\ue58a권\uec8e\uf090ﶒﮔ\uf896\ued98뮚ﾜ爵膠쾢삤풦\udaa8讪\ud9ac잮킰\uddb2閴螶馸풺쾼龾ꛀ뇂ꃄꛆ뷈껊뿌\uefce\ue0d0\ue6d2ﯔ", num));
		IL_00C7:
		goto IL_007C;
		IL_00CE:
		return spr\u23F8.ᜀ((int)A_0, A_1);
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x0005910C File Offset: 0x0005810C
	internal static bool ᜀ(int A_0, int A_1)
	{
		int num = 9;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 != 31)
				{
					goto IL_00CE;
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
					num2 = 1;
					continue;
				}
				break;
			case 1:
				goto IL_0082;
			case 2:
				if (true)
				{
				}
				num2 = 5;
				continue;
			case 4:
				goto IL_00C7;
			case 5:
				if (A_1 >= 32)
				{
					num2 = 4;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (A_1 < 0)
			{
				goto IL_0084;
			}
			num2 = 2;
		}
		IL_0082:
		return A_0 < 0;
		IL_0084:
		throw new ArgumentOutOfRangeException(ClipboardData.b("൮ᡰݲ╴ᡶ\u0a78", num), A_1, ClipboardData.b("\u2d6eᡰݲ啴❶ᙸࡺᑼ\u0b7e\ue880\uec82\ueb84Ꞇ\uea88\uea8a\ue38c\ue18eﺐ\ue792떔\uf596ﲘ뮚\uf19c爵튠킢薤펦솨쪪쎬辮膰鎲\udab4얶馸\udcba쾼\udabeꃀ럂ꃄ뗆\ue9c8\uf8caﳌ\ue1ce", num));
		IL_00C7:
		goto IL_0084;
		IL_00CE:
		return (A_0 & (1 << A_1)) != 0;
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x000591F8 File Offset: 0x000581F8
	internal static int ᜁ(int A_0, int A_1, int A_2)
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
		return (A_0 & A_1) >> A_2;
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x0005923C File Offset: 0x0005823C
	internal static uint ᜁ(uint A_0, int A_1, int A_2)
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
		return (uint)(((ulong)A_0 & (ulong)((long)A_1)) >> A_2);
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x00059284 File Offset: 0x00058284
	internal static int ᜀ(int A_0, int A_1, bool A_2)
	{
		int num = 7;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_1 < 32)
					{
						num2 = 2;
						continue;
					}
					break;
				}
				num2 = 3;
				continue;
			case 1:
				goto IL_0087;
			case 2:
				if (A_1 == 31)
				{
					num2 = 11;
					continue;
				}
				num2 = 8;
				continue;
			case 3:
				goto IL_0110;
			case 4:
				num2 = 0;
				continue;
			case 5:
				if (true)
				{
				}
				A_0 |= 1 << A_1;
				num2 = 6;
				continue;
			case 6:
				return A_0;
			case 7:
				A_0 = -A_0;
				num2 = 1;
				continue;
			case 8:
				if (A_2)
				{
					num2 = 5;
					continue;
				}
				A_0 &= ~(1 << A_1);
				num2 = 10;
				continue;
			case 9:
				if (!A_2)
				{
					num2 = 7;
					continue;
				}
				return A_0;
			case 10:
				goto IL_00CA;
			case 11:
				A_0 = Math.Abs(A_0);
				num2 = 9;
				continue;
			}
			if (A_1 < 0)
			{
				goto IL_008C;
			}
			num2 = 4;
		}
		IL_0087:
		return A_0;
		IL_008C:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ཬٮհ⍲\u1a74Ѷ", num), A_1, ClipboardData.b("⽬ٮհ卲╴ᡶ\u0a78ቺॼᙾ\uee80\ued82ꖄ\ue486\ue888\ue58a\ue38c\ue08e\ue590뎒\uf794\uf296릘\uf79a\uf89c\uec9e튠莢톤쾦좨얪趬龮醰\udcb2잴鞶\udeb8즺\ud8bc\udebe뗀ꛂ럄\ue7c6靖流\ue3cc", num));
		IL_00CA:
		return A_0;
		IL_0110:
		goto IL_008C;
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x00059404 File Offset: 0x00058404
	internal static int ᜀ(int A_0, int A_1, int A_2)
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
		A_0 &= ~A_1;
		A_0 += A_2 & A_1;
		return A_0;
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x00059450 File Offset: 0x00058450
	internal static int ᜀ(int A_0, int A_1, int A_2, int A_3)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0 &= ~A_1;
		A_0 += (A_3 << A_2) & A_1;
		return A_0;
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x000594A0 File Offset: 0x000584A0
	internal static uint ᜀ(uint A_0, int A_1, int A_2)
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
		A_0 &= (uint)(~(uint)A_1);
		A_0 += (uint)(A_2 & A_1);
		return A_0;
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x000594EC File Offset: 0x000584EC
	internal static bool ᜀ(uint A_0, int A_1)
	{
		int num = 14;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 2;
				continue;
			case 2:
				goto IL_008F;
			case 3:
				goto IL_009F;
			}
			if (true)
			{
			}
			if (A_1 < 0)
			{
				break;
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
				num2 = 1;
				continue;
			}
			IL_008F:
			if (A_1 <= 32)
			{
				goto IL_00A1;
			}
			num2 = 3;
		}
		IL_0065:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᙳή౷⩹፻ൽ", num), ClipboardData.b("㙳ή౷婹ⱻᅽ\uf37f\ueb81\uf083\uef85\ue787\ue489겋\ued8d\uf18fﲑ望秊\uec97몙ﺛﮝ肟캡솣향\udba7誩\ud8ab욭톯\udcb1钳蚵颷햹캻麽ꞿ냁ꇃꟅ볇꿉뻋\ueecd\ue3cf\ue3d1䀘", num));
		IL_009F:
		goto IL_0065;
		IL_00A1:
		return ((ulong)A_0 & (ulong)(1L << (A_1 & 31))) != 0UL;
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x000595AC File Offset: 0x000585AC
	internal static uint ᜀ(uint A_0, int A_1, bool A_2)
	{
		int num = 3;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_1 >= 32)
				{
					num2 = 5;
					continue;
				}
				num2 = 3;
				continue;
			case 2:
				goto IL_0073;
			case 3:
				if (A_2)
				{
					num2 = 4;
					continue;
				}
				A_0 &= ~(1U << A_1);
				num2 = 6;
				continue;
			case 4:
				A_0 |= 1U << A_1;
				num2 = 7;
				continue;
			case 5:
				goto IL_00BC;
			case 6:
				goto IL_00D4;
			case 7:
				goto IL_0087;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0073:
				num2 = 1;
				continue;
			}
			if (false)
			{
			}
			if (A_1 < 0)
			{
				goto IL_00D6;
			}
			if (true)
			{
			}
			num2 = 2;
		}
		IL_0087:
		return A_0;
		IL_00BC:
		goto IL_00D6;
		IL_00D4:
		return A_0;
		IL_00D6:
		throw new ArgumentOutOfRangeException(ClipboardData.b("୨ɪᥬ㽮Ṱr", num), ClipboardData.b("⭨ɪᥬ佮ⅰᱲٴṶ൸ቺቼᅾꆀ\ue082\ue484\ue986ꦈ\ue98a\ue88c꾎\ueb90\uf692\ue794\uf896\uf598ﺚ\uee9c\uec9e膠첢\ud7a4螦캨\ud9aa좬캮얰횲잴鞶誸覺鎼", num));
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x000596B4 File Offset: 0x000586B4
	internal static ushort ᜅ(Stream A_0)
	{
		byte[] array;
		for (;;)
		{
			array = new byte[2];
			int num = A_0.Read(array, 0, 2);
			if (num == 2)
			{
				goto IL_004B;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002B;
			}
		}
		IL_002B:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new spr\u246D();
		IL_004B:
		return BitConverter.ToUInt16(array, 0);
	}

	// Token: 0x060007D6 RID: 2006 RVA: 0x00059714 File Offset: 0x00058714
	internal static uint ᜃ(Stream A_0)
	{
		byte[] array;
		for (;;)
		{
			if (true)
			{
			}
			array = new byte[4];
			int num = A_0.Read(array, 0, 4);
			if (num == 4)
			{
				goto IL_004B;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0033;
			}
		}
		IL_0033:
		if (false)
		{
		}
		throw new spr\u246D();
		IL_004B:
		return BitConverter.ToUInt32(array, 0);
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x00059774 File Offset: 0x00058774
	internal static short ᜂ(Stream A_0)
	{
		byte[] array;
		for (;;)
		{
			array = new byte[2];
			int num = A_0.Read(array, 0, 2);
			if (num == 2)
			{
				goto IL_004B;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002B;
			}
		}
		IL_002B:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new spr\u246D();
		IL_004B:
		return BitConverter.ToInt16(array, 0);
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x000597D4 File Offset: 0x000587D4
	internal static int ᜁ(Stream A_0)
	{
		byte[] array = new byte[4];
		int num = A_0.Read(array, 0, 4);
		if (num != 4)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				break;
			}
			throw new spr\u246D();
		}
		return BitConverter.ToInt32(array, 0);
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x00059834 File Offset: 0x00058834
	internal static ushort ᜃ(byte[] A_0, int A_1)
	{
		int num = 16;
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
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 > A_0.Length - 2)
					{
						num2 = 5;
						continue;
					}
					goto IL_00CA;
				case 2:
					num2 = 0;
					continue;
				case 3:
					goto IL_0058;
				case 4:
					if (A_1 >= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A8;
				case 5:
					goto IL_0072;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 4;
				}
			}
			IL_0058:
			throw new ArgumentNullException(ClipboardData.b("\u1775\u0a77ࡹ㡻ώ\uf47f\ue381", num));
			IL_00CA:
			if (true)
			{
			}
			return BitConverter.ToUInt16(A_0, A_1);
		}
		}
		IL_0072:
		IL_00A8:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ή㝷ᱹ\u1a7bൽ\ue57f\uf681", num), ClipboardData.b("⁵\u1977ᙹॻ᭽ꁿ\ue181\ue583\ue885ꢇ\ue489\ue38b揄낏\uf091\uf193뚕\uf497ﾙ\uef9b\ued9d肟銡蒣장욧캩貫즭슯ힱ햳습\uddb7좹鲻\udfbd늿냁胃Ʂ볇ꯉ\ue2cb苍뗏병돓ꋕ냗龎\uf1dbﻝꏟ跡諣闥鳧诩苫髭華\udcf1뛳迵賷鿹迻럽滿唁欃琅氇", num));
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x0005991C File Offset: 0x0005891C
	internal static ushort ᜀ(byte[] A_0, ref int A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		ushort num = spr\u23F8.ᜃ(A_0, A_1);
		A_1 += 2;
		return num;
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x00059968 File Offset: 0x00058968
	internal static string ᜀ(Stream A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			byte[] array;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if ((long)num3 + A_0.Position > A_0.Length)
					{
						num2 = 1;
						continue;
					}
					array = new byte[num3];
					int num4 = A_0.Read(array, 0, num3);
					num2 = 4;
					continue;
				}
				case 1:
					goto IL_0111;
				case 2:
					goto IL_0086;
				case 3:
					goto IL_005A;
				case 4:
				{
					int num3;
					int num4;
					if (num4 != num3)
					{
						num2 = 2;
						continue;
					}
					goto IL_0116;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					ushort num5 = spr\u23F8.ᜅ(A_0);
					int num3 = (int)(num5 * 2);
					num2 = 0;
				}
			}
			IL_005A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0116:
				return Encoding.Unicode.GetString(array);
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentNullException(ClipboardData.b("\u1a68ὪὬ੮ၰṲ", num));
			}
			IL_0086:
			throw new Exception(ClipboardData.b("㱨ժ౬൮ᵰᙲ啴Ͷᙸ孺\u0f7c\u1a7e\ue080\ue782ꖄ\uf586\uec88慠\uf88c\ue68e\ue390\uf692\uf194랖ﶘ漢\ue99cﺞ膠얢\ud7a4좦쒨讪\ud9ac잮풰鎲운쎶쮸\udeba\udcbc튾", num));
			IL_0111:
			return string.Empty;
		}
		}
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x00059A98 File Offset: 0x00058A98
	internal static void ᜀ(Stream A_0, string A_1)
	{
		int num = 1;
		if (A_0 == null)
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
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("ᑦᵨᥪ\u086c\u0e6eᱰ", num));
		}
		spr\u23F8.ᜀ(A_0, (ushort)(Encoding.Unicode.GetByteCount(A_1) / 2));
		byte[] bytes = Encoding.Unicode.GetBytes(A_1);
		A_0.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00059B20 File Offset: 0x00058B20
	internal static string ᜂ(byte[] A_0, int A_1)
	{
		int num = 0;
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
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 > A_0.Length - 2)
					{
						num2 = 1;
						continue;
					}
					goto IL_00D2;
				case 1:
					goto IL_007A;
				case 2:
					goto IL_0060;
				case 4:
					if (A_1 >= 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_00B0;
				case 5:
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 4;
				}
			}
			IL_0060:
			throw new ArgumentNullException(ClipboardData.b("ݥ\u1a67ᡩ⡫\u0f6dѯ፱", num));
			IL_00D2:
			ushort num3 = spr\u23F8.ᜃ(A_0, A_1);
			A_1 += 2;
			return Encoding.Unicode.GetString(A_0, A_1, (int)num3);
		}
		}
		IL_007A:
		IL_00B0:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ཥ❧౩੫ᵭᕯٱ", num), ClipboardData.b("づ१٩ᥫ୭偯ᅱᕳᡵ塷ᑹ፻\u0a7dꁿ\ue081\ue183ꚅ\ue487\uef89ﾋﶍ낏ꊑ뒓\uf795\uf697ﺙ벛劣튟잡얣튥춧\ud8a9貫쾭슯삱\uf0b3ힵ첷\udbb9銻\uf2bdꖿ곁ꏃ닅ꃇ\ueac9\ue1cb\ueecd鏏뷑뫓ꗕ곗믙닛ꫝ鏟쳡ꛣ鿥鳧迩鿫\ua7ed黯ꗱ鯳蓵鳷", num));
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x00059C1C File Offset: 0x00058C1C
	internal static string ᜀ(byte[] A_0, int A_1, ushort A_2)
	{
		int num = 14;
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
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0072;
				case 2:
					goto IL_0058;
				case 3:
					if (A_1 >= 0)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					goto IL_00B0;
				case 4:
					num2 = 5;
					continue;
				case 5:
					if (A_1 > A_0.Length - 2)
					{
						num2 = 0;
						continue;
					}
					goto IL_00D2;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0058:
			throw new ArgumentNullException(ClipboardData.b("ᕳѵ\u0a77㹹ᵻ\u0a7d\ue17f", num));
			IL_00D2:
			return Encoding.Unicode.GetString(A_0, A_1, (int)A_2);
		}
		}
		IL_0072:
		IL_00B0:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᵳ㥵ṷᱹ\u0f7b᭽\uf47f", num), ClipboardData.b("≳\u1775ᑷ\u0f79\u197b幽\ue37f\ue381\uea83ꚅ\ue687\ue589\uf88b꺍\uf28f\uf791뒓歹ﶗ\ue999\uef9b뺝邟芡얣좥첧誩쮫\udcad햯펱삳펵쪷骹\uddbb첽늿蛁ꗃ닅꧇\ue4c9胋ꯍ뻏뗑ꃓ뻕\uf8d7\uf7d9ﳛ鷝迟賡韣鋥觧蓩飫鷭\udeef냱跳苵鷷觹뗻都埿洁瘃戅", num));
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00059D08 File Offset: 0x00058D08
	internal static string ᜀ(byte[] A_0, int A_1, out int A_2)
	{
		int num = 0;
		string text;
		for (;;)
		{
			byte b = A_0[A_1];
			A_1 += 2;
			text = string.Empty;
			A_2 = A_1 + (int)(b * 2);
			int num2 = 4;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (A_0[num3 + 1] == 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_00F8;
				case 1:
					goto IL_00BB;
				case 2:
					if (num3 >= A_0.Length - 1)
					{
						num2 = 10;
						continue;
					}
					num2 = 6;
					continue;
				case 3:
					goto IL_00A9;
				case 4:
					if (b != 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_00AB;
				case 5:
					text = Encoding.Unicode.GetString(A_0, A_1, (int)(b * 2));
					num2 = 8;
					continue;
				case 6:
					if (A_0[num3] == 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_00F8;
				case 7:
					goto IL_00BB;
				case 8:
					goto IL_00AB;
				case 9:
					if (true)
					{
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
						num2 = 0;
						continue;
					}
					break;
				case 10:
					goto IL_00D9;
				}
				break;
				IL_00AB:
				num3 = A_2;
				num2 = 7;
				continue;
				IL_00BB:
				num2 = 2;
				continue;
				IL_00F8:
				num3++;
				num2 = 1;
			}
		}
		IL_00A9:
		A_2 += 2;
		return text;
		IL_00D9:
		throw new Exception(ClipboardData.b("㕥ᱧթṫ୭ᑯ剱ݳɵ\u0a77፹ቻ\u197dꁿ\uf181\uec83\ue985ﶇ\ue689\ue88b꺍\uf28f\uf791뒓\uec95ﶗ\ue899\uf39b뎝얟첡삣쎥첧", num));
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x00059E64 File Offset: 0x00058E64
	internal static byte[] ᜀ(string A_0)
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
		byte[] array = new byte[A_0.Length * 2 + 4];
		array[0] = (byte)A_0.Length;
		Encoding.Unicode.GetBytes(A_0.ToCharArray(), 0, A_0.Length, array, 2);
		return array;
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00059ED4 File Offset: 0x00058ED4
	internal static void ᜀ(byte[] A_0, ushort A_1, ref int A_2)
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
		A_2 = spr\u23F8.ᜀ(A_0, BitConverter.GetBytes(A_1), A_2);
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x00059F20 File Offset: 0x00058F20
	internal static void ᜀ(byte[] A_0, uint A_1, ref int A_2)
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
		A_2 = spr\u23F8.ᜀ(A_0, BitConverter.GetBytes(A_1), A_2);
	}

	// Token: 0x060007E3 RID: 2019 RVA: 0x00059F6C File Offset: 0x00058F6C
	internal static void ᜀ(Stream A_0, uint A_1)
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
		byte[] bytes = BitConverter.GetBytes(A_1);
		A_0.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x00059FBC File Offset: 0x00058FBC
	internal static void ᜁ(Stream A_0, int A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		byte[] bytes = BitConverter.GetBytes(A_1);
		A_0.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x0005A00C File Offset: 0x0005900C
	internal static void ᜀ(Stream A_0, short A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		byte[] bytes = BitConverter.GetBytes(A_1);
		A_0.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x0005A05C File Offset: 0x0005905C
	internal static void ᜀ(Stream A_0, ushort A_1)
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
		byte[] bytes = BitConverter.GetBytes(A_1);
		A_0.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x0005A0AC File Offset: 0x000590AC
	internal static void ᜀ(byte[] A_0, string A_1, ref int A_2)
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
		Encoding unicode = Encoding.Unicode;
		A_2 = spr\u23F8.ᜀ(A_0, unicode.GetBytes(A_1), A_2);
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x0005A100 File Offset: 0x00059100
	internal static int ᜀ(byte[] A_0, byte[] A_1, int A_2)
	{
		int num = 19;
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
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_2 > A_0.Length - 2)
					{
						num2 = 3;
						continue;
					}
					goto IL_00D2;
				case 1:
					if (A_2 >= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00B0;
				case 2:
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 3:
					goto IL_007A;
				case 5:
					goto IL_0058;
				}
				if (A_0 == null)
				{
					num2 = 5;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_0058:
			throw new ArgumentNullException(ClipboardData.b("ᡸॺ\u0f7c㭾\ue080\uf782\ue484", num));
			IL_00D2:
			A_1.CopyTo(A_0, A_2);
			return A_2 + A_1.Length;
		}
		}
		IL_007A:
		IL_00B0:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ၸ㑺᭼\u197e\uf280\ue682\uf184", num), ClipboardData.b("⽸\u1a7aᅼ\u0a7e\ue480ꎂ\ue684\ue686\ue788ꮊ\ue38c\ue08e\ue590뎒\uf794\uf296릘\uf79a\uf89c\uec9e튠莢閤螦좨얪즬辮횰솲킴횶춸\udeba쾼龾ꃀ뇂럄菆\ua8c8뿊곌\ue1ce鷐뛒믔냖귘돚\ufddc\uf2de쇠ꃢ諤触髨鿪賬臮藰胲\udbf4뗶胸迺飼賾䠀洂刄栆笈漊", num));
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x0005A1EC File Offset: 0x000591EC
	internal byte[] ᜂ(Stream A_0, int A_1)
	{
		byte[] array = new byte[A_1];
		int num = A_0.Read(array, 0, A_1);
		if (num != A_1)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				break;
			}
			throw new spr\u246D();
		}
		return array;
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x0005A248 File Offset: 0x00059248
	internal virtual void ᜂ(byte[] A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜁ(A_0, 0);
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x0005A28C File Offset: 0x0005928C
	internal virtual void ᜁ(byte[] A_0, int A_1)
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
		this.ᜀ(A_0, A_1, A_0.Length - A_1);
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x0005A2D4 File Offset: 0x000592D4
	internal virtual void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 16;
		if (true)
		{
		}
		spr\u2562 spr_u;
		for (;;)
		{
			spr_u = this.ᜑ();
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009B;
				case 1:
					if (A_1 < 0)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				case 2:
					goto IL_00C1;
				case 3:
					goto IL_0124;
				case 4:
					if (A_0 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				case 5:
					goto IL_005B;
				case 6:
					if (A_2 < 0)
					{
						num2 = 9;
						continue;
					}
					num2 = 8;
					continue;
				case 7:
					if (spr_u == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 4;
					continue;
				case 8:
					if (A_1 + A_2 > A_0.Length)
					{
						num2 = 2;
						continue;
					}
					goto IL_0163;
				case 9:
					goto IL_00F1;
				}
				break;
			}
		}
		IL_005B:
		throw new ArgumentNullException(ClipboardData.b("⍵ᙷṹ\u197b౽\uec7fﮁ\ued83\ue885\uef87\ud989\uf88bﲍ\ue58f\uf191\ue093\ue395\uea97ﾙ", num));
		IL_005D:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ή㭷ᕹॻၽ\uf47f", num));
		IL_009B:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_005D;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("\u1775\u0a77ࡹ㡻ώ\uf47f\ue381", num));
		}
		IL_00C1:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ή㝷ᱹ\u1a7bൽ\ue57f\uf681ꒃ궅ꢇ\ue389쾋\ue18d\ue58fﲑ\ue093", num));
		IL_00F1:
		goto IL_005D;
		IL_0124:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ή㝷ᱹ\u1a7bൽ\ue57f\uf681", num));
		IL_0163:
		sprṵ.ᜀ().ᜀ(A_0, A_1, A_2, spr_u);
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x0005A454 File Offset: 0x00059454
	internal virtual void ᜀ(Stream A_0, int A_1)
	{
		int num = 1;
		byte[] array;
		for (;;)
		{
			IL_0009:
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0078;
				case 1:
					goto IL_0046;
				case 3:
				{
					int num3;
					if (num3 != A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_00EE;
				}
				case 4:
					goto IL_00EC;
				case 5:
					if (A_1 >= 0)
					{
						array = new byte[A_1];
						int num3 = A_0.Read(array, 0, A_1);
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 5;
				}
			}
		}
		IL_0046:
		throw new ArgumentNullException(ClipboardData.b("ᑦᵨᥪ\u086c\u0e6eᱰ", num));
		IL_0078:
		throw new Exception(ClipboardData.b("⑦٨ṪŬ୮ὰ呲Ŵ坶\u0b78Ṻᱼ᭾ꆀ\uf182\ue084\uf686ﲈ\ue28aﾌ\uea8e\uf590뎒\uf794\uee96\ued98ﺚ\uee9c뾞잠톢쪤쪦覨\udfaa얬쪮醰삲솴얶\udcb8\udaba킼", num));
		IL_00EC:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u0e66⩨ѪᡬŮհ卲ᙴᙶ\u1778ᕺቼ\u0b7eꆀ\ue182\ue084Ꞇ\ue588\uee8aﺌﲎ놐\ue792ﶔ\uf696\uf798뮚궜", num));
		IL_00EE:
		this.ᜀ(array, 0, A_1);
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x0005A558 File Offset: 0x00059558
	internal virtual int ᜀ(byte[] A_0, int A_1)
	{
		int num = 0;
		int num2 = 3;
		int num3;
		spr\u2562 spr_u;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 > A_0.Length)
				{
					num2 = 6;
					continue;
				}
				num3 = A_0.Length - A_1;
				spr_u = this.ᜑ();
				num2 = 4;
				continue;
			case 1:
				goto IL_006A;
			case 2:
				if (A_1 >= 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_00F5;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EB;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 4:
				if (spr_u == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_0109;
			case 5:
				goto IL_008F;
			case 6:
				goto IL_00A7;
			case 7:
				goto IL_00EB;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 2;
			continue;
			IL_00EB:
			if (true)
			{
			}
			num2 = 0;
		}
		IL_006A:
		throw new ArgumentNullException(ClipboardData.b("ݥ\u1a67ᡩ⡫\u0f6dѯ፱", num));
		IL_008F:
		throw new ArgumentNullException(ClipboardData.b("㍥٧\u0e69५ᱭᱯୱᵳᡵί⥹ࡻ౽\uf57f\ue181\uf083\uf385慎\uef89", num));
		IL_00A7:
		IL_00F5:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ཥ❧౩੫ᵭᕯٱ", num));
		IL_0109:
		sprṵ.ᜀ().ᜀ(spr_u, A_0, A_1, num3);
		return num3;
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x0005A680 File Offset: 0x00059680
	internal virtual int ᜄ(Stream A_0)
	{
		int num = 17;
		int num3;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_006D;
				case 1:
					goto IL_003C;
				case 2:
					if (num3 < 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0083;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num3 = this.ᜇ();
					num2 = 2;
				}
			}
			IL_0083:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0099;
			}
		}
		IL_003C:
		throw new ArgumentNullException(ClipboardData.b("Ѷ൸ॺ\u187cṾ\uec80", num));
		IL_006D:
		throw new ArgumentOutOfRangeException(ClipboardData.b("Ṷ㕸Ṻ፼\u187e\uf580\ueb82", num));
		IL_0099:
		if (false)
		{
		}
		byte[] array = new byte[num3];
		this.ᜀ(array, 0);
		A_0.Write(array, 0, num3);
		return num3;
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x0005A750 File Offset: 0x00059750
	internal virtual void ᜍ()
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
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x0005A78C File Offset: 0x0005978C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u23F8()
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
		spr\u23F8.ᜃ = new int[]
		{
			0, -16777216, -16776961, -16711681, -16744448, -65281, -65536, -256, -1, -16777077,
			-16741493, -16751616, -7667573, -7667712, -256, -5658199, -2894893
		};
	}

	// Token: 0x04001141 RID: 4417
	private const int ᜀ = 8;

	// Token: 0x04001142 RID: 4418
	private const int ᜁ = 16;

	// Token: 0x04001143 RID: 4419
	private const int ᜂ = 32;

	// Token: 0x04001144 RID: 4420
	internal static readonly int[] ᜃ;
}
