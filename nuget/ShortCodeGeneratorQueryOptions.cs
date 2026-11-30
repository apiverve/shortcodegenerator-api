using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.ShortCodeGenerator
{
    /// <summary>
    /// Query options for the Short Code Generator API
    /// </summary>
    public class ShortCodeGeneratorQueryOptions
    {
        /// <summary>
        /// Number of codes to generate. Codes are unique within one response; uniqueness across calls is up to you
        /// </summary>
        [JsonProperty("count")]
        public int? Count { get; set; }

        /// <summary>
        /// Length of each code
        /// </summary>
        [JsonProperty("length")]
        public int? Length { get; set; }

        /// <summary>
        /// Character set. uppercase is A-Z and 0-9; unambiguous is uppercase without 0, O, 1, I or L, for printed vouchers people retype
        /// </summary>
        [JsonProperty("charset")]
        public string Charset { get; set; }
    }
}
