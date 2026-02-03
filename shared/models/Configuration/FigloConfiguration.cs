namespace Figlo.Shared.models.Configuration
{
    /// <summary>
    /// Configurations for Figlo applications
    /// </summary>
    public class FigloConfiguration
    {
        /// <summary>
        /// Frontend url
        /// </summary>
        public string FrontendUrl { get; set; }

        /// <summary>
        /// Backend url
        /// </summary>
        public string BackendUrl { get; set; }

        /// <summary>
        /// Backend BFF url
        /// </summary>
        public string BackendBffUrl { get; set; }

        /// <summary>
        /// Syncfusion license key
        /// </summary>
        public string SyncFusionKey { get; set; }
    }
}
