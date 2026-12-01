using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Exceptions;
using Intent.Metadata.Models;
using Intent.Modules.Common;

namespace Intent.Modelers.UI.Api
{
    /// <summary>
    /// Works out an element's effective security from the Secured and Unsecured stereotypes on it, its
    /// folders and its package, the same way Intent.Metadata.Security does for services
    /// (<c>SecurityModelHelpers.GetSecurityModels</c>):
    /// <list type="bullet">
    /// <item>Read outwards: the element, then each parent folder, then the package.</item>
    /// <item>Every Secured found on the way is a requirement, and all of them must be met.</item>
    /// <item>The first Unsecured found stops the walk; nothing further out applies.</item>
    /// <item>Secured and Unsecured on the same element, folder or package is an error.</item>
    /// </list>
    /// Framework modules should use this rather than reading the stereotypes off one element, so that a
    /// Secured folder or package, and an Unsecured page inside it, are honoured.
    /// </summary>
    public static class UISecurityExtensions
    {
        /// <summary>
        /// The effective security of a Layout, Page, Dialog, Component or any other User Interface element.
        /// </summary>
        public static UISecurity GetSecurity(this IElement element)
        {
            return Resolve(element);
        }

        /// <summary>
        /// The security a User Interface package applies to everything in it that states nothing itself.
        /// </summary>
        public static UISecurity GetSecurity(this IPackage package)
        {
            return Resolve(package);
        }

        private static UISecurity Resolve(IHasStereotypes start)
        {
            var requirements = new List<UISecurityRequirement>();
            var current = start;

            while (current != null)
            {
                var secureds = current.GetSecureds();
                foreach (var secured in secureds)
                {
                    requirements.Add(new UISecurityRequirement(
                        roles: Split(secured.Roles()),
                        policy: string.IsNullOrWhiteSpace(secured.Policy()) ? null : secured.Policy().Trim(),
                        appliedTo: current));
                }

                if (current.HasUnsecured())
                {
                    if (secureds.Count > 0)
                    {
                        var name = current switch
                        {
                            IElement e => e.Name,
                            IPackage p => p.Name,
                            _ => "This element"
                        };
                        throw new ElementException((ICanBeReferencedType)current,
                            $"{name} has both Secured and Unsecured applied. Remove one of them.");
                    }

                    return new UISecurity(requirements, stoppedAt: current);
                }

                current = current switch
                {
                    IElement e => (IHasStereotypes)e.ParentElement ?? e.Package,
                    _ => null
                };
            }

            return new UISecurity(requirements, stoppedAt: null);
        }

        private static IReadOnlyList<string> Split(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Array.Empty<string>();
            }

            return value
                .Split(',')
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToArray();
        }
    }

    /// <summary>
    /// An element's effective security, from <see cref="UISecurityExtensions.GetSecurity(IElement)"/>.
    /// Exactly one of <see cref="IsSecured"/>, <see cref="IsUnsecured"/> and <see cref="IsUnspecified"/> is true.
    /// </summary>
    public sealed class UISecurity
    {
        internal UISecurity(IReadOnlyList<UISecurityRequirement> requirements, IHasStereotypes stoppedAt)
        {
            Requirements = requirements;
            UnsecuredAt = stoppedAt;
        }

        /// <summary>
        /// Every requirement the user must meet, innermost first. Each comes from one Secured stereotype.
        /// A requirement with no roles and no policy means "signed in".
        /// </summary>
        public IReadOnlyList<UISecurityRequirement> Requirements { get; }

        /// <summary>
        /// The element, folder or package whose Unsecured stopped the walk, or null when none did.
        /// </summary>
        public IHasStereotypes UnsecuredAt { get; }

        /// <summary>The user must be signed in and meet every one of <see cref="Requirements"/>.</summary>
        public bool IsSecured => Requirements.Count > 0;

        /// <summary>
        /// Anyone may use the element without signing in: an Unsecured on it, or on a folder or package around
        /// it, was reached before any Secured. Generate the framework's allow-anonymous form.
        /// </summary>
        public bool IsUnsecured => Requirements.Count == 0 && UnsecuredAt != null;

        /// <summary>
        /// The model says nothing: neither stereotype is on the element, its folders or its package. Apply the
        /// framework module's own default (for example a "secured by default" setting).
        /// </summary>
        public bool IsUnspecified => Requirements.Count == 0 && UnsecuredAt == null;
    }

    /// <summary>
    /// One Secured stereotype: the user must have one of <see cref="Roles"/> (when any are listed) and satisfy
    /// <see cref="Policy"/> (when set).
    /// </summary>
    public sealed class UISecurityRequirement
    {
        internal UISecurityRequirement(IReadOnlyList<string> roles, string policy, IHasStereotypes appliedTo)
        {
            Roles = roles;
            Policy = policy;
            AppliedTo = appliedTo;
        }

        /// <summary>The role names, split from the comma-separated Roles property. Any one of them is enough.</summary>
        public IReadOnlyList<string> Roles { get; }

        /// <summary>The policy name, or null.</summary>
        public string Policy { get; }

        /// <summary>The element, folder or package the Secured stereotype is applied to.</summary>
        public IHasStereotypes AppliedTo { get; }

        /// <summary>True when the requirement only asks for a signed-in user.</summary>
        public bool IsAuthenticatedOnly => Roles.Count == 0 && Policy == null;
    }
}
