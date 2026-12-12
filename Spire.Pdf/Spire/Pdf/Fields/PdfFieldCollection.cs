using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;
using Spire.Pdf.Widget;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents collection of the Pdf fields.
	/// </summary>
	// Token: 0x02000082 RID: 130
	public class PdfFieldCollection : PdfCollection, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600040B RID: 1035 RVA: 0x00084E4C File Offset: 0x00083E4C
		public PdfFieldCollection()
		{
			int num = 15;
			this.ᜀ = PdfNamedAction.b("\ud98c\ue78e\uf490뎒\uf394ﺖﲘ\uf79a列뾞횠쪢톤쾦覨貪횬龮첰钲閴\ud9b6\ud8b8횺\ud8bc龾ꃀ꿂럄ꋆ\ua8c8꿊듌\uefce듐ꯒ볔ꓖ귘\ua8da", num);
			this.ᜁ = new spr\u2077();
			base..ctor();
		}

		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>        
		// Token: 0x17000131 RID: 305
		public virtual PdfField this[int index]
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
				return (PdfField)base.List[index];
			}
		}

		/// <summary>
		/// Gets the  with thier field name.
		/// </summary>   
		// Token: 0x17000132 RID: 306
		public PdfField this[string name]
		{
			get
			{
				int num = 9;
				int num2 = 4;
				int num3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0046;
					case 1:
						if (name == string.Empty)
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
								num2 = 5;
								continue;
							}
						}
						if (true)
						{
						}
						num3 = this.ᜀ(name);
						num2 = 3;
						continue;
					case 2:
						goto IL_006F;
					case 3:
						if (num3 == -1)
						{
							num2 = 2;
							continue;
						}
						goto IL_00EE;
					case 5:
						goto IL_00EC;
					}
					if (name == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 1;
					}
				}
				IL_0046:
				throw new ArgumentNullException(PdfNamedAction.b("\ue986\ue888\ue68a\ue88c", num));
				IL_006F:
				throw new ArgumentException(PdfNamedAction.b("캆\ue788\ue88a\ue28cﶎ\ue390\uf692\uf694\ue396릘ﶚ\uf49c爵춠잢薤즦좨욪좬", num));
				IL_00EC:
				throw new ArgumentException(PdfNamedAction.b("솆\ue088\uee8a\ue18c\ueb8e놐ﶒ\uf494殺ﲘ뮚ﺜﺞ쾠莢쮤좦\udda8讪쾬쪮醰횲\ud8b4잶춸슺", num));
				IL_00EE:
				return this[num3];
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x00084FD8 File Offset: 0x00083FD8
		internal spr\u2077 Items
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
		}

		/// <summary>
		/// Adds the specified field.
		/// </summary>
		/// <param name="field">The field item which is added in the PDF form.</param>
		/// <returns>The field to be added on the page. </returns>
		// Token: 0x0600040F RID: 1039 RVA: 0x0008501C File Offset: 0x0008401C
		public int Add(PdfField field)
		{
			int num = 7;
			if (field != null)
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
					return this.DoAdd(field);
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue384\uee86\uec88\ue78a\ue98c", num));
		}

		/// <summary>
		/// Inserts the the field at the specified index.
		/// </summary>
		/// <param name="index">The index of the field.</param>
		/// <param name="field">The field which should be inserted at the specified index.</param>
		// Token: 0x06000410 RID: 1040 RVA: 0x00085080 File Offset: 0x00084080
		public void Insert(int index, PdfField field)
		{
			int num = 1;
			if (field != null)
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
					this.DoInsert(index, field);
					return;
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u197e\ue880\ue682\ue984\ue386", num));
		}

		/// <summary>
		/// Determines whether field is contained within the collection.
		/// </summary>
		/// <param name="field">Check whether  object is present in the field collection or not.</param>
		/// <returns>
		/// <c>true</c> if field is present in the collection, otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000411 RID: 1041 RVA: 0x000850E8 File Offset: 0x000840E8
		public bool Contains(PdfField field)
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
			return base.List.Contains(field);
		}

		/// <summary>
		/// Gets the index of the field.
		/// </summary>
		/// <param name="field">The  object whose index is requested.</param>
		/// <returns>Index of the field in collection.</returns>
		// Token: 0x06000412 RID: 1042 RVA: 0x00085130 File Offset: 0x00084130
		public int IndexOf(PdfField field)
		{
			int num = 0;
			if (field != null)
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
					return base.List.IndexOf(field);
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u187d\ue97f\ue781\ue883\ue285", num));
		}

		/// <summary>
		/// Removes the specified field in the collection.
		/// </summary>
		/// <param name="field">The  object to be removed from collection.</param>
		// Token: 0x06000413 RID: 1043 RVA: 0x0008519C File Offset: 0x0008419C
		public void Remove(PdfField field)
		{
			int num = 10;
			if (field != null)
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
					this.DoRemove(field);
					return;
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uee87\ue389\ue98b\ue28d\uf48f", num));
		}

		/// <summary>
		/// Removes field at the specified position.
		/// </summary>
		/// <param name="index">The index where to remove the item.</param>
		// Token: 0x06000414 RID: 1044 RVA: 0x00085200 File Offset: 0x00084200
		public void RemoveAt(int index)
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
			this.DoRemoveAt(index);
		}

		/// <summary>
		/// Clears the form field collection.
		/// </summary>
		// Token: 0x06000415 RID: 1045 RVA: 0x00085244 File Offset: 0x00084244
		public void Clear()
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
			this.DoClear();
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00085288 File Offset: 0x00084288
		internal int ᜀ(PdfField A_0, PdfPageBase A_1)
		{
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0 = this.ᜀ(A_0 as PdfFieldWidget, A_1);
					num = 2;
					continue;
				case 2:
					goto IL_0073;
				}
				if (!(A_0 is PdfFieldWidget))
				{
					break;
				}
				num = 0;
			}
			IL_0073:
			return this.DoAdd(A_0);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00085314 File Offset: 0x00084314
		protected virtual int DoAdd(PdfField field)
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
			this.ᜁ.ᜃ(new spr\u1736(field));
			return base.List.Add(field);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0008536C File Offset: 0x0008436C
		protected virtual void DoInsert(int index, PdfField field)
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
			this.ᜁ.ᜀ(index, new spr\u1736(field));
			base.List.Insert(index, field);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000853C8 File Offset: 0x000843C8
		protected virtual void DoRemove(PdfField field)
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
			int num = base.List.IndexOf(field);
			this.ᜁ.ᜁ(num);
			base.List.Remove(field);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00085428 File Offset: 0x00084428
		protected virtual void DoRemoveAt(int index)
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
			this.ᜁ.ᜁ(index);
			base.List.RemoveAt(index);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0008547C File Offset: 0x0008447C
		protected virtual void DoClear()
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
			this.ᜁ.ᜆ();
			base.List.Clear();
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x000854D0 File Offset: 0x000844D0
		private PdfField ᜀ(PdfFieldWidget A_0, PdfPageBase A_1)
		{
			int num = 16;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0174:
				num2 = 4;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_0058;
				}
				break;
			}
			spr\u2077 spr_u;
			spr\u1C3E spr_u1C3E;
			spr\u2077 spr_u3;
			spr\u2077 spr_u4;
			for (;;)
			{
				IL_0035:
				spr\u1736 spr_u2;
				int num3;
				switch (num2)
				{
				case 0:
					if (spr_u != null)
					{
						num2 = 5;
						continue;
					}
					spr_u2 = new spr\u1736(spr_u1C3E);
					num3 = spr_u3.ᜁ(spr_u2);
					num2 = 2;
					continue;
				case 1:
					goto IL_01D4;
				case 2:
					if (num3 >= 0)
					{
						goto IL_0174;
					}
					goto IL_01DE;
				case 3:
					return A_0;
				case 4:
					A_0.Dictionary = spr\u202B.ᜂ(spr_u4.ᜂ(num3)) as spr\u1C3E;
					num2 = 6;
					continue;
				case 5:
					spr_u = new spr\u2077(spr_u);
					A_0.Dictionary.ᜀ(PdfNamedAction.b("얍憐\uf691\ue793", num), spr_u);
					this.ᜀ(spr_u, spr_u3, spr_u4, A_0);
					A_0.Dictionary.ᜇ(PdfNamedAction.b("\ude8d", num));
					num2 = 1;
					continue;
				case 6:
					goto IL_01DE;
				}
				goto IL_0058;
				IL_01DE:
				num3 = this.ᜁ.ᜁ(spr_u2);
				num2 = 3;
			}
			IL_01D4:
			if (true)
			{
			}
			return A_0;
			IL_0058:
			spr_u1C3E = A_0.Dictionary;
			A_0.ᜁ(spr_u1C3E, A_0.CrossTable);
			spr\u1C3E spr_u1C3E2 = A_0.Page.Dictionary;
			spr\u1C3E spr_u1C3E3 = A_1.Dictionary;
			A_0 = A_0.Clone(A_1) as PdfFieldWidget;
			spr_u = A_0.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("얍憐\uf691\ue793", num))) as spr\u2077;
			spr_u3 = A_0.CrossTable.ᜄ(spr_u1C3E2.ᜈ(PdfNamedAction.b("쾍ﺏﲑﮓ\ue295\ueb97", num))) as spr\u2077;
			spr_u4 = A_0.CrossTable.ᜄ(spr_u1C3E3.ᜈ(PdfNamedAction.b("쾍ﺏﲑﮓ\ue295\ueb97", num))) as spr\u2077;
			num2 = 0;
			goto IL_0035;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x000856DC File Offset: 0x000846DC
		private void ᜀ(spr\u2077 A_0, spr\u2077 A_1, spr\u2077 A_2, PdfField A_3)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 11;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					{
						int num3;
						spr\u23E2 spr_u23E = A_2.ᜂ(num3);
						A_0.ᜁ(num4);
						A_0.ᜀ(num4, spr_u23E);
						spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(spr_u23E) as spr\u1C3E;
						num2 = 7;
						continue;
					}
					case 1:
						return;
					case 2:
					{
						spr\u1C3E spr_u1C3E;
						spr_u1C3E.ᜀ(PdfNamedAction.b("튁\ue583\uf485\ued87\ue489\uf88b", num), new spr\u1736(A_3));
						num2 = 4;
						continue;
					}
					case 3:
						goto IL_0135;
					case 4:
						goto IL_0186;
					case 5:
						goto IL_0135;
					case 6:
					{
						num4 = 0;
						int num5 = A_0.ᜈ();
						num2 = 3;
						continue;
					}
					case 7:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("튁\ue583\uf485\ued87\ue489\uf88b", num)))
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						goto IL_0186;
					}
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A0;
						default:
						{
							if (false)
							{
							}
							int num5;
							if (num4 >= num5)
							{
								num2 = 1;
								continue;
							}
							spr\u1736 spr_u = A_0.ᜂ(num4) as spr\u1736;
							num2 = 9;
							continue;
						}
						}
						break;
					case 9:
						if (A_1 != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0186;
					case 10:
					{
						int num3;
						if (num3 >= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0186;
					}
					case 12:
					{
						spr\u1736 spr_u;
						int num3 = A_1.ᜁ(spr_u);
						goto IL_01A0;
					}
					}
					if (A_0 != null)
					{
						num2 = 6;
						continue;
					}
					break;
					IL_0135:
					num2 = 8;
					continue;
					IL_0186:
					num4++;
					num2 = 5;
					continue;
					IL_01A0:
					num2 = 10;
				}
				return;
			}
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000858AC File Offset: 0x000848AC
		private int ᜀ(string A_0)
		{
			switch (0)
			{
			default:
			{
				for (;;)
				{
					int num = -1;
					int num2 = 1;
					for (;;)
					{
						IEnumerator enumerator;
						switch (num2)
						{
						case 0:
							goto IL_0149;
						case 1:
							if (this.ᜂ == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_017C;
						case 2:
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_00DF;
									case 2:
										num2 = 0;
										continue;
									case 4:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 2;
											continue;
										}
										PdfField pdfField = (PdfField)enumerator.Current;
										num++;
										string[] array = pdfField.Name.Split(new char[] { '[' });
										this.ᜂ.Add(array[0], num);
										num2 = 1;
										continue;
									}
									}
									IL_006F:
									num2 = 4;
									continue;
									goto IL_006F;
								}
								IL_00DF:
								goto IL_017C;
							}
							finally
							{
								for (;;)
								{
									for (;;)
									{
										IDisposable disposable = enumerator as IDisposable;
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											break;
										default:
											if (false)
											{
											}
											num2 = 2;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													disposable.Dispose();
													num2 = 1;
													continue;
												case 1:
													goto IL_0146;
												case 2:
													if (disposable != null)
													{
														num2 = 0;
														continue;
													}
													goto IL_0148;
												}
												break;
											}
											break;
										}
									}
								}
								IL_0146:
								IL_0148:;
							}
							goto IL_0149;
						}
						break;
						IL_0149:
						this.ᜂ = new Dictionary<string, int>();
						enumerator = base.List.GetEnumerator();
						num2 = 2;
					}
				}
				IL_017C:
				if (true)
				{
				}
				int num3 = -1;
				this.ᜂ.TryGetValue(A_0, out num3);
				return num3;
			}
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00085A60 File Offset: 0x00084A60
		spr\u23E2 sprℓ.Element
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
				return this.ᜁ;
			}
		}

		// Token: 0x04000505 RID: 1285
		private byte \u2593\u009E\u0083\u0092;

		// Token: 0x04000506 RID: 1286
		private bool \u2609\u00A3\u008B\u008F;

		// Token: 0x04000507 RID: 1287
		private int \u2460\u00A5\u0080\u007F;

		// Token: 0x04000508 RID: 1288
		internal new string ᜀ;

		// Token: 0x04000509 RID: 1289
		private float \u25D8\u00A2\u00A3\u008F;

		// Token: 0x0400050A RID: 1290
		private long[] \u2593\u009D\u0090ª;

		// Token: 0x0400050B RID: 1291
		private long \u25D8\u00A7\u0099\u00B0;

		// Token: 0x0400050C RID: 1292
		private spr\u2077 ᜁ;

		// Token: 0x0400050D RID: 1293
		private Dictionary<string, int> ᜂ;
	}
}
