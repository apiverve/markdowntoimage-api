using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.MarkdowntoImage
{
    /// <summary>
    /// Query options for the Markdown to Image API
    /// </summary>
    public class MarkdowntoImageQueryOptions
    {
        /// <summary>
        /// Markdown text to convert
        /// </summary>
        [JsonProperty("markdown")]
        public string Markdown { get; set; }

        /// <summary>
        /// Image width in pixels
        /// </summary>
        [JsonProperty("width")]
        public int? Width { get; set; }

        /// <summary>
        /// Image height in pixels
        /// </summary>
        [JsonProperty("height")]
        public int? Height { get; set; }

        /// <summary>
        /// Grow the image to the full height of the rendered markdown instead of cropping at the viewport height, so a long README comes back complete (default: false)
        /// </summary>
        [JsonProperty("fullPage")]
        public bool? FullPage { get; set; }

        /// <summary>
        /// Output image format
        /// </summary>
        [JsonProperty("format")]
        public string Format { get; set; }
    }
}
