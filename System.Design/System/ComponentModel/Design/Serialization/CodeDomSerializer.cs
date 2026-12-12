using System;
using System.CodeDom;
using System.Collections;
using System.Design;
using System.Globalization;

namespace System.ComponentModel.Design.Serialization
{
	/// <summary>Serializes an object graph to a series of CodeDOM statements. This class provides an abstract base class for a serializer.</summary>
	// Token: 0x020001D6 RID: 470
	[DefaultSerializationProvider(typeof(CodeDomSerializationProvider))]
	public class CodeDomSerializer : CodeDomSerializerBase
	{
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x000610C3 File Offset: 0x0005F2C3
		internal static CodeDomSerializer Default
		{
			get
			{
				if (CodeDomSerializer._default == null)
				{
					CodeDomSerializer._default = new CodeDomSerializer();
				}
				return CodeDomSerializer._default;
			}
		}

		/// <summary>Determines which statement group the given statement should belong to.</summary>
		/// <param name="statement">The <see cref="T:System.CodeDom.CodeStatement" /> for which to determine the group.</param>
		/// <param name="expression">A <see cref="T:System.CodeDom.CodeExpression" /> that <paramref name="statement" /> has been reduced to.</param>
		/// <param name="targetType">The <see cref="T:System.Type" /> of <paramref name="statement" />.</param>
		/// <returns>The name of the component with which <paramref name="statement" /> should be grouped.</returns>
		// Token: 0x0600118D RID: 4493 RVA: 0x000610DC File Offset: 0x0005F2DC
		public virtual string GetTargetComponentName(CodeStatement statement, CodeExpression expression, Type targetType)
		{
			string text = null;
			CodeVariableReferenceExpression codeVariableReferenceExpression;
			CodeFieldReferenceExpression codeFieldReferenceExpression;
			if ((codeVariableReferenceExpression = expression as CodeVariableReferenceExpression) != null)
			{
				text = codeVariableReferenceExpression.VariableName;
			}
			else if ((codeFieldReferenceExpression = expression as CodeFieldReferenceExpression) != null)
			{
				text = codeFieldReferenceExpression.FieldName;
			}
			return text;
		}

