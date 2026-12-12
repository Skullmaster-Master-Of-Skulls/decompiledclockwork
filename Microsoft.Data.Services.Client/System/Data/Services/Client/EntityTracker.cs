using System;
using System.Collections.Generic;
using System.Data.Services.Client.Metadata;
using System.Linq;
using System.Threading;

namespace System.Data.Services.Client
{
	/// <summary>
	/// context
	/// </summary>
	// Token: 0x02000062 RID: 98
	internal class EntityTracker : EntityTrackerBase
	{
		/// <summary>
		/// Creates a new instance of EntityTracker class which tracks all instances of entities and links tracked by the context.
		/// </summary>
		/// <param name="maxProtocolVersion">max protocol version that the client understands.</param>
		// Token: 0x06000335 RID: 821 RVA: 0x0000E4FA File Offset: 0x0000C6FA
		public EntityTracker(ClientEdmModel maxProtocolVersion)
		{
			this.model = maxProtocolVersion;
		}

		/// <summary>
		/// Returns a collection of all the links (ie. associations) currently being tracked by the context.
		/// If no links are being tracked, a collection with 0 elements is returned.
		/// </summary>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000336 RID: 822 RVA: 0x0000E519 File Offset: 0x0000C719
		public IEnumerable<LinkDescriptor> Links
		{
			get
			{
				this.EnsureLinkBindings();
				return this.bindings.Values;
			}
		}

		/// <summary>
		/// Returns a collection of all the resources currently being tracked by the context.
		/// If no resources are being tracked, a collection with 0 elements is returned.
		/// </summary>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000E52C File Offset: 0x0000C72C
		public IEnumerable<EntityDescriptor> Entities
		{
			get
			{
				return this.entityDescriptors.Values;
			}
		}

		/// <summary>Gets the entity descriptor corresponding to a particular entity</summary>
		/// <param name="entity">Entity for which to find the entity descriptor</param>
		/// <returns>EntityDescriptor for the <paramref name="entity" /> or null if not found</returns>
		// Token: 0x06000338 RID: 824 RVA: 0x0000E53C File Offset: 0x0000C73C
		internal EntityDescriptor TryGetEntityDescriptor(object entity)
		{
			EntityDescriptor entityDescriptor = null;
			this.entityDescriptors.TryGetValue(entity, out entityDescriptor);
			return entityDescriptor;
		}

		/// <summary>
		/// verify the resource being tracked by context
		/// </summary>
		/// <param name="resource">resource</param>
		/// <returns>The given resource.</returns>
		/// <exception cref="T:System.InvalidOperationException">if resource is not contained</exception>
		// Token: 0x06000339 RID: 825 RVA: 0x0000E55C File Offset: 0x0000C75C
		internal override EntityDescriptor GetEntityDescriptor(object resource)
		{
			EntityDescriptor entityDescriptor = this.TryGetEntityDescriptor(resource);
			if (entityDescriptor == null)
			{
				throw Error.InvalidOperation(Strings.Context_EntityNotContained);
			}
			return entityDescriptor;
		}

		/// <summary>
		/// checks whether there is a tracked entity with the given identity.
		/// </summary>
		/// <param name="identity">identity of the entity.</param>
		/// <returns>returns the entity if the identity matches, otherwise returns null.</returns>
		// Token: 0x0600033A RID: 826 RVA: 0x0000E580 File Offset: 0x0000C780
		internal EntityDescriptor TryGetEntityDescriptor(string identity)
		{
			EntityDescriptor entityDescriptor;
			if (this.identityToDescriptor != null && this.identityToDescriptor.TryGetValue(identity, out entityDescriptor))
			{
				return entityDescriptor;
			}
			return null;
		}

		/// <summary>
		/// Adds the given entity descriptors to the list of the tracked entity descriptors.
		/// </summary>
		/// <param name="descriptor">entity descriptor instance to be added.</param>
		// Token: 0x0600033B RID: 827 RVA: 0x0000E5A8 File Offset: 0x0000C7A8
		internal void AddEntityDescriptor(EntityDescriptor descriptor)
		{
			try
			{
				this.entityDescriptors.Add(descriptor.Entity, descriptor);
			}
			catch (ArgumentException)
			{
				throw Error.InvalidOperation(Strings.Context_EntityAlreadyContained);
			}
		}

