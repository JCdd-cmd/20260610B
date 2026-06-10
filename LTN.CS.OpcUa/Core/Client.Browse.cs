using System;
using System.Collections.Generic;
using System.Linq;
using LTN.CS.OpcUa.Enum;
using LTN.CS.OpcUa.Models;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaClient;

namespace LTN.CS.OpcUa.Core
{
    partial class Client
    {
        //OpcServerInfo GetOpcServerInfo(DeviceOPCUAResponse request)
        //{
        //    var serverInfo = new OpcServerInfo();
        //    try
        //    {
        //        BrowserSession.SessionName = $"Browser sesson [{serverInfo.Url}] ";
        //        var state = Connect(request.ProjectId, BrowserSession, request.Address, request.IsSecurity, request.UseAuthent, request.Username, request.Password);
        //        if (state == ClientState.Connected)
        //        {
        //            serverInfo.Url = BrowserSession.EndpointDescription.EndpointUrl;
        //            var nodes = GetChildNodes(null, BrowserSession);
        //            var nodeDescriptions = ExportNodeDescription(BrowserSession, nodes, true);
        //            serverInfo.OpcNodeDescriptions.AddRange(nodeDescriptions);
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        LogException(e, "Get opc server info failed");
        //    }

        //    try
        //    {
        //        if (BrowserSession != null)
        //        {
        //            if (BrowserSession.ConnectionStatus != ServerConnectionStatus.Disconnected)
        //            {
        //                BrowserSession.Disconnect();
        //            }
        //            BrowserSession.Dispose();
        //            BrowserSession = null;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        LogException(e, "Dispose browser session failed");
        //    }

        //    return serverInfo;
        //}
        //public List<OpcNodeDescription> GetBrowseList(DeviceOPCUACommand request)
        //{
        //    List<OpcNodeDescription> opcNodeDescription = null;
        //    try
        //    {
        //        BrowserSession.SessionName = $"Browser sesson [{request.Address}] ";
        //        var state = Connect( request.ProjectId, BrowserSession, request.Address, request.IsSecurity, request.UseAuthent, request.Username, request.Password);
        //        if (state == ClientState.Connected)
        //        {
        //            var nodes = GetChildNodes(null, BrowserSession);
        //            opcNodeDescription = ExportChildFolderNodes(BrowserSession, nodes);
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        LogException(e, "Get opc server info failed");
        //    }

