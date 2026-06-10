using LTN.CS.OpcUa.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.OpcUa.Models
{
    public class OpcNodeDescription
    {
        /// <summary>
        /// Gets or sets the node id.
        /// </summary>
        public string NodeId { get; set; }

        /// <summary>
        /// Gets or sets the display name of the node.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets opc value type.
        /// </summary>
        public string DataType { get; set; }

        /// <summary>
        /// Gets or sets the access level of the node.
        /// 1=CurrentRead, 2=CurrentWrite, 3=CurrentReadOrWrite.
        /// </summary>
        public AccessLevel AccessLevel { get; set; }

        /// <summary>
        /// Gets or sets the node type.
        /// </summary>
        public NodeType NodeType { get; set; }

        /// <summary>
        /// Gets or sets the value indicating whether it is a virtual child node for the parent array node.
        /// </summary>
        public bool IsVirtual { get; set; }

        /// <summary>
        /// Gets or sets the OPC nodes.
        /// </summary>
        public virtual List<OpcNodeDescription> OpcNodeDescriptions { get; set; } = new List<OpcNodeDescription>();
    }
}
