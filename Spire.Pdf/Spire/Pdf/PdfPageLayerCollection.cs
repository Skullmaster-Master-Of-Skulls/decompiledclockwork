using System;
using System.Collections;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf
{
	/// <summary>
	/// Collection of the pages layers.
	/// </summary>
	// Token: 0x02000E08 RID: 3592
	public class PdfPageLayerCollection : PdfCollection
	{
		/// <summary>
		/// Gets or sets element by its index.
		/// </summary>
		/// <remarks>The layers belonging to the same page can be added to the collection only.</remarks>
		// Token: 0x17000921 RID: 2337
		public PdfPageLayer this[int index]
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
				object obj = base.List[index];
				return obj as PdfPageLayer;
			}
			set
			{
				int num = 18;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						PdfPageLayer pdfPageLayer;
						if (pdfPageLayer != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_00FB;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0083;
						}
						break;
					case 3:
						goto IL_0043;
					case 4:
					{
						PdfPageLayer pdfPageLayer;
						this.ᜀ(pdfPageLayer);
						num2 = 6;
						continue;
					}
					case 5:
					{
						if (value.Page != this.ᜀ)
						{
							num2 = 1;
							continue;
						}
						PdfPageLayer pdfPageLayer = this[index];
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					case 6:
						goto IL_00CD;
					}
					if (value == null)
					{
						num2 = 3;
					}
					else
					{
						num2 = 5;
					}
				}
				IL_0043:
				throw new ArgumentNullException(PdfNamedAction.b("ﲏ\uf391\ued93\uf395\uea97", num));
				IL_0083:
				if (false)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("쒏晴\uf193뚕\uf497ﮙ\ue59bﮝ튟芡욣쎥쒧얩슫즭쎯銱삳\ud9b5颷\udbb9튻톽뒿\uaac1ꇃ듅\ue8c7뫉귋꧍뗏", num));
				IL_00CD:
				IL_00FB:
				base.List[index] = value;
				this.ᜀ(index, value);
			}
		}

		/// <summary>
		/// Creates new collection.
		/// </summary>
		/// <param name="page">Parent page for the layers in the collection.</param>
		// Token: 0x06006A9E RID: 27294 RVA: 0x00568000 File Offset: 0x00567000
		public PdfPageLayerCollection(PdfPageBase page)
		{
			int num = 19;
			base..ctor();
			if (page == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue190\uf292\uf294\uf296", num));
			}
			this.ᜀ = page;
			PdfPageWidget pdfPageWidget = page as PdfPageWidget;
			if (pdfPageWidget != null)
			{
				this.ᜀ(pdfPageWidget);
			}
		}

		/// <summary>
		/// Creates a new layer and adds it to the end of the collection.
		/// </summary>
		/// <returns>Created layer.</returns>
		// Token: 0x06006A9F RID: 27295 RVA: 0x00568054 File Offset: 0x00567054
		public PdfPageLayer Add()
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
			PdfPageLayer pdfPageLayer = new PdfPageLayer(this.ᜀ);
			pdfPageLayer.Name = string.Empty;
			this.Add(pdfPageLayer);
			return pdfPageLayer;
		}

		/// <summary>
		/// Creates a new layer and adds it to the end of the collection.
		/// </summary>
		/// <param name="name">Layer Name.</param>
		/// <param name="isVisible">Layer Visibility.</param>
		/// <returns>Created layer.</returns>
		// Token: 0x06006AA0 RID: 27296 RVA: 0x005680B0 File Offset: 0x005670B0
		public PdfPageLayer Add(string name, bool isVisible)
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			PdfPageLayer pdfPageLayer = new PdfPageLayer(this.ᜀ);
			pdfPageLayer.Name = name;
			pdfPageLayer.Visible = isVisible;
			pdfPageLayer.LayerId = PdfNamedAction.b("ㅽ썿얁\udb83", num) + Guid.NewGuid().ToString();
			this.Add(pdfPageLayer);
			this.ᜃ(pdfPageLayer);
			return pdfPageLayer;
		}

		/// <summary>
		/// Creates a new layer and adds it to the collection.
		/// </summary>
		/// <param name="LayerName">Layer Name.</param>
		/// <returns>Created layer.</returns>
		// Token: 0x06006AA1 RID: 27297 RVA: 0x0056814C File Offset: 0x0056714C
		public PdfPageLayer Add(string name)
		{
			int num = 4;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			PdfPageLayer pdfPageLayer = new PdfPageLayer(this.ᜀ);
			pdfPageLayer.Name = name;
			pdfPageLayer.LayerId = PdfNamedAction.b("춁잃솅힇", num) + Guid.NewGuid().ToString();
			this.Add(pdfPageLayer);
			this.ᜃ(pdfPageLayer);
			return pdfPageLayer;
		}

		/// <summary>
		/// Adds layer to the collection.
		/// </summary>
		/// <param name="layer">Layer object.</param>
		/// <remarks>The layers belonging to the same page can be added to the collection only.</remarks>
		// Token: 0x06006AA2 RID: 27298 RVA: 0x005681E0 File Offset: 0x005671E0
		public int Add(PdfPageLayer layer)
		{
			int num = 8;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_003C;
				case 2:
					if (layer.Page == this.ᜀ)
					{
						goto IL_00AF;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0099;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 3:
					goto IL_0099;
				}
				if (layer == null)
				{
					if (true)
					{
					}
					num2 = 1;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_003C:
			throw new ArgumentNullException(PdfNamedAction.b("\uea85\ue987\uf389\ue98bﲍ", num));
			IL_0099:
			throw new ArgumentException(PdfNamedAction.b("튅\ue087\uef89겋\ue28d\uf18f\ueb91\uf193\ue495뢗\uf899鍊\uf29d쾟첡쎣향袧\udea9쎫躭톯\udcb1\udbb3습킷\udfb9캻麽낿ꏁꏃꏅ", num));
			IL_00AF:
			int num3 = base.List.Add(layer);
			this.ᜁ(num3, layer);
			return num3;
		}

		// Token: 0x06006AA3 RID: 27299 RVA: 0x005682B4 File Offset: 0x005672B4
		private void ᜃ(PdfPageLayer A_0)
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			PdfNewPage pdfNewPage = this.ᜀ as PdfNewPage;
			spr\u1C3E spr_u1C3E = new spr\u1C3E();
			spr\u23E2 spr_u23E = this.ᜂ(A_0);
			spr_u1C3E.ᜀ(PdfNamedAction.b("삎튐풒\ue694", num), spr_u23E);
			spr_u1C3E.ᜀ(PdfNamedAction.b("쮎", num), this.ᜁ(A_0));
			pdfNewPage.Document.Catalog.ᜁ(PdfNamedAction.b("삎튐쎒\ue794\uf896\ue998ﺚ\uef9c\ueb9e좠욢횤", num), spr_u1C3E);
		}

		/// <summary>
		/// Inserts layer into collection.
		/// </summary>
		/// <param name="index">Index of the layer.</param>
		/// <param name="layer">Layer object.</param>
		/// <remarks>The layers belonging to the same page can be added to the collection only.</remarks>
		// Token: 0x06006AA4 RID: 27300 RVA: 0x00568364 File Offset: 0x00567364
		public void Insert(int index, PdfPageLayer layer)
		{
			int num = 15;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						if (layer == null)
						{
							num2 = 2;
							continue;
						}
						num2 = 4;
						continue;
					}
					break;
				case 1:
					goto IL_0040;
				case 2:
					goto IL_00F9;
				case 4:
					if (layer.Page != this.ᜀ)
					{
						num2 = 5;
						continue;
					}
					goto IL_00FE;
				case 5:
					goto IL_0063;
				}
				if (index < 0)
				{
					num2 = 1;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0040:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue48c\ue18e\uf590\uf692\ued94", num), PdfNamedAction.b("\udb8c\uee8e\ufd90\ue692\uf094랖滛漢\uf39c뾞쾠첢톤螦쮨캪趬쎮풰삲운鞶覸", num));
			IL_0063:
			if (true)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\ud98c\ue78e\uf490뎒璉\uf696\ue098ﺚ\uef9c뾞쎠욢즤좦잨첪\udeac辮얰\udcb2閴횶ힸ풺즼ힾ꓀뇂\ue5c4럆\ua8c8곊\ua8cc", num));
			IL_00F9:
			throw new ArgumentNullException(PdfNamedAction.b("\ue18c\uee8e\ue890\uf692\ue794", num));
			IL_00FE:
			base.List.Insert(index, layer);
			this.ᜀ(index, layer);
		}

		// Token: 0x06006AA5 RID: 27301 RVA: 0x00568484 File Offset: 0x00567484
		private spr\u23E2 ᜂ(PdfPageLayer A_0)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				PdfNewPage pdfNewPage;
				PdfNewDocument pdfNewDocument;
				spr\u1736 spr_u;
				for (;;)
				{
					pdfNewPage = this.ᜀ as PdfNewPage;
					pdfNewDocument = pdfNewPage.Document as PdfNewDocument;
					spr\u1C3E spr_u1C3E = new spr\u1C3E();
					spr_u1C3E.ᜀ(PdfNamedAction.b("욇\ueb89\ue18b\ueb8d", num), new sprᡧ(A_0.Name));
					spr_u1C3E.ᜀ(PdfNamedAction.b("\udc87\uf389ﲋ\ueb8d", num), new spr\u2017(PdfNamedAction.b("잇즉쮋", num)));
					spr_u1C3E.ᜀ(PdfNamedAction.b("쒇\ueb89\uf58b\ueb8d\ue28f\udb91킓", num), new spr\u2017(A_0.LayerId));
					spr_u1C3E.ᜀ(PdfNamedAction.b("\ude87\ue389ﾋ\ue78d\uf28fﺑ\uf193", num), new spr\u1DD5(A_0.Visible));
					spr_u = new spr\u1736(spr_u1C3E);
					pdfNewDocument.ᜊ.ᜀ(pdfNewDocument.ᜋ, spr_u);
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_015F;
						case 1:
							if (A_0.Visible)
							{
								num2 = 11;
								continue;
							}
							pdfNewDocument.ᜑ.ᜀ(pdfNewDocument.ᜎ, spr_u);
							pdfNewDocument.ᜎ++;
							num2 = 7;
							continue;
						case 2:
							if (!this.ᜁ)
							{
								num2 = 8;
								continue;
							}
							A_0.ᜋ = true;
							pdfNewDocument.\u1712.ᜀ(pdfNewDocument.\u1713, spr_u);
							num2 = 4;
							continue;
						case 3:
							goto IL_0360;
						case 4:
							if (pdfNewDocument.\u1713 != 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_029A;
						case 5:
							goto IL_029A;
						case 6:
							goto IL_015F;
						case 7:
							goto IL_0310;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03AE;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								A_0.ᜋ = false;
								num2 = 12;
								continue;
							}
							break;
						case 9:
							pdfNewDocument.ᜏ.ᜁ(pdfNewDocument.ᜌ - 1);
							pdfNewDocument.ᜌ--;
							num2 = 5;
							continue;
						case 10:
						{
							int num3 = this.ᜀ.Contents.ᜈ();
							this.ᜀ.Contents.ᜁ(this.ᜂ - 1);
							sprᩏ sprᩏ = new sprᩏ();
							byte[] bytes = Encoding.ASCII.GetBytes(PdfNamedAction.b("춇잉쾋蒍", num));
							sprᩏ.ᜀ(bytes);
							this.ᜀ.Contents.ᜀ(num3 - 2, new spr\u1736(sprᩏ));
							num2 = 3;
							continue;
						}
						case 11:
							pdfNewDocument.ᜐ.ᜀ(pdfNewDocument.ᜍ, spr_u);
							pdfNewDocument.ᜍ++;
							num2 = 13;
							continue;
						case 12:
							if (pdfNewDocument.\u1713 > 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_0360;
						case 13:
							goto IL_0265;
						}
						break;
						IL_015F:
						num2 = 1;
						continue;
						IL_029A:
						pdfNewDocument.ᜏ.ᜀ(pdfNewDocument.ᜌ, pdfNewDocument.\u1712);
						pdfNewDocument.\u1713++;
						pdfNewDocument.ᜌ++;
						this.ᜀ();
						num2 = 0;
						continue;
						IL_03AE:
						num2 = 6;
						continue;
						IL_0360:
						pdfNewDocument.\u1713 = 0;
						pdfNewDocument.\u1712 = new spr\u2077();
						pdfNewDocument.ᜏ.ᜀ(pdfNewDocument.ᜌ, spr_u);
						pdfNewDocument.ᜌ++;
						this.ᜀ();
						this.ᜂ = this.ᜀ.Contents.ᜈ();
						goto IL_03AE;
					}
				}
				IL_0265:
				IL_0310:
				pdfNewDocument.ᜋ++;
				spr\u25C9 resources = pdfNewPage.GetResources();
				resources.ᜀ(A_0.LayerId, spr_u);
				return pdfNewDocument.ᜊ;
			}
			}
		}

		// Token: 0x06006AA6 RID: 27302 RVA: 0x0056887C File Offset: 0x0056787C
		private void ᜀ()
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			sprᩏ sprᩏ = new sprᩏ();
			byte[] bytes = Encoding.ASCII.GetBytes(PdfNamedAction.b("쮍\udd8f톑麓", num));
			sprᩏ.ᜀ(bytes);
			this.ᜀ.Contents.ᜃ(new spr\u1736(sprᩏ));
		}

		// Token: 0x06006AA7 RID: 27303 RVA: 0x005688FC File Offset: 0x005678FC
		private spr\u23E2 ᜁ(PdfPageLayer A_0)
		{
			int num = 6;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			PdfNewPage pdfNewPage = this.ᜀ as PdfNewPage;
			spr\u1C3E spr_u1C3E = new spr\u1C3E();
			spr_u1C3E.ᜀ(PdfNamedAction.b("쪃\ue785\ue587\uef89", num), new sprᡧ(PdfNamedAction.b("좃\ue785\uf187\uef89ﺋﶍ", num)));
			spr_u1C3E.ᜀ(PdfNamedAction.b("쮃\uf485\uec87\uef89ﺋ", num), (pdfNewPage.Document as PdfNewDocument).ᜏ);
			spr_u1C3E.ᜀ(PdfNamedAction.b("쮃종", num), (pdfNewPage.Document as PdfNewDocument).ᜐ);
			spr_u1C3E.ᜀ(PdfNamedAction.b("쮃삅캇", num), (pdfNewPage.Document as PdfNewDocument).ᜑ);
			return spr_u1C3E;
		}

		/// <summary>
		/// Removes layer from the collection.
		/// </summary>
		/// <param name="layer">Layer object.</param>
		// Token: 0x06006AA8 RID: 27304 RVA: 0x005689E8 File Offset: 0x005679E8
		public void Remove(PdfPageLayer layer)
		{
			int num = 12;
			if (layer != null)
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
					base.List.Remove(layer);
					this.ᜀ(layer);
					return;
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue689\ued8b\uf78d\uf58f\ue091", num));
		}

		/// <summary>
		/// Removes layer by its index.
		/// </summary>
		/// <param name="index">Index of the layer.</param>
		// Token: 0x06006AA9 RID: 27305 RVA: 0x00568A58 File Offset: 0x00567A58
		public void RemoveAt(int index)
		{
			int num = 5;
			int num2 = 6;
			for (;;)
			{
				PdfPageLayer pdfPageLayer;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (pdfPageLayer != null)
					{
						num2 = 3;
						continue;
					}
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EA;
					default:
						if (false)
						{
						}
						if (index > base.List.Count - 1)
						{
							num2 = 5;
							continue;
						}
						pdfPageLayer = this[index];
						base.List.RemoveAt(index);
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_00EA;
				case 4:
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 5:
					goto IL_00E8;
				}
				if (index >= 0)
				{
					num2 = 4;
					continue;
				}
				break;
				IL_00EA:
				this.ᜀ(pdfPageLayer);
				num2 = 0;
			}
			IL_0081:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea82\ueb84\ue386\uec88\uf38a", num), PdfNamedAction.b("햂\ue484\ueb86ﲈ\uee8a권\uec8e\uf090ﶒ떔練\uf698\uef9a붜ﶞ쒠莢즤슦\udaa8\ud8aa趬龮醰튲\udbb4펶馸\udcba쾼\udabeꃀ럂ꃄ뗆\ue9c8蟊\ua4cc볎ꗐ\ufdd2雔룖곘뗚\ua9dc\uffde쳠쏢퓤", num));
			IL_00E8:
			goto IL_0081;
		}

		/// <summary>
		/// Checks whether collection contains layer.
		/// </summary>
		/// <param name="layer">Layer object.</param>
		/// <returns>True - if collection contains layer, False otherwise.</returns>
		// Token: 0x06006AAA RID: 27306 RVA: 0x00568B64 File Offset: 0x00567B64
		public bool Contains(PdfPageLayer layer)
		{
			int num = 10;
			if (layer != null)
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
					return base.List.Contains(layer);
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue487\ueb89\uf58b\ueb8d\ue28f", num));
		}

		/// <summary>
		/// Returns index of the layer in the collection if exists, -1 otherwise.
		/// </summary>
		/// <param name="layer">Layer object.</param>
		/// <returns>Returns index of the layer in the collection if exists, -1 otherwise.</returns>
		// Token: 0x06006AAB RID: 27307 RVA: 0x00568BD0 File Offset: 0x00567BD0
		public int IndexOf(PdfPageLayer layer)
		{
			int num = 3;
			if (layer != null)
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
					return base.List.IndexOf(layer);
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ued80\ue282ﲄ\ue286ﮈ", num));
		}

		/// <summary>
		/// Cleares the collection.
		/// </summary>
		// Token: 0x06006AAC RID: 27308 RVA: 0x00568C3C File Offset: 0x00567C3C
		public void Clear()
		{
			for (;;)
			{
				int num = 0;
				int count = base.List.Count;
				int num2 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_004C;
					case 1:
						if (num >= count)
						{
							num2 = 0;
							continue;
						}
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
							PdfPageLayer pdfPageLayer = this[num];
							this.ᜀ(pdfPageLayer);
							num++;
							break;
						}
						}
						num2 = 3;
						continue;
					case 2:
						goto IL_0038;
					case 3:
						goto IL_0038;
					}
					break;
					IL_0038:
					num2 = 1;
				}
			}
			IL_004C:
			base.List.Clear();
		}

		// Token: 0x06006AAD RID: 27309 RVA: 0x00568CE8 File Offset: 0x00567CE8
		internal void ᜀ(Stream A_0)
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = this.ᜀ is PdfPageWidget;
					byte[] array = sprᡧ.ᜀ(PdfNamedAction.b("薇肉", num));
					int num2 = 0;
					int count = base.Count;
					int num3 = 1;
					for (;;)
					{
						sprᩏ sprᩏ;
						switch (num3)
						{
						case 0:
							sprᩏ.ᜅ();
							num3 = 4;
							continue;
						case 1:
							goto IL_0112;
						case 2:
							if (flag)
							{
								num3 = 0;
								continue;
							}
							goto IL_0076;
						case 3:
							if (num2 >= count)
							{
								num3 = 5;
								continue;
							}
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
								PdfPageLayer pdfPageLayer = this[num2];
								sprᩏ = ((sprℓ)pdfPageLayer).ᜀ() as sprᩏ;
								num3 = 2;
								continue;
							}
							}
							break;
						case 4:
							goto IL_0076;
						case 5:
							return;
						case 6:
							goto IL_009E;
						}
						break;
						IL_0076:
						sprᩏ.ᜆ().WriteTo(A_0);
						A_0.Write(array, 0, array.Length);
						num2++;
						num3 = 6;
						continue;
						IL_0112:
						if (true)
						{
						}
						num3 = 3;
						continue;
						IL_009E:
						goto IL_0112;
					}
				}
				return;
			}
		}

		// Token: 0x06006AAE RID: 27310 RVA: 0x00568E30 File Offset: 0x00567E30
		private void ᜁ(int A_0, PdfPageLayer A_1)
		{
			int num = 9;
			if (A_1 != null)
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
					spr\u1736 spr_u = new spr\u1736(A_1);
					this.ᜀ.Contents.ᜃ(spr_u);
					return;
				}
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ueb86\ue888\uf28a\ue88cﶎ", num));
		}

		// Token: 0x06006AAF RID: 27311 RVA: 0x00568EA8 File Offset: 0x00567EA8
		private void ᜀ(int A_0, PdfPageLayer A_1)
		{
			int num = 7;
			if (A_1 != null)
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
					if (true)
					{
					}
					spr\u1736 spr_u = new spr\u1736(A_1);
					this.ᜀ.Contents.ᜀ(A_0, spr_u);
					return;
				}
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue984\ue686\uf088\uee8aﾌ", num));
		}

		// Token: 0x06006AB0 RID: 27312 RVA: 0x00568F20 File Offset: 0x00567F20
		private void ᜀ(PdfPageLayer A_0)
		{
			int num = 4;
			if (A_0 == null)
			{
				if (true)
				{
				}
			}
			else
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
					spr\u1736 spr_u = new spr\u1736(A_0);
					this.ᜀ.Contents.ᜂ(spr_u);
					return;
				}
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uee81\ue583ﾅ\ued87\uf889", num));
		}

		// Token: 0x06006AB1 RID: 27313 RVA: 0x00568F98 File Offset: 0x00567F98
		private void ᜀ(PdfPageWidget A_0)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					spr\u202B spr_u202B;
					spr\u2077 spr_u;
					IEnumerator enumerator;
					switch (num2)
					{
					case 0:
						for (;;)
						{
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										try
										{
											for (;;)
											{
												spr\u23E2 spr_u23E;
												sprᩏ sprᩏ = spr_u202B.ᜄ(spr_u23E) as sprᩏ;
												num2 = 5;
												for (;;)
												{
													byte b;
													byte b2;
													byte b3;
													switch (num2)
													{
													case 0:
														if (spr_u.ᜈ() == 1)
														{
															num2 = 4;
															continue;
														}
														goto IL_0228;
													case 1:
														goto IL_0228;
													case 2:
														goto IL_024B;
													case 3:
														goto IL_0102;
													case 4:
														num2 = 6;
														continue;
													case 5:
														if (sprᩏ == null)
														{
															num2 = 3;
															continue;
														}
														try
														{
															sprᩏ.ᜅ();
															goto IL_01C4;
														}
														catch (Exception ex)
														{
															throw new PdfDocumentException(ex.Message);
														}
														goto IL_0121;
														IL_01C4:
														b = 113;
														b2 = 10;
														b3 = 81;
														num2 = 0;
														continue;
													case 6:
														if (sprᩏ.ᜃ()[sprᩏ.ᜃ().Length - 2] != b3)
														{
															num2 = 7;
															continue;
														}
														goto IL_0121;
													case 7:
														num2 = 8;
														continue;
													case 8:
														if (sprᩏ.ᜃ()[sprᩏ.ᜃ().Length - 1] == b3)
														{
															num2 = 9;
															continue;
														}
														goto IL_0228;
													case 9:
														goto IL_0121;
													}
													break;
													IL_0121:
													byte[] array = sprᩏ.ᜃ();
													byte[] array2 = new byte[array.Length + 4];
													array2[0] = b;
													array2[1] = b2;
													array.CopyTo(array2, 2);
													array2[array2.Length - 2] = b2;
													array2[array2.Length - 1] = b3;
													sprᩏ.ᜁ(array2);
													num2 = 1;
													continue;
													IL_0228:
													PdfPageLayer pdfPageLayer = new PdfPageLayer(A_0, sprᩏ);
													base.List.Add(pdfPageLayer);
													num2 = 2;
												}
											}
											IL_0102:
											throw new PdfDocumentException(PdfNamedAction.b("쾅\ue687ﲉ\ued8b\ue28d憐\uf691뒓\uf595\uf797\uf499\ue89bﮝ캟횡힣蚥즧\ud8a9\udeab쾭즯鲱", num));
											IL_024B:
											break;
										}
										catch (Exception ex2)
										{
											if (ex2 is PdfDocumentException)
											{
												throw new PdfDocumentException(PdfNamedAction.b("쾅\ue687ﲉ\ued8b\ue28d憐\uf691뒓\uf595\uf797\uf499\ue89bﮝ캟횡힣蚥즧\ud8a9\udeab쾭즯鲱", num));
											}
											break;
										}
										goto IL_0276;
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
										spr\u23E2 spr_u23E = (spr\u23E2)enumerator.Current;
										num2 = 0;
										continue;
									}
									case 3:
										goto IL_0282;
									case 4:
										goto IL_0276;
									}
									IL_008C:
									num2 = 1;
									continue;
									goto IL_008C;
									IL_0276:
									num2 = 3;
								}
								IL_0282:
								goto IL_0322;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_02CD;
										case 1:
											disposable.Dispose();
											num2 = 0;
											continue;
										case 2:
											if (disposable != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_02CF;
										}
										break;
									}
								}
								IL_02CD:
								IL_02CF:;
							}
							goto IL_02D0;
							IL_0322:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0338;
							}
						}
						break;
					case 1:
						goto IL_0044;
					}
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					IL_02D0:
					spr_u = this.ᜀ.Contents;
					spr_u202B = A_0.CrossTable;
					enumerator = spr_u.ᜀ();
					if (true)
					{
					}
					num2 = 0;
				}
				IL_0044:
				throw new ArgumentNullException(PdfNamedAction.b("\uf685\ue987\ued89\ue98b\ud98d憐\uf691\uf393\uf395\uec97", num));
				IL_0338:
				if (false)
				{
				}
				return;
			}
			}
		}

		// Token: 0x040054D7 RID: 21719
		private new PdfPageBase ᜀ;

		// Token: 0x040054D8 RID: 21720
		internal bool ᜁ;

		// Token: 0x040054D9 RID: 21721
		private byte \u2593\u009E\u00AD\u0097;

		// Token: 0x040054DA RID: 21722
		private byte \u25D9\u009D\u0094\u0087;

		// Token: 0x040054DB RID: 21723
		private float[] \u2609\u00A6\u009F\u009D;

		// Token: 0x040054DC RID: 21724
		private int ᜂ;
	}
}
