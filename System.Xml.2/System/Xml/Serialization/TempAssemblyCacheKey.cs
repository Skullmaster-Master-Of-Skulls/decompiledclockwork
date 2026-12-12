using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200013D RID: 317
	internal class TempAssemblyCacheKey
	{
		// Token: 0x060016E7 RID: 5863 RVA: 0x00065AC9 File Offset: 0x00063CC9
		internal TempAssemblyCacheKey(string ns, object type)
		{
			this.type = type;
			this.ns = ns;
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x00065AE0 File Offset: 0x00063CE0
		public override bool Equals(object o)
		{
			TempAssemblyCacheKey tempAssemblyCacheKey = o as TempAssemblyCacheKey;
			return tempAssemblyCacheKey != null && tempAssemblyCacheKey.type == this.type && tempAssemblyCacheKey.ns == this.ns;
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x00065B1A File Offset: 0x00063D1A
		public override int GetHashCode()
		{
			return ((this.ns != null) ? this.ns.GetHashCode() : 0) ^ ((this.type != null) ? this.type.GetHashCode() : 0);
		}

		// Token: 0x04000AAA RID: 2730
		private string ns;

		// Token: 0x04000AAB RID: 2731
		private object type;
	}
}
