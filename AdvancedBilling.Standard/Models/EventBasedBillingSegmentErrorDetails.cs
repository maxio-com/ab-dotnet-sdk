// <copyright file="EventBasedBillingSegmentErrorDetails.cs" company="APIMatic">
// AdvancedBilling.Standard
//
// This file was automatically generated for Maxio by APIMATIC v3.0 ( https://www.apimatic.io ).
// </copyright>
using Newtonsoft.Json;
using System.Collections.Generic;

namespace AdvancedBilling.Standard.Models
{
    /// <summary>
    /// EventBasedBillingSegmentErrorDetails.
    /// </summary>
    public class EventBasedBillingSegmentErrorDetails : BaseModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EventBasedBillingSegmentErrorDetails"/> class.
        /// </summary>
        public EventBasedBillingSegmentErrorDetails()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EventBasedBillingSegmentErrorDetails"/> class.
        /// </summary>
        /// <param name="segments">segments.</param>
        /// <param name="pricePoint">price_point.</param>
        public EventBasedBillingSegmentErrorDetails(
            object segments = null,
            List<string> pricePoint = null)
        {
            this.Segments = segments;
            this.PricePoint = pricePoint;
        }

        /// <summary>
        /// The key of the object would be a number (an index in the request array) where the error occurred. In the value object, the key represents the field and the value is an array with error messages. In most cases, this object would contain just one key.
        /// </summary>
        [JsonProperty("segments", NullValueHandling = NullValueHandling.Ignore)]
        public object Segments { get; set; }

        /// <summary>
        /// Gets or sets PricePoint.
        /// </summary>
        [JsonProperty("price_point", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> PricePoint { get; set; }

        /// <inheritdoc/>
        public override string ToString()
        {
            var toStringOutput = new List<string>();
            this.ToString(toStringOutput);
            return $"EventBasedBillingSegmentErrorDetails : ({string.Join(", ", toStringOutput)})";
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;

            return obj is EventBasedBillingSegmentErrorDetails other &&
                (this.Segments == null && other.Segments == null ||
                 this.Segments?.Equals(other.Segments) == true) &&
                (this.PricePoint == null && other.PricePoint == null ||
                 this.PricePoint?.Equals(other.PricePoint) == true) &&
                base.Equals(obj);
        }

        /// <summary>
        /// ToString overload.
        /// </summary>
        /// <param name="toStringOutput">List of strings.</param>
        protected new void ToString(List<string> toStringOutput)
        {
            toStringOutput.Add($"Segments = {(this.Segments == null ? "null" : this.Segments.ToString())}");
            toStringOutput.Add($"PricePoint = {(this.PricePoint == null ? "null" : $"[{string.Join(", ", this.PricePoint)} ]")}");

            base.ToString(toStringOutput);
        }
    }
}