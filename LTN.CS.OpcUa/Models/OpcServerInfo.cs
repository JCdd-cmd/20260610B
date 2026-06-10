using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.OpcUa.Models
{
    public class OpcServerInfo
    {
        /// <summary>
        /// Gets or sets the Url.
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use security.
        /// </summary>
        public bool IsSecurity { get; set; }

        /// <summary>
        /// Gets or sets the OPC nodes.
        /// </summary>
        public virtual List<OpcNodeDescription> OpcNodeDescriptions { get; set; } = new List<OpcNodeDescription>();
    }
}