		/// <summary>the work to detach a resource</summary>
		/// <param name="resource">resource to detach</param>
		/// <returns>true if detached</returns>
		// Token: 0x0600033C RID: 828 RVA: 0x0000E5E8 File Offset: 0x0000C7E8
		internal bool DetachResource(EntityDescriptor resource)
		{
			this.EnsureLinkBindings();
			foreach (LinkDescriptor linkDescriptor in this.bindings.Values.Where<LinkDescriptor>(new Func<LinkDescriptor, bool>(resource.IsRelatedEntity)).ToList<LinkDescriptor>())
			{
				this.DetachExistingLink(linkDescriptor, linkDescriptor.Target == resource.Entity && resource.State == EntityStates.Added);
			}
			resource.ChangeOrder = uint.MaxValue;
			resource.State = EntityStates.Detached;
			this.entityDescriptors.Remove(resource.Entity);
			this.DetachResourceIdentity(resource);
			return true;
		}

		/// <summary>remove the identity attached to the resource</summary>
		/// <param name="resource">resource with an identity to detach to detach</param>
		// Token: 0x0600033D RID: 829 RVA: 0x0000E6A0 File Offset: 0x0000C8A0
		internal void DetachResourceIdentity(EntityDescriptor resource)
		{
			EntityDescriptor entityDescriptor = null;
			if (resource.Identity != null && this.identityToDescriptor.TryGetValue(resource.Identity, out entityDescriptor) && object.ReferenceEquals(entityDescriptor, resource))
			{
				this.identityToDescriptor.Remove(resource.Identity);
			}
		}

		/// <summary>
		/// Gets the link descriptor corresponding to a particular link b/w source and target objects
		/// </summary>
		/// <param name="source">Source entity</param>
		/// <param name="sourceProperty">Property of <paramref name="source" /></param>
		/// <param name="target">Target entity</param>
		/// <returns>LinkDescriptor for the relationship b/w source and target entities or null if not found</returns>
		// Token: 0x0600033E RID: 830 RVA: 0x0000E6E8 File Offset: 0x0000C8E8
		internal LinkDescriptor TryGetLinkDescriptor(object source, string sourceProperty, object target)
		{
			this.EnsureLinkBindings();
			LinkDescriptor linkDescriptor;
			this.bindings.TryGetValue(new LinkDescriptor(source, sourceProperty, target, this.model), out linkDescriptor);
			return linkDescriptor;
		}

		/// <summary>
		/// attach the link with the given source, sourceProperty and target.
		/// </summary>
		/// <param name="source">source entity of the link.</param>
		/// <param name="sourceProperty">name of the property on the source entity.</param>
		/// <param name="target">target entity of the link.</param>
		/// <param name="linkMerge">merge option to be used to merge the link if there is an existing link.</param>
		// Token: 0x0600033F RID: 831 RVA: 0x0000E718 File Offset: 0x0000C918
		internal override void AttachLink(object source, string sourceProperty, object target, MergeOption linkMerge)
		{
			LinkDescriptor linkDescriptor = new LinkDescriptor(source, sourceProperty, target, this.model);
			LinkDescriptor linkDescriptor2 = this.TryGetLinkDescriptor(source, sourceProperty, target);
			if (linkDescriptor2 != null)
			{
				switch (linkMerge)
				{
				case MergeOption.OverwriteChanges:
					linkDescriptor = linkDescriptor2;
					break;
				case MergeOption.PreserveChanges:
					if (EntityStates.Added == linkDescriptor2.State || EntityStates.Unchanged == linkDescriptor2.State || (EntityStates.Modified == linkDescriptor2.State && linkDescriptor2.Target != null))
					{
						linkDescriptor = linkDescriptor2;
					}
					break;
				case MergeOption.NoTracking:
					throw Error.InvalidOperation(Strings.Context_RelationAlreadyContained);
				}
			}
			else if (this.model.GetClientTypeAnnotation(this.model.GetOrCreateEdmType(source.GetType())).GetProperty(sourceProperty, false).IsEntityCollection || (linkDescriptor2 = this.DetachReferenceLink(source, sourceProperty, target, linkMerge)) == null)
			{
				this.AddLink(linkDescriptor);
				this.IncrementChange(linkDescriptor);
			}
			else if (linkMerge != MergeOption.AppendOnly && (MergeOption.PreserveChanges != linkMerge || EntityStates.Modified != linkDescriptor2.State))
			{
				linkDescriptor = linkDescriptor2;
			}
			linkDescriptor.State = EntityStates.Unchanged;
		}

