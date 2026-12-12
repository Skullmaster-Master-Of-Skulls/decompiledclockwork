using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> class represents a collection of <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> objects. <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> implements the <see cref="T:System.Collections.ICollection" /> interface.</summary>
	// Token: 0x0200007A RID: 122
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class RecipientInfoCollection : ICollection, IEnumerable
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x00016FC9 File Offset: 0x000151C9
		[SecuritySafeCritical]
		internal RecipientInfoCollection()
		{
			this.m_safeCryptMsgHandle = SafeCryptMsgHandle.InvalidHandle;
			this.m_recipientInfos = new ArrayList();
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00016FE7 File Offset: 0x000151E7
		[SecuritySafeCritical]
		internal RecipientInfoCollection(RecipientInfo recipientInfo)
		{
			this.m_safeCryptMsgHandle = SafeCryptMsgHandle.InvalidHandle;
			this.m_recipientInfos = new ArrayList(1);
			this.m_recipientInfos.Add(recipientInfo);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00017014 File Offset: 0x00015214
		[SecurityCritical]
		internal unsafe RecipientInfoCollection(SafeCryptMsgHandle safeCryptMsgHandle)
		{
			bool flag = PkcsUtils.CmsSupported();
			uint num = 0U;
			uint num2 = (uint)Marshal.SizeOf(typeof(uint));
			if (flag)
			{
				if (!CAPI.CAPISafe.CryptMsgGetParam(safeCryptMsgHandle, 33U, 0U, new IntPtr((void*)(&num)), new IntPtr((void*)(&num2))))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
			else if (!CAPI.CAPISafe.CryptMsgGetParam(safeCryptMsgHandle, 17U, 0U, new IntPtr((void*)(&num)), new IntPtr((void*)(&num2))))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			this.m_recipientInfos = new ArrayList();
			for (uint num3 = 0U; num3 < num; num3 += 1U)
			{
				if (flag)
				{
					SafeLocalAllocHandle safeLocalAllocHandle;
					uint num4;
					PkcsUtils.GetParam(safeCryptMsgHandle, 36U, num3, out safeLocalAllocHandle, out num4);
					CAPI.CMSG_CMS_RECIPIENT_INFO cmsg_CMS_RECIPIENT_INFO = (CAPI.CMSG_CMS_RECIPIENT_INFO)Marshal.PtrToStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPI.CMSG_CMS_RECIPIENT_INFO));
					uint dwRecipientChoice = cmsg_CMS_RECIPIENT_INFO.dwRecipientChoice;
					if (dwRecipientChoice != 1U)
					{
						if (dwRecipientChoice != 2U)
						{
							throw new CryptographicException(-2147483647);
						}
						CAPI.CMSG_KEY_AGREE_RECIPIENT_INFO cmsg_KEY_AGREE_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_RECIPIENT_INFO)Marshal.PtrToStructure(cmsg_CMS_RECIPIENT_INFO.pRecipientInfo, typeof(CAPI.CMSG_KEY_AGREE_RECIPIENT_INFO));
						uint dwOriginatorChoice = cmsg_KEY_AGREE_RECIPIENT_INFO.dwOriginatorChoice;
						if (dwOriginatorChoice != 1U)
						{
							if (dwOriginatorChoice != 2U)
							{
								throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Invalid_Originator_Identifier_Choice"), cmsg_KEY_AGREE_RECIPIENT_INFO.dwOriginatorChoice.ToString(CultureInfo.CurrentCulture));
							}
							CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO)Marshal.PtrToStructure(cmsg_CMS_RECIPIENT_INFO.pRecipientInfo, typeof(CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO));
							for (uint num5 = 0U; num5 < cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO.cRecipientEncryptedKeys; num5 += 1U)
							{
								this.m_recipientInfos.Add(new KeyAgreeRecipientInfo(safeLocalAllocHandle, cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO, num3, num5));
							}
						}
						else
						{
							CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO)Marshal.PtrToStructure(cmsg_CMS_RECIPIENT_INFO.pRecipientInfo, typeof(CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO));
							for (uint num6 = 0U; num6 < cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO.cRecipientEncryptedKeys; num6 += 1U)
							{
								this.m_recipientInfos.Add(new KeyAgreeRecipientInfo(safeLocalAllocHandle, cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO, num3, num6));
							}
						}
					}
					else
					{
						CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO cmsg_KEY_TRANS_RECIPIENT_INFO = (CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO)Marshal.PtrToStructure(cmsg_CMS_RECIPIENT_INFO.pRecipientInfo, typeof(CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO));
						this.m_recipientInfos.Add(new KeyTransRecipientInfo(safeLocalAllocHandle, cmsg_KEY_TRANS_RECIPIENT_INFO, num3));
					}
				}
				else
				{
					SafeLocalAllocHandle safeLocalAllocHandle2;
					uint num7;
					PkcsUtils.GetParam(safeCryptMsgHandle, 19U, num3, out safeLocalAllocHandle2, out num7);
					CAPI.CERT_INFO cert_INFO = (CAPI.CERT_INFO)Marshal.PtrToStructure(safeLocalAllocHandle2.DangerousGetHandle(), typeof(CAPI.CERT_INFO));
					this.m_recipientInfos.Add(new KeyTransRecipientInfo(safeLocalAllocHandle2, cert_INFO, num3));
				}
			}
			this.m_safeCryptMsgHandle = safeCryptMsgHandle;
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfoCollection.Item(System.Int32)" /> property retrieves the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object at the specified index in the collection.</summary>
		/// <param name="index">An int value that represents the index in the collection. The index is zero based.</param>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> object at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of an argument was outside the allowable range of values as defined by the called method.</exception>
		// Token: 0x170000F7 RID: 247
		public RecipientInfo this[int index]
		{
			get
			{
				if (index < 0 || index >= this.m_recipientInfos.Count)
				{
					throw new ArgumentOutOfRangeException("index", SecurityResources.GetResourceString("ArgumentOutOfRange_Index"));
				}
				return (RecipientInfo)this.m_recipientInfos[index];
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfoCollection.Count" /> property retrieves the number of items in the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</summary>
		/// <returns>An int value that represents the number of items in the collection.</returns>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x000172AA File Offset: 0x000154AA
		public int Count
		{
			get
			{
				return this.m_recipientInfos.Count;
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.RecipientInfoCollection.GetEnumerator" /> method returns a <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator" /> object for the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator" /> object that can be used to enumerate the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</returns>
		// Token: 0x06000495 RID: 1173 RVA: 0x000172B7 File Offset: 0x000154B7
		public RecipientInfoEnumerator GetEnumerator()
		{
			return new RecipientInfoEnumerator(this);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.RecipientInfoCollection.System#Collections#IEnumerable#GetEnumerator" /> method returns a <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator" /> object for the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoEnumerator" /> object that can be used to enumerate the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</returns>
		// Token: 0x06000496 RID: 1174 RVA: 0x000172B7 File Offset: 0x000154B7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new RecipientInfoEnumerator(this);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.RecipientInfoCollection.CopyTo(System.Array,System.Int32)" /> method copies the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection to an array.</summary>
		/// <param name="array">An <see cref="T:System.Array" /> object to which  the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection is to be copied.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> where the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection is copied.</param>
		/// <exception cref="T:System.ArgumentException">One of the arguments provided to a method was not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of an argument was outside the allowable range of values as defined by the called method.</exception>
		// Token: 0x06000497 RID: 1175 RVA: 0x000172C0 File Offset: 0x000154C0
		public void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Arg_RankMultiDimNotSupported"));
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", SecurityResources.GetResourceString("ArgumentOutOfRange_Index"));
			}
			if (index + this.Count > array.Length)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Argument_InvalidOffLen"));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
				index++;
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.RecipientInfoCollection.CopyTo(System.Security.Cryptography.Pkcs.RecipientInfo[],System.Int32)" /> method copies the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection to a <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> array.</summary>
		/// <param name="array">An array of <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfo" /> objects where the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection is to be copied.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> where the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection is copied.</param>
		/// <exception cref="T:System.ArgumentException">One of the arguments provided to a method was not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of an argument was outside the allowable range of values as defined by the called method.</exception>
		// Token: 0x06000498 RID: 1176 RVA: 0x0000497A File Offset: 0x00002B7A
		public void CopyTo(RecipientInfo[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfoCollection.IsSynchronized" /> property retrieves whether access to the collection is synchronized, or thread safe. This property always returns <see langword="false" />, which means the collection is not thread safe.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value of <see langword="false" />, which means the collection is not thread safe.</returns>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00004984 File Offset: 0x00002B84
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.RecipientInfoCollection.SyncRoot" /> property retrieves an <see cref="T:System.Object" /> object used to synchronize access to the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Object" /> object used to synchronize access to the <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoCollection" /> collection.</returns>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00004987 File Offset: 0x00002B87
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x040004E5 RID: 1253
		[SecurityCritical]
		private SafeCryptMsgHandle m_safeCryptMsgHandle;

		// Token: 0x040004E6 RID: 1254
		private ArrayList m_recipientInfos;
	}
}
