using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Attachments
{
	/// <summary>
	/// Represents a collection of the attachment objects.
	/// </summary>
	// Token: 0x02000007 RID: 7
	public class PdfAttachmentCollection : PdfCollection, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600001D RID: 29 RVA: 0x00039394 File Offset: 0x00038394
		public PdfAttachmentCollection()
		{
			int num = 11;
			this.ᜀ = new spr\u2077();
			this.ᜁ = new spr\u1C3E();
			base..ctor();
			this.ᜁ.ᜁ(PdfNamedAction.b("있\uea8a\ue08c\uea8e\ue290", num), this.ᜀ);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000393E8 File Offset: 0x000383E8
		internal PdfAttachmentCollection(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 13;
			this.ᜀ = new spr\u2077();
			this.ᜁ = new spr\u1C3E();
			base..ctor();
			this.ᜁ = A_0;
			spr\u1736 spr_u = this.ᜁ.ᜈ(PdfNamedAction.b("캊\ue08c\ued8e\uf490\uf792\uf194\uf296ﶘ\udd9a\uf49c\uf39e쒠킢", num)) as spr\u1736;
			if (spr\u1736.ᜀ(spr_u, null))
			{
				spr\u1C3E spr_u1C3E = spr_u.ᜅ() as spr\u1C3E;
				this.ᜀ = spr_u1C3E.ᜈ(PdfNamedAction.b("얊\uec8c\ue28e\uf490\ue092", num)) as spr\u2077;
				if (this.ᜀ.ᜈ() != 0)
				{
					int num2 = 1;
					for (int i = 0; i < this.ᜀ.ᜈ() / 2; i++)
					{
						if (this.ᜀ.ᜂ(num2) is spr\u1736)
						{
							spr\u1736 spr_u2 = this.ᜀ.ᜂ(num2) as spr\u1736;
							spr\u1C3E spr_u1C3E2 = spr_u2.ᜅ() as spr\u1C3E;
							sprᩏ sprᩏ = new sprᩏ();
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("캊쮌", num)))
							{
								spr\u1C3E spr_u1C3E3 = spr_u1C3E2.ᜈ(PdfNamedAction.b("캊쮌", num)) as spr\u1C3E;
								spr\u1736 spr_u3 = spr_u1C3E3.ᜈ(PdfNamedAction.b("춊", num)) as spr\u1736;
								if (spr\u1736.ᜀ(spr_u3, null))
								{
									sprᩏ = spr_u3.ᜅ() as sprᩏ;
								}
							}
							PdfAttachment pdfAttachment;
							if (sprᩏ != null)
							{
								sprᩏ.ᜅ();
								if (spr_u1C3E2.ᜆ(PdfNamedAction.b("춊", num)))
								{
									pdfAttachment = new PdfAttachment((spr_u1C3E2.ᜈ(PdfNamedAction.b("춊", num)) as sprᡧ).ᜋ(), sprᩏ.ᜃ());
									if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쾊\ue88cﲎ\uf290", num)))
									{
										pdfAttachment.Description = (spr_u1C3E2.ᜈ(PdfNamedAction.b("쾊\ue88cﲎ\uf290", num)) as sprᡧ).ᜋ();
									}
								}
								else
								{
									pdfAttachment = new PdfAttachment((spr_u1C3E2.ᜈ(PdfNamedAction.b("쾊\ue88cﲎ\uf290", num)) as sprᡧ).ᜋ(), sprᩏ.ᜃ());
								}
							}
							else if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쾊\ue88cﲎ\uf290", num)))
							{
								pdfAttachment = new PdfAttachment((spr_u1C3E2.ᜈ(PdfNamedAction.b("쾊\ue88cﲎ\uf290", num)) as sprᡧ).ᜋ());
							}
							else
							{
								pdfAttachment = new PdfAttachment((spr_u1C3E2.ᜈ(PdfNamedAction.b("춊", num)) as sprᡧ).ᜋ());
							}
							base.List.Add(pdfAttachment);
						}
						num2 += 2;
					}
				}
			}
		}

		/// <summary>
		/// Gets attachment by its index in the collection.
		/// </summary>
		/// <param name="index">Index of the attachment.</param>
		/// <returns>Attachment object by its index in the collection.</returns>
		// Token: 0x1700000A RID: 10
		public PdfAttachment this[int index]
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
				return (PdfAttachment)base.List[index];
			}
		}

		/// <summary>
		/// Adds the specified attachment.
		/// </summary>
		/// <param name="attachment">The attachment.</param>
		/// <returns>Position of the inserted attachment.</returns>
		// Token: 0x06000020 RID: 32 RVA: 0x0003971C File Offset: 0x0003871C
		public int Add(PdfAttachment attachment)
		{
			int num = 4;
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
				if (attachment != null)
				{
					int num2 = this.ᜁ(attachment);
					this.ᜁ.\u1718();
					return num2;
				}
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue381\uf083\uf285\ue987\ue989\ue48b\ue38d\uf58fﲑ\ue093", num));
		}

		/// <summary>
		/// Inserts the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="attachment">The attachment.</param>
		// Token: 0x06000021 RID: 33 RVA: 0x00039790 File Offset: 0x00038790
		public void Insert(int index, PdfAttachment attachment)
		{
			int num = 18;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (attachment != null)
				{
					this.ᜀ(index, attachment);
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf18f\ue691\ue093\uf795ﮗ\uf299\uf19bﮝ캟횡", num));
		}

		/// <summary>
		/// Removes the specified attachment.
		/// </summary>
		/// <param name="attachment">The attachment.</param>
		// Token: 0x06000022 RID: 34 RVA: 0x000397F8 File Offset: 0x000387F8
		public void Remove(PdfAttachment attachment)
		{
			int num = 18;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (attachment != null)
				{
					this.ᜀ(attachment);
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf18f\ue691\ue093\uf795ﮗ\uf299\uf19bﮝ캟횡", num));
		}

		/// <summary>
		/// Removes attachment at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		// Token: 0x06000023 RID: 35 RVA: 0x0003985C File Offset: 0x0003885C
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
			this.ᜀ(index);
		}

		/// <summary>
		/// Indexes the of attachment.
		/// </summary>
		/// <param name="attachment">The attachment.</param>
		/// <returns></returns>
		// Token: 0x06000024 RID: 36 RVA: 0x000398A0 File Offset: 0x000388A0
		public int IndexOf(PdfAttachment attachment)
		{
			int num = 9;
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
				if (attachment != null)
				{
					return base.List.IndexOf(attachment);
				}
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue686ﶈﾊ\uec8c\uec8e戀ﺒ\uf094練\ued98", num));
		}

		/// <summary>
		/// Determines whether 
		/// </summary>
		/// <param name="attachment">The attachment.</param>
		/// <returns>
		/// if it contains the specified attachment, set to <c>true</c>.
		/// </returns>
		// Token: 0x06000025 RID: 37 RVA: 0x0003990C File Offset: 0x0003890C
		public bool Contains(PdfAttachment attachment)
		{
			int num = 16;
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
				if (attachment != null)
				{
					return base.List.Contains(attachment);
				}
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uef8d\ue48f\ue691\uf593\uf595\uf097\uf799鍊\uf09d풟", num));
		}

		/// <summary>
		/// Clears the collection.
		/// </summary>
		// Token: 0x06000026 RID: 38 RVA: 0x00039978 File Offset: 0x00038978
		public void Clear()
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
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000399BC File Offset: 0x000389BC
		private int ᜁ(PdfAttachment A_0)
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
			this.ᜀ.ᜃ(new sprᡧ(A_0.FileName));
			this.ᜀ.ᜃ(new spr\u1736(A_0));
			return base.List.Add(A_0);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00039A2C File Offset: 0x00038A2C
		private void ᜀ(int A_0, PdfAttachment A_1)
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
			this.ᜀ.ᜀ(2 * A_0, new sprᡧ(A_1.FileName));
			this.ᜀ.ᜀ(2 * A_0 + 1, new spr\u1736(A_1));
			base.List.Insert(A_0, A_1);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00039AA4 File Offset: 0x00038AA4
		private void ᜀ(PdfAttachment A_0)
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
			int num = base.List.IndexOf(A_0);
			this.ᜀ.ᜁ(2 * num);
			this.ᜀ.ᜁ(2 * num);
			base.List.Remove(A_0);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00039B14 File Offset: 0x00038B14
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
			this.ᜀ.ᜁ(2 * A_0);
			this.ᜀ.ᜁ(2 * A_0);
			base.List.RemoveAt(A_0);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00039B78 File Offset: 0x00038B78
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
			base.List.Clear();
			this.ᜀ.ᜆ();
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00039BCC File Offset: 0x00038BCC
		spr\u23E2 sprℓ.Element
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
				return this.ᜁ;
			}
		}

		// Token: 0x04000024 RID: 36
		private bool \u2460\u0081\u0095\u00A8;

		// Token: 0x04000025 RID: 37
		private int \u2460\u0080\u008D\u0086;

		// Token: 0x04000026 RID: 38
		private long[] \u25D9\u0084\u008Fª;

		// Token: 0x04000027 RID: 39
		private new spr\u2077 ᜀ;

		// Token: 0x04000028 RID: 40
		private long \u25D9\u00AE\u0096\u008F;

		// Token: 0x04000029 RID: 41
		private spr\u1C3E ᜁ;
	}
}
