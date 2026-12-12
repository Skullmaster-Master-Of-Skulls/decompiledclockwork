using System;

namespace System.Web.UI
{
	// Token: 0x02000290 RID: 656
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class HtmlControlPersistableAttribute : Attribute
	{
		// Token: 0x06001EF4 RID: 7924 RVA: 0x00063335 File Offset: 0x00061535
		internal HtmlControlPersistableAttribute(bool persistable)
		{
			this.persistable = persistable;
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x0006334B File Offset: 0x0006154B
		internal bool HtmlControlPersistable
		{
			get
			{
				return this.persistable;
			}
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x00063354 File Offset: 0x00061554
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			HtmlControlPersistableAttribute htmlControlPersistableAttribute = obj as HtmlControlPersistableAttribute;
			return htmlControlPersistableAttribute != null && htmlControlPersistableAttribute.HtmlControlPersistable == this.persistable;
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x00063381 File Offset: 0x00061581
		public override int GetHashCode()
		{
			return this.persistable.GetHashCode();
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x0006338E File Offset: 0x0006158E
		public override bool IsDefaultAttribute()
		{
			return this.Equals(HtmlControlPersistableAttribute.Default);
		}

		// Token: 0x040019BF RID: 6591
		internal static readonly HtmlControlPersistableAttribute Yes = new HtmlControlPersistableAttribute(true);

		// Token: 0x040019C0 RID: 6592
		internal static readonly HtmlControlPersistableAttribute No = new HtmlControlPersistableAttribute(false);

		// Token: 0x040019C1 RID: 6593
		internal static readonly HtmlControlPersistableAttribute Default = HtmlControlPersistableAttribute.Yes;

		// Token: 0x040019C2 RID: 6594
		private bool persistable = true;
	}
}