		/// <summary>
		/// find and detach link for reference property
		/// </summary>
		/// <param name="source">source entity</param>
		/// <param name="sourceProperty">source entity property name for target entity</param>
		/// <param name="target">target entity</param>
		/// <param name="linkMerge">link merge option</param>
		/// <returns>true if found and not removed</returns>
		// Token: 0x06000340 RID: 832 RVA: 0x0000E800 File Offset: 0x0000CA00
		internal LinkDescriptor DetachReferenceLink(object source, string sourceProperty, object target, MergeOption linkMerge)
		{
			LinkDescriptor linkDescriptor = this.GetLinks(source, sourceProperty).FirstOrDefault<LinkDescriptor>();
			if (linkDescriptor != null)
			{
				if (target == linkDescriptor.Target || linkMerge == MergeOption.AppendOnly || (MergeOption.PreserveChanges == linkMerge && EntityStates.Modified == linkDescriptor.State))
				{
					return linkDescriptor;
				}
				this.DetachExistingLink(linkDescriptor, false);
			}
			return null;
		}

		/// <summary>
		/// Add the given link to the link descriptor collection
		/// </summary>
		/// <param name="linkDescriptor">link descriptor to add</param>
		/// <exception cref="T:System.InvalidOperationException">throws argument exception if the link already exists</exception>
		// Token: 0x06000341 RID: 833 RVA: 0x0000E848 File Offset: 0x0000CA48
		internal void AddLink(LinkDescriptor linkDescriptor)
		{
			try
			{
				this.EnsureLinkBindings();
				this.bindings.Add(linkDescriptor, linkDescriptor);
			}
			catch (ArgumentException)
			{
				throw Error.InvalidOperation(Strings.Context_RelationAlreadyContained);
			}
		}

		/// <summary>
		/// Remove the link from the list of tracked link descriptors.
		/// </summary>
		/// <param name="linkDescriptor">link to be removed.</param>
		/// <returns>true if the link was tracked and now removed, otherwise returns false.</returns>
		// Token: 0x06000342 RID: 834 RVA: 0x0000E888 File Offset: 0x0000CA88
		internal bool TryRemoveLinkDescriptor(LinkDescriptor linkDescriptor)
		{
			this.EnsureLinkBindings();
			return this.bindings.Remove(linkDescriptor);
		}

		/// <summary>
		/// get the related links ignoring target entity
		/// </summary>
		/// <param name="source">source entity</param>
		/// <param name="sourceProperty">source entity's property</param>
		/// <returns>enumerable of related ends</returns>
		// Token: 0x06000343 RID: 835 RVA: 0x0000E8C8 File Offset: 0x0000CAC8
		internal override IEnumerable<LinkDescriptor> GetLinks(object source, string sourceProperty)
		{
			this.EnsureLinkBindings();
			return this.bindings.Values.Where<LinkDescriptor>((LinkDescriptor o) => o.Source == source && o.SourceProperty == sourceProperty);
		}

		/// <summary>Detach existing link</summary>
		/// <param name="existingLink">link to detach</param>
		/// <param name="targetDelete">true if target is being deleted, false otherwise</param>
		// Token: 0x06000344 RID: 836 RVA: 0x0000E90C File Offset: 0x0000CB0C
		internal override void DetachExistingLink(LinkDescriptor existingLink, bool targetDelete)
		{
			if (existingLink.Target != null)
			{
				EntityDescriptor entityDescriptor = this.GetEntityDescriptor(existingLink.Target);
				if (entityDescriptor.IsDeepInsert && !targetDelete)
				{
					EntityDescriptor parentForInsert = entityDescriptor.ParentForInsert;
					if (object.ReferenceEquals(entityDescriptor.ParentEntity, existingLink.Source) && (parentForInsert.State != EntityStates.Deleted || parentForInsert.State != EntityStates.Detached))
					{
						throw new InvalidOperationException(Strings.Context_ChildResourceExists);
					}
				}
			}
			if (this.TryRemoveLinkDescriptor(existingLink))
			{
				existingLink.State = EntityStates.Detached;
			}
		}

