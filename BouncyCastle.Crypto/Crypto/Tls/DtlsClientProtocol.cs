using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000445 RID: 1093
	public class DtlsClientProtocol : DtlsProtocol
	{
		// Token: 0x06001D3E RID: 7486 RVA: 0x0009A358 File Offset: 0x00099358
		public DtlsClientProtocol(SecureRandom secureRandom)
			: base(secureRandom)
		{
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x0009A36C File Offset: 0x0009936C
		public virtual DtlsTransport Connect(TlsClient client, DatagramTransport transport)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			if (transport == null)
			{
				throw new ArgumentNullException("transport");
			}
			SecurityParameters securityParameters = new SecurityParameters();
			securityParameters.entity = 1;
			DtlsClientProtocol.ClientHandshakeState clientHandshakeState = new DtlsClientProtocol.ClientHandshakeState();
			clientHandshakeState.client = client;
			clientHandshakeState.clientContext = new TlsClientContextImpl(this.mSecureRandom, securityParameters);
			securityParameters.clientRandom = TlsProtocol.CreateRandomBlock(client.ShouldUseGmtUnixTime(), clientHandshakeState.clientContext.NonceRandomGenerator);
			client.Init(clientHandshakeState.clientContext);
			DtlsRecordLayer dtlsRecordLayer = new DtlsRecordLayer(transport, clientHandshakeState.clientContext, client, 22);
			TlsSession sessionToResume = clientHandshakeState.client.GetSessionToResume();
			if (sessionToResume != null && sessionToResume.IsResumable)
			{
				SessionParameters sessionParameters = sessionToResume.ExportSessionParameters();
				if (sessionParameters != null)
				{
					clientHandshakeState.tlsSession = sessionToResume;
					clientHandshakeState.sessionParameters = sessionParameters;
				}
			}
			DtlsTransport dtlsTransport;
			try
			{
				dtlsTransport = this.ClientHandshake(clientHandshakeState, dtlsRecordLayer);
			}
			catch (TlsFatalAlert tlsFatalAlert)
			{
				dtlsRecordLayer.Fail(tlsFatalAlert.AlertDescription);
				throw tlsFatalAlert;
			}
			catch (IOException ex)
			{
				dtlsRecordLayer.Fail(80);
				throw ex;
			}
			catch (Exception ex2)
			{
				dtlsRecordLayer.Fail(80);
				throw new TlsFatalAlert(80, ex2);
			}
			return dtlsTransport;
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x0009A4B8 File Offset: 0x000994B8
		internal virtual DtlsTransport ClientHandshake(DtlsClientProtocol.ClientHandshakeState state, DtlsRecordLayer recordLayer)
		{
			SecurityParameters securityParameters = state.clientContext.SecurityParameters;
			DtlsReliableHandshake dtlsReliableHandshake = new DtlsReliableHandshake(state.clientContext, recordLayer);
			byte[] array = this.GenerateClientHello(state, state.client);
			recordLayer.SetWriteVersion(ProtocolVersion.DTLSv10);
			dtlsReliableHandshake.SendMessage(1, array);
			DtlsReliableHandshake.Message message = dtlsReliableHandshake.ReceiveMessage();
			while (message.Type == 3)
			{
				ProtocolVersion readVersion = recordLayer.ReadVersion;
				ProtocolVersion clientVersion = state.clientContext.ClientVersion;
				if (!readVersion.IsEqualOrEarlierVersionOf(clientVersion))
				{
					throw new TlsFatalAlert(47);
				}
				recordLayer.ReadVersion = null;
				byte[] array2 = this.ProcessHelloVerifyRequest(state, message.Body);
				byte[] array3 = DtlsClientProtocol.PatchClientHelloWithCookie(array, array2);
				dtlsReliableHandshake.ResetHandshakeMessagesDigest();
				dtlsReliableHandshake.SendMessage(1, array3);
				message = dtlsReliableHandshake.ReceiveMessage();
			}
			if (message.Type != 2)
			{
				throw new TlsFatalAlert(10);
			}
			ProtocolVersion readVersion2 = recordLayer.ReadVersion;
			this.ReportServerVersion(state, readVersion2);
			recordLayer.SetWriteVersion(readVersion2);
			this.ProcessServerHello(state, message.Body);
			dtlsReliableHandshake.NotifyHelloComplete();
			DtlsProtocol.ApplyMaxFragmentLengthExtension(recordLayer, securityParameters.maxFragmentLength);
			if (state.resumedSession)
			{
				securityParameters.masterSecret = Arrays.Clone(state.sessionParameters.MasterSecret);
				recordLayer.InitPendingEpoch(state.client.GetCipher());
				byte[] array4 = TlsUtilities.CalculateVerifyData(state.clientContext, "server finished", TlsProtocol.GetCurrentPrfHash(state.clientContext, dtlsReliableHandshake.HandshakeHash, null));
				this.ProcessFinished(dtlsReliableHandshake.ReceiveMessageBody(20), array4);
				byte[] array5 = TlsUtilities.CalculateVerifyData(state.clientContext, "client finished", TlsProtocol.GetCurrentPrfHash(state.clientContext, dtlsReliableHandshake.HandshakeHash, null));
				dtlsReliableHandshake.SendMessage(20, array5);
				dtlsReliableHandshake.Finish();
				state.clientContext.SetResumableSession(state.tlsSession);
				state.client.NotifyHandshakeComplete();
				return new DtlsTransport(recordLayer);
			}
			this.InvalidateSession(state);
			if (state.selectedSessionID.Length > 0)
			{
				state.tlsSession = new TlsSessionImpl(state.selectedSessionID, null);
			}
			message = dtlsReliableHandshake.ReceiveMessage();
			if (message.Type == 23)
			{
				this.ProcessServerSupplementalData(state, message.Body);
				message = dtlsReliableHandshake.ReceiveMessage();
			}
			else
			{
				state.client.ProcessServerSupplementalData(null);
			}
			state.keyExchange = state.client.GetKeyExchange();
			state.keyExchange.Init(state.clientContext);
			Certificate certificate = null;
			if (message.Type == 11)
			{
				certificate = this.ProcessServerCertificate(state, message.Body);
				message = dtlsReliableHandshake.ReceiveMessage();
			}
			else
			{
				state.keyExchange.SkipServerCredentials();
			}
			if (certificate == null || certificate.IsEmpty)
			{
				state.allowCertificateStatus = false;
			}
			if (message.Type == 22)
			{
				this.ProcessCertificateStatus(state, message.Body);
				message = dtlsReliableHandshake.ReceiveMessage();
			}
			if (message.Type == 12)
			{
				this.ProcessServerKeyExchange(state, message.Body);
				message = dtlsReliableHandshake.ReceiveMessage();
			}
			else
			{
				state.keyExchange.SkipServerKeyExchange();
			}
			if (message.Type == 13)
			{
				this.ProcessCertificateRequest(state, message.Body);
				TlsUtilities.TrackHashAlgorithms(dtlsReliableHandshake.HandshakeHash, state.certificateRequest.SupportedSignatureAlgorithms);
				message = dtlsReliableHandshake.ReceiveMessage();
			}
			if (message.Type != 14)
			{
				throw new TlsFatalAlert(10);
			}
			if (message.Body.Length != 0)
			{
				throw new TlsFatalAlert(50);
			}
			dtlsReliableHandshake.HandshakeHash.SealHashAlgorithms();
			IList clientSupplementalData = state.client.GetClientSupplementalData();
			if (clientSupplementalData != null)
			{
				byte[] array6 = DtlsProtocol.GenerateSupplementalData(clientSupplementalData);
				dtlsReliableHandshake.SendMessage(23, array6);
			}
			if (state.certificateRequest != null)
			{
				state.clientCredentials = state.authentication.GetClientCredentials(state.certificateRequest);
				Certificate certificate2 = null;
				if (state.clientCredentials != null)
				{
					certificate2 = state.clientCredentials.Certificate;
				}
				if (certificate2 == null)
				{
					certificate2 = Certificate.EmptyChain;
				}
				byte[] array7 = DtlsProtocol.GenerateCertificate(certificate2);
				dtlsReliableHandshake.SendMessage(11, array7);
			}
			if (state.clientCredentials != null)
			{
				state.keyExchange.ProcessClientCredentials(state.clientCredentials);
			}
			else
			{
				state.keyExchange.SkipClientCredentials();
			}
			byte[] array8 = this.GenerateClientKeyExchange(state);
			dtlsReliableHandshake.SendMessage(16, array8);
			TlsHandshakeHash tlsHandshakeHash = dtlsReliableHandshake.PrepareToFinish();
			securityParameters.sessionHash = TlsProtocol.GetCurrentPrfHash(state.clientContext, tlsHandshakeHash, null);
			TlsProtocol.EstablishMasterSecret(state.clientContext, state.keyExchange);
			recordLayer.InitPendingEpoch(state.client.GetCipher());
			if (state.clientCredentials != null && state.clientCredentials is TlsSignerCredentials)
			{
				TlsSignerCredentials tlsSignerCredentials = (TlsSignerCredentials)state.clientCredentials;
				SignatureAndHashAlgorithm signatureAndHashAlgorithm = TlsUtilities.GetSignatureAndHashAlgorithm(state.clientContext, tlsSignerCredentials);
				byte[] array9;
				if (signatureAndHashAlgorithm == null)
				{
					array9 = securityParameters.SessionHash;
				}
				else
				{
					array9 = tlsHandshakeHash.GetFinalHash(signatureAndHashAlgorithm.Hash);
				}
				byte[] array10 = tlsSignerCredentials.GenerateCertificateSignature(array9);
				DigitallySigned digitallySigned = new DigitallySigned(signatureAndHashAlgorithm, array10);
				byte[] array11 = this.GenerateCertificateVerify(state, digitallySigned);
				dtlsReliableHandshake.SendMessage(15, array11);
			}
			byte[] array12 = TlsUtilities.CalculateVerifyData(state.clientContext, "client finished", TlsProtocol.GetCurrentPrfHash(state.clientContext, dtlsReliableHandshake.HandshakeHash, null));
			dtlsReliableHandshake.SendMessage(20, array12);
			if (state.expectSessionTicket)
			{
				message = dtlsReliableHandshake.ReceiveMessage();
				if (message.Type != 4)
				{
					throw new TlsFatalAlert(10);
				}
				this.ProcessNewSessionTicket(state, message.Body);
			}
			byte[] array13 = TlsUtilities.CalculateVerifyData(state.clientContext, "server finished", TlsProtocol.GetCurrentPrfHash(state.clientContext, dtlsReliableHandshake.HandshakeHash, null));
			this.ProcessFinished(dtlsReliableHandshake.ReceiveMessageBody(20), array13);
			dtlsReliableHandshake.Finish();
			if (state.tlsSession != null)
			{
				state.sessionParameters = new SessionParameters.Builder().SetCipherSuite(securityParameters.CipherSuite).SetCompressionAlgorithm(securityParameters.CompressionAlgorithm).SetMasterSecret(securityParameters.MasterSecret)
					.SetPeerCertificate(certificate)
					.SetPskIdentity(securityParameters.PskIdentity)
					.SetSrpIdentity(securityParameters.SrpIdentity)
					.SetServerExtensions(state.serverExtensions)
					.Build();
				state.tlsSession = TlsUtilities.ImportSession(state.tlsSession.SessionID, state.sessionParameters);
				state.clientContext.SetResumableSession(state.tlsSession);
			}
			state.client.NotifyHandshakeComplete();
			return new DtlsTransport(recordLayer);
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x0009AA84 File Offset: 0x00099A84
		protected virtual byte[] GenerateCertificateVerify(DtlsClientProtocol.ClientHandshakeState state, DigitallySigned certificateVerify)
		{
			MemoryStream memoryStream = new MemoryStream();
			certificateVerify.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x0009AAA4 File Offset: 0x00099AA4
		protected virtual byte[] GenerateClientHello(DtlsClientProtocol.ClientHandshakeState state, TlsClient client)
		{
			MemoryStream memoryStream = new MemoryStream();
			ProtocolVersion clientVersion = client.ClientVersion;
			if (!clientVersion.IsDtls)
			{
				throw new TlsFatalAlert(80);
			}
			TlsClientContextImpl clientContext = state.clientContext;
			clientContext.SetClientVersion(clientVersion);
			TlsUtilities.WriteVersion(clientVersion, memoryStream);
			SecurityParameters securityParameters = clientContext.SecurityParameters;
			memoryStream.Write(securityParameters.ClientRandom, 0, securityParameters.ClientRandom.Length);
			byte[] array = TlsUtilities.EmptyBytes;
			if (state.tlsSession != null)
			{
				array = state.tlsSession.SessionID;
				if (array == null || array.Length > 32)
				{
					array = TlsUtilities.EmptyBytes;
				}
			}
			TlsUtilities.WriteOpaque8(array, memoryStream);
			TlsUtilities.WriteOpaque8(TlsUtilities.EmptyBytes, memoryStream);
			bool isFallback = client.IsFallback;
			state.offeredCipherSuites = client.GetCipherSuites();
			state.clientExtensions = client.GetClientExtensions();
			byte[] extensionData = TlsUtilities.GetExtensionData(state.clientExtensions, 65281);
			bool flag = null == extensionData;
			bool flag2 = !Arrays.Contains(state.offeredCipherSuites, 255);
			if (flag && flag2)
			{
				state.offeredCipherSuites = Arrays.Append(state.offeredCipherSuites, 255);
			}
			if (isFallback && !Arrays.Contains(state.offeredCipherSuites, 22016))
			{
				state.offeredCipherSuites = Arrays.Append(state.offeredCipherSuites, 22016);
			}
			TlsUtilities.WriteUint16ArrayWithUint16Length(state.offeredCipherSuites, memoryStream);
			byte[] array2 = new byte[1];
			state.offeredCompressionMethods = array2;
			TlsUtilities.WriteUint8ArrayWithUint8Length(state.offeredCompressionMethods, memoryStream);
			if (state.clientExtensions != null)
			{
				TlsProtocol.WriteExtensions(memoryStream, state.clientExtensions);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x0009AC1C File Offset: 0x00099C1C
		protected virtual byte[] GenerateClientKeyExchange(DtlsClientProtocol.ClientHandshakeState state)
		{
			MemoryStream memoryStream = new MemoryStream();
			state.keyExchange.GenerateClientKeyExchange(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x0009AC44 File Offset: 0x00099C44
		protected virtual void InvalidateSession(DtlsClientProtocol.ClientHandshakeState state)
		{
			if (state.sessionParameters != null)
			{
				state.sessionParameters.Clear();
				state.sessionParameters = null;
			}
			if (state.tlsSession != null)
			{
				state.tlsSession.Invalidate();
				state.tlsSession = null;
			}
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x0009AC88 File Offset: 0x00099C88
		protected virtual void ProcessCertificateRequest(DtlsClientProtocol.ClientHandshakeState state, byte[] body)
		{
			if (state.authentication == null)
			{
				throw new TlsFatalAlert(40);
			}
			MemoryStream memoryStream = new MemoryStream(body, false);
			state.certificateRequest = CertificateRequest.Parse(state.clientContext, memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			state.keyExchange.ValidateCertificateRequest(state.certificateRequest);
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x0009ACD8 File Offset: 0x00099CD8
		protected virtual void ProcessCertificateStatus(DtlsClientProtocol.ClientHandshakeState state, byte[] body)
		{
			if (!state.allowCertificateStatus)
			{
				throw new TlsFatalAlert(10);
			}
			MemoryStream memoryStream = new MemoryStream(body, false);
			state.certificateStatus = CertificateStatus.Parse(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x0009AD10 File Offset: 0x00099D10
		protected virtual byte[] ProcessHelloVerifyRequest(DtlsClientProtocol.ClientHandshakeState state, byte[] body)
		{
			MemoryStream memoryStream = new MemoryStream(body, false);
			ProtocolVersion protocolVersion = TlsUtilities.ReadVersion(memoryStream);
			byte[] array = TlsUtilities.ReadOpaque8(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			if (!protocolVersion.IsEqualOrEarlierVersionOf(state.clientContext.ClientVersion))
			{
				throw new TlsFatalAlert(47);
			}
			if (!ProtocolVersion.DTLSv12.IsEqualOrEarlierVersionOf(protocolVersion) && array.Length > 32)
			{
				throw new TlsFatalAlert(47);
			}
			return array;
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x0009AD74 File Offset: 0x00099D74
		protected virtual void ProcessNewSessionTicket(DtlsClientProtocol.ClientHandshakeState state, byte[] body)
		{
			MemoryStream memoryStream = new MemoryStream(body, false);
			NewSessionTicket newSessionTicket = NewSessionTicket.Parse(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			state.client.NotifyNewSessionTicket(newSessionTicket);
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x0009ADA4 File Offset: 0x00099DA4
		protected virtual Certificate ProcessServerCertificate(DtlsClientProtocol.ClientHandshakeState state, byte[] body)
		{
			MemoryStream memoryStream = new MemoryStream(body, false);
			Certificate certificate = Certificate.Parse(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			state.keyExchange.ProcessServerCertificate(certificate);
			state.authentication = state.client.GetAuthentication();
			state.authentication.NotifyServerCertificate(certificate);
			return certificate;
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x0009ADF0 File Offset: 0x00099DF0
		protected virtual void ProcessServerHello(DtlsClientProtocol.ClientHandshakeState state, byte[] body)
		{
			SecurityParameters securityParameters = state.clientContext.SecurityParameters;
			MemoryStream memoryStream = new MemoryStream(body, false);
			ProtocolVersion protocolVersion = TlsUtilities.ReadVersion(memoryStream);
			this.ReportServerVersion(state, protocolVersion);
			securityParameters.serverRandom = TlsUtilities.ReadFully(32, memoryStream);
			state.selectedSessionID = TlsUtilities.ReadOpaque8(memoryStream);
			if (state.selectedSessionID.Length > 32)
			{
				throw new TlsFatalAlert(47);
			}
			state.client.NotifySessionID(state.selectedSessionID);
			state.resumedSession = state.selectedSessionID.Length > 0 && state.tlsSession != null && Arrays.AreEqual(state.selectedSessionID, state.tlsSession.SessionID);
			int num = TlsUtilities.ReadUint16(memoryStream);
			if (!Arrays.Contains(state.offeredCipherSuites, num) || num == 0 || CipherSuite.IsScsv(num) || !TlsUtilities.IsValidCipherSuiteForVersion(num, state.clientContext.ServerVersion))
			{
				throw new TlsFatalAlert(47);
			}
			DtlsProtocol.ValidateSelectedCipherSuite(num, 47);
			state.client.NotifySelectedCipherSuite(num);
			byte b = TlsUtilities.ReadUint8(memoryStream);
			if (!Arrays.Contains(state.offeredCompressionMethods, b))
			{
				throw new TlsFatalAlert(47);
			}
			state.client.NotifySelectedCompressionMethod(b);
			state.serverExtensions = TlsProtocol.ReadExtensions(memoryStream);
			if (state.serverExtensions != null)
			{
				foreach (object obj in state.serverExtensions.Keys)
				{
					int num2 = (int)obj;
					if (num2 != 65281)
					{
						if (TlsUtilities.GetExtensionData(state.clientExtensions, num2) == null)
						{
							throw new TlsFatalAlert(110);
						}
						bool resumedSession = state.resumedSession;
					}
				}
			}
			byte[] extensionData = TlsUtilities.GetExtensionData(state.serverExtensions, 65281);
			if (extensionData != null)
			{
				state.secure_renegotiation = true;
				if (!Arrays.ConstantTimeAreEqual(extensionData, TlsProtocol.CreateRenegotiationInfo(TlsUtilities.EmptyBytes)))
				{
					throw new TlsFatalAlert(40);
				}
			}
			state.client.NotifySecureRenegotiation(state.secure_renegotiation);
			IDictionary dictionary = state.clientExtensions;
			IDictionary dictionary2 = state.serverExtensions;
			if (state.resumedSession)
			{
				if (num != state.sessionParameters.CipherSuite || b != state.sessionParameters.CompressionAlgorithm)
				{
					throw new TlsFatalAlert(47);
				}
				dictionary = null;
				dictionary2 = state.sessionParameters.ReadServerExtensions();
			}
			securityParameters.cipherSuite = num;
			securityParameters.compressionAlgorithm = b;
			if (dictionary2 != null)
			{
				bool flag = TlsExtensionsUtilities.HasEncryptThenMacExtension(dictionary2);
				if (flag && !TlsUtilities.IsBlockCipherSuite(securityParameters.CipherSuite))
				{
					throw new TlsFatalAlert(47);
				}
				securityParameters.encryptThenMac = flag;
				securityParameters.extendedMasterSecret = TlsExtensionsUtilities.HasExtendedMasterSecretExtension(dictionary2);
				securityParameters.maxFragmentLength = DtlsProtocol.EvaluateMaxFragmentLengthExtension(state.resumedSession, dictionary, dictionary2, 47);
				securityParameters.truncatedHMac = TlsExtensionsUtilities.HasTruncatedHMacExtension(dictionary2);
				state.allowCertificateStatus = !state.resumedSession && TlsUtilities.HasExpectedEmptyExtensionData(dictionary2, 5, 47);
				state.expectSessionTicket = !state.resumedSession && TlsUtilities.HasExpectedEmptyExtensionData(dictionary2, 35, 47);
			}
			if (dictionary != null)
			{
				state.client.ProcessServerExtensions(dictionary2);
			}
			securityParameters.prfAlgorithm = TlsProtocol.GetPrfAlgorithm(state.clientContext, securityParameters.CipherSuite);
			securityParameters.verifyDataLength = 12;
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0009B114 File Offset: 0x0009A114
		protected virtual void ProcessServerKeyExchange(DtlsClientProtocol.ClientHandshakeState state, byte[] body)
		{
			MemoryStream memoryStream = new MemoryStream(body, false);
			state.keyExchange.ProcessServerKeyExchange(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x0009B13C File Offset: 0x0009A13C
		protected virtual void ProcessServerSupplementalData(DtlsClientProtocol.ClientHandshakeState state, byte[] body)
		{
			MemoryStream memoryStream = new MemoryStream(body, false);
			IList list = TlsProtocol.ReadSupplementalDataMessage(memoryStream);
			state.client.ProcessServerSupplementalData(list);
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x0009B164 File Offset: 0x0009A164
		protected virtual void ReportServerVersion(DtlsClientProtocol.ClientHandshakeState state, ProtocolVersion server_version)
		{
			TlsClientContextImpl clientContext = state.clientContext;
			ProtocolVersion serverVersion = clientContext.ServerVersion;
			if (serverVersion == null)
			{
				clientContext.SetServerVersion(server_version);
				state.client.NotifyServerVersion(server_version);
				return;
			}
			if (!serverVersion.Equals(server_version))
			{
				throw new TlsFatalAlert(47);
			}
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x0009B1A8 File Offset: 0x0009A1A8
		protected static byte[] PatchClientHelloWithCookie(byte[] clientHelloBody, byte[] cookie)
		{
			int num = 34;
			int num2 = (int)TlsUtilities.ReadUint8(clientHelloBody, num);
			int num3 = num + 1 + num2;
			int num4 = num3 + 1;
			byte[] array = new byte[clientHelloBody.Length + cookie.Length];
			Array.Copy(clientHelloBody, 0, array, 0, num3);
			TlsUtilities.CheckUint8(cookie.Length);
			TlsUtilities.WriteUint8((byte)cookie.Length, array, num3);
			Array.Copy(cookie, 0, array, num4, cookie.Length);
			Array.Copy(clientHelloBody, num4, array, num4 + cookie.Length, clientHelloBody.Length - num4);
			return array;
		}

		// Token: 0x02000446 RID: 1094
		protected internal class ClientHandshakeState
		{
			// Token: 0x04001274 RID: 4724
			internal TlsClient client = null;

			// Token: 0x04001275 RID: 4725
			internal TlsClientContextImpl clientContext = null;

			// Token: 0x04001276 RID: 4726
			internal TlsSession tlsSession = null;

			// Token: 0x04001277 RID: 4727
			internal SessionParameters sessionParameters = null;

			// Token: 0x04001278 RID: 4728
			internal SessionParameters.Builder sessionParametersBuilder = null;

			// Token: 0x04001279 RID: 4729
			internal int[] offeredCipherSuites = null;

			// Token: 0x0400127A RID: 4730
			internal byte[] offeredCompressionMethods = null;

			// Token: 0x0400127B RID: 4731
			internal IDictionary clientExtensions = null;

			// Token: 0x0400127C RID: 4732
			internal IDictionary serverExtensions = null;

			// Token: 0x0400127D RID: 4733
			internal byte[] selectedSessionID = null;

			// Token: 0x0400127E RID: 4734
			internal bool resumedSession = false;

			// Token: 0x0400127F RID: 4735
			internal bool secure_renegotiation = false;

			// Token: 0x04001280 RID: 4736
			internal bool allowCertificateStatus = false;

			// Token: 0x04001281 RID: 4737
			internal bool expectSessionTicket = false;

			// Token: 0x04001282 RID: 4738
			internal TlsKeyExchange keyExchange = null;

			// Token: 0x04001283 RID: 4739
			internal TlsAuthentication authentication = null;

			// Token: 0x04001284 RID: 4740
			internal CertificateStatus certificateStatus = null;

			// Token: 0x04001285 RID: 4741
			internal CertificateRequest certificateRequest = null;

			// Token: 0x04001286 RID: 4742
			internal TlsCredentials clientCredentials = null;
		}
	}
}
