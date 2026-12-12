using System;
using System.IO;
using System.Text;
using System.Threading;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the base class for loaded annotation classes.
	/// </summary>
	// Token: 0x020000AC RID: 172
	public abstract class PdfAnnotationWidget : PdfAnnotation
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000613 RID: 1555 RVA: 0x000985B0 File Offset: 0x000975B0
		// (remove) Token: 0x06000614 RID: 1556 RVA: 0x00098644 File Offset: 0x00097644
		internal event PdfAnnotationWidget.ᜀ BeforeNameChanges
		{
			add
			{
				for (;;)
				{
					IL_0014:
					PdfAnnotationWidget.ᜀ ᜀ = this.ᜀ;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						PdfAnnotationWidget.ᜀ ᜀ2;
						switch (num)
						{
						case 0:
							goto IL_002D;
						case 1:
							if (ᜀ == ᜀ2)
							{
								num = 2;
								continue;
							}
							goto IL_002D;
						case 2:
							goto IL_005E;
						}
						goto IL_0014;
						IL_002D:
						ᜀ2 = ᜀ;
						PdfAnnotationWidget.ᜀ ᜀ3 = (PdfAnnotationWidget.ᜀ)Delegate.Combine(ᜀ2, value);
						ᜀ = Interlocked.CompareExchange<PdfAnnotationWidget.ᜀ>(ref this.ᜀ, ᜀ3, ᜀ2);
						num = 1;
					}
					IL_005E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0080;
					}
				}
				IL_0080:
				if (false)
				{
				}
			}
			remove
			{
				for (;;)
				{
					IL_0014:
					PdfAnnotationWidget.ᜀ ᜀ = this.ᜀ;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						PdfAnnotationWidget.ᜀ ᜀ2;
						switch (num)
						{
						case 0:
							goto IL_002D;
						case 1:
							goto IL_005E;
						case 2:
							if (ᜀ == ᜀ2)
							{
								num = 1;
								continue;
							}
							goto IL_002D;
						}
						goto IL_0014;
						IL_002D:
						ᜀ2 = ᜀ;
						PdfAnnotationWidget.ᜀ ᜀ3 = (PdfAnnotationWidget.ᜀ)Delegate.Remove(ᜀ2, value);
						ᜀ = Interlocked.CompareExchange<PdfAnnotationWidget.ᜀ>(ref this.ᜀ, ᜀ3, ᜀ2);
						num = 2;
					}
					IL_005E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0080;
					}
				}
				IL_0080:
				if (false)
				{
				}
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x000986D8 File Offset: 0x000976D8
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0009871C File Offset: 0x0009771C
		internal bool Changed
		{
			get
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
				return this.ᜂ;
			}
			set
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
				this.ᜂ = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00098760 File Offset: 0x00097760
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x000987A4 File Offset: 0x000977A4
		internal spr\u202B CrossTable
		{
			get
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
			set
			{
				int num = 15;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0042;
					case 2:
						goto IL_0038;
					case 3:
						if (this.ᜁ != value)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0042;
							}
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						return;
					case 4:
						return;
					}
					if (value == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 3;
					continue;
					IL_0042:
					this.ᜁ = value;
					num2 = 4;
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("캌ﶎﺐ\ue092\ue694쎖\uf898連\uf19c爵", num));
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0009885C File Offset: 0x0009785C
		internal PdfAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 8;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue285\ue187\ue989\uf88b\ue78dﾏﲑ\uf593\ue495\ue197", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue585慎\ue589ﾋﶍ쒏\uf391\uf693歹ﶗ", num));
			}
			base.Dictionary = A_0;
			this.ᜁ = A_1;
		}

		/// <summary>
		/// Gets and sets the Page.
		/// </summary>
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x000988B8 File Offset: 0x000978B8
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x000988FC File Offset: 0x000978FC
		public PdfPageBase PageWidget
		{
			get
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
				return this.ᜅ;
			}
			set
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Sets the name of the field.
		/// </summary>
		/// <param name="name">New name of the field.</param>
		// Token: 0x0600061C RID: 1564 RVA: 0x00098940 File Offset: 0x00097940
		public void SetText(string text)
		{
			int num = 13;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (text == string.Empty)
					{
						num2 = 5;
						continue;
					}
					num2 = 4;
					continue;
				case 1:
					new sprᡧ(text);
					base.Dictionary.ᜂ(PdfNamedAction.b("\udf8a", num), text);
					this.Changed = true;
					num2 = 2;
					continue;
				case 2:
					goto IL_00F1;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 4:
					goto IL_007B;
				case 5:
					goto IL_0119;
				case 6:
					goto IL_0071;
				}
				if (true)
				{
				}
				if (text == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 0;
				continue;
				IL_007B:
				if (!(base.Text != text))
				{
					return;
				}
				num2 = 1;
			}
			IL_0071:
			throw new ArgumentNullException(PdfNamedAction.b("ﾊ\ue88c\uf78e\ue590", num));
			IL_00F1:
			return;
			IL_0119:
			throw new ArgumentException(PdfNamedAction.b("\udf8a\ue58c\uea8e놐\ue792\uf094\uef96\ued98뮚ﺜﺞ쾠莢쮤좦\udda8讪쾬쪮醰횲\ud8b4잶춸슺", num));
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00098A6C File Offset: 0x00097A6C
		internal static spr\u23E2 ᜀ(spr\u1C3E A_0, spr\u202B A_1, string A_2)
		{
			int num = 7;
			spr\u23E2 spr_u23E;
			for (;;)
			{
				spr_u23E = null;
				spr\u1C3E spr_u1C3E = A_0;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						spr_u23E = A_1.ᜄ(spr_u1C3E.ᜈ(A_2));
						goto IL_0099;
					case 1:
						goto IL_0108;
					case 2:
						return spr_u23E;
					case 3:
						if (spr_u23E == null)
						{
							if (true)
							{
							}
							num2 = 11;
							continue;
						}
						return spr_u23E;
					case 4:
						spr_u1C3E = A_1.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("햄\ue686ﮈ\uee8a\ue38cﮎ", num))) as spr\u1C3E;
						num2 = 10;
						continue;
					case 5:
						if (spr_u1C3E.ᜆ(A_2))
						{
							num2 = 0;
							continue;
						}
						num2 = 8;
						continue;
					case 6:
						if (spr_u1C3E == null)
						{
							num2 = 2;
							continue;
						}
						num2 = 5;
						continue;
					case 7:
						goto IL_0108;
					case 8:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("햄\ue686ﮈ\uee8a\ue38cﮎ", num)))
						{
							num2 = 4;
							continue;
						}
						spr_u1C3E = null;
						num2 = 9;
						continue;
					case 9:
						goto IL_0108;
					case 10:
						goto IL_0108;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0099;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					}
					break;
					IL_0099:
					num2 = 1;
					continue;
					IL_0108:
					num2 = 3;
				}
			}
			return spr_u23E;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00098BDC File Offset: 0x00097BDC
		internal static spr\u23E2 ᜀ(spr\u1C3E A_0, spr\u202B A_1, string A_2, bool A_3)
		{
			spr\u23E2 spr_u23E;
			for (;;)
			{
				spr_u23E = null;
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						return spr_u23E;
					case 1:
						if (A_0.ᜆ(A_2))
						{
							num = 4;
							continue;
						}
						num = 2;
						continue;
					case 2:
						if (A_3)
						{
							num = 5;
							continue;
						}
						return spr_u23E;
					case 3:
						return spr_u23E;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004F;
						default:
							if (false)
							{
							}
							spr_u23E = A_1.ᜄ(A_0.ᜈ(A_2));
							num = 0;
							continue;
						}
						break;
					case 5:
						goto IL_004F;
					}
					break;
					IL_004F:
					spr_u23E = PdfAnnotationWidget.ᜀ(A_0, A_1, A_2);
					num = 3;
				}
			}
			return spr_u23E;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00098C98 File Offset: 0x00097C98
		internal spr\u1C3E ᜁ(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				spr\u1C3E spr_u1C3E;
				for (;;)
				{
					spr_u1C3E = null;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							spr_u1C3E = A_0;
							num2 = 4;
							continue;
						case 1:
							goto IL_0103;
						case 2:
							if (A_0.ᜆ(PdfNamedAction.b("Ȿ\uf480\ue182\uf184ﺆ麗\uee8a", num)))
							{
								num2 = 3;
								continue;
							}
							return spr_u1C3E;
						case 3:
						{
							spr\u2017 spr_u = this.CrossTable.ᜄ(A_0.ᜈ(PdfNamedAction.b("Ȿ\uf480\ue182\uf184ﺆ麗\uee8a", num))) as spr\u2017;
							num2 = 6;
							continue;
						}
						case 4:
							return spr_u1C3E;
						case 5:
							if (!A_0.ᜆ(PdfNamedAction.b("㑾\ue880\ue782\uf684", num)))
							{
								goto IL_0103;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F2;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
							break;
						case 6:
						{
							spr\u2017 spr_u;
							if (spr_u.ᜅ() == PdfNamedAction.b("⡾\ue880\ue782\ue284\ue286ﶈ", num))
							{
								goto IL_00F2;
							}
							return spr_u1C3E;
						}
						case 7:
						{
							spr\u2077 spr_u2 = A_1.ᜄ(A_0.ᜈ(PdfNamedAction.b("㑾\ue880\ue782\uf684", num))) as spr\u2077;
							spr\u1A7C spr_u1A7C = A_1.ᜃ(spr_u2.ᜂ(this.ᜃ));
							spr_u1C3E = A_1.ᜄ(spr_u1A7C) as spr\u1C3E;
							num2 = 1;
							continue;
						}
						}
						break;
						IL_00F2:
						num2 = 0;
						continue;
						IL_0103:
						num2 = 2;
					}
				}
				return spr_u1C3E;
			}
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00098E40 File Offset: 0x00097E40
		internal override void ApplyText(string text)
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
			this.SetText(text);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00098E84 File Offset: 0x00097E84
		internal virtual void BeginSave()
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

		// Token: 0x06000622 RID: 1570 RVA: 0x00098EC0 File Offset: 0x00097EC0
		internal void ᜀ(Stream A_0, ref int A_1)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				for (;;)
				{
					bool flag = false;
					spr\u2077 spr_u = null;
					int num2 = 27;
					for (;;)
					{
						int num3;
						bool flag2;
						string text;
						int num4;
						sprᡧ sprᡧ3;
						int num5;
						switch (num2)
						{
						case 0:
						{
							PdfAnnotationWidget pdfAnnotationWidget;
							if (pdfAnnotationWidget.ObjectID != 0)
							{
								num2 = 22;
								continue;
							}
							goto IL_015B;
						}
						case 1:
							flag2 = spr_u.ᜂ(num3) is PdfAnnotationWidget;
							goto IL_0282;
						case 2:
							return;
						case 3:
						{
							this.ObjectID = A_1;
							A_1++;
							stringBuilder = new StringBuilder();
							sprᡧ sprᡧ = new sprᡧ(text);
							sprᡧ.ᜀ(sprᡧ.ForceEncoding.ASCII);
							byte[] bytes = Encoding.GetEncoding(PdfNamedAction.b("\ue690朗ﮔ\uf396\uf698\uec9a\uee9c늞邠醢邤閦", num)).GetBytes(sprᡧ.ᜋ());
							stringBuilder.AppendFormat(PdfNamedAction.b("\uea90ꎒ\ue894랖ꦘ뮚\uf29cﶞ쮠龢馤袦ﶨ讪醬풮肰캲讴鞶隸\uf0ba풼\udbbe닀\ue3c2黄", num), this.ObjectID, sprᡧ.ᜁ(bytes));
							num4 = 0;
							num2 = 33;
							continue;
						}
						case 4:
							if (!(base.GetType().Name == PdfNamedAction.b("손\uf792\uf394\udb96\uf698漢列爵얠\ue0a2춤슦쪨삪\uefac삮즰\uf5b2\udcb4튶햸\udfba", num)))
							{
								num2 = 20;
								continue;
							}
							goto IL_0237;
						case 5:
							num2 = 1;
							continue;
						case 6:
							if (PdfAnnotationWidget.ᜀ(text))
							{
								num2 = 21;
								continue;
							}
							goto IL_0377;
						case 7:
							goto IL_0667;
						case 8:
							goto IL_02EC;
						case 9:
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 8;
								continue;
							}
							num2 = 24;
							continue;
						case 10:
							spr_u = this.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("\uda90朗\uf194\ue496", num))) as spr\u2077;
							num2 = 16;
							continue;
						case 11:
						{
							if (base.GetType().Name == PdfNamedAction.b("손\uf792\uf394\udb96\uf698漢列爵얠\uf1a2쒤쎦삨쒪\uefac\udaae얰잲\udab4\ud9b6\uf5b8튺캼쮾蟀ꫂꃄꯆ귈", num))
							{
								num2 = 38;
								continue;
							}
							sprᡧ sprᡧ2 = new sprᡧ(text);
							sprᡧ2.ᜀ(sprᡧ.ForceEncoding.ASCII);
							byte[] bytes2 = Encoding.GetEncoding(PdfNamedAction.b("\ue690朗ﮔ\uf396\uf698\uec9a\uee9c늞邠醢邤閦", num)).GetBytes(sprᡧ2.ᜋ());
							text = PdfNamedAction.b("궐", num) + sprᡧ.ᜁ(bytes2) + PdfNamedAction.b("꾐", num);
							goto IL_04D2;
						}
						case 12:
						{
							PdfAnnotationWidget pdfAnnotationWidget2;
							pdfAnnotationWidget2.ᜀ(A_0, ref A_1);
							num2 = 18;
							continue;
						}
						case 13:
							goto IL_0377;
						case 14:
							text = sprᡧ3.ᜋ();
							num2 = 41;
							continue;
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04D2;
							default:
								if (false)
								{
								}
								num5 = 0;
								num2 = 35;
								continue;
							}
							break;
						case 16:
							if (spr_u != null)
							{
								num2 = 42;
								continue;
							}
							goto IL_02EC;
						case 17:
							goto IL_02BA;
						case 18:
							goto IL_0557;
						case 19:
							flag2 = true;
							goto IL_0282;
						case 20:
							num2 = 11;
							continue;
						case 21:
							num2 = 40;
							continue;
						case 22:
						{
							PdfAnnotationWidget pdfAnnotationWidget;
							stringBuilder.AppendFormat(PdfNamedAction.b("\uea90ꎒ\ue894랖ꦘ뮚쾜뾞", num), pdfAnnotationWidget.ObjectID);
							num2 = 23;
							continue;
						}
						case 23:
							goto IL_015B;
						case 24:
							if (!flag)
							{
								num2 = 5;
								continue;
							}
							num2 = 19;
							continue;
						case 25:
						{
							if (num5 >= spr_u.ᜈ())
							{
								num2 = 3;
								continue;
							}
							PdfAnnotationWidget pdfAnnotationWidget2 = spr_u.ᜂ(num5) as PdfAnnotationWidget;
							num2 = 28;
							continue;
						}
						case 26:
							goto IL_025F;
						case 27:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("\uda90朗\uf194\ue496", num)))
							{
								num2 = 10;
								continue;
							}
							goto IL_02EC;
						case 28:
						{
							PdfAnnotationWidget pdfAnnotationWidget2;
							if (pdfAnnotationWidget2 != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_0557;
						}
						case 29:
							num2 = 0;
							continue;
						case 30:
							if (sprᡧ3 != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_0172;
						case 31:
							goto IL_0667;
						case 32:
							goto IL_0503;
						case 33:
							goto IL_0295;
						case 34:
							goto IL_0295;
						case 35:
							goto IL_0503;
						case 36:
						{
							PdfAnnotationWidget pdfAnnotationWidget;
							if (pdfAnnotationWidget != null)
							{
								num2 = 29;
								continue;
							}
							goto IL_015B;
						}
						case 37:
							if (flag)
							{
								num2 = 15;
								continue;
							}
							this.ObjectID = A_1;
							A_1++;
							num2 = 4;
							continue;
						case 38:
							goto IL_0237;
						case 39:
							goto IL_025F;
						case 40:
							if (flag)
							{
								num2 = 13;
								continue;
							}
							return;
						case 41:
							goto IL_0172;
						case 42:
							num3 = 0;
							num2 = 26;
							continue;
						case 43:
						{
							if (num4 >= spr_u.ᜈ())
							{
								num2 = 17;
								continue;
							}
							PdfAnnotationWidget pdfAnnotationWidget = spr_u.ᜂ(num4) as PdfAnnotationWidget;
							num2 = 36;
							continue;
						}
						}
						break;
						IL_015B:
						num4++;
						num2 = 34;
						continue;
						IL_0172:
						num2 = 6;
						continue;
						IL_0237:
						text = PdfNamedAction.b("뺐", num) + text;
						num2 = 7;
						continue;
						IL_025F:
						num2 = 9;
						continue;
						IL_0282:
						flag = flag2;
						num3++;
						num2 = 39;
						continue;
						IL_0295:
						num2 = 43;
						continue;
						IL_02EC:
						if (true)
						{
						}
						sprᡧ3 = PdfAnnotationWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("튐ﲒﮔ\ue396ﲘ\uf59a\ue99c\uec9e", num), true) as sprᡧ;
						text = "";
						num2 = 30;
						continue;
						IL_0377:
						num2 = 37;
						continue;
						IL_04D2:
						num2 = 31;
						continue;
						IL_0503:
						num2 = 25;
						continue;
						IL_0557:
						num5++;
						num2 = 32;
						continue;
						IL_0667:
						StringBuilder stringBuilder2 = new StringBuilder();
						sprᡧ sprᡧ4 = new sprᡧ(base.Text);
						sprᡧ4.ᜀ(sprᡧ.ForceEncoding.ASCII);
						byte[] bytes3 = Encoding.GetEncoding(PdfNamedAction.b("\ue690朗ﮔ\uf396\uf698\uec9a\uee9c늞邠醢邤閦", num)).GetBytes(sprᡧ4.ᜋ());
						stringBuilder2.AppendFormat(PdfNamedAction.b("\uea90ꎒ\ue894랖ꦘ뮚\uf29cﶞ쮠龢馤袦ﶨ讪醬풮肰캲讴鞶隸\uf8ba튼톾뗀ꛂꯄ돆뫈\uebca뛌\ufdce곐\uf3d2\uebd4\ue9d6볘뗚맜냞菠觢\uefe4", num), this.ObjectID, sprᡧ.ᜁ(bytes3), text);
						sprᡧ sprᡧ5 = new sprᡧ(stringBuilder2.ToString());
						sprᡧ5.ᜀ(sprᡧ.ForceEncoding.ASCII);
						byte[] bytes4 = Encoding.GetEncoding(PdfNamedAction.b("\ue690朗ﮔ\uf396\uf698\uec9a\uee9c늞邠醢邤閦", num)).GetBytes(sprᡧ5.ᜋ());
						A_0.Write(bytes4, 0, bytes4.Length);
						num2 = 2;
					}
				}
				IL_02BA:
				stringBuilder.Append(PdfNamedAction.b("첐궒ꮔ\uf296\uf798ﾚ\uf29cﶞ쮠ꦢ", num));
				sprᡧ sprᡧ6 = new sprᡧ(stringBuilder.ToString());
				sprᡧ6.ᜀ(sprᡧ.ForceEncoding.ASCII);
				byte[] bytes5 = Encoding.GetEncoding(PdfNamedAction.b("\ue690朗ﮔ\uf396\uf698\uec9a\uee9c늞邠醢邤閦", num)).GetBytes(sprᡧ6.ᜋ());
				A_0.Write(bytes5, 0, bytes5.Length);
				return;
			}
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000995F0 File Offset: 0x000985F0
		internal static bool ᜀ(string A_0)
		{
			for (;;)
			{
				if (true)
				{
				}
				if (A_0 != null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0037;
				}
			}
			return A_0.Length == 0;
			IL_0037:
			if (false)
			{
			}
			return true;
		}

		// Token: 0x040005EB RID: 1515
		private new PdfAnnotationWidget.ᜀ ᜀ;

		/// <summary>
		/// Represents the Form field identifier
		/// </summary>
		// Token: 0x040005EC RID: 1516
		public int ObjectID;

		// Token: 0x040005ED RID: 1517
		private new spr\u202B ᜁ;

		// Token: 0x040005EE RID: 1518
		private bool ᜂ;

		// Token: 0x040005EF RID: 1519
		private int ᜃ;

		// Token: 0x040005F0 RID: 1520
		private string ᜄ;

		// Token: 0x040005F1 RID: 1521
		private PdfPageBase ᜅ;

		// Token: 0x020000AD RID: 173
		// (Invoke) Token: 0x06000625 RID: 1573
		internal new delegate void ᜀ(string A_0);
	}
}
