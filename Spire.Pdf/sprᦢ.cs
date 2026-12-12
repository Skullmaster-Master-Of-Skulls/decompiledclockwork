using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x020003D6 RID: 982
internal class sprᦢ
{
	// Token: 0x06001742 RID: 5954 RVA: 0x00117A98 File Offset: 0x00116A98
	private sprᦢ()
	{
	}

	// Token: 0x06001743 RID: 5955 RVA: 0x00117AAC File Offset: 0x00116AAC
	public static Image ᜀ(string A_0, float A_1, float A_2, PdfImageType A_3)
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
		return sprᦢ.ᜀ(A_0, A_1, A_2, A_3, null);
	}

	// Token: 0x06001744 RID: 5956 RVA: 0x00117AF4 File Offset: 0x00116AF4
	public static Image ᜀ(string A_0, float A_1, float A_2, PdfImageType A_3, PdfStringFormat A_4)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0046:
				if (true)
				{
				}
				goto IL_0063;
			default:
				if (false)
				{
				}
				num2 = 1;
				break;
			}
			IL_0050:
			Type type;
			switch (num2)
			{
			case 0:
				try
				{
					A_1 = (float)Math.Ceiling((double)A_1);
					A_2 = (float)Math.Ceiling((double)A_2);
					sprᦢ.ᜅ = Rectangle.Empty;
					RichTextBox richTextBox = new RichTextBox();
					Image image;
					try
					{
						for (;;)
						{
							richTextBox.AutoSize = true;
							richTextBox.AcceptsTab = true;
							richTextBox.BorderStyle = BorderStyle.FixedSingle;
							richTextBox.BackColor = Color.FromArgb(255, Color.White);
							richTextBox.Rtf = string.Empty;
							richTextBox.ContentsResized += sprᦢ.ᜀ;
							richTextBox.Bounds = new Rectangle(0, 0, (int)A_1, 1);
							num2 = 26;
							for (;;)
							{
								float num3;
								float num4;
								switch (num2)
								{
								case 0:
								{
									bool flag;
									if (flag)
									{
										num2 = 25;
										continue;
									}
									goto IL_0378;
								}
								case 1:
									if (sprᦢ.ᜅ.IsEmpty)
									{
										num2 = 21;
										continue;
									}
									goto IL_01A3;
								case 2:
									num2 = 23;
									continue;
								case 3:
									if (A_1 != 0f)
									{
										num2 = 2;
										continue;
									}
									num2 = 24;
									continue;
								case 4:
								{
									PdfTextAlignment alignment;
									switch (alignment)
									{
									case PdfTextAlignment.Center:
									{
										richTextBox.SelectAll();
										richTextBox.SelectionAlignment = HorizontalAlignment.Center;
										bool flag = true;
										num2 = 14;
										continue;
									}
									case PdfTextAlignment.Right:
									{
										richTextBox.SelectAll();
										richTextBox.SelectionAlignment = HorizontalAlignment.Right;
										bool flag = true;
										num2 = 15;
										continue;
									}
									default:
										num2 = 16;
										continue;
									}
									break;
								}
								case 5:
									goto IL_03E4;
								case 6:
									richTextBox.WordWrap = false;
									num2 = 8;
									continue;
								case 7:
									if (A_4 != null)
									{
										num2 = 17;
										continue;
									}
									goto IL_0378;
								case 8:
									goto IL_02F7;
								case 9:
									num2 = 12;
									continue;
								case 10:
									num2 = 19;
									continue;
								case 11:
									goto IL_0378;
								case 12:
									if (A_4.WordWrap == PdfWordWrapType.None)
									{
										num2 = 6;
										continue;
									}
									goto IL_02F7;
								case 13:
									goto IL_021D;
								case 14:
									goto IL_021D;
								case 15:
									goto IL_021D;
								case 16:
									num2 = 13;
									continue;
								case 17:
								{
									bool flag = false;
									PdfTextAlignment alignment = A_4.Alignment;
									num2 = 4;
									continue;
								}
								case 18:
									num3 = (float)sprᦢ.ᜅ.Height;
									goto IL_03AF;
								case 19:
									num3 = A_2;
									goto IL_03AF;
								case 20:
									goto IL_01A3;
								case 21:
									sprᦢ.ᜀ(richTextBox, string.Empty);
									sprᦢ.ᜀ(richTextBox, A_0);
									num2 = 20;
									continue;
								case 22:
									if (A_2 > 0f)
									{
										num2 = 10;
										continue;
									}
									num2 = 18;
									continue;
								case 23:
									num4 = A_1;
									goto IL_02B0;
								case 24:
									num4 = 1f;
									goto IL_02B0;
								case 25:
								{
									string rtf = richTextBox.Rtf;
									sprᦢ.ᜀ(richTextBox, string.Empty);
									sprᦢ.ᜀ(richTextBox, rtf);
									num2 = 11;
									continue;
								}
								case 26:
									if (A_4 != null)
									{
										num2 = 9;
										continue;
									}
									goto IL_02F7;
								}
								break;
								IL_01A3:
								num2 = 7;
								continue;
								IL_021D:
								num2 = 0;
								continue;
								IL_02B0:
								A_1 = num4;
								num2 = 22;
								continue;
								IL_02F7:
								sprᦢ.ᜀ(richTextBox, A_0);
								num2 = 1;
								continue;
								IL_0378:
								num2 = 3;
								continue;
								IL_03AF:
								A_2 = num3;
								sprᱚ.SendMessage(richTextBox.Handle, 1228, new IntPtr(4), new IntPtr(4));
								image = sprᦢ.ᜀ(richTextBox, A_1, A_2, A_3);
								num2 = 5;
							}
						}
						IL_03E4:;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0421;
							case 2:
								((IDisposable)richTextBox).Dispose();
								num2 = 0;
								continue;
							}
							if (richTextBox == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_0421:;
					}
					return image;
				}
				finally
				{
					Monitor.Exit(type);
				}
				goto IL_042E;
			case 1:
				goto IL_0046;
			case 2:
				throw new ArgumentNullException(PdfNamedAction.b("揄\uf58f\uea91\ue093", num));
			}
			IL_0063:
			if (A_0 == null)
			{
				num2 = 2;
				goto IL_0050;
			}
			IL_042E:
			Monitor.Enter(type = sprᦢ.ᜄ);
			num2 = 0;
			goto IL_0050;
		}
		}
	}

	// Token: 0x06001745 RID: 5957 RVA: 0x00117F98 File Offset: 0x00116F98
	private static Image ᜀ(RichTextBox A_0, float A_1, float A_2, PdfImageType A_3)
	{
		int num = 3;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_004F;
			case 1:
				goto IL_008E;
			case 2:
			{
				if (A_3 == PdfImageType.Metafile)
				{
					num2 = 3;
					continue;
				}
				Image image = sprᦢ.ᜀ(A_0, A_1, A_2);
				num2 = 1;
				continue;
			}
			case 3:
			{
				Image image = sprᦢ.ᜁ(A_0, A_1, A_2);
				num2 = 0;
				continue;
			}
			case 4:
				goto IL_003C;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				Image image = null;
				num2 = 2;
			}
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\uf380\uea82\ue684\uef86\udd88\uee8a\uf58cﮎ펐ﲒ\ued94", num));
		IL_004F:
		goto IL_0098;
		IL_008E:
		if (true)
		{
		}
		IL_0098:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		default:
		{
			if (false)
			{
			}
			Image image;
			return image;
		}
		}
	}

	// Token: 0x06001746 RID: 5958 RVA: 0x00118064 File Offset: 0x00117064
	private static Image ᜁ(RichTextBox A_0, float A_1, float A_2)
	{
		int num = 14;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("ﺋ\ue78d\uf38f晴삓\uf395\ue097\uee99\ude9b\uf19d\ud89f", num));
			}
			break;
		}
		MemoryStream memoryStream = new MemoryStream();
		IntPtr intPtr = sprᱚ.CreateDC(PdfNamedAction.b("좋잍쎏슑\ud893힕솗", num), null, null, IntPtr.Zero);
		RectangleF rectangleF = new RectangleF(0f, 0f, A_1, A_2);
		Metafile metafile = new Metafile(memoryStream, intPtr, rectangleF, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
		Graphics graphics = Graphics.FromImage(metafile);
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		IntPtr hdc = graphics.GetHdc();
		sprᦢ.ᜀ(A_0, hdc, rectangleF);
		graphics.ReleaseHdc(hdc);
		graphics.Dispose();
		sprᱚ.DeleteDC(intPtr);
		memoryStream.Close();
		return metafile;
	}

	// Token: 0x06001747 RID: 5959 RVA: 0x00118140 File Offset: 0x00117140
	internal static Image ᜀ(sprb A_0, float A_1, float A_2)
	{
		int num = 7;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf784\uee86\uea88\ue38a\ud98c\uea8e\ue990\ue792힔\uf896\ue198", num));
			}
			break;
		}
		MemoryStream memoryStream = new MemoryStream();
		IntPtr intPtr = sprᱚ.CreateDC(PdfNamedAction.b("솄캆\uda88\udb8a소캎좐", num), null, null, IntPtr.Zero);
		A_0.RightMargin = (int)A_1 - 5;
		RectangleF rectangleF = new RectangleF(0f, 0f, A_1, A_2);
		Metafile metafile = new Metafile(memoryStream, intPtr, rectangleF, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
		Graphics graphics = Graphics.FromImage(metafile);
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		IntPtr hdc = graphics.GetHdc();
		sprᦢ.ᜀ(A_0, hdc, rectangleF);
		graphics.ReleaseHdc(hdc);
		graphics.Dispose();
		sprᱚ.DeleteDC(intPtr);
		memoryStream.Close();
		return metafile;
	}

	// Token: 0x06001748 RID: 5960 RVA: 0x00118228 File Offset: 0x00117228
	private static Image ᜀ(RichTextBox A_0, float A_1, float A_2)
	{
		int num = 13;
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
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("力\ue48c\uec8e戀잒\uf094\uef96\ued98\ud99a\uf29c\ue79e", num));
			}
			break;
		}
		RectangleF rectangleF = new RectangleF(0f, 0f, A_1, A_2);
		Bitmap bitmap = new Bitmap((int)A_1, (int)A_2);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		IntPtr hdc = graphics.GetHdc();
		sprᦢ.ᜀ(A_0, hdc, rectangleF);
		graphics.ReleaseHdc(hdc);
		graphics.Dispose();
		return bitmap;
	}

	// Token: 0x06001749 RID: 5961 RVA: 0x001182D0 File Offset: 0x001172D0
	private static void ᜀ(RichTextBox A_0, IntPtr A_1, RectangleF A_2)
	{
		int num = 5;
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
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf182\uec84\ue486\ue188\udf8a\ue88c\uf78e\ue590톒杖\uef96", num));
			}
			break;
		}
		spr\u2290 spr_u;
		spr_u.ᜀ = 0;
		spr_u.ᜁ = A_0.TextLength;
		float num2 = (float)sprᱚ.GetDeviceCaps(A_1, 88);
		float num3 = (float)sprᱚ.GetDeviceCaps(A_1, 90);
		RectangleF rectangleF = sprᦢ.ᜀ(A_2, num2, num3);
		sprỡ sprỡ;
		sprỡ.ᜀ = sprᦢ.ᜀ(rectangleF.Left);
		sprỡ.ᜁ = sprᦢ.ᜀ(rectangleF.Top);
		sprỡ.ᜂ = sprᦢ.ᜀ(rectangleF.Width);
		sprỡ.ᜃ = sprᦢ.ᜀ(rectangleF.Height);
		sprᡴ sprᡴ = new sprᡴ();
		sprᡴ.ᜄ = spr_u;
		sprᡴ.ᜀ = A_1;
		sprᡴ.ᜁ = A_1;
		sprᡴ.ᜂ = sprỡ;
		sprᡴ.ᜃ = sprỡ;
		IntPtr intPtr = new IntPtr(0);
		IntPtr intPtr2 = new IntPtr(0);
		sprᱚ.SendMessage(A_0.Handle, 1081, intPtr, intPtr2);
		intPtr2 = Marshal.AllocCoTaskMem(Marshal.SizeOf(sprᡴ));
		Marshal.StructureToPtr(sprᡴ, intPtr2, false);
		sprᱚ.SendMessage(A_0.Handle, 1081, intPtr, intPtr2);
		Marshal.FreeCoTaskMem(intPtr2);
		sprỡ sprỡ2 = new sprỡ(sprỡ.ᜀ, sprỡ.ᜁ, sprỡ.ᜂ, sprỡ.ᜃ);
		intPtr2 = Marshal.AllocCoTaskMem(Marshal.SizeOf(sprỡ2));
		Marshal.StructureToPtr(sprỡ2, intPtr2, false);
		sprᱚ.SendMessage(A_0.Handle, 1075, new IntPtr(0), intPtr2);
		Marshal.FreeCoTaskMem(intPtr2);
		intPtr = new IntPtr(0);
		intPtr2 = new IntPtr(0);
		sprᱚ.SendMessage(A_0.Handle, 1081, intPtr, intPtr2);
	}

	// Token: 0x0600174A RID: 5962 RVA: 0x001184C0 File Offset: 0x001174C0
	private static int ᜀ(int A_0)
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
		return (int)((float)A_0 * 1440f);
	}

	// Token: 0x0600174B RID: 5963 RVA: 0x00118504 File Offset: 0x00117504
	private static int ᜀ(float A_0)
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
		return (int)(A_0 * 1440f);
	}

	// Token: 0x0600174C RID: 5964 RVA: 0x00118548 File Offset: 0x00117548
	private static RectangleF ᜀ(RectangleF A_0, float A_1, float A_2)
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
		float num = A_0.X / A_1;
		float num2 = A_0.Y / A_2;
		float num3 = A_0.Width / A_1;
		float num4 = A_0.Height / A_2;
		return new RectangleF(num, num2, num3, num4);
	}

	// Token: 0x0600174D RID: 5965 RVA: 0x001185B4 File Offset: 0x001175B4
	public static bool ᜀ(string A_0)
	{
		int num = 9;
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
			A_0 = A_0.Trim(new char[] { '\0', '\r', '\n', ' ', '\t' });
			if (A_0.StartsWith(PdfNamedAction.b("ﲆ했力歷\ue98e", num)))
			{
				return A_0.EndsWith(PdfNamedAction.b("惘", num));
			}
			break;
		}
		return false;
	}

	// Token: 0x0600174E RID: 5966 RVA: 0x00118640 File Offset: 0x00117640
	private static void ᜀ(RichTextBox A_0, string A_1)
	{
		int num = 10;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_005E;
			case 1:
				goto IL_00C5;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 3:
				goto IL_003C;
			case 5:
				if (sprᦢ.ᜀ(A_1))
				{
					num2 = 0;
					continue;
				}
				goto IL_00D1;
			}
			goto IL_0031;
			IL_0034:
			num2 = 3;
			continue;
			IL_0031:
			if (A_0 == null)
			{
				goto IL_0034;
			}
			num2 = 2;
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("慎\ue389\uef8b\ue68d쒏\uf791\uec93\ue295\uda97\uf599\ue49b", num));
		IL_005E:
		A_0.Rtf = A_1;
		return;
		IL_00C5:
		throw new ArgumentNullException(PdfNamedAction.b("ﲇ\uef89\uf48b揄", num));
		IL_00D1:
		A_0.Text = A_1;
	}

	// Token: 0x0600174F RID: 5967 RVA: 0x00118728 File Offset: 0x00117728
	private static void ᜀ(object A_0, ContentsResizedEventArgs A_1)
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
			lock (sprᦢ.ᜄ)
			{
				sprᦢ.ᜅ = A_1.NewRectangle;
			}
			break;
		}
	}

	// Token: 0x06001750 RID: 5968 RVA: 0x00118798 File Offset: 0x00117798
	// Note: this type is marked as 'beforefieldinit'.
	static sprᦢ()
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
		sprᦢ.ᜄ = typeof(sprᦢ);
	}

	// Token: 0x0400173C RID: 5948
	private const int ᜀ = 1081;

	// Token: 0x0400173D RID: 5949
	private const int ᜁ = 1075;

	// Token: 0x0400173E RID: 5950
	private const int ᜂ = 1228;

	// Token: 0x0400173F RID: 5951
	private const int ᜃ = 4;

	// Token: 0x04001740 RID: 5952
	private static readonly Type ᜄ;

	// Token: 0x04001741 RID: 5953
	private static Rectangle ᜅ;
}
