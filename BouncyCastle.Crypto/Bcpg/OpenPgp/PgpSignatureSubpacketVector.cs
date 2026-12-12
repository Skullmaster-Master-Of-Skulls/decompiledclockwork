using System;
using Org.BouncyCastle.Bcpg.Sig;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005AF RID: 1455
	public class PgpSignatureSubpacketVector
	{
		// Token: 0x06002DDF RID: 11743 RVA: 0x000F1F0C File Offset: 0x000F0F0C
		internal PgpSignatureSubpacketVector(SignatureSubpacket[] packets)
		{
			this.packets = packets;
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x000F1F28 File Offset: 0x000F0F28
		public SignatureSubpacket GetSubpacket(SignatureSubpacketTag type)
		{
			for (int num = 0; num != this.packets.Length; num++)
			{
				if (this.packets[num].SubpacketType == type)
				{
					return this.packets[num];
				}
			}
			return null;
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x000F1F64 File Offset: 0x000F0F64
		public bool HasSubpacket(SignatureSubpacketTag type)
		{
			return this.GetSubpacket(type) != null;
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000F1F80 File Offset: 0x000F0F80
		public SignatureSubpacket[] GetSubpackets(SignatureSubpacketTag type)
		{
			int num = 0;
			for (int i = 0; i < this.packets.Length; i++)
			{
				if (this.packets[i].SubpacketType == type)
				{
					num++;
				}
			}
			SignatureSubpacket[] array = new SignatureSubpacket[num];
			int num2 = 0;
			for (int j = 0; j < this.packets.Length; j++)
			{
				if (this.packets[j].SubpacketType == type)
				{
					array[num2++] = this.packets[j];
				}
			}
			return array;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x000F1FF8 File Offset: 0x000F0FF8
		public NotationData[] GetNotationDataOccurences()
		{
			SignatureSubpacket[] subpackets = this.GetSubpackets(SignatureSubpacketTag.NotationData);
			NotationData[] array = new NotationData[subpackets.Length];
			for (int i = 0; i < subpackets.Length; i++)
			{
				array[i] = (NotationData)subpackets[i];
			}
			return array;
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x000F2034 File Offset: 0x000F1034
		public long GetIssuerKeyId()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.IssuerKeyId);
			if (subpacket != null)
			{
				return ((IssuerKeyId)subpacket).KeyId;
			}
			return 0L;
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x000F205C File Offset: 0x000F105C
		public bool HasSignatureCreationTime()
		{
			return this.GetSubpacket(SignatureSubpacketTag.CreationTime) != null;
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x000F2078 File Offset: 0x000F1078
		public DateTime GetSignatureCreationTime()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.CreationTime);
			if (subpacket == null)
			{
				throw new PgpException("SignatureCreationTime not available");
			}
			return ((SignatureCreationTime)subpacket).GetTime();
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x000F20A8 File Offset: 0x000F10A8
		public long GetSignatureExpirationTime()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.ExpireTime);
			if (subpacket != null)
			{
				return ((SignatureExpirationTime)subpacket).Time;
			}
			return 0L;
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x000F20D0 File Offset: 0x000F10D0
		public long GetKeyExpirationTime()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.KeyExpireTime);
			if (subpacket != null)
			{
				return ((KeyExpirationTime)subpacket).Time;
			}
			return 0L;
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000F20F8 File Offset: 0x000F10F8
		public int[] GetPreferredHashAlgorithms()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.PreferredHashAlgorithms);
			if (subpacket != null)
			{
				return ((PreferredAlgorithms)subpacket).GetPreferences();
			}
			return null;
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x000F2120 File Offset: 0x000F1120
		public int[] GetPreferredSymmetricAlgorithms()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.PreferredSymmetricAlgorithms);
			if (subpacket != null)
			{
				return ((PreferredAlgorithms)subpacket).GetPreferences();
			}
			return null;
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x000F2148 File Offset: 0x000F1148
		public int[] GetPreferredCompressionAlgorithms()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.PreferredCompressionAlgorithms);
			if (subpacket != null)
			{
				return ((PreferredAlgorithms)subpacket).GetPreferences();
			}
			return null;
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x000F2170 File Offset: 0x000F1170
		public int GetKeyFlags()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.KeyFlags);
			if (subpacket != null)
			{
				return ((KeyFlags)subpacket).Flags;
			}
			return 0;
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x000F2198 File Offset: 0x000F1198
		public string GetSignerUserId()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.SignerUserId);
			if (subpacket != null)
			{
				return ((SignerUserId)subpacket).GetId();
			}
			return null;
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x000F21C0 File Offset: 0x000F11C0
		public bool IsPrimaryUserId()
		{
			PrimaryUserId primaryUserId = (PrimaryUserId)this.GetSubpacket(SignatureSubpacketTag.PrimaryUserId);
			return primaryUserId != null && primaryUserId.IsPrimaryUserId();
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x000F21E8 File Offset: 0x000F11E8
		public SignatureSubpacketTag[] GetCriticalTags()
		{
			int num = 0;
			for (int num2 = 0; num2 != this.packets.Length; num2++)
			{
				if (this.packets[num2].IsCritical())
				{
					num++;
				}
			}
			SignatureSubpacketTag[] array = new SignatureSubpacketTag[num];
			num = 0;
			for (int num3 = 0; num3 != this.packets.Length; num3++)
			{
				if (this.packets[num3].IsCritical())
				{
					array[num++] = this.packets[num3].SubpacketType;
				}
			}
			return array;
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000F2260 File Offset: 0x000F1260
		public Features GetFeatures()
		{
			SignatureSubpacket subpacket = this.GetSubpacket(SignatureSubpacketTag.Features);
			if (subpacket == null)
			{
				return null;
			}
			return new Features(subpacket.IsCritical(), subpacket.IsLongLength(), subpacket.GetData());
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x000F2294 File Offset: 0x000F1294
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.packets.Length;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002DF2 RID: 11762 RVA: 0x000F22AC File Offset: 0x000F12AC
		public int Count
		{
			get
			{
				return this.packets.Length;
			}
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000F22C4 File Offset: 0x000F12C4
		internal SignatureSubpacket[] ToSubpacketArray()
		{
			return this.packets;
		}

		// Token: 0x040016CD RID: 5837
		private readonly SignatureSubpacket[] packets;
	}
}
