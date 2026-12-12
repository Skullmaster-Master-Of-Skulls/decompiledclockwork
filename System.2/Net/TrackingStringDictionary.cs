using System;
using System.Collections.Specialized;

namespace System.Net
{
	// Token: 0x02000228 RID: 552
	internal class TrackingStringDictionary : StringDictionary
	{
		// Token: 0x0600144A RID: 5194 RVA: 0x0006B7D0 File Offset: 0x000699D0
		internal TrackingStringDictionary()
			: this(false)
		{
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0006B7D9 File Offset: 0x000699D9
		internal TrackingStringDictionary(bool isReadOnly)
		{
			this.isReadOnly = isReadOnly;
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x0006B7E8 File Offset: 0x000699E8
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x0006B7F0 File Offset: 0x000699F0
		internal bool IsChanged
		{
			get
			{
				return this.isChanged;
			}
			set
			{
				this.isChanged = value;
			}
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x0006B7F9 File Offset: 0x000699F9
		public override void Add(string key, string value)
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("MailCollectionIsReadOnly"));
			}
			base.Add(key, value);
			this.isChanged = true;
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x0006B822 File Offset: 0x00069A22
		public override void Clear()
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("MailCollectionIsReadOnly"));
			}
			base.Clear();
			this.isChanged = true;
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x0006B849 File Offset: 0x00069A49
		public override void Remove(string key)
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("MailCollectionIsReadOnly"));
			}
			base.Remove(key);
			this.isChanged = true;
		}

		// Token: 0x1700043C RID: 1084
		public override string this[string key]
		{
			get
			{
				return base[key];
			}
			set
			{
				if (this.isReadOnly)
				{
					throw new InvalidOperationException(SR.GetString("MailCollectionIsReadOnly"));
				}
				base[key] = value;
				this.isChanged = true;
			}
		}

		// Token: 0x04001613 RID: 5651
		private bool isChanged;

		// Token: 0x04001614 RID: 5652
		private bool isReadOnly;
	}
}
