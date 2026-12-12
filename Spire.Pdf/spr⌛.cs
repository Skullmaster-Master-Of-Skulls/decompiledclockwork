using System;
using System.Drawing;
using System.IO;
using Spire.Pdf;
using Spire.Pdf.Exporting.XPS.Schema;
using Spire.Pdf.Graphics;

// Token: 0x020007AB RID: 1963
internal class spr\u231B
{
	// Token: 0x06003BD5 RID: 15317 RVA: 0x00306B38 File Offset: 0x00305B38
	public spr\u231B()
	{
		this.ᜀ = new PdfUnitConvertor();
	}

	// Token: 0x06003BD6 RID: 15318 RVA: 0x00306B58 File Offset: 0x00305B58
	internal PdfDocumentBase ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			PdfNewDocument pdfNewDocument = new PdfNewDocument();
			pdfNewDocument.PageSettings.Margins.All = 0f;
			spr\u1DED spr_u1DED = new spr\u1DED(A_0);
			try
			{
				for (;;)
				{
					spr_u1DED.ᜆ();
					FixedPage[] array = spr_u1DED.ᜈ();
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						PdfSection pdfSection;
						spr\u248D spr_u248D;
						switch (num2)
						{
						case 0:
							goto IL_0123;
						case 1:
						{
							FixedPage fixedPage;
							if (fixedPage.Width > fixedPage.Height)
							{
								num2 = 6;
								continue;
							}
							goto IL_0201;
						}
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0090;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 3:
							goto IL_023D;
						case 4:
							goto IL_0201;
						case 5:
						{
							if (num >= array.Length)
							{
								num2 = 2;
								continue;
							}
							FixedPage fixedPage = array[num];
							pdfSection = pdfNewDocument.Sections.Add();
							pdfSection.PageSettings.Size = new SizeF(this.ᜀ(fixedPage.Width), this.ᜀ(fixedPage.Height));
							num2 = 1;
							continue;
						}
						case 6:
							goto IL_0090;
						case 7:
							try
							{
								FixedPage fixedPage;
								sprḶ sprḶ = new sprḶ(fixedPage, spr_u248D);
								try
								{
									sprḶ.ᜁ();
								}
								finally
								{
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 1:
											goto IL_01B9;
										case 2:
											((IDisposable)sprḶ).Dispose();
											num2 = 1;
											continue;
										}
										if (sprḶ == null)
										{
											break;
										}
										num2 = 2;
									}
									IL_01B9:;
								}
								goto IL_00AA;
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01FE;
									case 1:
										((IDisposable)spr_u248D).Dispose();
										num2 = 0;
										continue;
									}
									if (spr_u248D == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_01FE:;
							}
							goto IL_0201;
							IL_00AA:
							num++;
							num2 = 8;
							continue;
						case 8:
							goto IL_0123;
						}
						break;
						IL_0090:
						pdfSection.PageSettings.Orientation = PdfPageOrientation.Landscape;
						num2 = 4;
						continue;
						IL_0123:
						num2 = 5;
						continue;
						IL_0201:
						PdfPageBase pdfPageBase = pdfSection.Pages.Add();
						pdfPageBase.IsConvertFromXps = true;
						spr_u248D = new spr\u248D(pdfPageBase, spr_u1DED);
						num2 = 7;
					}
				}
				IL_023D:;
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)spr_u1DED).Dispose();
						num2 = 1;
						continue;
					case 1:
						goto IL_027A;
					}
					if (spr_u1DED == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_027A:;
			}
			return pdfNewDocument;
		}
		}
	}

	// Token: 0x06003BD7 RID: 15319 RVA: 0x00306E30 File Offset: 0x00305E30
	public PdfDocument ᜀ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			PdfDocument pdfDocument = new PdfDocument();
			pdfDocument.PageSettings.Margins.All = 0f;
			spr\u1DED spr_u1DED = new spr\u1DED(A_0);
			try
			{
				for (;;)
				{
					spr_u1DED.ᜆ();
					FixedPage[] array = spr_u1DED.ᜈ();
					int num = 0;
					int num2 = 1;
					for (;;)
					{
						PdfSection pdfSection;
						spr\u248D spr_u248D;
						switch (num2)
						{
						case 0:
							goto IL_0235;
						case 1:
							goto IL_0123;
						case 2:
							goto IL_0090;
						case 3:
						{
							if (num >= array.Length)
							{
								num2 = 6;
								continue;
							}
							FixedPage fixedPage = array[num];
							pdfSection = pdfDocument.Sections.Add();
							pdfSection.PageSettings.Size = new SizeF(this.ᜀ(fixedPage.Width), this.ᜀ(fixedPage.Height));
							num2 = 4;
							continue;
						}
						case 4:
						{
							FixedPage fixedPage;
							if (fixedPage.Width > fixedPage.Height)
							{
								num2 = 2;
								continue;
							}
							goto IL_0201;
						}
						case 5:
							goto IL_0123;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0090;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 7:
							goto IL_0201;
						case 8:
							try
							{
								FixedPage fixedPage;
								sprḶ sprḶ = new sprḶ(fixedPage, spr_u248D);
								try
								{
									sprḶ.ᜁ();
								}
								finally
								{
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_01B9;
										case 2:
											((IDisposable)sprḶ).Dispose();
											num2 = 0;
											continue;
										}
										if (sprḶ == null)
										{
											break;
										}
										num2 = 2;
									}
									IL_01B9:;
								}
								goto IL_00AA;
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01FE;
									case 1:
										((IDisposable)spr_u248D).Dispose();
										num2 = 0;
										continue;
									}
									if (spr_u248D == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_01FE:;
							}
							goto IL_0201;
							IL_00AA:
							num++;
							num2 = 5;
							continue;
						}
						break;
						IL_0090:
						pdfSection.PageSettings.Orientation = PdfPageOrientation.Landscape;
						num2 = 7;
						continue;
						IL_0123:
						num2 = 3;
						continue;
						IL_0201:
						PdfPageBase pdfPageBase = pdfSection.Pages.Add();
						spr_u248D = new spr\u248D(pdfPageBase, spr_u1DED);
						num2 = 8;
					}
				}
				IL_0235:;
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)spr_u1DED).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_0272;
					}
					if (spr_u1DED == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_0272:;
			}
			return pdfDocument;
		}
		}
	}

	// Token: 0x06003BD8 RID: 15320 RVA: 0x00307100 File Offset: 0x00306100
	public PdfDocument ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			PdfDocument pdfDocument = new PdfDocument();
			pdfDocument.PageSettings.Margins.All = 0f;
			Stream stream = new MemoryStream(A_0);
			spr\u1DED spr_u1DED = new spr\u1DED(stream);
			try
			{
				for (;;)
				{
					spr_u1DED.ᜆ();
					FixedPage[] array = spr_u1DED.ᜈ();
					int num = 0;
					int num2 = 6;
					for (;;)
					{
						spr\u248D spr_u248D;
						PdfSection pdfSection;
						switch (num2)
						{
						case 0:
							goto IL_0203;
						case 1:
							goto IL_008F;
						case 2:
						{
							FixedPage fixedPage;
							if (fixedPage.Width > fixedPage.Height)
							{
								num2 = 1;
								continue;
							}
							goto IL_0203;
						}
						case 3:
							try
							{
								FixedPage fixedPage;
								sprḶ sprḶ = new sprḶ(fixedPage, spr_u248D);
								try
								{
									sprḶ.ᜁ();
								}
								finally
								{
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 1:
											((IDisposable)sprḶ).Dispose();
											num2 = 2;
											continue;
										case 2:
											goto IL_01BB;
										}
										if (sprḶ == null)
										{
											break;
										}
										num2 = 1;
									}
									IL_01BB:;
								}
								goto IL_00AA;
							}
							finally
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										goto IL_0200;
									case 2:
										((IDisposable)spr_u248D).Dispose();
										num2 = 1;
										continue;
									}
									if (spr_u248D == null)
									{
										break;
									}
									num2 = 2;
								}
								IL_0200:;
							}
							goto IL_0203;
							IL_00AA:
							num++;
							num2 = 4;
							continue;
						case 4:
							goto IL_0125;
						case 5:
						{
							if (num >= array.Length)
							{
								num2 = 8;
								continue;
							}
							FixedPage fixedPage = array[num];
							pdfSection = pdfDocument.Sections.Add();
							pdfSection.PageSettings.Size = new SizeF(this.ᜀ(fixedPage.Width), this.ᜀ(fixedPage.Height));
							num2 = 2;
							continue;
						}
						case 6:
							goto IL_0125;
						case 7:
							goto IL_0238;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008F;
							default:
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
							break;
						}
						break;
						IL_008F:
						pdfSection.PageSettings.Orientation = PdfPageOrientation.Landscape;
						num2 = 0;
						continue;
						IL_0125:
						num2 = 5;
						continue;
						IL_0203:
						PdfPageBase pdfPageBase = pdfSection.Pages.Add();
						spr_u248D = new spr\u248D(pdfPageBase, spr_u1DED);
						num2 = 3;
					}
				}
				IL_0238:;
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0275;
					case 2:
						((IDisposable)spr_u1DED).Dispose();
						num2 = 0;
						continue;
					}
					if (spr_u1DED == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_0275:;
			}
			if (true)
			{
			}
			return pdfDocument;
		}
		}
	}

	// Token: 0x06003BD9 RID: 15321 RVA: 0x003073DC File Offset: 0x003063DC
	private float ᜀ(double A_0)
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
		return this.ᜀ.ConvertFromPixels((float)A_0, PdfGraphicsUnit.Point);
	}

	// Token: 0x04002B77 RID: 11127
	private PdfUnitConvertor ᜀ;
}
