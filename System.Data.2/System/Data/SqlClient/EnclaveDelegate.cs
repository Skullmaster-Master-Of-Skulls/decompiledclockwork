using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x02000239 RID: 569
	internal class EnclaveDelegate
	{
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06002324 RID: 8996 RVA: 0x000F3178 File Offset: 0x000F2578
		public static EnclaveDelegate Instance
		{
			get
			{
				return EnclaveDelegate._EnclaveDelegate;
			}
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x000F318C File Offset: 0x000F258C
		private EnclaveDelegate()
		{
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x000F31AC File Offset: 0x000F25AC
		internal EnclaveDelegate.EnclavePackage GenerateEnclavePackage(Dictionary<int, SqlTceCipherInfoEntry> keysTobeSentToEnclave, string queryText, string enclaveType, string serverName, string enclaveAttestationUrl)
		{
			SqlEnclaveSession sqlEnclaveSession = null;
			long num;
			try
			{
				this.GetEnclaveSession(enclaveType, serverName, enclaveAttestationUrl, out sqlEnclaveSession, out num, true);
			}
			catch (Exception ex)
			{
				throw new EnclaveDelegate.RetriableEnclaveQueryExecutionException(ex.Message, ex);
			}
			List<ColumnEncryptionKeyInfo> decryptedKeysToBeSentToEnclave = this.GetDecryptedKeysToBeSentToEnclave(keysTobeSentToEnclave, serverName);
			byte[] array = this.ComputeQueryStringHash(queryText);
			byte[] array2 = this.GenerateBytePackageForKeys(num, array, decryptedKeysToBeSentToEnclave);
			byte[] sessionKey = sqlEnclaveSession.GetSessionKey();
			byte[] array3 = this.EncryptBytePackage(array2, sessionKey, serverName);
			byte[] bytes = BitConverter.GetBytes(sqlEnclaveSession.SessionId);
			byte[] array4 = this.CombineByteArrays(new byte[][] { bytes, array3 });
			return new EnclaveDelegate.EnclavePackage(array4, sqlEnclaveSession);
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x000F325C File Offset: 0x000F265C
		internal void InvalidateEnclaveSession(string enclaveType, string serverName, string EnclaveAttestationUrl, SqlEnclaveSession enclaveSession)
		{
			SqlColumnEncryptionEnclaveProvider enclaveProvider = this.GetEnclaveProvider(enclaveType);
			enclaveProvider.InvalidateEnclaveSession(serverName, EnclaveAttestationUrl, enclaveSession);
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000F327C File Offset: 0x000F267C
		internal void GetEnclaveSession(string enclaveType, string serverName, string enclaveAttestationUrl, out SqlEnclaveSession sqlEnclaveSession)
		{
			long num;
			this.GetEnclaveSession(enclaveType, serverName, enclaveAttestationUrl, out sqlEnclaveSession, out num, false);
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000F3298 File Offset: 0x000F2698
		private void GetEnclaveSession(string enclaveType, string serverName, string enclaveAttestationUrl, out SqlEnclaveSession sqlEnclaveSession, out long counter, bool throwIfNull)
		{
			SqlColumnEncryptionEnclaveProvider enclaveProvider = this.GetEnclaveProvider(enclaveType);
			enclaveProvider.GetEnclaveSession(serverName, enclaveAttestationUrl, out sqlEnclaveSession, out counter);
			if (throwIfNull && sqlEnclaveSession == null)
			{
				throw SQL.NullEnclaveSessionDuringQueryExecution(enclaveType, enclaveAttestationUrl);
			}
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000F32CC File Offset: 0x000F26CC
		internal SqlEnclaveAttestationParameters GetAttestationParameters(string enclaveType, string serverName, string enclaveAttestationUrl)
		{
			SqlColumnEncryptionEnclaveProvider enclaveProvider = this.GetEnclaveProvider(enclaveType);
			return enclaveProvider.GetAttestationParameters();
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x000F32E8 File Offset: 0x000F26E8
		internal byte[] GetSerializedAttestationParameters(SqlEnclaveAttestationParameters sqlEnclaveAttestationParameters, string enclaveType)
		{
			int protocol = sqlEnclaveAttestationParameters.Protocol;
			byte[] uintBytes = this.GetUintBytes(enclaveType, protocol, "attestationProtocol");
			if (uintBytes == null)
			{
				throw SQL.NullArgumentInternal("attestationProtocolBytes", EnclaveDelegate.ClassName, EnclaveDelegate.GetSerializedAttestationParametersName);
			}
			byte[] input = sqlEnclaveAttestationParameters.GetInput();
			byte[] uintBytes2 = this.GetUintBytes(enclaveType, input.Length, "attestationProtocolInputLength");
			if (uintBytes2 == null)
			{
				throw SQL.NullArgumentInternal("attestationProtocolInputLengthBytes", EnclaveDelegate.ClassName, EnclaveDelegate.GetSerializedAttestationParametersName);
			}
			byte[] array = sqlEnclaveAttestationParameters.ClientDiffieHellmanKey.Key.Export(CngKeyBlobFormat.EccPublicBlob);
			byte[] uintBytes3 = this.GetUintBytes(enclaveType, array.Length, "clientDHPublicKeyLength");
			if (uintBytes3 == null)
			{
				throw SQL.NullArgumentInternal("clientDHPublicKeyLengthBytes", EnclaveDelegate.ClassName, EnclaveDelegate.GetSerializedAttestationParametersName);
			}
			return this.CombineByteArrays(new byte[][] { uintBytes, uintBytes2, input, uintBytes3, array });
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x000F33BC File Offset: 0x000F27BC
		private byte[] GetUintBytes(string enclaveType, int intValue, string variableName)
		{
			byte[] bytes;
			try
			{
				uint num = Convert.ToUInt32(intValue);
				bytes = BitConverter.GetBytes(num);
			}
			catch (Exception ex)
			{
				throw SQL.InvalidAttestationParameterUnableToConvertToUnsignedInt(variableName, intValue, enclaveType, ex);
			}
			return bytes;
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x000F3404 File Offset: 0x000F2804
		internal void CreateEnclaveSession(string enclaveType, string serverName, string attestationUrl, byte[] attestationInfo, SqlEnclaveAttestationParameters attestationParameters)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				SqlColumnEncryptionEnclaveProvider enclaveProvider = this.GetEnclaveProvider(enclaveType);
				SqlEnclaveSession sqlEnclaveSession = null;
				long num;
				enclaveProvider.GetEnclaveSession(serverName, attestationUrl, out sqlEnclaveSession, out num);
				if (sqlEnclaveSession == null)
				{
					enclaveProvider.CreateEnclaveSession(attestationInfo, attestationParameters.ClientDiffieHellmanKey, attestationUrl, serverName, out sqlEnclaveSession, out num);
					if (sqlEnclaveSession == null)
					{
						throw SQL.NullEnclaveSessionReturnedFromProvider(enclaveType, attestationUrl);
					}
				}
			}
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000F3488 File Offset: 0x000F2888
		private SqlColumnEncryptionEnclaveProvider GetEnclaveProvider(string enclaveType)
		{
			if (SqlConnection.sqlColumnEncryptionEnclaveProviderConfigurationManager == null)
			{
				throw SQL.EnclaveProvidersNotConfiguredForEnclaveBasedQuery();
			}
			SqlColumnEncryptionEnclaveProvider sqlColumnEncryptionEnclaveProvider = SqlConnection.sqlColumnEncryptionEnclaveProviderConfigurationManager.GetSqlColumnEncryptionEnclaveProvider(enclaveType);
			if (sqlColumnEncryptionEnclaveProvider == null)
			{
				throw SQL.EnclaveProviderNotFound(enclaveType);
			}
			return sqlColumnEncryptionEnclaveProvider;
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000F34BC File Offset: 0x000F28BC
		private List<ColumnEncryptionKeyInfo> GetDecryptedKeysToBeSentToEnclave(Dictionary<int, SqlTceCipherInfoEntry> keysTobeSentToEnclave, string serverName)
		{
			List<ColumnEncryptionKeyInfo> list = new List<ColumnEncryptionKeyInfo>();
			foreach (SqlTceCipherInfoEntry sqlTceCipherInfoEntry in keysTobeSentToEnclave.Values)
			{
				SqlClientSymmetricKey sqlClientSymmetricKey = null;
				SqlEncryptionKeyInfo? sqlEncryptionKeyInfo = null;
				SqlSecurityUtility.DecryptSymmetricKey(new SqlTceCipherInfoEntry?(sqlTceCipherInfoEntry), serverName, out sqlClientSymmetricKey, out sqlEncryptionKeyInfo);
				if (sqlClientSymmetricKey == null)
				{
					throw SQL.NullArgumentInternal("sqlClientSymmetricKey", EnclaveDelegate.ClassName, EnclaveDelegate.GetDecryptedKeysToBeSentToEnclaveName);
				}
				if (sqlTceCipherInfoEntry.ColumnEncryptionKeyValues == null)
				{
					throw SQL.NullArgumentInternal("ColumnEncryptionKeyValues", EnclaveDelegate.ClassName, EnclaveDelegate.GetDecryptedKeysToBeSentToEnclaveName);
				}
				if (sqlTceCipherInfoEntry.ColumnEncryptionKeyValues.Count <= 0)
				{
					throw SQL.ColumnEncryptionKeysNotFound();
				}
				list.Add(new ColumnEncryptionKeyInfo(sqlClientSymmetricKey.RootKey, sqlTceCipherInfoEntry.ColumnEncryptionKeyValues[0].databaseId, sqlTceCipherInfoEntry.ColumnEncryptionKeyValues[0].cekMdVersion, sqlTceCipherInfoEntry.ColumnEncryptionKeyValues[0].cekId));
			}
			return list;
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000F35D0 File Offset: 0x000F29D0
		private byte[] GenerateBytePackageForKeys(long enclaveSessionCounter, byte[] queryStringHashBytes, List<ColumnEncryptionKeyInfo> keys)
		{
			byte[] array = Guid.NewGuid().ToByteArray();
			byte[] bytes = BitConverter.GetBytes(enclaveSessionCounter);
			int num = array.Length;
			num += bytes.Length;
			num += queryStringHashBytes.Length;
			foreach (ColumnEncryptionKeyInfo columnEncryptionKeyInfo in keys)
			{
				num += columnEncryptionKeyInfo.GetLengthForSerialization();
			}
			byte[] array2 = new byte[num];
			int num2 = 0;
			Buffer.BlockCopy(array, 0, array2, num2, array.Length);
			num2 += array.Length;
			Buffer.BlockCopy(bytes, 0, array2, num2, bytes.Length);
			num2 += bytes.Length;
			Buffer.BlockCopy(queryStringHashBytes, 0, array2, num2, queryStringHashBytes.Length);
			num2 += queryStringHashBytes.Length;
			foreach (ColumnEncryptionKeyInfo columnEncryptionKeyInfo2 in keys)
			{
				num2 = columnEncryptionKeyInfo2.SerializeToBuffer(array2, num2);
			}
			return array2;
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x000F36E8 File Offset: 0x000F2AE8
		private byte[] EncryptBytePackage(byte[] bytePackage, byte[] sessionKey, string serverName)
		{
			if (sessionKey == null)
			{
				throw SQL.NullArgumentInternal("sessionKey", EnclaveDelegate.ClassName, "EncryptBytePackage");
			}
			if (sessionKey.Length == 0)
			{
				throw SQL.EmptyArgumentInternal("sessionKey", EnclaveDelegate.ClassName, "EncryptBytePackage");
			}
			byte[] array;
			try
			{
				SqlClientSymmetricKey sqlClientSymmetricKey = new SqlClientSymmetricKey(sessionKey);
				SqlClientEncryptionAlgorithm sqlClientEncryptionAlgorithm = EnclaveDelegate.SqlAeadAes256CbcHmac256Factory.Create(sqlClientSymmetricKey, SqlClientEncryptionType.Randomized, "AEAD_AES_256_CBC_HMAC_SHA256");
				array = sqlClientEncryptionAlgorithm.EncryptData(bytePackage);
			}
			catch (Exception ex)
			{
				throw SQL.FailedToEncryptRegisterRulesBytePackage(ex);
			}
			return array;
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000F3774 File Offset: 0x000F2B74
		private byte[] CombineByteArrays(byte[][] byteArraysToCombine)
		{
			byte[] array = new byte[byteArraysToCombine.Sum<byte[]>((byte[] ba) => ba.Length)];
			int num = 0;
			foreach (byte[] array2 in byteArraysToCombine)
			{
				Buffer.BlockCopy(array2, 0, array, num, array2.Length);
				num += array2.Length;
			}
			return array;
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000F37D8 File Offset: 0x000F2BD8
		private byte[] ComputeQueryStringHash(string queryString)
		{
			if (!string.IsNullOrWhiteSpace(queryString))
			{
				byte[] bytes = Encoding.Unicode.GetBytes(queryString);
				byte[] hash;
				using (SHA256Cng sha256Cng = new SHA256Cng())
				{
					sha256Cng.TransformFinalBlock(bytes, 0, bytes.Length);
					hash = sha256Cng.Hash;
				}
				return hash;
			}
			string text = "queryString";
			if (queryString == null)
			{
				throw SQL.NullArgumentInternal(text, EnclaveDelegate.ClassName, EnclaveDelegate.ComputeQueryStringHashName);
			}
			throw SQL.EmptyArgumentInternal(text, EnclaveDelegate.ClassName, EnclaveDelegate.ComputeQueryStringHashName);
		}

		// Token: 0x04001551 RID: 5457
		private static readonly SqlAeadAes256CbcHmac256Factory SqlAeadAes256CbcHmac256Factory = new SqlAeadAes256CbcHmac256Factory();

		// Token: 0x04001552 RID: 5458
		private static readonly string GetAttestationInfoQueryString = string.Format("Select GetTrustedModuleIdentityAndAttestationInfo({0}) as attestationInfo", 0);

		// Token: 0x04001553 RID: 5459
		private static readonly EnclaveDelegate _EnclaveDelegate = new EnclaveDelegate();

		// Token: 0x04001554 RID: 5460
		private static readonly string ClassName = "EnclaveDelegate";

		// Token: 0x04001555 RID: 5461
		private static readonly string GetDecryptedKeysToBeSentToEnclaveName = "GetDecryptedKeysToBeSentToEnclave";

		// Token: 0x04001556 RID: 5462
		private static readonly string GetSerializedAttestationParametersName = "GetSerializedAttestationParameters";

		// Token: 0x04001557 RID: 5463
		private static readonly string ComputeQueryStringHashName = "ComputeQueryStringHash";

		// Token: 0x04001558 RID: 5464
		private readonly object _lock = new object();

		// Token: 0x020003F9 RID: 1017
		internal class RetriableEnclaveQueryExecutionException : Exception
		{
			// Token: 0x060035BC RID: 13756 RVA: 0x00146D64 File Offset: 0x00146164
			internal RetriableEnclaveQueryExecutionException(string message, Exception innerException)
				: base(message, innerException)
			{
			}
		}

		// Token: 0x020003FA RID: 1018
		internal class EnclavePackage
		{
			// Token: 0x17000862 RID: 2146
			// (get) Token: 0x060035BD RID: 13757 RVA: 0x00146D7C File Offset: 0x0014617C
			public SqlEnclaveSession EnclaveSession { get; }

			// Token: 0x17000863 RID: 2147
			// (get) Token: 0x060035BE RID: 13758 RVA: 0x00146D90 File Offset: 0x00146190
			public byte[] EnclavePackageBytes { get; }

			// Token: 0x060035BF RID: 13759 RVA: 0x00146DA4 File Offset: 0x001461A4
			internal EnclavePackage(byte[] enclavePackageBytes, SqlEnclaveSession enclaveSession)
			{
				this.EnclavePackageBytes = enclavePackageBytes;
				this.EnclaveSession = enclaveSession;
			}
		}
	}
}
