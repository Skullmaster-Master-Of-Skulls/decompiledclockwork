using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf
{
	/// <summary>
	/// Defines the way the document is to be presented on the screen or in print.
	/// </summary>
	// Token: 0x02000DF6 RID: 3574
	public class PdfViewerPreferences : sprℓ
	{
		// Token: 0x06006A11 RID: 27153 RVA: 0x0055F85C File Offset: 0x0055E85C
		internal PdfViewerPreferences()
		{
			this.ᜉ = new spr\u1C3E();
			base..ctor();
		}

		// Token: 0x06006A12 RID: 27154 RVA: 0x0055F87C File Offset: 0x0055E87C
		internal PdfViewerPreferences(spr\u21D8 A_0)
		{
			int num = 12;
			this.ᜉ = new spr\u1C3E();
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue989\ued8b揄\uf18fﺑﮓ\uf195", num));
			}
			this.ᜈ = A_0;
		}

		/// <summary>
		/// A flag specifying whether to position the documents window in the center of the screen.
		/// </summary>
		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06006A13 RID: 27155 RVA: 0x0055F8C4 File Offset: 0x0055E8C4
		// (set) Token: 0x06006A14 RID: 27156 RVA: 0x0055FAF8 File Offset: 0x0055EAF8
		public bool CenterWindow
		{
			get
			{
				int num = 11;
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
							goto IL_01A5;
						case 2:
						{
							spr\u1C3E spr_u1C3E;
							this.ᜀ = bool.Parse((spr_u1C3E.ᜈ(PdfNamedAction.b("쪈\uee8a\ue38cﮎ\uf490\ue192슔ﺖ\uf798ﾚ\uf29c\ue89e", num)) as spr\u1DD5).ᜃ().ToString());
							num2 = 4;
							continue;
						}
						case 3:
							if (true)
							{
							}
							if (this.ᜉ.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) is spr\u1C3E)
							{
								num2 = 8;
								continue;
							}
							goto IL_021F;
						case 4:
							goto IL_00FB;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
							{
								if (false)
								{
								}
								spr\u1C3E spr_u1C3E;
								if (spr_u1C3E.ᜆ(PdfNamedAction.b("쪈\uee8a\ue38cﮎ\uf490\ue192슔ﺖ\uf798ﾚ\uf29c\ue89e", num)))
								{
									num2 = 2;
									continue;
								}
								goto IL_021F;
							}
							}
							break;
						case 6:
						{
							spr\u1C3E spr_u1C3E = (this.ᜉ.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) as spr\u1736).ᜅ() as spr\u1C3E;
							num2 = 5;
							continue;
						}
						case 7:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) is spr\u1736)
							{
								num2 = 6;
								continue;
							}
							num2 = 3;
							continue;
						case 8:
						{
							spr\u1C3E spr_u1C3E2 = this.ᜉ.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) as spr\u1C3E;
							this.ᜀ = bool.Parse((spr_u1C3E2.ᜈ(PdfNamedAction.b("쪈\uee8a\ue38cﮎ\uf490\ue192슔ﺖ\uf798ﾚ\uf29c\ue89e", num)) as spr\u1DD5).ᜃ().ToString());
							num2 = 1;
							continue;
						}
						case 9:
							this.ᜉ = this.ᜈ;
							num2 = 7;
							continue;
						}
						if (this.ᜈ.ᜊ() == null)
						{
							break;
						}
						num2 = 9;
					}
					IL_00FB:
					IL_01A5:
					IL_021F:
					return this.ᜀ;
				}
				}
			}
			set
			{
				int num = 12;
				for (;;)
				{
					this.ᜀ = value;
					this.ᜉ = this.ᜈ;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("\udc89\ue58b\ueb8d\ue78f\uf791\ue693욕\uea97ﾙ瀞ﮝ튟잡쪣얥춧\ud9a9", num)) is spr\u1C3E)
							{
								num2 = 1;
								continue;
							}
							return;
						case 1:
							goto IL_00A1;
						case 2:
							return;
						case 3:
							if (!(this.ᜉ.ᜈ(PdfNamedAction.b("\udc89\ue58b\ueb8d\ue78f\uf791\ue693욕\uea97ﾙ瀞ﮝ튟잡쪣얥춧\ud9a9", num)) is spr\u1736))
							{
								num2 = 0;
								continue;
							}
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A1;
							default:
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						case 4:
							goto IL_009C;
						}
						break;
						IL_00A1:
						spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("\udc89\ue58b\ueb8d\ue78f\uf791\ue693욕\uea97ﾙ瀞ﮝ튟잡쪣얥춧\ud9a9", num)) as spr\u1C3E;
						spr_u1C3E.ᜀ(PdfNamedAction.b("즉\ue98b\ue08d\ue48f\uf791\ue693솕\uf197\uf499\uf89b\uf19d힟", num), this.ᜀ);
						num2 = 2;
					}
				}
				IL_009C:
				spr\u1C3E spr_u1C3E2 = (this.ᜉ.ᜈ(PdfNamedAction.b("\udc89\ue58b\ueb8d\ue78f\uf791\ue693욕\uea97ﾙ瀞ﮝ튟잡쪣얥춧\ud9a9", num)) as spr\u1736).ᜅ() as spr\u1C3E;
				spr_u1C3E2.ᜀ(PdfNamedAction.b("즉\ue98b\ue08d\ue48f\uf791\ue693솕\uf197\uf499\uf89b\uf19d힟", num), this.ᜀ);
			}
		}

		/// <summary>
		/// A flag specifying whether the windows title bar should display the document title taken 
		/// from the Title entry of the document information dictionary. If false, the title bar 
		/// should instead display the name of the Pdf file containing the document.
		/// </summary>
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06006A15 RID: 27157 RVA: 0x0055FC68 File Offset: 0x0055EC68
		// (set) Token: 0x06006A16 RID: 27158 RVA: 0x0055FEA0 File Offset: 0x0055EEA0
		public bool DisplayTitle
		{
			get
			{
				int num = 14;
				switch (0)
				{
				default:
				{
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E = (this.ᜉ.ᜈ(PdfNamedAction.b("\uda8b\ue78d\uf58f\ue591\uf193\ue495좗\ue899鍊\uf89d얟킡솣좥쮧쾩\udfab", num)) as spr\u1736).ᜅ() as spr\u1C3E;
							num2 = 9;
							continue;
						}
						case 1:
						{
							spr\u1C3E spr_u1C3E;
							this.ᜁ = bool.Parse((spr_u1C3E.ᜈ(PdfNamedAction.b("좋\ue78d\ue38f\ue291\uf893\uf795\ue197\ude99\uf39bﶝ\uf49f쮡킣쪥춧", num)) as spr\u1DD5).ᜃ().ToString());
							num2 = 2;
							continue;
						}
						case 2:
							goto IL_00F3;
						case 3:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("\uda8b\ue78d\uf58f\ue591\uf193\ue495좗\ue899鍊\uf89d얟킡솣좥쮧쾩\udfab", num)) is spr\u1736)
							{
								num2 = 0;
								continue;
							}
							num2 = 5;
							continue;
						case 4:
							goto IL_019D;
						case 5:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("\uda8b\ue78d\uf58f\ue591\uf193\ue495좗\ue899鍊\uf89d얟킡솣좥쮧쾩\udfab", num)) is spr\u1C3E)
							{
								num2 = 8;
								continue;
							}
							goto IL_0222;
						case 7:
							this.ᜉ = this.ᜈ;
							num2 = 3;
							continue;
						case 8:
						{
							spr\u1C3E spr_u1C3E2 = this.ᜉ.ᜈ(PdfNamedAction.b("\uda8b\ue78d\uf58f\ue591\uf193\ue495좗\ue899鍊\uf89d얟킡솣좥쮧쾩\udfab", num)) as spr\u1C3E;
							this.ᜁ = bool.Parse((spr_u1C3E2.ᜈ(PdfNamedAction.b("좋\ue78d\ue38f\ue291\uf893\uf795\ue197\ude99\uf39bﶝ\uf49f쮡킣쪥춧", num)) as spr\u1DD5).ᜃ().ToString());
							num2 = 4;
							continue;
						}
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
							{
								if (true)
								{
								}
								if (false)
								{
								}
								spr\u1C3E spr_u1C3E;
								if (spr_u1C3E.ᜆ(PdfNamedAction.b("좋\ue78d\ue38f\ue291\uf893\uf795\ue197\ude99\uf39bﶝ\uf49f쮡킣쪥춧", num)))
								{
									num2 = 1;
									continue;
								}
								goto IL_0222;
							}
							}
							break;
						}
						if (this.ᜈ.ᜊ() == null)
						{
							break;
						}
						num2 = 7;
					}
					IL_00F3:
					IL_019D:
					IL_0222:
					return this.ᜁ;
				}
				}
			}
			set
			{
				int num = 19;
				for (;;)
				{
					this.ᜁ = value;
					this.ᜉ = this.ᜈ;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00B1;
						case 1:
						{
							spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("자朗\uf094\ue096ﲘ\ue99a출\ued9e쒠얢삤햦첨얪캬쪮슰", num)) as spr\u1C3E;
							spr_u1C3E.ᜀ(PdfNamedAction.b("햐朗\ue694\ue796\uf598漢\ue49c\udb9e캠삢\uf1a4캦\udda8잪좬", num), this.ᜁ);
							num2 = 0;
							continue;
						}
						case 2:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("자朗\uf094\ue096ﲘ\ue99a출\ued9e쒠얢삤햦첨얪캬쪮슰", num)) is spr\u1736)
							{
								num2 = 4;
								continue;
							}
							num2 = 3;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011F;
							}
							if (false)
							{
							}
							if (this.ᜉ.ᜈ(PdfNamedAction.b("자朗\uf094\ue096ﲘ\ue99a출\ued9e쒠얢삤햦첨얪캬쪮슰", num)) is spr\u1C3E)
							{
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							return;
						case 4:
							goto IL_0068;
						}
						break;
					}
				}
				IL_0068:
				goto IL_011F;
				IL_00B1:
				return;
				IL_011F:
				spr\u1C3E spr_u1C3E2 = (this.ᜉ.ᜈ(PdfNamedAction.b("자朗\uf094\ue096ﲘ\ue99a출\ued9e쒠얢삤햦첨얪캬쪮슰", num)) as spr\u1736).ᜅ() as spr\u1C3E;
				spr_u1C3E2.ᜀ(PdfNamedAction.b("햐朗\ue694\ue796\uf598漢\ue49c\udb9e캠삢\uf1a4캦\udda8잪좬", num), this.ᜁ);
			}
		}

		/// <summary>
		/// A flag specifying whether to resize the documents window to fit the size of the first 
		/// displayed page.
		/// </summary>
		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06006A17 RID: 27159 RVA: 0x00560010 File Offset: 0x0055F010
		// (set) Token: 0x06006A18 RID: 27160 RVA: 0x00560248 File Offset: 0x0055F248
		public bool FitWindow
		{
			get
			{
				int num = 18;
				switch (0)
				{
				default:
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (!(this.ᜉ.ᜈ(PdfNamedAction.b("욏ﮑ\uf193\ue195ﶗ\ue899첛\uec9d얟쒡솣풥춧쒩쾫쮭쎯", num)) is spr\u1C3E))
							{
								goto IL_0225;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B6;
							default:
								if (false)
								{
								}
								num2 = 8;
								continue;
							}
							break;
						case 1:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("욏ﮑ\uf193\ue195ﶗ\ue899첛\uec9d얟쒡솣풥춧쒩쾫쮭쎯", num)) is spr\u1736)
							{
								num2 = 9;
								continue;
							}
							num2 = 0;
							continue;
						case 3:
							this.ᜉ = this.ᜈ;
							num2 = 1;
							continue;
						case 4:
						{
							spr\u1C3E spr_u1C3E;
							this.ᜂ = bool.Parse((spr_u1C3E.ᜈ(PdfNamedAction.b("횏ﮑ\ue093솕\uf197\uf499\uf89b\uf19d힟", num)) as spr\u1DD5).ᜃ().ToString());
							num2 = 6;
							continue;
						}
						case 5:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("횏ﮑ\ue093솕\uf197\uf499\uf89b\uf19d힟", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_0225;
						}
						case 6:
							goto IL_010F;
						case 7:
							goto IL_01C2;
						case 8:
						{
							spr\u1C3E spr_u1C3E2 = this.ᜉ.ᜈ(PdfNamedAction.b("욏ﮑ\uf193\ue195ﶗ\ue899첛\uec9d얟쒡솣풥춧쒩쾫쮭쎯", num)) as spr\u1C3E;
							this.ᜂ = bool.Parse((spr_u1C3E2.ᜈ(PdfNamedAction.b("횏ﮑ\ue093솕\uf197\uf499\uf89b\uf19d힟", num)) as spr\u1DD5).ᜃ().ToString());
							goto IL_01B6;
						}
						case 9:
						{
							if (true)
							{
							}
							spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("욏ﮑ\uf193\ue195ﶗ\ue899첛\uec9d얟쒡솣풥춧쒩쾫쮭쎯", num)) as spr\u1736;
							spr\u1C3E spr_u1C3E = spr_u.ᜅ() as spr\u1C3E;
							num2 = 5;
							continue;
						}
						}
						if (this.ᜈ.ᜊ() != null)
						{
							num2 = 3;
							continue;
						}
						break;
						IL_01B6:
						num2 = 7;
					}
					IL_010F:
					IL_01C2:
					IL_0225:
					return this.ᜂ;
				}
				}
			}
			set
			{
				int num = 9;
				for (;;)
				{
					this.ᜂ = value;
					this.ᜉ = this.ᜈ;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("톆\ue088\uee8a戴\uea8e\ue390쎒\ue794\uf296ﾘﺚ\uef9c爵쾠삢삤풦", num)) as spr\u1C3E;
							spr_u1C3E.ᜀ(PdfNamedAction.b("솆\ue088ﾊ\uda8c\ue68eﾐ\uf792杖\ue096", num), this.ᜂ);
							num2 = 3;
							continue;
						}
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011F;
							default:
								if (false)
								{
								}
								if (this.ᜉ.ᜈ(PdfNamedAction.b("톆\ue088\uee8a戴\uea8e\ue390쎒\ue794\uf296ﾘﺚ\uef9c爵쾠삢삤풦", num)) is spr\u1C3E)
								{
									num2 = 0;
									continue;
								}
								return;
							}
							break;
						case 2:
							goto IL_0070;
						case 3:
							goto IL_00B9;
						case 4:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("톆\ue088\uee8a戴\uea8e\ue390쎒\ue794\uf296ﾘﺚ\uef9c爵쾠삢삤풦", num)) is spr\u1736)
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							num2 = 1;
							continue;
						}
						break;
					}
				}
				IL_0070:
				goto IL_011F;
				IL_00B9:
				return;
				IL_011F:
				spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("톆\ue088\uee8a戴\uea8e\ue390쎒\ue794\uf296ﾘﺚ\uef9c爵쾠삢삤풦", num)) as spr\u1736;
				spr\u1C3E spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
				spr_u1C3E2.ᜀ(PdfNamedAction.b("솆\ue088ﾊ\uda8c\ue68eﾐ\uf792杖\ue096", num), this.ᜂ);
			}
		}

		/// <summary>
		/// A flag specifying whether to hide the viewer applications menu bar when the 
		/// document is active.
		/// </summary>
		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06006A19 RID: 27161 RVA: 0x005603BC File Offset: 0x0055F3BC
		// (set) Token: 0x06006A1A RID: 27162 RVA: 0x005605F4 File Offset: 0x0055F5F4
		public bool HideMenubar
		{
			get
			{
				int num = 2;
				switch (0)
				{
				default:
				{
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("홿\ueb81\ue183\uf185\ued87\uf889\udc8bﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ펟", num)) is spr\u1736)
							{
								num2 = 6;
								continue;
							}
							num2 = 5;
							continue;
						case 1:
							goto IL_0117;
						case 2:
							this.ᜉ = this.ᜈ;
							num2 = 0;
							continue;
						case 3:
						{
							spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("홿\ueb81\ue183\uf185\ued87\uf889\udc8bﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ펟", num)) as spr\u1C3E;
							this.ᜃ = bool.Parse((spr_u1C3E.ᜈ(PdfNamedAction.b("졿\ueb81\ue083\ue385얇\uef89\ue28bﮍ\uf28f\uf391\ue693", num)) as spr\u1DD5).ᜃ().ToString());
							goto IL_01B6;
						}
						case 4:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("졿\ueb81\ue083\ue385얇\uef89\ue28bﮍ\uf28f\uf391\ue693", num)))
							{
								num2 = 9;
								continue;
							}
							goto IL_0225;
						}
						case 5:
							if (true)
							{
							}
							if (!(this.ᜉ.ᜈ(PdfNamedAction.b("홿\ueb81\ue183\uf185\ued87\uf889\udc8bﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ펟", num)) is spr\u1C3E))
							{
								goto IL_0225;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B6;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 6:
						{
							spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("홿\ueb81\ue183\uf185\ued87\uf889\udc8bﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ펟", num)) as spr\u1736;
							spr\u1C3E spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
							num2 = 4;
							continue;
						}
						case 8:
							goto IL_01C2;
						case 9:
						{
							spr\u1C3E spr_u1C3E2;
							this.ᜃ = bool.Parse((spr_u1C3E2.ᜈ(PdfNamedAction.b("졿\ueb81\ue083\ue385얇\uef89\ue28bﮍ\uf28f\uf391\ue693", num)) as spr\u1DD5).ᜃ().ToString());
							num2 = 1;
							continue;
						}
						}
						if (this.ᜈ.ᜊ() != null)
						{
							num2 = 2;
							continue;
						}
						break;
						IL_01B6:
						num2 = 8;
					}
					IL_0117:
					IL_01C2:
					IL_0225:
					return this.ᜃ;
				}
				}
			}
			set
			{
				int num = 4;
				for (;;)
				{
					this.ᜃ = value;
					this.ᜉ = this.ᜈ;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0068;
						case 1:
						{
							spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("풁\ued83\ue385ﾇ\uef89ﺋ\ude8d\ue28f\uf791\uf293\uf395\uea97ﾙ\uf29bﶝ얟톡", num)) as spr\u1C3E;
							spr_u1C3E.ᜀ(PdfNamedAction.b("쪁\ued83\ue285\ued87잉\ue98b\ue08d\ue58f\uf091\uf593\ue495", num), this.ᜃ);
							num2 = 3;
							continue;
						}
						case 2:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("풁\ued83\ue385ﾇ\uef89ﺋ\ude8d\ue28f\uf791\uf293\uf395\uea97ﾙ\uf29bﶝ얟톡", num)) is spr\u1736)
							{
								num2 = 0;
								continue;
							}
							num2 = 4;
							continue;
						case 3:
							goto IL_00B1;
						case 4:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011F;
							default:
								if (false)
								{
								}
								if (this.ᜉ.ᜈ(PdfNamedAction.b("풁\ued83\ue385ﾇ\uef89ﺋ\ude8d\ue28f\uf791\uf293\uf395\uea97ﾙ\uf29bﶝ얟톡", num)) is spr\u1C3E)
								{
									num2 = 1;
									continue;
								}
								return;
							}
							break;
						}
						break;
					}
				}
				IL_0068:
				goto IL_011F;
				IL_00B1:
				return;
				IL_011F:
				spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("풁\ued83\ue385ﾇ\uef89ﺋ\ude8d\ue28f\uf791\uf293\uf395\uea97ﾙ\uf29bﶝ얟톡", num)) as spr\u1736;
				spr\u1C3E spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
				spr_u1C3E2.ᜀ(PdfNamedAction.b("쪁\ued83\ue285\ued87잉\ue98b\ue08d\ue58f\uf091\uf593\ue495", num), this.ᜃ);
			}
		}

		/// <summary>
		/// A flag specifying whether to hide the viewer applications tool bars when the document is active.
		/// </summary>
		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06006A1B RID: 27163 RVA: 0x00560768 File Offset: 0x0055F768
		// (set) Token: 0x06006A1C RID: 27164 RVA: 0x005609A0 File Offset: 0x0055F9A0
		public bool HideToolbar
		{
			get
			{
				int num = 2;
				switch (0)
				{
				default:
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("홿\ueb81\ue183\uf185\ued87\uf889\udc8bﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ펟", num)) is spr\u1736)
							{
								num2 = 8;
								continue;
							}
							if (true)
							{
							}
							num2 = 3;
							continue;
						case 2:
						{
							spr\u1C3E spr_u1C3E;
							this.ᜄ = bool.Parse((spr_u1C3E.ᜈ(PdfNamedAction.b("졿\ueb81\ue083\ue385\udc87\ue589\ue38b\ue28d\uf28f\uf391\ue693", num)) as spr\u1DD5).ᜃ().ToString());
							num2 = 6;
							continue;
						}
						case 3:
							if (!(this.ᜉ.ᜈ(PdfNamedAction.b("홿\ueb81\ue183\uf185\ued87\uf889\udc8bﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ펟", num)) is spr\u1C3E))
							{
								goto IL_0225;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B6;
							default:
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						case 4:
						{
							spr\u1C3E spr_u1C3E2 = this.ᜉ.ᜈ(PdfNamedAction.b("홿\ueb81\ue183\uf185\ued87\uf889\udc8bﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ펟", num)) as spr\u1C3E;
							this.ᜄ = bool.Parse((spr_u1C3E2.ᜈ(PdfNamedAction.b("졿\ueb81\ue083\ue385\udc87\ue589\ue38b\ue28d\uf28f\uf391\ue693", num)) as spr\u1DD5).ᜃ().ToString());
							goto IL_01B6;
						}
						case 5:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("졿\ueb81\ue083\ue385\udc87\ue589\ue38b\ue28d\uf28f\uf391\ue693", num)))
							{
								num2 = 2;
								continue;
							}
							goto IL_0225;
						}
						case 6:
							goto IL_0117;
						case 7:
							this.ᜉ = this.ᜈ;
							num2 = 0;
							continue;
						case 8:
						{
							spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("홿\ueb81\ue183\uf185\ued87\uf889\udc8bﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ펟", num)) as spr\u1736;
							spr\u1C3E spr_u1C3E = spr_u.ᜅ() as spr\u1C3E;
							num2 = 5;
							continue;
						}
						case 9:
							goto IL_01C2;
						}
						if (this.ᜈ.ᜊ() != null)
						{
							num2 = 7;
							continue;
						}
						break;
						IL_01B6:
						num2 = 9;
					}
					IL_0117:
					IL_01C2:
					IL_0225:
					return this.ᜄ;
				}
				}
			}
			set
			{
				int num = 6;
				for (;;)
				{
					this.ᜄ = value;
					this.ᜉ = this.ᜈ;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("튃\uef85\ued87ﶉ\ue98bﲍ삏\ue091\uf193\uf095ﶗ\ue899鍊\uf09d쎟잡힣", num)) as spr\u1C3E;
							spr_u1C3E.ᜀ(PdfNamedAction.b("첃\uef85\uec87\uef89\ud88b\ue18dﾏﺑ\uf693\uf795\uea97", num), this.ᜄ);
							num2 = 4;
							continue;
						}
						case 1:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("튃\uef85\ued87ﶉ\ue98bﲍ삏\ue091\uf193\uf095ﶗ\ue899鍊\uf09d쎟잡힣", num)) is spr\u1736)
							{
								num2 = 3;
								continue;
							}
							num2 = 2;
							continue;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011F;
							}
							if (false)
							{
							}
							if (this.ᜉ.ᜈ(PdfNamedAction.b("튃\uef85\ued87ﶉ\ue98bﲍ삏\ue091\uf193\uf095ﶗ\ue899鍊\uf09d쎟잡힣", num)) is spr\u1C3E)
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							return;
						case 3:
							goto IL_0068;
						case 4:
							goto IL_00B1;
						}
						break;
					}
				}
				IL_0068:
				goto IL_011F;
				IL_00B1:
				return;
				IL_011F:
				spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("튃\uef85\ued87ﶉ\ue98bﲍ삏\ue091\uf193\uf095ﶗ\ue899鍊\uf09d쎟잡힣", num)) as spr\u1736;
				spr\u1C3E spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
				spr_u1C3E2.ᜀ(PdfNamedAction.b("첃\uef85\uec87\uef89\ud88b\ue18dﾏﺑ\uf693\uf795\uea97", num), this.ᜄ);
			}
		}

		/// <summary>
		/// A flag specifying whether to hide user interface elements in the documents window 
		/// (such as scroll bars and navigation controls), leaving only the documents contents displayed.
		/// </summary>
		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06006A1D RID: 27165 RVA: 0x00560B14 File Offset: 0x0055FB14
		// (set) Token: 0x06006A1E RID: 27166 RVA: 0x00560D4C File Offset: 0x0055FD4C
		public bool HideWindowUI
		{
			get
			{
				int num = 8;
				switch (0)
				{
				default:
				{
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E;
							this.ᜅ = bool.Parse((spr_u1C3E.ᜈ(PdfNamedAction.b("캅\ue187\uee89\ue98b\ud98d憐ﲑ\uf093秊\uef97쾙햛", num)) as spr\u1DD5).ᜃ().ToString());
							num2 = 8;
							continue;
						}
						case 1:
							this.ᜉ = this.ᜈ;
							num2 = 4;
							continue;
						case 2:
						{
							spr\u1C3E spr_u1C3E2 = this.ᜉ.ᜈ(PdfNamedAction.b("킅\ue187\uef89ﮋ\ueb8d\ue28f슑\ue693\uf395ﺗﾙ\uee9bﮝ캟송솣향", num)) as spr\u1C3E;
							this.ᜅ = bool.Parse((spr_u1C3E2.ᜈ(PdfNamedAction.b("캅\ue187\uee89\ue98b\ud98d憐ﲑ\uf093秊\uef97쾙햛", num)) as spr\u1DD5).ᜃ().ToString());
							goto IL_01B6;
						}
						case 3:
						{
							spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("킅\ue187\uef89ﮋ\ueb8d\ue28f슑\ue693\uf395ﺗﾙ\uee9bﮝ캟송솣향", num)) as spr\u1736;
							spr\u1C3E spr_u1C3E = spr_u.ᜅ() as spr\u1C3E;
							num2 = 9;
							continue;
						}
						case 4:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("킅\ue187\uef89ﮋ\ueb8d\ue28f슑\ue693\uf395ﺗﾙ\uee9bﮝ캟송솣향", num)) is spr\u1736)
							{
								num2 = 3;
								continue;
							}
							num2 = 5;
							continue;
						case 5:
							if (!(this.ᜉ.ᜈ(PdfNamedAction.b("킅\ue187\uef89ﮋ\ueb8d\ue28f슑\ue693\uf395ﺗﾙ\uee9bﮝ캟송솣향", num)) is spr\u1C3E))
							{
								goto IL_0225;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B6;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 6:
							if (true)
							{
							}
							break;
						case 7:
							goto IL_01C2;
						case 8:
							goto IL_0117;
						case 9:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("캅\ue187\uee89\ue98b\ud98d憐ﲑ\uf093秊\uef97쾙햛", num)))
							{
								num2 = 0;
								continue;
							}
							goto IL_0225;
						}
						}
						if (this.ᜈ.ᜊ() != null)
						{
							num2 = 1;
							continue;
						}
						break;
						IL_01B6:
						num2 = 7;
					}
					IL_0117:
					IL_01C2:
					IL_0225:
					return this.ᜅ;
				}
				}
			}
			set
			{
				int num = 7;
				for (;;)
				{
					this.ᜅ = value;
					this.ᜉ = this.ᜈ;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("펄\uee86\uec88ﲊ\ue88cﶎ손\ue192\uf094\uf196ﲘ\ue99a\uf89c\uf19e슠욢횤", num)) is spr\u1736)
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							num2 = 4;
							continue;
						case 1:
							goto IL_00B9;
						case 2:
							goto IL_0070;
						case 3:
						{
							spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("펄\uee86\uec88ﲊ\ue88cﶎ손\ue192\uf094\uf196ﲘ\ue99a\uf89c\uf19e슠욢횤", num)) as spr\u1C3E;
							spr_u1C3E.ᜀ(PdfNamedAction.b("춄\uee86\ued88\uee8a\uda8c\ue68eﾐ\uf792杖\ue096처튚", num), this.ᜅ);
							num2 = 1;
							continue;
						}
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011F;
							default:
								if (false)
								{
								}
								if (this.ᜉ.ᜈ(PdfNamedAction.b("펄\uee86\uec88ﲊ\ue88cﶎ손\ue192\uf094\uf196ﲘ\ue99a\uf89c\uf19e슠욢횤", num)) is spr\u1C3E)
								{
									num2 = 3;
									continue;
								}
								return;
							}
							break;
						}
						break;
					}
				}
				IL_0070:
				goto IL_011F;
				IL_00B9:
				return;
				IL_011F:
				spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("펄\uee86\uec88ﲊ\ue88cﶎ손\ue192\uf094\uf196ﲘ\ue99a\uf89c\uf19e슠욢횤", num)) as spr\u1736;
				spr\u1C3E spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
				spr_u1C3E2.ᜀ(PdfNamedAction.b("춄\uee86\ued88\uee8a\uda8c\ue68eﾐ\uf792杖\ue096처튚", num), this.ᜅ);
			}
		}

		/// <summary>
		/// A name object specifying how the document should be displayed when opened.
		/// </summary>
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06006A1F RID: 27167 RVA: 0x00560EC0 File Offset: 0x0055FEC0
		// (set) Token: 0x06006A20 RID: 27168 RVA: 0x00560FD8 File Offset: 0x0055FFD8
		public PdfPageMode PageMode
		{
			get
			{
				int num = 13;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜉ = this.ᜈ;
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
						break;
					case 1:
						goto IL_00A4;
					case 2:
						if (this.ᜉ.ᜈ(PdfNamedAction.b("\udb8a\uec8c\ue88e\uf490\ude92杖\uf396ﲘ", num)) != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0104;
					case 3:
					{
						spr\u2017 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("\udb8a\uec8c\ue88e\uf490\ude92杖\uf396ﲘ", num)) as spr\u2017;
						this.ᜆ = (PdfPageMode)Enum.Parse(typeof(PdfPageMode), spr_u.ᜅ(), true);
						num2 = 1;
						continue;
					}
					}
					if (this.ᜈ.ᜊ() == null)
					{
						break;
					}
					if (true)
					{
					}
					num2 = 0;
				}
				IL_00A4:
				IL_0104:
				return this.ᜆ;
			}
			set
			{
				int num = 5;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜆ = value;
				spr\u1C3E.ᜀ(this.ᜈ, PdfNamedAction.b("펂\ue484\ue086\uec88욊\ue28c\ueb8e\uf490", num), this.ᜆ.ToString());
			}
		}

		/// <summary>
		/// A name object specifying the page layout to be used when the document is opened.
		/// </summary>
		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06006A21 RID: 27169 RVA: 0x0056104C File Offset: 0x0056004C
		// (set) Token: 0x06006A22 RID: 27170 RVA: 0x00561168 File Offset: 0x00560168
		public PdfPageLayout PageLayout
		{
			get
			{
				int num = 15;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜉ = this.ᜈ;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 1:
						goto IL_00A7;
					case 2:
						this.ᜇ = (PdfPageLayout)Enum.Parse(typeof(PdfPageLayout), (this.ᜉ.ᜈ(PdfNamedAction.b("\udd8c\uee8e\uf690\uf692\ud994\uf696\ue098\uf49a\ue89c\ueb9e", num)) as spr\u2017).ᜅ().ToString(), true);
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 3:
						if (this.ᜉ.ᜆ(PdfNamedAction.b("\udd8c\uee8e\uf690\uf692\ud994\uf696\ue098\uf49a\ue89c\ueb9e", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_0107;
					}
					if (this.ᜈ.ᜊ() == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_00A7:
				IL_0107:
				return this.ᜇ;
			}
			set
			{
				int num = 19;
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
				spr\u1C3E.ᜀ(this.ᜈ, PdfNamedAction.b("손\uf292\uf294\uf296햘漢\ue49c\uf09e풠힢", num), this.ᜇ.ToString());
			}
		}

		/// <summary>
		/// Gets or Set the page scaling option to be selected 
		/// when a print dialog is displayed for this document.
		/// </summary>
		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06006A23 RID: 27171 RVA: 0x005611DC File Offset: 0x005601DC
		// (set) Token: 0x06006A24 RID: 27172 RVA: 0x00561414 File Offset: 0x00560414
		public PrintScalingMode PrintScaling
		{
			get
			{
				int num = 13;
				int num2 = 4;
				for (;;)
				{
					spr\u1C3E spr_u1C3E2;
					switch (num2)
					{
					case 0:
						goto IL_0220;
					case 1:
						goto IL_01BC;
					case 2:
					{
						spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("\udd8a\ue48c\uea8e\ue690\uf692\ue794잖\ueb98ﺚﮜ爵펠욢쮤쒦첨\ud8aa", num)) as spr\u1C3E;
						this.ᜊ = (PrintScalingMode)Enum.Parse(typeof(PrintScalingMode), (spr_u1C3E.ᜈ(PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792요\uf496\uf898\uf79a\uf49c\uf19e욠", num)) as spr\u2017).ᜅ().ToString(), true);
						num2 = 1;
						continue;
					}
					case 3:
					{
						if (true)
						{
						}
						spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("\udd8a\ue48c\uea8e\ue690\uf692\ue794잖\ueb98ﺚﮜ爵펠욢쮤쒦첨\ud8aa", num)) as spr\u1736;
						spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
						num2 = 8;
						continue;
					}
					case 5:
						if (this.ᜉ.ᜈ(PdfNamedAction.b("\udd8a\ue48c\uea8e\ue690\uf692\ue794잖\ueb98ﺚﮜ爵펠욢쮤쒦첨\ud8aa", num)) is spr\u1736)
						{
							num2 = 3;
							continue;
						}
						num2 = 9;
						continue;
					case 6:
						this.ᜉ = this.ᜈ;
						num2 = 5;
						continue;
					case 7:
						goto IL_0108;
					case 8:
						if (spr_u1C3E2.ᜆ(PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792요\uf496\uf898\uf79a\uf49c\uf19e욠", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_0225;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0220;
						default:
							if (false)
							{
							}
							if (this.ᜉ.ᜈ(PdfNamedAction.b("\udd8a\ue48c\uea8e\ue690\uf692\ue794잖\ueb98ﺚﮜ爵펠욢쮤쒦첨\ud8aa", num)) is spr\u1C3E)
							{
								num2 = 2;
								continue;
							}
							goto IL_0225;
						}
						break;
					}
					if (this.ᜈ.ᜊ() != null)
					{
						num2 = 6;
						continue;
					}
					break;
					IL_0220:
					this.ᜊ = (PrintScalingMode)Enum.Parse(typeof(PrintScalingMode), (spr_u1C3E2.ᜈ(PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792요\uf496\uf898\uf79a\uf49c\uf19e욠", num)) as spr\u2017).ᜅ().ToString(), true);
					num2 = 7;
				}
				IL_0108:
				IL_01BC:
				IL_0225:
				return this.ᜊ;
			}
			set
			{
				int num = 11;
				for (;;)
				{
					this.ᜊ = value;
					this.ᜉ = this.ᜈ;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00C3;
						case 1:
							if (this.ᜉ.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) is spr\u1736)
							{
								num2 = 4;
								continue;
							}
							num2 = 3;
							continue;
						case 2:
						{
							spr\u1C3E spr_u1C3E = this.ᜉ.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) as spr\u1C3E;
							spr_u1C3E.ᜀ(PdfNamedAction.b("\ud988力\ue48c\ue18e\ue590삒\uf694\uf696\uf598\uf29a\uf39c\uf89e", num), this.ᜊ.ToString());
							num2 = 0;
							continue;
						}
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0129;
							default:
								if (false)
								{
								}
								if (this.ᜉ.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) is spr\u1C3E)
								{
									num2 = 2;
									continue;
								}
								return;
							}
							break;
						case 4:
							goto IL_0068;
						}
						break;
					}
				}
				IL_0068:
				if (true)
				{
				}
				goto IL_0129;
				IL_00C3:
				return;
				IL_0129:
				spr\u1736 spr_u = this.ᜉ.ᜈ(PdfNamedAction.b("\udf88\ue28a\ue88c\uf88e\uf490\ue192얔\ue596ﲘﶚ\uf89c\ued9e쒠춢욤슦\udaa8", num)) as spr\u1736;
				spr\u1C3E spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
				spr_u1C3E2.ᜀ(PdfNamedAction.b("\ud988力\ue48c\ue18e\ue590삒\uf694\uf696\uf598\uf29a\uf39c\uf89e", num), this.ᜊ.ToString());
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06006A25 RID: 27173 RVA: 0x0056159C File Offset: 0x0056059C
		spr\u23E2 sprℓ.Element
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
				return this.ᜉ;
			}
		}

		// Token: 0x04005449 RID: 21577
		private bool ᜀ;

		// Token: 0x0400544A RID: 21578
		private bool ᜁ;

		// Token: 0x0400544B RID: 21579
		private bool ᜂ;

		// Token: 0x0400544C RID: 21580
		private bool ᜃ;

		// Token: 0x0400544D RID: 21581
		private bool \u2609\u0080ª\u00AC;

		// Token: 0x0400544E RID: 21582
		private bool ᜄ;

		// Token: 0x0400544F RID: 21583
		private int[] \u25D8\u008F\u00A1\u007F;

		// Token: 0x04005450 RID: 21584
		private int \u25D9\u0085\u00A2\u009C;

		// Token: 0x04005451 RID: 21585
		private float[] \u25D9\u00AB\u008F\u0082;

		// Token: 0x04005452 RID: 21586
		private bool ᜅ;

		// Token: 0x04005453 RID: 21587
		private PdfPageMode ᜆ;

		// Token: 0x04005454 RID: 21588
		private float \u25D9\u0091\u008F\u00AC;

		// Token: 0x04005455 RID: 21589
		private PdfPageLayout ᜇ;

		// Token: 0x04005456 RID: 21590
		private spr\u21D8 ᜈ;

		// Token: 0x04005457 RID: 21591
		private spr\u1C3E ᜉ;

		// Token: 0x04005458 RID: 21592
		private PrintScalingMode ᜊ;
	}
}
