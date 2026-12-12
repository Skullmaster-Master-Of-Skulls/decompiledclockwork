using System;
using System.Globalization;
using System.Reflection;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020003E5 RID: 997
internal abstract class spr\u1DA9
{
	// Token: 0x060018BC RID: 6332 RVA: 0x0013B774 File Offset: 0x0013A774
	public spr\u1DA9()
		: this(new spr\u20F6())
	{
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x0013B78C File Offset: 0x0013A78C
	public spr\u1DA9(spr\u20F6 A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x060018BE RID: 6334
	public abstract bool ᜂ();

	// Token: 0x060018BF RID: 6335 RVA: 0x0013B7A8 File Offset: 0x0013A7A8
	public sprᤀ \u173B()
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
		return this.ᜁ;
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x0013B7EC File Offset: 0x0013A7EC
	public void ᜀ(sprᤀ A_0)
	{
		int num = 3;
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
			if (A_0 != null)
			{
				this.ᜁ = A_0;
				return;
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf780\ue282\ue984\uf286\uec88", num));
	}

	// Token: 0x060018C1 RID: 6337 RVA: 0x0013B850 File Offset: 0x0013A850
	public spr\u20F6 \u173A()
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
		return this.ᜀ;
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x0013B894 File Offset: 0x0013A894
	public void ᜀ(spr\u20F6 A_0)
	{
		int num = 0;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 != null)
			{
				this.ᜀ = A_0;
				return;
			}
			break;
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("ࡽ\ue17f\uee81\uf183\ue385", num));
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x0013B8F8 File Offset: 0x0013A8F8
	public static string ᜁ()
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		string text = version.Major.ToString(CultureInfo.InvariantCulture) + PdfNamedAction.b("ꖊ", num) + version.Minor.ToString(CultureInfo.InvariantCulture);
		text = text + PdfNamedAction.b("ꖊ", num) + version.Build.ToString(CultureInfo.InvariantCulture);
		return text + PdfNamedAction.b("ꖊ", num) + version.Revision.ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x0013B9DC File Offset: 0x0013A9DC
	public static string ᜀ()
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return PdfNamedAction.b("펏\ufd91\ue493\uef95\uea97\uf399ﮛ\uf69d풟芡貣\ue5a5膧誩麫麭肯誱馳蒵袷讹趻銽\ue0bf胁귃닅\ue8c7蟉ꗋ볍뇏뇑룓돕", num);
	}

	// Token: 0x060018C5 RID: 6341 RVA: 0x0013BA30 File Offset: 0x0013AA30
	public static spr\u2544<byte> ᜃ(int A_0, int A_1)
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
		return new spr\u2544<byte>(A_0, A_1, new spr\u2544<byte>.ᜀ(spr\u1DA9.ᜁ));
	}

