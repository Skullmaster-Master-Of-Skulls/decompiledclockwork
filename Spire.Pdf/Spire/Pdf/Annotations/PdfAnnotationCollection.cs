using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents collection of  objects.
	/// </summary>
	// Token: 0x0200008A RID: 138
	public class PdfAnnotationCollection : PdfCollection, sprℓ
	{
		/// <summary>
		/// Gets the  object at the specified position.
		/// </summary>
		/// <param name="index">The index value of the annotation in the collection. </param>
		/// <returns>Annotation object at the specified position.</returns>
		// Token: 0x1700014E RID: 334
		public virtual PdfAnnotation this[int index]
		{
			get
			{
				int num = 10;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A5;
					case 1:
						goto IL_0059;
					case 2:
						if (index > base.Count - 1)
						{
							num2 = 0;
							continue;
						}
						goto IL_00A7;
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
						num2 = 1;
						continue;
					}
					IL_0059:
					num2 = 2;
				}
				IL_005B:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue187\ue489\ue88b\ueb8d\ue88f", num), PdfNamedAction.b("솇\ue489\ue88b\ueb8d\ue88f늑ﶓ\ue595뢗\uf599\ue99b\uea9d肟춡슣蚥\udaa7쮩슫즭햯鲱", num));
				IL_00A5:
				goto IL_005B;
				IL_00A7:
				return (PdfAnnotation)base.List[index];
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0008EFBC File Offset: 0x0008DFBC
		internal spr\u2077 Annotations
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

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060004AF RID: 1199 RVA: 0x0008F000 File Offset: 0x0008E000
		public PdfAnnotationCollection()
		{
			int num = 13;
			this.ᜀ = PdfNamedAction.b("\udf8a\ue58c\ue68e\ue290뎒\uf494練\uf798\uf49a\ue99cﺞ햠슢톤캦욨얪趬잮킰ힲ閴햶\udcb8\udeba펼龾ꃀ꿂럄ꋆ\ua8c8꿊듌\uefce냐럒뇔닖뷘ﯚ\ua9dc냞쇠鏢蓤胦賨", num);
			this.ᜁ = PdfNamedAction.b("쪊\ue38c\ue18eﺐ\ue792\uf494\ue396\uf098\uf49a\uf39c뾞좠킢薤즦욨\udfaa趬첮\udeb0\uddb2솴횶킸햺\ud8bc\udbbe\ue1c0ꫂꯄ\ue7c6\uaac8\ua4caꇌꏎ듐냒ꇔ뻖뛘뗚\uf3dc", num);
			this.ᜃ = new spr\u2077();
			base..ctor();
		}

		/// <summary>
		/// Creates new annotation collection for the specified page.
		/// </summary>
		/// <param name="page">Page which collection is created for.</param>
		// Token: 0x060004B0 RID: 1200 RVA: 0x0008F050 File Offset: 0x0008E050
		public PdfAnnotationCollection(PdfNewPage page)
		{
			int num = 6;
			this.ᜀ = PdfNamedAction.b("킃\uee85\ue187黎겋\uef8dﺏﲑﮓ\ue295聯\uee99ﶛ\uea9d즟춡쪣蚥삧쮩좫躭튯ힱ톳\ud8b5颷\udbb9킻첽ꖿꏁꃃ뿅\ue8c7ꯉ\ua8cb\uaacd뗏뛑\uf4d3ꋕ럗龎곛뿝蟟蟡", num);
			this.ᜁ = PdfNamedAction.b("얃\ue885\ue687\ue589\uf88b\uef8d\ue48fﮑﮓ\uf895뢗\uf399\uef9b뺝캟춡킣蚥쮧얩슫\udaad톯\udbb1\udab3펵\udcb7骹햻킽\ue0bfꇁꯃ\uaac5\ua4c7꿉꿋뫍맏뷑뫓\uf8d5", num);
			this.ᜃ = new spr\u2077();
			base..ctor();
			if (page == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf483\ue785\uef87\uef89", num));
			}
			this.ᜂ = page;
		}

		/// <summary>
		/// Adds a new annotation to collection. 
		/// </summary>
		/// <param name="annotation">The new annotation to be added to collection.</param>
		/// <returns>Position of the annotation in collection.</returns>
		// Token: 0x060004B1 RID: 1201 RVA: 0x0008F0C0 File Offset: 0x0008E0C0
		public virtual int Add(PdfAnnotation annotation)
		{
			int num = 6;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0064;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0066;
					default:
						if (false)
						{
						}
						if (annotation is PdfTextMarkupAnnotation)
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						goto IL_00BB;
					}
					break;
				case 3:
					goto IL_0042;
				case 4:
				{
					PdfTextMarkupAnnotation pdfTextMarkupAnnotation = annotation as PdfTextMarkupAnnotation;
					pdfTextMarkupAnnotation.ᜀ(this.ᜂ.Size);
					num2 = 1;
					continue;
				}
				}
				if (annotation == null)
				{
					num2 = 3;
					continue;
				}
				IL_0066:
				num2 = 2;
			}
			IL_0042:
			throw new ArgumentNullException(PdfNamedAction.b("\ue583\ue885\ue687\ue589\uf88b\uef8d\ue48fﮑﮓ\uf895", num));
			IL_0064:
			IL_00BB:
			this.ᜂ(annotation);
			return this.DoAdd(annotation);
		}

		/// <summary>
		/// Cleares the collection.
		/// </summary>
		// Token: 0x060004B2 RID: 1202 RVA: 0x0008F198 File Offset: 0x0008E198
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

		/// <summary>
		/// Searches the collection for the specified annotation. 
		/// </summary>
		/// <param name="annotation">The annotation to search for.</param>
		/// <returns>True, if annotation is contained in collection. Otherwise - false.</returns>
		// Token: 0x060004B3 RID: 1203 RVA: 0x0008F1DC File Offset: 0x0008E1DC
		public bool Contains(PdfAnnotation annotation)
		{
			int num = 11;
			if (annotation == null)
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
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue888\ue58a\ue38c\ue08e\ue590\uf292\ue194ﺖ\uf698\uf59a", num));
			}
			return base.List.Contains(annotation);
		}

		/// <summary>
		/// Searches the collection for the specified annotation. 
		/// </summary>
		/// <param name="annotation">The Annotation to search.</param>
		/// <returns>Index of the element in the collection, if exists, or -1 if the element does not exist in the collection.</returns>
		// Token: 0x060004B4 RID: 1204 RVA: 0x0008F248 File Offset: 0x0008E248
		public int IndexOf(PdfAnnotation annotation)
		{
			int num = 3;
			if (annotation == null)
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
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue080\ued82\ueb84\ue886ﶈ\uea8a歷\ue68eﺐﶒ", num));
			}
			return base.List.IndexOf(annotation);
		}

		/// <summary>
		/// Inserts annotation to the collection at the specified index.
		/// </summary>
		/// <param name="index">Index where to insert the element.</param>
		/// <param name="annotation">The annotation to insert in the collection.</param>
		// Token: 0x060004B5 RID: 1205 RVA: 0x0008F2B4 File Offset: 0x0008E2B4
		public void Insert(int index, PdfAnnotation annotation)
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
			this.DoInsert(index, annotation);
		}

		/// <summary>
		/// Removes the element at the specified field.
		/// </summary>
		/// <param name="index">The index of the element to remove.</param>
		// Token: 0x060004B6 RID: 1206 RVA: 0x0008F2F8 File Offset: 0x0008E2F8
		public void RemoveAt(int index)
		{
			int num = 16;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0051;
				case 2:
					if (index > base.Count - 1)
					{
						num2 = 3;
						continue;
					}
					goto IL_00A7;
				case 3:
					goto IL_00A5;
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
					num2 = 0;
					continue;
				}
				IL_0051:
				if (true)
				{
				}
				num2 = 2;
			}
			IL_005B:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue78dﺏ\uf691\uf193\uee95", num), PdfNamedAction.b("잍ﺏ\uf691\uf193\uee95뢗\uf399\uef9b뺝쾟힡킣蚥잧첩貫\udcad톯\udcb1펳펵隷", num));
			IL_00A5:
			goto IL_005B;
			IL_00A7:
			this.ᜀ(index);
		}

		/// <summary>
		/// Removes the element from the collection. 
		/// </summary>
		/// <param name="field">The element to remove.</param>
		// Token: 0x060004B7 RID: 1207 RVA: 0x0008F3B4 File Offset: 0x0008E3B4
		public void Remove(PdfAnnotation annot)
		{
			int num = 4;
			if (annot == null)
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
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue381\uea83\ue885\ue787ﺉ\ued8b揄憐\ufd91望", num));
			}
			this.DoRemove(annot);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0008F418 File Offset: 0x0008E418
		internal void ᜂ(PdfAnnotation A_0)
		{
			int num = 14;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0068;
				case 2:
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0068:
					A_0.Dictionary.ᜀ(PdfNamedAction.b("쪋", num), 4);
					if (true)
					{
					}
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					if (this.ᜂ.Document.Conformance != PdfConformanceLevel.Pdf_A1B)
					{
						return;
					}
					num2 = 1;
					break;
				}
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0008F4BC File Offset: 0x0008E4BC
		private int ᜁ(PdfAnnotation A_0)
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
			A_0.ᜀ(this.ᜂ);
			int num = base.List.Add(A_0);
			this.ᜃ.ᜃ(new spr\u1736(A_0));
			return num;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0008F524 File Offset: 0x0008E524
		private void ᜀ(int A_0, PdfAnnotation A_1)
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
			A_1.ᜀ(this.ᜂ);
			base.List.Insert(A_0, A_1);
			this.ᜃ.ᜀ(A_0, new spr\u1736(A_1));
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0008F58C File Offset: 0x0008E58C
		private void ᜀ(PdfAnnotation A_0)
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
			int num = base.List.IndexOf(A_0);
			A_0.ᜀ(null);
			base.List.Remove(A_0);
			this.ᜃ.ᜁ(num);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0008F5F4 File Offset: 0x0008E5F4
		private void ᜀ(int A_0)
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
			this.DoRemoveAt(A_0);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0008F638 File Offset: 0x0008E638
		protected virtual int DoAdd(PdfAnnotation annot)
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
			annot.ᜀ(this.ᜂ);
			this.ᜃ.ᜃ(new spr\u1736(annot));
			return base.List.Add(annot);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0008F69C File Offset: 0x0008E69C
		protected virtual void DoInsert(int index, PdfAnnotation annot)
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
			this.ᜃ.ᜀ(index, new spr\u1736(annot));
			base.List.Insert(index, annot);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0008F6F8 File Offset: 0x0008E6F8
		protected virtual void DoClear()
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
			this.ᜃ.ᜆ();
			base.List.Clear();
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0008F74C File Offset: 0x0008E74C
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
			this.ᜃ.ᜁ(index);
			base.List.RemoveAt(index);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0008F7A0 File Offset: 0x0008E7A0
		protected virtual void DoRemove(PdfAnnotation annot)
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
			int num = base.List.IndexOf(annot);
			this.ᜃ.ᜁ(num);
			base.List.RemoveAt(num);
		}

		/// <summary>
		/// Gets Pdf primitive representing this object.
		/// </summary>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0008F800 File Offset: 0x0008E800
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
				return this.ᜃ;
			}
		}

		// Token: 0x04000531 RID: 1329
		private new string ᜀ;

		// Token: 0x04000532 RID: 1330
		private string ᜁ;

		// Token: 0x04000533 RID: 1331
		private string \u2609\u0086ª\u00A2;

		// Token: 0x04000534 RID: 1332
		private PdfNewPage ᜂ;

		// Token: 0x04000535 RID: 1333
		private bool[] \u25D9\u0097\u0080\u00A7;

		// Token: 0x04000536 RID: 1334
		private spr\u2077 ᜃ;
	}
}
