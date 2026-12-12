using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	/// <summary>Contains a set of <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> objects.</summary>
	// Token: 0x02000017 RID: 23
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CryptographicAttributeObjectCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> class.</summary>
		// Token: 0x060000A4 RID: 164 RVA: 0x000045AF File Offset: 0x000027AF
		public CryptographicAttributeObjectCollection()
		{
			this.m_list = new ArrayList();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000045C2 File Offset: 0x000027C2
		[SecurityCritical]
		private CryptographicAttributeObjectCollection(IntPtr pCryptAttributes)
			: this((CAPI.CRYPT_ATTRIBUTES)Marshal.PtrToStructure(pCryptAttributes, typeof(CAPI.CRYPT_ATTRIBUTES)))
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000045DF File Offset: 0x000027DF
		[SecurityCritical]
		internal CryptographicAttributeObjectCollection(SafeLocalAllocHandle pCryptAttributes)
			: this(pCryptAttributes.DangerousGetHandle())
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000045F0 File Offset: 0x000027F0
		[SecurityCritical]
		internal CryptographicAttributeObjectCollection(CAPI.CRYPT_ATTRIBUTES cryptAttributes)
		{
			this.m_list = new ArrayList((int)cryptAttributes.cAttr);
			for (uint num = 0U; num < cryptAttributes.cAttr; num += 1U)
			{
				IntPtr intPtr = new IntPtr((long)cryptAttributes.rgAttr + (long)((ulong)num * (ulong)((long)Marshal.SizeOf(typeof(CAPI.CRYPT_ATTRIBUTE)))));
				this.m_list.Add(new CryptographicAttributeObject(intPtr));
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> class, adding a specified <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> to the collection.</summary>
		/// <param name="attribute">A <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object that is added to the collection.</param>
		// Token: 0x060000A8 RID: 168 RVA: 0x0000465D File Offset: 0x0000285D
		public CryptographicAttributeObjectCollection(CryptographicAttributeObject attribute)
		{
			this.m_list = new ArrayList();
			this.m_list.Add(attribute);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004680 File Offset: 0x00002880
		private CryptographicAttributeObjectCollection(CryptographicAttributeObjectCollection other)
		{
			this.m_list = new ArrayList(other.m_list.Count);
			foreach (object obj in other.m_list)
			{
				CryptographicAttributeObject cryptographicAttributeObject = (CryptographicAttributeObject)obj;
				CryptographicAttributeObject cryptographicAttributeObject2 = new CryptographicAttributeObject(cryptographicAttributeObject.Oid);
				foreach (AsnEncodedData asnEncodedData in cryptographicAttributeObject.Values)
				{
					cryptographicAttributeObject2.Values.Add(new AsnEncodedData(asnEncodedData.Oid, asnEncodedData.RawData));
				}
				this.m_list.Add(cryptographicAttributeObject2);
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object to the collection.</summary>
		/// <param name="asnEncodedData">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object to add to the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the method returns the zero-based index of the added item; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asnEncodedData" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x060000AA RID: 170 RVA: 0x00004748 File Offset: 0x00002948
		public int Add(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			return this.Add(new CryptographicAttributeObject(asnEncodedData));
		}

		/// <summary>Adds the specified <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object to the collection.</summary>
		/// <param name="attribute">The <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object to add to the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the method returns the zero-based index of the added item; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asnEncodedData" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The specified item already exists in the collection.</exception>
		// Token: 0x060000AB RID: 171 RVA: 0x00004764 File Offset: 0x00002964
		public int Add(CryptographicAttributeObject attribute)
		{
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			string text = null;
			if (attribute.Oid != null)
			{
				text = attribute.Oid.Value;
			}
			int i = 0;
			while (i < this.m_list.Count)
			{
				CryptographicAttributeObject cryptographicAttributeObject = (CryptographicAttributeObject)this.m_list[i];
				if (cryptographicAttributeObject.Values == attribute.Values)
				{
					throw new InvalidOperationException(SecurityResources.GetResourceString("InvalidOperation_DuplicateItemNotAllowed"));
				}
				string text2 = null;
				if (cryptographicAttributeObject.Oid != null)
				{
					text2 = cryptographicAttributeObject.Oid.Value;
				}
				if (text == null && text2 == null)
				{
					foreach (AsnEncodedData asnEncodedData in attribute.Values)
					{
						cryptographicAttributeObject.Values.Add(asnEncodedData);
					}
					return i;
				}
				if (text != null && text2 != null && string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (string.Compare(text, "1.2.840.113549.1.9.5", StringComparison.OrdinalIgnoreCase) == 0)
					{
						throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Pkcs9_MultipleSigningTimeNotAllowed"));
					}
					foreach (AsnEncodedData asnEncodedData2 in attribute.Values)
					{
						cryptographicAttributeObject.Values.Add(asnEncodedData2);
					}
					return i;
				}
				else
				{
					i++;
				}
			}
			return this.m_list.Add(attribute);
		}

		/// <summary>Removes the specified <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object from the collection.</summary>
		/// <param name="attribute">The <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object to remove from the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attribute" /> is <see langword="null" />.</exception>
		// Token: 0x060000AC RID: 172 RVA: 0x00004899 File Offset: 0x00002A99
		public void Remove(CryptographicAttributeObject attribute)
		{
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			this.m_list.Remove(attribute);
		}

		/// <summary>Gets the <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object at the specified index in the collection.</summary>
		/// <param name="index">An <see cref="T:System.Int32" /> value that represents the zero-based index of the <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object to retrieve.</param>
		/// <returns>The <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object at the specified index.</returns>
		// Token: 0x17000015 RID: 21
		public CryptographicAttributeObject this[int index]
		{
			get
			{
				return (CryptographicAttributeObject)this.m_list[index];
			}
		}

		/// <summary>Gets the number of items in the collection.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000048C8 File Offset: 0x00002AC8
		public int Count
		{
			get
			{
				return this.m_list.Count;
			}
		}

		/// <summary>Gets a <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectEnumerator" /> object for the collection.</summary>
		/// <returns>
		///   <see langword="true" /> if the method returns a <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectEnumerator" /> object that can be used to enumerate the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000AF RID: 175 RVA: 0x000048D5 File Offset: 0x00002AD5
		public CryptographicAttributeObjectEnumerator GetEnumerator()
		{
			return new CryptographicAttributeObjectEnumerator(this);
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection.</returns>
		// Token: 0x060000B0 RID: 176 RVA: 0x000048D5 File Offset: 0x00002AD5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new CryptographicAttributeObjectEnumerator(this);
		}

		/// <summary>Copies the elements of this <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection to an <see cref="T:System.Array" /> array, starting at a particular index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> array that is the destination of the elements copied from this <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" />. The <see cref="T:System.Array" /> array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060000B1 RID: 177 RVA: 0x000048E0 File Offset: 0x00002AE0
		void ICollection.CopyTo(Array array, int index)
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

		/// <summary>Copies the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection to an array of <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> objects that the collection is copied to.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> to which the collection is to be copied.</param>
		/// <exception cref="T:System.ArgumentException">One of the arguments provided to a method was not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <see langword="null" /> was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of an argument was outside the allowable range of values as defined by the called method.</exception>
		// Token: 0x060000B2 RID: 178 RVA: 0x0000497A File Offset: 0x00002B7A
		public void CopyTo(CryptographicAttributeObject[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>Gets a value that indicates whether access to the collection is synchronized, or thread safe.</summary>
		/// <returns>
		///   <see langword="true" /> if access to the collection is thread safe; otherwise <see langword="false" />.</returns>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004984 File Offset: 0x00002B84
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an <see cref="T:System.Object" /> object used to synchronize access to the collection.</summary>
		/// <returns>An <see cref="T:System.Object" /> object used to synchronize access to the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection.</returns>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00004987 File Offset: 0x00002B87
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000498A File Offset: 0x00002B8A
		internal CryptographicAttributeObjectCollection DeepCopy()
		{
			return new CryptographicAttributeObjectCollection(this);
		}

		// Token: 0x0400037F RID: 895
		private ArrayList m_list;
	}
}
