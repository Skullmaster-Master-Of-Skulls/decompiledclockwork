using System;
using System.Collections;
using Org.BouncyCastle.Bcpg.Attr;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005B1 RID: 1457
	public class PgpUserAttributeSubpacketVectorGenerator
	{
		// Token: 0x06002DFA RID: 11770 RVA: 0x000F23F8 File Offset: 0x000F13F8
		public virtual void SetImageAttribute(ImageAttrib.Format imageType, byte[] imageData)
		{
			if (imageData == null)
			{
				throw new ArgumentException("attempt to set null image", "imageData");
			}
			this.list.Add(new ImageAttrib(imageType, imageData));
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000F242C File Offset: 0x000F142C
		public virtual PgpUserAttributeSubpacketVector Generate()
		{
			UserAttributeSubpacket[] array = new UserAttributeSubpacket[this.list.Count];
			for (int i = 0; i < this.list.Count; i++)
			{
				array[i] = (UserAttributeSubpacket)this.list[i];
			}
			return new PgpUserAttributeSubpacketVector(array);
		}

		// Token: 0x040016CF RID: 5839
		private IList list = Platform.CreateArrayList();
	}
}
