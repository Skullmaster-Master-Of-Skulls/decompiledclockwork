using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Grid
{
	// Token: 0x02000180 RID: 384
	public class PdfGridColumnCollection : IEnumerable
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value></value>
		// Token: 0x1700034D RID: 845
		public PdfGridColumn this[int index]
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (index < this.Count)
						{
							goto IL_007D;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007B;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_007B;
					case 3:
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (index < 0)
					{
						break;
					}
					num = 3;
				}
				IL_0040:
				throw new IndexOutOfRangeException();
				IL_007B:
				goto IL_0040;
				IL_007D:
				return this.ᜁ[index];
			}
		}

		/// <summary>
		/// Gets the count.
		/// </summary>
		/// <value>The count.</value>
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x000BD9D0 File Offset: 0x000BC9D0
		public int Count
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
				return this.ᜁ.Count;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x000BDA18 File Offset: 0x000BCA18
		internal float Width
		{
			get
			{
				for (;;)
				{
					IL_0000:
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0075;
						case 2:
							this.ᜂ = this.ᜀ();
							if (true)
							{
							}
							num = 1;
							continue;
						}
						if (this.ᜂ != -3.4028235E+38f)
						{
							goto IL_0077;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
					}
				}
				IL_0075:
				IL_0077:
				return this.ᜂ;
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x000BDAA4 File Offset: 0x000BCAA4
		public PdfGridColumnCollection(PdfGrid grid)
		{
			this.ᜀ = grid;
			this.ᜁ = new List<PdfGridColumn>();
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x000BDAE0 File Offset: 0x000BCAE0
		internal void ᜂ()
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
			this.ᜁ.Clear();
		}

		/// <summary>
		/// Adds this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000AF8 RID: 2808 RVA: 0x000BDB28 File Offset: 0x000BCB28
		public PdfGridColumn Add()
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
			PdfGridColumn pdfGridColumn = new PdfGridColumn(this.ᜀ);
			this.ᜁ.Add(pdfGridColumn);
			return pdfGridColumn;
		}

		/// <summary>
		/// Adds the specified count.
		/// </summary>
		/// <param name="count">The count.</param>
		// Token: 0x06000AF9 RID: 2809 RVA: 0x000BDB7C File Offset: 0x000BCB7C
		public void Add(int count)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (num >= count)
							{
								num2 = 4;
								continue;
							}
							this.ᜁ.Add(new PdfGridColumn(this.ᜀ));
							List<PdfGridRow>.Enumerator enumerator = this.ᜀ.Rows.GetEnumerator();
							num2 = 2;
							continue;
						}
						case 1:
							goto IL_008B;
						case 2:
							try
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
								{
									IL_00F9:
									List<PdfGridRow>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 0;
									}
									else
									{
										PdfGridRow pdfGridRow = enumerator.Current;
										PdfGridCell pdfGridCell = new PdfGridCell();
										pdfGridCell.Value = "";
										pdfGridRow.Cells.ᜀ(pdfGridCell);
										num2 = 2;
									}
									break;
								}
								default:
									if (false)
									{
									}
									num2 = 1;
									break;
								}
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 3;
										continue;
									case 3:
										goto IL_0146;
									case 4:
										goto IL_00F9;
									}
									IL_00F0:
									num2 = 4;
									continue;
									goto IL_00F0;
								}
								IL_0146:
								goto IL_0040;
							}
							finally
							{
								List<PdfGridRow>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							return;
							IL_0040:
							num++;
							num2 = 1;
							continue;
						case 3:
							if (true)
							{
							}
							goto IL_008B;
						case 4:
							return;
						}
						break;
						IL_008B:
						num2 = 0;
					}
				}
				return;
			}
		}

		/// <summary>
		/// Adds the specified column.
		/// </summary>
		/// <param name="column">The column.</param>
		// Token: 0x06000AFA RID: 2810 RVA: 0x000BDCF4 File Offset: 0x000BCCF4
		public void Add(PdfGridColumn column)
		{
			int num = 11;
			if (column == null)
			{
				for (;;)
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
						goto IL_002C;
					}
				}
				IL_002C:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uea88\ue48a\ue18c搜ﲐﶒ", num));
			}
			this.ᜁ.Add(column);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x000BDD60 File Offset: 0x000BCD60
		internal void ᜀ(int A_0)
		{
			int num = 2;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
				{
					if (num2 >= A_0)
					{
						num = 1;
						continue;
					}
					PdfGridColumn pdfGridColumn = new PdfGridColumn(this.ᜀ);
					this.ᜁ.Add(pdfGridColumn);
					num2++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				}
				case 1:
					goto IL_00BC;
				case 3:
					goto IL_00A2;
				case 4:
					return;
				case 5:
					goto IL_00A2;
				}
				IL_0032:
				if (this.ᜃ == (float)A_0)
				{
					num = 4;
					continue;
				}
				if (true)
				{
				}
				num2 = A_0 - 1;
				num = 3;
				continue;
				goto IL_0032;
				IL_00A2:
				num = 0;
			}
			return;
			IL_00BC:
			this.ᜃ = (float)A_0;
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x000BDE34 File Offset: 0x000BCE34
		internal float ᜀ()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0065:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_003C;
			}
			int num2;
			int count;
			float num3;
			for (;;)
			{
				IL_001E:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0063;
				case 1:
					if (num2 >= count)
					{
						num = 3;
						continue;
					}
					num3 += this.ᜁ[num2].Width;
					num2++;
					num = 2;
					continue;
				case 2:
					goto IL_00A8;
				case 3:
					return num3;
				}
				goto IL_003C;
			}
			IL_0063:
			IL_00A8:
			goto IL_0065;
			IL_003C:
			num3 = 0f;
			this.ᜀ.ᜈ();
			num2 = 0;
			count = this.ᜁ.Count;
			num = 0;
			goto IL_001E;
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x000BDEEC File Offset: 0x000BCEEC
		internal float[] ᜀ(float A_0)
		{
			switch (0)
			{
			default:
			{
				float[] array;
				for (;;)
				{
					array = new float[this.Count];
					int num = this.Count;
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							goto IL_019E;
						case 1:
							if (num4 >= this.Count)
							{
								num3 = 4;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01D7;
							default:
							{
								if (false)
								{
								}
								float num5 = A_0 / (float)num;
								num3 = 3;
								continue;
							}
							}
							break;
						case 2:
						{
							float num5;
							array[num4] = num5;
							num3 = 11;
							continue;
						}
						case 3:
							if (array[num4] <= 0f)
							{
								num3 = 2;
								continue;
							}
							goto IL_00BC;
						case 4:
							goto IL_0194;
						case 5:
							goto IL_0169;
						case 6:
							goto IL_01C7;
						case 7:
							goto IL_0169;
						case 8:
							goto IL_01D7;
						case 9:
							A_0 -= this.ᜁ[num2].Width;
							num--;
							num3 = 6;
							continue;
						case 10:
							if (this.ᜁ[num2].Width > 0f)
							{
								num3 = 9;
								continue;
							}
							goto IL_01C7;
						case 11:
							goto IL_00BC;
						case 12:
							if (num2 >= this.Count)
							{
								num3 = 13;
								continue;
							}
							array[num2] = this.ᜁ[num2].Width;
							num3 = 10;
							continue;
						case 13:
							num4 = 0;
							num3 = 5;
							continue;
						}
						break;
						IL_00BC:
						num4++;
						num3 = 7;
						continue;
						IL_0169:
						num3 = 1;
						continue;
						IL_019E:
						num3 = 12;
						continue;
						IL_01D7:
						goto IL_019E;
						IL_01C7:
						num2++;
						num3 = 8;
					}
				}
				IL_0194:
				if (true)
				{
				}
				return array;
			}
			}
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x000BE0D4 File Offset: 0x000BD0D4
		public IEnumerator GetEnumerator()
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
			return new PdfGridColumnCollection.ᜀ(this);
		}

		// Token: 0x04000B40 RID: 2880
		private PdfGrid ᜀ;

		// Token: 0x04000B41 RID: 2881
		private List<PdfGridColumn> ᜁ = new List<PdfGridColumn>();

		// Token: 0x04000B42 RID: 2882
		private float ᜂ = float.MinValue;

		// Token: 0x04000B43 RID: 2883
		private float ᜃ;

		// Token: 0x02000181 RID: 385
		private struct ᜀ : IEnumerator
		{
			// Token: 0x06000AFF RID: 2815 RVA: 0x000BE11C File Offset: 0x000BD11C
			internal ᜀ(PdfGridColumnCollection A_0)
			{
				int num = 9;
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\ue486\ue688\ue78a\uf88c\ue28eﾐ킒杖ﮖ\uf598ﺚﺜ\ueb9e좠첢쮤", num));
				}
				this.ᜀ = A_0;
				this.ᜁ = -1;
			}

			// Token: 0x06000B00 RID: 2816 RVA: 0x000BE15C File Offset: 0x000BD15C
			public object ᜂ()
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
				this.ᜀ();
				return this.ᜀ[this.ᜁ];
			}

			// Token: 0x06000B01 RID: 2817 RVA: 0x000BE1B0 File Offset: 0x000BD1B0
			public bool ᜁ()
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
				this.ᜁ++;
				return this.ᜁ < this.ᜀ.Count;
			}

			// Token: 0x06000B02 RID: 2818 RVA: 0x000BE20C File Offset: 0x000BD20C
			public void ᜃ()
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
				this.ᜁ = -1;
			}

			// Token: 0x06000B03 RID: 2819 RVA: 0x000BE250 File Offset: 0x000BD250
			private void ᜀ()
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
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (this.ᜁ >= this.ᜀ.Count)
							{
								if (true)
								{
								}
								num = 1;
								continue;
							}
							return;
						case 1:
							goto IL_008A;
						case 2:
							num = 0;
							continue;
						}
						if (this.ᜁ < 0)
						{
							goto IL_004F;
						}
						num = 2;
					}
					return;
				}
				}
				IL_004F:
				throw new IndexOutOfRangeException();
				IL_008A:
				goto IL_004F;
			}

			// Token: 0x04000B44 RID: 2884
			private PdfGridColumnCollection ᜀ;

			// Token: 0x04000B45 RID: 2885
			private int ᜁ;
		}
	}
}
