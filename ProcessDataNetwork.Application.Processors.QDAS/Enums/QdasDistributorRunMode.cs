namespace ProcessDataNetwork.Application.Processors.QDAS.Enums
{
    /// <summary>
    /// Defines the operational mode for the QDAS distributor.
    /// </summary>
    public enum QdasDistributorRunMode
    {
        /// <summary>
        /// Test mode — used for validation, debugging, or running simulations without sending data to the actual QDAS system.
        /// </summary>
        Test,

        /// <summary>
        /// CMM mode — instead of generating the DFQ file on the QDAS machine and processing it there,
        /// the DFQ file is retrieved from the QDAS API and written to a configurable CMM export path.
        /// </summary>
        CMM,

        /// <summary>
        /// QDAS mode — the standard production mode in which data is processed
        /// and transferred to the QDAS quality data management system.
        /// </summary>
        QDAS
    }
}