		/// <summary>response materialization has an identity to attach to the inserted object</summary>
		/// <param name="entityDescriptorFromMaterializer">entity descriptor containing all the information about the entity from the response.</param>
		/// <param name="metadataMergeOption">mergeOption based on which EntityDescriptor will be merged.</param>
		// Token: 0x06000345 RID: 837 RVA: 0x0000E980 File Offset: 0x0000CB80
		internal override void AttachIdentity(EntityDescriptor entityDescriptorFromMaterializer, MergeOption metadataMergeOption)
		{
			this.EnsureIdentityToResource();
			EntityDescriptor entityDescriptor = this.entityDescriptors[entityDescriptorFromMaterializer.Entity];
			this.ValidateDuplicateIdentity(entityDescriptorFromMaterializer.Identity, entityDescriptor);
			this.DetachResourceIdentity(entityDescriptor);
			if (entityDescriptor.IsDeepInsert)
			{
				LinkDescriptor linkDescriptor = this.bindings[entityDescriptor.GetRelatedEnd()];
				linkDescriptor.State = EntityStates.Unchanged;
			}
			entityDescriptor.Identity = entityDescriptorFromMaterializer.Identity;
			AtomMaterializerLog.MergeEntityDescriptorInfo(entityDescriptor, entityDescriptorFromMaterializer, true, metadataMergeOption);
			entityDescriptor.State = EntityStates.Unchanged;
			this.identityToDescriptor[entityDescriptorFromMaterializer.Identity] = entityDescriptor;
		}

		/// <summary>use location from header to generate initial edit and identity</summary>
		/// <param name="entity">entity in added state</param>
		/// <param name="identity">identity as specified in the response header - location header or dataserviceid header.</param>
		/// <param name="editLink">editlink as specified in the response header - location header.</param>
		// Token: 0x06000346 RID: 838 RVA: 0x0000EA08 File Offset: 0x0000CC08
		internal void AttachLocation(object entity, string identity, Uri editLink)
		{
			this.EnsureIdentityToResource();
			EntityDescriptor entityDescriptor = this.entityDescriptors[entity];
			this.ValidateDuplicateIdentity(identity, entityDescriptor);
			this.DetachResourceIdentity(entityDescriptor);
			if (entityDescriptor.IsDeepInsert)
			{
				LinkDescriptor linkDescriptor = this.bindings[entityDescriptor.GetRelatedEnd()];
				linkDescriptor.State = EntityStates.Unchanged;
			}
			entityDescriptor.Identity = identity;
			entityDescriptor.EditLink = editLink;
			this.identityToDescriptor[identity] = entityDescriptor;
		}

		/// <summary>
		/// Attach entity into the context in the Unchanged state.
		/// </summary>
		/// <param name="entityDescriptorFromMaterializer">entity descriptor from the response</param>
		/// <param name="failIfDuplicated">fail for public api else change existing relationship to unchanged</param>
		/// <remarks>Caller should validate descriptor instance.</remarks>
		/// <returns>The attached descriptor, if one already exists in the context and failIfDuplicated is set to false, then the existing instance is returned</returns>
		/// <exception cref="T:System.InvalidOperationException">if entity is already being tracked by the context</exception>
		/// <exception cref="T:System.InvalidOperationException">if identity is pointing to another entity</exception>
		// Token: 0x06000347 RID: 839 RVA: 0x0000EA74 File Offset: 0x0000CC74
		internal override EntityDescriptor InternalAttachEntityDescriptor(EntityDescriptor entityDescriptorFromMaterializer, bool failIfDuplicated)
		{
			this.EnsureIdentityToResource();
			EntityDescriptor entityDescriptor;
			this.entityDescriptors.TryGetValue(entityDescriptorFromMaterializer.Entity, out entityDescriptor);
			EntityDescriptor entityDescriptor2;
			this.identityToDescriptor.TryGetValue(entityDescriptorFromMaterializer.Identity, out entityDescriptor2);
			if (failIfDuplicated && entityDescriptor != null)
			{
				throw Error.InvalidOperation(Strings.Context_EntityAlreadyContained);
			}
			if (entityDescriptor != entityDescriptor2)
			{
				throw Error.InvalidOperation(Strings.Context_DifferentEntityAlreadyContained);
			}
			if (entityDescriptor == null)
			{
				entityDescriptor = entityDescriptorFromMaterializer;
				this.IncrementChange(entityDescriptorFromMaterializer);
				this.entityDescriptors.Add(entityDescriptorFromMaterializer.Entity, entityDescriptorFromMaterializer);
				this.identityToDescriptor.Add(entityDescriptorFromMaterializer.Identity, entityDescriptorFromMaterializer);
			}
			return entityDescriptor;
		}

