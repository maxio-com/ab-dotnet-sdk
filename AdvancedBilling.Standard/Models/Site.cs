// <copyright file="Site.cs" company="APIMatic">
// AdvancedBilling.Standard
//
// This file was automatically generated for Maxio by APIMATIC v3.0 ( https://www.apimatic.io ).
// </copyright>
using Newtonsoft.Json;
using System.Collections.Generic;

namespace AdvancedBilling.Standard.Models
{
    /// <summary>
    /// Site.
    /// </summary>
    public class Site : BaseModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Site"/> class.
        /// </summary>
        public Site()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Site"/> class.
        /// </summary>
        /// <param name="id">id.</param>
        /// <param name="name">name.</param>
        /// <param name="subdomain">subdomain.</param>
        /// <param name="currency">currency.</param>
        /// <param name="sellerId">seller_id.</param>
        /// <param name="nonPrimaryCurrencies">non_primary_currencies.</param>
        /// <param name="relationshipInvoicingEnabled">relationship_invoicing_enabled.</param>
        /// <param name="scheduleSubscriptionCancellationEnabled">schedule_subscription_cancellation_enabled.</param>
        /// <param name="customerHierarchyEnabled">customer_hierarchy_enabled.</param>
        /// <param name="whopaysEnabled">whopays_enabled.</param>
        /// <param name="whopaysDefaultPayer">whopays_default_payer.</param>
        /// <param name="allocationSettings">allocation_settings.</param>
        /// <param name="defaultPaymentCollectionMethod">default_payment_collection_method.</param>
        /// <param name="organizationAddress">organization_address.</param>
        /// <param name="taxConfiguration">tax_configuration.</param>
        /// <param name="netTerms">net_terms.</param>
        /// <param name="multiFrequencyEnabled">multi_frequency_enabled.</param>
        /// <param name="autoRenewalsEnabled">auto_renewals_enabled.</param>
        /// <param name="listPricingEnabled">list_pricing_enabled.</param>
        /// <param name="planlessSubscriptionsEnabled">planless_subscriptions_enabled.</param>
        /// <param name="portalEnabled">portal_enabled.</param>
        /// <param name="test">test.</param>
        /// <param name="entitlementsEnabled">entitlements_enabled.</param>
        /// <param name="walletsEnabled">wallets_enabled.</param>
        /// <param name="acceptedPaymentTypes">accepted_payment_types.</param>
        public Site(
            int? id = null,
            string name = null,
            string subdomain = null,
            string currency = null,
            int? sellerId = null,
            List<string> nonPrimaryCurrencies = null,
            bool? relationshipInvoicingEnabled = null,
            bool? scheduleSubscriptionCancellationEnabled = null,
            bool? customerHierarchyEnabled = null,
            bool? whopaysEnabled = null,
            string whopaysDefaultPayer = null,
            Models.AllocationSettings allocationSettings = null,
            string defaultPaymentCollectionMethod = null,
            Models.OrganizationAddress organizationAddress = null,
            Models.TaxConfiguration taxConfiguration = null,
            Models.NetTerms netTerms = null,
            bool? multiFrequencyEnabled = null,
            bool? autoRenewalsEnabled = null,
            bool? listPricingEnabled = null,
            bool? planlessSubscriptionsEnabled = null,
            bool? portalEnabled = null,
            bool? test = null,
            bool? entitlementsEnabled = null,
            bool? walletsEnabled = null,
            List<string> acceptedPaymentTypes = null)
        {
            this.Id = id;
            this.Name = name;
            this.Subdomain = subdomain;
            this.Currency = currency;
            this.SellerId = sellerId;
            this.NonPrimaryCurrencies = nonPrimaryCurrencies;
            this.RelationshipInvoicingEnabled = relationshipInvoicingEnabled;
            this.ScheduleSubscriptionCancellationEnabled = scheduleSubscriptionCancellationEnabled;
            this.CustomerHierarchyEnabled = customerHierarchyEnabled;
            this.WhopaysEnabled = whopaysEnabled;
            this.WhopaysDefaultPayer = whopaysDefaultPayer;
            this.AllocationSettings = allocationSettings;
            this.DefaultPaymentCollectionMethod = defaultPaymentCollectionMethod;
            this.OrganizationAddress = organizationAddress;
            this.TaxConfiguration = taxConfiguration;
            this.NetTerms = netTerms;
            this.MultiFrequencyEnabled = multiFrequencyEnabled;
            this.AutoRenewalsEnabled = autoRenewalsEnabled;
            this.ListPricingEnabled = listPricingEnabled;
            this.PlanlessSubscriptionsEnabled = planlessSubscriptionsEnabled;
            this.PortalEnabled = portalEnabled;
            this.Test = test;
            this.EntitlementsEnabled = entitlementsEnabled;
            this.WalletsEnabled = walletsEnabled;
            this.AcceptedPaymentTypes = acceptedPaymentTypes;
        }

        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Subdomain.
        /// </summary>
        [JsonProperty("subdomain", NullValueHandling = NullValueHandling.Ignore)]
        public string Subdomain { get; set; }

