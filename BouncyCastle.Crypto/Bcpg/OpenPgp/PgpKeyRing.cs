using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000598 RID: 1432
	public abstract class PgpKeyRing : PgpObject
	{
		// Token: 0x06002C98 RID: 11416 RVA: 0x000EB4F0 File Offset: 0x000EA4F0
		internal PgpKeyRing()
		{
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x000EB504 File Offset: 0x000EA504
		internal static TrustPacket ReadOptionalTrustPacket(BcpgInputStream bcpgInput)
		{
			if (bcpgInput.NextPacketTag() != PacketTag.Trust)
			{
				return null;
			}
			return (TrustPacket)bcpgInput.ReadPacket();
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x000EB528 File Offset: 0x000EA528
		internal static IList ReadSignaturesAndTrust(BcpgInputStream bcpgInput)
		{
			IList list2;
			try
			{
				IList list = Platform.CreateArrayList();
				while (bcpgInput.NextPacketTag() == PacketTag.Signature)
				{
					SignaturePacket signaturePacket = (SignaturePacket)bcpgInput.ReadPacket();
					TrustPacket trustPacket = PgpKeyRing.ReadOptionalTrustPacket(bcpgInput);
					list.Add(new PgpSignature(signaturePacket, trustPacket));
				}
				list2 = list;
			}
			catch (PgpException ex)
			{
				throw new IOException("can't create signature object: " + ex.Message, ex);
			}
			return list2;
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x000EB5A4 File Offset: 0x000EA5A4
		internal static void ReadUserIDs(BcpgInputStream bcpgInput, out IList ids, out IList idTrusts, out IList idSigs)
		{
			ids = Platform.CreateArrayList();
			idTrusts = Platform.CreateArrayList();
			idSigs = Platform.CreateArrayList();
			while (bcpgInput.NextPacketTag() == PacketTag.UserId || bcpgInput.NextPacketTag() == PacketTag.UserAttribute)
			{
				Packet packet = bcpgInput.ReadPacket();
				if (packet is UserIdPacket)
				{
					UserIdPacket userIdPacket = (UserIdPacket)packet;
					ids.Add(userIdPacket.GetId());
				}
				else
				{
					UserAttributePacket userAttributePacket = (UserAttributePacket)packet;
					ids.Add(new PgpUserAttributeSubpacketVector(userAttributePacket.GetSubpackets()));
				}
				idTrusts.Add(PgpKeyRing.ReadOptionalTrustPacket(bcpgInput));
				idSigs.Add(PgpKeyRing.ReadSignaturesAndTrust(bcpgInput));
			}
		}
	}
}
