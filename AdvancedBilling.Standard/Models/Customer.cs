// <copyright file="Customer.cs" company="APIMatic">
// AdvancedBilling.Standard
//
// This file was automatically generated for Maxio by APIMATIC v3.0 ( https://www.apimatic.io ).
// </copyright>
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;

namespace AdvancedBilling.Standard.Models
{
    /// <summary>
    /// Customer.
    /// </summary>
    public class Customer : BaseModel
    {
        private string ccEmails;
        private string organization;
        private string reference;
        private string address;
        private string address2;
        private string city;
        private string state;
        private string stateName;
        private string zip;
        private string country;
        private string countryName;
        private string phone;
        private bool? verified;
        private DateTimeOffset? portalCustomerCreatedAt;
        private DateTimeOffset? portalInviteLastSentAt;
        private DateTimeOffset? portalInviteLastAcceptedAt;
        private string vatNumber;
        private string vatCountry;
        private Models.EntityIdentifierKind? entityIdentifierKind;
        private string entityIdentifierValue;
        private int? parentId;
        private string locale;
        private string defaultSubscriptionGroupUid;
        private string salesforceId;
        private string taxExemptReason;
        private int? defaultAutoRenewalProfileId;
        private string maxioid;
        private int? brandingThemeId;
        private string electronicAddressKind;
        private string electronicAddressValue;
        private string autopayEnrollment;
        private Dictionary<string, bool> shouldSerialize = new Dictionary<string, bool>
        {
            { "cc_emails", false },
            { "organization", false },
            { "reference", false },
            { "address", false },
            { "address_2", false },
            { "city", false },
            { "state", false },
            { "state_name", false },
            { "zip", false },
            { "country", false },
            { "country_name", false },
            { "phone", false },
            { "verified", false },
            { "portal_customer_created_at", false },
            { "portal_invite_last_sent_at", false },
            { "portal_invite_last_accepted_at", false },
            { "vat_number", false },
            { "vat_country", false },
            { "entity_identifier_kind", false },
            { "entity_identifier_value", false },
            { "parent_id", false },
            { "locale", false },
            { "default_subscription_group_uid", false },
            { "salesforce_id", false },
            { "tax_exempt_reason", false },
            { "default_auto_renewal_profile_id", false },
            { "maxioid", false },
            { "branding_theme_id", false },
            { "electronic_address_kind", false },
            { "electronic_address_value", false },
            { "autopay_enrollment", false },
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="Customer"/> class.
        /// </summary>
        public Customer()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Customer"/> class.
        /// </summary>
        /// <param name="firstName">first_name.</param>
        /// <param name="lastName">last_name.</param>
        /// <param name="email">email.</param>
        /// <param name="ccEmails">cc_emails.</param>
        /// <param name="organization">organization.</param>
        /// <param name="reference">reference.</param>
        /// <param name="id">id.</param>
        /// <param name="createdAt">created_at.</param>
        /// <param name="updatedAt">updated_at.</param>
        /// <param name="address">address.</param>
        /// <param name="address2">address_2.</param>
        /// <param name="city">city.</param>
        /// <param name="state">state.</param>
        /// <param name="stateName">state_name.</param>
        /// <param name="zip">zip.</param>
        /// <param name="country">country.</param>
        /// <param name="countryName">country_name.</param>
        /// <param name="phone">phone.</param>
        /// <param name="verified">verified.</param>
        /// <param name="portalCustomerCreatedAt">portal_customer_created_at.</param>
        /// <param name="portalInviteLastSentAt">portal_invite_last_sent_at.</param>
        /// <param name="portalInviteLastAcceptedAt">portal_invite_last_accepted_at.</param>
        /// <param name="taxExempt">tax_exempt.</param>
        /// <param name="surcharging">surcharging.</param>
        /// <param name="vatNumber">vat_number.</param>
        /// <param name="vatCountry">vat_country.</param>
        /// <param name="entityIdentifierKind">entity_identifier_kind.</param>
        /// <param name="entityIdentifierValue">entity_identifier_value.</param>
        /// <param name="parentId">parent_id.</param>
        /// <param name="locale">locale.</param>
        /// <param name="defaultSubscriptionGroupUid">default_subscription_group_uid.</param>
        /// <param name="salesforceId">salesforce_id.</param>
        /// <param name="taxExemptReason">tax_exempt_reason.</param>
        /// <param name="defaultAutoRenewalProfileId">default_auto_renewal_profile_id.</param>
        /// <param name="maxioid">maxioid.</param>
        /// <param name="brandingThemeId">branding_theme_id.</param>
        /// <param name="electronicAddressKind">electronic_address_kind.</param>
        /// <param name="electronicAddressValue">electronic_address_value.</param>
        /// <param name="autopayEnrollment">autopay_enrollment.</param>
        public Customer(
            string firstName = null,
            string lastName = null,
            string email = null,
            string ccEmails = null,
            string organization = null,
            string reference = null,
            int? id = null,
            DateTimeOffset? createdAt = null,
            DateTimeOffset? updatedAt = null,
            string address = null,
            string address2 = null,
            string city = null,
            string state = null,
            string stateName = null,
            string zip = null,
            string country = null,
            string countryName = null,
            string phone = null,
            bool? verified = null,
            DateTimeOffset? portalCustomerCreatedAt = null,
            DateTimeOffset? portalInviteLastSentAt = null,
            DateTimeOffset? portalInviteLastAcceptedAt = null,
            bool? taxExempt = null,
            bool? surcharging = null,
            string vatNumber = null,
            string vatCountry = null,
            Models.EntityIdentifierKind? entityIdentifierKind = null,
            string entityIdentifierValue = null,
            int? parentId = null,
            string locale = null,
            string defaultSubscriptionGroupUid = null,
            string salesforceId = null,
            string taxExemptReason = null,
            int? defaultAutoRenewalProfileId = null,
            string maxioid = null,
            int? brandingThemeId = null,
            string electronicAddressKind = null,
            string electronicAddressValue = null,
            string autopayEnrollment = null)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;

            if (ccEmails != null)
            {
                this.CcEmails = ccEmails;
            }

            if (organization != null)
            {
                this.Organization = organization;
            }

            if (reference != null)
            {
                this.Reference = reference;
            }
            this.Id = id;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;

            if (address != null)
            {
                this.Address = address;
            }

            if (address2 != null)
            {
                this.Address2 = address2;
            }

            if (city != null)
            {
                this.City = city;
            }

            if (state != null)
            {
                this.State = state;
            }

            if (stateName != null)
            {
                this.StateName = stateName;
            }

            if (zip != null)
            {
                this.Zip = zip;
            }

            if (country != null)
            {
                this.Country = country;
            }

            if (countryName != null)
            {
                this.CountryName = countryName;
            }

            if (phone != null)
            {
                this.Phone = phone;
            }

            if (verified != null)
            {
                this.Verified = verified;
            }

            if (portalCustomerCreatedAt != null)
            {
                this.PortalCustomerCreatedAt = portalCustomerCreatedAt;
            }

            if (portalInviteLastSentAt != null)
            {
                this.PortalInviteLastSentAt = portalInviteLastSentAt;
            }

            if (portalInviteLastAcceptedAt != null)
            {
                this.PortalInviteLastAcceptedAt = portalInviteLastAcceptedAt;
            }
            this.TaxExempt = taxExempt;
            this.Surcharging = surcharging;

            if (vatNumber != null)
            {
                this.VatNumber = vatNumber;
            }

            if (vatCountry != null)
            {
                this.VatCountry = vatCountry;
            }

            if (entityIdentifierKind != null)
            {
                this.EntityIdentifierKind = entityIdentifierKind;
            }

            if (entityIdentifierValue != null)
            {
                this.EntityIdentifierValue = entityIdentifierValue;
            }

            if (parentId != null)
            {
                this.ParentId = parentId;
            }

            if (locale != null)
            {
                this.Locale = locale;
            }

            if (defaultSubscriptionGroupUid != null)
            {
                this.DefaultSubscriptionGroupUid = defaultSubscriptionGroupUid;
            }

            if (salesforceId != null)
            {
                this.SalesforceId = salesforceId;
            }

            if (taxExemptReason != null)
            {
                this.TaxExemptReason = taxExemptReason;
            }

            if (defaultAutoRenewalProfileId != null)
            {
                this.DefaultAutoRenewalProfileId = defaultAutoRenewalProfileId;
            }

            if (maxioid != null)
            {
                this.Maxioid = maxioid;
            }

            if (brandingThemeId != null)
            {
                this.BrandingThemeId = brandingThemeId;
            }

            if (electronicAddressKind != null)
            {
                this.ElectronicAddressKind = electronicAddressKind;
            }

            if (electronicAddressValue != null)
            {
                this.ElectronicAddressValue = electronicAddressValue;
            }

            if (autopayEnrollment != null)
            {
                this.AutopayEnrollment = autopayEnrollment;
            }
        }

