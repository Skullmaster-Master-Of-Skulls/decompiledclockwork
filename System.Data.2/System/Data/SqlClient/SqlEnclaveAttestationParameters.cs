using System;
using System.Security.Cryptography;

namespace System.Data.SqlClient
{
	/// <summary>Encapsulates the information SqlClient sends to SQL Server to initiate the process of attesting and creating a secure session with the enclave, SQL Server uses for computations on columns protected using Always Encrypted.</summary>
	// Token: 0x02000238 RID: 568
	public class SqlEnclaveAttestationParameters
	{
		/// <summary>Gets the enclave attestation protocol identifier.</summary>
		/// <returns>The enclave attestation protocol identifier.</returns>
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600231E RID: 8990 RVA: 0x000F3088 File Offset: 0x000F2488
		public int Protocol { get; }

		/// <summary>Gets a Diffie-Hellman algorithm that encapsulates a key pair that SqlClient uses to establish a secure session with the enclave.</summary>
		/// <returns>The Diffie-Hellman algorithm.</returns>
		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600231F RID: 8991 RVA: 0x000F309C File Offset: 0x000F249C
		public ECDiffieHellmanCng ClientDiffieHellmanKey { get; }

		/// <summary>Gets the information used to initiate the process of attesting the enclave. The format and the content of this information is specific to the attestation protocol.</summary>
		/// <returns>The information required by SQL Server to execute attestation protocol identified by EnclaveAttestationProtocols.</returns>
		// Token: 0x06002320 RID: 8992 RVA: 0x000F30B0 File Offset: 0x000F24B0
		public byte[] GetInput()
		{
			return this.Clone(this._input);
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x000F30CC File Offset: 0x000F24CC
		private byte[] Clone(byte[] arrayToClone)
		{
			if (arrayToClone == null)
			{
				return null;
			}
			byte[] array = new byte[arrayToClone.Length];
			for (int i = 0; i < arrayToClone.Length; i++)
			{
				array[i] = arrayToClone[i];
			}
			return array;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlClient.SqlEnclaveAttestationParameters" /> class.</summary>
		/// <param name="protocol">The enclave attestation protocol.</param>
		/// <param name="input">The input of the enclave attestation protocol.</param>
		/// <param name="clientDiffieHellmanKey">A Diffie-Hellman algorithm that encapsulates a client-side key pair.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="clientDiffieHellmanKey" /> is <see langword="null" />.</exception>
		// Token: 0x06002322 RID: 8994 RVA: 0x000F30FC File Offset: 0x000F24FC
		public SqlEnclaveAttestationParameters(int protocol, byte[] input, ECDiffieHellmanCng clientDiffieHellmanKey)
		{
			if (clientDiffieHellmanKey == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveAttestationParameters._clientDiffieHellmanKeyName, SqlEnclaveAttestationParameters._className);
			}
			if (input == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveAttestationParameters._inputName, SqlEnclaveAttestationParameters._className);
			}
			this._input = input;
			this.Protocol = protocol;
			this.ClientDiffieHellmanKey = clientDiffieHellmanKey;
		}

		// Token: 0x0400154B RID: 5451
		private static readonly string _clientDiffieHellmanKeyName = "ClientDiffieHellmanKey";

		// Token: 0x0400154C RID: 5452
		private static readonly string _inputName = "input";

		// Token: 0x0400154D RID: 5453
		private static readonly string _className = "EnclaveAttestationParameters";

		// Token: 0x0400154E RID: 5454
		private readonly byte[] _input;
	}
}