		/// <summary>
		/// Find tracked entity by its resourceUri and update its etag.
		/// </summary>
		/// <param name="resourceUri">resource id</param>
		/// <param name="state">state of entity</param>
		/// <returns>entity if found else null</returns>
		// Token: 0x06000348 RID: 840 RVA: 0x0000EB00 File Offset: 0x0000CD00
		internal override object TryGetEntity(string resourceUri, out EntityStates state)
		{
			state = EntityStates.Detached;
			EntityDescriptor entityDescriptor = null;
			if (this.identityToDescriptor != null && this.identityToDescriptor.TryGetValue(resourceUri, out entityDescriptor))
			{
				state = entityDescriptor.State;
				return entityDescriptor.Entity;
			}
			return null;
		}

		/// <summary>
		/// increment the resource change for sorting during submit changes
		/// </summary>
		/// <param name="descriptor">the resource to update the change order</param>
		// Token: 0x06000349 RID: 841 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		internal void IncrementChange(Descriptor descriptor)
		{
			descriptor.ChangeOrder = (this.nextChange += 1U);
		}

		/// <summary>create this.identityToResource when necessary</summary>
		// Token: 0x0600034A RID: 842 RVA: 0x0000EB60 File Offset: 0x0000CD60
		private void EnsureIdentityToResource()
		{
			if (this.identityToDescriptor == null)
			{
				Interlocked.CompareExchange<Dictionary<string, EntityDescriptor>>(ref this.identityToDescriptor, new Dictionary<string, EntityDescriptor>(StringComparer.Ordinal), null);
			}
		}

		/// <summary>create this.bindings when necessary</summary>
		// Token: 0x0600034B RID: 843 RVA: 0x0000EB81 File Offset: 0x0000CD81
		private void EnsureLinkBindings()
		{
			if (this.bindings == null)
			{
				Interlocked.CompareExchange<Dictionary<LinkDescriptor, LinkDescriptor>>(ref this.bindings, new Dictionary<LinkDescriptor, LinkDescriptor>(LinkDescriptor.EquivalenceComparer), null);
			}
		}

		/// <summary>
		/// Ensure an identity is unique and does not point to another resource
		/// </summary>
		/// <param name="identity">The identity</param>
		/// <param name="descriptor">The entity descriptor</param>
		// Token: 0x0600034C RID: 844 RVA: 0x0000EBA4 File Offset: 0x0000CDA4
		private void ValidateDuplicateIdentity(string identity, EntityDescriptor descriptor)
		{
			EntityDescriptor entityDescriptor;
			if (this.identityToDescriptor.TryGetValue(identity, out entityDescriptor) && descriptor != entityDescriptor && entityDescriptor.State != EntityStates.Deleted && entityDescriptor.State != EntityStates.Detached)
			{
				throw Error.InvalidOperation(Strings.Context_DifferentEntityAlreadyContained);
			}
		}

		/// <summary>Storage for the client model.</summary>
		// Token: 0x0400028A RID: 650
		private readonly ClientEdmModel model;

		/// <summary>Set of tracked resources</summary>
		// Token: 0x0400028B RID: 651
		private Dictionary<object, EntityDescriptor> entityDescriptors = new Dictionary<object, EntityDescriptor>(EqualityComparer<object>.Default);

		/// <summary>Set of tracked resources by Identity</summary>
		// Token: 0x0400028C RID: 652
		private Dictionary<string, EntityDescriptor> identityToDescriptor;

		/// <summary>Set of tracked bindings</summary>
		// Token: 0x0400028D RID: 653
		private Dictionary<LinkDescriptor, LinkDescriptor> bindings;

		/// <summary>change order</summary>
		// Token: 0x0400028E RID: 654
		private uint nextChange;
	}
}
