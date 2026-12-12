using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020007C9 RID: 1993
internal class spr\u262D : sprᲾ
{
	// Token: 0x06003D60 RID: 15712 RVA: 0x00322008 File Offset: 0x00321008
	internal ArrayList ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x06003D61 RID: 15713 RVA: 0x0032204C File Offset: 0x0032104C
	internal void ᜀ(ArrayList A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06003D62 RID: 15714 RVA: 0x00322090 File Offset: 0x00321090
	internal int ᜀ(spr\u240A.ᜃ A_0)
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
		return this.ᜀ().Add(new sprᡚ(A_0));
	}

	// Token: 0x06003D63 RID: 15715 RVA: 0x003220DC File Offset: 0x003210DC
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 11;
		for (;;)
		{
			for (;;)
			{
				this.ᜀ().Clear();
				short num2 = A_0.ReadInt16();
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00C3;
					case 1:
						goto IL_00C3;
					case 2:
					{
						if (true)
						{
						}
						int num4;
						if (num4 >= (int)num2)
						{
							num3 = 5;
							continue;
						}
						sprᡚ sprᡚ = new sprᡚ();
						sprᡚ.ᜉ(A_0);
						this.ᜀ().Add(sprᡚ);
						num4++;
						num3 = 1;
						continue;
					}
					case 3:
					{
						if (A_0.ReadInt16() != 0)
						{
							num3 = 4;
							continue;
						}
						int num4 = 0;
						num3 = 0;
						continue;
					}
					case 4:
						goto IL_005D;
					case 5:
						return;
					}
					break;
					IL_00C3:
					num3 = 2;
				}
			}
			IL_005D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00A9;
			}
		}
		IL_00A9:
		if (false)
		{
		}
		throw new Exception(PdfNamedAction.b("꺈\ud88a歷ﮎ\uf390\uf592펔\uf196\uf798벚붜\uec9e햠톢키쒦\udda8\udeaa\udfac쪮醰\udab2운鞶ힸ풺즼龾럀ꋂ꧄껆귈", num));
	}

	// Token: 0x06003D64 RID: 15716 RVA: 0x003221D0 File Offset: 0x003211D0
	protected override void ᜀ(BinaryWriter A_0)
	{
		sprῖ.ᜀ(A_0, this.ᜀ().Count);
		sprῖ.ᜀ(A_0, 0);
		IEnumerator enumerator = this.ᜀ().GetEnumerator();
		try
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008B;
				case 1:
					num = 0;
					continue;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 1;
						continue;
					}
					sprᡚ sprᡚ = (sprᡚ)enumerator.Current;
					sprᡚ.ᜉ(A_0);
					num = 3;
					continue;
				}
				}
				IL_0069:
				num = 2;
				continue;
				goto IL_0069;
			}
			IL_008B:;
		}
		finally
		{
			IDisposable disposable;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_00CC:
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_00EF;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_00F1;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					goto IL_00C5;
				}
				IL_00EF:
				IL_00F1:
				goto EndFinally_5;
			}
			default:
				if (false)
				{
				}
				break;
			}
			IL_00C5:
			disposable = enumerator as IDisposable;
			goto IL_00CC;
			EndFinally_5:;
		}
	}

	// Token: 0x06003D65 RID: 15717 RVA: 0x003222EC File Offset: 0x003212EC
	internal int ᜀ(string A_0)
	{
		int num = 0;
		switch (num)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = this.ᜀ().GetEnumerator();
			int num2;
			try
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
					num = 5;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00DF;
					case 1:
					{
						sprᡚ sprᡚ;
						num2 = this.ᜀ().IndexOf(sprᡚ);
						num = 0;
						continue;
					}
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						sprᡚ sprᡚ = (sprᡚ)enumerator.Current;
						num = 4;
						continue;
					}
					case 3:
						goto IL_00ED;
					case 4:
					{
						sprᡚ sprᡚ;
						if (sprᡚ.ᜄ() == A_0)
						{
							num = 1;
							continue;
						}
						break;
					}
					case 6:
						num = 3;
						continue;
					}
					IL_007C:
					num = 2;
					continue;
					goto IL_007C;
				}
				IL_00DF:
				return num2;
				IL_00ED:
				return -1;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_0136;
						case 1:
							goto IL_0134;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0134:
				IL_0136:;
			}
			return num2;
		}
		}
	}

	// Token: 0x04002C0C RID: 11276
	private new ArrayList ᜀ = new ArrayList();
}
