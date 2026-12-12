using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using mshtml;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.HtmlConverter.Natives;
using Spire.Pdf.HtmlToPdf;

namespace Spire.Pdf.HtmlConverter
{
	// Token: 0x02000F38 RID: 3896
	[ToolboxItem(false)]
	public class HtmlConverter : UserControl, sprᬦ, spr\u2046, sprᨡ, sprᢡ, sprῲ
	{
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060073C9 RID: 29641 RVA: 0x005D9B40 File Offset: 0x005D8B40
		// (remove) Token: 0x060073CA RID: 29642 RVA: 0x005D9BD8 File Offset: 0x005D8BD8
		internal event spr\u17C2 ProcessUrlAction
		{
			add
			{
				for (;;)
				{
					spr\u17C2 spr_u17C = this.\u171D;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						spr\u17C2 spr_u17C2;
						switch (num)
						{
						case 0:
							goto IL_002D;
						case 1:
							return;
						case 2:
							if (spr_u17C == spr_u17C2)
							{
								num = 1;
								continue;
							}
							goto IL_002D;
						}
						break;
						IL_002D:
						spr_u17C2 = spr_u17C;
						spr\u17C2 spr_u17C3 = (spr\u17C2)Delegate.Combine(spr_u17C2, value);
						spr_u17C = Interlocked.CompareExchange<spr\u17C2>(ref this.\u171D, spr_u17C3, spr_u17C2);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
					}
				}
			}
			remove
			{
				for (;;)
				{
					spr\u17C2 spr_u17C = this.\u171D;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						spr\u17C2 spr_u17C2;
						switch (num)
						{
						case 0:
							goto IL_002D;
						case 1:
							if (spr_u17C == spr_u17C2)
							{
								num = 2;
								continue;
							}
							goto IL_002D;
						case 2:
							return;
						}
						break;
						IL_002D:
						spr_u17C2 = spr_u17C;
						spr\u17C2 spr_u17C3 = (spr\u17C2)Delegate.Remove(spr_u17C2, value);
						spr_u17C = Interlocked.CompareExchange<spr\u17C2>(ref this.\u171D, spr_u17C3, spr_u17C2);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 1;
							break;
						}
					}
				}
			}
		}

		// Token: 0x060073CB RID: 29643 RVA: 0x005D9C70 File Offset: 0x005D8C70
		public HtmlConverter()
		{
			this.ᜀ();
			this.\u171C.Location = new Point(0, 0);
			this.\u171C.ScriptErrorsSuppressed = true;
			this.\u171C.ScrollBarsEnabled = false;
			base.Size = this.\u171C.Size;
			this.\u171C.DocumentCompleted += this.ᜀ;
			this.\u171C.Navigating += this.ᜀ;
			this.\u171C.NewWindow += this.ᜀ;
			base.VScroll = true;
			base.HScroll = true;
			this.\u171E = new global::System.Windows.Forms.Timer();
			this.\u171E.Interval = 2000;
			this.\u171E.Tick += this.ᜀ;
		}

		// Token: 0x060073CC RID: 29644 RVA: 0x005D9D54 File Offset: 0x005D8D54
		private void ᜀ(object A_0, CancelEventArgs A_1)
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
			A_1.Cancel = true;
		}

		// Token: 0x060073CD RID: 29645 RVA: 0x005D9D98 File Offset: 0x005D8D98
		private void ᜀ(object A_0, EventArgs A_1)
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
			this.ᜑ = true;
			this.ᜌ();
			this.\u171E.Enabled = false;
		}

		// Token: 0x060073CE RID: 29646 RVA: 0x005D9DEC File Offset: 0x005D8DEC
		private void ᜀ(object A_0, WebBrowserNavigatingEventArgs A_1)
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
			this.\u171E.Stop();
		}

		// Token: 0x060073CF RID: 29647 RVA: 0x005D9E34 File Offset: 0x005D8E34
		public int Authenticate(ref IntPtr phwnd, ref IntPtr pszUsername, ref IntPtr pszPassword)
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
			IntPtr intPtr = Marshal.StringToCoTaskMemAuto(this.\u171A);
			IntPtr intPtr2 = Marshal.StringToCoTaskMemAuto(this.\u1716);
			pszUsername = intPtr;
			pszPassword = intPtr2;
			return 0;
		}

		// Token: 0x060073D0 RID: 29648 RVA: 0x005D9E98 File Offset: 0x005D8E98
		private Size ᜂ(Size A_0)
		{
			switch (0)
			{
			default:
			{
				SizeF sizeF;
				for (;;)
				{
					sizeF = A_0;
					float num = (float)this.\u1717.Width / (float)A_0.Width;
					float num2 = (float)this.\u1717.Height / (float)A_0.Height;
					AspectRatio aspectRatio = this.ᜎ;
					int num3 = 12;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num >= 1f)
							{
								if (true)
								{
								}
								num3 = 9;
								continue;
							}
							goto IL_0140;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01F8;
							default:
								goto IL_0188;
							}
							break;
						case 2:
							goto IL_01F8;
						case 3:
							if (num2 < 1f)
							{
								num3 = 5;
								continue;
							}
							goto IL_0224;
						case 4:
							if (num < 1f)
							{
								num3 = 2;
								continue;
							}
							goto IL_0224;
						case 5:
							goto IL_0140;
						case 6:
							goto IL_01A9;
						case 7:
							num3 = 6;
							continue;
						case 8:
							sizeF.Width *= num2;
							sizeF.Height *= num2;
							num3 = 13;
							continue;
						case 9:
							num3 = 3;
							continue;
						case 10:
							if (num2 < 1f)
							{
								num3 = 8;
								continue;
							}
							goto IL_0224;
						case 11:
							goto IL_0222;
						case 12:
							switch (aspectRatio)
							{
							case AspectRatio.KeepWidth:
								num3 = 4;
								continue;
							case AspectRatio.KeepHeight:
								num3 = 10;
								continue;
							case AspectRatio.FitPageSize:
								num3 = 0;
								continue;
							default:
								num3 = 7;
								continue;
							}
							break;
						case 13:
							goto IL_0113;
						}
						break;
						IL_0140:
						float num4 = Math.Min(num, num2);
						sizeF.Width *= num4;
						sizeF.Height *= num4;
						num3 = 1;
						continue;
						IL_01F8:
						sizeF.Width *= num;
						sizeF.Height *= num;
						num3 = 11;
					}
				}
				IL_0113:
				goto IL_0224;
				IL_0188:
				if (false)
				{
				}
				IL_01A9:
				IL_0222:
				IL_0224:
				return Size.Ceiling(sizeF);
			}
			}
		}

		// Token: 0x060073D1 RID: 29649 RVA: 0x005DA0D0 File Offset: 0x005D90D0
		private List<int[]> ᜁ(Size A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0109:
					if (num > num2)
					{
						goto IL_00BF;
					}
					num3 = 3;
					break;
				default:
					if (false)
					{
					}
					goto IL_004B;
				}
				List<int[]> list;
				int num4;
				for (;;)
				{
					IL_002C:
					switch (num3)
					{
					case 0:
						if (A_0.Height < num2)
						{
							num3 = 1;
							continue;
						}
						list.Add(new int[] { 0, num2 });
						num3 = 5;
						continue;
					case 1:
						goto IL_007D;
					case 2:
						list.Add(new int[]
						{
							num4,
							(num > num2) ? num2 : num
						});
						num3 = 4;
						continue;
					case 3:
						return list;
					case 4:
						goto IL_0109;
					case 5:
						goto IL_00BD;
					}
					goto IL_004B;
				}
				IL_007D:
				list.Add(new int[] { 0, A_0.Height });
				return list;
				IL_00BD:
				goto IL_00BF;
				IL_004B:
				num2 = 32767;
				num = A_0.Height;
				num4 = 0;
				list = new List<int[]>();
				num3 = 0;
				goto IL_002C;
				IL_00BF:
				num -= num2;
				num4 += num2;
				if (true)
				{
				}
				num3 = 2;
				goto IL_002C;
			}
			}
		}

		// Token: 0x060073D2 RID: 29650 RVA: 0x005DA208 File Offset: 0x005D9208
		private HtmlToPdfResult ᜀ(Image[] A_0)
		{
			int num = 5;
			ArrayList arrayList;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u171C.ReadyState != WebBrowserReadyState.Complete)
					{
						num = 3;
						continue;
					}
					goto IL_00B2;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						goto IL_00B2;
					}
					break;
				case 3:
					num = 4;
					continue;
				case 4:
					if (this.\u171C.ReadyState == WebBrowserReadyState.Interactive)
					{
						num = 2;
						continue;
					}
					Thread.Sleep(50);
					Application.DoEvents();
					if (true)
					{
					}
					num = 1;
					continue;
				case 6:
					goto IL_00C4;
				}
				IL_004C:
				num = 0;
				continue;
				goto IL_004C;
				IL_00B2:
				arrayList = this.ᜈ();
				num = 6;
			}
			IL_00C4:
			return new HtmlToPdfResult(A_0, arrayList, this.EnableHyperlinks ? this.ᜉ() : new ArrayList());
		}

		// Token: 0x060073D3 RID: 29651 RVA: 0x005DA2FC File Offset: 0x005D92FC
		public HtmlToPdfResult Convert(string url, ImageType type, int width, int height, AspectRatio aspectRatio)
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
			this.\u1719 = url;
			this.\u1717 = new Size(width, height);
			this.ᜎ = aspectRatio;
			this.ᜁ(height);
			this.ᜀ(width);
			Image[] array = this.ᜁ(url, type);
			return this.ᜀ(array);
		}

		// Token: 0x060073D4 RID: 29652 RVA: 0x005DA374 File Offset: 0x005D9374
		public HtmlToPdfResult Convert(string html, string baseurl, ImageType type, int width, int height, AspectRatio aspectRatio)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.\u1717 = new Size(width, height);
			this.ᜎ = aspectRatio;
			this.ᜁ(height);
			this.ᜀ(width);
			Image[] imagesFromString = this.GetImagesFromString(html, baseurl, type);
			return this.ᜀ(imagesFromString);
		}

		// Token: 0x060073D5 RID: 29653 RVA: 0x005DA3E8 File Offset: 0x005D93E8
		public HtmlToPdfResult Convert(string url, ImageType type, int width, int height, AspectRatio aspectRatio, string username, string password)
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
			this.\u1719 = url;
			this.\u1717 = new Size(width, height);
			this.\u171A = username;
			this.\u1716 = password;
			this.ᜎ = aspectRatio;
			this.ᜁ(height);
			this.ᜀ(width);
			Image[] array = this.ᜁ(url, type);
			return this.ᜀ(array);
		}

		// Token: 0x060073D6 RID: 29654 RVA: 0x005DA470 File Offset: 0x005D9470
		private Bitmap ᜑ()
		{
			Bitmap bitmap2;
			try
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
				Size size = this.ᜅ();
				Bitmap bitmap = new Bitmap(size.Width, size.Height);
				Graphics graphics = Graphics.FromImage(bitmap);
				IntPtr hdc = graphics.GetHdc();
				IntPtr hbitmap = bitmap.GetHbitmap();
				spr\u220B.SelectObject(hdc, hbitmap);
				this.ᜀ(hdc, true);
				bitmap2 = Image.FromHbitmap(hbitmap);
				spr\u220B.DeleteObject(hbitmap);
				graphics.ReleaseHdc(hdc);
				graphics.Dispose();
				bitmap.Dispose();
			}
			catch (Exception)
			{
				throw;
			}
			return bitmap2;
		}

		// Token: 0x060073D7 RID: 29655 RVA: 0x005DA52C File Offset: 0x005D952C
		private Bitmap ᜐ()
		{
			Bitmap bitmap2;
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜇ();
				Size size = this.ᜄ();
				Rectangle rectangle = new Rectangle(Point.Empty, this.ᜂ(size));
				Bitmap bitmap = new Bitmap(rectangle.Width, rectangle.Height);
				Graphics graphics = Graphics.FromImage(bitmap);
				IntPtr hdc = graphics.GetHdc();
				IntPtr hbitmap = bitmap.GetHbitmap();
				spr\u220B.SelectObject(hdc, hbitmap);
				spr\u220B.OleDraw(this.\u171C.Document.DomDocument, 1, hdc, ref rectangle);
				bitmap2 = Image.FromHbitmap(hbitmap);
				spr\u220B.DeleteObject(hbitmap);
				graphics.ReleaseHdc(hdc);
				graphics.Dispose();
				bitmap.Dispose();
			}
			catch (Exception)
			{
				throw;
			}
			if (true)
			{
			}
			return bitmap2;
		}

		// Token: 0x060073D8 RID: 29656 RVA: 0x005DA61C File Offset: 0x005D961C
		private Image ᜏ()
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.\u171C.ReadyState == WebBrowserReadyState.Complete)
					{
						num = 3;
						continue;
					}
					Thread.Sleep(50);
					Application.DoEvents();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0042;
				case 3:
					num = 4;
					continue;
				case 4:
					if (this.\u1718 == ImageType.Bitmap)
					{
						num = 2;
						continue;
					}
					goto IL_00B2;
				}
				IL_0044:
				num = 1;
				continue;
				goto IL_0044;
			}
			IL_0042:
			return this.ᜐ();
			IL_00B2:
			return this.ᜍ();
		}

		// Token: 0x060073D9 RID: 29657 RVA: 0x005DA6E4 File Offset: 0x005D96E4
		public Image ConvertToImage(string url, ImageType type)
		{
			int num = 11;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0034;
				case 2:
					goto IL_0090;
				case 3:
					if (url.Length != 0)
					{
						goto IL_00A6;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
				goto IL_0029;
				IL_002C:
				num2 = 0;
				continue;
				IL_0029:
				if (url == null)
				{
					goto IL_002C;
				}
				num2 = 3;
			}
			IL_0034:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("ﲈ力\ue18c", num));
			IL_0090:
			throw new ArgumentException(PdfNamedAction.b("ﲈ力\ue18c꾎벐뎒\ue694\ue396\ueb98\uf29a\uf39c\uf89e膠삢쒤즦覨얪슬\udbae醰톲킴鞶\udcb8횺춼쮾룀", num));
			IL_00A6:
			this.\u1719 = url;
			this.\u1718 = type;
			this.ᜑ = false;
			this.ᜐ = false;
			this.\u1715 = null;
			return this.ᜁ();
		}

		// Token: 0x060073DA RID: 29658 RVA: 0x005DA7C0 File Offset: 0x005D97C0
		public Image ConvertToImage(Stream stream, Encoding encoding, ImageType type)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				Image image;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (encoding == null)
						{
							num2 = 3;
							continue;
						}
						long position = stream.Position;
						image = null;
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_01A3;
					case 3:
						goto IL_018C;
					case 4:
						goto IL_0056;
					}
					if (stream == null)
					{
						num2 = 4;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_0056:
				throw new ArgumentNullException(PdfNamedAction.b("\uf684\uf386ﮈ\uee8a\uec8c\ue28e", num));
				IL_0149:
				throw new ArgumentNullException(PdfNamedAction.b("\ue084\ue986\uea88\ue48a\ue98c\ue68eﾐ\uf492", num));
				IL_018C:
				goto IL_0149;
				IL_01A3:
				try
				{
					num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0100;
						case 1:
							goto IL_00A3;
						case 2:
							stream.Position = 0L;
							num2 = 1;
							continue;
						}
						if (stream.CanSeek)
						{
							num2 = 2;
							continue;
						}
						IL_00A3:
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
							long num3 = stream.Length - stream.Position;
							byte[] array = new byte[num3];
							stream.Read(array, 0, array.Length);
							string @string = encoding.GetString(array);
							image = this.ᜀ(@string, type);
							break;
						}
						}
						num2 = 0;
					}
					IL_0100:
					goto IL_01A8;
				}
				finally
				{
					num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							long position;
							stream.Position = position;
							num2 = 1;
							continue;
						}
						case 1:
							goto IL_0146;
						}
						if (!stream.CanSeek)
						{
							break;
						}
						num2 = 0;
					}
					IL_0146:;
				}
				goto IL_0149;
				IL_01A8:
				if (true)
				{
				}
				return image;
			}
			}
		}

		// Token: 0x060073DB RID: 29659 RVA: 0x005DA990 File Offset: 0x005D9990
		public Image ConvertToImage(string url, ImageType type, int width)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ(width);
			return this.ConvertToImage(url, type);
		}

		// Token: 0x060073DC RID: 29660 RVA: 0x005DA9DC File Offset: 0x005D99DC
		public Image ConvertToImage(Stream stream, Encoding encoding, ImageType type, int width)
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
			this.ᜀ(width);
			return this.ConvertToImage(stream, encoding, type);
		}

		// Token: 0x060073DD RID: 29661 RVA: 0x005DAA28 File Offset: 0x005D9A28
		public Image ConvertToImage(string url, ImageType type, int width, int height)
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
			this.ᜁ(height);
			return this.ConvertToImage(url, type, width);
		}

		// Token: 0x060073DE RID: 29662 RVA: 0x005DAA74 File Offset: 0x005D9A74
		public Image ConvertToImage(string url, ImageType type, string username, string password)
		{
			int num = 4;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (url.Length == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A6;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0052;
					default:
						goto IL_008C;
					}
					break;
				case 2:
					goto IL_006A;
				case 3:
					if (true)
					{
					}
					break;
				}
				if (url == null)
				{
					num2 = 1;
					continue;
				}
				IL_0052:
				num2 = 0;
			}
			IL_006A:
			throw new ArgumentException(PdfNamedAction.b("\uf781\uf683\uea85ꢇ\ua789겋ﶍ\ue48f\ue091ﶓ\uf895ﾗ몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯ힱ\ud9b3욵첷쎹", num));
			IL_008C:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf781\uf683\uea85", num));
			IL_00A6:
			this.\u1719 = url;
			this.\u1718 = type;
			this.ᜑ = false;
			this.ᜐ = false;
			this.\u1715 = null;
			this.\u171A = username;
			this.\u1716 = password;
			return this.ᜁ();
		}

		// Token: 0x060073DF RID: 29663 RVA: 0x005DAB60 File Offset: 0x005D9B60
		public Image ConvertToImage(Stream stream, Encoding encoding, ImageType type, int width, int height)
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
			this.ᜁ(height);
			return this.ConvertToImage(stream, encoding, type, width);
		}

		// Token: 0x060073E0 RID: 29664 RVA: 0x005DABB0 File Offset: 0x005D9BB0
		public Image ConvertToImage(string url, ImageType type, int width, int height, AspectRatio aspectRatio)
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
			this.ᜎ = aspectRatio;
			return this.Convert(url, type, width, height, aspectRatio).RenderedImage;
		}

		// Token: 0x060073E1 RID: 29665 RVA: 0x005DAC08 File Offset: 0x005D9C08
		public Image ConvertToImage(string url, ImageType type, int width, string username, string password)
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
			this.ᜀ(width);
			this.\u171A = username;
			this.\u1716 = password;
			return this.ConvertToImage(url, type);
		}

		// Token: 0x060073E2 RID: 29666 RVA: 0x005DAC64 File Offset: 0x005D9C64
		public Image ConvertToImage(Stream stream, Encoding encoding, ImageType type, int width, int height, AspectRatio aspectRatio)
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
			this.ᜎ = aspectRatio;
			return this.ConvertToImage(stream, encoding, type, width, height);
		}

		// Token: 0x060073E3 RID: 29667 RVA: 0x005DACB4 File Offset: 0x005D9CB4
		public Image ConvertToImage(string url, ImageType type, int width, int height, string username, string password)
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
			this.ᜁ(height);
			this.\u171A = username;
			this.\u1716 = password;
			return this.ConvertToImage(url, type, width);
		}

		// Token: 0x060073E4 RID: 29668 RVA: 0x005DAD10 File Offset: 0x005D9D10
		public Image ConvertToImage(string url, ImageType type, int width, int height, AspectRatio aspectRatio, string username, string password)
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
			this.ᜎ = aspectRatio;
			this.\u171A = username;
			this.\u1716 = password;
			return this.ConvertToImage(url, type, width, height);
		}

		// Token: 0x060073E5 RID: 29669 RVA: 0x005DAD70 File Offset: 0x005D9D70
		private Metafile ᜎ()
		{
			Metafile metafile;
			for (;;)
			{
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					if (true)
					{
					}
					Size size = this.ᜅ();
					Bitmap bitmap = new Bitmap(1, 1);
					Graphics graphics = Graphics.FromImage(bitmap);
					IntPtr hdc = graphics.GetHdc();
					RectangleF rectangleF = new RectangleF(0f, 0f, (float)size.Width, (float)size.Height);
					metafile = new Metafile(memoryStream, hdc, rectangleF, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
					Graphics graphics2 = Graphics.FromImage(metafile);
					IntPtr hdc2 = graphics2.GetHdc();
					this.ᜊ();
					this.ᜀ(hdc2, false);
					graphics2.ReleaseHdc(hdc2);
					graphics2.Dispose();
					graphics.ReleaseHdc(hdc);
					graphics.Dispose();
					bitmap.Dispose();
				}
				catch (Exception)
				{
					throw;
				}
				finally
				{
					memoryStream.Close();
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00C9;
				}
			}
			IL_00C9:
			if (false)
			{
			}
			return metafile;
		}

		// Token: 0x060073E6 RID: 29670 RVA: 0x005DAE74 File Offset: 0x005D9E74
		private Metafile ᜍ()
		{
			Metafile metafile;
			for (;;)
			{
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					try
					{
						Size size = this.ᜄ();
						IntPtr intPtr = spr\u220B.CreateCompatibleDC(IntPtr.Zero);
						Rectangle rectangle = new Rectangle(Point.Empty, this.ᜂ(size));
						metafile = new Metafile(memoryStream, intPtr, rectangle, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
						Graphics graphics = Graphics.FromImage(metafile);
						IntPtr hdc = graphics.GetHdc();
						spr\u220B.OleDraw(this.\u171C.Document.DomDocument, 1, hdc, ref rectangle);
						graphics.ReleaseHdc(hdc);
						graphics.Dispose();
						spr\u220B.DeleteDC(intPtr);
					}
					catch (Exception)
					{
						throw;
					}
					if (true)
					{
					}
				}
				finally
				{
					memoryStream.Close();
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00AD;
				}
			}
			IL_00AD:
			if (false)
			{
			}
			return metafile;
		}

		// Token: 0x060073E7 RID: 29671 RVA: 0x005DAF5C File Offset: 0x005D9F5C
		[DispId(-5512)]
		public int CustomizeDownload()
		{
			INVOKE_PARAMS invoke_PARAMS;
			for (;;)
			{
				if (true)
				{
				}
				invoke_PARAMS = (INVOKE_PARAMS)1073776432;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (!this.\u1714)
						{
							num = 1;
							continue;
						}
						return (int)invoke_PARAMS;
					case 1:
						for (;;)
						{
							invoke_PARAMS |= INVOKE_PARAMS.DLCTL_NO_SCRIPTS;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							break;
						}
						IL_0064:
						if (false)
						{
						}
						num = 2;
						continue;
						goto IL_0064;
					case 2:
						return (int)invoke_PARAMS;
					}
					break;
				}
			}
			return (int)invoke_PARAMS;
		}

		// Token: 0x060073E8 RID: 29672 RVA: 0x005DAFE0 File Offset: 0x005D9FE0
		private void ᜌ()
		{
			int num = 4;
			for (;;)
			{
				HtmlElement htmlElement = this.ᜊ();
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (htmlElement != null)
						{
							num2 = 2;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						for (;;)
						{
							if (true)
							{
							}
							IHTMLElement ihtmlelement = (IHTMLElement)htmlElement.DomElement;
							IHTMLElement3 ihtmlelement2 = (IHTMLElement3)ihtmlelement;
							ihtmlelement.style.borderStyle = PdfNamedAction.b("\uec81\ueb83\ue885\ued87", num);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							break;
						}
						IL_0093:
						if (false)
						{
						}
						num2 = 1;
						continue;
						goto IL_0093;
					}
					break;
				}
			}
		}

		// Token: 0x060073E9 RID: 29673 RVA: 0x005DB094 File Offset: 0x005DA094
		protected override void Dispose(bool disposing)
		{
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜌ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0155;
				case 1:
					goto IL_0155;
				case 3:
					if (this.\u171C != null)
					{
						num = 7;
						continue;
					}
					goto IL_01DC;
				case 4:
					num = 0;
					continue;
				case 5:
					if (!this.\u171C.IsDisposed)
					{
						num = 6;
						continue;
					}
					goto IL_01DC;
				case 6:
					try
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 4;
							break;
						default:
							if (false)
							{
							}
							num = 5;
							break;
						}
						for (;;)
						{
							IntPtr iunknownForObject;
							switch (num)
							{
							case 0:
								Marshal.Release(iunknownForObject);
								num = 2;
								continue;
							case 1:
								if (iunknownForObject != IntPtr.Zero)
								{
									num = 0;
									continue;
								}
								goto IL_0126;
							case 2:
								goto IL_0126;
							case 3:
								goto IL_014A;
							case 4:
								this.\u171C.Stop();
								num = 6;
								continue;
							case 6:
								goto IL_00C9;
							}
							goto IL_00A1;
							IL_00C9:
							this.\u171C.DocumentCompleted -= this.ᜀ;
							iunknownForObject = Marshal.GetIUnknownForObject(this.\u171C);
							num = 1;
							continue;
							IL_00A1:
							if (this.\u171C.IsBusy)
							{
								goto IL_00AE;
							}
							goto IL_00C9;
							IL_0126:
							this.\u171C.Dispose();
							this.\u171C = null;
							this.ᜑ = true;
							num = 3;
						}
						IL_014A:
						goto IL_01DC;
					}
					catch
					{
						goto IL_01DC;
					}
					goto IL_0155;
				case 7:
					num = 5;
					continue;
				case 8:
					this.ᜌ.Dispose();
					this.ᜌ = null;
					num = 1;
					continue;
				}
				if (disposing)
				{
					num = 4;
					continue;
				}
				IL_0155:
				num = 3;
			}
			IL_01DC:
			base.Dispose(disposing);
		}

		// Token: 0x060073EA RID: 29674 RVA: 0x005DB294 File Offset: 0x005DA294
		private void ᜀ(MemoryStream A_0)
		{
			int num = 3;
			int num2 = 1;
			for (;;)
			{
				FileStream fileStream;
				switch (num2)
				{
				case 0:
					try
					{
						A_0.Position = 0L;
						byte[] array = new byte[A_0.Length];
						A_0.Read(array, 0, array.Length);
						fileStream.Write(array, 0, array.Length);
						return;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00C4;
							case 1:
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_00B0;
									}
								}
								IL_00B0:
								if (false)
								{
								}
								((IDisposable)fileStream).Dispose();
								num2 = 0;
								continue;
							}
							if (fileStream == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_00C4:;
					}
					goto IL_00C7;
				case 2:
					goto IL_003B;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				IL_00C7:
				fileStream = File.OpenWrite(PdfNamedAction.b("슀릂\ud984펆\uec88\ue68aﶌ펎\uf890ﺒ\uf494\uf096ﲘ떚\uf89c\uf29e잠", num));
				num2 = 0;
			}
			IL_003B:
			throw new ArgumentNullException(PdfNamedAction.b("\uec80\uf082", num));
		}

		// Token: 0x060073EB RID: 29675 RVA: 0x005DB3BC File Offset: 0x005DA3BC
		private Image ᜀ(string A_0, ImageType A_1)
		{
			int num = 16;
			int num2 = 1;
			Image[] imagesFromString;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (imagesFromString.Length <= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00D6;
				case 2:
					goto IL_00B8;
				case 3:
					goto IL_005A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BA;
				}
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					this.\u1719 = PdfNamedAction.b("\uef8d\uf28f\ufd91\ue193\ue295ꊗ\uf899\uf09bﾝ캟즡", num);
					this.\u1718 = A_1;
					this.ᜑ = false;
					this.ᜐ = false;
					this.\u1715 = A_0;
					imagesFromString = this.GetImagesFromString(A_0, "", A_1);
					num2 = 0;
				}
			}
			IL_005A:
			goto IL_00BA;
			IL_00B8:
			return null;
			IL_00BA:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue68d\ue48fﾑ\uf893", num));
			IL_00D6:
			return imagesFromString[0];
		}

		// Token: 0x060073EC RID: 29676 RVA: 0x005DB4A4 File Offset: 0x005DA4A4
		public Image FromString(string html, ImageType type, int width)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ(width);
			return this.ᜀ(html, type);
		}

		// Token: 0x060073ED RID: 29677 RVA: 0x005DB4F0 File Offset: 0x005DA4F0
		public Image FromString(string html, string baseUrl, ImageType type)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 16;
				Image image;
				for (;;)
				{
					Match match;
					string tempFileName;
					string text;
					switch (num2)
					{
					case 0:
						goto IL_040C;
					case 1:
						if (this.\u1719 == PdfNamedAction.b("\uef8d\uf28f\ufd91\ue193\ue295ꊗ\uf899\uf09bﾝ캟즡", num))
						{
							num2 = 24;
							continue;
						}
						goto IL_040C;
					case 2:
						this.\u171C.Navigate(this.\u1719);
						num2 = 9;
						continue;
					case 3:
						num2 = 15;
						continue;
					case 4:
						if (!this.ᜑ)
						{
							num2 = 30;
							continue;
						}
						goto IL_0510;
					case 5:
						goto IL_0510;
					case 6:
						num2 = 13;
						continue;
					case 7:
						num2 = 1;
						continue;
					case 8:
						goto IL_02C4;
					case 9:
						if (true)
						{
						}
						goto IL_02F8;
					case 10:
						goto IL_04A6;
					case 11:
						this.\u171C.Stop();
						num2 = 23;
						continue;
					case 12:
						goto IL_01A0;
					case 13:
						if (!Regex.IsMatch(baseUrl, PdfNamedAction.b("ꚍ뢏즑\uf593뮕\ue297\udb99놛쒝ﶟ說钣讥醧쮩膫풭\uf1af龱\ueeb3鶵\ue4b7\ue6b9醻\ue2bd鲿\uecc1駃\uecc5\uf2c7\ue3c9\uf3cb\ue1cdꯏ\ue2d1\uf8d3\ue4d5ꗗ臙\uecdb\uf3dd\ud9df菡짣鳥ꧧ쟩뛫헭\udfef췱컳뛵\udef7쟹ퟻ\udafd峿币⨃娅吇✉匋⼍渏㠑㌓㸕ㄗ㼙䄛㔝टᴡణԥ猧ᨩīᜭ儯ἱ丳眵ᔷ怹\u073bᄽ缿硁у恅畇慉桋ቍ\u0c4f籑ࡓ\u0a55畗ՙ絛⁝䩟䕡䱣佥䵧㝩䝫䝭佯", num)))
						{
							num2 = 17;
							continue;
						}
						goto IL_01A0;
					case 14:
						goto IL_0478;
					case 15:
						if (html.Length != 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_05D8;
					case 17:
						baseUrl = PdfNamedAction.b("\uef8d\uf28f\ufd91\ue193\ue295ꊗ\uf899\uf09bﾝ캟즡", num);
						num2 = 12;
						continue;
					case 18:
						if (this.\u1715 != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_040C;
					case 19:
						this.ᜋ().Write(this.\u1715);
						num2 = 0;
						continue;
					case 20:
						if (!(this.ᜊ() == null))
						{
							num2 = 7;
							continue;
						}
						Thread.Sleep(50);
						Application.DoEvents();
						num2 = 14;
						continue;
					case 21:
						if (!this.ᜐ)
						{
							num2 = 8;
							continue;
						}
						goto IL_05D8;
					case 22:
						if (this.ᜐ)
						{
							num2 = 5;
							continue;
						}
						Thread.Sleep(50);
						Application.DoEvents();
						num2 = 38;
						continue;
					case 23:
						goto IL_03DD;
					case 24:
						num2 = 18;
						continue;
					case 25:
						if (!base.IsDisposed)
						{
							num2 = 29;
							continue;
						}
						goto IL_05D8;
					case 26:
						if (!base.Created)
						{
							num2 = 35;
							continue;
						}
						goto IL_04A6;
					case 27:
						if (match != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_0123;
					case 28:
						goto IL_0123;
					case 29:
						num2 = 21;
						continue;
					case 30:
						num2 = 22;
						continue;
					case 31:
					{
						Group group = match.Groups[PdfNamedAction.b("욍햏펑킓즕첗\udb99\udb9b솝\ue79f\uf0a1\ueba3\uf3a5\uf8a7", num)];
						html = html.Insert(group.Index + group.Length, string.Format(PdfNamedAction.b("늍튏펑잓펕뢗튙캛\udb9d\ue69f龡蚣\udda5颧\ud7a9身邭", num), baseUrl));
						num2 = 28;
						continue;
					}
					case 32:
						try
						{
							File.Move(tempFileName, text);
							goto IL_0201;
						}
						catch (Exception)
						{
							File.Delete(tempFileName);
							throw new Exception(PdfNamedAction.b("춍ﾏﲑ\ue293\uf395\uea97\ue999\uf59b\uf19d캟芡\ue2a3장솧용즫쪭麯", num));
						}
						goto IL_01A0;
						try
						{
							try
							{
								for (;;)
								{
									IL_0201:
									StreamWriter streamWriter = new StreamWriter(text, false, Encoding.UTF8);
									try
									{
										streamWriter.Write(html);
									}
									finally
									{
										num2 = 2;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												((IDisposable)streamWriter).Dispose();
												num2 = 1;
												continue;
											case 1:
												goto IL_0259;
											}
											if (streamWriter == null)
											{
												break;
											}
											num2 = 0;
										}
										IL_0259:;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_0272;
									}
								}
								IL_0272:
								if (false)
								{
								}
								image = this.ConvertToImage(text, this.\u1718, this.\u1717.Width, this.\u1717.Height, this.ᜎ);
							}
							catch (Exception)
							{
								throw new Exception(PdfNamedAction.b("춍ﾏﲑ\ue293\uf395\uea97\ue999\uf59b\uf19d캟芡\ue2a3장솧용즫쪭麯", num));
							}
							return image;
						}
						finally
						{
							File.Delete(text);
						}
						goto IL_02C4;
					case 33:
						if (this.\u171C.Created)
						{
							num2 = 2;
							continue;
						}
						this.\u171C.CreateControl();
						Application.DoEvents();
						num2 = 36;
						continue;
					case 34:
						goto IL_0478;
					case 35:
						base.CreateControl();
						num2 = 10;
						continue;
					case 36:
						goto IL_04A6;
					case 37:
						if (this.\u171C.IsBusy)
						{
							num2 = 11;
							continue;
						}
						goto IL_03DD;
					case 38:
						goto IL_02F8;
					}
					if (this.\u171C != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_05D8;
					IL_0123:
					this.\u1719 = PdfNamedAction.b("\uef8d\uf28f\ufd91\ue193\ue295ꊗ\uf899\uf09bﾝ캟즡", num);
					this.\u1718 = type;
					this.ᜑ = false;
					this.ᜐ = false;
					this.\u1715 = html;
					num2 = 26;
					continue;
					IL_01A0:
					match = Regex.Match(html, PdfNamedAction.b("ꚍ꾏꺑\udc93펕\ud997\ude99쎛쪝\ue19f\ue5a1ﮣ\ue1a5盛\ue5a9嶺ﺭ躯\ueeb1袳\ueab5쮷邹\uf4bb\ufbbd膿蛁飃뗅\ue2c7釉鋋鋍\ueecf近ﻓ諕\ue6d7\uf3d9", num), RegexOptions.IgnoreCase);
					num2 = 27;
					continue;
					IL_02C4:
					num2 = 34;
					continue;
					IL_02F8:
					num2 = 4;
					continue;
					IL_03DD:
					image = null;
					tempFileName = Path.GetTempFileName();
					text = tempFileName + PdfNamedAction.b("ꂍ\uf88f\ue691煉歹", num);
					num2 = 32;
					continue;
					IL_040C:
					num2 = 37;
					continue;
					IL_0478:
					num2 = 20;
					continue;
					IL_04A6:
					num2 = 33;
					continue;
					IL_0510:
					num2 = 25;
				}
				return image;
				IL_05D8:
				return null;
			}
			}
		}

		// Token: 0x060073EE RID: 29678 RVA: 0x005DBB0C File Offset: 0x005DAB0C
		public Image FromString(string html, ImageType type, int width, int height)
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
			this.ᜁ(height);
			return this.FromString(html, type, width);
		}

		// Token: 0x060073EF RID: 29679 RVA: 0x005DBB58 File Offset: 0x005DAB58
		public Image FromString(string html, string baseUrl, ImageType type, int width)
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
			this.ᜀ(width);
			return this.FromString(html, baseUrl, type);
		}

		// Token: 0x060073F0 RID: 29680 RVA: 0x005DBBA4 File Offset: 0x005DABA4
		public Image FromString(string html, ImageType type, int width, int height, AspectRatio aspectRatio)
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
			this.ᜎ = aspectRatio;
			return this.FromString(html, type, width, height);
		}

		// Token: 0x060073F1 RID: 29681 RVA: 0x005DBBF4 File Offset: 0x005DABF4
		public Image FromString(string html, string baseUrl, ImageType type, int width, int height)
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
			this.ᜁ(height);
			return this.FromString(html, baseUrl, type, width);
		}

		// Token: 0x060073F2 RID: 29682 RVA: 0x005DBC44 File Offset: 0x005DAC44
		public Image FromString(string html, string baseUrl, ImageType type, int width, int height, AspectRatio aspectRatio)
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
			this.ᜎ = aspectRatio;
			return this.FromString(html, baseUrl, type, width, height);
		}

		// Token: 0x060073F3 RID: 29683 RVA: 0x005DBC94 File Offset: 0x005DAC94
		public Image FromString(string html, string baseUrl, ImageType type, int width, int height, AspectRatio aspectRatio, string username, string password)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜎ = aspectRatio;
			this.\u171A = username;
			this.\u1716 = password;
			return this.FromString(html, baseUrl, type, width, height);
		}

		// Token: 0x060073F4 RID: 29684 RVA: 0x005DBCF4 File Offset: 0x005DACF4
		private RectangleF ᜀ(HtmlElement A_0, bool A_1)
		{
			switch (0)
			{
			default:
			{
				float num;
				float num2;
				float num3;
				float num4;
				PdfUnitConvertor pdfUnitConvertor;
				for (;;)
				{
					num = (float)A_0.OffsetRectangle.Left;
					num2 = (float)A_0.OffsetRectangle.Top;
					num3 = (float)A_0.OffsetRectangle.Width;
					num4 = (float)A_0.OffsetRectangle.Height;
					pdfUnitConvertor = new PdfUnitConvertor();
					HtmlElement htmlElement = A_0.OffsetParent;
					int num5 = 1;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							if (A_1)
							{
								if (true)
								{
								}
								num5 = 2;
								continue;
							}
							goto IL_014A;
						case 1:
							goto IL_00B5;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0116;
							default:
								goto IL_012E;
							}
							break;
						case 3:
							num5 = 0;
							continue;
						case 4:
							if (!(htmlElement != null))
							{
								num5 = 3;
								continue;
							}
							num += (float)htmlElement.OffsetRectangle.Left;
							num2 += (float)htmlElement.OffsetRectangle.Top;
							htmlElement = htmlElement.OffsetParent;
							num5 = 5;
							continue;
						case 5:
							goto IL_0116;
						}
						break;
						IL_00B5:
						num5 = 4;
						continue;
						IL_0116:
						goto IL_00B5;
					}
				}
				IL_012E:
				if (false)
				{
				}
				RectangleF rectangleF = new RectangleF(num, num2, num3, num4);
				return pdfUnitConvertor.ConvertFromPixels(rectangleF, PdfGraphicsUnit.Point);
				IL_014A:
				return new RectangleF(num, num2, num3, num4);
			}
			}
		}

		// Token: 0x060073F5 RID: 29685 RVA: 0x005DBE60 File Offset: 0x005DAE60
		private HtmlDocument ᜋ()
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
			return this.\u171C.Document;
		}

		// Token: 0x060073F6 RID: 29686 RVA: 0x005DBEA8 File Offset: 0x005DAEA8
		private HtmlElement ᜊ()
		{
			HtmlDocument htmlDocument = this.ᜋ();
			if (htmlDocument != null)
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
					if (true)
					{
					}
					return htmlDocument.Body;
				}
			}
			return null;
		}

		// Token: 0x060073F7 RID: 29687 RVA: 0x005DBF00 File Offset: 0x005DAF00
		private ArrayList ᜉ()
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				ArrayList arrayList;
				for (;;)
				{
					arrayList = new ArrayList();
					HtmlDocument document = this.\u171C.Document;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00AA;
							default:
								goto IL_00CC;
							}
							break;
						case 1:
							if (document != null)
							{
								num2 = 3;
								continue;
							}
							return arrayList;
						case 2:
							goto IL_0095;
						case 3:
						{
							if (true)
							{
							}
							HtmlElementCollection links = document.Links;
							int num3 = 0;
							num2 = 4;
							continue;
						}
						case 4:
							goto IL_0095;
						case 5:
						{
							HtmlElementCollection links;
							int num3;
							if (num3 >= links.Count)
							{
								goto IL_00AA;
							}
							try
							{
								HtmlElement htmlElement = links[num3];
								RectangleF rectangleF = this.ᜀ(htmlElement, true);
								string attribute = htmlElement.GetAttribute(PdfNamedAction.b("\uef86ﮈ\uee8a\ueb8c", num));
								arrayList.Add(new spr\u1B7B(rectangleF, attribute));
								goto IL_006A;
							}
							catch (Exception)
							{
								goto IL_006A;
							}
							return arrayList;
							IL_006A:
							num3++;
							num2 = 2;
							continue;
						}
						}
						break;
						IL_0095:
						num2 = 5;
						continue;
						IL_00AA:
						num2 = 0;
					}
				}
				IL_00CC:
				if (false)
				{
				}
				return arrayList;
			}
			}
		}

		// Token: 0x060073F8 RID: 29688 RVA: 0x005DC044 File Offset: 0x005DB044
		public Image[] GetImagesFromString(string html, string baseUrl, ImageType type)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 12;
				Image[] array;
				for (;;)
				{
					Match match;
					string tempFileName;
					string text;
					switch (num2)
					{
					case 0:
						if (this.ᜐ)
						{
							num2 = 38;
							continue;
						}
						Thread.Sleep(50);
						Application.DoEvents();
						num2 = 7;
						continue;
					case 1:
						num2 = 36;
						continue;
					case 2:
						goto IL_0419;
					case 3:
						goto IL_0305;
					case 4:
						goto IL_0123;
					case 5:
						if (!base.IsDisposed)
						{
							num2 = 10;
							continue;
						}
						goto IL_05DB;
					case 6:
						if (!base.Created)
						{
							num2 = 34;
							continue;
						}
						goto IL_04B3;
					case 7:
						goto IL_0305;
					case 8:
						goto IL_03EC;
					case 9:
						if (this.\u171C.IsBusy)
						{
							num2 = 31;
							continue;
						}
						goto IL_03EC;
					case 10:
						num2 = 15;
						continue;
					case 11:
					{
						Group group = match.Groups[PdfNamedAction.b("삇쾉춋쪍쾏욑햓톕잗\udd99캛톝\uf59f\uf2a1", num)];
						html = html.Insert(group.Index + group.Length, string.Format(PdfNamedAction.b("뒇좉춋\udd8d햏늑\udc93쒕\udd97\udc99ꆛ벝\udb9f銡\ud9a3蒥隧", num), baseUrl));
						num2 = 4;
						continue;
					}
					case 13:
						num2 = 23;
						continue;
					case 14:
						goto IL_04B3;
					case 15:
						if (!this.ᜐ)
						{
							num2 = 27;
							continue;
						}
						goto IL_05DB;
					case 16:
						if (this.\u171C.Created)
						{
							num2 = 24;
							continue;
						}
						this.\u171C.CreateControl();
						Application.DoEvents();
						num2 = 14;
						continue;
					case 17:
						if (match != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_0123;
					case 18:
						if (!this.ᜑ)
						{
							num2 = 33;
							continue;
						}
						goto IL_051D;
					case 19:
						try
						{
							File.Move(tempFileName, text);
							goto IL_0209;
						}
						catch (Exception)
						{
							File.Delete(tempFileName);
							throw new Exception(PdfNamedAction.b("쮇\ue589\ue28b\uf88d\uf58f\ue091\ue793ﾕ\uf797\uf499벛\ud89d솟쮡좣쎥첧蒩", num));
						}
						goto IL_01A8;
						try
						{
							try
							{
								for (;;)
								{
									IL_0209:
									StreamWriter streamWriter = new StreamWriter(text, false, Encoding.UTF8);
									try
									{
										streamWriter.Write(html);
									}
									finally
									{
										num2 = 0;
										for (;;)
										{
											switch (num2)
											{
											case 1:
												goto IL_0261;
											case 2:
												((IDisposable)streamWriter).Dispose();
												num2 = 1;
												continue;
											}
											if (streamWriter == null)
											{
												break;
											}
											num2 = 2;
										}
										IL_0261:;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_027A;
									}
								}
								IL_027A:
								if (false)
								{
								}
								array = this.Convert(text, this.\u1718, this.\u1717.Width, this.\u1717.Height, this.ᜎ).Images;
							}
							catch (Exception)
							{
								throw new Exception(PdfNamedAction.b("쮇\ue589\ue28b\uf88d\uf58f\ue091\ue793ﾕ\uf797\uf499벛\ud89d솟쮡좣쎥첧蒩", num));
							}
							return array;
						}
						finally
						{
							File.Delete(text);
						}
						goto IL_02D1;
					case 20:
						if (this.\u1715 != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_0419;
					case 21:
						goto IL_0485;
					case 22:
						goto IL_04B3;
					case 23:
						if (!Regex.IsMatch(baseUrl, PdfNamedAction.b("ꂇꊉ힋\uef8d붏\ue891햓뮕슗잙잛꺝趟鮡얣讥튧\ueba9膫\uf4ad鮯\ueeb1\ue8b3鮵\ue4b7\ue6b9銻\ue3bd\ueabf\uf8c1\uedc3暈\ue7c7뇉ﳋ\ue2cd\ue2cf꿑迓\ue6d5\uf5d7\ue3d9뷛\uf3dd髟ꏡ짣볥폧엩폫퓭냯퓱짳\uddf5\udcf7\ua6f9ꃻ탽峿币⤃夅⤇琉☋⤍㠏㬑ㄓ䬕㌗㌙⌛㘝\u031f礡ᐣଥᄧ䬩ī吭焯ἱ渳വ\u1737Թػ總昿罁潃扅ᑇᙉ手ቍ\u0c4f网\u0b53睕♗灙筛癝䥟䝡㥣䵥䅧啩", num)))
						{
							num2 = 37;
							continue;
						}
						goto IL_01A8;
					case 24:
						this.\u171C.Navigate(this.\u1719);
						num2 = 3;
						continue;
					case 25:
						goto IL_0485;
					case 26:
						if (html.Length != 0)
						{
							num2 = 13;
							continue;
						}
						goto IL_05DB;
					case 27:
						goto IL_02D1;
					case 28:
						this.ᜋ().Write(this.\u1715);
						num2 = 2;
						continue;
					case 29:
						if (!(this.ᜊ() == null))
						{
							num2 = 1;
							continue;
						}
						Thread.Sleep(50);
						Application.DoEvents();
						num2 = 21;
						continue;
					case 30:
						num2 = 26;
						continue;
					case 31:
						this.\u171C.Stop();
						num2 = 8;
						continue;
					case 32:
						goto IL_01A8;
					case 33:
						num2 = 0;
						continue;
					case 34:
						if (true)
						{
						}
						base.CreateControl();
						num2 = 22;
						continue;
					case 35:
						num2 = 20;
						continue;
					case 36:
						if (this.\u1719 == PdfNamedAction.b("\ue987\ue889\ue38bﮍ\ue48fꢑ\uf693歹聯\uf499\uf79b", num))
						{
							num2 = 35;
							continue;
						}
						goto IL_0419;
					case 37:
						baseUrl = PdfNamedAction.b("\ue987\ue889\ue38bﮍ\ue48fꢑ\uf693歹聯\uf499\uf79b", num);
						num2 = 32;
						continue;
					case 38:
						goto IL_051D;
					}
					if (this.\u171C != null)
					{
						num2 = 30;
						continue;
					}
					goto IL_05DB;
					IL_0123:
					this.\u1719 = PdfNamedAction.b("\ue987\ue889\ue38bﮍ\ue48fꢑ\uf693歹聯\uf499\uf79b", num);
					this.\u1718 = type;
					this.ᜑ = false;
					this.ᜐ = false;
					this.\u1715 = html;
					num2 = 6;
					continue;
					IL_01A8:
					match = Regex.Match(html, PdfNamedAction.b("ꂇ떉낋욍햏펑킓즕첗\udb99\udb9b솝\ue79f\uf0a1\ueba3\uf3a5\uf8a7钩\uf0ab銭\uecaf솱麳ﺵﶷ\ufbb9\uf8bb\ue2bd뎿\ue8c1鿃飅铇\uf4c9釋\ue4cd賏\uecd1\ufdd3", num), RegexOptions.IgnoreCase);
					num2 = 17;
					continue;
					IL_02D1:
					num2 = 25;
					continue;
					IL_0305:
					num2 = 18;
					continue;
					IL_03EC:
					tempFileName = Path.GetTempFileName();
					text = tempFileName + PdfNamedAction.b("ꚇ\ue289\uf88b\ue38dﲏ", num);
					num2 = 19;
					continue;
					IL_0419:
					num2 = 9;
					continue;
					IL_0485:
					num2 = 29;
					continue;
					IL_04B3:
					num2 = 16;
					continue;
					IL_051D:
					num2 = 5;
				}
				return array;
				IL_05DB:
				return null;
			}
			}
		}

		// Token: 0x060073F9 RID: 29689 RVA: 0x005DC664 File Offset: 0x005DB664
		internal Image[] ᜁ(string A_0, ImageType A_1)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				List<Image> list;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01C8;
					case 1:
						goto IL_004C;
					case 2:
					{
						if (A_0.Length == 0)
						{
							num2 = 0;
							continue;
						}
						list = new List<Image>();
						this.ᜇ();
						Size size = this.ᜃ();
						this.\u1719 = A_0;
						this.\u1718 = A_1;
						this.ᜑ = false;
						this.ᜐ = false;
						this.\u1715 = null;
						List<int[]> list2 = this.ᜁ(size);
						List<int[]>.Enumerator enumerator = list2.GetEnumerator();
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_021C;
					}
					if (A_0 == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_004C:
				throw new ArgumentNullException(PdfNamedAction.b("\ue58f\ue091\uf893", num));
				IL_0176:
				throw new ArgumentException(PdfNamedAction.b("\ue58f\ue091\uf893뚕떗몙\uef9b\uea9d튟쮡쪣솥袧즩춫삭邯\udcb1\udbb3습颷\ud8b9\ud9bb麽ꖿ꿁듃닅뇇", num));
				IL_01C8:
				goto IL_0176;
				IL_021C:
				try
				{
					num2 = 5;
					for (;;)
					{
						int[] array;
						switch (num2)
						{
						case 0:
							goto IL_0163;
						case 1:
							num2 = 0;
							continue;
						case 2:
						{
							List<int[]>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 1;
								continue;
							}
							array = enumerator.Current;
							this.\u171C.Height = array[1];
							(this.\u171C.Document.DomDocument as IHTMLDocument2).parentWindow.scrollTo(0, array[0]);
							Size size;
							Image image = this.ᜀ(new Size(size.Width, array[1]));
							list.Add(image);
							num2 = 6;
							continue;
						}
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0132;
							default:
								if (false)
								{
								}
								this.ᜇ();
								num2 = 4;
								continue;
							}
							break;
						case 6:
							goto IL_0132;
						}
						IL_0081:
						num2 = 2;
						continue;
						goto IL_0081;
						IL_0132:
						List<int[]> list2;
						if (list2.IndexOf(array) == list2.Count - 1)
						{
							goto IL_0081;
						}
						num2 = 3;
					}
					IL_0163:
					goto IL_0221;
				}
				finally
				{
					List<int[]>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_0176;
				IL_0221:
				if (true)
				{
				}
				return list.ToArray();
			}
			}
		}

		// Token: 0x060073FA RID: 29690 RVA: 0x005DC8BC File Offset: 0x005DB8BC
		private ArrayList ᜈ()
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				ArrayList arrayList;
				PdfUnitConvertor pdfUnitConvertor;
				float num4;
				for (;;)
				{
					arrayList = new ArrayList();
					float num2 = 0f;
					pdfUnitConvertor = new PdfUnitConvertor();
					int num3 = 8;
					for (;;)
					{
						int num5;
						switch (num3)
						{
						case 0:
							goto IL_014B;
						case 1:
						{
							HtmlDocument document;
							if (document != null)
							{
								num3 = 4;
								continue;
							}
							return arrayList;
						}
						case 2:
							num3 = 3;
							continue;
						case 3:
							if (arrayList.Count == 0)
							{
								num3 = 6;
								continue;
							}
							num4 = pdfUnitConvertor.ConvertFromPixels((float)this.\u171C.Height, PdfGraphicsUnit.Point) - num2;
							arrayList.Add(num4);
							num3 = 10;
							continue;
						case 4:
							goto IL_03B2;
						case 5:
							goto IL_007E;
						case 6:
							goto IL_00A3;
						case 7:
						{
							HtmlDocument document;
							if (num5 >= document.All.Count)
							{
								num3 = 2;
								continue;
							}
							try
							{
								for (;;)
								{
									HtmlElement htmlElement = document.All[num5];
									num3 = 9;
									for (;;)
									{
										string pageBreakAfter;
										IHTMLElement2 ihtmlelement;
										switch (num3)
										{
										case 0:
											if (pageBreakAfter.Trim().ToLower() == PdfNamedAction.b("\ue080\uef82\uf284\ue686\uf088\uf88a", num))
											{
												num3 = 4;
												continue;
											}
											goto IL_039B;
										case 1:
											num3 = 0;
											continue;
										case 2:
											num3 = 5;
											continue;
										case 3:
										{
											ihtmlelement = htmlElement.DomElement as IHTMLElement2;
											string pageBreakBefore = ihtmlelement.currentStyle.pageBreakBefore;
											num3 = 7;
											continue;
										}
										case 4:
											for (;;)
											{
												switch ((1 == 1) ? 1 : 0)
												{
												case 0:
												case 2:
													break;
												default:
													goto IL_023A;
												}
											}
											IL_023A:
											if (false)
											{
											}
											num4 = pdfUnitConvertor.ConvertFromPixels(this.ᜀ(htmlElement, false).Bottom, PdfGraphicsUnit.Point) - num2;
											arrayList.Add(num4);
											num2 += num4;
											num3 = 8;
											continue;
										case 5:
										{
											string pageBreakBefore;
											if (pageBreakBefore.Trim().ToLower() == PdfNamedAction.b("\ue080\uef82\uf284\ue686\uf088\uf88a", num))
											{
												num3 = 11;
												continue;
											}
											goto IL_0331;
										}
										case 6:
											if (pageBreakAfter != null)
											{
												num3 = 1;
												continue;
											}
											goto IL_039B;
										case 7:
										{
											string pageBreakBefore;
											if (pageBreakBefore != null)
											{
												num3 = 2;
												continue;
											}
											goto IL_0331;
										}
										case 8:
											goto IL_039B;
										case 9:
											if (htmlElement.DomElement is HtmlElement)
											{
												num3 = 3;
												continue;
											}
											goto IL_039B;
										case 10:
											goto IL_03A7;
										case 11:
											num4 = pdfUnitConvertor.ConvertFromPixels(this.ᜀ(htmlElement, false).Top, PdfGraphicsUnit.Point) - num2;
											arrayList.Add(num4);
											num2 += num4;
											num3 = 12;
											continue;
										case 12:
											goto IL_0331;
										}
										break;
										IL_0331:
										pageBreakAfter = ihtmlelement.currentStyle.pageBreakAfter;
										num3 = 6;
										continue;
										IL_039B:
										num3 = 10;
									}
								}
								IL_03A7:
								goto IL_00A5;
							}
							catch
							{
								goto IL_00A5;
							}
							goto IL_03B2;
							IL_00A5:
							num5++;
							num3 = 0;
							continue;
						}
						case 8:
						{
							if (!this.AutoDetectPageBreak)
							{
								num3 = 5;
								continue;
							}
							HtmlDocument document = this.\u171C.Document;
							num3 = 1;
							continue;
						}
						case 9:
							goto IL_014B;
						case 10:
							return arrayList;
						}
						break;
						IL_014B:
						num3 = 7;
						continue;
						IL_03B2:
						num5 = 0;
						num3 = 9;
					}
				}
				IL_007E:
				if (true)
				{
				}
				num4 = pdfUnitConvertor.ConvertFromPixels((float)this.\u171C.Height, PdfGraphicsUnit.Point);
				arrayList.Add(num4);
				return arrayList;
				IL_00A3:
				num4 = pdfUnitConvertor.ConvertFromPixels((float)this.\u171C.Height, PdfGraphicsUnit.Point);
				arrayList.Add(num4);
				return arrayList;
			}
			}
		}

		// Token: 0x060073FB RID: 29691 RVA: 0x005DCCAC File Offset: 0x005DBCAC
		private void ᜇ()
		{
			int num = 16;
			int num2 = 12;
			for (;;)
			{
				DateTime now2;
				switch (num2)
				{
				case 0:
					goto IL_015A;
				case 1:
					num2 = 26;
					continue;
				case 2:
					if (!this.ᜐ)
					{
						num2 = 24;
						continue;
					}
					return;
				case 3:
					if (this.\u171A != null)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					goto IL_029C;
				case 4:
					base.CreateControl();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0129;
					default:
						if (false)
						{
						}
						num2 = 32;
						continue;
					}
					break;
				case 5:
					if (!(this.ᜊ() == null))
					{
						num2 = 8;
						continue;
					}
					Thread.Sleep(60);
					Application.DoEvents();
					num2 = 35;
					continue;
				case 6:
					goto IL_012E;
				case 7:
					goto IL_0129;
				case 8:
					num2 = 31;
					continue;
				case 9:
				{
					DateTime now = DateTime.Now;
					TimeSpan timeSpan = now - now2;
					num2 = 34;
					continue;
				}
				case 10:
					if (!base.IsDisposed)
					{
						num2 = 28;
						continue;
					}
					return;
				case 11:
					goto IL_00ED;
				case 13:
					if (this.ᜐ)
					{
						num2 = 19;
						continue;
					}
					Thread.Sleep(50);
					Application.DoEvents();
					num2 = 16;
					continue;
				case 14:
					num2 = 21;
					continue;
				case 15:
					if (this.\u171C.Created)
					{
						num2 = 14;
						continue;
					}
					this.\u171C.CreateControl();
					Application.DoEvents();
					num2 = 0;
					continue;
				case 16:
					if (this.ᜟ > 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_00ED;
				case 17:
					goto IL_029C;
				case 18:
					if (!this.ᜑ)
					{
						num2 = 22;
						continue;
					}
					goto IL_0185;
				case 19:
					goto IL_0185;
				case 20:
					this.\u171C.Stop();
					num2 = 7;
					continue;
				case 21:
					if (this.\u171C.IsBusy)
					{
						num2 = 20;
						continue;
					}
					goto IL_020D;
				case 22:
					num2 = 13;
					continue;
				case 23:
					if (this.\u1715 != null)
					{
						num2 = 25;
						continue;
					}
					return;
				case 24:
					num2 = 6;
					continue;
				case 25:
					this.ᜋ().Write(this.\u1715);
					num2 = 33;
					continue;
				case 26:
					if (this.\u171A != string.Empty)
					{
						num2 = 30;
						continue;
					}
					goto IL_029C;
				case 27:
					num2 = 23;
					continue;
				case 28:
					num2 = 2;
					continue;
				case 29:
					goto IL_0208;
				case 30:
				{
					Missing value = Missing.Value;
					this.\u171C.Navigate(PdfNamedAction.b("\uef8d\uf28f\ufd91\ue193\ue295ꊗ\uf899\uf09bﾝ캟즡", num));
					num2 = 17;
					continue;
				}
				case 31:
					if (this.\u1719 == PdfNamedAction.b("\uef8d\uf28f\ufd91\ue193\ue295ꊗ\uf899\uf09bﾝ캟즡", num))
					{
						num2 = 27;
						continue;
					}
					return;
				case 32:
					goto IL_015A;
				case 33:
					return;
				case 34:
				{
					TimeSpan timeSpan;
					if (timeSpan.TotalMilliseconds > (double)this.ᜟ)
					{
						num2 = 29;
						continue;
					}
					goto IL_00ED;
				}
				case 35:
					goto IL_012E;
				}
				if (!base.Created)
				{
					num2 = 4;
					continue;
				}
				goto IL_015A;
				IL_00ED:
				num2 = 18;
				continue;
				IL_012E:
				num2 = 5;
				continue;
				IL_015A:
				num2 = 15;
				continue;
				IL_0185:
				num2 = 10;
				continue;
				IL_020D:
				num2 = 3;
				continue;
				IL_0129:
				goto IL_020D;
				IL_029C:
				this.\u171C.Navigate(this.\u1719, false);
				now2 = DateTime.Now;
				num2 = 11;
			}
			IL_0208:
			throw new TimeoutException(PdfNamedAction.b("잍\ue48f늑ﶓ\ue595뢗\uee99\uf59b\uf39d얟춡톣튥袧\udea9쎫躭\udcaf\uddb1햳튵颷특좻펽겿\uecc1", num));
		}

		// Token: 0x060073FC RID: 29692 RVA: 0x005DD0EC File Offset: 0x005DC0EC
		private void ᜀ(object A_0, WebBrowserDocumentCompletedEventArgs A_1)
		{
			int num = 4;
			for (;;)
			{
				string absoluteUri = A_1.Url.AbsoluteUri;
				int num2 = 5;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num2)
					{
					case 0:
						if (flag)
						{
							num2 = 6;
							continue;
						}
						return;
					case 1:
						flag2 = false;
						goto IL_00F9;
					case 2:
						flag2 = absoluteUri.Length > 0;
						goto IL_00F9;
					case 3:
						return;
					case 4:
						if (absoluteUri == this.\u1719)
						{
							num2 = 7;
							continue;
						}
						num2 = 1;
						continue;
					case 5:
						if (!(absoluteUri != PdfNamedAction.b("\ue381\ue683\ue985ﶇﺉ뚋\uec8dﲏ\uf391望ﶕ", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_00AF;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						default:
							if (false)
							{
							}
							this.\u171E.Start();
							num2 = 3;
							continue;
						}
						break;
					case 7:
						goto IL_00AF;
					case 8:
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					break;
					IL_00AF:
					num2 = 2;
					continue;
					IL_00F9:
					flag = flag2;
					num2 = 0;
				}
			}
		}

		// Token: 0x060073FD RID: 29693 RVA: 0x005DD214 File Offset: 0x005DC214
		private void ᜀ(IntPtr A_0, bool A_1)
		{
			uint num;
			for (;;)
			{
				if (true)
				{
				}
				for (;;)
				{
					num = 44U;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0041;
						case 1:
							num |= 16U;
							num2 = 0;
							continue;
						case 2:
							if (A_1)
							{
								num2 = 1;
								continue;
							}
							goto IL_0043;
						}
						break;
					}
				}
				IL_0043:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0059;
				}
				IL_0041:
				goto IL_0043;
			}
			IL_0059:
			if (false)
			{
			}
			spr\u220B.SendMessage(this.\u171C.Handle, 791U, (uint)(int)A_0, num);
		}

		// Token: 0x060073FE RID: 29694 RVA: 0x005DD2A8 File Offset: 0x005DC2A8
		public int QueryService(ref Guid guidService, ref Guid riid, out IntPtr ppvObject)
		{
			for (;;)
			{
				int num = guidService.CompareTo(HtmlConverter.ᜍ);
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = riid.CompareTo(HtmlConverter.ᜍ);
						num2 = 2;
						continue;
					case 1:
						goto IL_007A;
					case 2:
						if (num == 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_007C;
					case 3:
						if (num == 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_007C;
					}
					break;
				}
			}
			IL_007A:
			ppvObject = Marshal.GetComInterfaceForObject(this, typeof(sprᢡ));
			return 0;
			IL_007C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007A;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				ppvObject = 0;
				return -2146697199;
			}
		}

		// Token: 0x060073FF RID: 29695 RVA: 0x005DD364 File Offset: 0x005DC364
		private void ᜆ()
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
			this.ᜑ = false;
			this.ᜐ = false;
			this.ᜎ = AspectRatio.None;
		}

		// Token: 0x06007400 RID: 29696 RVA: 0x005DD3B4 File Offset: 0x005DC3B4
		private Size ᜅ()
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int width;
				int num;
				for (;;)
				{
					HtmlElement htmlElement = this.ᜊ();
					width = htmlElement.ScrollRectangle.Width;
					num = Math.Max(htmlElement.ScrollRectangle.Height, this.\u171C.Height);
					int num2 = SystemInformation.VerticalScrollBarWidth + width + 2;
					int num3 = SystemInformation.HorizontalScrollBarHeight + num + 2;
					int num4 = 2;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (this.\u171C.Width != num2)
							{
								num4 = 1;
								continue;
							}
							goto IL_012C;
						case 1:
							goto IL_00F3;
						case 2:
							if (this.\u171C.Height != num3)
							{
								num4 = 5;
								continue;
							}
							goto IL_00CD;
						case 3:
							goto IL_00CB;
						case 4:
							goto IL_00CD;
						case 5:
							this.\u171C.Height = num3;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F3;
							default:
								if (false)
								{
								}
								num4 = 4;
								continue;
							}
							break;
						}
						break;
						IL_00CD:
						num4 = 0;
						continue;
						IL_00F3:
						this.\u171C.Width = num2;
						num4 = 3;
					}
				}
				IL_00CB:
				IL_012C:
				return new Size(width, num);
			}
			}
		}

		// Token: 0x06007401 RID: 29697 RVA: 0x005DD4F4 File Offset: 0x005DC4F4
		private Size ᜄ()
		{
			switch (0)
			{
			default:
			{
				Size size;
				int num2;
				Size u;
				for (;;)
				{
					HtmlElement htmlElement = this.ᜊ();
					size = new Size(this.\u171C.Width, this.\u171C.Height);
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 6;
							continue;
						case 1:
						{
							if (htmlElement == null)
							{
								num = 7;
								continue;
							}
							int width = htmlElement.ScrollRectangle.Width;
							num2 = Math.Max(htmlElement.ScrollRectangle.Height, this.\u171C.Height);
							base.Width = width;
							base.Height = num2;
							this.\u171C.Width = width;
							this.\u171C.Height = num2;
							size = new Size(width, num2);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return size;
							default:
								if (false)
								{
								}
								num = 5;
								continue;
							}
							break;
						}
						case 2:
							u.Width = base.Width;
							this.\u1717.Width = u.Width;
							num = 4;
							continue;
						case 3:
							return size;
						case 4:
							goto IL_01C3;
						case 5:
							if (this.EnableHyperlinks)
							{
								num = 0;
								continue;
							}
							return size;
						case 6:
							if (size.Height >= 32767)
							{
								num = 3;
								continue;
							}
							new PdfUnitConvertor();
							u = this.\u1717;
							if (true)
							{
							}
							num = 9;
							continue;
						case 7:
							return size;
						case 8:
							goto IL_01FE;
						case 9:
							if (u.Width > base.Width)
							{
								num = 2;
								continue;
							}
							goto IL_01C3;
						case 10:
						{
							int width;
							this.\u171C.Width = ((u.Width <= 0) ? width : u.Width);
							num = 8;
							continue;
						}
						}
						break;
						IL_01C3:
						num = 10;
					}
				}
				return size;
				IL_01FE:
				this.\u171C.Height = ((u.Height <= 0) ? num2 : u.Height);
				return new Size(this.\u171C.Width, this.\u171C.Height);
			}
			}
		}

		// Token: 0x06007402 RID: 29698 RVA: 0x005DD740 File Offset: 0x005DC740
		private Size ᜃ()
		{
			switch (0)
			{
			default:
			{
				Size size;
				for (;;)
				{
					HtmlElement htmlElement = this.ᜊ();
					size = new Size(this.\u171C.Width, this.\u171C.Height);
					int num = 7;
					for (;;)
					{
						Size size2;
						switch (num)
						{
						case 0:
							goto IL_0090;
						case 1:
							goto IL_0100;
						case 2:
							return size;
						case 3:
							if (!this.EnableHyperlinks)
							{
								num = 6;
								continue;
							}
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0100;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 4:
						{
							int num2;
							int num3;
							if (num2 > num3)
							{
								num = 1;
								continue;
							}
							goto IL_0090;
						}
						case 5:
							size2 = this.ᜄ();
							goto IL_0102;
						case 6:
							size2 = this.ᜅ();
							goto IL_0102;
						case 7:
							if (htmlElement != null)
							{
								num = 8;
								continue;
							}
							return size;
						case 8:
						{
							int width = htmlElement.ScrollRectangle.Width;
							int num3 = Math.Max(htmlElement.ScrollRectangle.Height, this.\u171C.Height);
							int verticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
							int num2 = SystemInformation.HorizontalScrollBarHeight + num3 + 2;
							num = 4;
							continue;
						}
						}
						break;
						IL_0090:
						num = 5;
						continue;
						IL_0100:
						num = 3;
						continue;
						IL_0102:
						size = size2;
						this.\u171C.ClientSize = size;
						num = 2;
					}
				}
				return size;
			}
			}
		}

		// Token: 0x06007403 RID: 29699 RVA: 0x005DD8C4 File Offset: 0x005DC8C4
		private void ᜁ(int A_0)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					base.Height = A_0;
					this.\u1717.Height = A_0;
					goto IL_0045;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					}
					goto Block_2;
				}
				if (A_0 > 0)
				{
					num = 0;
					continue;
				}
				return;
				IL_0045:
				num = 2;
			}
			Block_2:
			if (false)
			{
			}
		}

		// Token: 0x06007404 RID: 29700 RVA: 0x005DD948 File Offset: 0x005DC948
		private void ᜂ()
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
		}

		// Token: 0x06007405 RID: 29701 RVA: 0x005DD984 File Offset: 0x005DC984
		private void ᜀ(int A_0)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					}
					goto Block_2;
				case 2:
					base.Width = A_0;
					this.\u1717.Width = A_0;
					goto IL_0045;
				}
				if (A_0 > 0)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				return;
				IL_0045:
				num = 0;
			}
			Block_2:
			if (false)
			{
			}
		}

		// Token: 0x06007406 RID: 29702 RVA: 0x005DDA08 File Offset: 0x005DCA08
		int sprᬦ.EnableModeless(int fEnable)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return 0;
		}

		// Token: 0x06007407 RID: 29703 RVA: 0x005DDA44 File Offset: 0x005DCA44
		void sprᬦ.GetDropTarget(IntPtr pDropTarget, out IntPtr ppDropTarget)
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
			ppDropTarget = IntPtr.Zero;
		}

		// Token: 0x06007408 RID: 29704 RVA: 0x005DDA8C File Offset: 0x005DCA8C
		int sprᬦ.GetExternal(ref object ppDispatch)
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
			ppDispatch = this;
			return 0;
		}

		// Token: 0x06007409 RID: 29705 RVA: 0x005DDACC File Offset: 0x005DCACC
		int sprᬦ.GetHostInfo(ref DOCHOSTUIINFO pInfo)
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
			pInfo.dwFlags |= 28U;
			pInfo.dwDoubleClick = 0U;
			pInfo.cbSize = (uint)Marshal.SizeOf(pInfo);
			return 0;
		}

		// Token: 0x0600740A RID: 29706 RVA: 0x005DDB34 File Offset: 0x005DCB34
		int sprᬦ.GetOptionKeyPath(ref string pchKey, uint dw)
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
			return 0;
		}

		// Token: 0x0600740B RID: 29707 RVA: 0x005DDB70 File Offset: 0x005DCB70
		int sprᬦ.HideUI()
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
			return 0;
		}

		// Token: 0x0600740C RID: 29708 RVA: 0x005DDBAC File Offset: 0x005DCBAC
		int sprᬦ.OnDocWindowActivate(int fActivate)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return 0;
		}

		// Token: 0x0600740D RID: 29709 RVA: 0x005DDBE8 File Offset: 0x005DCBE8
		int sprᬦ.OnFrameWindowActivate(int fActivate)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return 0;
		}

		// Token: 0x0600740E RID: 29710 RVA: 0x005DDC24 File Offset: 0x005DCC24
		int sprᬦ.ResizeBorder(ref sprᨎ prcBorder, IntPtr pUIWindow, int fRameWindow)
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
			return 0;
		}

		// Token: 0x0600740F RID: 29711 RVA: 0x005DDC60 File Offset: 0x005DCC60
		int sprᬦ.ShowContextMenu(uint dwID, ref spr\u214C ppt, object pcmdtReserved, object pdispReserved)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return 1;
		}

		// Token: 0x06007410 RID: 29712 RVA: 0x005DDC9C File Offset: 0x005DCC9C
		int sprᬦ.ShowUI(uint dwID, IntPtr pActiveObject, IntPtr pCommandTarget, IntPtr pFrame, IntPtr pDoc)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return 1;
		}

		// Token: 0x06007411 RID: 29713 RVA: 0x005DDCD8 File Offset: 0x005DCCD8
		int sprᬦ.TranslateAccelerator(ref tagMSG lpmsg, ref Guid pguidCmdGroup, uint nCmdID)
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
			return 0;
		}

		// Token: 0x06007412 RID: 29714 RVA: 0x005DDD14 File Offset: 0x005DCD14
		int sprᬦ.TranslateUrl(uint dwTranslate, ref ushort pchURLIn, IntPtr ppchURLOut)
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
			return 0;
		}

		// Token: 0x06007413 RID: 29715 RVA: 0x005DDD50 File Offset: 0x005DCD50
		int sprᬦ.UpdateUI()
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
			return 0;
		}

		// Token: 0x06007414 RID: 29716 RVA: 0x005DDD8C File Offset: 0x005DCD8C
		int sprῲ.GetSecurityId(string pwszUrl, IntPtr pbSecurityId, ref uint pcbSecurityId, ref uint dwReserved)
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
			return -2146697199;
		}

		// Token: 0x06007415 RID: 29717 RVA: 0x005DDDCC File Offset: 0x005DCDCC
		int sprῲ.GetSecuritySite(out IntPtr pSite)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			pSite = IntPtr.Zero;
			return -2146697199;
		}

		// Token: 0x06007416 RID: 29718 RVA: 0x005DDE18 File Offset: 0x005DCE18
		int sprῲ.GetZoneMappings(uint dwZone, out IEnumString ppenumString, uint dwFlags)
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
			ppenumString = null;
			return -2146697199;
		}

		// Token: 0x06007417 RID: 29719 RVA: 0x005DDE5C File Offset: 0x005DCE5C
		int sprῲ.MapUrlToZone(string pwszUrl, out uint pdwZone, uint dwFlags)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			pdwZone = 0U;
			return -2146697199;
		}

		// Token: 0x06007418 RID: 29720 RVA: 0x005DDEA0 File Offset: 0x005DCEA0
		int sprῲ.ProcessUrlAction(string pwszUrl, uint dwAction, IntPtr pPolicy, uint cbPolicy, IntPtr pContext, uint cbContext, uint dwFlags, uint dwReserved)
		{
			switch (0)
			{
			default:
				if (this.\u171D != null)
				{
					if (true)
					{
					}
					int num3;
					try
					{
						for (;;)
						{
							bool flag = (ulong)cbPolicy >= (ulong)((long)Marshal.SizeOf(typeof(int)));
							int num = 16;
							for (;;)
							{
								URLPOLICY urlpolicy2;
								URLPOLICY urlpolicy;
								Guid guid;
								int num2;
								bool flag2;
								switch (num)
								{
								case 0:
									urlpolicy = (urlpolicy2 = (URLPOLICY)Marshal.ReadInt32(pPolicy));
									goto IL_0213;
								case 1:
									guid = Guid.Empty;
									goto IL_013C;
								case 2:
									goto IL_026B;
								case 3:
									num2 = 1;
									goto IL_024F;
								case 4:
									num = 9;
									continue;
								case 5:
									num = 8;
									continue;
								case 6:
									goto IL_025D;
								case 7:
									goto IL_0124;
								case 8:
									urlpolicy = URLPOLICY.ALLOW;
									goto IL_0213;
								case 9:
									if (flag)
									{
										num = 7;
										continue;
									}
									goto IL_025F;
								case 10:
									guid = (Guid)Marshal.PtrToStructure(pContext, typeof(Guid));
									goto IL_013C;
								case 11:
									num2 = 0;
									goto IL_024F;
								case 12:
									num = 1;
									continue;
								case 13:
									if (!this.\u171B.Cancel)
									{
										num = 15;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0124;
									default:
										if (false)
										{
										}
										num = 3;
										continue;
									}
									break;
								case 14:
									if (this.\u171B.ᜂ)
									{
										num = 4;
										continue;
									}
									goto IL_025F;
								case 15:
									num = 11;
									continue;
								case 16:
									if (!flag)
									{
										num = 5;
										continue;
									}
									num = 0;
									continue;
								case 17:
									if (!flag2)
									{
										num = 12;
										continue;
									}
									num = 10;
									continue;
								}
								break;
								IL_0124:
								Marshal.WriteInt32(pPolicy, (int)this.\u171B.ᜆ);
								num = 13;
								continue;
								IL_013C:
								Guid guid2 = guid;
								this.\u171B.ᜀ(pwszUrl, (URLACTION)dwAction, urlpolicy2, guid2, (ProcessUrlActionFlags)dwFlags, flag2);
								this.\u171D(this, this.\u171B);
								num = 14;
								continue;
								IL_0213:
								urlpolicy2 = urlpolicy;
								flag2 = (ulong)cbContext >= (ulong)((long)Marshal.SizeOf(typeof(Guid)));
								num = 17;
								continue;
								IL_024F:
								num3 = num2;
								num = 6;
								continue;
								IL_025F:
								num = 2;
							}
						}
						IL_025D:
						return num3;
						IL_026B:
						return -2146697199;
					}
					finally
					{
						this.\u171B.ᜀ();
					}
					return num3;
				}
				return -2146697199;
			}
		}

		// Token: 0x06007419 RID: 29721 RVA: 0x005DE148 File Offset: 0x005DD148
		int sprῲ.QueryCustomPolicy(string pwszUrl, ref Guid guidKey, out IntPtr ppPolicy, out uint pcbPolicy, IntPtr pContext, uint cbContext, uint dwReserved)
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
			ppPolicy = IntPtr.Zero;
			pcbPolicy = 0U;
			return -2146697199;
		}

		// Token: 0x0600741A RID: 29722 RVA: 0x005DE198 File Offset: 0x005DD198
		int sprῲ.SetSecuritySite(IntPtr pSite)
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
			return -2146697199;
		}

		// Token: 0x0600741B RID: 29723 RVA: 0x005DE1D8 File Offset: 0x005DD1D8
		int sprῲ.SetZoneMapping(uint dwZone, string lpszPattern, uint dwFlags)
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
			return -2146697199;
		}

		// Token: 0x0600741C RID: 29724 RVA: 0x005DE218 File Offset: 0x005DD218
		int spr\u2046.GetContainer(object ppContainer)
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
			return 0;
		}

		// Token: 0x0600741D RID: 29725 RVA: 0x005DE258 File Offset: 0x005DD258
		int spr\u2046.GetMoniker(uint dwAssign, uint dwWhichMoniker, object ppmk)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return 0;
		}

		// Token: 0x0600741E RID: 29726 RVA: 0x005DE294 File Offset: 0x005DD294
		int spr\u2046.OnShowWindow(bool fShow)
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
			return 0;
		}

		// Token: 0x0600741F RID: 29727 RVA: 0x005DE2D0 File Offset: 0x005DD2D0
		int spr\u2046.RequestNewObjectLayout()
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
			return 0;
		}

		// Token: 0x06007420 RID: 29728 RVA: 0x005DE30C File Offset: 0x005DD30C
		int spr\u2046.SaveObject()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return 0;
		}

		// Token: 0x06007421 RID: 29729 RVA: 0x005DE348 File Offset: 0x005DD348
		int spr\u2046.ShowObject()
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
			return 0;
		}

		// Token: 0x06007422 RID: 29730 RVA: 0x005DE384 File Offset: 0x005DD384
		private Image ᜁ()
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
			Image image = this.ᜏ();
			this.ᜆ();
			return image;
		}

		// Token: 0x06007423 RID: 29731 RVA: 0x005DE3D0 File Offset: 0x005DD3D0
		private Image ᜀ(Size A_0)
		{
			switch (0)
			{
			default:
			{
				MemoryStream memoryStream = new MemoryStream();
				Image image;
				try
				{
					try
					{
						for (;;)
						{
							IntPtr intPtr = spr\u220B.CreateCompatibleDC(IntPtr.Zero);
							Rectangle rectangle = new Rectangle(Point.Empty, this.ᜂ(A_0));
							Rectangle rectangle2 = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
							int num = 2;
							for (;;)
							{
								Graphics graphics;
								IViewObject viewObject;
								switch (num)
								{
								case 0:
									try
									{
										IntPtr hdc = graphics.GetHdc();
										viewObject.Draw(1U, -1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, hdc, ref rectangle2, ref rectangle2, IntPtr.Zero, 0U);
										graphics.ReleaseHdc(hdc);
										goto IL_018B;
									}
									finally
									{
										num = 1;
										for (;;)
										{
											switch (num)
											{
											case 0:
												((IDisposable)graphics).Dispose();
												num = 2;
												continue;
											case 2:
												goto IL_0158;
											}
											if (graphics == null)
											{
												break;
											}
											num = 0;
										}
										IL_0158:;
									}
									goto IL_015B;
									IL_018B:
									spr\u220B.DeleteDC(intPtr);
									this.ᜆ();
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_01C0;
									default:
										if (false)
										{
										}
										num = 4;
										continue;
									}
									break;
								case 1:
									goto IL_015B;
								case 2:
									if (this.\u1718 == ImageType.Metafile)
									{
										num = 3;
										continue;
									}
									image = new Bitmap(rectangle.Width, rectangle.Height);
									num = 1;
									continue;
								case 3:
									image = new Metafile(memoryStream, intPtr, rectangle, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
									num = 5;
									continue;
								case 4:
									goto IL_01C0;
								case 5:
									goto IL_015B;
								}
								break;
								IL_015B:
								viewObject = this.\u171C.Document.DomDocument as IViewObject;
								graphics = Graphics.FromImage(image);
								num = 0;
							}
						}
						IL_01C0:;
					}
					catch (Exception)
					{
						throw;
					}
					if (true)
					{
					}
				}
				finally
				{
					memoryStream.Close();
				}
				return image;
			}
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06007424 RID: 29732 RVA: 0x005DE600 File Offset: 0x005DD600
		// (set) Token: 0x06007425 RID: 29733 RVA: 0x005DE644 File Offset: 0x005DD644
		public bool AutoDetectPageBreak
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
				return this.ᜏ;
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
				this.ᜏ = value;
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06007426 RID: 29734 RVA: 0x005DE688 File Offset: 0x005DD688
		// (set) Token: 0x06007427 RID: 29735 RVA: 0x005DE6CC File Offset: 0x005DD6CC
		public bool EnableBinaryBehaviors
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.\u1712;
			}
			set
			{
				this.\u1712 = value;
				if (value)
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
						spr\u220B.CoInternetSetFeatureEnabled(INTERNETFEATURELIST.FEATURE_BEHAVIORS, 2, true);
						return;
					}
				}
				spr\u220B.CoInternetSetFeatureEnabled(INTERNETFEATURELIST.FEATURE_BEHAVIORS, 2, false);
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06007428 RID: 29736 RVA: 0x005DE728 File Offset: 0x005DD728
		// (set) Token: 0x06007429 RID: 29737 RVA: 0x005DE76C File Offset: 0x005DD76C
		public bool EnableHyperlinks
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
				return this.\u1713;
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
				this.\u1713 = value;
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x0600742A RID: 29738 RVA: 0x005DE7B0 File Offset: 0x005DD7B0
		// (set) Token: 0x0600742B RID: 29739 RVA: 0x005DE7F4 File Offset: 0x005DD7F4
		public bool EnableJavaScript
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.\u1714;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.\u1714 = value;
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x0600742C RID: 29740 RVA: 0x005DE838 File Offset: 0x005DD838
		// (set) Token: 0x0600742D RID: 29741 RVA: 0x005DE87C File Offset: 0x005DD87C
		public string Password
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.\u1716;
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
				this.\u1716 = value;
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x0600742E RID: 29742 RVA: 0x005DE8C0 File Offset: 0x005DD8C0
		// (set) Token: 0x0600742F RID: 29743 RVA: 0x005DE904 File Offset: 0x005DD904
		public string Username
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.\u171A;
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
				this.\u171A = value;
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06007430 RID: 29744 RVA: 0x005DE948 File Offset: 0x005DD948
		// (set) Token: 0x06007431 RID: 29745 RVA: 0x005DE98C File Offset: 0x005DD98C
		public int LoadHtmlTimeout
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
				return this.ᜟ;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜟ = value;
			}
		}

		// Token: 0x06007432 RID: 29746 RVA: 0x005DE9D0 File Offset: 0x005DD9D0
		int sprᬦ.FilterDataObject(global::System.Windows.Forms.IDataObject pDO, ref global::System.Windows.Forms.IDataObject ppDORet)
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
			return 1;
		}

		// Token: 0x06007433 RID: 29747 RVA: 0x005DEA0C File Offset: 0x005DDA0C
		private void ᜀ()
		{
			int num = 18;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			new ComponentResourceManager(typeof(HtmlConverter));
			base.SuspendLayout();
			this.\u171C = new WebBrowser();
			this.\u171C.Dock = DockStyle.Fill;
			this.\u171C.Location = new Point(0, 0);
			this.\u171C.Size = new Size(1, 1);
			this.\u171C.TabIndex = 1;
			base.Controls.Add(this.\u171C);
			base.Name = PdfNamedAction.b("\ud88f\ue691煉歹\udb97\uf599\uf29b\ue89d얟킡킣쎥\udaa7", num);
			base.ResumeLayout(false);
		}

		// Token: 0x06007434 RID: 29748 RVA: 0x005DEADC File Offset: 0x005DDADC
		// Note: this type is marked as 'beforefieldinit'.
		static HtmlConverter()
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			HtmlConverter.ᜍ = new Guid(PdfNamedAction.b("뚀몂\ue084\ue686\uea88늊\ue98c뾎벐\uf192\uf494\uf196ꂘ뚚겜꺞슠욢袤龦쪨鎪龬芮膰莲풴횶覸论覼\uddbeꃀ輸\uf5c4ꗆ", num));
		}

		// Token: 0x04005F4C RID: 24396
		private const INVOKE_PARAMS ᜀ = (INVOKE_PARAMS)1073741968;

		// Token: 0x04005F4D RID: 24397
		private const string ᜁ = "about:blank";

		// Token: 0x04005F4E RID: 24398
		private const DOCHOSTUIFLAG ᜂ = (DOCHOSTUIFLAG)28;

		// Token: 0x04005F4F RID: 24399
		private const DOCHOSTUIDBLCLK ᜃ = DOCHOSTUIDBLCLK.DOCHOSTUIDBLCLK_DEFAULT;

		// Token: 0x04005F50 RID: 24400
		private const INVOKE_PARAMS ᜄ = (INVOKE_PARAMS)1073743760;

		// Token: 0x04005F51 RID: 24401
		private const int ᜅ = 30;

		// Token: 0x04005F52 RID: 24402
		private const string ᜆ = "(?<HEAD_TAG_GROUP>\\<\\s*HEAD\\s*[^\\>]*\\>)";

		// Token: 0x04005F53 RID: 24403
		private const string ᜇ = "(([a-zA-Z][0-9a-zA-Z+\\\\-\\\\.]*:)?/{0,2}[0-9a-zA-Z;/?:@&=+$\\\\.\\\\-_!~*'()%]+)?(#[0-9a-zA-Z;/?:@&=+$\\\\.\\\\-_!~*'()%]+)?";

		// Token: 0x04005F54 RID: 24404
		private const int ᜈ = 50;

		// Token: 0x04005F55 RID: 24405
		private const int ᜉ = -5512;

		// Token: 0x04005F56 RID: 24406
		private const int ᜊ = -2146697199;

		// Token: 0x04005F57 RID: 24407
		private const int ᜋ = 0;

		// Token: 0x04005F58 RID: 24408
		private Container ᜌ;

		// Token: 0x04005F59 RID: 24409
		private static Guid ᜍ;

		// Token: 0x04005F5A RID: 24410
		private AspectRatio ᜎ;

		// Token: 0x04005F5B RID: 24411
		private bool ᜏ;

		// Token: 0x04005F5C RID: 24412
		private bool ᜐ;

		// Token: 0x04005F5D RID: 24413
		private bool ᜑ;

		// Token: 0x04005F5E RID: 24414
		private bool \u1712;

		// Token: 0x04005F5F RID: 24415
		private bool \u1713;

		// Token: 0x04005F60 RID: 24416
		private bool \u1714;

		// Token: 0x04005F61 RID: 24417
		private string \u1715;

		// Token: 0x04005F62 RID: 24418
		private string \u1716;

		// Token: 0x04005F63 RID: 24419
		private Size \u1717;

		// Token: 0x04005F64 RID: 24420
		private ImageType \u1718;

		// Token: 0x04005F65 RID: 24421
		private string \u1719;

		// Token: 0x04005F66 RID: 24422
		private string \u171A;

		// Token: 0x04005F67 RID: 24423
		private spr\u1A17 \u171B = new spr\u1A17();

		// Token: 0x04005F68 RID: 24424
		private WebBrowser \u171C;

		// Token: 0x04005F69 RID: 24425
		private spr\u17C2 \u171D;

		// Token: 0x04005F6A RID: 24426
		private global::System.Windows.Forms.Timer \u171E;

		// Token: 0x04005F6B RID: 24427
		private int ᜟ;

		// Token: 0x02000F39 RID: 3897
		private enum BrowserNavConstants
		{
			// Token: 0x04005F6D RID: 24429
			navAllowAutosearch = 16,
			// Token: 0x04005F6E RID: 24430
			navBrowserBar = 32,
			// Token: 0x04005F6F RID: 24431
			navHyperlink = 64,
			// Token: 0x04005F70 RID: 24432
			navNoHistory = 2,
			// Token: 0x04005F71 RID: 24433
			navNoReadFromCache = 4,
			// Token: 0x04005F72 RID: 24434
			navNoWriteToCache = 8,
			// Token: 0x04005F73 RID: 24435
			navOpenInNewWindow = 1
		}
	}
}
