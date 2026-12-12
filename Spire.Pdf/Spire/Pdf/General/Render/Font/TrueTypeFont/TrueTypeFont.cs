using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.TrueTypeFont
{
	/// <summary>
	/// Description of TrueTypeFont.
	/// </summary>
	// Token: 0x02000023 RID: 35
	public class TrueTypeFont : IFont
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0004B7F8 File Offset: 0x0004A7F8
		string IFont.Name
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
				return this.ᜍ.GetFontName();
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0004B840 File Offset: 0x0004A840
		// (set) Token: 0x060000ED RID: 237 RVA: 0x0004B884 File Offset: 0x0004A884
		public string FontName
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
				return this.ᜎ;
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
				this.ᜎ = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0004B8C8 File Offset: 0x0004A8C8
		public float UnitsPerEm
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
				return (float)this.ᜅ.unitsPerEm;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0004B910 File Offset: 0x0004A910
		public float LineGap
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0004B954 File Offset: 0x0004A954
		public float Ascender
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
				return this.ᜃ;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0004B998 File Offset: 0x0004A998
		public float Descender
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
				return this.ᜄ;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0004B9DC File Offset: 0x0004A9DC
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x0004BA20 File Offset: 0x0004AA20
		public float PixelHeight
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
				return this.ᜀ;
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
				this.ᜀ = value;
				this.ᜁ = value;
				this.ᜀ();
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0004BA70 File Offset: 0x0004AA70
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x0004BAB4 File Offset: 0x0004AAB4
		public float PixelWidth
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
				this.ᜁ = ((value == 0f) ? this.ᜀ : value);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0004BB0C File Offset: 0x0004AB0C
		public TrueTypeFont()
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0004BB20 File Offset: 0x0004AB20
		public TrueTypeFont(string fileName)
		{
			this.LoadFromFile(fileName);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0004BB3C File Offset: 0x0004AB3C
		public void LoadFromStream(Stream stream)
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
			OpenTypeFile openTypeFile = new OpenTypeFile();
			openTypeFile.Open(stream);
			this.ᜍ = openTypeFile.GetFont(0U);
			this.ᜁ();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0004BB98 File Offset: 0x0004AB98
		public void LoadFromFile(string fileName)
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
			OpenTypeFile openTypeFile = new OpenTypeFile();
			openTypeFile.Open(fileName);
			this.ᜍ = openTypeFile.GetFont(0U);
			this.ᜁ();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0004BBF4 File Offset: 0x0004ABF4
		internal byte[] ᜂ()
		{
			byte[] buffer;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return buffer;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				OpenTypeFile.WriteSfntFile(memoryStream, this.ᜍ);
				buffer = memoryStream.GetBuffer();
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0083;
					case 1:
						((IDisposable)memoryStream).Dispose();
						num = 0;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 1;
				}
				IL_0083:;
			}
			return buffer;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0004BC98 File Offset: 0x0004AC98
		private void ᜁ()
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜅ = (Table_head)this.ᜍ.GetTable(PdfNamedAction.b("\u177e\ue480\ue282\ue184", num));
			this.ᜆ = (Table_maxp)this.ᜍ.GetTable(PdfNamedAction.b("ቾ\ue080ﮂ\uf584", num));
			this.ᜇ = (Table_loca)this.ᜍ.GetTable(PdfNamedAction.b("\u137e\uee80\ue082\ue484", num));
			this.ᜈ = (Table_cmap)this.ᜍ.GetTable(PdfNamedAction.b("᱾\uec80\ue282\uf584", num));
			this.ᜊ = (Table_hhea)this.ᜍ.GetTable(PdfNamedAction.b("\u177e\ue980\ue682\ue484", num));
			this.ᜉ = (Table_hmtx)this.ᜍ.GetTable(PdfNamedAction.b("\u177e\uec80\uf782ﶄ", num));
			this.ᜋ = (Table_post)this.ᜍ.GetTable(PdfNamedAction.b("\u0f7e\uee80\uf082\uf184", num));
			this.ᜌ = (Table_glyf)this.ᜍ.GetTable(PdfNamedAction.b("\u187e\ued80廒\ue384", num));
			this.ᜀ();
		}

		/// <summary>
		/// Get the outline glyph for glyph of a given character code and name.
		/// </summary>
		/// <param name="glyphId"></param>
		/// <returns></returns>
		// Token: 0x060000FC RID: 252 RVA: 0x0004BE2C File Offset: 0x0004AE2C
		public OutlineGlyph GetGlyph(int glyphId, float width)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num = 3;
				GlyphMatrix glyphMatrix;
				OutlineGlyph outlineGlyph;
				GraphicsPath graphicsPath;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_004D;
					case 1:
					{
						float num2;
						float num3;
						Table_glyf.header glyphHeader;
						glyphMatrix.XMax = num2 * (num3 + (float)glyphHeader.xMax);
						float num4;
						glyphMatrix.YMax = num4 * (float)(glyphHeader.yMin - glyphHeader.yMax);
						num = 2;
						continue;
					}
					case 2:
						goto IL_0086;
					case 4:
					{
						Table_glyf.header glyphHeader;
						if (glyphHeader == null)
						{
							goto IL_01FE;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0086;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					}
					if (this.ᜌ == null)
					{
						num = 0;
					}
					else
					{
						Table_glyf.header glyphHeader = this.ᜌ.GetGlyphHeader((uint)glyphId, this.ᜍ);
						outlineGlyph = this.ᜀ(glyphId, glyphHeader);
						float num3 = 0f;
						graphicsPath = (GraphicsPath)outlineGlyph.Outline.Clone();
						float num2 = width / (outlineGlyph.Matrix.HAdvance / (float)this.ᜅ.unitsPerEm);
						float num4 = this.ᜀ * num2 / (float)this.ᜅ.unitsPerEm;
						num2 = this.ᜁ * num2 / (float)this.ᜅ.unitsPerEm;
						Matrix matrix = new Matrix();
						float num5 = (this.Ascender + this.LineGap) / num4;
						matrix.Translate(0f, -num5);
						matrix.Scale(num2, -num4, MatrixOrder.Append);
						graphicsPath.Transform(matrix);
						glyphMatrix = default(GlyphMatrix);
						glyphMatrix.HAdvance = num2 * outlineGlyph.Matrix.HAdvance;
						glyphMatrix.HBearingX = num2 * outlineGlyph.Matrix.HBearingX;
						glyphMatrix.HBearingY = num4 * outlineGlyph.Matrix.HBearingY;
						glyphMatrix.XMin = 0f;
						glyphMatrix.YMin = 0f;
						num = 4;
					}
				}
				IL_004D:
				return null;
				IL_0086:
				IL_01FE:
				return new OutlineGlyph(graphicsPath, glyphMatrix, outlineGlyph.IsComposite);
			}
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0004C048 File Offset: 0x0004B048
		private GraphicsPath ᜀ(Table_glyf.header A_0, GraphicsPath A_1)
		{
			switch (0)
			{
			default:
			{
				spr\u1940 spr_u;
				for (;;)
				{
					Table_glyf.SimpleGlyph simpleGlyph = A_0.GetSimpleGlyph();
					float num = (float)A_0.yMax;
					Table_glyf.SimpleGlyph.Coordinate[] array = this.ᜀ(simpleGlyph.GetDecodedRelativeCoordinates(), (short)num);
					PointF[] array2 = new PointF[array.Length];
					int num2 = 0;
					int num3 = 12;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							if (spr_u.ᜂ != null)
							{
								num3 = 13;
								continue;
							}
							goto IL_00B0;
						case 1:
							if (num2 >= array2.Length)
							{
								num3 = 3;
								continue;
							}
							goto IL_02A1;
						case 2:
						{
							int[] endPtOfContours;
							int num5;
							if (num4 == endPtOfContours[num5])
							{
								num3 = 17;
								continue;
							}
							goto IL_0247;
						}
						case 3:
						{
							int[] endPtOfContours = simpleGlyph.GetEndPtOfContours();
							int num5 = 0;
							spr_u = new spr\u1940();
							spr_u.ᜀ = new GraphicsPath();
							spr_u.ᜀ.FillMode = FillMode.Winding;
							num4 = 0;
							num3 = 15;
							continue;
						}
						case 4:
							this.ᜁ(spr_u.ᜁ, spr_u);
							num3 = 11;
							continue;
						case 5:
							goto IL_01D5;
						case 6:
							goto IL_01D0;
						case 7:
							if (spr_u.ᜁ != null)
							{
								num3 = 4;
								continue;
							}
							goto IL_0141;
						case 8:
						{
							if (num4 >= array.Length)
							{
								num3 = 6;
								continue;
							}
							spr\u238B spr_u238B = new spr\u238B(array, num4);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02A1;
							default:
								if (false)
								{
								}
								num3 = 19;
								continue;
							}
							break;
						}
						case 9:
						{
							spr\u238B spr_u238B;
							this.ᜁ(spr_u238B, spr_u);
							num3 = 14;
							continue;
						}
						case 10:
							goto IL_016A;
						case 11:
							goto IL_0141;
						case 12:
							goto IL_016A;
						case 13:
							this.ᜀ(spr_u.ᜂ, spr_u);
							if (true)
							{
							}
							num3 = 16;
							continue;
						case 14:
							goto IL_01D5;
						case 15:
							goto IL_01AE;
						case 16:
							goto IL_00B0;
						case 17:
						{
							int num5;
							num5++;
							num3 = 0;
							continue;
						}
						case 18:
							goto IL_0247;
						case 19:
						{
							spr\u238B spr_u238B;
							if (spr_u238B.ᜂ)
							{
								num3 = 9;
								continue;
							}
							this.ᜀ(spr_u238B, spr_u);
							num3 = 5;
							continue;
						}
						case 20:
							goto IL_01AE;
						}
						break;
						IL_00B0:
						num3 = 7;
						continue;
						IL_0141:
						spr_u.ᜁ = null;
						spr_u.ᜂ = null;
						spr_u.ᜃ = null;
						num3 = 18;
						continue;
						IL_016A:
						num3 = 1;
						continue;
						IL_01AE:
						num3 = 8;
						continue;
						IL_01D5:
						num3 = 2;
						continue;
						IL_0247:
						num4++;
						num3 = 20;
						continue;
						IL_02A1:
						array2[num2].Y = (float)array[num2].y;
						array2[num2].X = (float)array[num2].x;
						num2++;
						num3 = 10;
					}
				}
				IL_01D0:
				return spr_u.ᜀ;
			}
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0004C368 File Offset: 0x0004B368
		private void ᜁ(spr\u238B A_0, spr\u1940 A_1)
		{
			switch (0)
			{
			default:
			{
				int num = 3;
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
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							goto IL_0123;
						case 1:
							goto IL_0072;
						case 2:
							goto IL_013A;
						}
						if (A_1.ᜁ == null)
						{
							num = 1;
							continue;
						}
						num = 0;
						continue;
					}
					IL_0123:
					if (A_1.ᜃ == null)
					{
						goto IL_0175;
					}
					num = 2;
				}
				IL_0072:
				A_1.ᜁ = A_0;
				A_1.ᜀ.StartFigure();
				A_1.ᜀ.AddLine(A_0.ᜀ, A_0.ᜁ, A_0.ᜀ, A_0.ᜁ);
				return;
				IL_013A:
				A_1.ᜀ.AddBeziers(this.ᜀ(new PointF[]
				{
					new PointF(A_1.ᜀ.GetLastPoint().X, A_1.ᜀ.GetLastPoint().Y),
					new PointF((float)A_1.ᜃ.ᜀ, (float)A_1.ᜃ.ᜁ),
					new PointF((float)A_0.ᜀ, (float)A_0.ᜁ)
				}));
				A_1.ᜃ = null;
				return;
				IL_0175:
				A_1.ᜀ.AddLine(A_1.ᜀ.GetLastPoint().X, A_1.ᜀ.GetLastPoint().Y, (float)A_0.ᜀ, (float)A_0.ᜁ);
				return;
			}
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0004C52C File Offset: 0x0004B52C
		private Point[] ᜀ(PointF[] A_0)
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
			Point[] array = new Point[4];
			array[0] = new Point((int)A_0[0].X, (int)A_0[0].Y);
			array[1].X = (int)(A_0[0].X + 2f * (A_0[1].X - A_0[0].X) / 3f);
			array[1].Y = (int)(A_0[0].Y + 2f * (A_0[1].Y - A_0[0].Y) / 3f);
			array[2].X = (int)(A_0[1].X + 1f * (A_0[2].X - A_0[1].X) / 3f);
			array[2].Y = (int)(A_0[1].Y + 1f * (A_0[2].Y - A_0[1].Y) / 3f);
			array[3] = new Point((int)A_0[2].X, (int)A_0[2].Y);
			return array;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0004C6C4 File Offset: 0x0004B6C4
		private void ᜀ(spr\u238B A_0, spr\u1940 A_1)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_1.ᜂ = A_0;
					num = 3;
					continue;
				case 1:
					goto IL_00D8;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0056;
					default:
					{
						if (false)
						{
						}
						spr\u238B spr_u238B = new spr\u238B((A_0.ᜀ + A_1.ᜃ.ᜀ) / 2, (A_0.ᜁ + A_1.ᜃ.ᜁ) / 2, true);
						this.ᜁ(spr_u238B, A_1);
						num = 1;
						continue;
					}
					}
					break;
				case 3:
					goto IL_0051;
				case 4:
					if (A_1.ᜁ == null)
					{
						num = 0;
						continue;
					}
					goto IL_00DA;
				}
				if (true)
				{
				}
				if (A_1.ᜃ != null)
				{
					num = 2;
					continue;
				}
				IL_0056:
				num = 4;
			}
			IL_0051:
			IL_00D8:
			IL_00DA:
			A_1.ᜃ = A_0;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0004C7B4 File Offset: 0x0004B7B4
		private Table_glyf.SimpleGlyph.Coordinate[] ᜀ(Table_glyf.SimpleGlyph.Coordinate[] A_0, short A_1)
		{
			for (;;)
			{
				Point point = default(Point);
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_002C;
					case 1:
					{
						if (num >= A_0.Length)
						{
							num2 = 2;
							continue;
						}
						if (true)
						{
						}
						Table_glyf.SimpleGlyph.Coordinate coordinate = A_0[num];
						point.X += (int)coordinate.x;
						point.Y += (int)coordinate.y;
						coordinate.x = (short)point.X;
						coordinate.y = (short)point.Y;
						A_0[num] = coordinate;
						num++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return A_0;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 2:
						return A_0;
					case 3:
						goto IL_002C;
					}
					break;
					IL_002C:
					num2 = 1;
				}
			}
			return A_0;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0004C8B0 File Offset: 0x0004B8B0
		internal OutlineGlyph ᜀ(int A_0, Table_glyf.header A_1)
		{
			switch (0)
			{
			default:
			{
				GraphicsPath graphicsPath;
				GlyphMatrix glyphMatrix;
				float num;
				bool flag;
				float num5;
				float num6;
				for (;;)
				{
					graphicsPath = new GraphicsPath();
					glyphMatrix = default(GlyphMatrix);
					num = 0f;
					flag = false;
					graphicsPath.FillMode = FillMode.Winding;
					int num2 = 12;
					for (;;)
					{
						Table_glyf.CompositeGlyph compositeGlyph;
						OutlineGlyph outlineGlyph;
						Matrix matrix;
						float num3;
						float num4;
						switch (num2)
						{
						case 0:
							goto IL_018B;
						case 1:
						{
							if (compositeGlyph == null)
							{
								num2 = 22;
								continue;
							}
							Table_glyf.header glyphHeader = this.ᜌ.GetGlyphHeader((uint)compositeGlyph.glyphIndex, this.ᜍ);
							outlineGlyph = this.ᜀ((int)compositeGlyph.glyphIndex, glyphHeader);
							matrix = compositeGlyph.Maxtrix;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02D2;
							default:
								if (false)
								{
								}
								num2 = 19;
								continue;
							}
							break;
						}
						case 2:
							num2 = 13;
							continue;
						case 3:
							if (A_1.numberOfContours >= 0)
							{
								num2 = 5;
								continue;
							}
							compositeGlyph = A_1.GetCompositeGlyph();
							num2 = 11;
							continue;
						case 4:
						{
							Table_glyf.header glyphHeader;
							if (glyphHeader.xMax <= 0)
							{
								num2 = 15;
								continue;
							}
							num2 = 23;
							continue;
						}
						case 5:
							graphicsPath = this.ᜀ(A_1, graphicsPath);
							flag = false;
							num2 = 21;
							continue;
						case 6:
							goto IL_00E9;
						case 7:
							goto IL_0281;
						case 8:
							goto IL_033B;
						case 9:
							num3 = (float)A_1.yMin;
							goto IL_01D6;
						case 10:
							num4 = matrix.OffsetX;
							goto IL_03B1;
						case 11:
							goto IL_00C5;
						case 12:
							if (A_1 != null)
							{
								num2 = 25;
								continue;
							}
							goto IL_018B;
						case 13:
						{
							Table_glyf.header glyphHeader;
							if (glyphHeader.yMax <= 0)
							{
								num2 = 6;
								continue;
							}
							num2 = 9;
							continue;
						}
						case 14:
							goto IL_02D7;
						case 15:
							goto IL_02D2;
						case 16:
							goto IL_00C5;
						case 17:
							if (matrix.OffsetY > (float)A_1.yMax)
							{
								num2 = 2;
								continue;
							}
							goto IL_00E9;
						case 18:
							num2 = 4;
							continue;
						case 19:
							if (matrix.OffsetX > (float)A_1.xMax)
							{
								num2 = 18;
								continue;
							}
							goto IL_0394;
						case 20:
							num3 = matrix.OffsetY;
							goto IL_01D6;
						case 21:
							goto IL_02D7;
						case 22:
							flag = true;
							num2 = 14;
							continue;
						case 23:
							num4 = (float)A_1.xMin;
							goto IL_03B1;
						case 24:
							num5 = (float)this.ᜉ.GetHMetric((uint)A_0, this.ᜍ).advanceWidth;
							num6 = (float)this.ᜉ.GetHMetric((uint)A_0, this.ᜍ).lsb;
							num2 = 7;
							continue;
						case 25:
							num2 = 3;
							continue;
						case 26:
						{
							if (A_0 < (int)this.ᜉ.numOfHMetrics)
							{
								num2 = 24;
								continue;
							}
							ushort numOfHMetrics = this.ᜉ.numOfHMetrics;
							num6 = (float)this.ᜉ.GetOrLastHMetric((uint)A_0, this.ᜍ).lsb;
							num5 = (float)this.ᜉ.GetOrLastHMetric((uint)A_0, this.ᜍ).advanceWidth;
							num2 = 8;
							continue;
						}
						}
						break;
						IL_00C5:
						num2 = 1;
						continue;
						IL_00E9:
						num2 = 20;
						continue;
						IL_018B:
						num2 = 26;
						continue;
						IL_01D6:
						float num7 = num3;
						float num8;
						matrix = new Matrix(matrix.Elements[0], matrix.Elements[1], matrix.Elements[2], matrix.Elements[3], num8, num7);
						outlineGlyph.Outline.Transform(matrix);
						graphicsPath.AddPath(outlineGlyph.Outline, false);
						graphicsPath.CloseFigure();
						compositeGlyph = compositeGlyph.GetNextCompositeGlyph();
						num2 = 16;
						continue;
						IL_02D7:
						num = (float)A_1.yMax;
						num2 = 0;
						continue;
						IL_0394:
						if (true)
						{
						}
						num2 = 10;
						continue;
						IL_02D2:
						goto IL_0394;
						IL_03B1:
						num8 = num4;
						num2 = 17;
					}
				}
				IL_0281:
				IL_033B:
				glyphMatrix.HAdvance = num5;
				glyphMatrix.HBearingX = num6;
				glyphMatrix.HBearingY = num;
				return new OutlineGlyph(graphicsPath, glyphMatrix, !flag);
			}
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0004CCF4 File Offset: 0x0004BCF4
		public int GetGlyphId(string name)
		{
			for (;;)
			{
				if (true)
				{
				}
				if (this.ᜋ != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				return -1;
			}
			if (false)
			{
			}
			return (int)this.ᜋ.GetGlyphNameIndex(name);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0004CD48 File Offset: 0x0004BD48
		public int GetGlyphId(char charCode)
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
			return (int)this.ᜍ.FastMapCharToGlyphID(charCode, true);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0004CD90 File Offset: 0x0004BD90
		public int GetGlyphIdFromCode(char charCode)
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
			return (int)this.ᜍ.MapCharToGlyphID(charCode, true);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0004CDD8 File Offset: 0x0004BDD8
		public void Dispose()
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

		// Token: 0x06000107 RID: 263 RVA: 0x0004CE14 File Offset: 0x0004BE14
		private void ᜀ()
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
			this.ᜂ = (float)this.ᜊ.LineGap / (float)this.ᜅ.unitsPerEm * this.ᜀ;
			this.ᜃ = (float)this.ᜊ.Ascender / (float)this.ᜅ.unitsPerEm * this.ᜀ;
			this.ᜄ = (float)this.ᜊ.Descender / (float)this.ᜅ.unitsPerEm * this.ᜀ;
		}

		// Token: 0x0400012B RID: 299
		private float ᜀ;

		// Token: 0x0400012C RID: 300
		private float ᜁ;

		// Token: 0x0400012D RID: 301
		private float ᜂ;

		// Token: 0x0400012E RID: 302
		private int[] \u2593\u0095\u0080\u008D;

		// Token: 0x0400012F RID: 303
		private float ᜃ;

		// Token: 0x04000130 RID: 304
		private int[] \u2593\u00A3\u00A2\u00AE;

		// Token: 0x04000131 RID: 305
		private float ᜄ;

		// Token: 0x04000132 RID: 306
		private Table_head ᜅ;

		// Token: 0x04000133 RID: 307
		private Table_maxp ᜆ;

		// Token: 0x04000134 RID: 308
		private bool[] \u2460\u009B\u009C\u0091;

		// Token: 0x04000135 RID: 309
		private Table_loca ᜇ;

		// Token: 0x04000136 RID: 310
		private Table_cmap ᜈ;

		// Token: 0x04000137 RID: 311
		private Table_hmtx ᜉ;

		// Token: 0x04000138 RID: 312
		private string \u25D9\u00A1\u0098\u00B0;

		// Token: 0x04000139 RID: 313
		private Table_hhea ᜊ;

		// Token: 0x0400013A RID: 314
		private Table_post ᜋ;

		// Token: 0x0400013B RID: 315
		private Table_glyf ᜌ;

		// Token: 0x0400013C RID: 316
		private OTFont ᜍ;

		// Token: 0x0400013D RID: 317
		private string ᜎ;

		// Token: 0x0400013E RID: 318
		private spr\u24A2 ᜏ;
	}
}
