using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf
{
	/// <summary>
	/// The collection of the sections.
	/// </summary>
	// Token: 0x02000E0A RID: 3594
	public class PdfSectionCollection : sprℓ, IEnumerable
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value></value>
		// Token: 0x17000925 RID: 2341
		public PdfSection this[int index]
		{
			get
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
							break;
						default:
							if (false)
							{
							}
							if (index >= this.Count)
							{
								num = 2;
								continue;
							}
							goto IL_007D;
						}
						break;
					case 2:
						goto IL_007B;
					case 3:
						num = 0;
						continue;
					}
					IL_002A:
					if (true)
					{
					}
					if (index >= 0)
					{
						num = 3;
						continue;
					}
					break;
					goto IL_002A;
				}
				IL_0040:
				throw new IndexOutOfRangeException();
				IL_007B:
				goto IL_0040;
				IL_007D:
				return this.ᜂ[index];
			}
		}

		/// <summary>
		/// Gets the count.
		/// </summary>
		/// <value>The count.</value>
		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06006AB8 RID: 27320 RVA: 0x00569548 File Offset: 0x00568548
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
				return this.ᜂ.Count;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06006AB9 RID: 27321 RVA: 0x00569590 File Offset: 0x00568590
		internal PdfDocumentBase Document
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
				return this.ᜅ;
			}
		}

		// Token: 0x06006ABA RID: 27322 RVA: 0x005695D4 File Offset: 0x005685D4
		internal PdfSectionCollection(PdfDocumentBase A_0)
		{
			int num = 9;
			this.ᜂ = new List<PdfSection>();
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194", num));
			}
			this.ᜅ = A_0;
			this.ᜀ();
		}

		/// <summary>
		/// Creates a section and adds it to the collection.
		/// </summary>
		/// <returns>Created section object.</returns>
		// Token: 0x06006ABB RID: 27323 RVA: 0x00569624 File Offset: 0x00568624
		public PdfSection Add(PdfPageSettings pageSettings)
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
			PdfSection pdfSection = new PdfSection(this.ᜅ, pageSettings);
			this.ᜀ(pdfSection);
			return pdfSection;
		}

		// Token: 0x06006ABC RID: 27324 RVA: 0x00569678 File Offset: 0x00568678
		public PdfSection Add()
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
			PdfSection pdfSection = new PdfSection(this.ᜅ);
			this.ᜀ(pdfSection);
			return pdfSection;
		}

		/// <summary>
		/// Determines the index of the section.
		/// </summary>
		/// <param name="section">The section.</param>
		/// <returns>The index of the section.</returns>
		// Token: 0x06006ABD RID: 27325 RVA: 0x005696C8 File Offset: 0x005686C8
		public int IndexOf(PdfSection section)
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
			spr\u1736 spr_u = new spr\u1736(section);
			return this.ᜁ.ᜁ(spr_u);
		}

		/// <summary>
		/// Inserts the section at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="section">The section.</param>
		// Token: 0x06006ABE RID: 27326 RVA: 0x00569718 File Offset: 0x00568718
		public void Insert(int index, PdfSection section)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005A;
				case 1:
					goto IL_007B;
				case 3:
					if (index >= this.Count)
					{
						num = 1;
						continue;
					}
					goto IL_007D;
				}
				if (true)
				{
				}
				if (index < 0)
				{
					break;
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
					continue;
				}
				IL_005A:
				num = 3;
			}
			IL_005C:
			throw new IndexOutOfRangeException();
			IL_007B:
			goto IL_005C;
			IL_007D:
			spr\u1736 spr_u = this.ᜁ(section);
			this.ᜁ.ᜀ(index, spr_u);
		}

		/// <summary>
		/// Checks whether the collection contains the section.
		/// </summary>
		/// <param name="section">The section object.</param>
		/// <returns>True - if the sections belongs to the collection, False otherwise.</returns>
		// Token: 0x06006ABF RID: 27327 RVA: 0x005697B8 File Offset: 0x005687B8
		public bool Contains(PdfSection section)
		{
			int num = 19;
			if (section != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					int num2 = this.IndexOf(section);
					return num2 >= 0;
				}
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue290\uf692\uf694\ue396\uf098\uf49a\uf39c", num));
		}

		// Token: 0x06006AC0 RID: 27328 RVA: 0x00569824 File Offset: 0x00568824
		public IEnumerator GetEnumerator()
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
			return new PdfSectionCollection.ᜀ(this);
		}

		/// <summary>
		/// Gets the wrapped element.
		/// </summary>
		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06006AC1 RID: 27329 RVA: 0x0056986C File Offset: 0x0056886C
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
				return this.ᜃ;
			}
		}

		// Token: 0x06006AC2 RID: 27330 RVA: 0x005698B0 File Offset: 0x005688B0
		internal void ᜄ()
		{
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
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
						(this.Document as PdfNewDocument).ᜇ();
						num = 2;
						continue;
					}
					break;
				case 2:
					return;
				}
				if (!(this.Document is PdfNewDocument))
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x06006AC3 RID: 27331 RVA: 0x00569938 File Offset: 0x00568938
		internal void ᜃ()
		{
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						PdfSection pdfSection = (PdfSection)enumerator.Current;
						pdfSection.ᜂ();
						num = 2;
						continue;
					}
					case 1:
						goto IL_0075;
					case 2:
						goto IL_0053;
					case 3:
						num = 1;
						continue;
					}
					goto IL_002D;
					IL_0053:
					num = 0;
					continue;
					IL_002D:
					if (true)
					{
					}
					goto IL_0053;
				}
				IL_0075:;
			}
			finally
			{
				for (;;)
				{
					IL_008B:
					IDisposable disposable = enumerator as IDisposable;
					for (;;)
					{
						IL_0092:
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0092;
								default:
									if (false)
									{
									}
									if (disposable != null)
									{
										num = 1;
										continue;
									}
									goto IL_00D3;
								}
								break;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_00D1;
							}
							goto IL_008B;
						}
					}
				}
				IL_00D1:
				IL_00D3:;
			}
		}

		// Token: 0x06006AC4 RID: 27332 RVA: 0x00569A34 File Offset: 0x00568A34
		internal void ᜂ()
		{
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0075;
					case 2:
						num = 1;
						continue;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						PdfSection pdfSection = (PdfSection)enumerator.Current;
						pdfSection.ᜆ();
						if (true)
						{
						}
						num = 0;
						continue;
					}
					}
					IL_0053:
					num = 3;
					continue;
					goto IL_0053;
				}
				IL_0075:;
			}
			finally
			{
				for (;;)
				{
					IL_008B:
					IDisposable disposable = enumerator as IDisposable;
					for (;;)
					{
						IL_0092:
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D1;
							case 1:
								disposable.Dispose();
								num = 0;
								continue;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0092;
								default:
									if (false)
									{
									}
									if (disposable != null)
									{
										num = 1;
										continue;
									}
									goto IL_00D3;
								}
								break;
							}
							goto IL_008B;
						}
					}
				}
				IL_00D1:
				IL_00D3:;
			}
		}

		// Token: 0x06006AC5 RID: 27333 RVA: 0x00569B30 File Offset: 0x00568B30
		internal void ᜀ(PdfNewPage A_0)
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
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						(this.Document as PdfNewDocument).ᜀ(A_0);
						num = 1;
						continue;
					}
					break;
				case 1:
					return;
				}
				if (!(this.Document is PdfNewDocument))
				{
					break;
				}
				num = 0;
			}
		}

		// Token: 0x06006AC6 RID: 27334 RVA: 0x00569BBC File Offset: 0x00568BBC
		private void ᜀ(spr\u1C3E A_0, PdfPageSettings A_1)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_007C:
					num2 = 6;
					break;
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
						if (A_1.Rotate != PdfPageRotateAngle.RotateAngle0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0106;
					case 2:
						goto IL_0140;
					case 3:
					{
						int num3 = (int)((PdfPageRotateAngle)90 * A_1.Rotate);
						spr\u22BC spr_u22BC = new spr\u22BC(num3);
						A_0.ᜀ(PdfNamedAction.b("킁\ueb83\uf285\ue987ﺉ\ue98b", num), spr_u22BC);
						num2 = 11;
						continue;
					}
					case 4:
					{
						PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor();
						float num4 = pdfUnitConvertor.ConvertUnits(1f, A_1.Unit, PdfGraphicsUnit.Point);
						A_0.ᜀ(PdfNamedAction.b("힁\uf783\ue385慎\udf89\ue28b\ue78d\ue48f", num), new spr\u22BC(num4));
						num2 = 12;
						continue;
					}
					case 5:
						if (A_1.Unit != PdfGraphicsUnit.Point)
						{
							num2 = 4;
							continue;
						}
						return;
					case 6:
						goto IL_0085;
					case 7:
					{
						RectangleF rectangleF;
						A_0.ᜀ(PdfNamedAction.b("쾁\ue183\ue285\ue187\ueb89캋\ue18d\ue88f", num), spr\u2077.ᜀ(rectangleF));
						num2 = 2;
						continue;
					}
					case 8:
						if (PdfNewDocument.ᜉ != PdfConformanceLevel.Pdf_X1A2001)
						{
							num2 = 7;
							continue;
						}
						goto IL_0140;
					case 9:
					{
						if (A_1 == null)
						{
							num2 = 10;
							continue;
						}
						RectangleF rectangleF = new RectangleF(PointF.Empty, A_1.Size);
						num2 = 8;
						continue;
					}
					case 10:
						goto IL_0101;
					case 11:
						goto IL_0106;
					case 12:
						goto IL_01A6;
					}
					if (A_0 == null)
					{
						goto IL_007C;
					}
					num2 = 9;
					continue;
					IL_0106:
					num2 = 5;
					continue;
					IL_0140:
					num2 = 0;
				}
				IL_0085:
				throw new ArgumentNullException(PdfNamedAction.b("\ue181\ueb83\ue885ﲇ\ueb89\ue58b\ue08d\uf58f\ue091", num));
				IL_0101:
				throw new ArgumentNullException(PdfNamedAction.b("\uf281\ue583\ue185\ued87\ud989\ue98b揄\ue48fﮑ望\uf195\ueb97", num));
				IL_01A6:
				if (true)
				{
				}
				return;
			}
			}
		}

		// Token: 0x06006AC7 RID: 27335 RVA: 0x00569DD4 File Offset: 0x00568DD4
		private spr\u1736 ᜁ(PdfSection A_0)
		{
			int num = 8;
			spr\u1736 spr_u = new spr\u1736(A_0);
			bool flag = this.ᜁ.ᜀ(spr_u);
			if (!flag)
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
					return spr_u;
				}
			}
			if (true)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("슅ﶇ憎\ue08b\ue78d\uf38f\uf391\ue093\uf395뢗\uf599ﺛ\uf49d얟송킣蚥캧얩\ud9ab삭풯銱\uddb3\ud8b5颷캹풻\udbbd\ue0bfꇁꯃ\uaac5\ua4c7꿉꿋뫍맏뷑뫓\uf8d5", num), PdfNamedAction.b("\uf585\ued87\ue989\uf88b\ue78dﾏﲑ", num));
		}

		// Token: 0x06006AC8 RID: 27336 RVA: 0x00569E54 File Offset: 0x00568E54
		private int ᜁ()
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				IEnumerator enumerator = this.GetEnumerator();
				try
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_0086;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							PdfSection pdfSection = (PdfSection)enumerator.Current;
							num += pdfSection.Count;
							num2 = 3;
							continue;
						}
						case 4:
							num2 = 1;
							continue;
						}
						IL_0061:
						num2 = 2;
						continue;
						goto IL_0061;
					}
					IL_0086:;
				}
				finally
				{
					for (;;)
					{
						IL_009D:
						IDisposable disposable = enumerator as IDisposable;
						for (;;)
						{
							IL_00A4:
							int num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_00E6;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00A4;
									default:
										if (false)
										{
										}
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_00E8;
									}
									break;
								case 2:
									disposable.Dispose();
									num2 = 0;
									continue;
								}
								goto IL_009D;
							}
						}
					}
					IL_00E6:
					IL_00E8:;
				}
				if (true)
				{
				}
				return num;
			}
			}
		}

		// Token: 0x06006AC9 RID: 27337 RVA: 0x00569F70 File Offset: 0x00568F70
		private int ᜀ(PdfSection A_0)
		{
			int num = 5;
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
					spr\u1736 spr_u = this.ᜁ(A_0);
					this.ᜂ.Add(A_0);
					A_0.Parent = this;
					this.ᜁ.ᜃ(spr_u);
					return this.ᜂ.IndexOf(A_0);
				}
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf082\ue084\ue486ﶈ\ue28a\ue28c\ue18e", num));
		}

		// Token: 0x06006ACA RID: 27338 RVA: 0x0056A000 File Offset: 0x00569000
		private void ᜀ()
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜄ = new spr\u22BC(0);
			this.ᜁ = new spr\u2077();
			this.ᜃ = new spr\u1C3E();
			this.ᜃ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜃ.ᜀ(PdfNamedAction.b("\ud88b\uf78d\ue08f\uf791", num), new spr\u2017(PdfNamedAction.b("\udc8b\uef8d\uf78f\uf791\ue793", num)));
			this.ᜃ.ᜀ(PdfNamedAction.b("잋\ue78d\uf48f\ue191", num), this.ᜁ);
			this.ᜃ.ᜀ(PdfNamedAction.b("쾋\ue18d\ue58fﲑ\ue093", num), this.ᜄ);
			this.ᜃ.ᜀ(PdfNamedAction.b("\ude8b\ueb8d\ue38f\ufd91\ue193\ue495ﮗﾙ\uef9b", num), new spr\u1C3E());
			this.ᜀ(this.ᜃ, this.ᜅ.PageSettings);
		}

		// Token: 0x06006ACB RID: 27339 RVA: 0x0056A11C File Offset: 0x0056911C
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.ᜄ.ᜀ(this.ᜁ());
			this.ᜀ(this.ᜃ, this.ᜅ.PageSettings);
		}

		// Token: 0x040054E3 RID: 21731
		internal const int ᜀ = 90;

		// Token: 0x040054E4 RID: 21732
		private spr\u2077 ᜁ;

		// Token: 0x040054E5 RID: 21733
		private List<PdfSection> ᜂ;

		// Token: 0x040054E6 RID: 21734
		private spr\u1C3E ᜃ;

		// Token: 0x040054E7 RID: 21735
		private spr\u22BC ᜄ;

		// Token: 0x040054E8 RID: 21736
		private PdfDocumentBase ᜅ;

		// Token: 0x02000E0B RID: 3595
		private struct ᜀ : IEnumerator
		{
			// Token: 0x06006ACC RID: 27340 RVA: 0x0056A180 File Offset: 0x00569180
			internal ᜀ(PdfSectionCollection A_0)
			{
				int num = 11;
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("愈\uee8a\uee8cﮎ\uf890ﲒﮔ풖\uf698\uf79a\uf19c爵슠힢첤좦잨", num));
				}
				this.ᜀ = A_0;
				this.ᜁ = -1;
			}

			// Token: 0x06006ACD RID: 27341 RVA: 0x0056A1C0 File Offset: 0x005691C0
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

			// Token: 0x06006ACE RID: 27342 RVA: 0x0056A214 File Offset: 0x00569214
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

			// Token: 0x06006ACF RID: 27343 RVA: 0x0056A270 File Offset: 0x00569270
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

			// Token: 0x06006AD0 RID: 27344 RVA: 0x0056A2B4 File Offset: 0x005692B4
			private void ᜀ()
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0029;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 1:
						goto IL_008A;
					case 2:
						if (this.ᜁ >= this.ᜀ.Count)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						return;
					}
					goto IL_0020;
					IL_0029:
					num = 0;
					continue;
					IL_0020:
					if (this.ᜁ >= 0)
					{
						goto IL_0029;
					}
					break;
				}
				IL_0059:
				throw new IndexOutOfRangeException();
				IL_008A:
				goto IL_0059;
			}

			// Token: 0x040054E9 RID: 21737
			private PdfSectionCollection ᜀ;

			// Token: 0x040054EA RID: 21738
			private int ᜁ;
		}
	}
}
