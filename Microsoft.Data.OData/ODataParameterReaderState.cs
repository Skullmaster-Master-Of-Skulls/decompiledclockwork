using System;

namespace Microsoft.Data.OData
{
	/// <summary> Enumeration of all possible states of an <see cref="T:Microsoft.Data.OData.ODataParameterReader" />. </summary>
	// Token: 0x020001E5 RID: 485
	public enum ODataParameterReaderState
	{
		/// <summary>The reader is at the start; nothing has been read yet.</summary>
		/// <remarks>In this state the Name and Value properties of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns null.</remarks>
		// Token: 0x04000530 RID: 1328
		Start,
		/// <summary>The reader read a primitive or a complex parameter.</summary>
		/// <remarks>In this state the Name property of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns the name of the parameter
		/// and the Value property of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns the value read (e.g. a primitive value, an ODataComplexValue or null).</remarks>
		// Token: 0x04000531 RID: 1329
		Value,
		/// <summary>The reader is reading a collection parameter.</summary>
		/// <remarks>In this state the Name property of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns the name of the parameter
		/// and the Value property of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns null. The CreateCollectionReader() method on the <see cref="T:Microsoft.Data.OData.ODataParameterReader" />
		/// must be called to get the reader to read the collection value.</remarks>
		// Token: 0x04000532 RID: 1330
		Collection,
		/// <summary>The reader has thrown an exception; nothing can be read from the reader anymore.</summary>
		/// <remarks>In this state the Name and Value properties of the <see cref="T:Microsoft.Data.OData.ODataReader" /> return null.</remarks>
		// Token: 0x04000533 RID: 1331
		Exception,
		/// <summary>The reader has completed; nothing can be read anymore.</summary>
		/// <remarks>In this state the Name and Value properties of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> return null.</remarks>
		// Token: 0x04000534 RID: 1332
		Completed
	}
}
