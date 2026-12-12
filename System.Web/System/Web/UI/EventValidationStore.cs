using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Web.Security.Cryptography;

namespace System.Web.UI
{
	// Token: 0x02000232 RID: 562
	internal sealed class EventValidationStore
	{
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x0005364B File Offset: 0x0005184B
		public int Count
		{
			get
			{
				return this._hashes.Count;
			}
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00053658 File Offset: 0x00051858
		public void Add(string target, string argument)
		{
			this._hashes.Add(EventValidationStore.Hash(target, argument));
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x00053670 File Offset: 0x00051870
		public EventValidationStore Clone()
		{
			EventValidationStore eventValidationStore = new EventValidationStore();
			eventValidationStore._hashes.UnionWith(this._hashes);
			return eventValidationStore;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x00053695 File Offset: 0x00051895
		public bool Contains(string target, string argument)
		{
			return this._hashes.Contains(EventValidationStore.Hash(target, argument));
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000536AC File Offset: 0x000518AC
		private static void CopyStringToBuffer(string s, byte[] buffer, ref int offset)
		{
			int num = ((s != null) ? s.Length : 0);
			int num2 = offset;
			offset = num2 + 1;
			buffer[num2] = (byte)(num >> 24);
			num2 = offset;
			offset = num2 + 1;
			buffer[num2] = (byte)(num >> 16);
			num2 = offset;
			offset = num2 + 1;
			buffer[num2] = (byte)(num >> 8);
			num2 = offset;
			offset = num2 + 1;
			buffer[num2] = (byte)num;
			if (s != null)
			{
				foreach (char c in s)
				{
					num2 = offset;
					offset = num2 + 1;
					buffer[num2] = (byte)(c >> 8);
					num2 = offset;
					offset = num2 + 1;
					buffer[num2] = (byte)c;
				}
			}
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0005373C File Offset: 0x0005193C
		public static EventValidationStore DeserializeFrom(Stream inputStream)
		{
			EventValidationStore.DeserializingBinaryReader deserializingBinaryReader = new EventValidationStore.DeserializingBinaryReader(inputStream);
			byte b = deserializingBinaryReader.ReadByte();
			if (b != 0)
			{
				throw new InvalidOperationException(SR.GetString("InvalidSerializedData"));
			}
			EventValidationStore eventValidationStore = new EventValidationStore();
			int num = deserializingBinaryReader.Read7BitEncodedInt();
			for (int i = 0; i < num; i++)
			{
				byte[] array = deserializingBinaryReader.ReadBytes(16);
				if (array.Length != 16)
				{
					throw new InvalidOperationException(SR.GetString("InvalidSerializedData"));
				}
				eventValidationStore._hashes.Add(array);
			}
			return eventValidationStore;
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000537B8 File Offset: 0x000519B8
		private static byte[] Hash(string target, string argument)
		{
			int num = ((target != null) ? target.Length : 0);
			int num2 = ((argument != null) ? argument.Length : 0);
			byte[] array = new byte[8 + (num + num2) * 2];
			int num3 = 0;
			EventValidationStore.CopyStringToBuffer(target, array, ref num3);
			EventValidationStore.CopyStringToBuffer(argument, array, ref num3);
			byte[] array2;
			using (SHA256 sha = CryptoAlgorithms.CreateSHA256())
			{
				array2 = sha.ComputeHash(array);
			}
			byte[] array3 = new byte[16];
			Buffer.BlockCopy(array2, 0, array3, 0, 16);
			return array3;
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x00053848 File Offset: 0x00051A48
		public void SerializeTo(Stream outputStream)
		{
			EventValidationStore.SerializingBinaryWriter serializingBinaryWriter = new EventValidationStore.SerializingBinaryWriter(outputStream);
			serializingBinaryWriter.Write(0);
			serializingBinaryWriter.Write7BitEncodedInt(this._hashes.Count);
			foreach (byte[] array in this._hashes)
			{
				serializingBinaryWriter.Write(array);
			}
		}

		// Token: 0x04001846 RID: 6214
		private const int HASH_SIZE_IN_BYTES = 16;

		// Token: 0x04001847 RID: 6215
		private readonly HashSet<byte[]> _hashes = new HashSet<byte[]>(EventValidationStore.HashEqualityComparer.Instance);

		// Token: 0x0200094E RID: 2382
		private sealed class HashEqualityComparer : IEqualityComparer<byte[]>
		{
			// Token: 0x06006997 RID: 27031 RVA: 0x000030B5 File Offset: 0x000012B5
			private HashEqualityComparer()
			{
			}

			// Token: 0x06006998 RID: 27032 RVA: 0x001774F0 File Offset: 0x001756F0
			public bool Equals(byte[] x, byte[] y)
			{
				for (int i = 0; i < 16; i++)
				{
					if (x[i] != y[i])
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06006999 RID: 27033 RVA: 0x00177515 File Offset: 0x00175715
			public int GetHashCode(byte[] obj)
			{
				return BitConverter.ToInt32(obj, 0);
			}

			// Token: 0x040037D1 RID: 14289
			internal static readonly EventValidationStore.HashEqualityComparer Instance = new EventValidationStore.HashEqualityComparer();
		}

		// Token: 0x0200094F RID: 2383
		private sealed class DeserializingBinaryReader : BinaryReader
		{
			// Token: 0x0600699B RID: 27035 RVA: 0x0017752A File Offset: 0x0017572A
			public DeserializingBinaryReader(Stream input)
				: base(input)
			{
			}

			// Token: 0x0600699C RID: 27036 RVA: 0x00006164 File Offset: 0x00004364
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x0600699D RID: 27037 RVA: 0x00177533 File Offset: 0x00175733
			public new int Read7BitEncodedInt()
			{
				return base.Read7BitEncodedInt();
			}
		}

		// Token: 0x02000950 RID: 2384
		private sealed class SerializingBinaryWriter : BinaryWriter
		{
			// Token: 0x0600699E RID: 27038 RVA: 0x0017753B File Offset: 0x0017573B
			public SerializingBinaryWriter(Stream input)
				: base(input)
			{
			}

			// Token: 0x0600699F RID: 27039 RVA: 0x00006164 File Offset: 0x00004364
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x060069A0 RID: 27040 RVA: 0x00177544 File Offset: 0x00175744
			public new void Write7BitEncodedInt(int value)
			{
				base.Write7BitEncodedInt(value);
			}
		}
	}
}
