using System;

namespace System.Data.SqlClient
{
	/// <summary>Encapsulates the state of a secure session between SqlClient and an enclave inside SQL Server, which can be used for computations on encrypted columns protected with Always Encrypted.</summary>
	// Token: 0x0200023A RID: 570
	public class SqlEnclaveSession
	{
		/// <summary>Gets the session ID.</summary>
		/// <returns>The session ID.</returns>
		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06002335 RID: 9013 RVA: 0x000F38C8 File Offset: 0x000F2CC8
		public long SessionId { get; }

		/// <summary>Gets the symmetric key that SqlClient uses to encrypt all the information it sends to the enclave using the session.</summary>
		/// <returns>The symmetric key.</returns>
		// Token: 0x06002336 RID: 9014 RVA: 0x000F38DC File Offset: 0x000F2CDC
		public byte[] GetSessionKey()
		{
			return this.Clone(this._sessionKey);
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x000F38F8 File Offset: 0x000F2CF8
		private byte[] Clone(byte[] arrayToClone)
		{
			byte[] array = new byte[arrayToClone.Length];
			for (int i = 0; i < arrayToClone.Length; i++)
			{
				array[i] = arrayToClone[i];
			}
			return array;
		}

		/// <summary>Instantiates a new instance of the <see cref="T:System.Data.SqlClient.SqlEnclaveSession" /> class.</summary>
		/// <param name="sessionKey">The symmetric key used to encrypt all the information sent using the session.</param>
		/// <param name="sessionId">The session ID.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sessionKey" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="sessionKey" /> has zero length.</exception>
		// Token: 0x06002338 RID: 9016 RVA: 0x000F3924 File Offset: 0x000F2D24
		public SqlEnclaveSession(byte[] sessionKey, long sessionId)
		{
			if (sessionKey == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveSession._sessionKeyName, SqlEnclaveSession._className);
			}
			if (sessionKey.Length == 0)
			{
				throw SQL.EmptyArgumentInConstructorInternal(SqlEnclaveSession._sessionKeyName, SqlEnclaveSession._className);
			}
			this._sessionKey = sessionKey;
			this.SessionId = sessionId;
		}

		// Token: 0x04001559 RID: 5465
		private static readonly string _sessionKeyName = "SessionKey";

		// Token: 0x0400155A RID: 5466
		private static readonly string _className = "EnclaveSession";

		// Token: 0x0400155B RID: 5467
		private readonly byte[] _sessionKey;
	}
}