	// Token: 0x060018C6 RID: 6342 RVA: 0x0013BA80 File Offset: 0x0013AA80
	public static spr\u2544<spr\u1939> ᜂ(int A_0, int A_1)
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
		return new spr\u2544<spr\u1939>(A_0, A_1, new spr\u2544<spr\u1939>.ᜀ(spr\u1DA9.ᜀ));
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x0013BAD0 File Offset: 0x0013AAD0
	public static byte[][] ᜁ(int A_0, int A_1)
	{
		byte[][] array;
		for (;;)
		{
			array = new byte[A_1][];
			int num = 0;
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0033;
				case 1:
					return array;
				case 2:
					goto IL_0033;
				case 3:
					if (num >= A_1)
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
							num2 = 1;
							continue;
						}
					}
					array[num] = new byte[A_0];
					num++;
					num2 = 2;
					continue;
				}
				break;
				IL_0033:
				num2 = 3;
			}
		}
		return array;
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x0013BB68 File Offset: 0x0013AB68
	private static spr\u1939[][] ᜀ(int A_0, int A_1)
	{
		spr\u1939[][] array;
		for (;;)
		{
			array = new spr\u1939[A_1][];
			int num = 0;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0065;
				case 1:
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009D;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 2:
					goto IL_0065;
				case 3:
				{
					int num3;
					if (num3 >= A_0)
					{
						num2 = 1;
						continue;
					}
					array[num][num3] = new spr\u1939();
					num3++;
					num2 = 2;
					continue;
				}
				case 4:
					return array;
				case 5:
				{
					if (num >= A_1)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					array[num] = new spr\u1939[A_0];
					int num3 = 0;
					num2 = 0;
					continue;
				}
				case 6:
					goto IL_009D;
				case 7:
					goto IL_009D;
				}
				break;
				IL_0065:
				num2 = 3;
				continue;
				IL_009D:
				num2 = 5;
			}
		}
		return array;
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x0013BC54 File Offset: 0x0013AC54
	public void \u173C()
	{
		int num = 3;
		spr\u1A55 spr_u1A;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜂ = spr\u1DA9.JpegState.DSTATE_START;
				spr_u1A = this as spr\u1A55;
				num = 1;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A6;
				default:
					if (false)
					{
					}
					if (spr_u1A != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			case 2:
				goto IL_00A6;
			case 3:
				if (true)
				{
				}
				break;
			case 4:
				goto IL_0058;
			}
			if (this.ᜂ())
			{
				num = 0;
			}
			else
			{
				this.ᜂ = spr\u1DA9.JpegState.CSTATE_START;
				num = 4;
			}
		}
		IL_0058:
		return;
		IL_00A6:
		spr_u1A.ᜱ = null;
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x0013BD0C File Offset: 0x0013AD0C
	public void \u173D()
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
		this.ᜂ = spr\u1DA9.JpegState.DESTROYED;
	}

	// Token: 0x060018CB RID: 6347 RVA: 0x0013BD50 File Offset: 0x0013AD50
	public void ᜀ(J_MESSAGE_CODE A_0)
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
		this.ᜀ((int)A_0, new object[0]);
	}

	// Token: 0x060018CC RID: 6348 RVA: 0x0013BD98 File Offset: 0x0013AD98
	public void ᜀ(J_MESSAGE_CODE A_0, params object[] A_1)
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
		this.ᜀ((int)A_0, A_1);
	}

	// Token: 0x060018CD RID: 6349 RVA: 0x0013BDDC File Offset: 0x0013ADDC
	public void ᜀ(int A_0, params object[] A_1)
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
		this.ᜀ.ᜀ = A_0;
		this.ᜀ.ᜁ = A_1;
		this.ᜀ.ᜁ();
	}

	// Token: 0x060018CE RID: 6350 RVA: 0x0013BE3C File Offset: 0x0013AE3C
	public void ᜁ(J_MESSAGE_CODE A_0)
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
		this.ᜁ((int)A_0, new object[0]);
	}

	// Token: 0x060018CF RID: 6351 RVA: 0x0013BE84 File Offset: 0x0013AE84
	public void ᜁ(J_MESSAGE_CODE A_0, params object[] A_1)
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
		this.ᜁ((int)A_0, A_1);
	}

	// Token: 0x060018D0 RID: 6352 RVA: 0x0013BEC8 File Offset: 0x0013AEC8
	public void ᜁ(int A_0, params object[] A_1)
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
		this.ᜀ.ᜀ = A_0;
		this.ᜀ.ᜁ = A_1;
		this.ᜀ.ᜂ(-1);
	}

	// Token: 0x060018D1 RID: 6353 RVA: 0x0013BF28 File Offset: 0x0013AF28
	public void ᜀ(int A_0, J_MESSAGE_CODE A_1)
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
		this.ᜀ(A_0, (int)A_1, new object[0]);
	}

	// Token: 0x060018D2 RID: 6354 RVA: 0x0013BF74 File Offset: 0x0013AF74
	public void ᜀ(int A_0, J_MESSAGE_CODE A_1, params object[] A_2)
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
		this.ᜀ(A_0, (int)A_1, A_2);
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x0013BFB8 File Offset: 0x0013AFB8
	public void ᜀ(int A_0, int A_1, params object[] A_2)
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
		this.ᜀ.ᜀ = A_1;
		this.ᜀ.ᜁ = A_2;
		this.ᜀ.ᜂ(A_0);
	}

	// Token: 0x040017DC RID: 6108
	internal spr\u20F6 ᜀ;

	// Token: 0x040017DD RID: 6109
	internal sprᤀ ᜁ;

	// Token: 0x040017DE RID: 6110
	internal spr\u1DA9.JpegState ᜂ;

	// Token: 0x020003E6 RID: 998
	internal enum JpegState
	{
		// Token: 0x040017E0 RID: 6112
		DESTROYED,
		// Token: 0x040017E1 RID: 6113
		CSTATE_START = 100,
		// Token: 0x040017E2 RID: 6114
		CSTATE_SCANNING,
		// Token: 0x040017E3 RID: 6115
		CSTATE_RAW_OK,
		// Token: 0x040017E4 RID: 6116
		CSTATE_WRCOEFS,
		// Token: 0x040017E5 RID: 6117
		DSTATE_START = 200,
		// Token: 0x040017E6 RID: 6118
		DSTATE_INHEADER,
		// Token: 0x040017E7 RID: 6119
		DSTATE_READY,
		// Token: 0x040017E8 RID: 6120
		DSTATE_PRELOAD,
		// Token: 0x040017E9 RID: 6121
		DSTATE_PRESCAN,
		// Token: 0x040017EA RID: 6122
		DSTATE_SCANNING,
		// Token: 0x040017EB RID: 6123
		DSTATE_RAW_OK,
		// Token: 0x040017EC RID: 6124
		DSTATE_BUFIMAGE,
		// Token: 0x040017ED RID: 6125
		DSTATE_BUFPOST,
		// Token: 0x040017EE RID: 6126
		DSTATE_RDCOEFS,
		// Token: 0x040017EF RID: 6127
		DSTATE_STOPPING
	}
}