        /// <summary>
        /// The first name of the customer
        /// </summary>
        [JsonProperty("first_name", NullValueHandling = NullValueHandling.Ignore)]
        public string FirstName { get; set; }

        /// <summary>
        /// The last name of the customer
        /// </summary>
        [JsonProperty("last_name", NullValueHandling = NullValueHandling.Ignore)]
        public string LastName { get; set; }

        /// <summary>
        /// The email address of the customer
        /// </summary>
        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        /// <summary>
        /// “A comma-separated list of emails that should be cc’d on all customer communications (e.g., “joe@example.com, sue@example.com”)”
        /// </summary>
        [JsonProperty("cc_emails")]
        public string CcEmails
        {
            get
            {
                return this.ccEmails;
            }

            set
            {
                this.shouldSerialize["cc_emails"] = true;
                this.ccEmails = value;
            }
        }

        /// <summary>
        /// The organization of the customer. If no value, `null` or empty string is provided, `organization` will be populated with the customer's first and last name, separated with a space.
        /// </summary>
        [JsonProperty("organization")]
        public string Organization
        {
            get
            {
                return this.organization;
            }

            set
            {
                this.shouldSerialize["organization"] = true;
                this.organization = value;
            }
        }

        /// <summary>
        /// The unique identifier used within your own application for this customer
        /// </summary>
        [JsonProperty("reference")]
        public string Reference
        {
            get
            {
                return this.reference;
            }

            set
            {
                this.shouldSerialize["reference"] = true;
                this.reference = value;
            }
        }

