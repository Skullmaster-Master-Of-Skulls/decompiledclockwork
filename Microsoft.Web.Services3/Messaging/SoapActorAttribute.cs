using System;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x0200009E RID: 158
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SoapActorAttribute : Attribute
	{
		// Token: 0x060004E1 RID: 1249 RVA: 0x00013B0A File Offset: 0x00012B0A
		public SoapActorAttribute()
		{
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00013B12 File Offset: 0x00012B12
		public SoapActorAttribute(string actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			if (actor.Equals("*"))
			{
				this._actor = null;
				return;
			}
			this._actor = new Uri(actor);
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00013B49 File Offset: 0x00012B49
		public Uri Actor
		{
			get
			{
				return this._actor;
			}
		}

		// Token: 0x040004A1 RID: 1185
		private const string WildcardActor = "*";

		// Token: 0x040004A2 RID: 1186
		private Uri _actor;
	}
}
