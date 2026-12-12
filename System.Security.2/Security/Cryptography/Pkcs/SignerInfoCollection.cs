using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> class represents a collection of <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> objects. <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> implements the <see cref="T:System.Collections.ICollection" /> interface.</summary>
	// Token: 0x02000087 RID: 135
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class SignerInfoCollection : ICollection, IEnumerable
	{
		// Token: 0x06000522 RID: 1314 RVA: 0x0001B1AB File Offset: 0x000193AB
		internal SignerInfoCollection()
		{
			this.m_signerInfos = new SignerInfo[0];
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001B1C0 File Offset: 0x000193C0
		[SecuritySafeCritical]
		internal unsafe SignerInfoCollection(SignedCms signedCms)
		{
			uint num = 0U;
			uint num2 = (uint)Marshal.SizeOf(typeof(uint));
			SafeCryptMsgHandle cryptMsgHandle = signedCms.GetCryptMsgHandle();
			if (!CAPI.CAPISafe.CryptMsgGetParam(cryptMsgHandle, 5U, 0U, new IntPtr((void*)(&num)), new IntPtr((void*)(&num2))))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			SignerInfo[] array = new SignerInfo[num];
			int num3 = 0;
			while ((long)num3 < (long)((ulong)num))
			{
				uint num4 = 0U;
				if (!CAPI.CAPISafe.CryptMsgGetParam(cryptMsgHandle, 6U, (uint)num3, IntPtr.Zero, new IntPtr((void*)(&num4))))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(0U, new IntPtr((long)((ulong)num4)));
				if (!CAPI.CAPISafe.CryptMsgGetParam(cryptMsgHandle, 6U, (uint)num3, safeLocalAllocHandle, new IntPtr((void*)(&num4))))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				array[num3] = new SignerInfo(signedCms, safeLocalAllocHandle);
				num3++;
			}
			this.m_signerInfos = array;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001B294 File Offset: 0x00019494
		[SecuritySafeCritical]
		internal SignerInfoCollection(SignedCms signedCms, SignerInfo signerInfo)
		{
			SignerInfo[] array = new SignerInfo[0];
			int num = 0;
			int num2 = 0;
			foreach (CryptographicAttributeObject cryptographicAttributeObject in signerInfo.UnsignedAttributes)
			{
				if (cryptographicAttributeObject.Oid.Value == "1.2.840.113549.1.9.6")
				{
					num += cryptographicAttributeObject.Values.Count;
				}
			}
			array = new SignerInfo[num];
			foreach (CryptographicAttributeObject cryptographicAttributeObject2 in signerInfo.UnsignedAttributes)
			{
				if (cryptographicAttributeObject2.Oid.Value == "1.2.840.113549.1.9.6")
				{
					for (int i = 0; i < cryptographicAttributeObject2.Values.Count; i++)
					{
						AsnEncodedData asnEncodedData = cryptographicAttributeObject2.Values[i];
						array[num2++] = new SignerInfo(signedCms, signerInfo, asnEncodedData.RawData);
					}
				}
			}
			this.m_signerInfos = array;
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfoCollection.Item(System.Int32)" /> property retrieves the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object at the specified index in the collection.</summary>
		/// <param name="index">An int value that represents the index in the collection. The index is zero based.</param>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object  at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of an argument was outside the allowable range of values as defined by the called method.</exception>
		// Token: 0x17000116 RID: 278
		public SignerInfo this[int index]
		{
			get
			{
				if (index < 0 || index >= this.m_signerInfos.Length)
				{
					throw new ArgumentOutOfRangeException("index", SecurityResources.GetResourceString("ArgumentOutOfRange_Index"));
				}
				return this.m_signerInfos[index];
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfoCollection.Count" /> property retrieves the number of items in the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</summary>
		/// <returns>An int value that represents the number of items in the collection.</returns>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001B3AC File Offset: 0x000195AC
		public int Count
		{
			get
			{
				return this.m_signerInfos.Length;
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfoCollection.GetEnumerator" /> method returns a <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoEnumerator" /> object for the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoEnumerator" /> object that can be used to enumerate the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</returns>
		// Token: 0x06000527 RID: 1319 RVA: 0x0001B3B6 File Offset: 0x000195B6
		public SignerInfoEnumerator GetEnumerator()
		{
			return new SignerInfoEnumerator(this);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfoCollection.System#Collections#IEnumerable#GetEnumerator" /> method returns a <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoEnumerator" /> object for the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoEnumerator" /> object that can be used to enumerate the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</returns>
		// Token: 0x06000528 RID: 1320 RVA: 0x0001B3B6 File Offset: 0x000195B6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SignerInfoEnumerator(this);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfoCollection.CopyTo(System.Array,System.Int32)" /> method copies the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection to an array.</summary>
		/// <param name="array">An <see cref="T:System.Array" /> object to which the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection is to be copied.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> where the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection is copied.</param>
		/// <exception cref="T:System.ArgumentException">One of the arguments provided to a method was not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of an argument was outside the allowable range of values as defined by the called method.</exception>
		// Token: 0x06000529 RID: 1321 RVA: 0x0001B3C0 File Offset: 0x000195C0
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

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfoCollection.CopyTo(System.Security.Cryptography.Pkcs.SignerInfo[],System.Int32)" /> method copies the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection to a <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> array.</summary>
		/// <param name="array">An array of <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> objects where the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection is to be copied.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> where the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection is copied.</param>
		/// <exception cref="T:System.ArgumentException">One of the arguments provided to a method was not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of an argument was outside the allowable range of values as defined by the called method.</exception>
		// Token: 0x0600052A RID: 1322 RVA: 0x0000497A File Offset: 0x00002B7A
		public void CopyTo(SignerInfo[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfoCollection.IsSynchronized" /> property retrieves whether access to the collection is synchronized, or thread safe. This property always returns <see langword="false" />, which means the collection is not thread safe.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value of <see langword="false" />, which means the collection is not thread safe.</returns>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00004984 File Offset: 0x00002B84
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfoCollection.SyncRoot" /> property retrieves an <see cref="T:System.Object" /> object is used to synchronize access to the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Object" /> object is used to synchronize access to the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection.</returns>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00004987 File Offset: 0x00002B87
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04000513 RID: 1299
		private SignerInfo[] m_signerInfos;
	}
}
