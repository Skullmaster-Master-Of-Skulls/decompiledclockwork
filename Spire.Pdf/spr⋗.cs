using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations;
using Spire.Pdf.Graphics;

// Token: 0x02000AFF RID: 2815
internal class spr\u22D7 : sprᯞ
{
	// Token: 0x0600582C RID: 22572 RVA: 0x00469680 File Offset: 0x00468680
	public spr\u22D7(PdfMetafile A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600582D RID: 22573 RVA: 0x00469694 File Offset: 0x00468694
	public PdfMetafile ᜃ()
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
		return base.ᜂ() as PdfMetafile;
	}

	// Token: 0x0600582E RID: 22574 RVA: 0x004696DC File Offset: 0x004686DC
	private spr\u1DE9 ᜁ()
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
		return this.ᜃ().TextRegions;
	}

	// Token: 0x0600582F RID: 22575 RVA: 0x00469724 File Offset: 0x00468724
	private spr\u257A ᜀ()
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
		return this.ᜃ().ImageRegions;
	}

	// Token: 0x06005830 RID: 22576 RVA: 0x0046976C File Offset: 0x0046876C
	internal void ᜀ(ArrayList A_0, float A_1)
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
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0209;
						case 2:
							num = 0;
							continue;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							spr\u1B7B spr_u1B7B = (spr\u1B7B)enumerator.Current;
							this.ᜃ().HtmlHyperlinksCollection.Remove(spr_u1B7B);
							num = 4;
							continue;
						}
						}
						IL_01BC:
						num = 3;
						continue;
						goto IL_01BC;
					}
					IL_0209:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_025B;
							case 1:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_025D;
							case 2:
								if (true)
								{
								}
								disposable.Dispose();
								num = 0;
								continue;
							}
							break;
						}
					}
					IL_025B:
					IL_025D:;
				}
				return;
			}
			}
			break;
		}
		for (;;)
		{
			A_0.Clear();
			A_0 = this.ᜃ().HtmlHyperlinksCollection.Clone() as ArrayList;
			this.ᜃ().HtmlHyperlinksCollection.Clear();
			IEnumerator enumerator2 = A_0.GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_010C;
					case 1:
					{
						if (!enumerator2.MoveNext())
						{
							num = 4;
							continue;
						}
						spr\u1B7B spr_u1B7B2 = (spr\u1B7B)enumerator2.Current;
						float num2 = spr_u1B7B2.ᜂ().Y - A_1;
						spr_u1B7B2.ᜀ(new RectangleF(spr_u1B7B2.ᜂ().X, num2, spr_u1B7B2.ᜂ().Width, spr_u1B7B2.ᜂ().Height));
						this.ᜃ().HtmlHyperlinksCollection.Add(spr_u1B7B2);
						num = 3;
						continue;
					}
					case 4:
						num = 0;
						continue;
					}
					IL_0068:
					num = 1;
					continue;
					goto IL_0068;
				}
				IL_010C:
				break;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator2 as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0157;
						case 1:
							disposable2.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable2 != null)
							{
								num = 1;
								continue;
							}
							goto IL_0159;
						}
						break;
					}
				}
				IL_0157:
				IL_0159:;
			}
		}
	}

	// Token: 0x06005831 RID: 22577 RVA: 0x004699F4 File Offset: 0x004689F4
	protected override RectangleF ᜀ(PdfPageBase A_0, RectangleF A_1, RectangleF A_2, PdfLayoutParams A_3)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 17;
			RectangleF rectangleF;
			ArrayList arrayList;
			for (;;)
			{
				PdfMetafileLayoutFormat pdfMetafileLayoutFormat;
				bool flag;
				float num3;
				float num4;
				float num5;
				bool flag2;
				bool flag3;
				float num7;
				float height;
				PdfUnitConvertor pdfUnitConvertor2;
				bool flag4;
				switch (num2)
				{
				case 0:
					num2 = 15;
					continue;
				case 1:
					goto IL_0413;
				case 2:
					if (pdfMetafileLayoutFormat == null)
					{
						num2 = 27;
						continue;
					}
					num2 = 19;
					continue;
				case 3:
					goto IL_0292;
				case 4:
					flag = true;
					goto IL_0169;
				case 5:
				{
					num3 = A_2.Y + rectangleF.Height;
					PdfUnitConvertor pdfUnitConvertor;
					num3 = pdfUnitConvertor.ConvertToPixels(num3, PdfGraphicsUnit.Point);
					num3 = this.ᜁ().ᜁ(num3);
					num3 = pdfUnitConvertor.ConvertFromPixels(num3, PdfGraphicsUnit.Point);
					num4 = num3 - A_2.Y;
					num2 = 41;
					continue;
				}
				case 6:
					if (this.ᜀ() != null)
					{
						num2 = 26;
						continue;
					}
					goto IL_06B1;
				case 7:
					if (Math.Round((double)num3) != Math.Round((double)(A_2.Y + rectangleF.Height)))
					{
						num2 = 14;
						continue;
					}
					goto IL_04FE;
				case 8:
					goto IL_06B1;
				case 9:
					if (rectangleF.Y != 0f)
					{
						num2 = 33;
						continue;
					}
					goto IL_0413;
				case 10:
					if (num4 != 0f)
					{
						num2 = 43;
						continue;
					}
					goto IL_0554;
				case 11:
					rectangleF.Height = ((A_0 != null && A_0.GetClientSize().Height < num5) ? A_0.GetClientSize().Height : num5);
					num2 = 9;
					continue;
				case 12:
					flag2 = pdfMetafileLayoutFormat.SplitImages;
					goto IL_01AA;
				case 13:
				{
					float num6;
					if (num6 > A_0.GetClientSize().Height)
					{
						num2 = 32;
						continue;
					}
					goto IL_0413;
				}
				case 14:
					num3 = (float)Math.Floor((double)num3);
					num2 = 39;
					continue;
				case 15:
					flag2 = false;
					goto IL_01AA;
				case 16:
					if (this.ᜁ() != null)
					{
						num2 = 22;
						continue;
					}
					goto IL_0413;
				case 18:
					goto IL_00F8;
				case 19:
					flag = pdfMetafileLayoutFormat.SplitTextLines;
					goto IL_0169;
				case 20:
					if (!flag3)
					{
						num2 = 5;
						continue;
					}
					goto IL_069A;
				case 21:
					rectangleF.Height = num4;
					num2 = 25;
					continue;
				case 22:
					num2 = 34;
					continue;
				case 23:
					num2 = 20;
					continue;
				case 24:
					num7 -= 2f;
					num7 = this.ᜁ().ᜁ(num7);
					num2 = 3;
					continue;
				case 25:
					goto IL_05C1;
				case 26:
					num2 = 46;
					continue;
				case 27:
					num2 = 4;
					continue;
				case 28:
					if (rectangleF.Height >= A_0.GetClientSize().Height)
					{
						num2 = 24;
						continue;
					}
					goto IL_0292;
				case 29:
					goto IL_06D6;
				case 30:
				{
					height = rectangleF.Height;
					num3 = A_2.Y + rectangleF.Height;
					PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor(this.ᜃ().VerticalResolution);
					num3 = pdfUnitConvertor.ConvertToPixels(num3, PdfGraphicsUnit.Point);
					num3 = this.ᜀ().ᜁ(num3);
					num3 = pdfUnitConvertor.ConvertFromPixels(num3, PdfGraphicsUnit.Point);
					num2 = 7;
					continue;
				}
				case 31:
					goto IL_06B1;
				case 32:
				{
					float height2 = A_0.GetClientSize().Height;
					float num6;
					float num8 = num6 - height2;
					rectangleF.Height = num5 - num8;
					num7 = A_2.Y + rectangleF.Height;
					num7 = pdfUnitConvertor2.ConvertToPixels(num7, PdfGraphicsUnit.Point);
					num7 = this.ᜁ().ᜁ(num7);
					num7 = pdfUnitConvertor2.ConvertFromPixels(num7, PdfGraphicsUnit.Point);
					num5 = num7 - A_2.Y;
					num2 = 38;
					continue;
				}
				case 33:
				{
					float num6 = rectangleF.Y + num5;
					num2 = 13;
					continue;
				}
				case 34:
					if (!flag3)
					{
						num2 = 37;
						continue;
					}
					goto IL_0413;
				case 35:
				{
					if (this.ᜁ().ᜁ() == 0)
					{
						num2 = 45;
						continue;
					}
					PdfPageBase page = A_3.Page;
					num2 = 44;
					continue;
				}
				case 36:
					goto IL_06B1;
				case 37:
					num7 = A_2.Y + rectangleF.Height;
					pdfUnitConvertor2 = new PdfUnitConvertor(this.ᜃ().VerticalResolution);
					num7 = pdfUnitConvertor2.ConvertToPixels(num7, PdfGraphicsUnit.Point);
					num7 = this.ᜁ().ᜁ(num7);
					num2 = 28;
					continue;
				case 38:
					rectangleF.Height = ((A_0 != null && A_0.GetClientSize().Height < num5) ? A_0.GetClientSize().Height : num5);
					num2 = 1;
					continue;
				case 39:
					goto IL_04FE;
				case 40:
					if (pdfMetafileLayoutFormat == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 12;
					continue;
				case 41:
					rectangleF.Height = ((A_0 != null && A_0.GetClientSize().Height < num4) ? A_0.GetClientSize().Height : num4);
					num2 = 31;
					continue;
				case 42:
					if (this.ᜁ() != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_069A;
				case 43:
					num2 = 35;
					continue;
				case 44:
				{
					PdfPageBase page;
					if (A_2.Height > page.Size.Height)
					{
						num2 = 21;
						continue;
					}
					goto IL_05C1;
				}
				case 45:
					goto IL_0554;
				case 46:
					if (!flag4)
					{
						num2 = 30;
						continue;
					}
					goto IL_06B1;
				}
				if (A_3 == null)
				{
					num2 = 18;
					continue;
				}
				rectangleF = base.ᜀ(A_0, A_1, A_2, A_3);
				PdfTextLayout format = A_3.Format;
				pdfMetafileLayoutFormat = format as PdfMetafileLayoutFormat;
				num2 = 2;
				continue;
				IL_0169:
				flag3 = flag;
				num2 = 40;
				continue;
				IL_01AA:
				flag4 = flag2;
				num2 = 16;
				continue;
				IL_0292:
				num7 = pdfUnitConvertor2.ConvertFromPixels(num7, PdfGraphicsUnit.Point);
				num5 = num7 - A_2.Y;
				if (true)
				{
				}
				num2 = 11;
				continue;
				IL_0413:
				num2 = 6;
				continue;
				IL_04FE:
				num4 = num3 - A_2.Y;
				num2 = 10;
				continue;
				IL_0554:
				rectangleF.Height = height;
				num2 = 36;
				continue;
				IL_05C1:
				num2 = 42;
				continue;
				IL_069A:
				rectangleF.Height = num4;
				num2 = 8;
				continue;
				IL_06B1:
				arrayList = new ArrayList();
				IEnumerator enumerator = this.ᜃ().HtmlHyperlinksCollection.GetEnumerator();
				num2 = 29;
			}
			IL_00F8:
			throw new ArgumentNullException(PdfNamedAction.b("\uf180\ue282\uf784\ue686\ue488", num));
			IL_06D6:
			try
			{
				num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
					{
						spr\u1B7B spr_u1B7B;
						PdfUriAnnotation pdfUriAnnotation = new PdfUriAnnotation(spr_u1B7B.ᜂ(), spr_u1B7B.ᜀ());
						pdfUriAnnotation.Border.Width = 0f;
						A_0.AnnotationsWidget.Add(pdfUriAnnotation);
						arrayList.Add(spr_u1B7B);
						num2 = 5;
						continue;
					}
					case 2:
					{
						spr\u1B7B spr_u1B7B;
						float height3;
						if (height3 > spr_u1B7B.ᜂ().Y)
						{
							num2 = 1;
							continue;
						}
						break;
					}
					case 3:
						goto IL_07BC;
					case 6:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num2 = 0;
							continue;
						}
						spr\u1B7B spr_u1B7B = (spr\u1B7B)enumerator.Current;
						float height3 = rectangleF.Height;
						num2 = 2;
						continue;
					}
					}
					IL_0747:
					num2 = 6;
					continue;
					goto IL_0747;
				}
				IL_07BC:;
			}
			finally
			{
				for (;;)
				{
					IL_07EF:
					IEnumerator enumerator;
					IDisposable disposable = enumerator as IDisposable;
					num2 = 1;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0820;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								goto IL_0820;
							case 1:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0822;
							case 2:
								disposable.Dispose();
								num2 = 0;
								continue;
							}
							goto IL_07EF;
						}
					}
				}
				IL_0820:
				IL_0822:;
			}
			this.ᜀ(arrayList, rectangleF.Height);
			return rectangleF;
		}
		}
	}

	// Token: 0x06005832 RID: 22578 RVA: 0x0046A244 File Offset: 0x00469244
	protected override float ᜀ(RectangleF A_0, RectangleF A_1, PdfPageBase A_2)
	{
		switch (0)
		{
		default:
		{
			RectangleF rectangleF;
			for (;;)
			{
				rectangleF = A_0;
				int num = 0;
				bool flag = false;
				float num2 = 0f;
				int num3 = 12;
				for (;;)
				{
					bool flag2;
					int num4;
					switch (num3)
					{
					case 0:
						num2 -= A_1.Y;
						rectangleF.Height = num2 - 1f;
						num++;
						num3 = 10;
						continue;
					case 1:
						goto IL_0071;
					case 2:
						flag2 = true;
						goto IL_021B;
					case 3:
					{
						bool flag3;
						flag2 = flag3;
						goto IL_021B;
					}
					case 4:
						goto IL_0071;
					case 5:
						if (flag)
						{
							num3 = 0;
							continue;
						}
						num4--;
						num3 = 1;
						continue;
					case 6:
						if (num >= 2)
						{
							num3 = 7;
							continue;
						}
						goto IL_01A9;
					case 7:
						goto IL_01FA;
					case 8:
					{
						if (num4 <= 0)
						{
							goto IL_0082;
						}
						num2 = A_1.Y + (float)num4;
						PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor(this.ᜃ().VerticalResolution);
						num2 = pdfUnitConvertor.ConvertToPixels(num2, PdfGraphicsUnit.Point);
						num2 = this.ᜁ().ᜀ(num2);
						num2 = pdfUnitConvertor.ConvertFromPixels(num2, PdfGraphicsUnit.Point);
						bool flag4 = num2 != 0f;
						num2 = pdfUnitConvertor.ConvertToPixels(num2, PdfGraphicsUnit.Point);
						num2 = this.ᜀ().ᜀ(num2);
						num2 = pdfUnitConvertor.ConvertFromPixels(num2, PdfGraphicsUnit.Point);
						bool flag3 = num2 != 0f;
						num3 = 13;
						continue;
					}
					case 9:
						goto IL_0163;
					case 10:
						if (true)
						{
						}
						goto IL_0163;
					case 11:
						num3 = 3;
						continue;
					case 12:
						goto IL_01A9;
					case 13:
					{
						bool flag4;
						if (!flag4)
						{
							num3 = 11;
							continue;
						}
						num3 = 2;
						continue;
					}
					case 14:
						num3 = 6;
						continue;
					case 15:
						if (!flag)
						{
							goto IL_023C;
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
							num3 = 14;
							continue;
						}
						break;
					}
					break;
					IL_0071:
					num3 = 8;
					continue;
					IL_0082:
					num3 = 9;
					continue;
					IL_0163:
					num3 = 15;
					continue;
					IL_01A9:
					num4 = (int)rectangleF.Height;
					num3 = 4;
					continue;
					IL_021B:
					flag = flag2;
					num3 = 5;
				}
			}
			IL_01FA:
			IL_023C:
			return rectangleF.Height;
		}
		}
	}
}
