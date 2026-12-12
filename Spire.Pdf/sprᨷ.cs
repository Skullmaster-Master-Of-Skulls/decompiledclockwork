using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Spire.Pdf;
using Spire.Pdf.General.Paper.Word.Doc;
using Spire.Pdf.Graphics;

// Token: 0x02000AF4 RID: 2804
internal class sprᨷ
{
	// Token: 0x060057CE RID: 22478 RVA: 0x00462214 File Offset: 0x00461214
	internal void ᜀ(int A_0)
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

	// Token: 0x060057D0 RID: 22480 RVA: 0x00462274 File Offset: 0x00461274
	public void ᜁ(PdfDocumentBase A_0, Stream A_1)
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
		this.ᜁ = A_0;
		this.ᜀ(A_0, A_1);
	}

	// Token: 0x060057D1 RID: 22481 RVA: 0x004622C0 File Offset: 0x004612C0
	private spr\u2209 ᜀ(spr\u204A A_0)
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
		sprἆ sprἆ = new sprἆ();
		sprἆ.ᜀ().ᜀ(DocRecognitionMode.Textbox);
		sprἆ.ᜀ().ᜀ(1.5f);
		sprἆ.ᜀ().ᜃ(false);
		sprἆ.ᜀ().ᜀ(true);
		spr\u2209 spr_u = new spr\u2209();
		spr_u.ᜀ(sprἆ);
		return spr_u;
	}

	// Token: 0x060057D2 RID: 22482 RVA: 0x00462344 File Offset: 0x00461344
	private spr\u204A ᜀ(PdfDocumentInformation A_0)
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
		spr\u204A spr_u204A = new spr\u204A();
		spr_u204A.ᜀ(A_0.Author);
		spr_u204A.ᜀ(A_0.CreationDate);
		spr_u204A.ᜆ(A_0.Creator);
		spr_u204A.ᜄ(A_0.Keywords);
		spr_u204A.ᜉ(A_0.Subject);
		spr_u204A.ᜈ(A_0.Title);
		return spr_u204A;
	}

	// Token: 0x060057D3 RID: 22483 RVA: 0x004623D0 File Offset: 0x004613D0
	private void ᜀ(PdfDocumentBase A_0, Stream A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int count = A_0.Pages.Count;
				spr\u204A spr_u204A = this.ᜀ(A_0.DocumentInformation);
				spr\u2209 spr_u = this.ᜀ(spr_u204A);
				List<byte[]> list = new List<byte[]>();
				spr\u1ABE.ᜁ().ᜅ();
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					int num3;
					Stream stream;
					byte[] array2;
					switch (num2)
					{
					case 0:
					{
						Dictionary<string, string>.ValueCollection.Enumerator enumerator = spr\u1ABE.ᜁ().ᜆ().Values.GetEnumerator();
						num2 = 6;
						continue;
					}
					case 1:
						if (num3 > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0485;
					case 2:
						goto IL_03F9;
					case 3:
					{
						try
						{
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 1;
									continue;
								case 1:
									goto IL_01B9;
								case 4:
								{
									List<byte[]>.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 0;
										continue;
									}
									byte[] array = enumerator2.Current;
									PdfUnitConvertor pdfUnitConvertor;
									int num5;
									float num4 = pdfUnitConvertor.ConvertFromPixels((float)A_0.Pages[num5].RenderPage.ᜃ().Width, PdfGraphicsUnit.Point);
									float num6 = pdfUnitConvertor.ConvertFromPixels((float)A_0.Pages[num5].RenderPage.ᜃ().Height, PdfGraphicsUnit.Point);
									SizeF sizeF = new SizeF(num4, num6);
									spr\u2002 spr_u2 = new spr\u2002(array);
									sprᤔ sprᤔ = new sprᤔ();
									spr\u2507 spr_u3 = new spr\u2507(spr_u2, sprᤔ);
									spr\u24A6 spr_u24A = spr_u3.ᜀ(sizeF, false);
									spr\u250B spr_u250B = new spr\u250B(sizeF.Width, sizeF.Height);
									spr_u250B.ᜁ(spr_u24A);
									spr_u.ᜀ(new ArrayList { spr_u250B });
									num2 = 2;
									continue;
								}
								}
								IL_0187:
								num2 = 4;
								continue;
								goto IL_0187;
							}
							IL_01B9:;
						}
						finally
						{
							List<byte[]>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						spr\u1ABE.ᜁ().ᜄ();
						stream = spr_u.ᜀ();
						stream.Seek(0L, SeekOrigin.Begin);
						int num7 = 4096;
						array2 = new byte[num7];
						num2 = 8;
						continue;
					}
					case 4:
						goto IL_026F;
					case 5:
						goto IL_03F9;
					case 6:
					{
						try
						{
							num2 = 4;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_0373;
								case 2:
								{
									string text;
									sprᜠ sprᜠ = (sprᜠ)spr\u1ABE.ᜁ().ᜃ(text);
									MemoryStream memoryStream = new MemoryStream();
									spr\u19AE spr_u19AE = spr\u19AE.ᜀ(sprᜠ, memoryStream);
									spr_u19AE.ᜀ();
									memoryStream.Close();
									spr\u1ABE.ᜁ().ᜀ(text, memoryStream.ToArray(), true);
									num2 = 0;
									continue;
								}
								case 3:
								{
									Dictionary<string, string>.ValueCollection.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 5;
										continue;
									}
									string text = enumerator.Current;
									num2 = 6;
									continue;
								}
								case 5:
									num2 = 1;
									continue;
								case 6:
								{
									string text;
									if (spr\u1ABE.ᜁ().ᜃ(text) != null)
									{
										num2 = 2;
										continue;
									}
									break;
								}
								}
								IL_02BB:
								num2 = 3;
								continue;
								goto IL_02BB;
							}
							IL_0373:
							goto IL_03CC;
						}
						finally
						{
							Dictionary<string, string>.ValueCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0383;
						IL_03CC:
						spr\u1ABE.ᜁ().ᜄ();
						PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor();
						int num5 = 0;
						List<byte[]>.Enumerator enumerator2 = list.GetEnumerator();
						goto IL_03E8;
					}
					case 7:
						try
						{
							MemoryStream memoryStream2;
							Image image = A_0.ᜀ(memoryStream2, num);
							list.Add(memoryStream2.GetBuffer());
							image.Dispose();
							goto IL_0383;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								MemoryStream memoryStream2;
								switch (num2)
								{
								case 1:
									((IDisposable)memoryStream2).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_026C;
								}
								if (memoryStream2 == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_026C:;
						}
						goto IL_026F;
					case 8:
						goto IL_0397;
					case 9:
						if (num < count)
						{
							MemoryStream memoryStream2 = new MemoryStream();
							num2 = 7;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03E8;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 10:
						goto IL_0397;
					}
					break;
					IL_026F:
					A_1.Write(array2, 0, num3);
					num2 = 10;
					continue;
					IL_0383:
					num++;
					num2 = 2;
					continue;
					IL_0397:
					num3 = stream.Read(array2, 0, array2.Length);
					num2 = 1;
					continue;
					IL_03E8:
					num2 = 3;
					continue;
					IL_03F9:
					if (true)
					{
					}
					num2 = 9;
				}
			}
			IL_0485:
			A_1.Flush();
			A_1.Close();
			return;
		}
	}

	// Token: 0x04003E09 RID: 15881
	private int ᜀ = 80;

	// Token: 0x04003E0A RID: 15882
	private PdfDocumentBase ᜁ;
}
