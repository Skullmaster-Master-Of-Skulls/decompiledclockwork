using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Spire.Pdf;
using Spire.Pdf.Graphics;

// Token: 0x02000466 RID: 1126
internal class spr\u17FA
{
	// Token: 0x06001CDE RID: 7390 RVA: 0x0015FE34 File Offset: 0x0015EE34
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
		this.ᜁ = A_0;
	}

	// Token: 0x06001CE0 RID: 7392 RVA: 0x0015FE94 File Offset: 0x0015EE94
	public void ᜃ(PdfDocumentBase A_0, Stream A_1)
	{
		if (A_0.Pages.Count <= 60)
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
				this.ᜁ(A_0, A_1);
				return;
			}
		}
		this.ᜂ(A_0, A_1);
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x0015FEF4 File Offset: 0x0015EEF4
	private sprἣ ᜀ(spr\u204A A_0)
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
		spr᱖ spr᱖ = new spr᱖();
		return new sprἣ(A_0, spr᱖);
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x0015FF40 File Offset: 0x0015EF40
	private spr\u204A ᜀ(PdfDocumentInformation A_0)
	{
		spr\u204A spr_u204A;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			spr_u204A = new spr\u204A();
			try
			{
				spr_u204A.ᜀ(A_0.Author);
				spr_u204A.ᜀ(A_0.CreationDate);
				spr_u204A.ᜆ(A_0.Creator);
				spr_u204A.ᜄ(A_0.Keywords);
				spr_u204A.ᜉ(A_0.Subject);
				spr_u204A.ᜈ(A_0.Title);
			}
			catch
			{
			}
			break;
		}
		if (true)
		{
		}
		return spr_u204A;
	}

	// Token: 0x06001CE3 RID: 7395 RVA: 0x0015FFE4 File Offset: 0x0015EFE4
	private void ᜂ(PdfDocumentBase A_0, Stream A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C3:
				num = 6;
				break;
			default:
				if (false)
				{
				}
				goto IL_005B;
			}
			int num2;
			int count;
			int num3;
			PdfUnitConvertor pdfUnitConvertor;
			int num5;
			sprἣ sprἣ;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					goto IL_00D4;
				case 1:
					goto IL_00D4;
				case 2:
					if (num2 >= count)
					{
						num = 8;
						continue;
					}
					A_0.ᜀ(num2);
					num2++;
					num = 1;
					continue;
				case 3:
					goto IL_012D;
				case 4:
					goto IL_0174;
				case 5:
				{
					if (num3 >= count)
					{
						num = 9;
						continue;
					}
					MemoryStream memoryStream = new MemoryStream();
					Image image = A_0.ᜀ(memoryStream, num3);
					memoryStream.Position = 0L;
					float num4 = pdfUnitConvertor.ConvertFromPixels((float)A_0.Pages[num5].RenderPage.ᜃ().Width, PdfGraphicsUnit.Point);
					float num6 = pdfUnitConvertor.ConvertFromPixels((float)A_0.Pages[num5].RenderPage.ᜃ().Height, PdfGraphicsUnit.Point);
					SizeF sizeF = new SizeF(num4, num6);
					spr\u2002 spr_u = new spr\u2002(memoryStream);
					sprᤔ sprᤔ = new sprᤔ();
					sprᤔ.ᜁ(true);
					spr\u2507 spr_u2 = new spr\u2507(spr_u, sprᤔ);
					spr\u24A6 spr_u24A = spr_u2.ᜀ(sizeF, false);
					spr\u250B spr_u250B = new spr\u250B(sizeF.Width, sizeF.Height);
					spr_u250B.ᜁ(spr_u24A);
					sprἣ.ᜀ(spr_u250B);
					num5++;
					memoryStream.Close();
					memoryStream.Dispose();
					image.Dispose();
					num = 7;
					continue;
				}
				case 6:
					goto IL_012D;
				case 7:
					try
					{
						GC.Collect();
						goto IL_00F3;
					}
					catch
					{
						goto IL_00F3;
					}
					goto IL_00A4;
					IL_00F3:
					num3++;
					num = 3;
					continue;
				case 8:
				{
					Dictionary<string, string>.ValueCollection.Enumerator enumerator = spr\u1ABE.ᜁ().ᜆ().Values.GetEnumerator();
					num = 4;
					continue;
				}
				case 9:
					goto IL_014D;
				}
				goto IL_005B;
				IL_00D4:
				num = 2;
				continue;
				IL_012D:
				num = 5;
			}
			IL_00A4:
			if (true)
			{
			}
			spr\u1ABE.ᜁ().ᜄ();
			pdfUnitConvertor = new PdfUnitConvertor();
			num5 = 0;
			num3 = 0;
			goto IL_00C3;
			IL_014D:
			goto IL_0380;
			IL_0174:
			try
			{
				num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						string text;
						sprᜠ sprᜠ = (sprᜠ)spr\u1ABE.ᜁ().ᜃ(text);
						MemoryStream memoryStream2 = new MemoryStream();
						spr\u19AE spr_u19AE = spr\u19AE.ᜀ(sprᜠ, memoryStream2);
						spr_u19AE.ᜀ();
						memoryStream2.Close();
						spr\u1ABE.ᜁ().ᜀ(text, memoryStream2.ToArray(), true);
						memoryStream2.Dispose();
						num = 5;
						continue;
					}
					case 1:
					{
						string text;
						if (spr\u1ABE.ᜁ().ᜃ(text) != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_036D;
					case 4:
					{
						Dictionary<string, string>.ValueCollection.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						string text = enumerator.Current;
						num = 1;
						continue;
					}
					}
					IL_033E:
					num = 4;
					continue;
					goto IL_033E;
				}
				IL_036D:
				goto IL_00A4;
			}
			finally
			{
				Dictionary<string, string>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			IL_0380:
			sprἣ.ᜁ();
			sprἣ.ᜀ().ᜀ(A_1);
			List<Stream> list;
			list.Clear();
			return;
			IL_005B:
			count = A_0.Pages.Count;
			spr\u204A spr_u204A = this.ᜀ(A_0.DocumentInformation);
			sprἣ = this.ᜀ(spr_u204A);
			list = new List<Stream>();
			spr\u1ABE.ᜁ().ᜅ();
			num2 = 0;
			num = 0;
			goto IL_002C;
		}
		}
	}

	// Token: 0x06001CE4 RID: 7396 RVA: 0x001603A8 File Offset: 0x0015F3A8
	private void ᜁ(PdfDocumentBase A_0, Stream A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C3:
				num = 9;
				break;
			default:
				if (false)
				{
				}
				goto IL_005B;
			}
			int num2;
			List<Stream> list;
			PdfUnitConvertor pdfUnitConvertor;
			int num4;
			sprἣ sprἣ;
			int num6;
			int count;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
				{
					if (num2 >= list.Count)
					{
						num = 5;
						continue;
					}
					float num3 = pdfUnitConvertor.ConvertFromPixels((float)A_0.Pages[num4].RenderPage.ᜃ().Width, PdfGraphicsUnit.Point);
					float num5 = pdfUnitConvertor.ConvertFromPixels((float)A_0.Pages[num4].RenderPage.ᜃ().Height, PdfGraphicsUnit.Point);
					SizeF sizeF = new SizeF(num3, num5);
					spr\u2002 spr_u = new spr\u2002(list[num2]);
					sprᤔ sprᤔ = new sprᤔ();
					sprᤔ.ᜁ(true);
					spr\u2507 spr_u2 = new spr\u2507(spr_u, sprᤔ);
					spr\u24A6 spr_u24A = spr_u2.ᜀ(sizeF, false);
					spr\u250B spr_u250B = new spr\u250B(sizeF.Width, sizeF.Height);
					spr_u250B.ᜁ(spr_u24A);
					sprἣ.ᜀ(spr_u250B);
					num4++;
					list[num2].Dispose();
					list[num2] = null;
					num = 6;
					continue;
				}
				case 1:
				{
					if (num6 >= count)
					{
						num = 3;
						continue;
					}
					MemoryStream memoryStream = new MemoryStream();
					Image image = A_0.ᜀ(memoryStream, num6);
					memoryStream.Position = 0L;
					list.Add(memoryStream);
					image.Dispose();
					num6++;
					num = 2;
					continue;
				}
				case 2:
					goto IL_00D4;
				case 3:
				{
					Dictionary<string, string>.ValueCollection.Enumerator enumerator = spr\u1ABE.ᜁ().ᜆ().Values.GetEnumerator();
					num = 8;
					continue;
				}
				case 4:
					goto IL_00D4;
				case 5:
					goto IL_017E;
				case 6:
					try
					{
						GC.Collect();
						goto IL_00F6;
					}
					catch
					{
						goto IL_00F6;
					}
					goto IL_00A4;
					IL_00F6:
					num2++;
					num = 7;
					continue;
				case 7:
					goto IL_0159;
				case 8:
					goto IL_01A5;
				case 9:
					goto IL_0159;
				}
				goto IL_005B;
				IL_00D4:
				num = 1;
				continue;
				IL_0159:
				num = 0;
			}
			IL_00A4:
			if (true)
			{
			}
			spr\u1ABE.ᜁ().ᜄ();
			pdfUnitConvertor = new PdfUnitConvertor();
			num4 = 0;
			num2 = 0;
			goto IL_00C3;
			IL_017E:
			goto IL_0396;
			IL_01A5:
			try
			{
				num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						Dictionary<string, string>.ValueCollection.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						string text = enumerator.Current;
						num = 4;
						continue;
					}
					case 1:
						goto IL_0383;
					case 2:
						num = 1;
						continue;
					case 4:
					{
						string text;
						if (spr\u1ABE.ᜁ().ᜃ(text) != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					case 6:
					{
						string text;
						sprᜠ sprᜠ = (sprᜠ)spr\u1ABE.ᜁ().ᜃ(text);
						MemoryStream memoryStream2 = new MemoryStream();
						spr\u19AE spr_u19AE = spr\u19AE.ᜀ(sprᜠ, memoryStream2);
						spr_u19AE.ᜀ();
						memoryStream2.Close();
						spr\u1ABE.ᜁ().ᜀ(text, memoryStream2.ToArray(), true);
						memoryStream2.Dispose();
						num = 3;
						continue;
					}
					}
					IL_0354:
					num = 0;
					continue;
					goto IL_0354;
				}
				IL_0383:
				goto IL_00A4;
			}
			finally
			{
				Dictionary<string, string>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			IL_0396:
			sprἣ.ᜁ();
			sprἣ.ᜀ().ᜀ(A_1);
			list.Clear();
			return;
			IL_005B:
			count = A_0.Pages.Count;
			spr\u204A spr_u204A = this.ᜀ(A_0.DocumentInformation);
			sprἣ = this.ᜀ(spr_u204A);
			list = new List<Stream>();
			spr\u1ABE.ᜁ().ᜅ();
			num6 = 0;
			num = 4;
			goto IL_002C;
		}
		}
	}

	// Token: 0x06001CE5 RID: 7397 RVA: 0x00160780 File Offset: 0x0015F780
	private void ᜀ(PdfDocumentBase A_0, Stream A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C3:
				num = 9;
				break;
			default:
				if (false)
				{
				}
				goto IL_005B;
			}
			int num2;
			int num3;
			int count;
			List<Stream> list;
			PdfUnitConvertor pdfUnitConvertor;
			int num5;
			sprἣ sprἣ;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					goto IL_017E;
				case 1:
					goto IL_01A5;
				case 2:
				{
					Dictionary<string, string>.ValueCollection.Enumerator enumerator = spr\u1ABE.ᜁ().ᜆ().Values.GetEnumerator();
					num = 1;
					continue;
				}
				case 3:
					try
					{
						if (true)
						{
						}
						GC.Collect();
						goto IL_00F6;
					}
					catch
					{
						goto IL_00F6;
					}
					goto IL_00AC;
					IL_00F6:
					num2++;
					num = 4;
					continue;
				case 4:
					goto IL_0159;
				case 5:
					goto IL_00D4;
				case 6:
				{
					if (num3 >= count)
					{
						num = 2;
						continue;
					}
					MemoryStream memoryStream = new MemoryStream();
					Image image = A_0.ᜀ(memoryStream, num3);
					memoryStream.Position = 0L;
					list.Add(memoryStream);
					image.Dispose();
					num3++;
					num = 5;
					continue;
				}
				case 7:
				{
					if (num2 >= list.Count)
					{
						num = 0;
						continue;
					}
					Stream stream = list[num2];
					float num4 = pdfUnitConvertor.ConvertFromPixels((float)A_0.Pages[num5].RenderPage.ᜃ().Width, PdfGraphicsUnit.Point);
					float num6 = pdfUnitConvertor.ConvertFromPixels((float)A_0.Pages[num5].RenderPage.ᜃ().Height, PdfGraphicsUnit.Point);
					SizeF sizeF = new SizeF(num4, num6);
					spr\u2002 spr_u = new spr\u2002(stream);
					sprᤔ sprᤔ = new sprᤔ();
					sprᤔ.ᜁ(true);
					spr\u2507 spr_u2 = new spr\u2507(spr_u, sprᤔ);
					spr\u24A6 spr_u24A = spr_u2.ᜀ(sizeF, false);
					spr\u250B spr_u250B = new spr\u250B(sizeF.Width, sizeF.Height);
					spr_u250B.ᜁ(spr_u24A);
					sprἣ.ᜀ(spr_u250B);
					num5++;
					stream.Close();
					stream.Dispose();
					list[num2] = null;
					num = 3;
					continue;
				}
				case 8:
					goto IL_00D4;
				case 9:
					goto IL_0159;
				}
				goto IL_005B;
				IL_00D4:
				num = 6;
				continue;
				IL_0159:
				num = 7;
			}
			IL_00AC:
			spr\u1ABE.ᜁ().ᜄ();
			pdfUnitConvertor = new PdfUnitConvertor();
			num5 = 0;
			num2 = 0;
			goto IL_00C3;
			IL_017E:
			goto IL_039B;
			IL_01A5:
			try
			{
				num = 3;
				for (;;)
				{
					switch (num)
					{
					case 1:
					{
						string text;
						sprᜠ sprᜠ = (sprᜠ)spr\u1ABE.ᜁ().ᜃ(text);
						MemoryStream memoryStream2 = new MemoryStream();
						spr\u19AE spr_u19AE = spr\u19AE.ᜀ(sprᜠ, memoryStream2);
						spr_u19AE.ᜀ();
						memoryStream2.Close();
						spr\u1ABE.ᜁ().ᜀ(text, memoryStream2.ToArray(), true);
						memoryStream2.Dispose();
						num = 0;
						continue;
					}
					case 2:
						goto IL_0388;
					case 4:
					{
						Dictionary<string, string>.ValueCollection.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 5;
							continue;
						}
						string text = enumerator.Current;
						num = 6;
						continue;
					}
					case 5:
						num = 2;
						continue;
					case 6:
					{
						string text;
						if (spr\u1ABE.ᜁ().ᜃ(text) != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					}
					IL_0359:
					num = 4;
					continue;
					goto IL_0359;
				}
				IL_0388:
				goto IL_00AC;
			}
			finally
			{
				Dictionary<string, string>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			IL_039B:
			sprἣ.ᜁ();
			sprἣ.ᜀ().ᜀ(A_1);
			list.Clear();
			return;
			IL_005B:
			count = A_0.Pages.Count;
			spr\u204A spr_u204A = this.ᜀ(A_0.DocumentInformation);
			sprἣ = this.ᜀ(spr_u204A);
			list = new List<Stream>();
			spr\u1ABE.ᜁ().ᜅ();
			num3 = 0;
			num = 8;
			goto IL_002C;
		}
		}
	}

	// Token: 0x04001979 RID: 6521
	private const int ᜀ = 60;

	// Token: 0x0400197A RID: 6522
	private int ᜁ = 80;

	// Token: 0x0400197B RID: 6523
	private PdfDocumentBase ᜂ;
}
