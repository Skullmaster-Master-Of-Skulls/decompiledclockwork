using System;

namespace System.Web.UI
{
	// Token: 0x020002AE RID: 686
	internal class InternalControlCollection : ControlCollection
	{
		// Token: 0x06001FA4 RID: 8100 RVA: 0x00061A10 File Offset: 0x0005FC10
		internal InternalControlCollection(Control owner)
			: base(owner)
		{
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x00061A19 File Offset: 0x0005FC19
		private void ThrowNotSupportedException()
		{
			throw new HttpException(SR.GetString("Control_does_not_allow_children", new object[] { base.Owner.GetType().ToString() }));
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x0006542D File Offset: 0x0006362D
		public override void Add(Control child)
		{
			this.ThrowNotSupportedException();
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x0006542D File Offset: 0x0006362D
		public override void AddAt(int index, Control child)
		{
			this.ThrowNotSupportedException();
		}
	}
}