		/// <summary>Deserializes the specified serialized CodeDOM object into an object.</summary>
		/// <param name="manager">A serialization manager interface that is used during the deserialization process.</param>
		/// <param name="codeObject">A serialized CodeDOM object to deserialize.</param>
		/// <returns>The deserialized CodeDOM object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="manager" /> or <paramref name="codeObject" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="codeObject" /> is an unsupported code element.</exception>
		// Token: 0x0600118E RID: 4494 RVA: 0x00061110 File Offset: 0x0005F310
		public virtual object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			object obj = null;
			if (manager == null || codeObject == null)
			{
				throw new ArgumentNullException((manager == null) ? "manager" : "codeObject");
			}
			using (CodeDomSerializerBase.TraceScope("CodeDomSerializer::Deserialize"))
			{
				CodeExpression codeExpression = codeObject as CodeExpression;
				if (codeExpression != null)
				{
					obj = base.DeserializeExpression(manager, null, codeExpression);
				}
				else
				{
					CodeStatementCollection codeStatementCollection = codeObject as CodeStatementCollection;
					if (codeStatementCollection != null)
					{
						using (IEnumerator enumerator = codeStatementCollection.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj2 = enumerator.Current;
								CodeStatement codeStatement = (CodeStatement)obj2;
								if (obj == null)
								{
									obj = this.DeserializeStatementToInstance(manager, codeStatement);
									if (obj == null)
									{
										continue;
									}
									PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj, new Attribute[] { BrowsableAttribute.Yes });
									using (IEnumerator enumerator2 = properties.GetEnumerator())
									{
										while (enumerator2.MoveNext())
										{
											object obj3 = enumerator2.Current;
											PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj3;
											if (!propertyDescriptor.Attributes.Contains(DesignerSerializationVisibilityAttribute.Hidden) && propertyDescriptor.Attributes.Contains(DesignerSerializationVisibilityAttribute.Content) && !(manager.GetSerializer(propertyDescriptor.PropertyType, typeof(CodeDomSerializer)) is CollectionCodeDomSerializer))
											{
												this.ResetBrowsableProperties(propertyDescriptor.GetValue(obj));
											}
										}
										continue;
									}
								}
								base.DeserializeStatement(manager, codeStatement);
							}
							return obj;
						}
					}
					if (!(codeObject is CodeStatement))
					{
						string text = string.Format(CultureInfo.CurrentCulture, "{0}, {1}, {2}", new object[]
						{
							typeof(CodeExpression).Name,
							typeof(CodeStatement).Name,
							typeof(CodeStatementCollection).Name
						});
						throw new ArgumentException(SR.GetString("SerializerBadElementTypes", new object[]
						{
							codeObject.GetType().Name,
							text
						}));
					}
				}
			}
			return obj;
		}

		/// <summary>Deserializes a single statement.</summary>
		/// <param name="manager">The serialization manager to use for serialization.</param>
		/// <param name="statement">The statement to deserialize.</param>
		/// <returns>An object instance resulting from deserializing <paramref name="statement" />.</returns>
		// Token: 0x0600118F RID: 4495 RVA: 0x00061348 File Offset: 0x0005F548
		protected object DeserializeStatementToInstance(IDesignerSerializationManager manager, CodeStatement statement)
		{
			object obj = null;
			CodeAssignStatement codeAssignStatement;
			CodeVariableDeclarationStatement codeVariableDeclarationStatement;
			if ((codeAssignStatement = statement as CodeAssignStatement) != null)
			{
				CodeFieldReferenceExpression codeFieldReferenceExpression = codeAssignStatement.Left as CodeFieldReferenceExpression;
				if (codeFieldReferenceExpression != null)
				{
					obj = base.DeserializeExpression(manager, codeFieldReferenceExpression.FieldName, codeAssignStatement.Right);
				}
				else
				{
					CodeVariableReferenceExpression codeVariableReferenceExpression = codeAssignStatement.Left as CodeVariableReferenceExpression;
					if (codeVariableReferenceExpression != null)
					{
						obj = base.DeserializeExpression(manager, codeVariableReferenceExpression.VariableName, codeAssignStatement.Right);
					}
					else
					{
						base.DeserializeStatement(manager, codeAssignStatement);
					}
				}
			}
			else if ((codeVariableDeclarationStatement = statement as CodeVariableDeclarationStatement) != null && codeVariableDeclarationStatement.InitExpression != null)
			{
				obj = base.DeserializeExpression(manager, codeVariableDeclarationStatement.Name, codeVariableDeclarationStatement.InitExpression);
			}
			else
			{
				base.DeserializeStatement(manager, statement);
			}
			return obj;
		}

		/// <summary>Serializes the specified object into a CodeDOM object.</summary>
		/// <param name="manager">The serialization manager to use during serialization.</param>
		/// <param name="value">The object to serialize.</param>
		/// <returns>A CodeDOM object representing the object that has been serialized.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="manager" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06001190 RID: 4496 RVA: 0x000613EC File Offset: 0x0005F5EC
		public virtual object Serialize(IDesignerSerializationManager manager, object value)
		{
			object obj = null;
			if (manager == null || value == null)
			{
				throw new ArgumentNullException((manager == null) ? "manager" : "value");
			}
			using (CodeDomSerializerBase.TraceScope("CodeDomSerializer::Serialize"))
			{
				if (value is Type)
				{
					obj = new CodeTypeOfExpression((Type)value);
				}
				else
				{
					bool flag = false;
					bool flag2;
					CodeExpression codeExpression = base.SerializeCreationExpression(manager, value, out flag2);
					if (!(value is IComponent))
					{
						flag = flag2;
					}
					ExpressionContext expressionContext = manager.Context[typeof(ExpressionContext)] as ExpressionContext;
					bool flag3 = expressionContext != null && expressionContext.PresetValue == value;
					if (codeExpression != null)
					{
						if (flag)
						{
							obj = codeExpression;
						}
						else
						{
							CodeStatementCollection codeStatementCollection = new CodeStatementCollection();
							if (flag3)
							{
								base.SetExpression(manager, value, codeExpression, true);
							}
							else
							{
								string uniqueName = base.GetUniqueName(manager, value);
								string className = TypeDescriptor.GetClassName(value);
								codeStatementCollection.Add(new CodeVariableDeclarationStatement(className, uniqueName)
								{
									InitExpression = codeExpression
								});
								CodeExpression codeExpression2 = new CodeVariableReferenceExpression(uniqueName);
								base.SetExpression(manager, value, codeExpression2);
							}
							base.SerializePropertiesToResources(manager, codeStatementCollection, value, CodeDomSerializer._designTimeFilter);
							base.SerializeProperties(manager, codeStatementCollection, value, CodeDomSerializer._runTimeFilter);
							base.SerializeEvents(manager, codeStatementCollection, value, CodeDomSerializer._runTimeFilter);
							obj = codeStatementCollection;
						}
					}
				}
			}
			return obj;
		}

		/// <summary>Serializes the given object, accounting for default values.</summary>
		/// <param name="manager">The serialization manager to use for serialization.</param>
		/// <param name="value">The object to serialize.</param>
		/// <returns>A CodeDom object representing <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="manager" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06001191 RID: 4497 RVA: 0x0006154C File Offset: 0x0005F74C
		public virtual object SerializeAbsolute(IDesignerSerializationManager manager, object value)
		{
			SerializeAbsoluteContext serializeAbsoluteContext = new SerializeAbsoluteContext();
			manager.Context.Push(serializeAbsoluteContext);
			object obj;
			try
			{
				obj = this.Serialize(manager, value);
			}
			finally
			{
				manager.Context.Pop();
			}
			return obj;
		}

		/// <summary>Serializes the given member on the given object.</summary>
		/// <param name="manager">The serialization manager to use for serialization.</param>
		/// <param name="owningObject">The object to which is <paramref name="member" /> attached.</param>
		/// <param name="member">The member to serialize.</param>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> representing the serialized state of <paramref name="member" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="manager" />, <paramref name="owningObject" />, or <paramref name="member" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="member" /> is not a serializable type.</exception>
		// Token: 0x06001192 RID: 4498 RVA: 0x00061594 File Offset: 0x0005F794
		public virtual CodeStatementCollection SerializeMember(IDesignerSerializationManager manager, object owningObject, MemberDescriptor member)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			if (owningObject == null)
			{
				throw new ArgumentNullException("owningObject");
			}
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			CodeStatementCollection codeStatementCollection = new CodeStatementCollection();
			if (base.GetExpression(manager, owningObject) == null)
			{
				string uniqueName = base.GetUniqueName(manager, owningObject);
				CodeExpression codeExpression = new CodeVariableReferenceExpression(uniqueName);
				base.SetExpression(manager, owningObject, codeExpression);
			}
			PropertyDescriptor propertyDescriptor = member as PropertyDescriptor;
			if (propertyDescriptor != null)
			{
				base.SerializeProperty(manager, codeStatementCollection, owningObject, propertyDescriptor);
			}
			else
			{
				EventDescriptor eventDescriptor = member as EventDescriptor;
				if (eventDescriptor == null)
				{
					throw new NotSupportedException(SR.GetString("SerializerMemberTypeNotSerializable", new object[] { member.GetType().FullName }));
				}
				base.SerializeEvent(manager, codeStatementCollection, owningObject, eventDescriptor);
			}
			return codeStatementCollection;
		}

		/// <summary>Serializes the given member, accounting for default values.</summary>
		/// <param name="manager">The serialization manager to use for serialization.</param>
		/// <param name="owningObject">The object to which is <paramref name="member" /> attached.</param>
		/// <param name="member">The member to serialize.</param>
		/// <returns>A CodeDom object representing <paramref name="member" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="manager" />, <paramref name="owningObject" />, or <paramref name="member" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="member" /> is not a serializable type.</exception>
		// Token: 0x06001193 RID: 4499 RVA: 0x0006164C File Offset: 0x0005F84C
		public virtual CodeStatementCollection SerializeMemberAbsolute(IDesignerSerializationManager manager, object owningObject, MemberDescriptor member)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			if (owningObject == null)
			{
				throw new ArgumentNullException("owningObject");
			}
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			SerializeAbsoluteContext serializeAbsoluteContext = new SerializeAbsoluteContext(member);
			manager.Context.Push(serializeAbsoluteContext);
			CodeStatementCollection codeStatementCollection;
			try
			{
				codeStatementCollection = this.SerializeMember(manager, owningObject, member);
			}
			finally
			{
				manager.Context.Pop();
			}
			return codeStatementCollection;
		}

		/// <summary>Serializes the specified value to a CodeDOM expression.</summary>
		/// <param name="manager">The serialization manager to use during serialization.</param>
		/// <param name="value">The object to serialize.</param>
		/// <returns>The serialized value. This returns <see langword="null" /> if no reference expression can be obtained for the specified value, or the value cannot be serialized.</returns>
		// Token: 0x06001194 RID: 4500 RVA: 0x000616C0 File Offset: 0x0005F8C0
		[Obsolete("This method has been deprecated. Use SerializeToExpression or GetExpression instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		protected CodeExpression SerializeToReferenceExpression(IDesignerSerializationManager manager, object value)
		{
			CodeExpression codeExpression = null;
			using (CodeDomSerializerBase.TraceScope("CodeDomSerializer::SerializeToReferenceExpression"))
			{
				codeExpression = base.GetExpression(manager, value);
				if (codeExpression == null && value is IComponent)
				{
					string text = manager.GetName(value);
					bool flag = false;
					if (text == null)
					{
						IReferenceService referenceService = (IReferenceService)manager.GetService(typeof(IReferenceService));
						if (referenceService != null)
						{
							text = referenceService.GetName(value);
							flag = text != null;
						}
					}
					if (text != null)
					{
						RootContext rootContext = (RootContext)manager.Context[typeof(RootContext)];
						if (rootContext != null && rootContext.Value == value)
						{
							codeExpression = rootContext.Expression;
						}
						else if (flag && text.IndexOf('.') != -1)
						{
							int num = text.IndexOf('.');
							codeExpression = new CodePropertyReferenceExpression(new CodeFieldReferenceExpression(CodeDomSerializer._thisRef, text.Substring(0, num)), text.Substring(num + 1));
						}
						else
						{
							codeExpression = new CodeFieldReferenceExpression(CodeDomSerializer._thisRef, text);
						}
					}
				}
			}
			return codeExpression;
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x000617C8 File Offset: 0x0005F9C8
		private void ResetBrowsableProperties(object instance)
		{
			if (instance == null)
			{
				return;
			}
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(instance, new Attribute[] { BrowsableAttribute.Yes });
			foreach (object obj in properties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				if (!propertyDescriptor.Attributes.Contains(DesignerSerializationVisibilityAttribute.Hidden))
				{
					if (propertyDescriptor.CanResetValue(instance))
					{
						try
						{
							propertyDescriptor.ResetValue(instance);
							continue;
						}
						catch (ArgumentException ex)
						{
							continue;
						}
					}
					if (propertyDescriptor.Attributes.Contains(DesignerSerializationVisibilityAttribute.Content))
					{
						this.ResetBrowsableProperties(propertyDescriptor.GetValue(instance));
					}
				}
			}
		}

		// Token: 0x040009D2 RID: 2514
		private static CodeDomSerializer _default;

		// Token: 0x040009D3 RID: 2515
		private static readonly Attribute[] _runTimeFilter = new Attribute[] { DesignOnlyAttribute.No };

		// Token: 0x040009D4 RID: 2516
		private static readonly Attribute[] _designTimeFilter = new Attribute[] { DesignOnlyAttribute.Yes };

		// Token: 0x040009D5 RID: 2517
		private static CodeThisReferenceExpression _thisRef = new CodeThisReferenceExpression();
	}
}
