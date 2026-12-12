using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000164 RID: 356
	internal class NameKey
	{
		// Token: 0x0600181C RID: 6172 RVA: 0x000693BC File Offset: 0x000675BC
		internal NameKey(string name, string ns)
		{
			this.name = name;
			this.ns = ns;
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x000693D4 File Offset: 0x000675D4
		public override bool Equals(object other)
		{
			if (!(other is NameKey))
			{
				return false;
			}
			NameKey nameKey = (NameKey)other;
			return this.name == nameKey.name && this.ns == nameKey.ns;
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x00069418 File Offset: 0x00067618
		public override int GetHashCode()
		{
			return ((this.ns == null) ? "<null>".GetHashCode() : this.ns.GetHashCode()) ^ ((this.name == null) ? 0 : this.name.GetHashCode());
		}

		// Token: 0x04000B2D RID: 2861
		private string ns;

		// Token: 0x04000B2E RID: 2862
		private string name;
	}
}
