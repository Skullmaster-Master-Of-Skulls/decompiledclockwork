using System;
using System.Collections.ObjectModel;

namespace System.Net.Mail
{
	/// <summary>Stores attachments to be sent as part of an email message.</summary>
	// Token: 0x02000258 RID: 600
	public sealed class AttachmentCollection : Collection<Attachment>, IDisposable
	{
		// Token: 0x060016D8 RID: 5848 RVA: 0x00075C2C File Offset: 0x00073E2C
		internal AttachmentCollection()
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Net.Mail.AttachmentCollection" />.</summary>
		// Token: 0x060016D9 RID: 5849 RVA: 0x00075C34 File Offset: 0x00073E34
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			foreach (Attachment attachment in this)
			{
				attachment.Dispose();
			}
			base.Clear();
			this.disposed = true;
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x00075C94 File Offset: 0x00073E94
		protected override void RemoveItem(int index)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			base.RemoveItem(index);
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x00075CB6 File Offset: 0x00073EB6
		protected override void ClearItems()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			base.ClearItems();
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x00075CD7 File Offset: 0x00073ED7
		protected override void SetItem(int index, Attachment item)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x00075D08 File Offset: 0x00073F08
		protected override void InsertItem(int index, Attachment item)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x04001759 RID: 5977
		private bool disposed;
	}
}