        //    try
        //    {
        //        if (BrowserSession != null)
        //        {
        //            if (BrowserSession.ConnectionStatus != ServerConnectionStatus.Disconnected)
        //            {
        //                BrowserSession.Disconnect();
        //            }
        //            BrowserSession.Dispose();
        //            BrowserSession = null;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        LogException(e, "Dispose browser session failed");
        //    }
        //    return opcNodeDescription;
        //}
        //public List<OpcNodeDescription> GetNodeDescription(DeviceOPCUACommand request)
        //{
        //    List<OpcNodeDescription> opcNodeDescription = null;
        //    try
        //    {
        //        BrowserSession.SessionName = $"Browser sesson [{request.Address}] ";
        //        var state = Connect(request.ProjectId, BrowserSession, request.Address, request.IsSecurity, request.UseAuthent, request.Username, request.Password);
        //        if (state == ClientState.Connected)
        //        {
        //            var nodes = GetChildNodesByNodeIs(request.NodeId, BrowserSession);
        //            opcNodeDescription = GetVariableNodeDescription(BrowserSession, nodes);
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        LogException(e, "Get opc server info failed");
        //    }
        //    try
        //    {
        //        if (BrowserSession != null)
        //        {
        //            if (BrowserSession.ConnectionStatus != ServerConnectionStatus.Disconnected)
        //            {
        //                BrowserSession.Disconnect();
        //            }
        //            BrowserSession.Dispose();
        //            BrowserSession = null;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        LogException(e, "Dispose browser session failed");
        //    }
        //    return opcNodeDescription;
        //}
        private List<OpcNodeDescription> GetVariableNodeDescription(Session session, List<ReferenceDescription> nodes)
        {
            List<OpcNodeDescription> opcNodeDescription = new List<OpcNodeDescription>();
            foreach (var node in nodes)
            {
                try
                {
                    if (node.NodeClass == NodeClass.Variable && !node.NodeId.IsAbsolute)
                    {
                        var nodeDescription = new OpcNodeDescription
                        {
                            NodeId = node.NodeId.ToString(),
                            DisplayName = node.DisplayName.ToString(),
                            AccessLevel = AccessLevel.CurrentRead
                        };
                        var valueRank = -1;
                        UInt32[] arrayDimensions = null;

                        nodeDescription.NodeType = NodeType.Variable;
                        try
                        {
                            var nodeId = node.NodeId.ToNodeId(session.NamespaceUris);
                            var nodesToRead = new ReadValueIdCollection();
                            nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.DataType });
                            nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.ValueRank });
                            nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.AccessLevel });
                            nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.ArrayDimensions });
                            var result = session.Read(nodesToRead, 0, TimestampsToReturn.Both, new RequestSettings() { OperationTimeout = 6000 });
                            if (result[0].Value != null)
                            {
                                var builtType = TypeUtils.GetBuiltInType(result[0].WrappedValue.ToNodeId());
                                valueRank = result[1].WrappedValue.ToInt16();
                                nodeDescription.DataType = TypeUtils.GetSystemType(builtType, valueRank).FullName;
                                var accessLevel = result[2].WrappedValue.ToUInt16();
                                nodeDescription.AccessLevel = (AccessLevel)accessLevel;
                                if (valueRank == 1)
                                {
                                    arrayDimensions = result[3].WrappedValue.ToUInt32Array();
                                }
                            }
                        }
                        catch (Exception e)
                        {
                        }
                        if (valueRank == 1 && arrayDimensions != null && arrayDimensions.Length > 0)
                        {
                            // Create virtual child nodes for array node
                            for (int n = 0; n < arrayDimensions[0]; n++)
                            {
                                nodeDescription.OpcNodeDescriptions.Add(new OpcNodeDescription
                                {
                                    AccessLevel = nodeDescription.AccessLevel,
                                    DataType = nodeDescription.DataType?.Replace("[]", string.Empty),
                                    NodeId = nodeDescription.NodeId + $"[{n}]",
                                    DisplayName = nodeDescription.DisplayName + $"[{n}]",
                                    IsVirtual = true,
                                    NodeType = nodeDescription.NodeType
                                });
                            }
                        }
                        opcNodeDescription.Add(nodeDescription);
                    }
                }
                catch (Exception e)
                {
                    LogException(e, "Dispose browser session failed");
                }

            }
            return opcNodeDescription;
        }
        private List<OpcNodeDescription> ExportChildFolderNodes(Session session, List<ReferenceDescription> nodes)
        {
            List<OpcNodeDescription> opcNodeDescription = new List<OpcNodeDescription>();
            foreach (var node in nodes)
            {
                try
                {
                    if (node.TypeDefinition == new NodeId(ObjectTypes.FolderType, node.TypeDefinition.NamespaceIndex))
                    {
                        var nodeDescription = new OpcNodeDescription
                        {
                            NodeId = node.NodeId.ToString(),
                            DisplayName = node.DisplayName.ToString(),
                            AccessLevel = AccessLevel.CurrentRead
                        };
                        nodeDescription.NodeType = NodeType.Folder;

                        var nodes1 = GetChildNodes(node, session);
                        if (nodes1 != null && nodes1.Count > 0)
                        {
                            nodeDescription.OpcNodeDescriptions = ExportChildFolderNodes(session, nodes1);
                        }
                        opcNodeDescription.Add(nodeDescription);
                    }   
                }
                catch (Exception e)
                {
                    LogException(e, "Dispose browser session failed");
                }

            }
            return opcNodeDescription;
        }

        OpcNodeDescription ExportNodeDescription(Session session, ReferenceDescription node, bool isRecursive = false)
        {
            var nodeDescription = new OpcNodeDescription
            {
                NodeId = node.NodeId.ToString(),
                DisplayName = node.DisplayName.ToString(),
                AccessLevel = AccessLevel.CurrentRead
            };
            var valueRank = -1;
            UInt32[] arrayDimensions = null;
            if (node.NodeClass == NodeClass.Variable && !node.NodeId.IsAbsolute)
            {
                nodeDescription.NodeType = NodeType.Variable;
                try
                {
                    var nodeId = node.NodeId.ToNodeId(session.NamespaceUris);
                    var nodesToRead = new ReadValueIdCollection();
                    nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.DataType });
                    nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.ValueRank });
                    nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.AccessLevel });
                    nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.ArrayDimensions });
                    var result = session.Read(nodesToRead, 0, TimestampsToReturn.Both, new RequestSettings() { OperationTimeout = 6000 });
                    if (result[0].Value != null)
                    {
                        var builtType = TypeUtils.GetBuiltInType(result[0].WrappedValue.ToNodeId());
                        valueRank = result[1].WrappedValue.ToInt16();
                        nodeDescription.DataType = TypeUtils.GetSystemType(builtType, valueRank).FullName;
                        var accessLevel = result[2].WrappedValue.ToUInt16();
                        nodeDescription.AccessLevel = (AccessLevel)accessLevel;
                        if (valueRank == 1)
                        {
                            arrayDimensions = result[3].WrappedValue.ToUInt32Array();
                        }
                    }
                }
                catch (Exception e)
                {
                }
            }
            else if (node.TypeDefinition == new NodeId(ObjectTypes.FolderType, node.TypeDefinition.NamespaceIndex))
            {
                nodeDescription.NodeType = NodeType.Folder;
            }
            else
            {
                nodeDescription.NodeType = NodeType.Object;
            }

            // special for Unified Automation demo server
            if (node.DisplayName.Text.Contains("TenMillion"))
            {
                return nodeDescription;
            }

            if (nodeDescription.NodeType == NodeType.Variable || (nodeDescription.NodeType != NodeType.Variable && isRecursive))
            {
                var nodes = GetChildNodes(node, session);
                if (nodes.Any())
                {
                    nodes.ForEach(x => nodeDescription.OpcNodeDescriptions.Add(ExportNodeDescription(session, x, true)));
                }

                if (valueRank == 1 && arrayDimensions != null && arrayDimensions.Length > 0 &&
                   (!nodeDescription.OpcNodeDescriptions.Any() || !nodeDescription.OpcNodeDescriptions[0].DisplayName.Contains(nodeDescription.DisplayName + "[")))
                {
                    // Create virtual child nodes for array node
                    for (int n = 0; n < arrayDimensions[0]; n++)
                    {
                        nodeDescription.OpcNodeDescriptions.Add(new OpcNodeDescription
                        {
                            AccessLevel = nodeDescription.AccessLevel,
                            DataType = nodeDescription.DataType?.Replace("[]", string.Empty),
                            NodeId = nodeDescription.NodeId + $"[{n}]",
                            DisplayName = nodeDescription.DisplayName + $"[{n}]",
                            IsVirtual = true,
                            NodeType = nodeDescription.NodeType
                        });
                    }
                }
            }

            return nodeDescription;
        }

        List<OpcNodeDescription> ExportNodeDescription(Session session, List<ReferenceDescription> nodes, bool isRecursive = false)
        {
            var nodeDescriptions = nodes.Select(node =>
            {
                var nodeDescription = new OpcNodeDescription
                {
                    NodeId = node.NodeId.ToString(),
                    DisplayName = node.DisplayName.ToString(),
                    AccessLevel = AccessLevel.CurrentRead
                };
                var valueRank = -1;
                UInt32[] arrayDimensions = null;
                if (node.NodeClass == NodeClass.Variable && !node.NodeId.IsAbsolute)
                {
                    nodeDescription.NodeType = NodeType.Variable;
                    try
                    {
                        var nodeId = node.NodeId.ToNodeId(session.NamespaceUris);
                        var nodesToRead = new ReadValueIdCollection();
                        nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.DataType });
                        nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.ValueRank });
                        nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.AccessLevel });
                        nodesToRead.Add(new ReadValueId { NodeId = nodeId, AttributeId = Attributes.ArrayDimensions });
                        var result = session.Read(nodesToRead, 0, TimestampsToReturn.Both, new RequestSettings() { OperationTimeout = 6000 });
                        if (result[0].Value != null)
                        {
                            var builtType = TypeUtils.GetBuiltInType(result[0].WrappedValue.ToNodeId());
                            valueRank = result[1].WrappedValue.ToInt16();
                            nodeDescription.DataType = TypeUtils.GetSystemType(builtType, valueRank).FullName;
                            var accessLevel = result[2].WrappedValue.ToUInt16();
                            nodeDescription.AccessLevel = (AccessLevel)accessLevel;
                            if (valueRank == 1)
                            {
                                arrayDimensions = result[3].WrappedValue.ToUInt32Array();
                            }
                        }
                    }
                    catch (Exception e)
                    {
                    }
                }
                else if (node.TypeDefinition == new NodeId(ObjectTypes.FolderType, node.TypeDefinition.NamespaceIndex))
                {
                    nodeDescription.NodeType = NodeType.Folder;
                }
                else
                {
                    nodeDescription.NodeType = NodeType.Object;
                }

                if (valueRank == 1 && arrayDimensions != null && arrayDimensions.Length > 0)
                {
                    // Create virtual child nodes for array node
                    for (int n = 0; n < arrayDimensions[0]; n++)
                    {
                        nodeDescription.OpcNodeDescriptions.Add(new OpcNodeDescription
                        {
                            AccessLevel = nodeDescription.AccessLevel,
                            DataType = nodeDescription.DataType?.Replace("[]", string.Empty),
                            NodeId = nodeDescription.NodeId + $"[{n}]",
                            DisplayName = nodeDescription.DisplayName + $"[{n}]",
                            IsVirtual = true,
                            NodeType = nodeDescription.NodeType
                        });
                    }
                }

                return nodeDescription;
            }).ToList();
            if (!nodeDescriptions.Any())
            {
                return nodeDescriptions;
            }

            var results = GetChildNodes(session, nodes);
            if (results.Any())
            {
                for (int i = 0; i < results.Count; i++)
                {
                    if (results[i] != null)
                    {
                        var currentNodeDescription = nodeDescriptions[i];
                        var childNodeDescriptions = ExportNodeDescription(session, results[i], true);
                        var duplicateNodes =
                            currentNodeDescription.OpcNodeDescriptions.Where(n =>
                                n.IsVirtual &&
                                childNodeDescriptions.Any(c => c.NodeId == n.NodeId)).ToList();
                        if (duplicateNodes.Any())
                        {
                            duplicateNodes.ForEach(n => currentNodeDescription.OpcNodeDescriptions.Remove(n));
                        }

                        currentNodeDescription.OpcNodeDescriptions.AddRange(childNodeDescriptions);
                    }
                }
            }

            return nodeDescriptions;
        }

        public List<List<ReferenceDescription>> GetChildNodes(Session session, List<ReferenceDescription> nodes)
        {
            var nodesToBrowse = nodes.Select(node => new BrowseDescription
            {
                NodeId = node.NodeId.ToNodeId(session.NamespaceUris),
                BrowseDirection = BrowseDirection.Forward,
                ReferenceTypeId = ReferenceTypeIds.HierarchicalReferences,
                IncludeSubtypes = true,
                NodeClassMask = 0,
                ResultMask = (uint)BrowseResultMask.All
            }).ToList();
            try
            {
                var results = session.BrowseList(
                    null,
                    nodesToBrowse,
                    0,
                    new RequestSettings() { OperationTimeout = 60000 });
                for (int i = 0; i < results.Count; i++)
                {
                    results[i] = results[i]
                        .Where(x => x != null && x.DisplayName != null && x.DisplayName.Text != null && !x.DisplayName.Text.Contains("TenMillion"))
                        .Where(x => (ExpandedNodeId.ToNodeId(x.TypeDefinition, session.NamespaceUris) != nodes[i].NodeId.ToNodeId(session.NamespaceUris)) && (x.NodeClass == NodeClass.Variable || x.NodeClass == NodeClass.Object)).ToList();
                }
                return results;
            }
            catch (Exception ex)
            {
                return new List<List<ReferenceDescription>>();
            }
        }
        public List<ReferenceDescription> GetChildNodesByNodeIs(string nodeIs, Session session)
        {
            var nodes = new List<ReferenceDescription>();
            var requestSettings = new RequestSettings() { OperationTimeout = 6000 };
            NodeId nodeToBrowse = null;
            try
            {
                nodeToBrowse = ExpandedNodeId.ToNodeId(ExpandedNodeId.Parse(nodeIs), session.NamespaceUris);
                var context = new BrowseContext
                {
                    BrowseDirection = BrowseDirection.Forward,
                    ReferenceTypeId = ReferenceTypeIds.HierarchicalReferences,
                    IncludeSubtypes = true,
                    NodeClassMask = 0,
                    ResultMask = (uint)BrowseResultMask.All,
                    MaxReferencesToReturn = 100
                };
                byte[] continuationPoint;
                var references = session.Browse(
                    nodeToBrowse,
                    context,
                    requestSettings,
                    out continuationPoint);
                nodes.AddRange(references);
                while (!ByteString.IsNull(continuationPoint))
                {
                    references = session.BrowseNext(requestSettings, ref continuationPoint);
                    nodes.AddRange(references);
                }
            }
            catch (Exception e)
            {
                LogException(e, $"GetChildNodes for {nodeToBrowse?.ToString()} failed");
            }

            var nodeId = new NodeId(ObjectTypes.ServerType);
            return nodes.Where(x => (ExpandedNodeId.ToNodeId(x.TypeDefinition, session.NamespaceUris) != nodeId) && (x.NodeClass == NodeClass.Variable || x.NodeClass == NodeClass.Object)).ToList();
        }
        /// <summary>
        /// Get child nodes.
        /// </summary>
        /// <param name="node">The UA node.</param>
        /// <param name="session">The session.</param>
        /// <returns>The child nodes.</returns>
        public List<ReferenceDescription> GetChildNodes(ReferenceDescription node, Session session)
        {
            var nodes = new List<ReferenceDescription>();
            var requestSettings = new RequestSettings() { OperationTimeout = 6000 };
            NodeId nodeToBrowse = null;
            try
            {
                nodeToBrowse = node == null ? new NodeId(Objects.ObjectsFolder, 0) : ExpandedNodeId.ToNodeId(node.NodeId, session.NamespaceUris);
                var context = new BrowseContext
                {
                    BrowseDirection = BrowseDirection.Forward,
                    ReferenceTypeId = ReferenceTypeIds.HierarchicalReferences,
                    IncludeSubtypes = true,
                    NodeClassMask = 0,
                    ResultMask = (uint)BrowseResultMask.All,
                    MaxReferencesToReturn = 100
                };
                byte[] continuationPoint;
                var references = session.Browse(
                    nodeToBrowse,
                    context,
                    requestSettings,
                    out continuationPoint);
                nodes.AddRange(references);
                while (!ByteString.IsNull(continuationPoint))
                {
                    references = session.BrowseNext(requestSettings, ref continuationPoint);
                    nodes.AddRange(references);
                }
            }
            catch (Exception e)
            {
                LogException(e, $"GetChildNodes for {nodeToBrowse?.ToString()} failed");
            }

            var nodeId = new NodeId(ObjectTypes.ServerType);
            return nodes.Where(x => (ExpandedNodeId.ToNodeId(x.TypeDefinition, session.NamespaceUris) != nodeId) && (x.NodeClass == NodeClass.Variable || x.NodeClass == NodeClass.Object)).ToList();
        }
    }
}
