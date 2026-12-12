using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Bookmarks
{
	/// <summary>
	/// This class plays two roles: it's a base class for all bookmarks
	/// and it's a root of a bookmarks tree.
	/// </summary>
	// Token: 0x0200001D RID: 29
	public class PdfBookmarkCollection : sprℓ, IEnumerable
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00047170 File Offset: 0x00046170
		internal PdfBookmarkCollection()
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000471A4 File Offset: 0x000461A4
		internal PdfBookmarkCollection(spr\u1C3E A_0, spr\u202B A_1)
		{
			this.ᜁ = A_0;
			if (A_1 != null)
			{
				this.ᜂ = A_1;
			}
		}

		/// <summary>
		/// Gets number of the elements in the collection.
		/// </summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000471F0 File Offset: 0x000461F0
		public int Count
		{
			get
			{
				for (;;)
				{
					IL_0028:
					int num;
					spr\u2586 spr_u;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0075:
						num = 0;
						break;
					default:
						if (false)
						{
						}
						spr_u = this.ᜂ.ᜍ() as spr\u2586;
						if (true)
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
						{
							int num2;
							if (num2 >= this.List.Count)
							{
								num = 3;
								continue;
							}
							this.ᜄ.Add(this.List[num2]);
							num2++;
							num = 1;
							continue;
						}
						case 1:
							goto IL_00BE;
						case 2:
						{
							this.ᜄ = new List<PdfBookmarkCollection>();
							int num2 = 0;
							num = 7;
							continue;
						}
						case 3:
							goto IL_0096;
						case 4:
							num = 6;
							continue;
						case 5:
							if (spr_u != null)
							{
								num = 4;
								continue;
							}
							goto IL_0113;
						case 6:
							if (this.ᜄ == null)
							{
								num = 2;
								continue;
							}
							goto IL_00EA;
						case 7:
							goto IL_010E;
						}
						goto IL_0028;
					}
					IL_010E:
					IL_00BE:
					goto IL_0075;
				}
				IL_0096:
				IL_00EA:
				return this.List.Count;
				IL_0113:
				return this.List.Count;
			}
		}

		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value>index</value>
		// Token: 0x1700002A RID: 42
		public PdfBookmark this[int index]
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
				return this.List[index] as PdfBookmark;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00047368 File Offset: 0x00046368
		internal virtual List<PdfBookmarkCollection> List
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
				return this.ᜀ;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000473AC File Offset: 0x000463AC
		internal spr\u1C3E Dictionary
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
				return this.ᜁ;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000473F0 File Offset: 0x000463F0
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Creates and adds an outline.
		/// </summary>
		/// <param name="title">The title of the new outline.</param>
		/// <returns>The outline created.</returns>
		// Token: 0x0600009B RID: 155 RVA: 0x00047434 File Offset: 0x00046434
		public PdfBookmark Add(string title)
		{
			int num = 13;
			int num2 = 2;
			PdfBookmark pdfBookmark3;
			for (;;)
			{
				PdfBookmark pdfBookmark;
				PdfBookmark pdfBookmark2;
				switch (num2)
				{
				case 0:
					pdfBookmark = this[this.Count - 1];
					goto IL_00BE;
				case 1:
					if (pdfBookmark2 != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0119;
				case 3:
					pdfBookmark = null;
					goto IL_00BE;
				case 4:
					goto IL_0080;
				case 5:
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
						pdfBookmark2.Next = pdfBookmark3;
						break;
					}
					num2 = 4;
					continue;
				case 6:
					if (this.Count >= 1)
					{
						num2 = 7;
						continue;
					}
					num2 = 3;
					continue;
				case 7:
					num2 = 0;
					continue;
				case 8:
					goto IL_004B;
				}
				if (title == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 6;
				continue;
				IL_00BE:
				pdfBookmark2 = pdfBookmark;
				pdfBookmark3 = new PdfBookmark(title, this, pdfBookmark2, null);
				num2 = 1;
			}
			IL_004B:
			throw new ArgumentNullException(PdfNamedAction.b("ﾊ\ue48cﮎ\ufd90\uf692", num));
			IL_0080:
			IL_0119:
			this.List.Add(pdfBookmark3);
			this.ᜀ();
			return pdfBookmark3;
		}

		/// <summary>
		/// Determines whether the specified outline is a direct descendant of the outline base.
		/// </summary>
		/// <param name="outline">The outline.</param>
		/// <returns>
		/// <c>true</c> if the specified outline is a direct descendant of the outline base;
		/// otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600009C RID: 156 RVA: 0x00047570 File Offset: 0x00046570
		public bool Contains(PdfBookmark outline)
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
			return this.List.Contains(outline);
		}

		/// <summary>
		/// Removes the specified bookmark from the document.
		/// </summary>
		/// <param name="title">The title of the outline.</param>
		// Token: 0x0600009D RID: 157 RVA: 0x000475B8 File Offset: 0x000465B8
		public void Remove(string title)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 15;
				int num6;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_04B6;
					case 1:
					{
						PdfBookmark pdfBookmark = this.ᜃ[num3];
						num2 = 32;
						continue;
					}
					case 2:
						goto IL_03AD;
					case 3:
						goto IL_01CB;
					case 4:
						if (this.ᜂ.ᜍ() is spr\u2586)
						{
							num2 = 33;
							continue;
						}
						goto IL_0308;
					case 5:
						goto IL_02B3;
					case 6:
						if (num3 >= this.ᜃ.Count)
						{
							num2 = 5;
							continue;
						}
						num2 = 19;
						continue;
					case 7:
						if (this.List[num4].List.Count != 0)
						{
							num2 = 28;
							continue;
						}
						goto IL_03AD;
					case 8:
						goto IL_015D;
					case 9:
						goto IL_03C2;
					case 10:
						goto IL_03C2;
					case 11:
					{
						this.ᜄ = new List<PdfBookmarkCollection>();
						int num5 = 0;
						num2 = 30;
						continue;
					}
					case 12:
						this.ᜃ = new List<PdfBookmark>();
						num2 = 4;
						continue;
					case 13:
						goto IL_0289;
					case 14:
						if (true)
						{
						}
						num6 = num3;
						num2 = 17;
						continue;
					case 16:
						num6 = num3;
						num2 = 27;
						continue;
					case 17:
						goto IL_0368;
					case 18:
						goto IL_0308;
					case 19:
						if (this.ᜃ[num3] is PdfBookmarkWidget)
						{
							num2 = 24;
							continue;
						}
						num2 = 37;
						continue;
					case 20:
						num2 = 35;
						continue;
					case 21:
						if (num4 >= this.List.Count)
						{
							num2 = 20;
							continue;
						}
						num2 = 38;
						continue;
					case 22:
					{
						int num5;
						if (num5 >= this.ᜃ.Count)
						{
							num2 = 3;
							continue;
						}
						this.ᜄ.Add(this.ᜃ[num5]);
						num5++;
						num2 = 34;
						continue;
					}
					case 23:
						goto IL_0289;
					case 24:
					{
						PdfBookmarkWidget pdfBookmarkWidget = this.ᜃ[num3] as PdfBookmarkWidget;
						num2 = 29;
						continue;
					}
					case 25:
						goto IL_00DA;
					case 26:
						goto IL_04B6;
					case 27:
						goto IL_04B4;
					case 28:
					{
						int num7 = 0;
						num2 = 10;
						continue;
					}
					case 29:
					{
						PdfBookmarkWidget pdfBookmarkWidget;
						if (pdfBookmarkWidget.Title.Equals(title))
						{
							num2 = 14;
							continue;
						}
						goto IL_01DF;
					}
					case 30:
						goto IL_04E4;
					case 31:
					{
						int num7;
						if (num7 >= this.List[num4].List.Count)
						{
							num2 = 2;
							continue;
						}
						this.ᜃ.Add(this.List[num4].List[num7] as PdfBookmark);
						num7++;
						num2 = 9;
						continue;
					}
					case 32:
					{
						PdfBookmark pdfBookmark;
						if (pdfBookmark.Title.Equals(title))
						{
							num2 = 16;
							continue;
						}
						goto IL_01DF;
					}
					case 33:
					{
						spr\u2586 spr_u = this.ᜂ.ᜍ() as spr\u2586;
						spr_u.ᜠ();
						goto IL_0333;
					}
					case 34:
						goto IL_04E4;
					case 35:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0333;
						default:
							if (false)
							{
							}
							if (this.ᜄ == null)
							{
								num2 = 11;
								continue;
							}
							goto IL_01CB;
						}
						break;
					case 36:
						if (this.ᜃ == null)
						{
							num2 = 12;
							continue;
						}
						goto IL_01CB;
					case 37:
						if (this.ᜃ[num3] != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_01DF;
					case 38:
						if (!(this.List[num4] is PdfBookmark))
						{
							num2 = 8;
							continue;
						}
						this.ᜃ.Add(this.List[num4] as PdfBookmark);
						num2 = 7;
						continue;
					}
					if (title == null)
					{
						num2 = 25;
						continue;
					}
					num6 = -1;
					num2 = 36;
					continue;
					IL_01CB:
					num3 = 0;
					num2 = 23;
					continue;
					IL_01DF:
					num3++;
					num2 = 13;
					continue;
					IL_0289:
					num2 = 6;
					continue;
					IL_0308:
					num4 = 0;
					num2 = 0;
					continue;
					IL_0333:
					num2 = 18;
					continue;
					IL_03AD:
					num4++;
					num2 = 26;
					continue;
					IL_03C2:
					num2 = 31;
					continue;
					IL_04B6:
					num2 = 21;
					continue;
					IL_04E4:
					num2 = 22;
				}
				IL_00DA:
				throw new ArgumentNullException(PdfNamedAction.b("\uf47f\ueb81\uf083\uea85\ued87", num));
				IL_015D:
				throw new Exception(PdfNamedAction.b("\ue27f\ued81\ueb83\ued85\ue587\ueb89ﺋ\ue58d", num));
				IL_02B3:
				IL_0368:
				IL_04B4:
				this.RemoveAt(num6);
				return;
			}
			}
		}

		/// <summary>
		/// Removes the specified bookmark from the document at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		// Token: 0x0600009E RID: 158 RVA: 0x00047AEC File Offset: 0x00046AEC
		public void RemoveAt(int index)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 19;
				for (;;)
				{
					PdfBookmarkWidget pdfBookmarkWidget;
					PdfBookmark pdfBookmark;
					switch (num2)
					{
					case 0:
						this.ᜁ.ᜁ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num), pdfBookmarkWidget.Dictionary.ᜈ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num)));
						num2 = 3;
						continue;
					case 1:
						if (this.ᜄ == null)
						{
							num2 = 42;
							continue;
						}
						goto IL_04B3;
					case 2:
						pdfBookmarkWidget.Parent.Dictionary.ᜁ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num), pdfBookmarkWidget.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)));
						pdfBookmarkWidget.Next.Dictionary.ᜇ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num));
						num2 = 92;
						continue;
					case 3:
						goto IL_0B99;
					case 4:
					{
						spr\u1736 spr_u;
						spr\u1C3E spr_u1C3E = this.ᜂ.ᜄ(spr_u) as spr\u1C3E;
						spr_u1C3E.ᜁ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num)));
						num2 = 8;
						continue;
					}
					case 5:
						goto IL_0A05;
					case 6:
						pdfBookmark.Previous.Dictionary.ᜇ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num));
						pdfBookmark.Parent.Dictionary.ᜁ(PdfNamedAction.b("잊\uec8cﲎ\ue590", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num)));
						num2 = 34;
						continue;
					case 7:
						this.ᜁ.ᜁ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num)));
						num2 = 82;
						continue;
					case 8:
						goto IL_07ED;
					case 9:
						num2 = 81;
						continue;
					case 10:
						num2 = 75;
						continue;
					case 11:
						this.ᜁ.ᜁ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num), pdfBookmarkWidget.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)));
						num2 = 84;
						continue;
					case 12:
						goto IL_04B3;
					case 13:
						if (index >= this.ᜃ.Count)
						{
							num2 = 37;
							continue;
						}
						goto IL_0771;
					case 14:
						num2 = 89;
						continue;
					case 15:
						goto IL_0C48;
					case 16:
						if (index == 0)
						{
							num2 = 78;
							continue;
						}
						num2 = 79;
						continue;
					case 17:
						if (this.List.Count > 1)
						{
							num2 = 0;
							continue;
						}
						this.ᜁ.ᜇ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num));
						this.ᜁ.ᜇ(PdfNamedAction.b("잊\uec8cﲎ\ue590", num));
						num2 = 24;
						continue;
					case 18:
						this.ᜁ.ᜁ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)));
						num2 = 58;
						continue;
					case 20:
						if (pdfBookmarkWidget.Next != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0B31;
					case 21:
						goto IL_0935;
					case 22:
						if (index >= this.List.Count)
						{
							num2 = 88;
							continue;
						}
						goto IL_0771;
					case 23:
						if (!pdfBookmark.Dictionary.ᜆ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num)))
						{
							num2 = 55;
							continue;
						}
						this.ᜁ.ᜁ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)));
						num2 = 71;
						continue;
					case 24:
						goto IL_0D41;
					case 25:
						if (pdfBookmarkWidget.Next == null)
						{
							num2 = 66;
							continue;
						}
						goto IL_0E7B;
					case 26:
						if (pdfBookmark.Parent != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0C1E;
					case 27:
						num2 = 80;
						continue;
					case 28:
						num2 = 51;
						continue;
					case 29:
						if (pdfBookmarkWidget.Parent != null)
						{
							num2 = 72;
							continue;
						}
						goto IL_0B9E;
					case 30:
						num2 = 50;
						continue;
					case 31:
					{
						spr\u1736 spr_u;
						if (spr\u1736.ᜀ(spr_u, null))
						{
							num2 = 4;
							continue;
						}
						goto IL_0ED9;
					}
					case 32:
						if (pdfBookmark.Dictionary.ᜆ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)))
						{
							num2 = 18;
							continue;
						}
						num2 = 23;
						continue;
					case 33:
					{
						int num3;
						if (num3 >= this.ᜃ.Count)
						{
							num2 = 12;
							continue;
						}
						this.ᜄ.Add(this.ᜃ[num3]);
						num3++;
						num2 = 59;
						continue;
					}
					case 34:
						goto IL_0CD6;
					case 35:
						num2 = 20;
						continue;
					case 36:
						num2 = 17;
						continue;
					case 37:
						goto IL_06BB;
					case 38:
						num2 = 1;
						continue;
					case 39:
						goto IL_0820;
					case 40:
					{
						this.ᜃ = new List<PdfBookmark>();
						spr\u2586 spr_u2 = this.ᜂ.ᜍ() as spr\u2586;
						spr_u2.ᜠ();
						int num4 = 0;
						num2 = 73;
						continue;
					}
					case 41:
						goto IL_038A;
					case 42:
					{
						this.ᜄ = new List<PdfBookmarkCollection>();
						int num3 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0D41;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					}
					case 43:
						num2 = 91;
						continue;
					case 44:
					{
						spr\u1736 spr_u3;
						spr\u1C3E spr_u1C3E2 = this.ᜂ.ᜄ(spr_u3) as spr\u1C3E;
						spr_u1C3E2.ᜁ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num), pdfBookmarkWidget.Dictionary.ᜈ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num)));
						num2 = 41;
						continue;
					}
					case 45:
						num2 = 32;
						continue;
					case 46:
						num2 = 25;
						continue;
					case 47:
						pdfBookmark = this.ᜃ[index];
						num2 = 62;
						continue;
					case 48:
					{
						int num4;
						if (num4 >= this.List.Count)
						{
							num2 = 38;
							continue;
						}
						num2 = 60;
						continue;
					}
					case 49:
					{
						pdfBookmark.Previous.Dictionary.ᜁ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)));
						spr\u1736 spr_u = pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)) as spr\u1736;
						num2 = 31;
						continue;
					}
					case 50:
						if (pdfBookmarkWidget.Next != null)
						{
							num2 = 54;
							continue;
						}
						goto IL_0B9E;
					case 51:
						if (pdfBookmark.Previous == null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0DEF;
					case 52:
						if (this.List.Count > 1)
						{
							num2 = 7;
							continue;
						}
						this.ᜁ.ᜇ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num));
						this.ᜁ.ᜇ(PdfNamedAction.b("잊\uec8cﲎ\ue590", num));
						num2 = 85;
						continue;
					case 53:
						num2 = 57;
						continue;
					case 54:
					{
						if (true)
						{
						}
						pdfBookmarkWidget.Previous.Dictionary.ᜁ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num), pdfBookmarkWidget.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)));
						spr\u1736 spr_u3 = pdfBookmarkWidget.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)) as spr\u1736;
						num2 = 69;
						continue;
					}
					case 55:
						num2 = 52;
						continue;
					case 56:
						goto IL_0C19;
					case 57:
						if (pdfBookmarkWidget.Previous != null)
						{
							num2 = 46;
							continue;
						}
						goto IL_0E7B;
					case 58:
						goto IL_0731;
					case 59:
						goto IL_0A05;
					case 60:
					{
						int num4;
						if (!(this.List[num4] is PdfBookmark))
						{
							num2 = 39;
							continue;
						}
						this.ᜃ.Add(this.List[num4] as PdfBookmark);
						num4++;
						num2 = 61;
						continue;
					}
					case 61:
						goto IL_0A5C;
					case 62:
						if (index == 0)
						{
							num2 = 45;
							continue;
						}
						num2 = 63;
						continue;
					case 63:
						if (pdfBookmark.Parent != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_0DEF;
					case 64:
						goto IL_044A;
					case 65:
						if (pdfBookmarkWidget.Parent != null)
						{
							num2 = 53;
							continue;
						}
						goto IL_0E7B;
					case 66:
						pdfBookmarkWidget.Previous.Dictionary.ᜇ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num));
						pdfBookmarkWidget.Parent.Dictionary.ᜁ(PdfNamedAction.b("잊\uec8cﲎ\ue590", num), pdfBookmarkWidget.Dictionary.ᜈ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num)));
						num2 = 64;
						continue;
					case 67:
						if (index >= this.ᜃ.Count)
						{
							num2 = 56;
							continue;
						}
						num2 = 22;
						continue;
					case 68:
						num2 = 67;
						continue;
					case 69:
					{
						spr\u1736 spr_u3;
						if (spr\u1736.ᜀ(spr_u3, null))
						{
							num2 = 44;
							continue;
						}
						goto IL_0ED9;
					}
					case 70:
						pdfBookmarkWidget = this.ᜃ[index] as PdfBookmarkWidget;
						num2 = 16;
						continue;
					case 71:
						goto IL_061F;
					case 72:
						num2 = 83;
						continue;
					case 73:
						goto IL_0A5C;
					case 74:
						num2 = 90;
						continue;
					case 75:
						if (pdfBookmark.Next != null)
						{
							num2 = 49;
							continue;
						}
						goto IL_0D46;
					case 76:
						if (!pdfBookmarkWidget.Dictionary.ᜆ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num)))
						{
							num2 = 36;
							continue;
						}
						this.ᜁ.ᜁ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num), pdfBookmarkWidget.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)));
						num2 = 94;
						continue;
					case 77:
						if (pdfBookmarkWidget.Dictionary.ᜆ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)))
						{
							num2 = 11;
							continue;
						}
						num2 = 76;
						continue;
					case 78:
						num2 = 77;
						continue;
					case 79:
						if (pdfBookmarkWidget.Parent != null)
						{
							num2 = 74;
							continue;
						}
						goto IL_0B31;
					case 80:
						if (pdfBookmark.Previous != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0D46;
					case 81:
						if (pdfBookmark.Previous != null)
						{
							num2 = 43;
							continue;
						}
						goto IL_0C1E;
					case 82:
						goto IL_0AC8;
					case 83:
						if (pdfBookmarkWidget.Previous != null)
						{
							num2 = 30;
							continue;
						}
						goto IL_0B9E;
					case 84:
						goto IL_0336;
					case 85:
						goto IL_088B;
					case 86:
						if (index >= 0)
						{
							num2 = 68;
							continue;
						}
						goto IL_04AD;
					case 87:
						pdfBookmark.Parent.Dictionary.ᜁ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num), pdfBookmark.Dictionary.ᜈ(PdfNamedAction.b("얊\ue88c\uf78e\ue590", num)));
						pdfBookmark.Next.Dictionary.ᜇ(PdfNamedAction.b("\udb8aﾌ\uea8e\ue790", num));
						num2 = 21;
						continue;
					case 88:
						num2 = 13;
						continue;
					case 89:
						if (pdfBookmark.Next != null)
						{
							num2 = 87;
							continue;
						}
						goto IL_0DEF;
					case 90:
						if (pdfBookmarkWidget.Previous == null)
						{
							num2 = 35;
							continue;
						}
						goto IL_0B31;
					case 91:
						if (pdfBookmark.Next == null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0C1E;
					case 92:
						goto IL_02C6;
					case 93:
						if (this.ᜃ[index] != null)
						{
							num2 = 47;
							continue;
						}
						num2 = 95;
						continue;
					case 94:
						goto IL_08CF;
					case 95:
						if (this.ᜃ[index] is PdfBookmarkWidget)
						{
							num2 = 70;
							continue;
						}
						goto IL_0ED9;
					case 96:
						if (pdfBookmark.Parent != null)
						{
							num2 = 27;
							continue;
						}
						goto IL_0D46;
					case 97:
						goto IL_0EA6;
					}
					if (this.ᜃ == null)
					{
						num2 = 40;
						continue;
					}
					IL_04B3:
					num2 = 86;
					continue;
					IL_0771:
					num2 = 93;
					continue;
					IL_0A05:
					num2 = 33;
					continue;
					IL_0A5C:
					num2 = 48;
					continue;
					IL_0B31:
					num2 = 29;
					continue;
					IL_0B9E:
					num2 = 65;
					continue;
					IL_0C1E:
					pdfBookmark.Parent.Dictionary.ᜇ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num));
					num2 = 15;
					continue;
					IL_0D46:
					num2 = 26;
					continue;
					IL_0DEF:
					num2 = 96;
					continue;
					IL_0E7B:
					pdfBookmarkWidget.Parent.Dictionary.ᜇ(PdfNamedAction.b("춊\ue48cﶎ\ue290\ue792", num));
					num2 = 97;
				}
				IL_02C6:
				IL_0336:
				IL_038A:
				IL_044A:
				goto IL_0ED9;
				IL_04AD:
				throw new ArgumentOutOfRangeException();
				IL_061F:
				goto IL_0ED9;
				IL_06BB:
				throw new ArgumentOutOfRangeException();
				IL_0731:
				IL_07ED:
				goto IL_0ED9;
				IL_0820:
				throw new Exception(PdfNamedAction.b("\ue98a\ue28c\ue08e敖ﺒ\uf494\ue596\uf298", num));
				IL_088B:
				IL_08CF:
				IL_0935:
				IL_0AC8:
				IL_0B99:
				goto IL_0ED9;
				IL_0C19:
				goto IL_04AD;
				IL_0C48:
				IL_0CD6:
				IL_0D41:
				IL_0EA6:
				IL_0ED9:
				this.ᜀ.RemoveAt(index);
				this.ᜃ.RemoveAt(index);
				this.ᜄ.RemoveAt(index);
				return;
			}
			}
		}

		/// <summary>
		/// Removes all the bookmark from the document.
		/// </summary>
		// Token: 0x0600009F RID: 159 RVA: 0x000489F8 File Offset: 0x000479F8
		public void Clear()
		{
			int num = 15;
			for (;;)
			{
				this.List.Clear();
				int num2 = 0;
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
							if (this.ᜄ == null)
							{
								goto IL_0085;
							}
							break;
						}
						num2 = 2;
						continue;
					case 1:
						goto IL_0083;
					case 2:
						this.ᜄ.Clear();
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
			}
			IL_0083:
			IL_0085:
			this.ᜁ.ᜇ(PdfNamedAction.b("쮌\ue68e\ue390\ue092\ue194", num));
			this.ᜁ.ᜇ(PdfNamedAction.b("소\uee8e\ue290\ue792", num));
		}

		/// <summary>
		/// Inserts a new outline at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="title">The title of the new outline.</param>
		/// <returns>The new outline.</returns>
		// Token: 0x060000A0 RID: 160 RVA: 0x00048ABC File Offset: 0x00047ABC
		public PdfBookmark Insert(int index, string title)
		{
			int num = 5;
			int num2 = 11;
			PdfBookmark pdfBookmark3;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0191;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					PdfBookmark pdfBookmark;
					PdfBookmark pdfBookmark2;
					PdfBookmark pdfBookmark4;
					switch (num2)
					{
					case 0:
						goto IL_00C8;
					case 1:
						pdfBookmark = this[index - 1];
						goto IL_00F4;
					case 2:
						if (pdfBookmark2 != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0150;
					case 3:
						if (index >= 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0191;
					case 4:
						num2 = 12;
						continue;
					case 5:
						if (index != 0)
						{
							num2 = 17;
							continue;
						}
						num2 = 15;
						continue;
					case 6:
						if (title == null)
						{
							num2 = 16;
							continue;
						}
						num2 = 10;
						continue;
					case 7:
						goto IL_0168;
					case 8:
						goto IL_009A;
					case 9:
						pdfBookmark2.Next = pdfBookmark3;
						num2 = 14;
						continue;
					case 10:
						if (index == this.Count)
						{
							num2 = 13;
							continue;
						}
						pdfBookmark4 = this[index];
						num2 = 5;
						continue;
					case 12:
						if (index > this.Count)
						{
							num2 = 18;
							continue;
						}
						num2 = 6;
						continue;
					case 13:
						pdfBookmark3 = this.Add(title);
						num2 = 0;
						continue;
					case 14:
						goto IL_0150;
					case 15:
						pdfBookmark = null;
						goto IL_00F4;
					case 16:
						goto IL_01F7;
					case 17:
						num2 = 1;
						continue;
					case 18:
						goto IL_00EF;
					}
					if (title == null)
					{
						num2 = 8;
						break;
					}
					num2 = 3;
					break;
					IL_00F4:
					pdfBookmark2 = pdfBookmark;
					pdfBookmark3 = new PdfBookmark(title, this, pdfBookmark2, pdfBookmark4);
					this.List.Add(pdfBookmark3);
					num2 = 2;
					break;
					IL_0150:
					pdfBookmark4.Previous = pdfBookmark3;
					this.ᜀ();
					num2 = 7;
					break;
				}
				}
			}
			IL_009A:
			throw new ArgumentNullException(PdfNamedAction.b("\uf782\uec84\uf386\ue588\uee8a", num));
			IL_00C8:
			return pdfBookmark3;
			IL_00EF:
			goto IL_0191;
			IL_0168:
			return pdfBookmark3;
			IL_0191:
			throw new IndexOutOfRangeException();
			IL_01F7:
			throw new ArgumentNullException(PdfNamedAction.b("\uf782\uec84\uf386\ue588\uee8a", num));
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00048CEC File Offset: 0x00047CEC
		private void ᜀ(List<PdfBookmark> A_0, List<PdfBookmark> A_1)
		{
			int num = 1;
			for (;;)
			{
				IL_000A:
				List<PdfBookmark>.Enumerator enumerator;
				switch (num)
				{
				case 0:
					goto IL_00D1;
				case 2:
					try
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								object obj = enumerator.Current;
								A_1.Add(obj as PdfBookmark);
								num = 3;
								continue;
							}
							case 1:
								num = 4;
								continue;
							case 4:
								goto IL_00C1;
							}
							IL_0080:
							num = 0;
							continue;
							goto IL_0080;
						}
						IL_00C1:
						return;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_00D1;
				}
				while (A_0 != null)
				{
					if (true)
					{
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
						goto IL_000A;
					}
				}
				break;
				IL_00D1:
				enumerator = A_0.GetEnumerator();
				num = 2;
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00048DF4 File Offset: 0x00047DF4
		IEnumerator IEnumerable.GetEnumerator()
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
			return this.List.GetEnumerator();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00048E40 File Offset: 0x00047E40
		internal void ᜇ()
		{
			for (;;)
			{
				PdfBookmarkWidget pdfBookmarkWidget = this.ᜀ(this);
				bool flag = pdfBookmarkWidget != null;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0064;
						default:
							if (false)
							{
							}
							goto IL_005C;
						}
						break;
					case 1:
						goto IL_0064;
					case 2:
						goto IL_005C;
					case 3:
						if (true)
						{
						}
						num = 5;
						continue;
					case 4:
						return;
					case 5:
						if (pdfBookmarkWidget.ᜁ == null)
						{
							num = 4;
							continue;
						}
						pdfBookmarkWidget.ᜀ(this);
						this.ᜀ.Add(pdfBookmarkWidget);
						pdfBookmarkWidget = pdfBookmarkWidget.Next as PdfBookmarkWidget;
						flag = pdfBookmarkWidget != null;
						num = 0;
						continue;
					}
					break;
					IL_005C:
					num = 1;
					continue;
					IL_0064:
					if (!flag)
					{
						return;
					}
					num = 3;
				}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00048F18 File Offset: 0x00047F18
		private void ᜀ()
		{
			int num = 18;
			int num2 = 1;
			for (;;)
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
					switch (num2)
					{
					case 0:
						goto IL_00F8;
					case 2:
						this.ᜁ.ᜀ(PdfNamedAction.b("펏\ufd91\ue193\uf895\uec97", num), this.List.Count);
						this.ᜁ.ᜁ(PdfNamedAction.b("횏ﮑ\ue693\ue595\uec97", num), new spr\u1736(this[0]));
						this.ᜁ.ᜁ(PdfNamedAction.b("\udc8f\uf391\ue793\ue295", num), new spr\u1736(this[this.Count - 1]));
						num2 = 0;
						continue;
					case 3:
						goto IL_0073;
					}
					if (true)
					{
					}
					if (this.Count > 0)
					{
						num2 = 2;
						continue;
					}
					break;
				}
				this.ᜁ.ᜋ();
				num2 = 3;
			}
			IL_0073:
			IL_00F8:
			this.ᜁ.\u1718();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00049034 File Offset: 0x00048034
		private PdfBookmarkWidget ᜀ(PdfBookmarkCollection A_0)
		{
			int num = 15;
			if (true)
			{
			}
			PdfBookmarkWidget pdfBookmarkWidget;
			for (;;)
			{
				pdfBookmarkWidget = null;
				spr\u1C3E spr_u1C3E = A_0.Dictionary;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u1C3E spr_u1C3E2 = this.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쮌\ue68e\ue390\ue092\ue194", num))) as spr\u1C3E;
						pdfBookmarkWidget = new PdfBookmarkWidget(spr_u1C3E2, this.CrossTable);
						num2 = 2;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (!spr_u1C3E.ᜆ(PdfNamedAction.b("쮌\ue68e\ue390\ue092\ue194", num)))
							{
								return pdfBookmarkWidget;
							}
							break;
						}
						num2 = 0;
						continue;
					case 2:
						return pdfBookmarkWidget;
					}
					break;
				}
			}
			return pdfBookmarkWidget;
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00049100 File Offset: 0x00048100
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
				return this.ᜁ;
			}
		}

		// Token: 0x04000109 RID: 265
		private float \u25D8\u00AF\u00A2\u00A6;

		// Token: 0x0400010A RID: 266
		private List<PdfBookmarkCollection> ᜀ = new List<PdfBookmarkCollection>();

		// Token: 0x0400010B RID: 267
		private long[] \u2460\u009E\u0090\u0090;

		// Token: 0x0400010C RID: 268
		private spr\u1C3E ᜁ = new spr\u1C3E();

		// Token: 0x0400010D RID: 269
		private float[] \u2460\u0093\u00A2\u00A6;

		// Token: 0x0400010E RID: 270
		private int \u2460\u008F\u0082\u0087;

		// Token: 0x0400010F RID: 271
		private spr\u202B ᜂ = new spr\u202B();

		// Token: 0x04000110 RID: 272
		private List<PdfBookmark> ᜃ;

		// Token: 0x04000111 RID: 273
		private string \u2593\u00A0\u009F\u008A;

		// Token: 0x04000112 RID: 274
		private List<PdfBookmarkCollection> ᜄ;
	}
}
