using System;

namespace System.ComponentModel.Design.Serialization
{
	/// <summary>Provides a service that can generate unique names for objects.</summary>
	// Token: 0x0200060C RID: 1548
	public interface INameCreationService
	{
		/// <summary>Creates a new name that is unique to all components in the specified container.</summary>
		/// <param name="container">The container where the new object is added.</param>
		/// <param name="dataType">The data type of the object that receives the name.</param>
		/// <returns>A unique name for the data type.</returns>
		// Token: 0x060038B0 RID: 14512
		string CreateName(IContainer container, Type dataType);

		/// <summary>Gets a value indicating whether the specified name is valid.</summary>
		/// <param name="name">The name to validate.</param>
		/// <returns>
		///   <see langword="true" /> if the name is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x060038B1 RID: 14513
		bool IsValidName(string name);

		/// <summary>Gets a value indicating whether the specified name is valid.</summary>
		/// <param name="name">The name to validate.</param>
		// Token: 0x060038B2 RID: 14514
		void ValidateName(string name);
	}
}
