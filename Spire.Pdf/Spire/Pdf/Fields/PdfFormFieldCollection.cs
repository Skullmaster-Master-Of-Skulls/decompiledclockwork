using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Widget;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents a collection of form fields.
	/// </summary>
	// Token: 0x020000A7 RID: 167
	public class PdfFormFieldCollection : PdfFieldCollection
	{
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0009664C File Offset: 0x0009564C
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00096690 File Offset: 0x00095690
		internal PdfForm Form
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
				int num = 11;
				if (value == null)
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
						throw new ArgumentNullException(PdfNamedAction.b("\uef88\ue48aﾌ\ue28e", num));
					}
				}
				this.ᜀ = value;
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000966F4 File Offset: 0x000956F4
		protected override int DoAdd(PdfField field)
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008C;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C4;
						default:
						{
							if (false)
							{
							}
							string correctName = this.ᜀ.GetCorrectName(text);
							field.ApplyName(correctName);
							num = 0;
							continue;
						}
						}
						break;
					case 2:
						goto IL_008E;
					case 3:
						if (field is PdfFieldWidget)
						{
							num = 6;
							continue;
						}
						text = field.Name;
						num = 4;
						continue;
					case 4:
						goto IL_008E;
					case 5:
						if (this.ᜀ.AutoNaming)
						{
							num = 1;
							continue;
						}
						goto IL_00DD;
					case 6:
						goto IL_00C4;
					}
					break;
					IL_008E:
					this.ᜀ.FieldNames.Add(text);
					num = 5;
					continue;
					IL_00C4:
					text = (field as PdfFieldWidget).ActualFieldName;
					num = 2;
				}
			}
			IL_008C:
			field.ᜀ(this.Form);
			return base.DoAdd(field);
			IL_00DD:
			if (true)
			{
			}
			throw new PdfDocumentException(string.Format(this.ᜀ, text));
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00096820 File Offset: 0x00095820
		protected override void DoInsert(int index, PdfField field)
		{
			if (!this.ᜀ(field.Name))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0055;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				throw new PdfDocumentException(string.Format(this.ᜀ, field.Name));
			}
			IL_0055:
			field.ᜀ(this.Form);
			base.DoInsert(index, field);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00096898 File Offset: 0x00095898
		protected override void DoRemove(PdfField field)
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
			field.ᜀ(null);
			base.DoRemove(field);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000968E4 File Offset: 0x000958E4
		protected override void DoRemoveAt(int index)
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
			PdfField pdfField = (PdfField)base.Items.ᜂ(index);
			pdfField.ᜀ(null);
			base.DoRemoveAt(index);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00096940 File Offset: 0x00095940
		protected override void DoClear()
		{
			IEnumerator enumerator = base.Items.ᜀ();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 1;
						continue;
					case 1:
						goto IL_0097;
					case 3:
						if (enumerator.MoveNext())
						{
							PdfField pdfField = (PdfField)enumerator.Current;
							pdfField.ᜀ(null);
							num = 2;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					IL_0051:
					num = 3;
					continue;
					goto IL_0051;
				}
				IL_0097:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_00D9;
						case 2:
							goto IL_00D7;
						}
						break;
					}
				}
				IL_00D7:
				IL_00D9:;
			}
			base.DoClear();
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00096A48 File Offset: 0x00095A48
		private new bool ᜀ(string A_0)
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
			return this.ᜀ.FieldNames.Contains(A_0);
		}

		// Token: 0x040005D2 RID: 1490
		private string \u2460\u0096\u00B0\u00A6;

		// Token: 0x040005D3 RID: 1491
		private byte[] \u2460\u0091\u008D\u00AD;

		// Token: 0x040005D4 RID: 1492
		private new PdfForm ᜀ;
	}
}