        /// <summary>
        /// Gets or sets Currency.
        /// </summary>
        [JsonProperty("currency", NullValueHandling = NullValueHandling.Ignore)]
        public string Currency { get; set; }

        /// <summary>
        /// Gets or sets SellerId.
        /// </summary>
        [JsonProperty("seller_id", NullValueHandling = NullValueHandling.Ignore)]
        public int? SellerId { get; set; }

        /// <summary>
        /// Gets or sets NonPrimaryCurrencies.
        /// </summary>
        [JsonProperty("non_primary_currencies", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> NonPrimaryCurrencies { get; set; }

        /// <summary>
        /// Gets or sets RelationshipInvoicingEnabled.
        /// </summary>
        [JsonProperty("relationship_invoicing_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? RelationshipInvoicingEnabled { get; set; }

        /// <summary>
        /// Gets or sets ScheduleSubscriptionCancellationEnabled.
        /// </summary>
        [JsonProperty("schedule_subscription_cancellation_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ScheduleSubscriptionCancellationEnabled { get; set; }

        /// <summary>
        /// Gets or sets CustomerHierarchyEnabled.
        /// </summary>
        [JsonProperty("customer_hierarchy_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? CustomerHierarchyEnabled { get; set; }

        /// <summary>
        /// Gets or sets WhopaysEnabled.
        /// </summary>
        [JsonProperty("whopays_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? WhopaysEnabled { get; set; }

        /// <summary>
        /// Gets or sets WhopaysDefaultPayer.
        /// </summary>
        [JsonProperty("whopays_default_payer", NullValueHandling = NullValueHandling.Ignore)]
        public string WhopaysDefaultPayer { get; set; }

        /// <summary>
        /// Gets or sets AllocationSettings.
        /// </summary>
        [JsonProperty("allocation_settings", NullValueHandling = NullValueHandling.Ignore)]
        public Models.AllocationSettings AllocationSettings { get; set; }

        /// <summary>
        /// Gets or sets DefaultPaymentCollectionMethod.
        /// </summary>
        [JsonProperty("default_payment_collection_method", NullValueHandling = NullValueHandling.Ignore)]
        public string DefaultPaymentCollectionMethod { get; set; }

        /// <summary>
        /// Gets or sets OrganizationAddress.
        /// </summary>
        [JsonProperty("organization_address", NullValueHandling = NullValueHandling.Ignore)]
        public Models.OrganizationAddress OrganizationAddress { get; set; }

        /// <summary>
        /// Gets or sets TaxConfiguration.
        /// </summary>
        [JsonProperty("tax_configuration", NullValueHandling = NullValueHandling.Ignore)]
        public Models.TaxConfiguration TaxConfiguration { get; set; }

        /// <summary>
        /// Gets or sets NetTerms.
        /// </summary>
        [JsonProperty("net_terms", NullValueHandling = NullValueHandling.Ignore)]
        public Models.NetTerms NetTerms { get; set; }

        /// <summary>
        /// Whether the site has the multi-frequency billing feature enabled. Only present when relationship invoicing is active.
        /// </summary>
        [JsonProperty("multi_frequency_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? MultiFrequencyEnabled { get; set; }

        /// <summary>
        /// Whether the auto-renewals feature is enabled for this site.
        /// </summary>
        [JsonProperty("auto_renewals_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? AutoRenewalsEnabled { get; set; }

        /// <summary>
        /// Indicates whether the site has list vs sales pricing enabled.
        /// </summary>
        [JsonProperty("list_pricing_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ListPricingEnabled { get; set; }

        /// <summary>
        /// Indicates whether the site allows subscriptions without a plan.
        /// </summary>
        [JsonProperty("planless_subscriptions_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? PlanlessSubscriptionsEnabled { get; set; }

        /// <summary>
        /// Whether the Billing Portal is enabled for this site.
        /// </summary>
        [JsonProperty("portal_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? PortalEnabled { get; set; }

        /// <summary>
        /// Gets or sets Test.
        /// </summary>
        [JsonProperty("test", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Test { get; set; }

        /// <summary>
        /// Whether Entitlements is enabled for this site.
        /// </summary>
        [JsonProperty("entitlements_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? EntitlementsEnabled { get; set; }

        /// <summary>
        /// Whether Wallets is enabled for this site.
        /// </summary>
        [JsonProperty("wallets_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? WalletsEnabled { get; set; }

        /// <summary>
        /// Payment types accepted by this site, such as `credit_card` or `bank_account`. The array is empty if no supported payment type is available.
        /// </summary>
        [JsonProperty("accepted_payment_types", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> AcceptedPaymentTypes { get; set; }

        /// <inheritdoc/>
        public override string ToString()
        {
            var toStringOutput = new List<string>();
            this.ToString(toStringOutput);
            return $"Site : ({string.Join(", ", toStringOutput)})";
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;

            return obj is Site other &&
                (this.Id == null && other.Id == null ||
                 this.Id?.Equals(other.Id) == true) &&
                (this.Name == null && other.Name == null ||
                 this.Name?.Equals(other.Name) == true) &&
                (this.Subdomain == null && other.Subdomain == null ||
                 this.Subdomain?.Equals(other.Subdomain) == true) &&
                (this.Currency == null && other.Currency == null ||
                 this.Currency?.Equals(other.Currency) == true) &&
                (this.SellerId == null && other.SellerId == null ||
                 this.SellerId?.Equals(other.SellerId) == true) &&
                (this.NonPrimaryCurrencies == null && other.NonPrimaryCurrencies == null ||
                 this.NonPrimaryCurrencies?.Equals(other.NonPrimaryCurrencies) == true) &&
                (this.RelationshipInvoicingEnabled == null && other.RelationshipInvoicingEnabled == null ||
                 this.RelationshipInvoicingEnabled?.Equals(other.RelationshipInvoicingEnabled) == true) &&
                (this.ScheduleSubscriptionCancellationEnabled == null && other.ScheduleSubscriptionCancellationEnabled == null ||
                 this.ScheduleSubscriptionCancellationEnabled?.Equals(other.ScheduleSubscriptionCancellationEnabled) == true) &&
                (this.CustomerHierarchyEnabled == null && other.CustomerHierarchyEnabled == null ||
                 this.CustomerHierarchyEnabled?.Equals(other.CustomerHierarchyEnabled) == true) &&
                (this.WhopaysEnabled == null && other.WhopaysEnabled == null ||
                 this.WhopaysEnabled?.Equals(other.WhopaysEnabled) == true) &&
                (this.WhopaysDefaultPayer == null && other.WhopaysDefaultPayer == null ||
                 this.WhopaysDefaultPayer?.Equals(other.WhopaysDefaultPayer) == true) &&
                (this.AllocationSettings == null && other.AllocationSettings == null ||
                 this.AllocationSettings?.Equals(other.AllocationSettings) == true) &&
                (this.DefaultPaymentCollectionMethod == null && other.DefaultPaymentCollectionMethod == null ||
                 this.DefaultPaymentCollectionMethod?.Equals(other.DefaultPaymentCollectionMethod) == true) &&
                (this.OrganizationAddress == null && other.OrganizationAddress == null ||
                 this.OrganizationAddress?.Equals(other.OrganizationAddress) == true) &&
                (this.TaxConfiguration == null && other.TaxConfiguration == null ||
                 this.TaxConfiguration?.Equals(other.TaxConfiguration) == true) &&
                (this.NetTerms == null && other.NetTerms == null ||
                 this.NetTerms?.Equals(other.NetTerms) == true) &&
                (this.MultiFrequencyEnabled == null && other.MultiFrequencyEnabled == null ||
                 this.MultiFrequencyEnabled?.Equals(other.MultiFrequencyEnabled) == true) &&
                (this.AutoRenewalsEnabled == null && other.AutoRenewalsEnabled == null ||
                 this.AutoRenewalsEnabled?.Equals(other.AutoRenewalsEnabled) == true) &&
                (this.ListPricingEnabled == null && other.ListPricingEnabled == null ||
                 this.ListPricingEnabled?.Equals(other.ListPricingEnabled) == true) &&
                (this.PlanlessSubscriptionsEnabled == null && other.PlanlessSubscriptionsEnabled == null ||
                 this.PlanlessSubscriptionsEnabled?.Equals(other.PlanlessSubscriptionsEnabled) == true) &&
                (this.PortalEnabled == null && other.PortalEnabled == null ||
                 this.PortalEnabled?.Equals(other.PortalEnabled) == true) &&
                (this.Test == null && other.Test == null ||
                 this.Test?.Equals(other.Test) == true) &&
                (this.EntitlementsEnabled == null && other.EntitlementsEnabled == null ||
                 this.EntitlementsEnabled?.Equals(other.EntitlementsEnabled) == true) &&
                (this.WalletsEnabled == null && other.WalletsEnabled == null ||
                 this.WalletsEnabled?.Equals(other.WalletsEnabled) == true) &&
                (this.AcceptedPaymentTypes == null && other.AcceptedPaymentTypes == null ||
                 this.AcceptedPaymentTypes?.Equals(other.AcceptedPaymentTypes) == true) &&
                base.Equals(obj);
        }

        /// <summary>
        /// ToString overload.
        /// </summary>
        /// <param name="toStringOutput">List of strings.</param>
        protected new void ToString(List<string> toStringOutput)
        {
            toStringOutput.Add($"Id = {(this.Id == null ? "null" : this.Id.ToString())}");
            toStringOutput.Add($"Name = {this.Name ?? "null"}");
            toStringOutput.Add($"Subdomain = {this.Subdomain ?? "null"}");
            toStringOutput.Add($"Currency = {this.Currency ?? "null"}");
            toStringOutput.Add($"SellerId = {(this.SellerId == null ? "null" : this.SellerId.ToString())}");
            toStringOutput.Add($"NonPrimaryCurrencies = {(this.NonPrimaryCurrencies == null ? "null" : $"[{string.Join(", ", this.NonPrimaryCurrencies)} ]")}");
            toStringOutput.Add($"RelationshipInvoicingEnabled = {(this.RelationshipInvoicingEnabled == null ? "null" : this.RelationshipInvoicingEnabled.ToString())}");
            toStringOutput.Add($"ScheduleSubscriptionCancellationEnabled = {(this.ScheduleSubscriptionCancellationEnabled == null ? "null" : this.ScheduleSubscriptionCancellationEnabled.ToString())}");
            toStringOutput.Add($"CustomerHierarchyEnabled = {(this.CustomerHierarchyEnabled == null ? "null" : this.CustomerHierarchyEnabled.ToString())}");
            toStringOutput.Add($"WhopaysEnabled = {(this.WhopaysEnabled == null ? "null" : this.WhopaysEnabled.ToString())}");
            toStringOutput.Add($"WhopaysDefaultPayer = {this.WhopaysDefaultPayer ?? "null"}");
            toStringOutput.Add($"AllocationSettings = {(this.AllocationSettings == null ? "null" : this.AllocationSettings.ToString())}");
            toStringOutput.Add($"DefaultPaymentCollectionMethod = {this.DefaultPaymentCollectionMethod ?? "null"}");
            toStringOutput.Add($"OrganizationAddress = {(this.OrganizationAddress == null ? "null" : this.OrganizationAddress.ToString())}");
            toStringOutput.Add($"TaxConfiguration = {(this.TaxConfiguration == null ? "null" : this.TaxConfiguration.ToString())}");
            toStringOutput.Add($"NetTerms = {(this.NetTerms == null ? "null" : this.NetTerms.ToString())}");
            toStringOutput.Add($"MultiFrequencyEnabled = {(this.MultiFrequencyEnabled == null ? "null" : this.MultiFrequencyEnabled.ToString())}");
            toStringOutput.Add($"AutoRenewalsEnabled = {(this.AutoRenewalsEnabled == null ? "null" : this.AutoRenewalsEnabled.ToString())}");
            toStringOutput.Add($"ListPricingEnabled = {(this.ListPricingEnabled == null ? "null" : this.ListPricingEnabled.ToString())}");
            toStringOutput.Add($"PlanlessSubscriptionsEnabled = {(this.PlanlessSubscriptionsEnabled == null ? "null" : this.PlanlessSubscriptionsEnabled.ToString())}");
            toStringOutput.Add($"PortalEnabled = {(this.PortalEnabled == null ? "null" : this.PortalEnabled.ToString())}");
            toStringOutput.Add($"Test = {(this.Test == null ? "null" : this.Test.ToString())}");
            toStringOutput.Add($"EntitlementsEnabled = {(this.EntitlementsEnabled == null ? "null" : this.EntitlementsEnabled.ToString())}");
            toStringOutput.Add($"WalletsEnabled = {(this.WalletsEnabled == null ? "null" : this.WalletsEnabled.ToString())}");
            toStringOutput.Add($"AcceptedPaymentTypes = {(this.AcceptedPaymentTypes == null ? "null" : $"[{string.Join(", ", this.AcceptedPaymentTypes)} ]")}");

            base.ToString(toStringOutput);
        }
    }
}