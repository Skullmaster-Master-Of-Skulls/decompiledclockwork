using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a code checksum pragma code entity.</summary>
	// Token: 0x02000623 RID: 1571
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeChecksumPragma : CodeDirective
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeChecksumPragma" /> class.</summary>
		// Token: 0x06003957 RID: 14679 RVA: 0x000F21B0 File Offset: 0x000F03B0
		public CodeChecksumPragma()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeChecksumPragma" /> class using a file name, a GUID representing the checksum algorithm, and a byte stream representing the checksum data.</summary>
		/// <param name="fileName">The path to the checksum file.</param>
		/// <param name="checksumAlgorithmId">A <see cref="T:System.Guid" /> that identifies the checksum algorithm to use.</param>
		/// <param name="checksumData">A byte array that contains the checksum data.</param>
		// Token: 0x06003958 RID: 14680 RVA: 0x000F21B8 File Offset: 0x000F03B8
		public CodeChecksumPragma(string fileName, Guid checksumAlgorithmId, byte[] checksumData)
		{
			this.fileName = fileName;
			this.checksumAlgorithmId = checksumAlgorithmId;
			this.checksumData = checksumData;
		}

		/// <summary>Gets or sets the path to the checksum file.</summary>
		/// <returns>The path to the checksum file.</returns>
		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003959 RID: 14681 RVA: 0x000F21D5 File Offset: 0x000F03D5
		// (set) Token: 0x0600395A RID: 14682 RVA: 0x000F21EB File Offset: 0x000F03EB
		public string FileName
		{
			get
			{
				if (this.fileName != null)
				{
					return this.fileName;
				}
				return string.Empty;
			}
			set
			{
				this.fileName = value;
			}
		}

		/// <summary>Gets or sets a GUID that identifies the checksum algorithm to use.</summary>
		/// <returns>A <see cref="T:System.Guid" /> that identifies the checksum algorithm to use.</returns>
		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x0600395B RID: 14683 RVA: 0x000F21F4 File Offset: 0x000F03F4
		// (set) Token: 0x0600395C RID: 14684 RVA: 0x000F21FC File Offset: 0x000F03FC
		public Guid ChecksumAlgorithmId
		{
			get
			{
				return this.checksumAlgorithmId;
			}
			set
			{
				this.checksumAlgorithmId = value;
			}
		}

		/// <summary>Gets or sets the value of the data for the checksum calculation.</summary>
		/// <returns>A byte array that contains the data for the checksum calculation.</returns>
		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x0600395D RID: 14685 RVA: 0x000F2205 File Offset: 0x000F0405
		// (set) Token: 0x0600395E RID: 14686 RVA: 0x000F220D File Offset: 0x000F040D
		public byte[] ChecksumData
		{
			get
			{
				return this.checksumData;
			}
			set
			{
				this.checksumData = value;
			}
		}

		// Token: 0x04002B90 RID: 11152
		private string fileName;

		// Token: 0x04002B91 RID: 11153
		private byte[] checksumData;

		// Token: 0x04002B92 RID: 11154
		private Guid checksumAlgorithmId;
	}
}
