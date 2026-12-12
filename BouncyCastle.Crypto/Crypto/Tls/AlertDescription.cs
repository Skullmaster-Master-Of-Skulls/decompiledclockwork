using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200041C RID: 1052
	public abstract class AlertDescription
	{
		// Token: 0x06001C53 RID: 7251 RVA: 0x0009769C File Offset: 0x0009669C
		public static string GetName(byte alertDescription)
		{
			if (alertDescription <= 60)
			{
				if (alertDescription <= 10)
				{
					if (alertDescription == 0)
					{
						return "close_notify";
					}
					if (alertDescription == 10)
					{
						return "unexpected_message";
					}
				}
				else
				{
					switch (alertDescription)
					{
					case 20:
						return "bad_record_mac";
					case 21:
						return "decryption_failed";
					case 22:
						return "record_overflow";
					default:
						switch (alertDescription)
						{
						case 30:
							return "decompression_failure";
						case 31:
						case 32:
						case 33:
						case 34:
						case 35:
						case 36:
						case 37:
						case 38:
						case 39:
							break;
						case 40:
							return "handshake_failure";
						case 41:
							return "no_certificate";
						case 42:
							return "bad_certificate";
						case 43:
							return "unsupported_certificate";
						case 44:
							return "certificate_revoked";
						case 45:
							return "certificate_expired";
						case 46:
							return "certificate_unknown";
						case 47:
							return "illegal_parameter";
						case 48:
							return "unknown_ca";
						case 49:
							return "access_denied";
						case 50:
							return "decode_error";
						case 51:
							return "decrypt_error";
						default:
							if (alertDescription == 60)
							{
								return "export_restriction";
							}
							break;
						}
						break;
					}
				}
			}
			else if (alertDescription <= 86)
			{
				switch (alertDescription)
				{
				case 70:
					return "protocol_version";
				case 71:
					return "insufficient_security";
				default:
					if (alertDescription == 80)
					{
						return "internal_error";
					}
					if (alertDescription == 86)
					{
						return "inappropriate_fallback";
					}
					break;
				}
			}
			else
			{
				if (alertDescription == 90)
				{
					return "user_canceled";
				}
				if (alertDescription == 100)
				{
					return "no_renegotiation";
				}
				switch (alertDescription)
				{
				case 110:
					return "unsupported_extension";
				case 111:
					return "certificate_unobtainable";
				case 112:
					return "unrecognized_name";
				case 113:
					return "bad_certificate_status_response";
				case 114:
					return "bad_certificate_hash_value";
				case 115:
					return "unknown_psk_identity";
				}
			}
			return "UNKNOWN";
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00097870 File Offset: 0x00096870
		public static string GetText(byte alertDescription)
		{
			return string.Concat(new object[]
			{
				AlertDescription.GetName(alertDescription),
				"(",
				alertDescription,
				")"
			});
		}

		// Token: 0x040010F1 RID: 4337
		public const byte close_notify = 0;

		// Token: 0x040010F2 RID: 4338
		public const byte unexpected_message = 10;

		// Token: 0x040010F3 RID: 4339
		public const byte bad_record_mac = 20;

		// Token: 0x040010F4 RID: 4340
		public const byte decryption_failed = 21;

		// Token: 0x040010F5 RID: 4341
		public const byte record_overflow = 22;

		// Token: 0x040010F6 RID: 4342
		public const byte decompression_failure = 30;

		// Token: 0x040010F7 RID: 4343
		public const byte handshake_failure = 40;

		// Token: 0x040010F8 RID: 4344
		public const byte no_certificate = 41;

		// Token: 0x040010F9 RID: 4345
		public const byte bad_certificate = 42;

		// Token: 0x040010FA RID: 4346
		public const byte unsupported_certificate = 43;

		// Token: 0x040010FB RID: 4347
		public const byte certificate_revoked = 44;

		// Token: 0x040010FC RID: 4348
		public const byte certificate_expired = 45;

		// Token: 0x040010FD RID: 4349
		public const byte certificate_unknown = 46;

		// Token: 0x040010FE RID: 4350
		public const byte illegal_parameter = 47;

		// Token: 0x040010FF RID: 4351
		public const byte unknown_ca = 48;

		// Token: 0x04001100 RID: 4352
		public const byte access_denied = 49;

		// Token: 0x04001101 RID: 4353
		public const byte decode_error = 50;

		// Token: 0x04001102 RID: 4354
		public const byte decrypt_error = 51;

		// Token: 0x04001103 RID: 4355
		public const byte export_restriction = 60;

		// Token: 0x04001104 RID: 4356
		public const byte protocol_version = 70;

		// Token: 0x04001105 RID: 4357
		public const byte insufficient_security = 71;

		// Token: 0x04001106 RID: 4358
		public const byte internal_error = 80;

		// Token: 0x04001107 RID: 4359
		public const byte user_canceled = 90;

		// Token: 0x04001108 RID: 4360
		public const byte no_renegotiation = 100;

		// Token: 0x04001109 RID: 4361
		public const byte unsupported_extension = 110;

		// Token: 0x0400110A RID: 4362
		public const byte certificate_unobtainable = 111;

		// Token: 0x0400110B RID: 4363
		public const byte unrecognized_name = 112;

		// Token: 0x0400110C RID: 4364
		public const byte bad_certificate_status_response = 113;

		// Token: 0x0400110D RID: 4365
		public const byte bad_certificate_hash_value = 114;

		// Token: 0x0400110E RID: 4366
		public const byte unknown_psk_identity = 115;

		// Token: 0x0400110F RID: 4367
		public const byte inappropriate_fallback = 86;
	}
}
