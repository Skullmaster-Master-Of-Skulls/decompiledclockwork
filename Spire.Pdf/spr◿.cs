using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

// Token: 0x020003C8 RID: 968
[DefaultMember("Item")]
internal class spr\u25FF
{
	// Token: 0x06001673 RID: 5747 RVA: 0x001135E8 File Offset: 0x001125E8
	internal spr\u25FF.ᜃ ᜁ(long A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0081:
			num = 4;
			break;
		default:
			if (false)
			{
			}
			num = 0;
			break;
		}
		object obj2;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 1:
				obj = this.ᜃ[A_0];
				goto IL_00B2;
			case 2:
				num = 3;
				continue;
			case 3:
				goto IL_007E;
			case 4:
				goto IL_0089;
			case 5:
				obj = null;
				goto IL_00B2;
			case 6:
				if (obj2 == null)
				{
					num = 2;
					continue;
				}
				goto IL_0081;
			case 7:
				num = 5;
				continue;
			}
			if (true)
			{
			}
			if (!this.ᜃ.ContainsKey(A_0))
			{
				num = 7;
				continue;
			}
			num = 1;
			continue;
			IL_00B2:
			obj2 = obj;
			num = 6;
		}
		IL_007E:
		return null;
		IL_0089:
		return obj2 as spr\u25FF.ᜃ;
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x001136C8 File Offset: 0x001126C8
	public long ᜂ()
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
		return (long)this.ᜃ.Count;
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x00113710 File Offset: 0x00112710
	public spr\u1736 ᜅ()
	{
		int num = 17;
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
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					spr\u23E2 spr_u23E;
					this.ᜅ = spr_u23E as spr\u1736;
					num2 = 4;
					continue;
				}
				case 1:
				{
					if (true)
					{
					}
					spr\u23E2 spr_u23E;
					if (spr_u23E is spr\u1736)
					{
						num2 = 0;
						continue;
					}
					goto IL_006B;
				}
				case 2:
				{
					spr\u1C3E spr_u1C3E = this.ᜄ();
					spr\u23E2 spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("\udd8eﺐﲒ\ue194", num));
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_0093;
				}
				if (!spr\u1736.ᜁ(this.ᜅ, null))
				{
					break;
				}
				num2 = 2;
			}
			IL_0093:
			return this.ᜅ;
		}
		}
		IL_006B:
		throw new PdfDocumentException(PdfNamedAction.b("욎ﾐ\ue592\uf494ﮖ\uf098ﾚ늜쪞쾠좢쮤좦\udea8얪芬类\udfb0삲살잶즸풺쾼쮾꓀Ꟃ\ue5c4ꇆꛈ맊ꃌ껎ꗐ", num));
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x001137FC File Offset: 0x001127FC
	internal Stream ᜇ()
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

	// Token: 0x06001677 RID: 5751 RVA: 0x00113840 File Offset: 0x00112840
	internal long ᜁ()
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
		return this.ᜆ;
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x00113884 File Offset: 0x00112884
	public spr\u239C ᜃ()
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
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					goto IL_0075;
				case 2:
					this.ᜁ = new spr\u239C(this.ᜀ);
					num = 1;
					continue;
				}
				if (this.ᜁ != null)
				{
					break;
				}
				num = 2;
			}
			IL_0075:
			break;
		}
		}
		return this.ᜁ;
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x00113910 File Offset: 0x00112910
	public sprᨥ ᜀ()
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
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007C;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					this.ᜂ = new sprᨥ(this, this.ᜃ(), this.ᜊ);
					num = 0;
					continue;
				}
				if (this.ᜂ != null)
				{
					break;
				}
				num = 2;
			}
			IL_007C:
			break;
		}
		}
		return this.ᜂ;
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x001139A4 File Offset: 0x001129A4
	internal spr\u1C3E ᜄ()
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
		return this.ᜄ;
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x001139E8 File Offset: 0x001129E8
	internal spr\u23B8 ᜆ()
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
		return this.ᜉ;
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x00113A2C File Offset: 0x00112A2C
	internal void ᜀ(spr\u23B8 A_0)
	{
		int num = 1;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002E;
				}
			}
			IL_002E:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("ቾ\ude80\ue682\ueb84\ue486ﮈ\uf28aﶌﮎﺐ\ue192", num));
		}
		this.ᜉ = A_0;
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x00113A90 File Offset: 0x00112A90
	public spr\u25FF(Stream A_0, spr\u202B A_1)
	{
		int num = 13;
		this.ᜇ = new Dictionary<sprᩏ, sprᨥ>();
		this.ᜈ = new Dictionary<long, sprᩏ>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uef8a\ue28c\uec8e슐\ue792\ue794\uf296\uf898\uf69a", num));
		}
		if (A_0.CanSeek)
		{
			if (A_0.CanRead)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\ue88aﾌ\ue08e\ue290\ue092솔\uf696ﮘ\uf79a\uf89c", num));
				}
				this.ᜀ = A_0;
				this.ᜊ = A_1;
				this.ᜃ = new Dictionary<long, spr\u25FF.ᜃ>();
				spr\u239C spr_u239C = this.ᜃ();
				sprᨥ sprᨥ = this.ᜀ();
				long num2 = spr_u239C.ᜀ(0L, SeekOrigin.End);
				long num3 = spr_u239C.ᜀ(PdfNamedAction.b("꺊ꢌ쪎\ude90햒", num));
				if (num2 != num3 + 5L)
				{
					spr_u239C.ᜀ(num3 + 5L);
					string text = spr_u239C.ᜂ();
					if (text != string.Empty && text[0] != '\0')
					{
						Stream stream = new MemoryStream();
						this.ᜀ.Position = 0L;
						byte[] array = new byte[num3 + 5L];
						this.ᜀ.Read(array, 0, array.Length);
						stream.Write(array, 0, array.Length);
						spr_u239C = new spr\u239C(stream);
						sprᨥ = new sprᨥ(this, spr_u239C, this.ᜊ);
					}
				}
				num2 = spr_u239C.ᜀ(PdfNamedAction.b("\uf88a歷\uee8e\ue390\ue792\ued94\ue596ﲘﶚ", num));
				sprᨥ.ᜀ(num2);
				num2 = sprᨥ.\u1712();
				this.ᜆ = num2;
				sprᨥ.ᜀ(num2);
				this.ᜄ = sprᨥ.ᜀ(this.ᜃ, this) as spr\u1C3E;
				spr\u1C3E spr_u1C3E = this.ᜄ;
				while (spr_u1C3E.ᜆ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num)))
				{
					num2 = (long)(spr_u1C3E.ᜈ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num)) as spr\u22BC).ᜀ();
					sprᨥ.ᜀ(num2);
					spr_u1C3E = sprᨥ.ᜀ(this.ᜃ, this) as spr\u1C3E;
				}
				return;
			}
		}
		throw new PdfDocumentException(PdfNamedAction.b("슊ﮌ\uee8e\ufd90朗\uf194랖\uea98\uef9a\uef9c爵삠캢认", num));
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x00113CC4 File Offset: 0x00112CC4
	public spr\u23E2 ᜀ(spr\u23E2 A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 20;
			spr\u25FF.ᜃ ᜃ;
			spr\u23E2 spr_u23E;
			for (;;)
			{
				sprᵭ sprᵭ;
				sprᨥ sprᨥ;
				long num3;
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
				{
					spr\u1A7C spr_u1A7C = A_0 as spr\u1A7C;
					ᜃ = this.ᜁ(spr_u1A7C.ᜀ);
					num2 = 3;
					continue;
				}
				case 2:
					if (sprᵭ != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_019A;
				case 3:
					if (ᜃ == null)
					{
						num2 = 19;
						continue;
					}
					num2 = 18;
					continue;
				case 4:
					if (!(A_0 is spr\u1A7C))
					{
						return A_0;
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
					break;
				case 5:
					spr_u23E = ᜃ.ᜅ;
					num2 = 21;
					continue;
				case 6:
					if (spr_u23E is spr\u1C3E)
					{
						num2 = 7;
						continue;
					}
					goto IL_00F4;
				case 7:
					(spr_u23E as spr\u1C3E).ᜁ(true);
					num2 = 16;
					continue;
				case 8:
					goto IL_0217;
				case 9:
					if (this.ᜆ() != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_019A;
				case 10:
					spr_u23E = sprᨥ.ᜁ(num3);
					num2 = 15;
					continue;
				case 11:
					goto IL_028B;
				case 12:
					if (ᜃ.ᜁ() == null)
					{
						num2 = 10;
						continue;
					}
					spr_u23E = this.ᜀ(sprᨥ, num3);
					num2 = 9;
					continue;
				case 13:
					if (ᜃ.ᜅ != null)
					{
						num2 = 5;
						continue;
					}
					num2 = 12;
					continue;
				case 14:
				{
					spr\u1A7C spr_u1A7C;
					sprᵭ.ᜀ(this.ᜆ(), spr_u1A7C.ᜀ);
					num2 = 8;
					continue;
				}
				case 15:
					goto IL_02D7;
				case 16:
					goto IL_00F4;
				case 17:
					goto IL_009C;
				case 18:
					if (this.ᜊ.ᜐ())
					{
						num2 = 22;
						continue;
					}
					goto IL_028B;
				case 19:
					goto IL_01F3;
				case 21:
					goto IL_01C2;
				case 22:
					ᜃ.ᜀ().ᜀ(true);
					num2 = 11;
					continue;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 4;
				continue;
				IL_00F4:
				sprᵭ = spr_u23E as sprᵭ;
				num2 = 2;
				continue;
				IL_028B:
				sprᨥ = ᜃ.ᜀ();
				num3 = ᜃ.ᜂ();
				num2 = 13;
			}
			IL_009C:
			throw new ArgumentNullException(PdfNamedAction.b("\uf382\uea84\uee86\ue788ﾊ\ue88cﶎ", num));
			IL_019A:
			ᜃ.ᜅ = spr_u23E;
			ᜃ.ᜀ().ᜀ(false);
			return spr_u23E;
			IL_01C2:
			goto IL_019A;
			IL_01F3:
			return new spr\u23C6();
			IL_0217:
			IL_02D7:
			goto IL_019A;
		}
		}
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x00113FB0 File Offset: 0x00112FB0
	public byte[] ᜁ(spr\u23E2 A_0)
	{
		int num = 11;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005A:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 0;
			break;
		}
		sprᩏ sprᩏ;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_008B;
			case 2:
				goto IL_0062;
			case 3:
				if (sprᩏ != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				goto IL_005A;
			}
			sprᩏ = this.ᜀ(A_0) as sprᩏ;
			num2 = 3;
		}
		IL_0062:
		throw new ArgumentNullException(PdfNamedAction.b("愈ﾊﾌ\uea8e\uf090ﺒ잔\uf296ﾘ", num));
		IL_008B:
		return sprᩏ.ᜃ();
		IL_00A1:
		return null;
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x00114060 File Offset: 0x00113060
	internal void ᜀ(sprᩏ A_0, Dictionary<long, spr\u25FF.ᜃ> A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				List<spr\u25FF.ᜁ>.Enumerator enumerator;
				int num3;
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D9;
								default:
								{
									if (false)
									{
									}
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									spr\u25FF.ᜁ ᜁ = enumerator.Current;
									num3 = this.ᜀ(A_0, ᜁ, A_1, num3);
									num2 = 0;
									continue;
								}
								}
								break;
							case 2:
								goto IL_00D9;
							case 3:
								num2 = 2;
								continue;
							}
							IL_0097:
							num2 = 1;
							continue;
							goto IL_0097;
						}
						IL_00D9:
						return;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_00E9;
				case 2:
					goto IL_004C;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				IL_00E9:
				A_0.ᜅ();
				List<spr\u25FF.ᜁ> list = this.ᜀ(A_0);
				num3 = 0;
				enumerator = list.GetEnumerator();
				num2 = 0;
			}
			IL_004C:
			throw new PdfDocumentException(PdfNamedAction.b("솇\ue489懲\uef8dﲏﮑ\uf093릕춗\uf499\uf79b\uf09d쾟햡쪣覥ﶧ쒩\udfab\udbad삯슱\udbb3쒵첷\udfb9\ud8bb麽ꚿ귁뛃ꯅ꧇뻉", num));
		}
		}
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x001141AC File Offset: 0x001131AC
	internal void ᜀ(sprᨥ A_0, Dictionary<long, spr\u25FF.ᜃ> A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u22BC spr_u22BC = A_0.ᜐ() as spr\u22BC;
				this.ᜋ = (long)spr_u22BC.ᜀ();
				spr_u22BC = A_0.ᜐ() as spr\u22BC;
				this.ᜌ = (long)spr_u22BC.ᜀ();
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0087;
					case 1:
						goto IL_0125;
					case 2:
					{
						if ((long)num >= this.ᜌ)
						{
							num2 = 5;
							continue;
						}
						spr_u22BC = A_0.ᜐ() as spr\u22BC;
						long num3 = (long)spr_u22BC.ᜀ();
						spr_u22BC = A_0.ᜐ() as spr\u22BC;
						spr_u22BC.ᜀ();
						char c = A_0.ᜎ();
						num2 = 4;
						continue;
					}
					case 3:
					{
						long num3;
						spr\u25FF.ᜃ ᜃ = new spr\u25FF.ᜃ(spr\u25FF.ObjectType.Normal, num3, null, this);
						long num4 = this.ᜋ + (long)num;
						num2 = 8;
						continue;
					}
					case 4:
					{
						char c;
						if (c != 'n')
						{
							goto IL_0087;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0082;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 5:
						return;
					case 6:
						goto IL_0082;
					case 7:
					{
						if (true)
						{
						}
						spr\u25FF.ᜃ ᜃ;
						long num4;
						A_1[num4] = ᜃ;
						num2 = 0;
						continue;
					}
					case 8:
					{
						long num4;
						if (!A_1.ContainsKey(num4))
						{
							num2 = 7;
							continue;
						}
						goto IL_0087;
					}
					}
					break;
					IL_0087:
					num++;
					num2 = 1;
					continue;
					IL_0125:
					num2 = 2;
					continue;
					IL_0082:
					goto IL_0125;
				}
			}
			return;
		}
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x00114344 File Offset: 0x00113344
	private sprᨥ ᜀ(spr\u25FF.ᜂ A_0)
	{
		int num = 5;
		for (;;)
		{
			sprᩏ sprᩏ;
			sprᨥ sprᨥ;
			switch (num)
			{
			case 0:
				if (this.ᜇ.ContainsKey(sprᩏ))
				{
					num = 7;
					continue;
				}
				goto IL_0040;
			case 1:
				return sprᨥ;
			case 2:
				goto IL_003E;
			case 3:
			{
				spr\u239C spr_u239C = new spr\u239C(new MemoryStream(sprᩏ.ᜃ(), false));
				sprᨥ = new sprᨥ(this, spr_u239C, this.ᜊ);
				this.ᜇ[sprᩏ] = sprᨥ;
				num = 1;
				continue;
			}
			case 4:
				if (sprᨥ == null)
				{
					num = 3;
					continue;
				}
				return sprᨥ;
			case 6:
				goto IL_0040;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					sprᨥ = this.ᜇ[sprᩏ];
					break;
				}
				if (true)
				{
				}
				num = 6;
				continue;
			}
			if (A_0 == null)
			{
				num = 2;
				continue;
			}
			sprᩏ = A_0.ᜁ();
			sprᨥ = null;
			num = 0;
			continue;
			IL_0040:
			num = 4;
		}
		IL_003E:
		return this.ᜂ;
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x00114468 File Offset: 0x00113468
	private sprᩏ ᜀ(long A_0)
	{
		sprᩏ sprᩏ;
		for (;;)
		{
			sprᩏ = null;
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008B;
					}
					if (false)
					{
					}
					goto IL_0098;
				case 1:
					if (this.ᜈ.ContainsKey(A_0))
					{
						num = 3;
						continue;
					}
					goto IL_0098;
				case 2:
					if (sprᩏ == null)
					{
						num = 5;
						continue;
					}
					return sprᩏ;
				case 3:
					sprᩏ = this.ᜈ[A_0];
					num = 0;
					continue;
				case 4:
					return sprᩏ;
				case 5:
				{
					spr\u25FF.ᜃ ᜃ = this.ᜁ(A_0);
					sprᨥ sprᨥ = ᜃ.ᜀ();
					sprᩏ = sprᨥ.ᜁ(ᜃ.ᜂ()) as sprᩏ;
					sprᩏ.ᜀ(this.ᜆ(), A_0);
					sprᩏ.ᜅ();
					this.ᜈ[A_0] = sprᩏ;
					goto IL_008B;
				}
				}
				break;
				IL_008B:
				num = 4;
				continue;
				IL_0098:
				num = 2;
			}
		}
		return sprᩏ;
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x0011456C File Offset: 0x0011356C
	private List<spr\u25FF.ᜁ> ᜀ(sprᩏ A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			List<spr\u25FF.ᜁ> list;
			for (;;)
			{
				list = new List<spr\u25FF.ᜁ>();
				int num2 = (A_0.ᜈ(PdfNamedAction.b("쎏ﮑ\uee93\uf395", num)) as spr\u22BC).ᜀ();
				int num3 = 12;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0194;
					case 1:
						goto IL_009D;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D8;
						default:
						{
							if (false)
							{
							}
							int num4;
							spr\u2077 spr_u;
							if (num4 >= spr_u.ᜈ())
							{
								num3 = 11;
								continue;
							}
							int num5 = (spr_u.ᜂ(num4) as spr\u22BC).ᜀ();
							num4++;
							int num6 = (spr_u.ᜂ(num4) as spr\u22BC).ᜀ();
							list.Add(new spr\u25FF.ᜁ(num5, num6));
							num4++;
							num3 = 3;
							continue;
						}
						}
						break;
					case 3:
						goto IL_0194;
					case 4:
					{
						if (true)
						{
						}
						spr\u2077 spr_u;
						if (spr_u == null)
						{
							num3 = 10;
							continue;
						}
						num3 = 9;
						continue;
					}
					case 5:
						goto IL_00D8;
					case 6:
					{
						spr\u23E2 spr_u23E;
						if (spr_u23E == null)
						{
							num3 = 8;
							continue;
						}
						spr\u2077 spr_u = this.ᜀ(spr_u23E) as spr\u2077;
						num3 = 4;
						continue;
					}
					case 7:
						return list;
					case 8:
						list.Add(new spr\u25FF.ᜁ(num2));
						num3 = 7;
						continue;
					case 9:
					{
						spr\u2077 spr_u;
						if ((spr_u.ᜈ() & 1) != 0)
						{
							num3 = 5;
							continue;
						}
						int num4 = 0;
						num3 = 0;
						continue;
					}
					case 10:
						goto IL_020A;
					case 11:
						goto IL_01D5;
					case 12:
					{
						if (num2 == 0)
						{
							num3 = 1;
							continue;
						}
						spr\u23E2 spr_u23E = A_0.ᜈ(PdfNamedAction.b("\ud98fﲑ\uf093\uf395\ue097", num));
						num3 = 6;
						continue;
					}
					}
					break;
					IL_0194:
					num3 = 2;
				}
			}
			IL_009D:
			throw new PdfDocumentException(PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b놝\uf59f첡쾣좥잧\udda9슫膭\ue5af\udcb1잳쎵좷쪹펻첽뒿ꟁꃃ\ue6c5껇ꗉ뻋ꏍ뇏ꛑ", num));
			IL_00D8:
			throw new PdfDocumentException(PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b놝\uf59f첡쾣좥잧\udda9슫膭\ue5af\udcb1잳쎵좷쪹펻첽뒿ꟁꃃ\ue6c5껇ꗉ뻋ꏍ뇏ꛑ", num));
			IL_01D5:
			return list;
			IL_020A:
			throw new PdfDocumentException(PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b놝\uf59f첡쾣좥잧\udda9슫膭\ue5af\udcb1잳쎵좷쪹펻첽뒿ꟁꃃ\ue6c5껇ꗉ뻋ꏍ뇏ꛑ", num));
		}
		}
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x001147B8 File Offset: 0x001137B8
	private int ᜀ(sprᩏ A_0, spr\u25FF.ᜁ A_1, Dictionary<long, spr\u25FF.ᜃ> A_2, int A_3)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				num2 = A_3;
				spr\u2077 spr_u = this.ᜀ(A_0.ᜈ(PdfNamedAction.b("킆", num))) as spr\u2077;
				int num3 = spr_u.ᜈ();
				int[] array = new int[num3];
				int num4 = 0;
				int num5 = 0;
				for (;;)
				{
					spr\u25FF.ᜃ ᜃ;
					int num11;
					switch (num5)
					{
					case 0:
						goto IL_02F2;
					case 1:
						goto IL_025C;
					case 2:
					{
						long[] array2;
						if (array2[0] == 2L)
						{
							num5 = 13;
							continue;
						}
						goto IL_01B7;
					}
					case 3:
					{
						long[] array2;
						long num6 = array2[1];
						num5 = 11;
						continue;
					}
					case 4:
						if (ᜃ != null)
						{
							num5 = 24;
							continue;
						}
						goto IL_01EA;
					case 5:
					{
						if (true)
						{
						}
						long[] array2;
						if (array2[0] != 0L)
						{
							goto IL_01D9;
						}
						goto IL_0339;
					}
					case 6:
						goto IL_0314;
					case 7:
					{
						int num7;
						int num8;
						if (num7 >= array[num8])
						{
							num5 = 27;
							continue;
						}
						int num9;
						num9 <<= 8;
						byte[] array3;
						num9 += (int)array3[num2++];
						num7++;
						num5 = 20;
						continue;
					}
					case 8:
					{
						long[] array2;
						long num6;
						spr\u25FF.ᜂ ᜂ;
						ᜃ = new spr\u25FF.ᜃ((spr\u25FF.ObjectType)array2[0], num6, ᜂ, this);
						num5 = 25;
						continue;
					}
					case 9:
						if (num4 >= num3)
						{
							num5 = 19;
							continue;
						}
						array[num4] = (spr_u.ᜂ(num4) as spr\u22BC).ᜀ();
						num4++;
						num5 = 23;
						continue;
					case 10:
						return num2;
					case 11:
						goto IL_01B7;
					case 12:
						goto IL_0314;
					case 13:
					{
						long[] array2;
						spr\u25FF.ᜂ ᜂ = new spr\u25FF.ᜂ(array2[1], array2[2], new spr\u25FF.ᜀ(this.ᜀ));
						num5 = 26;
						continue;
					}
					case 14:
						goto IL_025C;
					case 15:
					{
						long num10;
						if (!A_2.ContainsKey(num10))
						{
							num5 = 22;
							continue;
						}
						goto IL_01EA;
					}
					case 16:
					{
						long[] array2;
						if (array2[0] == 1L)
						{
							num5 = 3;
							continue;
						}
						num5 = 2;
						continue;
					}
					case 17:
					{
						int num12;
						if (num11 >= num12)
						{
							num5 = 10;
							continue;
						}
						int num8 = 0;
						num5 = 6;
						continue;
					}
					case 18:
					{
						int num8;
						if (num8 >= num3)
						{
							num5 = 21;
							continue;
						}
						int num9 = 0;
						int num7 = 0;
						num5 = 28;
						continue;
					}
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01D9;
						default:
						{
							if (false)
							{
							}
							long[] array2 = new long[num3];
							byte[] array3 = A_0.ᜃ();
							num11 = 0;
							int num12 = A_1.ᜁ;
							num5 = 1;
							continue;
						}
						}
						break;
					case 20:
						goto IL_0389;
					case 21:
					{
						long num6 = 0L;
						spr\u25FF.ᜂ ᜂ = null;
						num5 = 16;
						continue;
					}
					case 22:
					{
						long num10;
						A_2[num10] = ᜃ;
						num5 = 29;
						continue;
					}
					case 23:
						goto IL_02F2;
					case 24:
					{
						long num10 = (long)(A_1.ᜀ + num11);
						num5 = 15;
						continue;
					}
					case 25:
						goto IL_0339;
					case 26:
						goto IL_01B7;
					case 27:
					{
						long[] array2;
						int num8;
						int num9;
						array2[num8] = (long)num9;
						num8++;
						num5 = 12;
						continue;
					}
					case 28:
						goto IL_0389;
					case 29:
						goto IL_01EA;
					}
					break;
					IL_01B7:
					ᜃ = null;
					num5 = 5;
					continue;
					IL_01D9:
					num5 = 8;
					continue;
					IL_01EA:
					num11++;
					num5 = 14;
					continue;
					IL_025C:
					num5 = 17;
					continue;
					IL_02F2:
					num5 = 9;
					continue;
					IL_0314:
					num5 = 18;
					continue;
					IL_0339:
					num5 = 4;
					continue;
					IL_0389:
					num5 = 7;
				}
			}
			return num2;
		}
		}
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x00114B9C File Offset: 0x00113B9C
	private spr\u23E2 ᜀ(sprᨥ A_0, long A_1)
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
		A_0.ᜃ(A_1);
		return A_0.ᜐ();
	}

	// Token: 0x040016EF RID: 5871
	private Stream ᜀ;

	// Token: 0x040016F0 RID: 5872
	private spr\u239C ᜁ;

	// Token: 0x040016F1 RID: 5873
	private sprᨥ ᜂ;

	// Token: 0x040016F2 RID: 5874
	internal Dictionary<long, spr\u25FF.ᜃ> ᜃ;

	// Token: 0x040016F3 RID: 5875
	private spr\u1C3E ᜄ;

	// Token: 0x040016F4 RID: 5876
	private spr\u1736 ᜅ;

	// Token: 0x040016F5 RID: 5877
	private long ᜆ;

	// Token: 0x040016F6 RID: 5878
	private Dictionary<sprᩏ, sprᨥ> ᜇ;

	// Token: 0x040016F7 RID: 5879
	private Dictionary<long, sprᩏ> ᜈ;

	// Token: 0x040016F8 RID: 5880
	private spr\u23B8 ᜉ;

	// Token: 0x040016F9 RID: 5881
	private spr\u202B ᜊ;

	// Token: 0x040016FA RID: 5882
	internal long ᜋ;

	// Token: 0x040016FB RID: 5883
	internal long ᜌ;

	// Token: 0x020003C9 RID: 969
	internal enum ObjectType
	{
		// Token: 0x040016FD RID: 5885
		Free,
		// Token: 0x040016FE RID: 5886
		Normal,
		// Token: 0x040016FF RID: 5887
		Packed
	}

	// Token: 0x020003CA RID: 970
	internal class ᜂ
	{
		// Token: 0x06001687 RID: 5767 RVA: 0x00114BE8 File Offset: 0x00113BE8
		public sprᩏ ᜁ()
		{
			int num = 1;
			for (;;)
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
					switch (num)
					{
					case 0:
						this.ᜂ = this.ᜃ(this.ᜀ);
						num = 2;
						continue;
					case 2:
						goto IL_007B;
					}
					if (this.ᜂ != null)
					{
						goto IL_007D;
					}
					break;
				}
				num = 0;
			}
			IL_007B:
			IL_007D:
			return this.ᜂ;
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x00114C78 File Offset: 0x00113C78
		public long ᜀ()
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

		// Token: 0x06001689 RID: 5769 RVA: 0x00114CBC File Offset: 0x00113CBC
		internal long ᜂ()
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

		// Token: 0x0600168A RID: 5770 RVA: 0x00114D00 File Offset: 0x00113D00
		public ᜂ(long A_0, long A_1, spr\u25FF.ᜀ A_2)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜃ = A_2;
		}

		// Token: 0x04001700 RID: 5888
		private long ᜀ;

		// Token: 0x04001701 RID: 5889
		private long ᜁ;

		// Token: 0x04001702 RID: 5890
		private sprᩏ ᜂ;

		// Token: 0x04001703 RID: 5891
		private spr\u25FF.ᜀ ᜃ;
	}

	// Token: 0x020003CB RID: 971
	// (Invoke) Token: 0x0600168C RID: 5772
	internal delegate sprᩏ ᜀ(long A_0);

	// Token: 0x020003CC RID: 972
	internal class ᜃ
	{
		// Token: 0x0600168F RID: 5775 RVA: 0x00114D28 File Offset: 0x00113D28
		public spr\u25FF.ObjectType ᜃ()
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

		// Token: 0x06001690 RID: 5776 RVA: 0x00114D6C File Offset: 0x00113D6C
		public sprᨥ ᜀ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜂ = this.ᜄ.ᜀ(this.ᜁ);
					goto IL_0073;
				case 2:
					goto IL_007B;
				}
				if (true)
				{
				}
				if (this.ᜂ != null)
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
					num = 0;
					continue;
				}
				IL_0073:
				num = 2;
			}
			IL_007B:
			return this.ᜂ;
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00114DFC File Offset: 0x00113DFC
		public long ᜂ()
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AF;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
						{
							if (false)
							{
							}
							int num3 = (this.ᜁ().ᜁ().ᜈ(PdfNamedAction.b("춂", num)) as spr\u22BC).ᜀ();
							int[] array = new int[num3 * 2];
							int num4 = 0;
							num2 = 5;
							continue;
						}
						}
						break;
					case 2:
						goto IL_00AA;
					case 3:
						if (this.ᜁ() != null)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						goto IL_023E;
					case 5:
						goto IL_00AF;
					case 6:
					{
						int[] array;
						long num5;
						if (num5 * 2L >= (long)array.Length)
						{
							goto IL_009E;
						}
						this.ᜃ = (long)array[(int)(checked((IntPtr)(unchecked(num5 * 2L + 1L))))];
						long num6 = (long)(this.ᜁ().ᜁ().ᜈ(PdfNamedAction.b("얂\uec84\uf586愈ﾊ", num)) as spr\u22BC).ᜀ();
						this.ᜃ += num6;
						num2 = 9;
						continue;
					}
					case 7:
					{
						sprᨥ sprᨥ = this.ᜀ();
						sprᨥ.ᜃ(0L);
						int num3 = 0;
						num2 = 3;
						continue;
					}
					case 8:
					{
						int num3;
						int num4;
						if (num4 >= num3)
						{
							num2 = 10;
							continue;
						}
						sprᨥ sprᨥ;
						spr\u23E2 spr_u23E = sprᨥ.ᜐ();
						int[] array;
						array[num4 * 2] = (spr_u23E as spr\u22BC).ᜀ();
						spr_u23E = sprᨥ.ᜐ();
						array[num4 * 2 + 1] = (spr_u23E as spr\u22BC).ᜀ();
						num4++;
						num2 = 0;
						continue;
					}
					case 9:
						goto IL_0186;
					case 10:
					{
						long num5 = this.ᜁ().ᜀ();
						num2 = 6;
						continue;
					}
					}
					if (this.ᜃ == 0L)
					{
						num2 = 7;
						continue;
					}
					goto IL_023E;
					IL_009E:
					num2 = 2;
					continue;
					IL_00AF:
					num2 = 8;
				}
				IL_00AA:
				throw new PdfDocumentException(PdfNamedAction.b("캂\uec84\uf486愈\ue28a\ue38c\ue88e놐朗ﮔ\uf396ﲘ\ue39a\uf89c\uec9e膠쪢쮤螦좨\ud9aa캬잮\ud8b0얲킴鞶骸", num) + this.ᜁ().ᜂ());
				IL_0186:
				IL_023E:
				return this.ᜃ;
			}
			}
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00115050 File Offset: 0x00114050
		public spr\u25FF.ᜂ ᜁ()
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
			return this.ᜁ;
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00115094 File Offset: 0x00114094
		public static long ᜀ(spr\u25FF.ᜃ A_0)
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
			return A_0.ᜂ();
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x001150D8 File Offset: 0x001140D8
		public ᜃ(spr\u25FF.ObjectType A_0, long A_1, spr\u25FF.ᜂ A_2, spr\u25FF A_3)
		{
			this.ᜀ = A_0;
			this.ᜃ = A_1;
			this.ᜁ = A_2;
			this.ᜄ = A_3;
		}

		// Token: 0x04001704 RID: 5892
		private spr\u25FF.ObjectType ᜀ;

		// Token: 0x04001705 RID: 5893
		private spr\u25FF.ᜂ ᜁ;

		// Token: 0x04001706 RID: 5894
		private sprᨥ ᜂ;

		// Token: 0x04001707 RID: 5895
		private long ᜃ;

		// Token: 0x04001708 RID: 5896
		private spr\u25FF ᜄ;

		// Token: 0x04001709 RID: 5897
		public spr\u23E2 ᜅ;
	}

	// Token: 0x020003CD RID: 973
	private struct ᜁ
	{
		// Token: 0x06001695 RID: 5781 RVA: 0x00115108 File Offset: 0x00114108
		public ᜁ(int A_0, int A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00115124 File Offset: 0x00114124
		public ᜁ(int A_0)
		{
			this.ᜀ = 0;
			this.ᜁ = A_0;
		}

		// Token: 0x0400170A RID: 5898
		public int ᜀ;

		// Token: 0x0400170B RID: 5899
		public int ᜁ;
	}
}
