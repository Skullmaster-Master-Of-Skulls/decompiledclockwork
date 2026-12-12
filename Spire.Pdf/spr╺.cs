using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000631 RID: 1585
internal class spr\u257A
{
	// Token: 0x06002D50 RID: 11600 RVA: 0x0022E488 File Offset: 0x0022D488
	public spr\u257A()
	{
		this.ᜀ = new ArrayList();
	}

	// Token: 0x06002D51 RID: 11601 RVA: 0x0022E4A8 File Offset: 0x0022D4A8
	public void ᜂ(sprᠳ A_0)
	{
		int num = 6;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\uf683\ue385\uef87\ue389\ue38b\ue08d", num));
			}
		}
		sprᠳ[] array = this.ᜁ(A_0);
		sprᠳ sprᠳ = this.ᜀ(array, A_0);
		this.ᜀ.Add(sprᠳ);
		this.ᜀ(array);
	}

	// Token: 0x06002D52 RID: 11602 RVA: 0x0022E52C File Offset: 0x0022D52C
	public float ᜁ(float A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
			for (;;)
			{
				float num2 = A_0;
				sprᠳ sprᠳ = new sprᠳ(A_0, 1f);
				sprᠳ[] array = this.ᜁ(sprᠳ);
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (array != null)
						{
							num3 = 5;
							continue;
						}
						goto IL_0096;
					case 1:
						goto IL_0071;
					case 2:
						if (array != null)
						{
							num3 = 1;
							continue;
						}
						return num2;
					case 3:
						if (array.Length == 1)
						{
							num3 = 8;
							continue;
						}
						goto IL_0096;
					case 4:
						return num2;
					case 5:
						num3 = 3;
						continue;
					case 6:
						if (array.Length > 1)
						{
							num3 = 7;
							continue;
						}
						return num2;
					case 7:
						goto IL_0094;
					case 8:
					{
						sprᠳ sprᠳ2 = array[0];
						num2 = sprᠳ2.ᜁ() - 1f;
						num3 = 4;
						continue;
					}
					}
					break;
					IL_0071:
					if (true)
					{
					}
					num3 = 6;
					continue;
					IL_0096:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						if (false)
						{
						}
						num3 = 2;
						break;
					}
				}
			}
			IL_0094:
			throw new InvalidOperationException(PdfNamedAction.b("㙾\uef80\uf582\ue484\ueb86\ue088\uef8a권ﶎ\uf490\uf492ﲔ\uf896\uf798\ue89a붜\uec9e쒠힢", num));
		}
	}

	// Token: 0x06002D53 RID: 11603 RVA: 0x0022E668 File Offset: 0x0022D668
	internal float ᜀ(float A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				float num2 = A_0;
				sprᠳ sprᠳ = new sprᠳ(A_0, 1f);
				sprᠳ[] array = this.ᜁ(sprᠳ);
				int num3 = 11;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return num2;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FF;
						default:
						{
							if (false)
							{
							}
							sprᠳ sprᠳ2 = array[0];
							num2 = sprᠳ2.ᜁ();
							num3 = 2;
							continue;
						}
						}
						break;
					case 2:
						return num2;
					case 3:
						if (array == null)
						{
							if (true)
							{
							}
							num3 = 10;
							continue;
						}
						return num2;
					case 4:
						if (array != null)
						{
							num3 = 5;
							continue;
						}
						goto IL_012D;
					case 5:
						num3 = 8;
						continue;
					case 6:
						num3 = 7;
						continue;
					case 7:
						if (array.Length == 1)
						{
							num3 = 1;
							continue;
						}
						goto IL_0152;
					case 8:
						if (array.Length > 1)
						{
							num3 = 9;
							continue;
						}
						goto IL_012D;
					case 9:
						goto IL_00C2;
					case 10:
						num2 = 0f;
						goto IL_00FF;
					case 11:
						if (array != null)
						{
							num3 = 6;
							continue;
						}
						goto IL_0152;
					}
					break;
					IL_00FF:
					num3 = 0;
					continue;
					IL_012D:
					num3 = 3;
					continue;
					IL_0152:
					num3 = 4;
				}
			}
			IL_00C2:
			throw new InvalidOperationException(PdfNamedAction.b("슊\ue38c年\uf090ﾒﲔ\uf396릘\ue99a\uf89c\uf89e좠첢쮤풦覨\ud8aa좬\udbae", num));
		}
	}

	// Token: 0x06002D54 RID: 11604 RVA: 0x0022E7E8 File Offset: 0x0022D7E8
	public void ᜀ()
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
		this.ᜀ.Clear();
	}

	// Token: 0x06002D55 RID: 11605 RVA: 0x0022E830 File Offset: 0x0022D830
	private sprᠳ[] ᜁ(sprᠳ A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			ArrayList arrayList;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
				{
					sprᠳ sprᠳ;
					arrayList.Add(sprᠳ);
					num2 = 8;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0062;
					default:
						goto IL_00B2;
					}
					break;
				case 2:
				{
					sprᠳ sprᠳ;
					if (A_0.ᜀ(sprᠳ))
					{
						num2 = 0;
						continue;
					}
					goto IL_005E;
				}
				case 3:
					goto IL_00F0;
				case 4:
				{
					if (true)
					{
					}
					if (num3 >= count)
					{
						num2 = 3;
						continue;
					}
					sprᠳ sprᠳ = (sprᠳ)this.ᜀ[num3];
					num2 = 2;
					continue;
				}
				case 5:
					goto IL_00CC;
				case 6:
					goto IL_00CC;
				case 8:
					goto IL_005E;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				arrayList = new ArrayList();
				num3 = 0;
				count = this.ᜀ.Count;
				num2 = 6;
				continue;
				IL_0062:
				num2 = 5;
				continue;
				IL_005E:
				num3++;
				goto IL_0062;
				IL_00CC:
				num2 = 4;
			}
			IL_00B2:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf586\uec88\uec8a\ue48c\ue08eﾐ", num));
			IL_00F0:
			return (sprᠳ[])arrayList.ToArray(typeof(sprᠳ));
		}
		}
	}

	// Token: 0x06002D56 RID: 11606 RVA: 0x0022E98C File Offset: 0x0022D98C
	private void ᜀ(sprᠳ A_0)
	{
		int num = 7;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\uf784\ue286\uee88\ue28a\ue28c\ue18e", num));
			}
		}
		this.ᜀ.Remove(A_0);
	}

	// Token: 0x06002D57 RID: 11607 RVA: 0x0022E9F8 File Offset: 0x0022D9F8
	private void ᜀ(sprᠳ[] A_0)
	{
		int num = 14;
		int num2 = 5;
		for (;;)
		{
			int num3;
			int num4;
			switch (num2)
			{
			case 0:
				goto IL_00AE;
			case 1:
				return;
			case 2:
			{
				if (num3 >= num4)
				{
					num2 = 1;
					continue;
				}
				sprᠳ sprᠳ = A_0[num3];
				this.ᜀ.Remove(sprᠳ);
				num3++;
				goto IL_0076;
			}
			case 3:
				goto IL_0060;
			case 4:
				goto IL_00AE;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num3 = 0;
			num4 = A_0.Length;
			num2 = 0;
			continue;
			IL_0076:
			num2 = 4;
			continue;
			IL_00AE:
			num2 = 2;
		}
		IL_0060:
		throw new ArgumentNullException(PdfNamedAction.b("ﺋ\ueb8d\uf78fﮑﮓ\uf895\ueb97", num));
	}

	// Token: 0x06002D58 RID: 11608 RVA: 0x0022EAD0 File Offset: 0x0022DAD0
	private sprᠳ ᜀ(sprᠳ[] A_0, sprᠳ A_1)
	{
		int num = 8;
		int num2 = 0;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 1:
				goto IL_009F;
			case 2:
				if (A_1 != null)
				{
					num3 = 0;
					int num4 = A_0.Length;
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
				num2 = 8;
				continue;
			case 3:
			{
				sprᠳ sprᠳ;
				if (A_1.ᜀ(sprᠳ))
				{
					num2 = 6;
					continue;
				}
				goto IL_00E1;
			}
			case 4:
			{
				int num4;
				if (num3 >= num4)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				sprᠳ sprᠳ = A_0[num3];
				num2 = 3;
				continue;
			}
			case 5:
				return A_1;
			case 6:
			{
				sprᠳ sprᠳ;
				A_1 = sprᠳ.ᜀ(A_1, sprᠳ);
				num2 = 10;
				continue;
			}
			case 7:
				goto IL_009F;
			case 8:
				goto IL_009A;
			case 9:
				goto IL_0050;
			case 10:
				goto IL_00E1;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 2;
			continue;
			IL_009F:
			num2 = 4;
			continue;
			IL_00E1:
			num3++;
			num2 = 7;
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("\uf485\ued87\ued89\ue58b\ue18dﺏ\ue191", num));
		IL_009A:
		throw new ArgumentNullException(PdfNamedAction.b("\uf485\ued87\ued89\ue58b\ue18dﺏ", num));
	}

	// Token: 0x04002414 RID: 9236
	private ArrayList ᜀ;
}
