using System;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface for obtaining references to objects within a project by name or type, obtaining the name of a specified object, and for locating the parent of a specified object within a designer project.</summary>
	// Token: 0x020005F1 RID: 1521
	public interface IReferenceService
	{
		/// <summary>Gets the component that contains the specified component.</summary>
		/// <param name="reference">The object to retrieve the parent component for.</param>
		/// <returns>The base <see cref="T:System.ComponentModel.IComponent" /> that contains the specified object, or <see langword="null" /> if no parent component exists.</returns>
		// Token: 0x06003824 RID: 14372
		IComponent GetComponent(object reference);

		/// <summary>Gets a reference to the component whose name matches the specified name.</summary>
		/// <param name="name">The name of the component to return a reference to.</param>
		/// <returns>An object the specified name refers to, or <see langword="null" /> if no reference is found.</returns>
		// Token: 0x06003825 RID: 14373
		object GetReference(string name);

		/// <summary>Gets the name of the specified component.</summary>
		/// <param name="reference">The object to return the name of.</param>
		/// <returns>The name of the object referenced, or <see langword="null" /> if the object reference is not valid.</returns>
		// Token: 0x06003826 RID: 14374
		string GetName(object reference);

		/// <summary>Gets all available references to project components.</summary>
		/// <returns>An array of all objects with references available to the <see cref="T:System.ComponentModel.Design.IReferenceService" />.</returns>
		// Token: 0x06003827 RID: 14375
		object[] GetReferences();

		/// <summary>Gets all available references to components of the specified type.</summary>
		/// <param name="baseType">The type of object to return references to instances of.</param>
		/// <returns>An array of all available objects of the specified type.</returns>
		// Token: 0x06003828 RID: 14376
		object[] GetReferences(Type baseType);
	}
}