        /// <summary>
        /// The customer ID in Chargify
        /// </summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public int? Id { get; set; }

        /// <summary>
        /// The timestamp in which the customer object was created in Chargify
        /// </summary>
        [JsonConverter(typeof(IsoDateTimeConverter))]
        [JsonProperty("created_at", NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? CreatedAt { get; set; }

        /// <summary>
        /// The timestamp in which the customer object was last edited
        /// </summary>
        [JsonConverter(typeof(IsoDateTimeConverter))]
        [JsonProperty("updated_at", NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? UpdatedAt { get; set; }

        /// <summary>
        /// The customer’s shipping street address (e.g., “123 Main St.”)
        /// </summary>
        [JsonProperty("address")]
        public string Address
        {
            get
            {
                return this.address;
            }

            set
            {
                this.shouldSerialize["address"] = true;
                this.address = value;
            }
        }

        /// <summary>
        /// Second line of the customer’s shipping address e.g., “Apt. 100”
        /// </summary>
        [JsonProperty("address_2")]
        public string Address2
        {
            get
            {
                return this.address2;
            }

            set
            {
                this.shouldSerialize["address_2"] = true;
                this.address2 = value;
            }
        }

        /// <summary>
        /// The customer’s shipping address city (e.g., “Boston”)
        /// </summary>
        [JsonProperty("city")]
        public string City
        {
            get
            {
                return this.city;
            }

            set
            {
                this.shouldSerialize["city"] = true;
                this.city = value;
            }
        }

        /// <summary>
        /// The customer’s shipping address state (e.g., “MA”)
        /// </summary>
        [JsonProperty("state")]
        public string State
        {
            get
            {
                return this.state;
            }

            set
            {
                this.shouldSerialize["state"] = true;
                this.state = value;
            }
        }

        /// <summary>
        /// The customer's full name of state
        /// </summary>
        [JsonProperty("state_name")]
        public string StateName
        {
            get
            {
                return this.stateName;
            }

            set
            {
                this.shouldSerialize["state_name"] = true;
                this.stateName = value;
            }
        }

        /// <summary>
        /// The customer’s shipping address zip code (e.g., “12345”)
        /// </summary>
        [JsonProperty("zip")]
        public string Zip
        {
            get
            {
                return this.zip;
            }

            set
            {
                this.shouldSerialize["zip"] = true;
                this.zip = value;
            }
        }

        /// <summary>
        /// The customer shipping address country
        /// </summary>
        [JsonProperty("country")]
        public string Country
        {
            get
            {
                return this.country;
            }

            set
            {
                this.shouldSerialize["country"] = true;
                this.country = value;
            }
        }

        /// <summary>
        /// The customer's full name of country
        /// </summary>
        [JsonProperty("country_name")]
        public string CountryName
        {
            get
            {
                return this.countryName;
            }

            set
            {
                this.shouldSerialize["country_name"] = true;
                this.countryName = value;
            }
        }

        /// <summary>
        /// The phone number of the customer
        /// </summary>
        [JsonProperty("phone")]
        public string Phone
        {
            get
            {
                return this.phone;
            }

            set
            {
                this.shouldSerialize["phone"] = true;
                this.phone = value;
            }
        }

        /// <summary>
        /// Is the customer verified to use ACH as a payment method.
        /// </summary>
        [JsonProperty("verified")]
        public bool? Verified
        {
            get
            {
                return this.verified;
            }

            set
            {
                this.shouldSerialize["verified"] = true;
                this.verified = value;
            }
        }

        /// <summary>
        /// The timestamp of when the Billing Portal entry was created at for the customer
        /// </summary>
        [JsonConverter(typeof(IsoDateTimeConverter))]
        [JsonProperty("portal_customer_created_at")]
        public DateTimeOffset? PortalCustomerCreatedAt
        {
            get
            {
                return this.portalCustomerCreatedAt;
            }

            set
            {
                this.shouldSerialize["portal_customer_created_at"] = true;
                this.portalCustomerCreatedAt = value;
            }
        }

        /// <summary>
        /// The timestamp of when the Billing Portal invite was last sent at
        /// </summary>
        [JsonConverter(typeof(IsoDateTimeConverter))]
        [JsonProperty("portal_invite_last_sent_at")]
        public DateTimeOffset? PortalInviteLastSentAt
        {
            get
            {
                return this.portalInviteLastSentAt;
            }

            set
            {
                this.shouldSerialize["portal_invite_last_sent_at"] = true;
                this.portalInviteLastSentAt = value;
            }
        }

        /// <summary>
        /// The timestamp of when the Billing Portal invite was last accepted
        /// </summary>
        [JsonConverter(typeof(IsoDateTimeConverter))]
        [JsonProperty("portal_invite_last_accepted_at")]
        public DateTimeOffset? PortalInviteLastAcceptedAt
        {
            get
            {
                return this.portalInviteLastAcceptedAt;
            }

            set
            {
                this.shouldSerialize["portal_invite_last_accepted_at"] = true;
                this.portalInviteLastAcceptedAt = value;
            }
        }

        /// <summary>
        /// The tax exempt status for the customer. Acceptable values are true or 1 for true and false or 0 for false.
        /// </summary>
        [JsonProperty("tax_exempt", NullValueHandling = NullValueHandling.Ignore)]
        public bool? TaxExempt { get; set; }

        /// <summary>
        /// Whether surcharging is enabled for the customer. Only included on sites where surcharging control is enabled.
        /// </summary>
        [JsonProperty("surcharging", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Surcharging { get; set; }

        /// <summary>
        /// The VAT business identification number for the customer. This number is used to determine VAT tax opt out rules. It is not validated when added or updated on a customer record. Instead, it is validated via VIES before calculating taxes. Only valid business identification numbers will allow for VAT opt out. When the customer holds an entity identifier, this field returns that identifier's value, whatever its kind.
        /// </summary>
        [JsonProperty("vat_number")]
        public string VatNumber
        {
            get
            {
                return this.vatNumber;
            }

            set
            {
                this.shouldSerialize["vat_number"] = true;
                this.vatNumber = value;
            }
        }

        /// <summary>
        /// The two-letter ISO 3166-1 country code that qualifies the customer's VAT number. Set to `null` when an identifier is stored through `entity_identifier_kind` for a kind that is not tied to a VAT country, meaning `company_reg`, `gln`, `duns`, or `lei`.
        /// </summary>
        [JsonProperty("vat_country")]
        public string VatCountry
        {
            get
            {
                return this.vatCountry;
            }

            set
            {
                this.shouldSerialize["vat_country"] = true;
                this.vatCountry = value;
            }
        }

        /// <summary>
        /// The kind of tax or business identifier held by the customer. Returned as `null` when the customer has no entity identifier, including a legacy customer whose `vat_number` predates entity identifiers.
        /// </summary>
        [JsonProperty("entity_identifier_kind")]
        public Models.EntityIdentifierKind? EntityIdentifierKind
        {
            get
            {
                return this.entityIdentifierKind;
            }

            set
            {
                this.shouldSerialize["entity_identifier_kind"] = true;
                this.entityIdentifierKind = value;
            }
        }

        /// <summary>
        /// The value of the customer's tax or business identifier. Returned as `null` when the customer has no entity identifier.
        /// </summary>
        [JsonProperty("entity_identifier_value")]
        public string EntityIdentifierValue
        {
            get
            {
                return this.entityIdentifierValue;
            }

            set
            {
                this.shouldSerialize["entity_identifier_value"] = true;
                this.entityIdentifierValue = value;
            }
        }

        /// <summary>
        /// The parent ID in Chargify if applicable. Parent is another Customer object.
        /// </summary>
        [JsonProperty("parent_id")]
        public int? ParentId
        {
            get
            {
                return this.parentId;
            }

            set
            {
                this.shouldSerialize["parent_id"] = true;
                this.parentId = value;
            }
        }

        /// <summary>
        /// The locale for the customer to identify language-region
        /// </summary>
        [JsonProperty("locale")]
        public string Locale
        {
            get
            {
                return this.locale;
            }

            set
            {
                this.shouldSerialize["locale"] = true;
                this.locale = value;
            }
        }

        /// <summary>
        /// Gets or sets DefaultSubscriptionGroupUid.
        /// </summary>
        [JsonProperty("default_subscription_group_uid")]
        public string DefaultSubscriptionGroupUid
        {
            get
            {
                return this.defaultSubscriptionGroupUid;
            }

            set
            {
                this.shouldSerialize["default_subscription_group_uid"] = true;
                this.defaultSubscriptionGroupUid = value;
            }
        }

        /// <summary>
        /// The Salesforce ID for the customer
        /// </summary>
        [JsonProperty("salesforce_id")]
        public string SalesforceId
        {
            get
            {
                return this.salesforceId;
            }

            set
            {
                this.shouldSerialize["salesforce_id"] = true;
                this.salesforceId = value;
            }
        }

        /// <summary>
        /// The Tax Exemption Reason Code for the customer
        /// </summary>
        [JsonProperty("tax_exempt_reason")]
        public string TaxExemptReason
        {
            get
            {
                return this.taxExemptReason;
            }

            set
            {
                this.shouldSerialize["tax_exempt_reason"] = true;
                this.taxExemptReason = value;
            }
        }

        /// <summary>
        /// The default auto-renewal profile ID for the customer
        /// </summary>
        [JsonProperty("default_auto_renewal_profile_id")]
        public int? DefaultAutoRenewalProfileId
        {
            get
            {
                return this.defaultAutoRenewalProfileId;
            }

            set
            {
                this.shouldSerialize["default_auto_renewal_profile_id"] = true;
                this.defaultAutoRenewalProfileId = value;
            }
        }

        /// <summary>
        /// The Maxio-generated unique identifier for the customer.
        /// </summary>
        [JsonProperty("maxioid")]
        public string Maxioid
        {
            get
            {
                return this.maxioid;
            }

            set
            {
                this.shouldSerialize["maxioid"] = true;
                this.maxioid = value;
            }
        }

        /// <summary>
        /// The ID of the Branding Theme assigned to this customer as the customer's default Branding Theme. This customer-level Branding Theme is used when a subscription does not have its own subscription-level Branding Theme.  Available only when Branding Themes are enabled for the site.
        /// </summary>
        [JsonProperty("branding_theme_id")]
        public int? BrandingThemeId
        {
            get
            {
                return this.brandingThemeId;
            }

            set
            {
                this.shouldSerialize["branding_theme_id"] = true;
                this.brandingThemeId = value;
            }
        }

        /// <summary>
        /// The kind of electronic address held by the customer, such as `ovt_fi` or `addressing_line_fr`. Returned as `null` when the customer has no electronic address.
        /// </summary>
        [JsonProperty("electronic_address_kind")]
        public string ElectronicAddressKind
        {
            get
            {
                return this.electronicAddressKind;
            }

            set
            {
                this.shouldSerialize["electronic_address_kind"] = true;
                this.electronicAddressKind = value;
            }
        }

        /// <summary>
        /// The customer's electronic address identifier value. Returned as `null` when the customer has no electronic address.
        /// </summary>
        [JsonProperty("electronic_address_value")]
        public string ElectronicAddressValue
        {
            get
            {
                return this.electronicAddressValue;
            }

            set
            {
                this.shouldSerialize["electronic_address_value"] = true;
                this.electronicAddressValue = value;
            }
        }

        /// <summary>
        /// The customer's autopay enrollment mode: `disabled`, `manual_enroll`, or `auto_enroll`. Returned as `null` when no mode is set. This field is omitted on sites without invoice-centric billing.
        /// </summary>
        [JsonProperty("autopay_enrollment")]
        public string AutopayEnrollment
        {
            get
            {
                return this.autopayEnrollment;
            }

            set
            {
                this.shouldSerialize["autopay_enrollment"] = true;
                this.autopayEnrollment = value;
            }
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            var toStringOutput = new List<string>();
            this.ToString(toStringOutput);
            return $"Customer : ({string.Join(", ", toStringOutput)})";
        }

        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetCcEmails()
        {
            this.shouldSerialize["cc_emails"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetOrganization()
        {
            this.shouldSerialize["organization"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetReference()
        {
            this.shouldSerialize["reference"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetAddress()
        {
            this.shouldSerialize["address"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetAddress2()
        {
            this.shouldSerialize["address_2"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetCity()
        {
            this.shouldSerialize["city"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetState()
        {
            this.shouldSerialize["state"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetStateName()
        {
            this.shouldSerialize["state_name"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetZip()
        {
            this.shouldSerialize["zip"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetCountry()
        {
            this.shouldSerialize["country"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetCountryName()
        {
            this.shouldSerialize["country_name"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetPhone()
        {
            this.shouldSerialize["phone"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetVerified()
        {
            this.shouldSerialize["verified"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetPortalCustomerCreatedAt()
        {
            this.shouldSerialize["portal_customer_created_at"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetPortalInviteLastSentAt()
        {
            this.shouldSerialize["portal_invite_last_sent_at"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetPortalInviteLastAcceptedAt()
        {
            this.shouldSerialize["portal_invite_last_accepted_at"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetVatNumber()
        {
            this.shouldSerialize["vat_number"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetVatCountry()
        {
            this.shouldSerialize["vat_country"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetEntityIdentifierKind()
        {
            this.shouldSerialize["entity_identifier_kind"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetEntityIdentifierValue()
        {
            this.shouldSerialize["entity_identifier_value"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetParentId()
        {
            this.shouldSerialize["parent_id"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetLocale()
        {
            this.shouldSerialize["locale"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetDefaultSubscriptionGroupUid()
        {
            this.shouldSerialize["default_subscription_group_uid"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetSalesforceId()
        {
            this.shouldSerialize["salesforce_id"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetTaxExemptReason()
        {
            this.shouldSerialize["tax_exempt_reason"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetDefaultAutoRenewalProfileId()
        {
            this.shouldSerialize["default_auto_renewal_profile_id"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetMaxioid()
        {
            this.shouldSerialize["maxioid"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetBrandingThemeId()
        {
            this.shouldSerialize["branding_theme_id"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetElectronicAddressKind()
        {
            this.shouldSerialize["electronic_address_kind"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetElectronicAddressValue()
        {
            this.shouldSerialize["electronic_address_value"] = false;
        }
        /// <summary>
        /// Marks the field to not be serialized.
        /// </summary>
        public void UnsetAutopayEnrollment()
        {
            this.shouldSerialize["autopay_enrollment"] = false;
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeCcEmails()
        {
            return this.shouldSerialize["cc_emails"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeOrganization()
        {
            return this.shouldSerialize["organization"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeReference()
        {
            return this.shouldSerialize["reference"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeAddress()
        {
            return this.shouldSerialize["address"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeAddress2()
        {
            return this.shouldSerialize["address_2"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeCity()
        {
            return this.shouldSerialize["city"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeState()
        {
            return this.shouldSerialize["state"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeStateName()
        {
            return this.shouldSerialize["state_name"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeZip()
        {
            return this.shouldSerialize["zip"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeCountry()
        {
            return this.shouldSerialize["country"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeCountryName()
        {
            return this.shouldSerialize["country_name"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializePhone()
        {
            return this.shouldSerialize["phone"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeVerified()
        {
            return this.shouldSerialize["verified"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializePortalCustomerCreatedAt()
        {
            return this.shouldSerialize["portal_customer_created_at"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializePortalInviteLastSentAt()
        {
            return this.shouldSerialize["portal_invite_last_sent_at"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializePortalInviteLastAcceptedAt()
        {
            return this.shouldSerialize["portal_invite_last_accepted_at"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeVatNumber()
        {
            return this.shouldSerialize["vat_number"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeVatCountry()
        {
            return this.shouldSerialize["vat_country"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeEntityIdentifierKind()
        {
            return this.shouldSerialize["entity_identifier_kind"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeEntityIdentifierValue()
        {
            return this.shouldSerialize["entity_identifier_value"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeParentId()
        {
            return this.shouldSerialize["parent_id"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeLocale()
        {
            return this.shouldSerialize["locale"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeDefaultSubscriptionGroupUid()
        {
            return this.shouldSerialize["default_subscription_group_uid"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeSalesforceId()
        {
            return this.shouldSerialize["salesforce_id"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeTaxExemptReason()
        {
            return this.shouldSerialize["tax_exempt_reason"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeDefaultAutoRenewalProfileId()
        {
            return this.shouldSerialize["default_auto_renewal_profile_id"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeMaxioid()
        {
            return this.shouldSerialize["maxioid"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeBrandingThemeId()
        {
            return this.shouldSerialize["branding_theme_id"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeElectronicAddressKind()
        {
            return this.shouldSerialize["electronic_address_kind"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeElectronicAddressValue()
        {
            return this.shouldSerialize["electronic_address_value"];
        }

        /// <summary>
        /// Checks if the field should be serialized or not.
        /// </summary>
        /// <returns>A boolean weather the field should be serialized or not.</returns>
        public bool ShouldSerializeAutopayEnrollment()
        {
            return this.shouldSerialize["autopay_enrollment"];
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;

            return obj is Customer other &&
                (this.FirstName == null && other.FirstName == null ||
                 this.FirstName?.Equals(other.FirstName) == true) &&
                (this.LastName == null && other.LastName == null ||
                 this.LastName?.Equals(other.LastName) == true) &&
                (this.Email == null && other.Email == null ||
                 this.Email?.Equals(other.Email) == true) &&
                (this.CcEmails == null && other.CcEmails == null ||
                 this.CcEmails?.Equals(other.CcEmails) == true) &&
                (this.Organization == null && other.Organization == null ||
                 this.Organization?.Equals(other.Organization) == true) &&
                (this.Reference == null && other.Reference == null ||
                 this.Reference?.Equals(other.Reference) == true) &&
                (this.Id == null && other.Id == null ||
                 this.Id?.Equals(other.Id) == true) &&
                (this.CreatedAt == null && other.CreatedAt == null ||
                 this.CreatedAt?.Equals(other.CreatedAt) == true) &&
                (this.UpdatedAt == null && other.UpdatedAt == null ||
                 this.UpdatedAt?.Equals(other.UpdatedAt) == true) &&
                (this.Address == null && other.Address == null ||
                 this.Address?.Equals(other.Address) == true) &&
                (this.Address2 == null && other.Address2 == null ||
                 this.Address2?.Equals(other.Address2) == true) &&
                (this.City == null && other.City == null ||
                 this.City?.Equals(other.City) == true) &&
                (this.State == null && other.State == null ||
                 this.State?.Equals(other.State) == true) &&
                (this.StateName == null && other.StateName == null ||
                 this.StateName?.Equals(other.StateName) == true) &&
                (this.Zip == null && other.Zip == null ||
                 this.Zip?.Equals(other.Zip) == true) &&
                (this.Country == null && other.Country == null ||
                 this.Country?.Equals(other.Country) == true) &&
                (this.CountryName == null && other.CountryName == null ||
                 this.CountryName?.Equals(other.CountryName) == true) &&
                (this.Phone == null && other.Phone == null ||
                 this.Phone?.Equals(other.Phone) == true) &&
                (this.Verified == null && other.Verified == null ||
                 this.Verified?.Equals(other.Verified) == true) &&
                (this.PortalCustomerCreatedAt == null && other.PortalCustomerCreatedAt == null ||
                 this.PortalCustomerCreatedAt?.Equals(other.PortalCustomerCreatedAt) == true) &&
                (this.PortalInviteLastSentAt == null && other.PortalInviteLastSentAt == null ||
                 this.PortalInviteLastSentAt?.Equals(other.PortalInviteLastSentAt) == true) &&
                (this.PortalInviteLastAcceptedAt == null && other.PortalInviteLastAcceptedAt == null ||
                 this.PortalInviteLastAcceptedAt?.Equals(other.PortalInviteLastAcceptedAt) == true) &&
                (this.TaxExempt == null && other.TaxExempt == null ||
                 this.TaxExempt?.Equals(other.TaxExempt) == true) &&
                (this.Surcharging == null && other.Surcharging == null ||
                 this.Surcharging?.Equals(other.Surcharging) == true) &&
                (this.VatNumber == null && other.VatNumber == null ||
                 this.VatNumber?.Equals(other.VatNumber) == true) &&
                (this.VatCountry == null && other.VatCountry == null ||
                 this.VatCountry?.Equals(other.VatCountry) == true) &&
                (this.EntityIdentifierKind == null && other.EntityIdentifierKind == null ||
                 this.EntityIdentifierKind?.Equals(other.EntityIdentifierKind) == true) &&
                (this.EntityIdentifierValue == null && other.EntityIdentifierValue == null ||
                 this.EntityIdentifierValue?.Equals(other.EntityIdentifierValue) == true) &&
                (this.ParentId == null && other.ParentId == null ||
                 this.ParentId?.Equals(other.ParentId) == true) &&
                (this.Locale == null && other.Locale == null ||
                 this.Locale?.Equals(other.Locale) == true) &&
                (this.DefaultSubscriptionGroupUid == null && other.DefaultSubscriptionGroupUid == null ||
                 this.DefaultSubscriptionGroupUid?.Equals(other.DefaultSubscriptionGroupUid) == true) &&
                (this.SalesforceId == null && other.SalesforceId == null ||
                 this.SalesforceId?.Equals(other.SalesforceId) == true) &&
                (this.TaxExemptReason == null && other.TaxExemptReason == null ||
                 this.TaxExemptReason?.Equals(other.TaxExemptReason) == true) &&
                (this.DefaultAutoRenewalProfileId == null && other.DefaultAutoRenewalProfileId == null ||
                 this.DefaultAutoRenewalProfileId?.Equals(other.DefaultAutoRenewalProfileId) == true) &&
                (this.Maxioid == null && other.Maxioid == null ||
                 this.Maxioid?.Equals(other.Maxioid) == true) &&
                (this.BrandingThemeId == null && other.BrandingThemeId == null ||
                 this.BrandingThemeId?.Equals(other.BrandingThemeId) == true) &&
                (this.ElectronicAddressKind == null && other.ElectronicAddressKind == null ||
                 this.ElectronicAddressKind?.Equals(other.ElectronicAddressKind) == true) &&
                (this.ElectronicAddressValue == null && other.ElectronicAddressValue == null ||
                 this.ElectronicAddressValue?.Equals(other.ElectronicAddressValue) == true) &&
                (this.AutopayEnrollment == null && other.AutopayEnrollment == null ||
                 this.AutopayEnrollment?.Equals(other.AutopayEnrollment) == true) &&
                base.Equals(obj);
        }

        /// <summary>
        /// ToString overload.
        /// </summary>
        /// <param name="toStringOutput">List of strings.</param>
        protected new void ToString(List<string> toStringOutput)
        {
            toStringOutput.Add($"FirstName = {this.FirstName ?? "null"}");
            toStringOutput.Add($"LastName = {this.LastName ?? "null"}");
            toStringOutput.Add($"Email = {this.Email ?? "null"}");
            toStringOutput.Add($"CcEmails = {this.CcEmails ?? "null"}");
            toStringOutput.Add($"Organization = {this.Organization ?? "null"}");
            toStringOutput.Add($"Reference = {this.Reference ?? "null"}");
            toStringOutput.Add($"Id = {(this.Id == null ? "null" : this.Id.ToString())}");
            toStringOutput.Add($"CreatedAt = {(this.CreatedAt == null ? "null" : this.CreatedAt.ToString())}");
            toStringOutput.Add($"UpdatedAt = {(this.UpdatedAt == null ? "null" : this.UpdatedAt.ToString())}");
            toStringOutput.Add($"Address = {this.Address ?? "null"}");
            toStringOutput.Add($"Address2 = {this.Address2 ?? "null"}");
            toStringOutput.Add($"City = {this.City ?? "null"}");
            toStringOutput.Add($"State = {this.State ?? "null"}");
            toStringOutput.Add($"StateName = {this.StateName ?? "null"}");
            toStringOutput.Add($"Zip = {this.Zip ?? "null"}");
            toStringOutput.Add($"Country = {this.Country ?? "null"}");
            toStringOutput.Add($"CountryName = {this.CountryName ?? "null"}");
            toStringOutput.Add($"Phone = {this.Phone ?? "null"}");
            toStringOutput.Add($"Verified = {(this.Verified == null ? "null" : this.Verified.ToString())}");
            toStringOutput.Add($"PortalCustomerCreatedAt = {(this.PortalCustomerCreatedAt == null ? "null" : this.PortalCustomerCreatedAt.ToString())}");
            toStringOutput.Add($"PortalInviteLastSentAt = {(this.PortalInviteLastSentAt == null ? "null" : this.PortalInviteLastSentAt.ToString())}");
            toStringOutput.Add($"PortalInviteLastAcceptedAt = {(this.PortalInviteLastAcceptedAt == null ? "null" : this.PortalInviteLastAcceptedAt.ToString())}");
            toStringOutput.Add($"TaxExempt = {(this.TaxExempt == null ? "null" : this.TaxExempt.ToString())}");
            toStringOutput.Add($"Surcharging = {(this.Surcharging == null ? "null" : this.Surcharging.ToString())}");
            toStringOutput.Add($"VatNumber = {this.VatNumber ?? "null"}");
            toStringOutput.Add($"VatCountry = {this.VatCountry ?? "null"}");
            toStringOutput.Add($"EntityIdentifierKind = {(this.EntityIdentifierKind == null ? "null" : this.EntityIdentifierKind.ToString())}");
            toStringOutput.Add($"EntityIdentifierValue = {this.EntityIdentifierValue ?? "null"}");
            toStringOutput.Add($"ParentId = {(this.ParentId == null ? "null" : this.ParentId.ToString())}");
            toStringOutput.Add($"Locale = {this.Locale ?? "null"}");
            toStringOutput.Add($"DefaultSubscriptionGroupUid = {this.DefaultSubscriptionGroupUid ?? "null"}");
            toStringOutput.Add($"SalesforceId = {this.SalesforceId ?? "null"}");
            toStringOutput.Add($"TaxExemptReason = {this.TaxExemptReason ?? "null"}");
            toStringOutput.Add($"DefaultAutoRenewalProfileId = {(this.DefaultAutoRenewalProfileId == null ? "null" : this.DefaultAutoRenewalProfileId.ToString())}");
            toStringOutput.Add($"Maxioid = {this.Maxioid ?? "null"}");
            toStringOutput.Add($"BrandingThemeId = {(this.BrandingThemeId == null ? "null" : this.BrandingThemeId.ToString())}");
            toStringOutput.Add($"ElectronicAddressKind = {this.ElectronicAddressKind ?? "null"}");
            toStringOutput.Add($"ElectronicAddressValue = {this.ElectronicAddressValue ?? "null"}");
            toStringOutput.Add($"AutopayEnrollment = {this.AutopayEnrollment ?? "null"}");

            base.ToString(toStringOutput);
        }
    }
}