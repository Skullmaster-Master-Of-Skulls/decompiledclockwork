using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web.SessionState;

namespace System.Web.Util
{
	// Token: 0x020001E4 RID: 484
	internal static class AltSerialization
	{
		// Token: 0x060017C2 RID: 6082 RVA: 0x0004A6F8 File Offset: 0x000488F8
		internal static void WriteValueToStream(object value, BinaryWriter writer)
		{
			if (value == null)
			{
				writer.Write(21);
				return;
			}
			if (value is string)
			{
				writer.Write(1);
				writer.Write((string)value);
				return;
			}
			if (value is int)
			{
				writer.Write(2);
				writer.Write((int)value);
				return;
			}
			if (value is bool)
			{
				writer.Write(3);
				writer.Write((bool)value);
				return;
			}
			if (value is DateTime)
			{
				writer.Write(4);
				writer.Write(((DateTime)value).Ticks);
				return;
			}
			if (value is decimal)
			{
				writer.Write(5);
				int[] bits = decimal.GetBits((decimal)value);
				for (int i = 0; i < 4; i++)
				{
					writer.Write(bits[i]);
				}
				return;
			}
			if (value is byte)
			{
				writer.Write(6);
				writer.Write((byte)value);
				return;
			}
			if (value is char)
			{
				writer.Write(7);
				writer.Write((char)value);
				return;
			}
			if (value is float)
			{
				writer.Write(8);
				writer.Write((float)value);
				return;
			}
			if (value is double)
			{
				writer.Write(9);
				writer.Write((double)value);
				return;
			}
			if (value is sbyte)
			{
				writer.Write(10);
				writer.Write((sbyte)value);
				return;
			}
			if (value is short)
			{
				writer.Write(11);
				writer.Write((short)value);
				return;
			}
			if (value is long)
			{
				writer.Write(12);
				writer.Write((long)value);
				return;
			}
			if (value is ushort)
			{
				writer.Write(13);
				writer.Write((ushort)value);
				return;
			}
			if (value is uint)
			{
				writer.Write(14);
				writer.Write((uint)value);
				return;
			}
			if (value is ulong)
			{
				writer.Write(15);
				writer.Write((ulong)value);
				return;
			}
			if (value is TimeSpan)
			{
				writer.Write(16);
				writer.Write(((TimeSpan)value).Ticks);
				return;
			}
			if (value is Guid)
			{
				writer.Write(17);
				byte[] array = ((Guid)value).ToByteArray();
				writer.Write(array);
				return;
			}
			if (value is IntPtr)
			{
				writer.Write(18);
				IntPtr intPtr = (IntPtr)value;
				if (IntPtr.Size == 4)
				{
					writer.Write(intPtr.ToInt32());
					return;
				}
				writer.Write(intPtr.ToInt64());
				return;
			}
			else
			{
				if (!(value is UIntPtr))
				{
					writer.Write(20);
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					if (SessionStateUtility.SerializationSurrogateSelector != null)
					{
						binaryFormatter.SurrogateSelector = SessionStateUtility.SerializationSurrogateSelector;
					}
					try
					{
						binaryFormatter.Serialize(writer.BaseStream, value);
					}
					catch (Exception ex)
					{
						HttpException ex2 = new HttpException(SR.GetString("Cant_serialize_session_state"), ex);
						ex2.SetFormatter(new UseLastUnhandledErrorFormatter(ex2));
						throw ex2;
					}
					return;
				}
				writer.Write(19);
				UIntPtr uintPtr = (UIntPtr)value;
				if (UIntPtr.Size == 4)
				{
					writer.Write(uintPtr.ToUInt32());
					return;
				}
				writer.Write(uintPtr.ToUInt64());
				return;
			}
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0004AA0C File Offset: 0x00048C0C
		internal static object ReadValueFromStream(BinaryReader reader)
		{
			object obj = null;
			switch (reader.ReadByte())
			{
			case 1:
				obj = reader.ReadString();
				break;
			case 2:
				obj = reader.ReadInt32();
				break;
			case 3:
				obj = reader.ReadBoolean();
				break;
			case 4:
				obj = new DateTime(reader.ReadInt64());
				break;
			case 5:
			{
				int[] array = new int[4];
				for (int i = 0; i < 4; i++)
				{
					array[i] = reader.ReadInt32();
				}
				obj = new decimal(array);
				break;
			}
			case 6:
				obj = reader.ReadByte();
				break;
			case 7:
				obj = reader.ReadChar();
				break;
			case 8:
				obj = reader.ReadSingle();
				break;
			case 9:
				obj = reader.ReadDouble();
				break;
			case 10:
				obj = reader.ReadSByte();
				break;
			case 11:
				obj = reader.ReadInt16();
				break;
			case 12:
				obj = reader.ReadInt64();
				break;
			case 13:
				obj = reader.ReadUInt16();
				break;
			case 14:
				obj = reader.ReadUInt32();
				break;
			case 15:
				obj = reader.ReadUInt64();
				break;
			case 16:
				obj = new TimeSpan(reader.ReadInt64());
				break;
			case 17:
			{
				byte[] array2 = reader.ReadBytes(16);
				obj = new Guid(array2);
				break;
			}
			case 18:
				if (IntPtr.Size == 4)
				{
					obj = new IntPtr(reader.ReadInt32());
				}
				else
				{
					obj = new IntPtr(reader.ReadInt64());
				}
				break;
			case 19:
				if (UIntPtr.Size == 4)
				{
					obj = new UIntPtr(reader.ReadUInt32());
				}
				else
				{
					obj = new UIntPtr(reader.ReadUInt64());
				}
				break;
			case 20:
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				if (SessionStateUtility.SerializationSurrogateSelector != null)
				{
					binaryFormatter.SurrogateSelector = SessionStateUtility.SerializationSurrogateSelector;
				}
				obj = binaryFormatter.Deserialize(reader.BaseStream);
				break;
			}
			case 21:
				obj = null;
				break;
			}
			return obj;
		}

		// Token: 0x02000943 RID: 2371
		private enum TypeID : byte
		{
			// Token: 0x040037AF RID: 14255
			String = 1,
			// Token: 0x040037B0 RID: 14256
			Int32,
			// Token: 0x040037B1 RID: 14257
			Boolean,
			// Token: 0x040037B2 RID: 14258
			DateTime,
			// Token: 0x040037B3 RID: 14259
			Decimal,
			// Token: 0x040037B4 RID: 14260
			Byte,
			// Token: 0x040037B5 RID: 14261
			Char,
			// Token: 0x040037B6 RID: 14262
			Single,
			// Token: 0x040037B7 RID: 14263
			Double,
			// Token: 0x040037B8 RID: 14264
			SByte,
			// Token: 0x040037B9 RID: 14265
			Int16,
			// Token: 0x040037BA RID: 14266
			Int64,
			// Token: 0x040037BB RID: 14267
			UInt16,
			// Token: 0x040037BC RID: 14268
			UInt32,
			// Token: 0x040037BD RID: 14269
			UInt64,
			// Token: 0x040037BE RID: 14270
			TimeSpan,
			// Token: 0x040037BF RID: 14271
			Guid,
			// Token: 0x040037C0 RID: 14272
			IntPtr,
			// Token: 0x040037C1 RID: 14273
			UIntPtr,
			// Token: 0x040037C2 RID: 14274
			Object,
			// Token: 0x040037C3 RID: 14275
			Null
		}
	}
}
