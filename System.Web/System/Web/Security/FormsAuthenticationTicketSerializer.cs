using System;
using System.IO;

namespace System.Web.Security
{
	// Token: 0x020005E1 RID: 1505
	internal static class FormsAuthenticationTicketSerializer
	{
		// Token: 0x06004C0C RID: 19468 RVA: 0x00103A9C File Offset: 0x00101C9C
		public static FormsAuthenticationTicket Deserialize(byte[] serializedTicket, int serializedTicketLength)
		{
			FormsAuthenticationTicket formsAuthenticationTicket;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(serializedTicket))
				{
					using (FormsAuthenticationTicketSerializer.SerializingBinaryReader serializingBinaryReader = new FormsAuthenticationTicketSerializer.SerializingBinaryReader(memoryStream))
					{
						byte b = serializingBinaryReader.ReadByte();
						if (b != 1)
						{
							formsAuthenticationTicket = null;
						}
						else
						{
							int num = (int)serializingBinaryReader.ReadByte();
							long num2 = serializingBinaryReader.ReadInt64();
							DateTime dateTime = new DateTime(num2, DateTimeKind.Utc);
							DateTime dateTime2 = dateTime.ToLocalTime();
							byte b2 = serializingBinaryReader.ReadByte();
							if (b2 != 254)
							{
								formsAuthenticationTicket = null;
							}
							else
							{
								long num3 = serializingBinaryReader.ReadInt64();
								DateTime dateTime3 = new DateTime(num3, DateTimeKind.Utc);
								DateTime dateTime4 = dateTime3.ToLocalTime();
								byte b3 = serializingBinaryReader.ReadByte();
								bool flag;
								if (b3 != 0)
								{
									if (b3 != 1)
									{
										return null;
									}
									flag = true;
								}
								else
								{
									flag = false;
								}
								string text = serializingBinaryReader.ReadBinaryString();
								string text2 = serializingBinaryReader.ReadBinaryString();
								string text3 = serializingBinaryReader.ReadBinaryString();
								byte b4 = serializingBinaryReader.ReadByte();
								if (b4 != 255)
								{
									formsAuthenticationTicket = null;
								}
								else if (memoryStream.Position != (long)serializedTicketLength)
								{
									formsAuthenticationTicket = null;
								}
								else
								{
									formsAuthenticationTicket = FormsAuthenticationTicket.FromUtc(num, text, dateTime, dateTime3, flag, text2, text3);
								}
							}
						}
					}
				}
			}
			catch
			{
				formsAuthenticationTicket = null;
			}
			return formsAuthenticationTicket;
		}

		// Token: 0x06004C0D RID: 19469 RVA: 0x00103C00 File Offset: 0x00101E00
		public static byte[] Serialize(FormsAuthenticationTicket ticket)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (FormsAuthenticationTicketSerializer.SerializingBinaryWriter serializingBinaryWriter = new FormsAuthenticationTicketSerializer.SerializingBinaryWriter(memoryStream))
				{
					serializingBinaryWriter.Write(1);
					serializingBinaryWriter.Write((byte)ticket.Version);
					serializingBinaryWriter.Write(ticket.IssueDateUtc.Ticks);
					serializingBinaryWriter.Write(254);
					serializingBinaryWriter.Write(ticket.ExpirationUtc.Ticks);
					serializingBinaryWriter.Write(ticket.IsPersistent);
					serializingBinaryWriter.WriteBinaryString(ticket.Name);
					serializingBinaryWriter.WriteBinaryString(ticket.UserData);
					serializingBinaryWriter.WriteBinaryString(ticket.CookiePath);
					serializingBinaryWriter.Write(byte.MaxValue);
					array = memoryStream.ToArray();
				}
			}
			return array;
		}

		// Token: 0x040028F0 RID: 10480
		private const byte CURRENT_TICKET_SERIALIZED_VERSION = 1;

		// Token: 0x02000A01 RID: 2561
		private sealed class SerializingBinaryReader : BinaryReader
		{
			// Token: 0x06006D58 RID: 27992 RVA: 0x0017752A File Offset: 0x0017572A
			public SerializingBinaryReader(Stream input)
				: base(input)
			{
			}

			// Token: 0x06006D59 RID: 27993 RVA: 0x00186DF8 File Offset: 0x00184FF8
			public string ReadBinaryString()
			{
				int num = base.Read7BitEncodedInt();
				byte[] array = this.ReadBytes(num * 2);
				char[] array2 = new char[num];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = (char)((int)array[2 * i] | ((int)array[2 * i + 1] << 8));
				}
				return new string(array2);
			}

			// Token: 0x06006D5A RID: 27994 RVA: 0x00003ABB File Offset: 0x00001CBB
			public override string ReadString()
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x02000A02 RID: 2562
		private sealed class SerializingBinaryWriter : BinaryWriter
		{
			// Token: 0x06006D5B RID: 27995 RVA: 0x0017753B File Offset: 0x0017573B
			public SerializingBinaryWriter(Stream output)
				: base(output)
			{
			}

			// Token: 0x06006D5C RID: 27996 RVA: 0x00003ABB File Offset: 0x00001CBB
			public override void Write(string value)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06006D5D RID: 27997 RVA: 0x00186E44 File Offset: 0x00185044
			public void WriteBinaryString(string value)
			{
				byte[] array = new byte[value.Length * 2];
				for (int i = 0; i < value.Length; i++)
				{
					char c = value[i];
					array[2 * i] = (byte)c;
					array[2 * i + 1] = (byte)(c >> 8);
				}
				base.Write7BitEncodedInt(value.Length);
				this.Write(array);
			}
		}
	}
}
